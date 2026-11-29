using System;
using System.Collections.Generic;

namespace UnderPressure.Menu.Logic
{
    /// <summary>
    /// Pure rules of the settings screen (MAIN_GDD › Ana menü › Ayarlar): ranges and defaults, frame caps, the screen
    /// resolutions offered (one per size, the highest refresh rate kept), brightness as exposure, slider stepping.
    /// No engine types, so it is tested in EditMode.
    /// </summary>
    public static class SettingsMath
    {
        public const float MinSensitivity = 0.2f, MaxSensitivity = 3f, DefaultSensitivity = 1f;
        public const float MinFov = 55f, MaxFov = 95f, DefaultFov = 62.6f;
        public const float MinSubtitleScale = 0.8f, MaxSubtitleScale = 1.6f, DefaultSubtitleScale = 1f;
        public const float MinBrightness = -1f, MaxBrightness = 1f, DefaultBrightness = 0f;
        /// <summary>Exposure change at the ends of the brightness slider, EV.</summary>
        public const float BrightnessEv = 1.2f;

        /// <summary>Frame caps offered, frames a second; 0 = no cap.</summary>
        public static readonly int[] FrameCaps = { 30, 60, 90, 120, 144, 165, 240, 0 };
        public const int DefaultFrameCapIndex = 7;

        public static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
        public static float Clamp01(float v) => Clamp(v, 0f, 1f);

        /// <summary>Exposure (EV) for a brightness setting -1..1.</summary>
        public static float ExposureFor(float brightness) => Clamp(brightness, MinBrightness, MaxBrightness) * BrightnessEv;

        /// <summary>Index of a frame cap in <see cref="FrameCaps"/> (unknown values: no cap).</summary>
        public static int FrameCapIndex(int fps)
        {
            int i = Array.IndexOf(FrameCaps, fps);
            return i >= 0 ? i : DefaultFrameCapIndex;
        }

        /// <summary>Steps <paramref name="index"/> by <paramref name="delta"/> inside 0..count-1, wrapping round when <paramref name="wrap"/>.</summary>
        public static int Step(int index, int delta, int count, bool wrap)
        {
            if (count <= 0) return 0;
            int n = index + delta;
            if (wrap) return ((n % count) + count) % count;
            return n < 0 ? 0 : n >= count ? count - 1 : n;
        }

        /// <summary>A slider value moved by one keyboard/gamepad step (1/20 of the range), kept in range.</summary>
        public static float Nudge(float value, int direction, float min, float max, float steps = 20f) =>
            Clamp(value + direction * (max - min) / steps, min, max);

        /// <summary>One display mode: width, height, refresh rate (Hz).</summary>
        public struct Mode
        {
            public int w, h;
            public double hz;
            public Mode(int w, int h, double hz) { this.w = w; this.h = h; this.hz = hz; }
            public override string ToString() => w + " × " + h;
        }

        /// <summary>The resolutions offered: one per size (highest refresh kept), smallest first, at least 1024 wide.</summary>
        public static List<Mode> DistinctModes(IEnumerable<Mode> all)
        {
            var best = new Dictionary<long, Mode>();
            foreach (Mode m in all)
            {
                if (m.w < 1024 || m.h < 600) continue;
                long key = (long)m.w * 100000 + m.h;
                if (!best.TryGetValue(key, out Mode old) || m.hz > old.hz)
                    best[key] = m;
            }
            var list = new List<Mode>(best.Values);
            list.Sort((a, b) => a.w != b.w ? a.w.CompareTo(b.w) : a.h.CompareTo(b.h));
            return list;
        }

        /// <summary>The offered mode closest to the given size (exact if present), or -1 for an empty list.</summary>
        public static int ClosestMode(List<Mode> modes, int w, int h)
        {
            int best = -1;
            long bestD = long.MaxValue;
            for (int i = 0; i < modes.Count; i++)
            {
                long dw = modes[i].w - w, dh = modes[i].h - h;
                long d = dw * dw + dh * dh;
                if (d < bestD) { bestD = d; best = i; }
            }
            return best;
        }

        /// <summary>A volume 0..1 as the percent shown next to the slider.</summary>
        public static int Percent(float v01) => (int)Math.Round(Clamp01(v01) * 100f);
    }
}
