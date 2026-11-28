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
    }
}
