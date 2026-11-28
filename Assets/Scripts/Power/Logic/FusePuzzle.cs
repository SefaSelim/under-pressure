using System;

namespace UnderPressure.Power.Logic
{
    public enum FlipResult : byte
    {
        /// <summary>Nothing happened: power is on, the index is out of range, or that lever is already latched.</summary>
        Ignored = 0,

        /// <summary>The right fuse: power returns and the lever stays latched down.</summary>
        Correct = 1,

        /// <summary>A wrong fuse: a brand-new puzzle (new code, new lamp mask); the outage goes on.</summary>
        Wrong = 2,
    }

    /// <summary>
    /// Server-side rules of the fuse-box power outage, free of Unity so they can be unit tested.
    /// MAIN_GDD › Elektrik kesintisi.
    /// </summary>
    /// <remarks>
    /// During an outage 5 lamps exist; <see cref="Code"/>.Digit of them (any positions) light in one colour, the
    /// colour giving <see cref="Code"/>.Letter. Transition table (inputs not listed change nothing):
    /// <code>
    /// Powered | StartOutage              | Outage  (all levers released, new puzzle, PuzzleId++)
    /// Outage  | StartOutage              | Outage  (returns false, no change)
    /// Outage  | Flip(Code.Index)         | Powered (lever latched, LampMask = 0)
    /// Outage  | Flip(other free lever)   | Outage  (new puzzle: code != previous, new mask, PuzzleId++)
    /// any     | Flip(latched / bad index)| same    (Ignored)
    /// Powered | Flip(any)                | Powered (Ignored)
    /// </code>
    /// </remarks>
    public sealed class FusePuzzle
    {
        /// <summary>Number of lamps on the panel (lamp 1 = top = bit 0).</summary>
        public const int LampCount = 5;

        const int AllLampsMask = (1 << LampCount) - 1;

        readonly Random rng;
        bool hasCode;

        public FusePuzzle(Random rng)
        {
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            Powered = true;
        }

        public bool Powered { get; private set; }

        /// <summary>The fuse to flip; meaningful only while !Powered (the last code is kept after power returns).</summary>
        public FuseCode Code { get; private set; }

        /// <summary>Bit i = lamp i+1 lit. Popcount equals Code.Digit during an outage; 0 while powered.</summary>
        public byte LampMask { get; private set; }

        /// <summary>Bit = code index of a latched (down) lever.</summary>
        public int LatchedMask { get; private set; }

        /// <summary>Incremented on every new puzzle (outage start and wrong flip).</summary>
        public int PuzzleId { get; private set; }

        /// <summary>Starts an outage: releases every lever and deals a new puzzle. False (no change) if already in one.</summary>
        public bool StartOutage()
        {
            if (!Powered)
                return false;
            Powered = false;
            LatchedMask = 0;
            NewPuzzle();
            return true;
        }

        public FlipResult Flip(int index)
        {
            if (Powered || index < 0 || index >= FuseCode.Count || (LatchedMask & (1 << index)) != 0)
                return FlipResult.Ignored;
            if (index == Code.Index)
            {
                LatchedMask |= 1 << index;
                Powered = true;
                LampMask = 0;
                return FlipResult.Correct;
            }
            NewPuzzle();
            return FlipResult.Wrong;
        }

        void NewPuzzle()
        {
            int next = rng.Next(hasCode ? FuseCode.Count - 1 : FuseCode.Count);
            if (hasCode && next >= Code.Index)
                next++; // uniform over the 19 codes other than the previous one
            Code = FuseCode.FromIndex(next);
            hasCode = true;
            LampMask = RandomMask(rng, Code.Digit);
            PuzzleId++;
        }

        /// <summary>Exactly <paramref name="litCount"/> (0..5) distinct bits of the low 5 set, every set equally likely.</summary>
        public static byte RandomMask(Random rng, int litCount)
        {
            if (rng == null)
                throw new ArgumentNullException(nameof(rng));
            if (litCount < 0 || litCount > LampCount)
                throw new ArgumentOutOfRangeException(nameof(litCount), litCount, "Lit count must be 0..5.");
            // Selection sampling (Knuth algorithm S): uniform over all C(5, litCount) subsets.
            int mask = 0;
            int needed = litCount;
            for (int i = 0; i < LampCount && needed > 0; i++)
            {
                int remaining = LampCount - i;
                if (rng.Next(remaining) < needed)
                {
                    mask |= 1 << i;
                    needed--;
                }
            }
            return (byte)(mask & AllLampsMask);
        }

        public static int PopCount(int mask)
        {
            uint v = (uint)mask;
            int count = 0;
            while (v != 0)
            {
                v &= v - 1;
                count++;
            }
            return count;
        }
    }
}
