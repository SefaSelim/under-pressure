using System;
using NUnit.Framework;
using UnderPressure.Radio.Logic;

namespace UnderPressure.Radio.Tests
{
    /// <summary>MorseCode / MorseTimeline. MAIN_GDD › Radyo ve sonar.</summary>
    public class MorseCodeTests
    {
        // SOLARK = ... --- .-.. .- .-. -.-  (3+3+4+2+3+3 = 18 marks)
        static readonly bool[] SolarkDashes =
        {
            false, false, false,        // S
            true, true, true,           // O
            false, true, false, false,  // L
            false, true,                // A
            false, true, false,         // R
            true, false, true,          // K
        };

        // Per letter (marks + symbol gaps): S 5, O 11, L 9, A 5, R 7, K 9 = 46; 5 letter gaps x4 = 20; word gap 10.
        const int SolarkLoopUnits = 76;

        static MorseTimeline Solark() => MorseCode.BuildTimeline("SOLARK", MorseTiming.Default);

        [TestCase('S', "...")]
        [TestCase('O', "---")]
        [TestCase('L', ".-..")]
        [TestCase('A', ".-")]
        [TestCase('R', ".-.")]
        [TestCase('K', "-.-")]
        [TestCase('s', "...")]
        [TestCase('k', "-.-")]
        public void Pattern_ReturnsInternationalMorse(char c, string expected)
        {
            Assert.AreEqual(expected, MorseCode.Pattern(c));
        }

        [TestCase('1')]
        [TestCase(' ')]
        [TestCase('Ş')]
        [TestCase('Ğ')]
        public void Pattern_ReturnsNullOutsideAToZ(char c)
        {
            Assert.IsNull(MorseCode.Pattern(c));
        }

        [Test]
        public void MorseTimingDefault_HasExpectedValues()
        {
            MorseTiming t = MorseTiming.Default;
            Assert.AreEqual(1, t.dotUnits);
            Assert.AreEqual(3, t.dashUnits);
            Assert.AreEqual(1, t.symbolGapUnits);
            Assert.AreEqual(4, t.letterGapUnits);
            Assert.AreEqual(10, t.wordGapUnits);
        }

        [Test]
        public void Solark_HasOneMarkPerSymbol()
        {
            Assert.AreEqual(SolarkDashes.Length, Solark().Marks.Count);
            Assert.AreEqual(18, Solark().Marks.Count);
        }

        [Test]
        public void Solark_MarksDashFlagsInOrder()
        {
            MorseTimeline tl = Solark();
            for (int i = 0; i < SolarkDashes.Length; i++)
            {
                Assert.AreEqual(SolarkDashes[i], tl.Marks[i].IsDash, $"mark {i}");
                Assert.AreEqual(SolarkDashes[i] ? 3 : 1, tl.Marks[i].LengthUnits, $"mark {i} length");
            }
        }

        [Test]
        public void Solark_LoopUnitsExact()
        {
            Assert.AreEqual(SolarkLoopUnits, Solark().LoopUnits);
        }

        [Test]
        public void Solark_WordAndLetterStarts()
        {
            MorseTimeline tl = Solark();
            Assert.AreEqual("SOLARK", tl.Word);
            CollectionAssert.AreEqual(new[] { 0, 9, 24, 37, 46, 57 }, tl.LetterStarts);
            Assert.AreEqual(SolarkLoopUnits - 10, tl.Marks[tl.Marks.Count - 1].EndUnit);
        }

        [Test]
        public void Solark_LetterGapLongerThanSymbolGap()
        {
            MorseTimeline tl = Solark();
            int letterChanges = 0;
            for (int i = 0; i + 1 < tl.Marks.Count; i++)
            {
                MorseMark a = tl.Marks[i], b = tl.Marks[i + 1];
                int gap = b.StartUnit - a.EndUnit;
                if (a.LetterIndex != b.LetterIndex)
                {
                    letterChanges++;
                    Assert.AreEqual(4, gap, $"letter gap after mark {i}");
                    Assert.Greater(gap, 1);
                }
                else
                {
                    Assert.AreEqual(1, gap, $"symbol gap after mark {i}");
                }
            }
            Assert.AreEqual(5, letterChanges);
        }

        [Test]
        public void Lowercase_BuildsSameTimeline()
        {
            MorseTimeline lower = MorseCode.BuildTimeline("solark", MorseTiming.Default);
            Assert.AreEqual("SOLARK", lower.Word);
            Assert.AreEqual(SolarkLoopUnits, lower.LoopUnits);
        }

        [Test]
        public void MarkAt_FindsMarksAndGaps()
        {
            MorseTimeline tl = Solark();
            Assert.AreEqual(0, tl.MarkAt(0.0));
            Assert.AreEqual(0, tl.MarkAt(0.5));
            Assert.AreEqual(-1, tl.MarkAt(1.5));   // symbol gap inside S
            Assert.AreEqual(1, tl.MarkAt(2.0));
            Assert.AreEqual(-1, tl.MarkAt(7.0));   // letter gap S -> O
            Assert.AreEqual(3, tl.MarkAt(10.0));   // first dash of O [9,12)
            Assert.AreEqual(-1, tl.MarkAt(70.0));  // word gap
            Assert.IsFalse(tl.IsOnAt(70.0));
            Assert.IsTrue(tl.IsOnAt(0.5));
        }

        [Test]
        public void MarkAt_WrapsAroundLoop()
        {
            MorseTimeline tl = Solark();
            Assert.AreEqual(0, tl.MarkAt(SolarkLoopUnits + 0.5));
            Assert.AreEqual(0, tl.MarkAt(3 * SolarkLoopUnits + 0.5));
            Assert.AreEqual(3, tl.MarkAt(SolarkLoopUnits + 10.0));
            Assert.AreEqual(-1, tl.MarkAt(SolarkLoopUnits + 1.5));
            Assert.AreEqual(0, tl.MarkAt(-SolarkLoopUnits + 0.5));
            Assert.AreEqual(-1, tl.MarkAt(-0.5)); // = 75.5, word gap
        }

        [TestCase("ŞAKA")]
        [TestCase("")]
        [TestCase("SO LARK")]
        [TestCase(null)]
        public void BuildTimeline_ThrowsForNonEncodable(string word)
        {
            Assert.Throws<ArgumentException>(() => MorseCode.BuildTimeline(word, MorseTiming.Default));
        }

        [Test]
        public void IsEncodable_TrueOnlyForAToZWords()
        {
            Assert.IsTrue(MorseCode.IsEncodable("SOLARK"));
            Assert.IsTrue(MorseCode.IsEncodable("dalga"));
            Assert.IsFalse(MorseCode.IsEncodable("ŞAKA"));
            Assert.IsFalse(MorseCode.IsEncodable(""));
            Assert.IsFalse(MorseCode.IsEncodable(null));
        }

        [Test]
        public void Sanitized_KeepsGapsOrdered()
        {
            MorseTiming t = new MorseTiming().Sanitized();
            Assert.GreaterOrEqual(t.dotUnits, 1);
            Assert.Greater(t.dashUnits, t.dotUnits);
            Assert.Greater(t.letterGapUnits, t.symbolGapUnits);
            Assert.Greater(t.wordGapUnits, t.letterGapUnits);
        }
    }
}
