using System;

namespace UnderPressure.Radio.Logic
{
    /// <summary>Knob limits and how far a new target must be from the old one. Values come from RadioSonarConfig.</summary>
    [Serializable]
    public struct RadioRanges
    {
        /// <summary>Left knob: whole part of the frequency.</summary>
        public int wholeMin, wholeMax;

        /// <summary>Right knob: the three digits after the dot.</summary>
        public int fracMin, fracMax;

        /// <summary>Range a generated target is drawn from (kept off the knob ends so it is not trivial).</summary>
        public int targetWholeMin, targetWholeMax, targetFracMin, targetFracMax;

        /// <summary>A new target's whole part differs from the previous one by at least this much.</summary>
        public int minWholeChange;

        public static RadioRanges Default => new RadioRanges
        {
            wholeMin = 0, wholeMax = 100, fracMin = 0, fracMax = 200,
            targetWholeMin = 5, targetWholeMax = 95, targetFracMin = 5, targetFracMax = 195,
            minWholeChange = 15,
        };

        public int ClampWhole(int v) => Math.Max(wholeMin, Math.Min(wholeMax, v));
        public int ClampFrac(int v) => Math.Max(fracMin, Math.Min(fracMax, v));
    }

    /// <summary>The frequency and direction the sonar screen asks for (e.g. 98.176 KUZEY).</summary>
    public readonly struct RadioTarget : IEquatable<RadioTarget>
    {
        public readonly int Whole;
        public readonly int Frac;
        public readonly RadioDirection Direction;

        public RadioTarget(int whole, int frac, RadioDirection direction)
        {
            Whole = whole;
            Frac = frac;
            Direction = direction;
        }

        /// <summary>Both knobs on the exact value (the radio display shows the number, so no tolerance).</summary>
        public bool FrequencyMatches(int left, int right) => left == Whole && right == Frac;

        public bool Matches(int left, int right, RadioDirection pressed) =>
            FrequencyMatches(left, right) && pressed == Direction && Direction != RadioDirection.None;

        /// <summary>"98.176": whole without leading zeros, three digits after the dot.</summary>
        public string FormatFrequency() => FormatFrequency(Whole, Frac);

        public static string FormatFrequency(int whole, int frac) => whole + "." + frac.ToString("000");

        public static RadioTarget Random(Random rng, RadioRanges r, RadioTarget? previous)
        {
            if (rng == null)
                throw new ArgumentNullException(nameof(rng));
            int lo = Math.Min(r.targetWholeMin, r.targetWholeMax), hi = Math.Max(r.targetWholeMin, r.targetWholeMax);
            int whole = rng.Next(lo, hi + 1);
            if (previous.HasValue && hi - lo >= 2 * r.minWholeChange)
            {
                for (int i = 0; i < 32 && Math.Abs(whole - previous.Value.Whole) < r.minWholeChange; i++)
                    whole = rng.Next(lo, hi + 1);
            }
            int flo = Math.Min(r.targetFracMin, r.targetFracMax), fhi = Math.Max(r.targetFracMin, r.targetFracMax);
            int frac = rng.Next(flo, fhi + 1);
            RadioDirection dir;
            int prevDir = previous.HasValue ? (int)previous.Value.Direction : 0;
            if (prevDir >= 1 && prevDir <= 4)
            {
                // Uniform over the three other directions.
                int d = rng.Next(1, 4);
                if (d >= prevDir)
                    d++;
                dir = (RadioDirection)d;
            }
            else
                dir = (RadioDirection)rng.Next(1, 5);
            return new RadioTarget(r.ClampWhole(whole), r.ClampFrac(frac), dir);
        }

        public bool Equals(RadioTarget o) => Whole == o.Whole && Frac == o.Frac && Direction == o.Direction;
        public override bool Equals(object obj) => obj is RadioTarget o && Equals(o);
        public override int GetHashCode() => (Whole * 397) ^ (Frac * 31) ^ (int)Direction;
        public override string ToString() => FormatFrequency() + " " + RadioDirectionText.Word(Direction);
    }
}
