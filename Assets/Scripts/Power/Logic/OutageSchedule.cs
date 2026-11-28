using System;

namespace UnderPressure.Power.Logic
{
    /// <summary>
    /// When the next power outage is due: interval plus a uniform jitter, counted from the moment power returned.
    /// MAIN_GDD › Elektrik kesintisi.
    /// </summary>
    public sealed class OutageSchedule
    {
        readonly Random rng;

        /// <param name="intervalSeconds">Mean seconds between power returning and the next outage (negative -> 0).</param>
        /// <param name="jitterSeconds">Half-width of the random spread, clamped to [0, interval).</param>
        public OutageSchedule(double intervalSeconds, double jitterSeconds, Random rng)
        {
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            IntervalSeconds = intervalSeconds > 0d ? intervalSeconds : 0d;
            if (!(jitterSeconds > 0d) || IntervalSeconds <= 0d)
                jitterSeconds = 0d;
            else if (jitterSeconds >= IntervalSeconds)
                jitterSeconds = IntervalSeconds * 0.999d; // strictly below the interval so NextDue > now
            JitterSeconds = jitterSeconds;
            NextDue = double.PositiveInfinity;
        }

        public double IntervalSeconds { get; }
        public double JitterSeconds { get; }

        /// <summary>Time the next outage is due; +infinity until the first <see cref="ScheduleFrom"/> or after <see cref="Clear"/>.</summary>
        public double NextDue { get; private set; }

        /// <summary>NextDue = now + interval + uniform(-jitter, +jitter).</summary>
        public void ScheduleFrom(double now)
        {
            double offset = JitterSeconds > 0d ? (rng.NextDouble() * 2d - 1d) * JitterSeconds : 0d;
            NextDue = now + IntervalSeconds + offset;
        }

        /// <summary>No outage due (used while an outage is running).</summary>
        public void Clear() => NextDue = double.PositiveInfinity;

        public bool IsDue(double now) => now >= NextDue;

        /// <summary>Dev hook: the outage is due immediately.</summary>
        public void MakeDueNow(double now) => NextDue = now;
    }
}
