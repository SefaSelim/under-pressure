using UnderPressure.Intro;
using UnderPressure.Settings;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// The calm background music under the whole run (MAIN_GDD › Ses ve ortam), on the Music channel. Not during the
    /// opening or the ending films: it starts when the opening is over, rising over <see cref="GameMusicConfig.fadeIn"/>,
    /// and goes away when an ending begins. The head plays once, then the loop body is scheduled on the audio clock to
    /// follow it without a gap and loops on its own (sample-accurate; the seam is cut on the beat in the clip itself).
    /// </summary>
    /// <remarks>
    /// Local only: each peer plays its own copy (music needs no sync). Made by the local player like
    /// <see cref="CabinAmbience"/> (<see cref="Ensure"/>), lives in the scene, so a restart starts the song over.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class GameMusic : MonoBehaviour
    {
        GameMusicConfig cfg;
        AudioSource head, body;
        bool started;
        float level;   // 0..1 fade position

        /// <summary>True while a film that has its own sound is up (opening, victory, defeat).</summary>
        public static bool Held => IntroDirector.Active || OutroDirector.Playing || DefeatDirector.Pending || EndingRun.Any;

        /// <summary>Current output volume (for checks).</summary>
        public float Volume => body != null ? body.volume : 0f;
        public bool Started => started;

        /// <summary>Makes the game music once for this scene (called by the local player when it starts).</summary>
        public static GameMusic Ensure()
        {
            GameMusic m = FindAnyObjectByType<GameMusic>();
            if (m != null)
                return m;
            GameMusicConfig c = GameMusicConfig.Load();
            if (c == null || c.loop == null)
            {
                Debug.LogWarning("[Audio] Resources/" + GameMusicConfig.ResourcePath + " missing or empty: no game music.");
                return null;
            }
            var go = new GameObject("GameMusic");
            m = go.AddComponent<GameMusic>();
            m.cfg = c;
            m.head = m.Source("Music_Head", c.intro, false);
            m.body = m.Source("Music_Loop", c.loop, true);
            return m;
        }

        AudioSource Source(string n, AudioClip clip, bool loop)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.clip = clip;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.priority = 8;
            s.bypassReverbZones = true;
            s.volume = 0f;
            AudioLevels.Route(s, AudioChannel.Music);
            return s;
        }

        void Begin()
        {
            started = true;
            double t = AudioSettings.dspTime + 0.1;
            if (cfg.intro != null)
            {
                head.PlayScheduled(t);
                t += (double)cfg.intro.samples / cfg.intro.frequency;
            }
            body.PlayScheduled(t);
        }

        void Update()
        {
            if (cfg == null)
                return;
            bool want = !Held;
            if (want && !started)
                Begin();
            float len = want ? cfg.fadeIn : cfg.fadeOut;
            level = Mathf.MoveTowards(level, want ? 1f : 0f, Time.unscaledDeltaTime / Mathf.Max(0.01f, len));
            // a gentle curve: slow at the quiet end, so the rise is felt, not heard switching on
            float v = cfg.volume * level * level;
            if (head != null) head.volume = v;
            body.volume = v;
        }
    }
}
