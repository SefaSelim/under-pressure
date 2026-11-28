using System;

namespace UnderPressure.Wire.Logic
{
    public enum InsertResult : byte
    {
        /// <summary>Nothing happened: no fault, waiting for a reset, cable already plugged, socket taken, or bad value.</summary>
        Ignored = 0,

        /// <summary>The right cable for that socket; it stays plugged.</summary>
        Correct = 1,

        /// <summary>The right cable, and now all four are correctly plugged: the fault is cleared.</summary>
        Solved = 2,

        /// <summary>A wrong cable (first mistake): it shows in the socket until the reset.</summary>
        Wrong = 3,

        /// <summary>A wrong cable that reached <see cref="WirePuzzle.MistakesForShortCircuit"/>; the counter restarts.</summary>
        ShortCircuit = 4,
    }

    /// <summary>
    /// Server-side rules of the helm wire cabinet fault, free of Unity so they can be unit tested.
    /// MAIN_GDD › Dümen kablo dolabı.
    /// </summary>
    /// <remarks>
    /// One LED lights; the solution card row for that LED says which cable goes into which socket
    /// (<see cref="WireSolution"/>). Transition table (inputs not listed change nothing):
    /// <code>
    /// Idle    | StartFault                    | Active  (all unplugged, Mistakes = 0, random Led, PuzzleId++)
    /// Active  | StartFault                    | Active  (returns false, no change)
    /// Active  | TryInsert(right cable), &lt;4 in | Active  (plugged, Correct)
    /// Active  | TryInsert(right cable), 4 in   | Idle    (plugged, Solved; plugs stay, Led kept)
    /// Active  | TryInsert(wrong cable)         | Pending (plugged, WrongSocket = s, Mistakes++;
    ///         |                               |          Wrong, or ShortCircuit + Mistakes = 0 when it reaches 2)
    /// Active  | Unplug(plugged cable)          | Active  (unplugged, true)
    /// Pending | ResetAfterWrong                | Active  (all unplugged, Led != previous, WrongSocket = -1, PuzzleId++)
    /// Pending | TryInsert / Unplug             | Pending (Ignored / false)
    /// Idle    | TryInsert / Unplug / Reset     | Idle    (Ignored / false)
    /// Active  | ResetAfterWrong                | Active  (false)
    /// </code>
    /// The delay before <see cref="ResetAfterWrong"/> (2 s) belongs to the server component, not to this class.
    /// </remarks>
    public sealed class WirePuzzle
    {
        /// <summary>Wrong inserts (counted since the fault began or the last short circuit) that cause a short circuit.</summary>
        public const int MistakesForShortCircuit = 2;

        const int BitsPerCable = 3;
        const int CableBitsMask = (1 << BitsPerCable) - 1;

        readonly Random rng;
        readonly int[] socketOfCable = new int[WireSolution.Count];
        readonly int[] cableInSocket = new int[WireSolution.Count];

        public WirePuzzle(Random rng)
        {
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            WrongSocket = -1;
            ClearPlugs();
        }

        /// <summary>True from <see cref="StartFault"/> until the puzzle is solved.</summary>
        public bool FaultActive { get; private set; }

        /// <summary>The lit LED; meaningful while <see cref="FaultActive"/> (kept after a solve).</summary>
        public WireLed Led { get; private set; }

        /// <summary>Wrong inserts since the fault began or since the last short circuit.</summary>
        public int Mistakes { get; private set; }

        /// <summary>Incremented on <see cref="StartFault"/> and on every <see cref="ResetAfterWrong"/>.</summary>
        public int PuzzleId { get; private set; }

        /// <summary>True after a Wrong/ShortCircuit insert until <see cref="ResetAfterWrong"/>; inputs are ignored meanwhile.</summary>
        public bool PendingReset { get; private set; }

        /// <summary>Socket index of the latest wrong insert while <see cref="PendingReset"/>, else -1.</summary>
        public int WrongSocket { get; private set; }

        /// <summary>4 cables x 3 bits: bits [3c..3c+2] hold socket index + 1 of cable c, 0 = unplugged.</summary>
        public int PlugMask
        {
            get
            {
                int mask = 0;
                for (int c = 0; c < WireSolution.Count; c++)
                    mask |= ((socketOfCable[c] + 1) & CableBitsMask) << (BitsPerCable * c);
                return mask;
            }
        }

        /// <summary>Socket index the cable is plugged into, -1 if not plugged (or a bad value).</summary>
        public int SocketOf(WireCable c) => WireSolution.InRange((int)c) ? socketOfCable[(int)c] : -1;

        /// <summary>Cable index plugged into the socket, -1 if empty (or a bad value).</summary>
        public int CableIn(WireSocket s) => WireSolution.InRange((int)s) ? cableInSocket[(int)s] : -1;

        /// <summary>Starts a fault: unplugs everything and lights a random LED. False (no change) if one is active.</summary>
        public bool StartFault()
        {
            if (FaultActive)
                return false;
            FaultActive = true;
            Mistakes = 0;
            PendingReset = false;
            WrongSocket = -1;
            ClearPlugs();
            Led = (WireLed)rng.Next(WireSolution.Count);
            PuzzleId++;
            return true;
        }

        public InsertResult TryInsert(WireCable c, WireSocket s)
        {
            int cable = (int)c;
            int socket = (int)s;
            if (!FaultActive || PendingReset || !WireSolution.InRange(cable) || !WireSolution.InRange(socket))
                return InsertResult.Ignored;
            if (socketOfCable[cable] >= 0 || cableInSocket[socket] >= 0)
                return InsertResult.Ignored;

            socketOfCable[cable] = socket;
            cableInSocket[socket] = cable;

            if (WireSolution.CableFor(Led, s) == c)
            {
                // Wrong plugs always end in a reset that unplugs all, so every plug present here is correct.
                if (PluggedCount() == WireSolution.Count)
                {
                    FaultActive = false;
                    return InsertResult.Solved;
                }
                return InsertResult.Correct;
            }

            WrongSocket = socket;
            PendingReset = true;
            Mistakes++;
            if (Mistakes >= MistakesForShortCircuit)
            {
                Mistakes = 0;
                return InsertResult.ShortCircuit;
            }
            return InsertResult.Wrong;
        }

        /// <summary>Pulls a cable out. False if no fault, waiting for a reset, or the cable is not plugged.</summary>
        public bool Unplug(WireCable c)
        {
            int cable = (int)c;
            if (!FaultActive || PendingReset || !WireSolution.InRange(cable))
                return false;
            int socket = socketOfCable[cable];
            if (socket < 0)
                return false;
            socketOfCable[cable] = -1;
            cableInSocket[socket] = -1;
            return true;
        }

        /// <summary>
        /// After a wrong insert: unplugs everything and lights a different LED (uniform over the other 3).
        /// False (no change) unless <see cref="PendingReset"/>.
        /// </summary>
        public bool ResetAfterWrong()
        {
            if (!PendingReset)
                return false;
            ClearPlugs();
            int next = rng.Next(WireSolution.Count - 1);
            if (next >= (int)Led)
                next++; // uniform over the 3 LEDs other than the previous one
            Led = (WireLed)next;
            WrongSocket = -1;
            PendingReset = false;
            PuzzleId++;
            return true;
        }

        int PluggedCount()
        {
            int count = 0;
            for (int c = 0; c < WireSolution.Count; c++)
                if (socketOfCable[c] >= 0)
                    count++;
            return count;
        }

        void ClearPlugs()
        {
            for (int i = 0; i < WireSolution.Count; i++)
            {
                socketOfCable[i] = -1;
                cableInSocket[i] = -1;
            }
        }
    }
}
