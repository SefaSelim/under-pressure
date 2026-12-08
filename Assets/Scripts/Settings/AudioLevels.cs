using UnityEngine;
using UnityEngine.Audio;

namespace UnderPressure.Settings
{
    /// <summary>The three volume channels the cabin's small handwheels turn (MAIN_GDD: Ayarlar — ses çarkları).</summary>
    public enum AudioChannel { Sfx = 0, Music = 1, Voice = 2 }

    /// <summary>
    /// Player volume levels for effects, music and speech (MAIN_GDD: Ayarlar — ses çarkları). Each level is 0..1, saved
    /// on this computer (PlayerPrefs), and applied through the project's mixer
    /// (<c>Resources/Audio/UP_Mixer.mixer</c>: groups SFX, Music, Voice with exposed volumes). Purely local: every
    /// player sets their own. Sources are put in a group by <see cref="Route"/> where they are made (voice lines,
    /// intro score); every other source is routed to SFX by <see cref="AudioRouter"/>.
    /// </summary>
    public static class AudioLevels
    {
        const string MixerResource = "Audio/UP_Mixer";
        static readonly string[] Params = { "SfxVolume", "MusicVolume", "VoiceVolume" };
        static readonly string[] Groups = { "SFX", "Music", "Voice" };
        static readonly string[] Keys = { "ps.volume.sfx", "ps.volume.music", "ps.volume.voice" };

        static AudioMixer mixer;
        static AudioMixerGroup[] groups;
        static float[] levels;

        /// <summary>Raised when a level changes (channel, new level).</summary>
        public static event System.Action<AudioChannel, float> Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            mixer = null;
            master = null;
            groups = null;
            levels = null;
            Changed = null;
        }

        static bool Ensure()
        {
            if (mixer == null)
            {
                mixer = Resources.Load<AudioMixer>(MixerResource);
                if (mixer == null)
                    return false;
                groups = new AudioMixerGroup[Groups.Length];
                for (int i = 0; i < Groups.Length; i++)
                {
                    AudioMixerGroup[] found = mixer.FindMatchingGroups(Groups[i]);
                    groups[i] = found != null && found.Length > 0 ? found[0] : null;
                }
            }
            if (levels == null)
            {
                levels = new float[Keys.Length];
                for (int i = 0; i < Keys.Length; i++)
                    levels[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(Keys[i], 1f));
            }
            return true;
        }

        public static float Get(AudioChannel c) => Ensure() ? levels[(int)c] : 1f;

        public static void Set(AudioChannel c, float value)
        {
            if (!Ensure())
                return;
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(levels[(int)c], value))
                return;
            levels[(int)c] = value;
            PlayerPrefs.SetFloat(Keys[(int)c], value);
            ApplyOne(c);
            Changed?.Invoke(c, value);
        }

        /// <summary>Pushes all saved levels into the mixer (call after the mixer is in use, e.g. from Start).</summary>
        public static void ApplyAll()
        {
            if (!Ensure())
                return;
            for (int i = 0; i < Params.Length; i++)
                ApplyOne((AudioChannel)i);
        }

        static void ApplyOne(AudioChannel c)
        {
            float v = levels[(int)c];
            // Linear level to decibels; silence at the bottom.
            float db = v <= 0.0001f ? -80f : 20f * Mathf.Log10(v);
            mixer.SetFloat(Params[(int)c], db);
        }

        /// <summary>Puts <paramref name="source"/> in the channel's mixer group.</summary>
        public static void Route(AudioSource source, AudioChannel c)
        {
            if (source != null && Ensure())
                source.outputAudioMixerGroup = groups[(int)c];
        }

        /// <summary>The SFX group (used by the router for every source nobody routed).</summary>
        public static AudioMixerGroup SfxGroup => Ensure() ? groups[(int)AudioChannel.Sfx] : null;

        static AudioMixerGroup master;

        /// <summary>The mixer's Master group: for sources that set their own level in code (voice chat).</summary>
        public static AudioMixerGroup MasterGroup
        {
            get
            {
                if (master == null && Ensure())
                {
                    AudioMixerGroup[] found = mixer.FindMatchingGroups("Master");
                    master = found != null && found.Length > 0 ? found[0] : null;
                }
                return master;
            }
        }

        public static void Save() => PlayerPrefs.Save();
    }

    /// <summary>
    /// Sends every audio source that has no mixer group to the SFX group (a few times a second, and on every scene
    /// load), and applies the saved levels. Made once per launch, survives scene reloads. Local only.
    /// </summary>
    public sealed class AudioRouter : MonoBehaviour
    {
        const float Interval = 0.25f;
        float next;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<AudioRouter>() != null)
                return;
            var go = new GameObject("AudioRouter");
            DontDestroyOnLoad(go);
            go.AddComponent<AudioRouter>();
        }

        void Start()
        {
            AudioLevels.ApplyAll();
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            Sweep();
        }

        void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            AudioLevels.Save();
        }

        void OnApplicationQuit() => AudioLevels.Save();

        void OnSceneLoaded(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m)
        {
            AudioLevels.ApplyAll();
            Sweep();
        }

        void Update()
        {
            if (Time.unscaledTime < next)
                return;
            next = Time.unscaledTime + Interval;
            Sweep();
        }

        static void Sweep()
        {
            AudioMixerGroup sfx = AudioLevels.SfxGroup;
            if (sfx == null)
                return;
            foreach (AudioSource s in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (s.outputAudioMixerGroup == null)
                    s.outputAudioMixerGroup = sfx;
        }
    }
}
