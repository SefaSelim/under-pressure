using System;
using NUnit.Framework;
using UnderPressure.Radio.Logic;

namespace UnderPressure.Radio.Tests
{
    /// <summary>WordRotation. MAIN_GDD › Radyo ve sonar: first word SOLARK, then never the same twice in a row.</summary>
    public class WordRotationTests
    {
        static readonly string[] Words = { "SOLARK", "DALGA", "KUTUP", "RADAR", "TAYFA", "ROTOR" };

        [Test]
        public void Current_StartsWithFirstListWord()
        {
            var rot = new WordRotation(Words, new System.Random(1));
            Assert.AreEqual("SOLARK", rot.Current);
        }

        [Test]
        public void Next_NeverRepeatsCurrent()
        {
            var rot = new WordRotation(Words, new System.Random(2024));
            for (int i = 0; i < 200; i++)
            {
                string before = rot.Current;
                string after = rot.Next();
                Assert.AreNotEqual(before, after, $"call {i}");
                Assert.AreEqual(after, rot.Current);
            }
        }

        [Test]
        public void Next_NeverReturnsFirstWordWhenTwoOrMoreOthers()
        {
            var rot = new WordRotation(Words, new System.Random(99));
            for (int i = 0; i < 200; i++)
                Assert.AreNotEqual("SOLARK", rot.Next(), $"call {i}");
        }

        [Test]
        public void Next_WithOneOtherWord_Alternates()
        {
            var rot = new WordRotation(new[] { "SOLARK", "DALGA" }, new System.Random(3));
            Assert.AreEqual("DALGA", rot.Next());
            Assert.AreEqual("SOLARK", rot.Next());
            Assert.AreEqual("DALGA", rot.Next());
        }

        [Test]
        public void Next_WithSingleWord_KeepsIt()
        {
            var rot = new WordRotation(new[] { "SOLARK" }, new System.Random(3));
            Assert.AreEqual("SOLARK", rot.Next());
        }

        [Test]
        public void Constructor_FiltersNonAToZWordsAndNormalises()
        {
            var rot = new WordRotation(new[] { "ŞAKA", "solark", "AB1", null, "", "  dalga ", "İZ", "KUTUP" },
                new System.Random(5));
            CollectionAssert.AreEqual(new[] { "SOLARK", "DALGA", "KUTUP" }, rot.Words);
            Assert.AreEqual("SOLARK", rot.Current);
        }

        [Test]
        public void Constructor_ThrowsWithoutAnyValidWord()
        {
            Assert.Throws<ArgumentException>(() => new WordRotation(new[] { "ŞAKA", "123" }, new System.Random(1)));
            Assert.Throws<ArgumentException>(() => new WordRotation(null, new System.Random(1)));
        }

        [Test]
        public void Constructor_ThrowsWithoutRng()
        {
            Assert.Throws<ArgumentNullException>(() => new WordRotation(Words, null));
        }
    }
}
