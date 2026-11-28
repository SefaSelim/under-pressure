using System;
using NUnit.Framework;
using UnderPressure.Power.Logic;

namespace UnderPressure.Power.Tests
{
    /// <summary>Fuse-box power outage rules. MAIN_GDD › Elektrik kesintisi.</summary>
    public class FusePuzzleTests
    {
        static FusePuzzle Make(int seed = 1) => new FusePuzzle(new System.Random(seed));

        static FusePuzzle MakeInOutage(int seed = 1)
        {
            FusePuzzle p = Make(seed);
            Assert.IsTrue(p.StartOutage());
            return p;
        }

        static int WrongIndex(FusePuzzle p) => (p.Code.Index + 1) % FuseCode.Count;

        [Test]
        public void New_StartsPoweredAndEmpty()
        {
            FusePuzzle p = Make();

            Assert.IsTrue(p.Powered);
            Assert.AreEqual(0, p.PuzzleId);
            Assert.AreEqual(0, p.LampMask);
            Assert.AreEqual(0, p.LatchedMask);
        }

        [Test]
        public void New_CodeBeforeFirstOutage_IsValidIndex()
        {
            FusePuzzle p = Make();
            Assert.That(p.Code.Index, Is.InRange(0, FuseCode.Count - 1));
        }

