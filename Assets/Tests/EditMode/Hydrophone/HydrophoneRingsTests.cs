using NUnit.Framework;
using UnderPressure.Hydrophone.Logic;

namespace UnderPressure.Hydrophone.Tests
{
    public sealed class HydrophoneRingsTests
    {
        [TestCase(0f, 0)]
        [TestCase(149.9f, 0)]
        [TestCase(150f, 1)]
        [TestCase(260f, 2)]
        [TestCase(500f, 3)]
        [TestCase(999f, 4)]
        [TestCase(1000f, -1)]
        [TestCase(-1f, -1)]
        public void RingOf_UsesTheFiveRings(float d, int ring) => Assert.AreEqual(ring, HydrophoneRings.RingOf(d));

        [Test]
        public void AnyIn_FindsOnlyTheSelectedRing()
        {
            float[] subs = { 104f, 620f };
            Assert.IsTrue(HydrophoneRings.AnyIn(0, subs));
            Assert.IsFalse(HydrophoneRings.AnyIn(1, subs));
            Assert.IsTrue(HydrophoneRings.AnyIn(3, subs));
            Assert.IsFalse(HydrophoneRings.AnyIn(4, subs));
            Assert.IsFalse(HydrophoneRings.AnyIn(0, new float[0]));
            Assert.IsFalse(HydrophoneRings.AnyIn(7, subs));
        }

        [Test]
        public void Step_MovesOneRingAndStopsAtTheEnds()
        {
            Assert.AreEqual(1, HydrophoneRings.Step(0, 3));
            Assert.AreEqual(0, HydrophoneRings.Step(0, -1));
            Assert.AreEqual(4, HydrophoneRings.Step(4, 1));
            Assert.AreEqual(2, HydrophoneRings.Step(2, 0));
        }

        [Test]
        public void Label_ReadsInMetres() => Assert.AreEqual("250–500 m", HydrophoneRings.Label(2));
    }
}
