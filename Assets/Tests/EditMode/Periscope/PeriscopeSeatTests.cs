using NUnit.Framework;
using UnderPressure.Periscope.Logic;

namespace UnderPressure.Periscope.Tests
{
    /// <summary>MAIN_GDD › Periskop: one user at a time ("dolu" for the other), 360° turn, only the user turns it.</summary>
    public sealed class PeriscopeSeatTests
    {
        [Test]
        public void FreeAtStart()
        {
            var s = new PeriscopeSeat();
            Assert.That(s.Free, Is.True);
            Assert.That(s.User, Is.EqualTo(0u));
            Assert.That(s.Yaw, Is.EqualTo(0f));
        }

        [Test]
        public void FirstPlayerGetsIt_SecondIsBusy()
        {
            var s = new PeriscopeSeat();
            Assert.That(s.TryUse(7), Is.EqualTo(PeriscopeUseResult.Accepted));
            Assert.That(s.TryUse(9), Is.EqualTo(PeriscopeUseResult.Busy));
            Assert.That(s.User, Is.EqualTo(7u));
        }

        [Test]
        public void RepeatRequestIsHarmless()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            Assert.That(s.TryUse(7), Is.EqualTo(PeriscopeUseResult.AlreadyUsing));
            Assert.That(s.User, Is.EqualTo(7u));
        }

        [Test]
        public void NobodyCannotUse()
        {
            var s = new PeriscopeSeat();
            Assert.That(s.TryUse(0), Is.EqualTo(PeriscopeUseResult.NoPlayer));
            Assert.That(s.Free, Is.True);
        }

        [Test]
        public void OnlyTheUserLeaves_ThenTheOtherCanUse()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            Assert.That(s.Leave(9), Is.False);
            Assert.That(s.User, Is.EqualTo(7u));
            Assert.That(s.Leave(7), Is.True);
            Assert.That(s.Free, Is.True);
            Assert.That(s.TryUse(9), Is.EqualTo(PeriscopeUseResult.Accepted));
        }

        [Test]
        public void ReleaseFreesItForAnyone()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            s.Release();
            Assert.That(s.Free, Is.True);
        }

        [Test]
        public void OnlyTheUserTurnsIt()
        {
            var s = new PeriscopeSeat();
            Assert.That(s.SetYaw(7, 40f), Is.False, "nobody uses it yet");
            s.TryUse(7);
            Assert.That(s.SetYaw(9, 90f), Is.False);
            Assert.That(s.SetYaw(7, 40f), Is.True);
            Assert.That(s.Yaw, Is.EqualTo(40f));
        }

        [Test]
        public void TurnsAFullCircle()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            s.SetYaw(7, 370f);
            Assert.That(s.Yaw, Is.EqualTo(10f).Within(1e-4f));
            s.SetYaw(7, -30f);
            Assert.That(s.Yaw, Is.EqualTo(330f).Within(1e-4f));
            s.SetYaw(7, 180f);
            Assert.That(s.Yaw, Is.EqualTo(180f).Within(1e-4f), "looking aft is allowed (the propeller)");
        }

        [Test]
        public void BadYawIsIgnored()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            s.SetYaw(7, 25f);
            Assert.That(s.SetYaw(7, float.NaN), Is.False);
            Assert.That(s.SetYaw(7, float.PositiveInfinity), Is.False);
            Assert.That(s.Yaw, Is.EqualTo(25f));
        }

        [Test]
        public void YawKeptAfterLeaving()
        {
            var s = new PeriscopeSeat();
            s.TryUse(7);
            s.SetYaw(7, 200f);
            s.Leave(7);
            Assert.That(s.Yaw, Is.EqualTo(200f), "the periscope stays where it was turned");
        }

        [TestCase(0f, 0f)]
        [TestCase(360f, 0f)]
        [TestCase(720.5f, 0.5f)]
        [TestCase(-0.5f, 359.5f)]
        [TestCase(-720f, 0f)]
        public void Wrap(float input, float expected)
        {
            Assert.That(PeriscopeSeat.Wrap(input), Is.EqualTo(expected).Within(1e-3f));
        }

        [TestCase(350f, 10f, 20f)]
        [TestCase(10f, 350f, -20f)]
        [TestCase(0f, 180f, 180f)]
        [TestCase(90f, 90f, 0f)]
        public void DeltaIsTheShortWay(float from, float to, float expected)
        {
            Assert.That(PeriscopeSeat.Delta(from, to), Is.EqualTo(expected).Within(1e-3f));
        }

        [Test]
        public void FollowGoesTheShortWayAndArrives()
        {
            float a = 359f;
            a = PeriscopeSeat.Follow(a, 1f, 10f, 0.05f);
            Assert.That(PeriscopeSeat.Delta(359f, a), Is.GreaterThan(0f).And.LessThan(2f), "crosses 0°, not back through 180°");
            for (int i = 0; i < 200; i++)
                a = PeriscopeSeat.Follow(a, 1f, 10f, 0.05f);
            Assert.That(PeriscopeSeat.Delta(a, 1f), Is.EqualTo(0f).Within(1e-3f));
        }
    }
}
