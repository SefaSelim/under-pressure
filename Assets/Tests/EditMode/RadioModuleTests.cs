using System;
using NUnit.Framework;
using UnderPressure.Radio.Logic;

namespace UnderPressure.Radio.Tests
{
    /// <summary>RadioModule state machine. MAIN_GDD › Radyo ve sonar.</summary>
    public class RadioModuleTests
    {
        static readonly string[] Words = { "SOLARK", "DALGA", "KUTUP", "RADAR", "TAYFA", "ROTOR" };

        static RadioModuleSettings Settings() => new RadioModuleSettings
        {
            ranges = RadioRanges.Default,
            words = Words,
            openSeconds = 240f,
            maxCodeLength = 8,
        };

        static RadioModule Make(int seed = 1) => new RadioModule(Settings(), new System.Random(seed));

        static void Tune(RadioModule m)
        {
            m.SetLeft(m.Target.Whole);
            m.SetRight(m.Target.Frac);
            m.PressDirection(m.Target.Direction);
        }

        static void TypeWord(RadioModule m, string word)
        {
            foreach (char c in word)
                m.TypeLetter(c);
        }

        static RadioModule MakeUnlocked(int seed = 1)
        {
            RadioModule m = Make(seed);
            TypeWord(m, m.Word);
            Assert.AreEqual(SubmitResult.Accepted, m.Submit());
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            return m;
        }

