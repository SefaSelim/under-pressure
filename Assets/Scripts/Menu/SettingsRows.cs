using System;
using System.Collections.Generic;
using TMPro;
using UnderPressure.Menu.Logic;
using UnderPressure.Settings;
using UnderPressure.Voice;
using UnityEngine;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The settings rows both settings pages draw: the main menu's AYARLAR and the in-game window (Esc). One list, so
    /// a setting added here shows up in both. Only the window mode and resolution stay in the main menu (they need its
    /// apply / keep dialog). Rows are laid out by the caller at <see cref="Pitch"/> or <see cref="SoundPitch"/>.
    /// </summary>
    public static class SettingsRows
    {
        public const float Pitch = 68f;
        /// <summary>The SES tab has nine rows and the mic test: slightly tighter.</summary>
        public const float SoundPitch = 62f;
        public const float RowHeight = 60f;

        public static readonly float[] SubtitleSizes = { 0.85f, 1f, 1.25f, 1.5f };
        public static readonly string[] SubtitleNames = { "KÜÇÜK", "NORMAL", "BÜYÜK", "ÇOK BÜYÜK" };

        public static string Pct(float v) => "%" + SettingsMath.Percent(v);

        /// <summary>Voice levels: 50 % is normal (×1), 100 % is ×3 (user decision 2026-12-08).</summary>
        public static string VoicePct(float v) => "%" + SettingsMath.Percent(v) + " ×" + VoiceChatSettings.ToGain(v).ToString("0.0");

        /// <summary>SES: the four levels, then voice chat (incoming, own mic, mode, threshold, device) and the mic test.</summary>
        public static void Sound(RectTransform parent, List<SettingRow> rows, MainMenuConfig cfg)
        {
            rows.Add(new SliderRow(parent, "ANA SES", 0f, 1f, () => GameSettings.MasterVolume, v => GameSettings.MasterVolume = v, Pct));
            rows.Add(new SliderRow(parent, "EFEKT SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Sfx), v => AudioLevels.Set(AudioChannel.Sfx, v), Pct));
            rows.Add(new SliderRow(parent, "MÜZİK SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Music), v => AudioLevels.Set(AudioChannel.Music, v), Pct));
            rows.Add(new SliderRow(parent, "KONUŞMA SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Voice), v => AudioLevels.Set(AudioChannel.Voice, v), Pct));
            // Voice chat (MAIN_GDD › Ses iletişimi — yakın ses).
            rows.Add(new SliderRow(parent, "SESLİ SOHBET", 0f, 1f, () => VoiceChatSettings.Volume, v => VoiceChatSettings.Volume = v, VoicePct));
            rows.Add(new SliderRow(parent, "MİKROFON SESİ", 0f, 1f, () => VoiceChatSettings.MicVolume, v => VoiceChatSettings.MicVolume = v, VoicePct));
            rows.Add(new StepperRow(parent, "MİKROFON MODU", () => 2, i => i == 0 ? "BAS-KONUŞ (V)" : "AÇIK MİKROFON",
                () => (int)VoiceChatSettings.Mode, i => VoiceChatSettings.Mode = (MicMode)i, true));
            rows.Add(new SliderRow(parent, "AÇIK MİKROFON EŞİĞİ", 0.02f, 0.9f, () => VoiceChatSettings.Threshold, v => VoiceChatSettings.Threshold = v, Pct));
            rows.Add(new StepperRow(parent, "MİKROFON", MicCount, MicName, MicIndex,
                i => VoiceChatSettings.Device = i <= 0 || Microphone.devices == null || i > Microphone.devices.Length ? string.Empty : Microphone.devices[i - 1], true)
            { IsDisabled = () => VoiceInput.UsesSteam, DisabledText = "STEAM / SİSTEM VARSAYILANI" });
            float y = rows.Count * SoundPitch;
            TextMeshProUGUI testLabel = MenuUI.Text(parent, cfg.crtFont, "> MİKROFON TESTİ", 26, MenuColors.Phosphor.A(0.75f));
            MenuUI.Place(testLabel.rectTransform, 24, y + 4, 400, 30);
            RectTransform meter = MenuUI.Place(MenuUI.Node("MicTest", parent), 440, y + 8, 420, 22);
            meter.gameObject.AddComponent<MicTestMeter>();
        }

        /// <summary>GÖRÜNTÜ rows that apply at once (the menu adds window mode and resolution in front of these).</summary>
        public static void DisplayLive(RectTransform parent, List<SettingRow> rows, Action refreshRows)
        {
            var vsync = new ToggleRow(parent, "DİKEY SENKRON", () => GameSettings.VSync, v => { GameSettings.VSync = v; refreshRows?.Invoke(); });
            var cap = new StepperRow(parent, "KARE SINIRI", () => SettingsMath.FrameCaps.Length,
                i => SettingsMath.FrameCaps[i] == 0 ? "SINIRSIZ" : SettingsMath.FrameCaps[i] + " FPS",
                () => SettingsMath.FrameCapIndex(GameSettings.FrameCap), i => GameSettings.FrameCap = SettingsMath.FrameCaps[i])
            { IsDisabled = () => GameSettings.VSync, DisabledText = "DİKEY SENKRON AÇIK" };
            var quality = new StepperRow(parent, "GRAFİK KALİTESİ", () => QualitySettings.names.Length, QualityName,
                () => GameSettings.Quality, i => GameSettings.Quality = i);
            var bright = new SliderRow(parent, "PARLAKLIK", SettingsMath.MinBrightness, SettingsMath.MaxBrightness,
                () => GameSettings.Brightness, v => GameSettings.Brightness = v, v => "%" + Mathf.RoundToInt((v + 1f) * 50f));
            rows.AddRange(new SettingRow[] { vsync, cap, quality, bright });
        }

        /// <summary>The brightness calibration strip: three swatches, the darkest should be barely visible.</summary>
        public static void Calibration(RectTransform parent, MainMenuConfig cfg, float y)
        {
            RectTransform strip = MenuUI.Place(MenuUI.Node("Calibration", parent), 24, y, 860, 40);
            string[] words = { "zor görünür", "görünür", "net" };
            float[] greys = { 0.035f, 0.08f, 0.16f };
            for (int i = 0; i < 3; i++)
            {
                UnityEngine.UI.Image sw = MenuUI.Box(strip, new Color(greys[i], greys[i], greys[i], 1f));
                MenuUI.Place(sw.rectTransform, 420 + i * 150, 4, 34, 28);
                TextMeshProUGUI w = MenuUI.Text(strip, cfg.crtFont, words[i], 24, MenuColors.Phosphor.A(0.6f));
                MenuUI.Place(w.rectTransform, 462 + i * 150, 4, 110, 28);
            }
        }

        /// <summary>OYNANIŞ: look, camera, subtitles, markers, motion. <paramref name="subtitleChanged"/> updates a preview.</summary>
        public static void Play(RectTransform parent, List<SettingRow> rows, Action subtitleChanged)
        {
            rows.Add(new SliderRow(parent, "FARE HASSASİYETİ", SettingsMath.MinSensitivity, SettingsMath.MaxSensitivity,
                () => GameSettings.MouseSensitivity, v => GameSettings.MouseSensitivity = v, v => v.ToString("0.0") + "×", 28f));
            rows.Add(new ToggleRow(parent, "Y EKSENİNİ TERS ÇEVİR", () => GameSettings.InvertY, v => GameSettings.InvertY = v));
            rows.Add(new SliderRow(parent, "GÖRÜŞ ALANI", SettingsMath.MinFov, SettingsMath.MaxFov,
                () => GameSettings.FieldOfView, v => GameSettings.FieldOfView = v, v => Mathf.RoundToInt(v) + "°", 40f));
            rows.Add(new SliderRow(parent, "KAMERA SARSINTISI", 0f, 1f, () => GameSettings.CameraShake, v => GameSettings.CameraShake = v, Pct));
            rows.Add(new StepperRow(parent, "ALTYAZI BOYUTU", () => SubtitleSizes.Length, i => SubtitleNames[i],
                () => NearestSubtitle(), i => { GameSettings.SubtitleScale = SubtitleSizes[i]; subtitleChanged?.Invoke(); }));
            rows.Add(new ToggleRow(parent, "TEHLİKE İŞARETLERİ", () => GameSettings.DangerMarkers, v => GameSettings.DangerMarkers = v));
            rows.Add(new ToggleRow(parent, "HAREKETİ AZALT", () => GameSettings.ReducedMotion, v => GameSettings.ReducedMotion = v));
        }

        public static int NearestSubtitle()
        {
            float s = GameSettings.SubtitleScale;
            int best = 1;
            for (int i = 0; i < SubtitleSizes.Length; i++)
                if (Mathf.Abs(SubtitleSizes[i] - s) < Mathf.Abs(SubtitleSizes[best] - s)) best = i;
            return best;
        }

        public static string QualityName(int i)
        {
            string n = QualitySettings.names[i];
            if (n.IndexOf("mobile", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("low", StringComparison.OrdinalIgnoreCase) >= 0) return "DÜŞÜK";
            if (n.IndexOf("pc", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("high", StringComparison.OrdinalIgnoreCase) >= 0) return "YÜKSEK";
            return n.ToUpperInvariant();
        }

        static int MicCount() => 1 + (Microphone.devices?.Length ?? 0);

        static string MicName(int i)
        {
            if (i <= 0 || Microphone.devices == null || i > Microphone.devices.Length) return "VARSAYILAN";
            string n = Microphone.devices[i - 1];
            return n.Length > 22 ? n.Substring(0, 21) + "…" : n;
        }

        static int MicIndex()
        {
            string d = VoiceChatSettings.Device;
            int at = string.IsNullOrEmpty(d) || Microphone.devices == null ? -1 : Array.IndexOf(Microphone.devices, d);
            return at < 0 ? 0 : at + 1;
        }
    }
}
