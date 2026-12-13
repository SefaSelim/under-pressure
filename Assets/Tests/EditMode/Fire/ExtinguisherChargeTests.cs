using NUnit.Framework;
using UnderPressure.Fire.Logic;

namespace UnderPressure.Fire.Tests
{
    public sealed class ExtinguisherChargeTests
    {
        const float Drain = 8f, Fill = 20f;

        static float After(float charge, ExtinguisherPlace place, bool spraying, double seconds) =>
            ExtinguisherCharge.At(charge, ExtinguisherCharge.Rate(place, spraying, Drain, Fill), seconds);

        [Test]
        public void FullBottle_IsEmptyAfterEightSeconds()
        {
            Assert.Greater(After(1f, ExtinguisherPlace.Carried, true, 7.9), 0f);
            Assert.AreEqual(0f, After(1f, ExtinguisherPlace.Carried, true, 8.0), 1e-5f);
        }

        [Test]
        public void EmptyBottle_IsFullAfterTwentySeconds()
        {
            Assert.Less(After(0f, ExtinguisherPlace.Station, false, 19.9), 1f);
            Assert.AreEqual(1f, After(0f, ExtinguisherPlace.Station, false, 20.0), 1e-5f);
        }

        [Test]
        public void HalfUse_KeepsThePercentage()
        {
            float sprayed = After(1f, ExtinguisherPlace.Carried, true, 2.0);
            Assert.AreEqual(0.75f, sprayed, 1e-5f);
            float refilled = After(sprayed, ExtinguisherPlace.Station, false, 4.0);
            Assert.AreEqual(0.95f, refilled, 1e-5f);
        }

        [Test]
        public void CarriedButNotSprayed_AndOnTheFloor_NothingChanges()
        {
            Assert.AreEqual(0.4f, After(0.4f, ExtinguisherPlace.Carried, false, 60.0), 1e-5f);
            Assert.AreEqual(0.4f, After(0.4f, ExtinguisherPlace.Floor, false, 60.0), 1e-5f);
            Assert.AreEqual(0.4f, After(0.4f, ExtinguisherPlace.Floor, true, 60.0), 1e-5f);
        }

        [Test]
        public void ChargeNeverLeavesZeroToOne()
        {
            Assert.AreEqual(0f, After(0.1f, ExtinguisherPlace.Carried, true, 1000.0));
            Assert.AreEqual(1f, After(0.9f, ExtinguisherPlace.Station, false, 1000.0));
        }

        [Test]
        public void TimeBeforeTheStamp_IsIgnored()
        {
            // a client's clock can be a few ms behind the server's stamp
            Assert.AreEqual(0.5f, After(0.5f, ExtinguisherPlace.Carried, true, -0.05));
        }

        [Test]
        public void Flow_IsFullUntilTheLastFifth_ThenCoughs_ThenNothing()
        {
            Assert.AreEqual(1f, ExtinguisherCharge.Flow(1f, 3.3));
            Assert.AreEqual(1f, ExtinguisherCharge.Flow(0.2f, 3.3));
            Assert.AreEqual(0f, ExtinguisherCharge.Flow(0f, 3.3));

            float weakest = 1f, strongest = 0f;
            for (int i = 0; i < 200; i++)
            {
                float f = ExtinguisherCharge.Flow(0.08f, i * 0.02);
                weakest = System.Math.Min(weakest, f);
                strongest = System.Math.Max(strongest, f);
            }
            Assert.Less(weakest, 0.2f, "coughs: the jet breaks off");
            Assert.Greater(strongest, 0.5f, "and comes back");
            Assert.Less(strongest, 1f, "never at full pressure again");
        }
    }
}
