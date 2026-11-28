using System;
using NUnit.Framework;
using UnderPressure.Radio.Logic;

namespace UnderPressure.Radio.Tests
{
    /// <summary>RadioTarget / RadioRanges. MAIN_GDD › Radyo ve sonar.</summary>
    public class RadioTargetTests
    {
        [TestCase(98, 176, "98.176")]
        [TestCase(0, 0, "0.000")]
        [TestCase(100, 200, "100.200")]
        [TestCase(5, 7, "5.007")]
        public void FormatFrequency_WholeDotThreeDigits(int whole, int frac, string expected)
        {
            Assert.AreEqual(expected, RadioTarget.FormatFrequency(whole, frac));
            Assert.AreEqual(expected, new RadioTarget(whole, frac, RadioDirection.North).FormatFrequency());
        }

        [Test]
        public void Matches_RequiresBothKnobsAndDirectionExactly()
        {
            var t = new RadioTarget(98, 176, RadioDirection.East);

            Assert.IsTrue(t.Matches(98, 176, RadioDirection.East));
            Assert.IsFalse(t.Matches(97, 176, RadioDirection.East));
            Assert.IsFalse(t.Matches(99, 176, RadioDirection.East));
            Assert.IsFalse(t.Matches(98, 175, RadioDirection.East));
            Assert.IsFalse(t.Matches(98, 177, RadioDirection.East));
            Assert.IsFalse(t.Matches(98, 176, RadioDirection.North));
            Assert.IsFalse(t.Matches(98, 176, RadioDirection.None));
        }

        [Test]
        public void Matches_NeverTrueForNoneTarget()
        {
            var t = new RadioTarget(50, 100, RadioDirection.None);
            Assert.IsFalse(t.Matches(50, 100, RadioDirection.None));
            Assert.IsTrue(t.FrequencyMatches(50, 100));
        }

        [Test]
        public void Random_StaysInsideTargetRanges()
        {
            RadioRanges r = RadioRanges.Default;
            var rng = new System.Random(12345);
            RadioTarget? previous = null;
            for (int i = 0; i < 500; i++)
            {
                RadioTarget t = RadioTarget.Random(rng, r, previous);
                Assert.That(t.Whole, Is.InRange(r.targetWholeMin, r.targetWholeMax), $"draw {i} whole");
                Assert.That(t.Frac, Is.InRange(r.targetFracMin, r.targetFracMax), $"draw {i} frac");
                Assert.That((int)t.Direction, Is.InRange(1, 4), $"draw {i} direction");
                previous = t;
            }
        }

        [Test]
        public void Random_DiffersFromPreviousByMinWholeChangeAndDirection()
        {
            RadioRanges r = RadioRanges.Default;
            var rng = new System.Random(777);
            RadioTarget previous = RadioTarget.Random(rng, r, null);
            for (int i = 0; i < 500; i++)
            {
                RadioTarget t = RadioTarget.Random(rng, r, previous);
                Assert.GreaterOrEqual(Math.Abs(t.Whole - previous.Whole), r.minWholeChange, $"draw {i}: {previous} -> {t}");
                Assert.AreNotEqual(previous.Direction, t.Direction, $"draw {i}: {previous} -> {t}");
                previous = t;
            }
        }

        [Test]
        public void Random_ThrowsWithoutRng()
        {
            Assert.Throws<ArgumentNullException>(() => RadioTarget.Random(null, RadioRanges.Default, null));
        }

        [Test]
        public void Random_SameSeedSameResult()
        {
            RadioTarget a = RadioTarget.Random(new System.Random(42), RadioRanges.Default, null);
            RadioTarget b = RadioTarget.Random(new System.Random(42), RadioRanges.Default, null);
            Assert.AreEqual(a, b);
        }

        [Test]
        public void RadioRanges_ClampToKnobEnds()
        {
            RadioRanges r = RadioRanges.Default;
            Assert.AreEqual(0, r.ClampWhole(-5));
            Assert.AreEqual(100, r.ClampWhole(500));
            Assert.AreEqual(42, r.ClampWhole(42));
            Assert.AreEqual(0, r.ClampFrac(-1));
            Assert.AreEqual(200, r.ClampFrac(999));
            Assert.AreEqual(150, r.ClampFrac(150));
        }

        [Test]
        public void ToString_UsesTurkishDirectionWord()
        {
            Assert.AreEqual("98.176 KUZEY", new RadioTarget(98, 176, RadioDirection.North).ToString());
        }
    }
}
