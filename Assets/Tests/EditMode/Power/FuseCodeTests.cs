using System;
using NUnit.Framework;
using UnderPressure.Power.Logic;

namespace UnderPressure.Power.Tests
{
    /// <summary>Fuse labels Z1..F5. MAIN_GDD › Elektrik kesintisi.</summary>
    public class FuseCodeTests
    {
        [Test]
        public void IndexRoundTrip_AllTwentyCodes()
        {
            for (int i = 0; i < FuseCode.Count; i++)
            {
                FuseCode c = FuseCode.FromIndex(i);
                Assert.AreEqual(i, c.Index);
                Assert.IsTrue(FuseCode.TryParse(c.ToString(), out FuseCode parsed), c.ToString());
                Assert.AreEqual(c, parsed);
            }
        }

        [Test]
        public void Index_FollowsLetterThenDigitOrder()
        {
            Assert.AreEqual(0, new FuseCode(FuseLetter.Z, 1).Index);
            Assert.AreEqual(4, new FuseCode(FuseLetter.Z, 5).Index);
            Assert.AreEqual(5, new FuseCode(FuseLetter.S, 1).Index);
            Assert.AreEqual(12, new FuseCode(FuseLetter.A, 3).Index);
            Assert.AreEqual(19, new FuseCode(FuseLetter.F, 5).Index);
        }

        [Test]
        public void Default_IsZ1WithIndexZero()
        {
            FuseCode c = default;
            Assert.AreEqual(0, c.Index);
            Assert.AreEqual("Z1", c.ToString());
            Assert.AreEqual(c, FuseCode.FromIndex(0));
        }

        [Test]
        public void ToString_IsLetterThenDigit()
        {
            Assert.AreEqual("Z3", new FuseCode(FuseLetter.Z, 3).ToString());
            Assert.AreEqual("F5", new FuseCode(FuseLetter.F, 5).ToString());
        }

        [Test]
        public void TryParse_IsCaseInsensitiveAndTrims()
        {
            Assert.IsTrue(FuseCode.TryParse("  a4 ", out FuseCode c));
            Assert.AreEqual(new FuseCode(FuseLetter.A, 4), c);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("Z")]
        [TestCase("Z0")]
        [TestCase("Z6")]
        [TestCase("X3")]
        [TestCase("Z33")]
        [TestCase("3Z")]
        public void TryParse_InvalidText_ReturnsFalse(string text)
        {
            Assert.IsFalse(FuseCode.TryParse(text, out _));
        }

        [Test]
        public void Constructor_DigitOutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new FuseCode(FuseLetter.Z, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new FuseCode(FuseLetter.S, 6));
        }

        [Test]
        public void FromIndex_OutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FuseCode.FromIndex(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => FuseCode.FromIndex(20));
        }

        [Test]
        public void Equality_OperatorsAndHash()
        {
            var a = new FuseCode(FuseLetter.S, 2);
            var b = FuseCode.FromIndex(6);
            var c = new FuseCode(FuseLetter.S, 3);

            Assert.IsTrue(a == b);
            Assert.IsFalse(a != b);
            Assert.IsTrue(a != c);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsTrue(a.Equals((object)b));
        }
    }
}
