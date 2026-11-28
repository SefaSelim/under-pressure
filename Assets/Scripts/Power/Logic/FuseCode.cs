using System;

namespace UnderPressure.Power.Logic
{
    /// <summary>Fuse letter, from the lamp colour: Green = Z, Blue = S, Orange = A, Purple = F. MAIN_GDD › Elektrik kesintisi.</summary>
    public enum FuseLetter : byte
    {
        /// <summary>Green lamps.</summary>
        Z = 0,

        /// <summary>Blue lamps.</summary>
        S = 1,

        /// <summary>Orange lamps.</summary>
        A = 2,

        /// <summary>Purple lamps.</summary>
        F = 3,
    }

    /// <summary>
    /// One of the 20 fuse labels (Z1..Z5, S1..S5, A1..A5, F1..F5). The letter is the lamp colour, the digit the
    /// number of lit lamps. MAIN_GDD › Elektrik kesintisi.
    /// </summary>
    public readonly struct FuseCode : IEquatable<FuseCode>
    {
        /// <summary>Number of fuses (4 letters x 5 digits).</summary>
        public const int Count = 20;

        const int Digits = 5;
        const int Letters = 4;

        public FuseCode(FuseLetter letter, int digit)
        {
            if ((int)letter >= Letters)
                throw new ArgumentOutOfRangeException(nameof(letter), letter, "Letter must be Z, S, A or F.");
            if (digit < 1 || digit > Digits)
                throw new ArgumentOutOfRangeException(nameof(digit), digit, "Digit must be 1..5.");
            index = (byte)((int)letter * Digits + (digit - 1));
        }

        // Backed by the index so default(FuseCode) is Z1 (Index 0), never an out-of-range code.
        readonly byte index;

        public FuseLetter Letter => (FuseLetter)(index / Digits);
        public int Digit => index % Digits + 1;

        /// <summary>(int)Letter * 5 + (Digit - 1), in 0..19. default(FuseCode) is Z1.</summary>
        public int Index => index;

        public static FuseCode FromIndex(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index must be 0..19.");
            return new FuseCode((FuseLetter)(index / Digits), index % Digits + 1);
        }

        /// <summary>Parses a label such as "Z3" (case-insensitive, surrounding whitespace ignored).</summary>
        public static bool TryParse(string text, out FuseCode code)
        {
            code = default;
            if (text == null)
                return false;
            string t = text.Trim();
            if (t.Length != 2)
                return false;
            FuseLetter letter;
            switch (char.ToUpperInvariant(t[0]))
            {
                case 'Z': letter = FuseLetter.Z; break;
                case 'S': letter = FuseLetter.S; break;
                case 'A': letter = FuseLetter.A; break;
                case 'F': letter = FuseLetter.F; break;
                default: return false;
            }
            int digit = t[1] - '0';
            if (digit < 1 || digit > Digits)
                return false;
            code = new FuseCode(letter, digit);
            return true;
        }

        public override string ToString() => Letter.ToString() + Digit.ToString();

        public bool Equals(FuseCode other) => index == other.index;
        public override bool Equals(object obj) => obj is FuseCode other && Equals(other);
        public override int GetHashCode() => Index;
        public static bool operator ==(FuseCode a, FuseCode b) => a.Equals(b);
        public static bool operator !=(FuseCode a, FuseCode b) => !a.Equals(b);
    }
}
