using System.Collections.Generic;
using UnderPressure.Menu.Logic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The player's settings from the main menu (MAIN_GDD › Ana menü › Ayarlar), saved on this computer (PlayerPrefs)
    /// and read by the systems they change: master volume (the listener), display (window mode, resolution, vsync,
    /// frame cap, quality, brightness as a global exposure volume), and play (mouse sensitivity, invert Y, field of
    /// view, camera shake, subtitle size, danger markers). Effect / music / voice levels stay in
    /// <see cref="Settings.AudioLevels"/> (the cabin wheels turn the same values). Purely local.
    /// </summary>
    public static class GameSettings
    {
        const string P = "up.settings.";

        public static event System.Action Changed;

        static float F(string k, float d) => PlayerPrefs.GetFloat(P + k, d);
        static int I(string k, int d) => PlayerPrefs.GetInt(P + k, d);
        static void SetF(string k, float v) { PlayerPrefs.SetFloat(P + k, v); Changed?.Invoke(); }
        static void SetI(string k, int v) { PlayerPrefs.SetInt(P + k, v); Changed?.Invoke(); }

        // ------------------------------------------------------------------ play

        public static float MouseSensitivity
        {
            get => SettingsMath.Clamp(F("sens", SettingsMath.DefaultSensitivity), SettingsMath.MinSensitivity, SettingsMath.MaxSensitivity);
            set => SetF("sens", SettingsMath.Clamp(value, SettingsMath.MinSensitivity, SettingsMath.MaxSensitivity));
        }

        public static bool InvertY { get => I("invertY", 0) != 0; set => SetI("invertY", value ? 1 : 0); }

        public static float FieldOfView
        {
            get => SettingsMath.Clamp(F("fov", SettingsMath.DefaultFov), SettingsMath.MinFov, SettingsMath.MaxFov);
            set => SetF("fov", SettingsMath.Clamp(value, SettingsMath.MinFov, SettingsMath.MaxFov));
        }

        /// <summary>Camera shake strength 0..1 (hull impacts).</summary>
        public static float CameraShake { get => SettingsMath.Clamp01(F("shake", 1f)); set => SetF("shake", SettingsMath.Clamp01(value)); }

        public static float SubtitleScale
        {
            get => SettingsMath.Clamp(F("subs", SettingsMath.DefaultSubtitleScale), SettingsMath.MinSubtitleScale, SettingsMath.MaxSubtitleScale);
            set => SetF("subs", SettingsMath.Clamp(value, SettingsMath.MinSubtitleScale, SettingsMath.MaxSubtitleScale));
        }

        public static bool DangerMarkers { get => I("markers", 1) != 0; set => SetI("markers", value ? 1 : 0); }

        /// <summary>Calmer menu: no camera drift, no screen kicks, fewer particles.</summary>
        public static bool ReducedMotion { get => I("calm", 0) != 0; set => SetI("calm", value ? 1 : 0); }

        // ------------------------------------------------------------------ sound

        public static float MasterVolume
        {
            get => SettingsMath.Clamp01(F("master", 1f));
            set { SetF("master", SettingsMath.Clamp01(value)); AudioListener.volume = MasterVolume; }
        }

        // ------------------------------------------------------------------ display

        public static FullScreenMode WindowMode
        {
            get => (FullScreenMode)I("winMode", (int)FullScreenMode.FullScreenWindow);
            set => SetI("winMode", (int)value);
        }

        public static bool VSync { get => I("vsync", 1) != 0; set { SetI("vsync", value ? 1 : 0); ApplyFrameRate(); } }

        public static int FrameCap
        {
            get => SettingsMath.FrameCaps[SettingsMath.FrameCapIndex(I("fps", 0))];
            set { SetI("fps", value); ApplyFrameRate(); }
        }

        public static int Quality
        {
            get => Mathf.Clamp(I("quality", QualitySettings.names.Length - 1), 0, QualitySettings.names.Length - 1);
            set { SetI("quality", value); QualitySettings.SetQualityLevel(Quality, true); ApplyFrameRate(); }
        }

        public static float Brightness
        {
            get => SettingsMath.Clamp(F("bright", 0f), SettingsMath.MinBrightness, SettingsMath.MaxBrightness);
            set { SetF("bright", SettingsMath.Clamp(value, SettingsMath.MinBrightness, SettingsMath.MaxBrightness)); ApplyBrightness(); }
        }

        /// <summary>The resolutions offered (one per size).</summary>
        public static List<SettingsMath.Mode> Modes()
        {
            var all = new List<SettingsMath.Mode>();
            foreach (Resolution r in Screen.resolutions)
                all.Add(new SettingsMath.Mode(r.width, r.height, r.refreshRateRatio.value));
            if (all.Count == 0)
                all.Add(new SettingsMath.Mode(Screen.width, Screen.height, 60));
            List<SettingsMath.Mode> list = SettingsMath.DistinctModes(all);
            if (list.Count == 0)
                list.Add(new SettingsMath.Mode(Screen.width, Screen.height, 60));
            return list;
        }

        /// <summary>Applies a window mode and size now (the confirm countdown can call it again to revert).</summary>
        public static void ApplyDisplay(FullScreenMode mode, int width, int height)
        {
            PlayerPrefs.SetInt(P + "winMode", (int)mode);
            PlayerPrefs.SetInt(P + "w", width);
            PlayerPrefs.SetInt(P + "h", height);
            Screen.SetResolution(width, height, mode);
            Changed?.Invoke();
        }

        public static int SavedWidth => I("w", 0);
        public static int SavedHeight => I("h", 0);

        static void ApplyFrameRate()
        {
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            int cap = FrameCap;
            Application.targetFrameRate = VSync || cap <= 0 ? -1 : cap;
        }

        // A global volume that only carries the brightness (exposure); kept across scenes.
        static Volume brightnessVolume;
        static ColorAdjustments colorAdjust;

        static void ApplyBrightness()
        {
            if (brightnessVolume == null)
            {
                var go = new GameObject("BrightnessVolume (runtime)");
                Object.DontDestroyOnLoad(go);
                brightnessVolume = go.AddComponent<Volume>();
                brightnessVolume.isGlobal = true;
                brightnessVolume.priority = 1000f;
                VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
                colorAdjust = profile.Add<ColorAdjustments>(true);
                colorAdjust.postExposure.overrideState = true;
                foreach (VolumeParameter p in colorAdjust.parameters)
                    if (p != colorAdjust.postExposure) p.overrideState = false;
                brightnessVolume.sharedProfile = profile;
            }
            colorAdjust.postExposure.value = SettingsMath.ExposureFor(Brightness);
            brightnessVolume.enabled = Mathf.Abs(Brightness) > 0.001f;
        }

        /// <summary>Applies every saved setting (at launch, before the first scene).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void ApplyAll()
        {
            AudioListener.volume = MasterVolume;
            if (PlayerPrefs.HasKey(P + "quality"))
                QualitySettings.SetQualityLevel(Quality, true);
            ApplyFrameRate();
            ApplyBrightness();
            if (!Application.isEditor && SavedWidth > 0 && SavedHeight > 0)
                Screen.SetResolution(SavedWidth, SavedHeight, WindowMode);
        }

        /// <summary>Puts one group back to its defaults (0 = sound, 1 = display, 2 = play).</summary>
        public static void ResetGroup(int group)
        {
            switch (group)
            {
                case 0:
                    MasterVolume = 1f;
                    foreach (Settings.AudioChannel c in System.Enum.GetValues(typeof(Settings.AudioChannel)))
                        Settings.AudioLevels.Set(c, 1f);
                    // voice chat: levels back to normal (50 % = ×1), push to talk, default threshold and mic
                    Voice.VoiceChatSettings.Volume = 0.5f;
                    Voice.VoiceChatSettings.MicVolume = 0.5f;
                    Voice.VoiceChatSettings.Mode = Voice.MicMode.PushToTalk;
                    Voice.VoiceChatSettings.Threshold = 0.18f;
                    Voice.VoiceChatSettings.Device = string.Empty;
                    break;
                case 1:
                    VSync = true;
                    FrameCap = 0;
                    Quality = QualitySettings.names.Length - 1;
                    Brightness = 0f;
                    break;
                case 2:
                    MouseSensitivity = SettingsMath.DefaultSensitivity;
                    InvertY = false;
                    FieldOfView = SettingsMath.DefaultFov;
                    CameraShake = 1f;
                    SubtitleScale = SettingsMath.DefaultSubtitleScale;
                    DangerMarkers = true;
                    ReducedMotion = false;
                    break;
            }
            PlayerPrefs.Save();
        }

        public static void Save() => PlayerPrefs.Save();
    }
}
