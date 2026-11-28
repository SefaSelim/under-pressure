using System;

namespace UnderPressure.Events.Logic
{
    /// <summary>
    /// Spacing rule for mandatory events (zorunlu event): after one starts, no other mandatory event may start
    /// for at least <see cref="MinGapSeconds"/>. MAIN_GDD › Zorunlu eventler.
    /// </summary>
    /// <remarks>
    /// Pure logic with no Unity references; the caller supplies the clock (any monotonic seconds value).
    /// Server-side state: only the authority decides when an event begins.
    /// </remarks>
    public sealed class MandatoryEventGate
    {
        public MandatoryEventGate(double minGapSeconds)
        {
            MinGapSeconds = minGapSeconds > 0d ? minGapSeconds : 0d;
        }

        /// <summary>Minimum seconds between the starts of two mandatory events.</summary>
        public double MinGapSeconds { get; }

        /// <summary>True once any mandatory event has begun.</summary>
        public bool HasBegun { get; private set; }

        /// <summary>Start time of the latest mandatory event; valid only when <see cref="HasBegun"/>.</summary>
        public double LastBeginTime { get; private set; }

        /// <summary>Id of the latest mandatory event; null until the first one.</summary>
        public string LastEventId { get; private set; }

        /// <summary>True when no event has begun yet or the gap since the latest start has passed.</summary>
        public bool CanBegin(double now) => !HasBegun || now - LastBeginTime >= MinGapSeconds;

        /// <summary>Seconds until a new mandatory event may begin; 0 when <see cref="CanBegin"/> is true.</summary>
        public double SecondsUntilAllowed(double now)
        {
            if (CanBegin(now))
                return 0d;
            return Math.Max(0d, LastBeginTime + MinGapSeconds - now);
        }

        /// <summary>Begins the event if the gap allows it. Returns false (nothing recorded) otherwise.</summary>
        public bool TryBegin(string id, double now)
        {
            if (!CanBegin(now))
                return false;
            MarkBegun(id, now);
            return true;
        }

        /// <summary>Records a start unconditionally (forced starts such as dev hooks); restarts the gap.</summary>
        public void MarkBegun(string id, double now)
        {
            HasBegun = true;
            LastBeginTime = now;
            LastEventId = id;
        }
    }
}
