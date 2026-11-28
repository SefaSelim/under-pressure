using System;
using System.Collections.Generic;

namespace UnderPressure.Events.Logic
{
    /// <summary>
    /// Spacing rule for mandatory events (zorunlu event; MAIN_GDD › Zorunlu eventler):
    /// <list type="bullet">
    /// <item>after one starts, no other may start for at least <see cref="MinGapSeconds"/>;</item>
    /// <item>while one is still running (the power is out, the helm wires are faulty, a torpedo wave is on), no other
    /// may start;</item>
    /// <item>after the last running one ends there is a short calm before the next, a random
    /// <see cref="CalmMinSeconds"/>..<see cref="CalmMaxSeconds"/> drawn at every end, so a waiting event does not
    /// fire the moment the crew has fixed the previous one (user, 2026-11-29: events kept landing on top of each
    /// other).</item>
    /// </list>
    /// Each event keeps its own timer and random range; this only shifts a due event a little later.
    /// </summary>
    /// <remarks>
    /// Pure logic with no Unity references; the caller supplies the clock (any monotonic seconds value) and reports
    /// which events are running with <see cref="SetActive"/>. Server-side state: only the authority decides.
    /// </remarks>
    public sealed class MandatoryEventGate
    {
        public MandatoryEventGate(double minGapSeconds, double calmMinSeconds = 0d, double calmMaxSeconds = 0d, int seed = 0)
        {
            MinGapSeconds = minGapSeconds > 0d ? minGapSeconds : 0d;
            CalmMinSeconds = calmMinSeconds > 0d ? calmMinSeconds : 0d;
            CalmMaxSeconds = Math.Max(CalmMinSeconds, calmMaxSeconds);
            rng = new Random(seed);
        }

        readonly Random rng;
        readonly HashSet<string> active = new HashSet<string>();

        /// <summary>Minimum seconds between the starts of two mandatory events.</summary>
        public double MinGapSeconds { get; }

        /// <summary>Range of the quiet time after a running event ends, seconds.</summary>
        public double CalmMinSeconds { get; }
        public double CalmMaxSeconds { get; }

        /// <summary>True once any mandatory event has begun.</summary>
        public bool HasBegun { get; private set; }

        /// <summary>Start time of the latest mandatory event; valid only when <see cref="HasBegun"/>.</summary>
        public double LastBeginTime { get; private set; }

        /// <summary>Id of the latest mandatory event; null until the first one.</summary>
        public string LastEventId { get; private set; }

        /// <summary>When the latest running event ended; NaN until one has ended.</summary>
        public double LastEndTime { get; private set; } = double.NaN;

        /// <summary>The calm drawn at the latest end, seconds.</summary>
        public double CurrentCalm { get; private set; }

        /// <summary>Number of events reported as running.</summary>
        public int ActiveCount => active.Count;

        public bool IsActive(string id) => id != null && active.Contains(id);

        /// <summary>
        /// Reports whether an event is running (call it every frame or on change; repeats are ignored). When the
        /// last running event ends, a new calm is drawn.
        /// </summary>
        public void SetActive(string id, bool running, double now)
        {
            if (id == null)
                return;
            if (running)
            {
                active.Add(id);
                return;
            }
            if (!active.Remove(id))
                return;
            if (active.Count == 0)
            {
                LastEndTime = now;
                CurrentCalm = CalmMinSeconds + rng.NextDouble() * (CalmMaxSeconds - CalmMinSeconds);
            }
        }

        /// <summary>True when the event <paramref name="id"/> may begin now (null: any event).</summary>
        public bool CanBegin(double now, string id = null) => SecondsUntilAllowed(now, id) <= 0d && !OtherActive(id);

        bool OtherActive(string id)
        {
            foreach (string a in active)
                if (a != id)
                    return true;
            return false;
        }

        /// <summary>
        /// Seconds until the gaps allow a new event (0 when they do). While another event is running this is the
        /// time left on the gaps only; the running event must end as well.
        /// </summary>
        public double SecondsUntilAllowed(double now, string id = null)
        {
            double wait = 0d;
            if (HasBegun)
                wait = Math.Max(wait, LastBeginTime + MinGapSeconds - now);
            if (!double.IsNaN(LastEndTime))
                wait = Math.Max(wait, LastEndTime + CurrentCalm - now);
            return Math.Max(0d, wait);
        }

        /// <summary>Begins the event if the rules allow it. Returns false (nothing recorded) otherwise.</summary>
        public bool TryBegin(string id, double now)
        {
            if (!CanBegin(now, id))
                return false;
            MarkBegun(id, now);
            return true;
        }

        /// <summary>Records a start unconditionally (forced starts such as dev hooks); restarts the start gap.</summary>
        public void MarkBegun(string id, double now)
        {
            HasBegun = true;
            LastBeginTime = now;
            LastEventId = id;
        }
    }
}
