using System;

namespace UnderPressure.Fire.Logic
{
    /// <summary>Where a fire extinguisher is (MAIN_GDD › Yangın söndürme).</summary>
    public enum ExtinguisherPlace : byte
    {
        Station = 0,   // hangs on a fire station: fills slowly
        Carried = 1,   // in a player's hands
        Floor = 2,     // stands on the deck: neither fills nor empties
    }

    /// <summary>
    /// How full a fire extinguisher is, 0..1 (MAIN_GDD › Yangın söndürme): a full one sprays for
    /// <c>drainSeconds</c>, an empty one fills on a station in <c>fillSeconds</c>. The charge is stored with the time it
    /// was true at; every peer works out "now" from the rate, so nothing is sent while it simply runs.
    /// </summary>
    public static class ExtinguisherCharge
    {
        /// <summary>Below this the foam starts to cough (share of a full bottle).</summary>
        public const float CoughFrom = 0.2f;

        /// <summary>Charge per second: negative while spraying, positive on a station, 0 otherwise.</summary>
        public static float Rate(ExtinguisherPlace place, bool spraying, float drainSeconds, float fillSeconds)
        {
            switch (place)
            {
                case ExtinguisherPlace.Carried: return spraying ? -1f / Math.Max(0.1f, drainSeconds) : 0f;
                case ExtinguisherPlace.Station: return 1f / Math.Max(0.1f, fillSeconds);
                default: return 0f;
            }
        }

        /// <summary>The charge <paramref name="elapsed"/> seconds after it was <paramref name="charge"/>.</summary>
        public static float At(float charge, float ratePerSecond, double elapsed)
        {
            double c = charge + ratePerSecond * Math.Max(0.0, elapsed);
            return c <= 0.0 ? 0f : c >= 1.0 ? 1f : (float)c;
        }

        /// <summary>
        /// How strongly the foam comes out, 0..1: full pressure until the last fifth, then weaker with coughs (short
        /// gaps that grow toward the end). The same on every peer for the same charge and time.
        /// </summary>
        public static float Flow(float charge, double time)
        {
            if (charge <= 0f)
                return 0f;
            if (charge >= CoughFrom)
                return 1f;
            float low = 1f - charge / CoughFrom;              // 0 at the start of the coughing, 1 when empty
            float body = 1f - 0.55f * low;
            // two unrelated beats give an uneven cough; the gap widens as the bottle runs out
            double beat = 0.5 + 0.28 * Math.Sin(time * 17.0) + 0.22 * Math.Sin(time * 29.3 + 1.7);
            return beat < 0.15 + 0.5 * low ? body * 0.12f : body;
        }
    }
}