        [Test]
        public void Constructor_StartsLockedAndNotTuned()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                RadioModule m = Make(seed);
                Assert.AreEqual(RadioModuleState.Locked, m.State, $"seed {seed}");
                Assert.IsFalse(m.Target.FrequencyMatches(m.Left, m.Right), $"seed {seed}");
                Assert.AreEqual(RadioDirection.None, m.Pressed);
                Assert.AreEqual("SOLARK", m.Word);
                Assert.AreEqual(0, m.SystemIndex);
                Assert.AreEqual(240f, m.OpenSecondsLeft);
                Assert.AreEqual("", m.Typed);
            }
        }

        [Test]
        public void Constructor_KnobsStartInMiddle()
        {
            RadioModule m = Make();
            Assert.AreEqual(50, m.Left);
            Assert.AreEqual(100, m.Right);
        }

        [Test]
        public void Signal_OnlyWhenKnobsAndDirectionMatch()
        {
            RadioModule m = Make(7);
            RadioTarget t = m.Target;
            RadioDirection wrong = (RadioDirection)(((int)t.Direction % 4) + 1);

            m.SetLeft(t.Whole);
            Assert.AreEqual(RadioModuleState.Locked, m.State, "left only");
            m.SetRight(t.Frac);
            Assert.AreEqual(RadioModuleState.Locked, m.State, "knobs, no direction");
            m.PressDirection(wrong);
            Assert.AreEqual(RadioModuleState.Locked, m.State, "knobs, wrong direction");
            m.PressDirection(t.Direction);
            Assert.AreEqual(RadioModuleState.Signal, m.State, "all match");
        }

        [Test]
        public void Signal_DirectionFirstThenKnobs()
        {
            RadioModule m = Make(8);
            m.PressDirection(m.Target.Direction);
            m.SetRight(m.Target.Frac);
            Assert.AreEqual(RadioModuleState.Locked, m.State);
            m.SetLeft(m.Target.Whole);
            Assert.AreEqual(RadioModuleState.Signal, m.State);
        }

        [Test]
        public void MovingKnobAway_ReturnsToLocked()
        {
            RadioModule m = Make(3);
            Tune(m);
            Assert.AreEqual(RadioModuleState.Signal, m.State);

            m.SetLeft(m.Target.Whole + 1);
            Assert.AreEqual(RadioModuleState.Locked, m.State, "left moved");

            m.SetLeft(m.Target.Whole);
            Assert.AreEqual(RadioModuleState.Signal, m.State, "left back");

            m.SetRight(m.Target.Frac - 1);
            Assert.AreEqual(RadioModuleState.Locked, m.State, "right moved");

            m.SetRight(m.Target.Frac);
            Assert.AreEqual(RadioModuleState.Signal, m.State, "right back");

            m.PressDirection((RadioDirection)(((int)m.Target.Direction % 4) + 1));
            Assert.AreEqual(RadioModuleState.Locked, m.State, "direction changed");
        }

        [Test]
        public void PressDirection_IgnoresNoneAndOutOfRange()
        {
            RadioModule m = Make();
            m.PressDirection(RadioDirection.South);
            m.PressDirection(RadioDirection.None);
            Assert.AreEqual(RadioDirection.South, m.Pressed);
            m.PressDirection((RadioDirection)9);
            Assert.AreEqual(RadioDirection.South, m.Pressed);
        }

        [Test]
        public void WrongSubmit_RejectedAndTypedCleared()
        {
            RadioModule m = Make();
            TypeWord(m, "DALGA");
            Assert.AreEqual("DALGA", m.Typed);

            Assert.AreEqual(SubmitResult.Rejected, m.Submit());
            Assert.AreEqual("", m.Typed);
            Assert.AreEqual(RadioModuleState.Locked, m.State);
        }

        [Test]
        public void WrongSubmit_InSignal_StaysSignal()
        {
            RadioModule m = Make(4);
            Tune(m);
            TypeWord(m, "RADAR");
            Assert.AreEqual(SubmitResult.Rejected, m.Submit());
            Assert.AreEqual(RadioModuleState.Signal, m.State);
            Assert.AreEqual("", m.Typed);
        }

        [Test]
        public void EmptySubmit_Ignored()
        {
            RadioModule m = Make();
            Assert.AreEqual(SubmitResult.Ignored, m.Submit());
            Assert.AreEqual(RadioModuleState.Locked, m.State);
        }

        [Test]
        public void RightSubmit_FromSignal_Unlocks()
        {
            RadioModule m = Make(5);
            Tune(m);
            TypeWord(m, "solark"); // lower case is upper-cased on typing

            Assert.AreEqual(SubmitResult.Accepted, m.Submit());
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            Assert.AreEqual("", m.Typed);
            Assert.AreEqual(240f, m.OpenSecondsLeft);
        }

        [Test]
        public void TypingIgnoredWhileUnlocked()
        {
            RadioModule m = MakeUnlocked();

            Assert.IsFalse(m.TypeLetter('A'));
            Assert.AreEqual("", m.Typed);
            Assert.IsFalse(m.Backspace());
            Assert.AreEqual(SubmitResult.Ignored, m.Submit());
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
        }

        [Test]
        public void KnobsMoveButStateStaysWhileUnlocked()
        {
            RadioModule m = MakeUnlocked();
            Assert.IsTrue(m.SetLeft(m.Left + 3));
            m.PressDirection(RadioDirection.West);
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            Assert.AreEqual(RadioDirection.West, m.Pressed);
        }

        [Test]
        public void TypeLetter_RejectsNonAToZ()
        {
            RadioModule m = Make();
            Assert.IsFalse(m.TypeLetter('1'));
            Assert.IsFalse(m.TypeLetter('Ş'));
            Assert.IsFalse(m.TypeLetter(' '));
            Assert.IsTrue(m.TypeLetter('k'));
            Assert.AreEqual("K", m.Typed);
        }

        [Test]
        public void Backspace_RemovesLastLetter()
        {
            RadioModule m = Make();
            TypeWord(m, "SOL");
            Assert.IsTrue(m.Backspace());
            Assert.AreEqual("SO", m.Typed);
            m.Backspace();
            m.Backspace();
            Assert.IsFalse(m.Backspace());
            Assert.AreEqual("", m.Typed);
        }

        [Test]
        public void TypeLetter_HonoursMaxCodeLength()
        {
            RadioModule m = Make();
            for (int i = 0; i < 8; i++)
                Assert.IsTrue(m.TypeLetter('A'), $"letter {i}");
            Assert.IsFalse(m.TypeLetter('A'));
            Assert.AreEqual(8, m.Typed.Length);
        }

        [Test]
        public void Tick_DoesNothingWhileLocked()
        {
            RadioModule m = Make();
            Assert.IsFalse(m.Tick(1000f));
            Assert.AreEqual(240f, m.OpenSecondsLeft);
            Assert.AreEqual(RadioModuleState.Locked, m.State);
            Assert.AreEqual(0, m.SystemIndex);
        }

        [Test]
        public void Tick_DoesNothingWhileSignal()
        {
            RadioModule m = Make(6);
            Tune(m);
            Assert.IsFalse(m.Tick(1000f));
            Assert.AreEqual(240f, m.OpenSecondsLeft);
            Assert.AreEqual(RadioModuleState.Signal, m.State);
            Assert.AreEqual(0, m.SystemIndex);
        }

        [Test]
        public void Tick_IgnoresNonPositiveDelta()
        {
            RadioModule m = MakeUnlocked();
            Assert.IsFalse(m.Tick(0f));
            Assert.IsFalse(m.Tick(-5f));
            Assert.AreEqual(240f, m.OpenSecondsLeft);
        }

        [Test]
        public void Tick_CountsDownWhileUnlocked()
        {
            RadioModule m = MakeUnlocked();
            Assert.IsFalse(m.Tick(100f));
            Assert.AreEqual(140f, m.OpenSecondsLeft, 1e-4f);
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            Assert.AreEqual(0, m.SystemIndex);
        }

        [Test]
        public void Tick_AtZero_RotatesToNewLockedSystem()
        {
            RadioModule m = MakeUnlocked(11);
            Tune(m); // knobs and direction on the old target
            RadioTarget oldTarget = m.Target;

            Assert.IsFalse(m.Tick(100f));
            Assert.IsTrue(m.Tick(140f));

            Assert.AreEqual(RadioModuleState.Locked, m.State);
            Assert.AreEqual(1, m.SystemIndex);
            Assert.AreNotEqual("SOLARK", m.Word);
            Assert.AreEqual(RadioDirection.None, m.Pressed);
            Assert.AreNotEqual(oldTarget, m.Target);
            Assert.AreEqual(240f, m.OpenSecondsLeft);
            Assert.AreEqual("", m.Typed);
        }

        [Test]
        public void Tick_MayRotateFalse_HoldsAtZeroWithoutRotating()
        {
            RadioModule m = MakeUnlocked(13);

            Assert.IsFalse(m.Tick(300f, false));
            Assert.AreEqual(0f, m.OpenSecondsLeft);
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            Assert.AreEqual(0, m.SystemIndex);

            Assert.IsFalse(m.Tick(5f, false), "still held while not allowed");
            Assert.AreEqual(0f, m.OpenSecondsLeft);
            Assert.AreEqual(0, m.SystemIndex);
        }

        [Test]
        public void Tick_HeldAtZero_RotatesOnceAllowed()
        {
            RadioModule m = MakeUnlocked(14);
            m.Tick(300f, false);

            Assert.IsTrue(m.Tick(0.016f));

            Assert.AreEqual(RadioModuleState.Locked, m.State);
            Assert.AreEqual(1, m.SystemIndex);
            Assert.AreEqual(240f, m.OpenSecondsLeft);
        }

        [Test]
        public void Tick_HeldAtZero_RotatesOnceAllowedEvenWithZeroDelta()
        {
            RadioModule m = MakeUnlocked(15);
            m.Tick(300f, false);

            Assert.IsTrue(m.Tick(0f, true));
            Assert.AreEqual(1, m.SystemIndex);
        }

        [Test]
        public void Tick_MayRotateFalse_StillCountsDownBeforeZero()
        {
            RadioModule m = MakeUnlocked();
            Assert.IsFalse(m.Tick(100f, false));
            Assert.AreEqual(140f, m.OpenSecondsLeft, 1e-4f);
        }

        [Test]
        public void MakeRotationDue_WhileUnlocked_NextTickRotates()
        {
            RadioModule m = MakeUnlocked(16);

            m.MakeRotationDue();

            Assert.AreEqual(0f, m.OpenSecondsLeft);
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
            Assert.IsFalse(m.Tick(0.016f, false), "waits while not allowed");
            Assert.IsTrue(m.Tick(0.016f));
            Assert.AreEqual(1, m.SystemIndex);
        }

        [Test]
        public void MakeRotationDue_WhileLocked_DoesNothing()
        {
            RadioModule m = Make();

            m.MakeRotationDue();

            Assert.AreEqual(240f, m.OpenSecondsLeft);
            Assert.IsFalse(m.Tick(1f));
            Assert.AreEqual(0, m.SystemIndex);
        }

        [Test]
        public void Rotate_NewTargetAlwaysDiffers()
        {
            for (int seed = 0; seed < 100; seed++)
            {
                RadioModule m = Make(seed);
                for (int i = 0; i < 10; i++)
                {
                    RadioTarget before = m.Target;
                    string wordBefore = m.Word;
                    m.Rotate();
                    Assert.AreNotEqual(before, m.Target, $"seed {seed} rotation {i}");
                    Assert.AreNotEqual(wordBefore, m.Word, $"seed {seed} rotation {i}");
                    Assert.AreNotEqual("SOLARK", m.Word);
                    Assert.AreEqual(RadioModuleState.Locked, m.State);
                }
                Assert.AreEqual(10, m.SystemIndex);
            }
        }

        [Test]
        public void AfterRotate_NewWordUnlocks()
        {
            RadioModule m = MakeUnlocked(12);
            m.Tick(240f);
            Assert.AreEqual(RadioModuleState.Locked, m.State);

            TypeWord(m, "SOLARK");
            Assert.AreEqual(SubmitResult.Rejected, m.Submit(), "old word no longer works");

            TypeWord(m, m.Word);
            Assert.AreEqual(SubmitResult.Accepted, m.Submit());
            Assert.AreEqual(RadioModuleState.Unlocked, m.State);
        }

        [Test]
        public void Knobs_ClampToRanges()
        {
            RadioModule m = Make();

            Assert.IsTrue(m.SetLeft(-5));
            Assert.AreEqual(0, m.Left);
            Assert.IsFalse(m.SetLeft(-100), "already at the low end");
            Assert.IsTrue(m.SetLeft(500));
            Assert.AreEqual(100, m.Left);

            Assert.IsTrue(m.SetRight(999));
            Assert.AreEqual(200, m.Right);
            Assert.IsFalse(m.SetRight(201), "already at the high end");
            Assert.IsTrue(m.SetRight(-1));
            Assert.AreEqual(0, m.Right);
        }

        [Test]
        public void Settings_DefaultsFillNonPositiveValues()
        {
            RadioModuleSettings s = Settings();
            s.openSeconds = 0f;
            s.maxCodeLength = 0;
            var m = new RadioModule(s, new System.Random(1));
            Assert.AreEqual(240f, m.OpenSecondsLeft);
            Assert.AreEqual(8, m.Settings.maxCodeLength);
        }

        [Test]
        public void Constructor_ThrowsWithoutRng()
        {
            Assert.Throws<ArgumentNullException>(() => new RadioModule(Settings(), null));
        }
    }
}
