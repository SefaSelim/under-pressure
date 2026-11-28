using NUnit.Framework;
using UnderPressure.Oxygen.Logic;

namespace UnderPressure.Oxygen.Tests
{
    /// <summary>Oxygen pressure station rules. MAIN_GDD › Oksijen basınç istasyonu.</summary>
    public class OxygenPressureTests
    {
        const float Frame = 1f / 60f;
        const float TimeTol = 0.01f;
        const float PressTol = 0.01f;

        static OxygenPressure Make() => new OxygenPressure(null);

        /// <summary>Fills from the current state with 1/60 s steps (no pumps) until the pressure reaches target; returns the seconds taken.</summary>
        static double FillFramesUntil(OxygenPressure o, float target, int maxFrames = 60 * 200)
        {
            for (int i = 1; i <= maxFrames; i++)
            {
                o.Step(Frame, true, false, false);
                if (o.Pressure >= target || o.Exploded)
                    return i * (double)Frame;
            }
            Assert.Fail($"never reached {target}");
            return -1;
        }

        /// <summary>Starts a vent at p, then holds both pumps with 1/60 s steps; returns the seconds until VentFinished.</summary>
        static double VentFramesFrom(OxygenPressure o, float p)
        {
            o.SetPressure(p);
            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, false, true, true));
            for (int i = 1; i <= 60 * 60; i++)
            {
                OxygenStep r = o.Step(Frame, false, true, true);
                if (r == OxygenStep.VentFinished)
                    return i * (double)Frame;
                Assert.AreEqual(OxygenStep.None, r, $"frame {i}");
            }
            Assert.Fail("vent never finished");
            return -1;
        }

        [Test]
        public void New_IsEmptyAndIdle()
        {
            OxygenPressure o = Make();

            Assert.AreEqual(0f, o.Pressure);
            Assert.IsFalse(o.Venting);
            Assert.IsFalse(o.Exploded);
            Assert.IsFalse(o.NeedsRelease);
            Assert.AreEqual(0f, o.VentProgress);
            Assert.AreEqual(0f, o.VentStartPressure);
            Assert.AreEqual(0f, o.VentDuration);
        }

        [Test]
        public void Constructor_NullRules_UsesDefaults()
        {
            OxygenPressure o = Make();

            Assert.IsNotNull(o.Rules);
            Assert.AreEqual(100f, o.Rules.Max);
            Assert.AreEqual(50f, o.Rules.VentMinPressure);
            Assert.AreEqual(7f, o.Rules.VentFullSeconds);
            Assert.AreEqual(3f, o.Rules.VentMinSeconds);
            CollectionAssert.AreEqual(new[] { 50f, 75f, 100f }, o.Rules.SegmentEnd);
            Assert.AreEqual(1.25f, o.Rules.SegmentRate[0], 1e-6f);
            Assert.AreEqual(0.8333333f, o.Rules.SegmentRate[1], 1e-6f);
            Assert.AreEqual(0.625f, o.Rules.SegmentRate[2], 1e-6f);
        }

        [Test]
        public void Constructor_GivenRules_KeepsInstance()
        {
            var rules = new OxygenRules();
            Assert.AreSame(rules, new OxygenPressure(rules).Rules);
        }

        [Test]
        public void FillRate_SegmentsAndBoundaries()
        {
            OxygenPressure o = Make();

            Assert.AreEqual(1.25f, o.FillRate(0f), 1e-6f);
            Assert.AreEqual(1.25f, o.FillRate(49.99f), 1e-6f);
            Assert.AreEqual(50f / 60f, o.FillRate(50f), 1e-6f, "boundary uses next segment");
            Assert.AreEqual(50f / 60f, o.FillRate(74.99f), 1e-6f);
            Assert.AreEqual(0.625f, o.FillRate(75f), 1e-6f, "boundary uses next segment");
            Assert.AreEqual(0.625f, o.FillRate(99.99f), 1e-6f);
            Assert.AreEqual(0f, o.FillRate(100f), "at Max");
            Assert.AreEqual(0f, o.FillRate(150f), "above Max");
        }

        [Test]
        public void Fill_OneBigStepPerMark_MatchesTimings()
        {
            OxygenPressure a = Make();
            Assert.AreEqual(OxygenStep.None, a.Step(40f, true, false, false));
            Assert.AreEqual(50f, a.Pressure, PressTol, "50 % at 40 s");

            OxygenPressure b = Make();
            b.Step(70f, true, false, false);
            Assert.AreEqual(75f, b.Pressure, PressTol, "75 % at 70 s");

            OxygenPressure c = Make();
            c.Step(94f, true, false, false);
            Assert.AreEqual(90f, c.Pressure, PressTol, "90 % at 94 s");
            Assert.IsFalse(c.Exploded);
        }

        [Test]
        public void Fill_OneStepOf110s_Explodes()
        {
            OxygenPressure o = Make();

            Assert.AreEqual(OxygenStep.Exploded, o.Step(110f, true, false, false));

            Assert.IsTrue(o.Exploded);
            Assert.AreEqual(100f, o.Pressure);
            Assert.IsFalse(o.Venting);
        }

        [Test]
        public void Fill_JustBefore110s_NotExploded()
        {
            OxygenPressure o = Make();

            Assert.AreEqual(OxygenStep.None, o.Step(110f - TimeTol, true, false, false));

            Assert.IsFalse(o.Exploded);
            Assert.Less(o.Pressure, 100f);
            Assert.AreEqual(100f, o.Pressure, PressTol);
        }

        [Test]
        public void Fill_FrameSteps_MatchTimings()
        {
            OxygenPressure o = Make();

            Assert.AreEqual(40.0, FillFramesUntil(o, 50f - 1e-4f), TimeTol, "50 %");
            Assert.AreEqual(50f, o.Pressure, PressTol);
            Assert.AreEqual(70.0, 40.0 + FillFramesUntil(o, 75f - 1e-4f), TimeTol, "75 %");
            Assert.AreEqual(75f, o.Pressure, PressTol);
            Assert.AreEqual(94.0, 70.0 + FillFramesUntil(o, 90f - 1e-4f), TimeTol, "90 %");
            Assert.AreEqual(90f, o.Pressure, PressTol);
        }

        [Test]
        public void Fill_FrameSteps_ExplodesAt110s()
        {
            OxygenPressure o = Make();
            int frames = 0;
            OxygenStep r = OxygenStep.None;
            while (r != OxygenStep.Exploded && frames < 60 * 200)
            {
                r = o.Step(Frame, true, false, false);
                frames++;
            }

            Assert.AreEqual(OxygenStep.Exploded, r);
            Assert.AreEqual(110.0, frames * (double)Frame, TimeTol);
            Assert.IsTrue(o.Exploded);
            Assert.AreEqual(100f, o.Pressure);
        }

        [Test]
        public void Fill_FrameStepsEqualOneBigStep()
        {
            OxygenPressure big = Make();
            OxygenPressure small = Make();

            big.Step(60f * Frame * 85f, true, false, false); // 85 s
            for (int i = 0; i < 60 * 85; i++)
                small.Step(Frame, true, false, false);

            Assert.AreEqual(big.Pressure, small.Pressure, PressTol);
        }

        [Test]
        public void Fill_NotFilling_PressureStays()
        {
            OxygenPressure o = Make();
            o.SetPressure(30f);

            Assert.AreEqual(OxygenStep.None, o.Step(20f, false, false, false));

            Assert.AreEqual(30f, o.Pressure);
        }

        [Test]
        public void Step_ZeroOrNegativeOrNaNDt_ChangesNothing()
        {
            OxygenPressure o = Make();
            o.SetPressure(60f);

            Assert.AreEqual(OxygenStep.None, o.Step(0f, true, true, true));
            Assert.AreEqual(OxygenStep.None, o.Step(-1f, true, true, true));
            Assert.AreEqual(OxygenStep.None, o.Step(float.NaN, true, true, true));

            Assert.AreEqual(60f, o.Pressure);
            Assert.IsFalse(o.Venting);
        }

        [Test]
        public void VentSecondsFor_ScalesWithStartPressure()
        {
            var r = new OxygenRules();

            Assert.AreEqual(3.5f, OxygenPressure.VentSecondsFor(r, 50f), 1e-5f);
            Assert.AreEqual(5.25f, OxygenPressure.VentSecondsFor(r, 75f), 1e-5f);
            Assert.AreEqual(7f, OxygenPressure.VentSecondsFor(r, 100f), 1e-5f);
            Assert.AreEqual(3f, OxygenPressure.VentSecondsFor(r, 10f), 1e-5f, "clamped to VentMinSeconds");
            Assert.AreEqual(3.5f, OxygenPressure.VentSecondsFor(null, 50f), 1e-5f, "null rules use defaults");
        }

        [Test]
        public void VentSecondsFor_CustomRule_ClampsToMinimum()
        {
            var r = new OxygenRules { VentFullSeconds = 4f, VentMinSeconds = 3f };

            Assert.AreEqual(3f, OxygenPressure.VentSecondsFor(r, 50f), 1e-5f, "4 * 0.5 = 2 < 3");
            Assert.AreEqual(3.2f, OxygenPressure.VentSecondsFor(r, 80f), 1e-5f);
        }

        [Test]
        public void Vent_At50_Lasts3Point5s()
        {
            OxygenPressure o = Make();
            Assert.AreEqual(3.5, VentFramesFrom(o, 50f), TimeTol);
            Assert.AreEqual(3.5f, o.VentDuration, 1e-5f);
            Assert.AreEqual(50f, o.VentStartPressure);
        }

        [Test]
        public void Vent_At75_Lasts5Point25s()
        {
            Assert.AreEqual(5.25, VentFramesFrom(Make(), 75f), TimeTol);
        }

        [Test]
        public void Vent_JustBelowMax_LastsAbout7s()
        {
            Assert.AreEqual(7.0, VentFramesFrom(Make(), 100f - 1e-3f), TimeTol);
        }

        [Test]
        public void Vent_CustomRuleBelowMinimum_Lasts3s()
        {
            var o = new OxygenPressure(new OxygenRules { VentFullSeconds = 4f, VentMinSeconds = 3f });
            Assert.AreEqual(3.0, VentFramesFrom(o, 50f), TimeTol);
            Assert.AreEqual(3f, o.VentDuration, 1e-5f);
        }

        [Test]
        public void VentStart_BothPumps_StartsWithoutDropOrFill()
        {
            OxygenPressure o = Make();
            o.SetPressure(80f);

            Assert.AreEqual(OxygenStep.VentStarted, o.Step(1f, true, true, true));

            Assert.IsTrue(o.Venting);
            Assert.AreEqual(80f, o.Pressure, "no drop or fill in the start step");
            Assert.AreEqual(80f, o.VentStartPressure);
            Assert.AreEqual(5.6f, o.VentDuration, 1e-5f);
            Assert.AreEqual(0f, o.VentProgress);
        }

        [Test]
        public void Vent_DropsLinearlyAndNeverFills()
        {
            OxygenPressure o = Make();
            o.SetPressure(80f);
            o.Step(Frame, true, true, true);

            Assert.AreEqual(OxygenStep.None, o.Step(1f, true, true, true));
            Assert.AreEqual(80f * (1f - 1f / 5.6f), o.Pressure, 1e-3f);
            Assert.AreEqual(1f / 5.6f, o.VentProgress, 1e-4f);

            Assert.AreEqual(OxygenStep.None, o.Step(1.8f, true, true, true));
            Assert.AreEqual(40f, o.Pressure, 1e-3f, "half way");
            Assert.AreEqual(0.5f, o.VentProgress, 1e-4f);
        }

        [Test]
        public void Vent_Finished_ZeroAndNeedsRelease()
        {
            OxygenPressure o = Make();
            o.SetPressure(50f);
            o.Step(Frame, false, true, true);

            Assert.AreEqual(OxygenStep.None, o.Step(3.4f, false, true, true));
            Assert.IsTrue(o.Venting);
            Assert.AreEqual(OxygenStep.VentFinished, o.Step(0.2f, true, true, true));

            Assert.AreEqual(0f, o.Pressure);
            Assert.IsFalse(o.Venting);
            Assert.IsTrue(o.NeedsRelease);
            Assert.AreEqual(1f, o.VentProgress);
        }

        [Test]
        public void Vent_OneBigStep_FinishesAtZero()
        {
            OxygenPressure o = Make();
            o.SetPressure(90f);
            o.Step(Frame, false, true, true);

            Assert.AreEqual(OxygenStep.VentFinished, o.Step(30f, true, true, true));

            Assert.AreEqual(0f, o.Pressure, "no fill in the finishing step");
        }

        [Test]
        public void Vent_ReleasedMidway_StopsKeepsValueThenFillResumes()
        {
            OxygenPressure o = Make();
            o.SetPressure(80f);
            o.Step(Frame, true, true, true);
            o.Step(1f, true, true, true);
            float dropped = o.Pressure;
            Assert.Less(dropped, 80f);

            Assert.AreEqual(OxygenStep.VentStopped, o.Step(0.5f, true, true, false));

            Assert.IsFalse(o.Venting);
            Assert.IsFalse(o.NeedsRelease, "a stopped vent does not need a release");
            Assert.AreEqual(dropped, o.Pressure, "kept, and no fill in the stop step");

            Assert.AreEqual(OxygenStep.None, o.Step(1f, true, false, false));
            Assert.AreEqual(dropped + 50f / 60f, o.Pressure, 1e-3f, "fill resumes");
        }

        [Test]
        public void Vent_ReleasedMidway_EitherPump()
        {
            OxygenPressure a = Make();
            a.SetPressure(80f);
            a.Step(Frame, false, true, true);
            Assert.AreEqual(OxygenStep.VentStopped, a.Step(Frame, false, false, true));

            OxygenPressure b = Make();
            b.SetPressure(80f);
            b.Step(Frame, false, true, true);
            Assert.AreEqual(OxygenStep.VentStopped, b.Step(Frame, false, true, false));
        }

        [Test]
        public void Vent_StoppedThenBothAgain_StartsNewVentFromDroppedValue()
        {
            OxygenPressure o = Make();
            o.SetPressure(90f);
            o.Step(Frame, false, true, true);
            o.Step(1f, false, true, true);
            o.Step(Frame, false, false, false);
            float p = o.Pressure;

            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, false, true, true));

            Assert.AreEqual(p, o.VentStartPressure);
            Assert.AreEqual(OxygenPressure.VentSecondsFor(o.Rules, p), o.VentDuration, 1e-5f);
        }

        [Test]
        public void Vent_Below50_Refused()
        {
            OxygenPressure o = Make();
            o.SetPressure(49.9f);

            Assert.AreEqual(OxygenStep.None, o.Step(Frame, false, true, true));

            Assert.IsFalse(o.Venting);
            Assert.AreEqual(49.9f, o.Pressure, "both pumps below the minimum do nothing");
        }

        [Test]
        public void Vent_Below50WhileFilling_KeepsFillingThenStartsAt50()
        {
            OxygenPressure o = Make();
            o.SetPressure(49f);

            Assert.AreEqual(OxygenStep.None, o.Step(0.4f, true, true, true));
            Assert.AreEqual(49.5f, o.Pressure, 1e-4f, "filling continues while both are held");
            Assert.AreEqual(OxygenStep.None, o.Step(0.4f, true, true, true));
            Assert.GreaterOrEqual(o.Pressure, 50f);
            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, true, true, true));
        }

        [Test]
        public void OnePumpOnly_NeverVentsNorLowers()
        {
            OxygenPressure a = Make();
            a.SetPressure(80f);
            OxygenPressure b = Make();
            b.SetPressure(80f);

            for (int i = 0; i < 600; i++)
            {
                Assert.AreEqual(OxygenStep.None, a.Step(Frame, false, true, false));
                Assert.AreEqual(OxygenStep.None, b.Step(Frame, false, false, true));
            }

            Assert.IsFalse(a.Venting);
            Assert.IsFalse(b.Venting);
            Assert.AreEqual(80f, a.Pressure);
            Assert.AreEqual(80f, b.Pressure);
        }

        [Test]
        public void OnePumpOnly_WhileFilling_StillFills()
        {
            OxygenPressure o = Make();
            o.SetPressure(80f);

            o.Step(2f, true, true, false);

            Assert.AreEqual(81.25f, o.Pressure, 1e-4f);
        }

        [Test]
        public void NeedsRelease_BlocksNewVentUntilAPumpIsLetGo()
        {
            OxygenPressure o = Make();
            o.SetPressure(60f);
            o.Step(Frame, true, true, true);
            Assert.AreEqual(OxygenStep.VentFinished, o.Step(10f, true, true, true));

            // Still holding both: the pressure climbs back past 50 but no vent starts.
            for (int i = 0; i < 60 * 45; i++)
                Assert.AreEqual(OxygenStep.None, o.Step(Frame, true, true, true), $"frame {i}");
            Assert.GreaterOrEqual(o.Pressure, 50f);
            Assert.IsTrue(o.NeedsRelease);
            Assert.IsFalse(o.Venting);

            float before = o.Pressure;
            Assert.AreEqual(OxygenStep.None, o.Step(Frame, true, false, true), "release step does not vent, it fills");
            Assert.IsFalse(o.NeedsRelease);
            Assert.Greater(o.Pressure, before);

            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, true, true, true));
        }

        [Test]
        public void NeedsRelease_ClearedByReleaseStep_ThatStepCanStillFill()
        {
            OxygenPressure o = Make();
            o.SetPressure(60f);
            o.Step(Frame, false, true, true);
            o.Step(10f, false, true, true);
            Assert.IsTrue(o.NeedsRelease);

            Assert.AreEqual(OxygenStep.None, o.Step(1f, true, false, false));

            Assert.IsFalse(o.NeedsRelease);
            Assert.AreEqual(1.25f, o.Pressure, 1e-4f);
        }

        [Test]
        public void Exploded_IsTerminalUntilReset()
        {
            OxygenPressure o = Make();
            o.SetPressure(99.9f);
            Assert.AreEqual(OxygenStep.Exploded, o.Step(1f, true, false, false));

            Assert.AreEqual(OxygenStep.None, o.Step(1f, true, true, true));
            Assert.AreEqual(OxygenStep.None, o.Step(1f, false, false, false));
            o.SetPressure(10f);
            Assert.IsTrue(o.Exploded);
            Assert.AreEqual(100f, o.Pressure, "SetPressure ignored when exploded");
            Assert.IsFalse(o.Venting);

            o.Reset();

            Assert.IsFalse(o.Exploded);
            Assert.AreEqual(0f, o.Pressure);
            Assert.AreEqual(OxygenStep.None, o.Step(1f, true, false, false));
            Assert.AreEqual(1.25f, o.Pressure, 1e-4f, "fills again after reset");
        }

        [Test]
        public void Exploded_HoldingBothPumpsBelowMinimum_StillExplodesWhenFull()
        {
            var o = new OxygenPressure(new OxygenRules { VentMinPressure = 200f });
            o.SetPressure(99f);

            Assert.AreEqual(OxygenStep.Exploded, o.Step(5f, true, true, true));
        }

        [Test]
        public void Reset_ClearsVentState()
        {
            OxygenPressure o = Make();
            o.SetPressure(70f);
            o.Step(Frame, false, true, true);
            o.Step(1f, false, true, true);

            o.Reset();

            Assert.AreEqual(0f, o.Pressure);
            Assert.IsFalse(o.Venting);
            Assert.IsFalse(o.NeedsRelease);
            Assert.AreEqual(0f, o.VentProgress);
            Assert.AreEqual(0f, o.VentStartPressure);
            Assert.AreEqual(0f, o.VentDuration);
        }

        [Test]
        public void SetPressure_ClampsToZeroAndBelowMax()
        {
            OxygenPressure o = Make();

            o.SetPressure(-5f);
            Assert.AreEqual(0f, o.Pressure);

            o.SetPressure(float.NaN);
            Assert.AreEqual(0f, o.Pressure);

            o.SetPressure(100f);
            Assert.Less(o.Pressure, 100f);
            Assert.AreEqual(100f, o.Pressure, 1e-3f);
            Assert.IsFalse(o.Exploded);

            o.SetPressure(250f);
            Assert.Less(o.Pressure, 100f);
            Assert.IsFalse(o.Exploded);

            o.SetPressure(42.5f);
            Assert.AreEqual(42.5f, o.Pressure);
        }

        [Test]
        public void SetPressure_CancelsVentAndClearsNeedsRelease()
        {
            OxygenPressure o = Make();
            o.SetPressure(80f);
            o.Step(Frame, false, true, true);
            Assert.IsTrue(o.Venting);

            o.SetPressure(70f);

            Assert.IsFalse(o.Venting);
            Assert.AreEqual(70f, o.Pressure);
            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, false, true, true), "a new vent can start right away");

            o.Step(10f, false, true, true);
            Assert.IsTrue(o.NeedsRelease);
            o.SetPressure(60f);
            Assert.IsFalse(o.NeedsRelease);
            Assert.AreEqual(OxygenStep.VentStarted, o.Step(Frame, false, true, true));
        }

        [Test]
        public void SetPressure_ThenFill_ExplodesAtMax()
        {
            OxygenPressure o = Make();
            o.SetPressure(100f);

            Assert.AreEqual(OxygenStep.Exploded, o.Step(Frame, true, false, false));
            Assert.AreEqual(100f, o.Pressure);
        }
    }
}
