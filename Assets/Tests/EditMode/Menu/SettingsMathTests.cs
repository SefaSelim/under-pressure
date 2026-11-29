using System.Collections.Generic;
using NUnit.Framework;
using UnderPressure.Menu.Logic;

namespace UnderPressure.Menu.Tests
{
    public class SettingsMathTests
    {
        [Test]
        public void Defaults_AreInsideTheirRanges()
        {
            Assert.That(SettingsMath.DefaultSensitivity, Is.InRange(SettingsMath.MinSensitivity, SettingsMath.MaxSensitivity));
            Assert.That(SettingsMath.DefaultFov, Is.InRange(SettingsMath.MinFov, SettingsMath.MaxFov));
            Assert.That(SettingsMath.DefaultSubtitleScale, Is.InRange(SettingsMath.MinSubtitleScale, SettingsMath.MaxSubtitleScale));
            Assert.That(SettingsMath.FrameCaps[SettingsMath.DefaultFrameCapIndex], Is.EqualTo(0), "default: no frame cap");
        }

        [Test]
        public void Brightness_MapsToExposure_AndClamps()
        {
            Assert.That(SettingsMath.ExposureFor(0f), Is.EqualTo(0f));
            Assert.That(SettingsMath.ExposureFor(1f), Is.EqualTo(SettingsMath.BrightnessEv).Within(1e-5));
            Assert.That(SettingsMath.ExposureFor(-5f), Is.EqualTo(-SettingsMath.BrightnessEv).Within(1e-5));
        }

        [Test]
        public void FrameCapIndex_UnknownMeansNoCap()
        {
            Assert.That(SettingsMath.FrameCapIndex(60), Is.EqualTo(1));
            Assert.That(SettingsMath.FrameCapIndex(77), Is.EqualTo(SettingsMath.DefaultFrameCapIndex));
        }

        [Test]
        public void Step_StopsAtEnds_OrWraps()
        {
            Assert.That(SettingsMath.Step(0, -1, 3, false), Is.EqualTo(0));
            Assert.That(SettingsMath.Step(2, 1, 3, false), Is.EqualTo(2));
            Assert.That(SettingsMath.Step(2, 1, 3, true), Is.EqualTo(0));
            Assert.That(SettingsMath.Step(0, -1, 3, true), Is.EqualTo(2));
            Assert.That(SettingsMath.Step(5, 1, 0, false), Is.EqualTo(0));
        }

        [Test]
        public void Nudge_MovesByOneTwentieth_AndClamps()
        {
            Assert.That(SettingsMath.Nudge(0.5f, 1, 0f, 1f), Is.EqualTo(0.55f).Within(1e-5));
            Assert.That(SettingsMath.Nudge(0.98f, 1, 0f, 1f), Is.EqualTo(1f));
            Assert.That(SettingsMath.Nudge(0.02f, -1, 0f, 1f), Is.EqualTo(0f));
        }

        [Test]
        public void DistinctModes_OnePerSize_HighestRefresh_SmallFirst()
        {
            var all = new List<SettingsMath.Mode>
            {
                new SettingsMath.Mode(1920, 1080, 60), new SettingsMath.Mode(1920, 1080, 144), new SettingsMath.Mode(800, 600, 60),
                new SettingsMath.Mode(1280, 720, 60), new SettingsMath.Mode(2560, 1440, 120),
            };
            List<SettingsMath.Mode> m = SettingsMath.DistinctModes(all);
            Assert.That(m.Count, Is.EqualTo(3), "800×600 is too small, 1920×1080 once");
            Assert.That(m[0].w, Is.EqualTo(1280));
            Assert.That(m[1].hz, Is.EqualTo(144));
            Assert.That(m[2].w, Is.EqualTo(2560));
        }

        [Test]
        public void ClosestMode_FindsExactOrNearest()
        {
            var m = new List<SettingsMath.Mode> { new SettingsMath.Mode(1280, 720, 60), new SettingsMath.Mode(1920, 1080, 60) };
            Assert.That(SettingsMath.ClosestMode(m, 1920, 1080), Is.EqualTo(1));
            Assert.That(SettingsMath.ClosestMode(m, 1366, 768), Is.EqualTo(0));
            Assert.That(SettingsMath.ClosestMode(new List<SettingsMath.Mode>(), 1, 1), Is.EqualTo(-1));
        }

        [Test]
        public void Percent_Rounds()
        {
            Assert.That(SettingsMath.Percent(0.824f), Is.EqualTo(82));
            Assert.That(SettingsMath.Percent(2f), Is.EqualTo(100));
        }
    }
}
