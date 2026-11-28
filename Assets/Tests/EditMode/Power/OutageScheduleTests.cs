using NUnit.Framework;
using UnderPressure.Power.Logic;

namespace UnderPressure.Power.Tests
{
    /// <summary>When the next power outage is due. MAIN_GDD › Elektrik kesintisi.</summary>
    public class OutageScheduleTests
    {
        [Test]
        public void New_NotDueUntilScheduled()
        {
            var s = new OutageSchedule(300d, 60d, new System.Random(1));

            Assert.AreEqual(double.PositiveInfinity, s.NextDue);
            Assert.IsFalse(s.IsDue(1e9));
        }

        [Test]
        public void ScheduleFrom_StaysInsideJitterRangeAcrossSeeds()
        {
            double min = double.MaxValue, max = double.MinValue;
            for (int seed = 0; seed < 500; seed++)
            {
                var s = new OutageSchedule(300d, 60d, new System.Random(seed));
                s.ScheduleFrom(1000d);
                Assert.GreaterOrEqual(s.NextDue, 1240d, $"seed {seed}");
                Assert.LessOrEqual(s.NextDue, 1360d, $"seed {seed}");
                if (s.NextDue < min) min = s.NextDue;
                if (s.NextDue > max) max = s.NextDue;
            }
            Assert.Less(min, 1260d, "jitter reaches the low side");
            Assert.Greater(max, 1340d, "jitter reaches the high side");
        }

        [Test]
        public void ScheduleFrom_ZeroJitter_IsExactInterval()
        {
            var s = new OutageSchedule(300d, 0d, new System.Random(3));
            s.ScheduleFrom(50d);
            Assert.AreEqual(350d, s.NextDue);
            Assert.IsFalse(s.IsDue(349.9d));
            Assert.IsTrue(s.IsDue(350d));
        }

        [Test]
        public void Jitter_ClampsBelowInterval()
        {
            var s = new OutageSchedule(100d, 500d, new System.Random(4));
            Assert.Less(s.JitterSeconds, 100d);
            Assert.GreaterOrEqual(s.JitterSeconds, 0d);
            for (int i = 0; i < 200; i++)
            {
                s.ScheduleFrom(10d);
                Assert.Greater(s.NextDue, 10d);
            }

            var negative = new OutageSchedule(100d, -5d, new System.Random(4));
            Assert.AreEqual(0d, negative.JitterSeconds);
        }

        [Test]
        public void Clear_MakesNothingDue()
        {
            var s = new OutageSchedule(300d, 60d, new System.Random(5));
            s.ScheduleFrom(0d);

            s.Clear();

            Assert.AreEqual(double.PositiveInfinity, s.NextDue);
            Assert.IsFalse(s.IsDue(1e9));
        }

        [Test]
        public void MakeDueNow_IsDueImmediately()
        {
            var s = new OutageSchedule(300d, 60d, new System.Random(6));
            s.ScheduleFrom(0d);

            s.MakeDueNow(42d);

            Assert.AreEqual(42d, s.NextDue);
            Assert.IsTrue(s.IsDue(42d));
            Assert.IsFalse(s.IsDue(41.9d));
        }
    }
}
