using System;

namespace UnderPressure.Wire.Logic
{
    /// <summary>The four cables hanging in the helm wire cabinet.</summary>
    public enum WireCable : byte
    {
        Orange = 0,
        White = 1,
        Black = 2,
        Purple = 3,
    }

    /// <summary>The four sockets; on the cabinet they are drawn as dog tag, medal, star and boot.</summary>
    public enum WireSocket : byte
    {
        /// <summary>Shown as a dog tag (KÜNYE).</summary>
        Triangle = 0,

        /// <summary>Shown as a medal (MADALYA).</summary>
        Square = 1,

        /// <summary>Shown as a star (YILDIZ).</summary>
        Star = 2,

        /// <summary>Shown as a boot (BOT).</summary>
        Pentagon = 3,
    }

    /// <summary>The cabinet LED that lights during a fault; it picks the row of the solution card.</summary>
    public enum WireLed : byte
    {
        Red = 0,
        Green = 1,
        Blue = 2,
        Yellow = 3,
    }

    /// <summary>
    /// The helm wire cabinet's solution card (which cable goes into which socket for each LED), free of Unity.
    /// MAIN_GDD › Dümen kablo dolabı. The same table is baked into the card mesh, so keep them in sync.
    /// </summary>
    /// <remarks>
    /// <code>
    /// LED    | Triangle | Square | Star   | Pentagon
    /// Red    | White    | Purple | Orange | Black
    /// Green  | Orange   | Black  | White  | Purple
    /// Blue   | Black    | Orange | Purple | White
    /// Yellow | Purple   | White  | Black  | Orange
    /// </code>
    /// Every row is a permutation, so <see cref="CableFor"/> and <see cref="SocketFor"/> are inverses per LED.
    /// </remarks>
    public static class WireSolution
    {
        /// <summary>Number of cables, sockets and LEDs (each).</summary>
        public const int Count = 4;

        // [led * Count + socket] = cable
        static readonly WireCable[] Table =
        {
            // Red
            WireCable.White, WireCable.Purple, WireCable.Orange, WireCable.Black,
            // Green
            WireCable.Orange, WireCable.Black, WireCable.White, WireCable.Purple,
            // Blue
            WireCable.Black, WireCable.Orange, WireCable.Purple, WireCable.White,
            // Yellow
            WireCable.Purple, WireCable.White, WireCable.Black, WireCable.Orange,
        };

        /// <summary>The cable that belongs in <paramref name="socket"/> while <paramref name="led"/> is lit.</summary>
        public static WireCable CableFor(WireLed led, WireSocket socket)
        {
            CheckRange((int)led, nameof(led));
            CheckRange((int)socket, nameof(socket));
            return Table[(int)led * Count + (int)socket];
        }

        /// <summary>The socket that <paramref name="cable"/> belongs in while <paramref name="led"/> is lit.</summary>
        public static WireSocket SocketFor(WireLed led, WireCable cable)
        {
            CheckRange((int)led, nameof(led));
            CheckRange((int)cable, nameof(cable));
            int row = (int)led * Count;
            for (int s = 0; s < Count; s++)
                if (Table[row + s] == cable)
                    return (WireSocket)s;
            throw new InvalidOperationException("Solution row " + led + " is not a permutation.");
        }

        /// <summary>Turkish label of the socket symbol as printed on the card.</summary>
        public static string SocketName(WireSocket s)
        {
            switch (s)
            {
                case WireSocket.Triangle: return "KÜNYE";
                case WireSocket.Square: return "MADALYA";
                case WireSocket.Star: return "YILDIZ";
                case WireSocket.Pentagon: return "BOT";
                default: throw new ArgumentOutOfRangeException(nameof(s), s, "Socket must be 0..3.");
            }
        }

        /// <summary>Turkish name of the cable colour.</summary>
        public static string CableName(WireCable c)
        {
            switch (c)
            {
                case WireCable.Orange: return "TURUNCU";
                case WireCable.White: return "BEYAZ";
                case WireCable.Black: return "SİYAH";
                case WireCable.Purple: return "MOR";
                default: throw new ArgumentOutOfRangeException(nameof(c), c, "Cable must be 0..3.");
            }
        }

        internal static bool InRange(int value) => value >= 0 && value < Count;

        static void CheckRange(int value, string paramName)
        {
            if (!InRange(value))
                throw new ArgumentOutOfRangeException(paramName, value, "Value must be 0..3.");
        }
    }
}
