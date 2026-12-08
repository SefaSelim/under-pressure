using UnityEngine;

namespace UnderPressure.Voice
{
    /// <summary>How the microphone opens (MAIN_GDD › Ses iletişimi — yakın ses).</summary>
    public enum MicMode { PushToTalk = 0, OpenMic = 1 }

    /// <summary>
    /// The player's own voice chat settings, saved on this computer (PlayerPrefs): mic mode, open-mic threshold,
    /// the microphone used by the fallback path, how loud the others are (all, and each player), and how loud this
    /// player's own voice goes out. Every level slider is 0..1 with 0.5 = normal (×1) and 1 = ×3 (user decision
    /// 2026-12-08). Purely local, except the mic level, which travels with the voice so the others hear it louder.
    /// </summary>
    public static class VoiceChatSettings
    {
        const string P = "up.voice.";
        /// <summary>Most a level slider at 100 % multiplies by.</summary>
        public const float MaxGain = 3f;

        /// <summary>Raised after any setting changes.</summary>
        public static event System.Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Changed = null;

        /// <summary>A 0..1 slider value → multiplier: 0 → 0, 0.5 → 1 (normal), 1 → <see cref="MaxGain"/>.</summary>
        public static float ToGain(float slider)
        {
            slider = Mathf.Clamp01(slider);
            return slider <= 0.5f ? slider * 2f : 1f + (slider - 0.5f) * 2f * (MaxGain - 1f);
        }

        public static MicMode Mode
        {
            get => (MicMode)Mathf.Clamp(PlayerPrefs.GetInt(P + "mode", (int)MicMode.PushToTalk), 0, 1);
            set { PlayerPrefs.SetInt(P + "mode", (int)value); Changed?.Invoke(); }
        }

        /// <summary>Open-mic threshold on the 0..1 level meter.</summary>
        public static float Threshold
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat(P + "threshold", 0.18f), 0.02f, 0.9f);
            set { PlayerPrefs.SetFloat(P + "threshold", Mathf.Clamp(value, 0.02f, 0.9f)); Changed?.Invoke(); }
        }

        /// <summary>How loud the other players' voices are (slider 0..1, 0.5 = normal).</summary>
        public static float Volume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(P + "incoming", 0.5f));
            set { PlayerPrefs.SetFloat(P + "incoming", Mathf.Clamp01(value)); Changed?.Invoke(); }
        }

        /// <summary>How loud this player's own voice goes out (slider 0..1, 0.5 = normal); sent with the voice.</summary>
        public static float MicVolume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(P + "outgoing", 0.5f));
            set { PlayerPrefs.SetFloat(P + "outgoing", Mathf.Clamp01(value)); Changed?.Invoke(); }
        }

        /// <summary>One other player's level on this computer (slider 0..1, 0.5 = normal), kept by their name.</summary>
        public static float PlayerVolume(string playerName)
        {
            if (string.IsNullOrEmpty(playerName))
                return 0.5f;
            return Mathf.Clamp01(PlayerPrefs.GetFloat(P + "player." + playerName, 0.5f));
        }

        public static void SetPlayerVolume(string playerName, float value)
        {
            if (string.IsNullOrEmpty(playerName))
                return;
            PlayerPrefs.SetFloat(P + "player." + playerName, Mathf.Clamp01(value));
            Changed?.Invoke();
        }

        /// <summary>Fallback path only (no Steam): the Unity microphone device name; empty = system default.</summary>
        public static string Device
        {
            get => PlayerPrefs.GetString(P + "device", string.Empty);
            set { PlayerPrefs.SetString(P + "device", value ?? string.Empty); Changed?.Invoke(); }
        }
    }
}
