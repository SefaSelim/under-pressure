using System;

namespace UnderPressure.Interaction.Logic
{
    /// <summary>A lever that sits in notches: it clings to the nearest one and jumps across the middle.</summary>
    public static class Detent
    {
        /// <summary>Where the lever is drawn for a hand at <paramref name="value"/> (notches are whole numbers).
        /// <paramref name="strength"/>: 1 = follows the hand, higher = clings harder.</summary>
        public static float Shape(float value, float strength)
        {
            float notch = Notch(value);
            float off = value - notch;   // -0.5 … 0.5
            float held = 0.5f * (float)Math.Pow(Math.Min(1f, Math.Abs(off) * 2f), Math.Max(1f, strength));
            return notch + (off < 0f ? -held : held);
        }

        public static int Notch(float value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);
    }
}
