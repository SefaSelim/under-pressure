using NUnit.Framework;
using UnderPressure.Interaction.Logic;

namespace UnderPressure.Interaction.Tests
{
    public sealed class MechanicalLogicTests
    {
        [Test]
        public void DoorMask_OpensAndClosesOneDoor_AndLeavesTheOthers()
        {
            byte m = DoorMask.Set(0, 2, true, 4);
            m = DoorMask.Set(m, 0, true, 4);
            Assert.IsTrue(DoorMask.IsOpen(m, 0) && DoorMask.IsOpen(m, 2));
            Assert.IsFalse(DoorMask.IsOpen(m, 1) || DoorMask.IsOpen(m, 3));
            Assert.AreEqual(m, DoorMask.Set(m, 2, true, 4), "opening an open door changes nothing");
            m = DoorMask.Set(m, 2, false, 4);
            Assert.IsTrue(DoorMask.IsOpen(m, 0));
            Assert.IsFalse(DoorMask.IsOpen(m, 2));
        }

        [TestCase(-1), TestCase(4), TestCase(8), TestCase(200)]
        public void DoorMask_IgnoresDoorsThatAreNotThere(int door)
        {
            Assert.AreEqual(5, DoorMask.Set(5, door, true, 4));
            Assert.AreEqual(5, DoorMask.Set(5, door, false, 4));
            Assert.IsFalse(DoorMask.IsOpen(5, door));
        }

        [Test]
        public void Detent_RestsExactlyInItsNotches()
        {
            for (int n = 0; n <= 3; n++)
                Assert.AreEqual(n, Detent.Shape(n, 2.5f), 1e-5f);
        }

        [Test]
        public void Detent_ClingsNearANotch_AndNeverGoesBackwards()
        {
            Assert.Less(Detent.Shape(1.2f, 2.5f), 1.1f);
            float last = -1f;
            for (int i = 0; i <= 300; i++)
            {
                float y = Detent.Shape(i / 100f, 2.5f);
                Assert.GreaterOrEqual(y, last - 1e-4f);
                last = y;
            }
        }

        [Test]
        public void Detent_StrengthOneFollowsTheHand()
        {
            Assert.AreEqual(1.3f, Detent.Shape(1.3f, 1f), 1e-5f);
        }

        [Test]
        public void EndStop_KnocksOnce_UntilItComesBack()
        {
            var stop = new EndStop();
            stop.Reset(0f, -135f, 135f);
            Assert.AreEqual(0f, stop.Step(100f, 200f, -135f, 135f, 8f, 300f));
            Assert.Greater(stop.Step(135f, 200f, -135f, 135f, 8f, 300f), 0f);
            Assert.AreEqual(0f, stop.Step(135f, 0f, -135f, 135f, 8f, 300f));
            stop.Step(130f, -10f, -135f, 135f, 8f, 300f);   // not far enough back
            Assert.AreEqual(0f, stop.Step(135f, 10f, -135f, 135f, 8f, 300f));
            stop.Step(120f, -10f, -135f, 135f, 8f, 300f);
            Assert.Greater(stop.Step(135f, 10f, -135f, 135f, 8f, 300f), 0f);
        }

        [Test]
        public void EndStop_FasterHitsHarder_AndAStartAtTheEndIsSilent()
        {
            var a = new EndStop();
            var b = new EndStop();
            Assert.Greater(a.Step(1f, 4f, -1f, 1f, 0.1f, 5f), b.Step(1f, 1.5f, -1f, 1f, 0.1f, 5f));
            var c = new EndStop();
            c.Reset(0f, 0f, 3f);
            Assert.AreEqual(0f, c.Step(0f, 0f, 0f, 3f, 0.2f, 5f));
        }

        [Test]
        public void LampGlow_IsTheSameAt30And144FramesPerSecond()
        {
            float a = 0f, b = 0f;
            for (int i = 0; i < 30; i++) a = LampGlow.Step(a, true, 2f, 4f, 1f / 30f);
            for (int i = 0; i < 144; i++) b = LampGlow.Step(b, true, 2f, 4f, 1f / 144f);
            Assert.AreEqual(a, b, 0.001f);
        }

        [Test]
        public void LampGlow_WithoutTimesSwitchesAtOnce()
        {
            Assert.AreEqual(1f, LampGlow.Step(0f, true, 0f, 0f, 0.016f));
            Assert.AreEqual(0f, LampGlow.Step(1f, false, 0f, 0f, 0.016f));
        }
    }
}
