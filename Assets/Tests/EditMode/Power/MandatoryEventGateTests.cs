using NUnit.Framework;
using UnderPressure.Events.Logic;

namespace UnderPressure.Power.Tests
{
    /// <summary>Mandatory event spacing rule. MAIN_GDD › Zorunlu eventler.</summary>
    public class MandatoryEventGateTests
    {
        [Test]
        public void NewGate_AllowsFirstEventImmediately()
        {
            var gate = new MandatoryEventGate(60d);

            Assert.IsFalse(gate.HasBegun);
            Assert.IsNull(gate.LastEventId);
            Assert.IsTrue(gate.CanBegin(0d));
            Assert.AreEqual(0d, gate.SecondsUntilAllowed(0d));
            Assert.AreEqual(60d, gate.MinGapSeconds);
        }

        [Test]
        public void NegativeGap_ClampsToZero()
        {
            var gate = new MandatoryEventGate(-5d);
            Assert.AreEqual(0d, gate.MinGapSeconds);
            gate.MarkBegun("a", 10d);
            Assert.IsTrue(gate.CanBegin(10d));
        }

        [Test]
        public void TryBegin_RecordsEvent()
        {
            var gate = new MandatoryEventGate(60d);

            Assert.IsTrue(gate.TryBegin("radio", 12.5d));

            Assert.IsTrue(gate.HasBegun);
            Assert.AreEqual(12.5d, gate.LastBeginTime);
            Assert.AreEqual("radio", gate.LastEventId);
        }

        [Test]
        public void TwoEventsCloseTogether_SecondIsRefused()
        {
            var gate = new MandatoryEventGate(60d);
            Assert.IsTrue(gate.TryBegin("radio", 100d));

            Assert.IsFalse(gate.TryBegin("power", 130d));

            Assert.AreEqual("radio", gate.LastEventId, "refused start records nothing");
            Assert.AreEqual(100d, gate.LastBeginTime);
        }

        [Test]
        public void WaitingFullGap_AllowsNextEvent()
        {
            var gate = new MandatoryEventGate(60d);
            gate.TryBegin("radio", 100d);

            Assert.IsFalse(gate.CanBegin(159.999d));
            Assert.IsTrue(gate.CanBegin(160d));
            Assert.IsTrue(gate.TryBegin("power", 160d));
            Assert.AreEqual("power", gate.LastEventId);
        }

        [Test]
        public void SecondsUntilAllowed_CountsDownToZero()
        {
            var gate = new MandatoryEventGate(60d);
            gate.TryBegin("radio", 100d);

            Assert.AreEqual(60d, gate.SecondsUntilAllowed(100d), 1e-9);
            Assert.AreEqual(15d, gate.SecondsUntilAllowed(145d), 1e-9);
            Assert.AreEqual(0d, gate.SecondsUntilAllowed(160d));
            Assert.AreEqual(0d, gate.SecondsUntilAllowed(500d));
        }

        [Test]
        public void MarkBegun_ForcedStartRecordsEvenInsideGap()
        {
            var gate = new MandatoryEventGate(60d);
            gate.TryBegin("radio", 100d);

            gate.MarkBegun("power", 110d);

            Assert.AreEqual("power", gate.LastEventId);
            Assert.AreEqual(110d, gate.LastBeginTime);
            Assert.IsFalse(gate.CanBegin(165d), "forced start restarts the gap");
            Assert.IsTrue(gate.CanBegin(170d));
        }

        [Test]
        public void RunningEvent_BlocksOthersUntilItEnds()
        {
            var gate = new MandatoryEventGate(60d, 20d, 20d);
            gate.TryBegin("power", 100d);
            gate.SetActive("power", true, 100d);

            Assert.IsFalse(gate.CanBegin(400d, "wire"), "the outage is still running");
            Assert.IsTrue(gate.CanBegin(400d, "power"), "an event does not block itself");

            gate.SetActive("power", false, 400d);
            Assert.AreEqual(400d, gate.LastEndTime);
            Assert.AreEqual(0, gate.ActiveCount);
        }

        [Test]
        public void AfterRunningEventEnds_CalmMustPassBeforeNext()
        {
            var gate = new MandatoryEventGate(60d, 20d, 20d);
            gate.TryBegin("power", 100d);
            gate.SetActive("power", true, 100d);
            gate.SetActive("power", false, 300d);

            Assert.IsFalse(gate.CanBegin(319.9d, "wire"));
            Assert.AreEqual(20d, gate.SecondsUntilAllowed(300d, "wire"), 1e-9);
            Assert.IsTrue(gate.TryBegin("wire", 320d));
        }

        [Test]
        public void Calm_IsDrawnInsideItsRangeAtEveryEnd()
        {
            var gate = new MandatoryEventGate(0d, 15d, 35d, seed: 7);
            double min = double.MaxValue, max = double.MinValue;
            for (int i = 0; i < 200; i++)
            {
                gate.SetActive("wave", true, i * 100d);
                gate.SetActive("wave", false, i * 100d + 10d);
                min = System.Math.Min(min, gate.CurrentCalm);
                max = System.Math.Max(max, gate.CurrentCalm);
            }
            Assert.GreaterOrEqual(min, 15d);
            Assert.LessOrEqual(max, 35d);
            Assert.Greater(max - min, 10d, "the calm varies, it is not one fixed value");
        }

        [Test]
        public void TwoRunningEvents_CalmStartsOnlyWhenBothEnd()
        {
            var gate = new MandatoryEventGate(0d, 10d, 10d);
            gate.SetActive("power", true, 0d);
            gate.SetActive("wire", true, 5d);
            gate.SetActive("power", false, 50d);

            Assert.IsTrue(double.IsNaN(gate.LastEndTime), "the wire fault still runs");
            Assert.IsFalse(gate.CanBegin(100d, "radio"));

            gate.SetActive("wire", false, 120d);
            Assert.IsFalse(gate.CanBegin(129d, "radio"));
            Assert.IsTrue(gate.CanBegin(130d, "radio"));
        }

        [Test]
        public void RepeatedSetActive_IsIgnored()
        {
            var gate = new MandatoryEventGate(0d, 10d, 10d);
            gate.SetActive("wave", false, 5d);
            Assert.IsTrue(double.IsNaN(gate.LastEndTime), "ending an event that never ran records nothing");
            gate.SetActive("wave", true, 10d);
            gate.SetActive("wave", true, 11d);
            Assert.AreEqual(1, gate.ActiveCount);
        }
    }
}
