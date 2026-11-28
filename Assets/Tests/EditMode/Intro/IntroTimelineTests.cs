using NUnit.Framework;
using UnderPressure.Intro.Logic;

namespace UnderPressure.Intro.Tests
{
    public sealed class IntroTimelineTests
    {
        static IntroTimeline Make() => new IntroTimeline(new[] { 2f, 3f, 1f }, 0.5f);

        [Test]
        public void Length_IsSumOfShots()
        {
            Assert.AreEqual(6f, Make().Length, 1e-5f);
        }

        [Test]
        public void Shot_FollowsTime()
        {
            var t = Make();
            Assert.AreEqual(0, t.Shot);
            Assert.AreEqual(1, t.Advance(2.1f));
            Assert.AreEqual(1, t.Shot);
            Assert.AreEqual(0.1f, t.ShotTime, 1e-4f);
            Assert.AreEqual(-1, t.Advance(1f));
            Assert.AreEqual(2, t.Advance(2f));
        }

        [Test]
        public void PlayingThrough_FinishesOnce()
        {
            var t = Make();
            int ended = 0;
            t.Ended += () => ended++;
            t.Advance(10f);
            t.Advance(1f);
            Assert.IsTrue(t.Finished);
            Assert.AreEqual(1, ended);
        }

        [Test]
        public void Skip_FadesThenFinishesOnce()
        {
            var t = Make();
            int ended = 0;
            t.Ended += () => ended++;
            t.Advance(1f);
            t.Skip();
            t.Skip();
            Assert.IsTrue(t.Skipping);
            Assert.IsFalse(t.Finished);
            t.Advance(0.25f);
            Assert.AreEqual(0.5f, t.SkipProgress, 1e-4f);
            Assert.AreEqual(1f, t.Time, 1e-4f, "time stops while skipping");
            t.Advance(0.3f);
            Assert.IsTrue(t.Finished);
            t.ForceEnd();
            Assert.AreEqual(1, ended);
        }

        [Test]
        public void ForceEnd_FinishesAtOnce()
        {
            var t = Make();
            int ended = 0;
            t.Ended += () => ended++;
            t.ForceEnd();
            Assert.IsTrue(t.Finished);
            Assert.AreEqual(-1, t.Advance(1f));
            Assert.AreEqual(1, ended);
        }

        [Test]
        public void ZeroOrNegativeLengths_AreClamped()
        {
            var t = new IntroTimeline(new[] { 0f, -1f });
            Assert.Greater(t.Length, 0f);
        }

        [Test]
        public void EmptyShotList_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => new IntroTimeline(new float[0]));
        }
    }
}