        [Test]
        public void Constructor_NullRng_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FusePuzzle(null));
        }

        [Test]
        public void StartOutage_LampCountMatchesDigitAcrossSeeds()
        {
            for (int seed = 0; seed < 500; seed++)
            {
                FusePuzzle p = MakeInOutage(seed);
                Assert.IsFalse(p.Powered);
                Assert.AreEqual(1, p.PuzzleId);
                Assert.AreEqual(p.Code.Digit, FusePuzzle.PopCount(p.LampMask), $"seed {seed}");
                Assert.AreEqual(0, p.LampMask & ~0x1F, $"seed {seed}: mask within 5 lamps");
            }
        }

        [Test]
        public void StartOutage_EveryLampPositionAndCodeOccursAcrossSeeds()
        {
            int positionsSeen = 0;
            int codesSeen = 0;
            bool notTopDown = false;
            for (int seed = 0; seed < 500; seed++)
            {
                FusePuzzle p = MakeInOutage(seed);
                positionsSeen |= p.LampMask;
                codesSeen |= 1 << p.Code.Index;
                int topDown = (1 << p.Code.Digit) - 1;
                if (p.LampMask != topDown)
                    notTopDown = true;
            }
            Assert.AreEqual(0x1F, positionsSeen, "every lamp lights at some point");
            Assert.AreEqual((1 << FuseCode.Count) - 1, codesSeen, "every fuse is the answer at some point");
            Assert.IsTrue(notTopDown, "lit lamps are not always the top ones");
        }

        [Test]
        public void StartOutage_WhileInOutage_ReturnsFalseAndChangesNothing()
        {
            FusePuzzle p = MakeInOutage(7);
            FuseCode code = p.Code;
            byte mask = p.LampMask;

            Assert.IsFalse(p.StartOutage());

            Assert.AreEqual(code, p.Code);
            Assert.AreEqual(mask, p.LampMask);
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void Flip_Correct_LatchesAndRestoresPower()
        {
            FusePuzzle p = MakeInOutage(3);
            FuseCode code = p.Code;

            Assert.AreEqual(FlipResult.Correct, p.Flip(code.Index));

            Assert.IsTrue(p.Powered);
            Assert.AreEqual(0, p.LampMask);
            Assert.AreEqual(1 << code.Index, p.LatchedMask);
            Assert.AreEqual(code, p.Code, "last code kept after power returns");
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void Flip_Wrong_DealsNewPuzzleWithDifferentCode()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FusePuzzle p = MakeInOutage(seed);
                for (int i = 0; i < 20; i++)
                {
                    FuseCode before = p.Code;
                    int idBefore = p.PuzzleId;

                    Assert.AreEqual(FlipResult.Wrong, p.Flip(WrongIndex(p)), $"seed {seed} flip {i}");

                    Assert.IsFalse(p.Powered);
                    Assert.AreNotEqual(before, p.Code, $"seed {seed} flip {i}");
                    Assert.AreEqual(idBefore + 1, p.PuzzleId);
                    Assert.AreEqual(p.Code.Digit, FusePuzzle.PopCount(p.LampMask));
                    Assert.AreEqual(0, p.LatchedMask, "wrong levers do not latch");
                }
            }
        }

        [Test]
        public void Flip_WhilePowered_Ignored()
        {
            FusePuzzle p = Make();
            for (int i = 0; i < FuseCode.Count; i++)
                Assert.AreEqual(FlipResult.Ignored, p.Flip(i));
            Assert.IsTrue(p.Powered);
            Assert.AreEqual(0, p.PuzzleId);
        }

        [Test]
        public void Flip_OutOfRange_Ignored()
        {
            FusePuzzle p = MakeInOutage();
            FuseCode code = p.Code;

            Assert.AreEqual(FlipResult.Ignored, p.Flip(-1));
            Assert.AreEqual(FlipResult.Ignored, p.Flip(20));

            Assert.AreEqual(code, p.Code);
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void Flip_LatchedLeverAfterPowerReturns_Ignored()
        {
            // StartOutage releases every lever, so a latched lever can only be met while powered.
            FusePuzzle p = MakeInOutage(5);
            int latched = p.Code.Index;
            p.Flip(latched);

            Assert.AreEqual(FlipResult.Ignored, p.Flip(latched));
            Assert.AreEqual(1 << latched, p.LatchedMask);
        }

        [Test]
        public void StartOutage_ReleasesLatchedLevers()
        {
            FusePuzzle p = MakeInOutage(9);
            p.Flip(p.Code.Index);
            Assert.AreNotEqual(0, p.LatchedMask);

            Assert.IsTrue(p.StartOutage());

            Assert.AreEqual(0, p.LatchedMask);
            Assert.IsFalse(p.Powered);
            Assert.AreEqual(2, p.PuzzleId);
        }

        [Test]
        public void StartOutage_NewCodeDiffersFromPreviousOutage()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FusePuzzle p = MakeInOutage(seed);
                for (int i = 0; i < 10; i++)
                {
                    FuseCode before = p.Code;
                    p.Flip(before.Index);
                    p.StartOutage();
                    Assert.AreNotEqual(before, p.Code, $"seed {seed} outage {i}");
                }
            }
        }

        [Test]
        public void RandomMask_ExactCountAndAllSubsetsOccur()
        {
            var rng = new System.Random(42);
            for (int lit = 0; lit <= 5; lit++)
            {
                var seen = new bool[32];
                for (int i = 0; i < 2000; i++)
                {
                    byte m = FusePuzzle.RandomMask(rng, lit);
                    Assert.AreEqual(lit, FusePuzzle.PopCount(m));
                    Assert.AreEqual(0, m & ~0x1F);
                    seen[m] = true;
                }
                for (int m = 0; m < 32; m++)
                    if (FusePuzzle.PopCount(m) == lit)
                        Assert.IsTrue(seen[m], $"subset {Convert.ToString(m, 2)} with {lit} lit never chosen");
            }
        }

        [Test]
        public void RandomMask_InvalidCount_Throws()
        {
            var rng = new System.Random(1);
            Assert.Throws<ArgumentOutOfRangeException>(() => FusePuzzle.RandomMask(rng, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => FusePuzzle.RandomMask(rng, 6));
        }

        [Test]
        public void PopCount_CountsBits()
        {
            Assert.AreEqual(0, FusePuzzle.PopCount(0));
            Assert.AreEqual(1, FusePuzzle.PopCount(0b10000));
            Assert.AreEqual(3, FusePuzzle.PopCount(0b10101));
            Assert.AreEqual(5, FusePuzzle.PopCount(0x1F));
            Assert.AreEqual(32, FusePuzzle.PopCount(-1));
        }
    }
}
