using DG.Tweening;
using UnderPressure.Settings;
using UnityEngine;

namespace UnderPressure.Menu
{
    /// <summary>
    /// Sounds of the main menu (MAIN_GDD › Ana menü; UX spec §9). UI sounds are made in code like the torpedo's
    /// (bakelite relay ticks, toggle clacks, a teletype bell, a rubber stamp, sonar pings) and play on the Effects
    /// channel; the ambient bed (deep hull pressure, outer water, random hull creaks) plays on the Music channel, so the
    /// cabin wheels and the settings sliders control them.
    /// </summary>
    public sealed class MenuAudio : MonoBehaviour
    {
        public enum Cue { Hover, Select, Back, Page, Tab, Slider, ToggleOn, ToggleOff, Stepper, Denied, Dialog, Countdown, Relay, Ping, Type, Stamp, PlaySelect, PlayPing, Radio, Strike, Chat }

        MainMenuConfig cfg;
        AudioSource ui, bed, water, creak, music;
        AudioLowPassFilter musicLowPass;
        bool musicOn;          // the menu wants the music (false after the dive)
        float musicRestartAt = -1f;
        float musicTarget;     // current volume target (ducking)
        AudioClip[] clips;
        readonly float[] lastPlayed = new float[32];
        int sr;
        float nextCreak;
        System.Random rng = new System.Random(29);
        float bedVolume = 0.6f;
        AudioLowPassFilter lowPass;

        bool uiOnly;

        /// <summary><paramref name="uiOnly"/>: only the UI sounds, no ambient bed (the cabin's crew panel).</summary>
        public static MenuAudio Create(Transform parent, MainMenuConfig cfg, bool uiOnly = false)
        {
            var go = new GameObject("MenuAudio");
            go.transform.SetParent(parent, false);
            var a = go.AddComponent<MenuAudio>();
            a.cfg = cfg;
            a.uiOnly = uiOnly;
            a.Build();
            return a;
        }

        AudioSource Src(string n, AudioChannel ch, bool loop)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.loop = loop;
            AudioLevels.Route(s, ch);
            return s;
        }

        void Build()
        {
            sr = AudioSettings.outputSampleRate;
            ui = Src("MenuUI", AudioChannel.Sfx, false);
            bed = Src("MenuBed", AudioChannel.Music, true);
            water = Src("MenuWater", AudioChannel.Music, true);
            creak = Src("MenuCreak", AudioChannel.Music, false);
            lowPass = bed.gameObject.AddComponent<AudioLowPassFilter>();
            lowPass.cutoffFrequency = 22000f;
            var wl = water.gameObject.AddComponent<AudioLowPassFilter>();
            wl.cutoffFrequency = 22000f;

            clips = new AudioClip[System.Enum.GetValues(typeof(Cue)).Length];
            clips[(int)Cue.Hover] = Click("mHover", 2400f, 0.018f, 0.55f, 0.6f);
            clips[(int)Cue.Select] = Clack("mSelect", 0.09f, 900f, 1.0f);
            clips[(int)Cue.Back] = Clack("mBack", 0.08f, 640f, 0.85f);
            clips[(int)Cue.Page] = Page();
            clips[(int)Cue.Tab] = Click("mTab", 1500f, 0.05f, 0.9f, 1.2f);
            clips[(int)Cue.Slider] = Click("mSlider", 3100f, 0.012f, 0.7f, 0.3f);
            clips[(int)Cue.ToggleOn] = Clack("mOn", 0.07f, 1100f, 1f);
            clips[(int)Cue.ToggleOff] = Clack("mOff", 0.07f, 720f, 0.9f);
            clips[(int)Cue.Stepper] = Click("mStep", 1800f, 0.03f, 0.8f, 0.9f);
            clips[(int)Cue.Denied] = Thunk();
            clips[(int)Cue.Dialog] = Bell();
            clips[(int)Cue.Countdown] = Click("mCount", 2000f, 0.025f, 0.9f, 1f);
            clips[(int)Cue.Relay] = Relay();
            clips[(int)Cue.Ping] = PingClip("mPing", 1150f, 3.2f, 0.45f);
            clips[(int)Cue.Type] = Click("mType", 2800f, 0.02f, 0.75f, 0.8f);
            clips[(int)Cue.Stamp] = Stamp();
            clips[(int)Cue.PlaySelect] = Clack("mPlay", 0.16f, 520f, 1.2f);
            clips[(int)Cue.PlayPing] = PingClip("mPlayPing", 820f, 4.5f, 0.9f);
            // the lobby's cues (Docs/MainMenu/LOBBY_SPEC.md §8)
            clips[(int)Cue.Radio] = Radio();
            clips[(int)Cue.Strike] = Strike();
            clips[(int)Cue.Chat] = Click("mChat", 2400f, 0.02f, 0.75f, 1.0f);

            if (!uiOnly && cfg.music != null)
            {
                music = Src("MenuMusic", AudioChannel.Music, false);
                music.clip = cfg.music;
                music.volume = 0f;
                music.priority = 0;
                musicLowPass = music.gameObject.AddComponent<AudioLowPassFilter>();
                musicLowPass.cutoffFrequency = 22000f;
                bedVolume *= cfg.bedUnderMusic;
            }

            if (!uiOnly && cfg.bedLoop != null) { bed.clip = cfg.bedLoop; bed.volume = 0f; bed.Play(); }
            if (!uiOnly && cfg.waterLoop != null) { water.clip = cfg.waterLoop; water.volume = 0f; water.Play(); }
            nextCreak = Time.unscaledTime + Random.Range(6f, 10f);
        }

        void OnDestroy()
        {
            if (clips != null)
                foreach (AudioClip c in clips)
                    if (c != null) Destroy(c);
        }

        /// <summary>Fades the ambient bed in.</summary>
        public void StartBed(float seconds)
        {
            bed.DOFade(bedVolume, seconds).SetUpdate(true).SetLink(gameObject);
            water.DOFade(bedVolume * 0.55f, seconds).SetUpdate(true).SetLink(gameObject);
            StartMusic(seconds);
        }

        /// <summary>Starts the theme past its silent head and fades it in.</summary>
        void StartMusic(float seconds)
        {
            if (music == null) return;
            musicOn = true;
            musicTarget = cfg.musicVolume;
            music.time = Mathf.Clamp(cfg.musicStart, 0f, music.clip.length - 1f);
            music.Play();
            music.DOKill();
            music.DOFade(musicTarget, Mathf.Max(0.1f, seconds)).SetUpdate(true).SetLink(gameObject);
        }

        /// <summary>Ducks the bed while a dialog is open.</summary>
        public void Duck(bool on)
        {
            if (uiOnly) return;
            float k = on ? 0.63f : 1f;
            bed.DOFade(bedVolume * k, 0.2f).SetUpdate(true).SetLink(gameObject);
            water.DOFade(bedVolume * 0.55f * k, 0.2f).SetUpdate(true).SetLink(gameObject);
            if (music != null && musicOn)
            {
                musicTarget = cfg.musicVolume * k;
                music.DOKill();
                music.DOFade(musicTarget, 0.25f).SetUpdate(true).SetLink(gameObject);
            }
        }

        /// <summary>OYNA: the bed sinks (low-pass sweep) and fades out.</summary>
        public void Dive(float seconds)
        {
            DOTween.To(() => lowPass.cutoffFrequency, v => lowPass.cutoffFrequency = v, 800f, seconds).SetUpdate(true).SetLink(gameObject);
            bed.DOFade(0f, seconds).SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
            water.DOFade(0f, seconds * 0.8f).SetUpdate(true).SetLink(gameObject);
            if (music != null)
            {
                // the theme goes under water with the boat: muffled first, then gone
                musicOn = false;
                music.DOKill();
                DOTween.To(() => musicLowPass.cutoffFrequency, v => musicLowPass.cutoffFrequency = v, 500f, seconds * 0.7f)
                    .SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
                music.DOFade(0f, seconds).SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
            }
            if (cfg.groan != null) creak.PlayOneShot(cfg.groan, 0.6f);
        }

        /// <summary>Plays a cue; <paramref name="pitch"/> shifts it (the lobby's last countdown tick is sharper).</summary>
        public void Play(Cue cue, float volume = 1f, float pitchVariance = 0.04f, float pitch = 1f)
        {
            int i = (int)cue;
            if (clips == null || clips[i] == null) return;
            if (Time.unscaledTime - lastPlayed[i] < 0.04f && cue != Cue.Type) return;   // 40 ms per event
            lastPlayed[i] = Time.unscaledTime;
            ui.pitch = pitch * (1f + (float)(rng.NextDouble() * 2 - 1) * pitchVariance);
            ui.PlayOneShot(clips[i], Mathf.Clamp01(volume));
        }

        void Update()
        {
            // the theme ends on its own fade-out; after a short breath it starts again (past the silent head)
            if (music != null && musicOn && !music.isPlaying)
            {
                if (musicRestartAt < 0f) musicRestartAt = Time.unscaledTime + cfg.musicGap;
                else if (Time.unscaledTime >= musicRestartAt)
                {
                    musicRestartAt = -1f;
                    music.time = Mathf.Clamp(cfg.musicStart, 0f, music.clip.length - 1f);
                    music.volume = musicTarget;
                    music.Play();
                }
            }

            if (!uiOnly && cfg.creaks != null && cfg.creaks.Length > 0 && Time.unscaledTime >= nextCreak && bed.volume > 0.05f)
            {
                nextCreak = Time.unscaledTime + Random.Range(9f, 16f);
                creak.pitch = Random.Range(0.85f, 1.05f);
                creak.PlayOneShot(cfg.creaks[Random.Range(0, cfg.creaks.Length)], Random.Range(0.25f, 0.45f));
            }
        }

        // ------------------------------------------------------------------ clips

        float Noise() => (float)(rng.NextDouble() * 2 - 1);

        AudioClip Make(string n, float[] d)
        {
            float peak = 0f;
            foreach (float v in d) peak = Mathf.Max(peak, Mathf.Abs(v));
            if (peak > 0f) for (int i = 0; i < d.Length; i++) d[i] *= 0.9f / peak;
            AudioClip c = AudioClip.Create(n, d.Length, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        // a small bakelite tick: a band-limited click with a short body resonance
        AudioClip Click(string n, float freq, float len, float bright, float body)
        {
            var d = new float[(int)(sr * (len + 0.03f))];
            float lp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * (3000f + 6000f * bright) / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                float click = lp * Mathf.Exp(-t / (len * 0.25f));
                float res = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-t / len) * 0.5f * body;
                d[i] = click + res;
            }
            return Make(n, d);
        }

        // a toggle switch: two contacts (down, then the latch) with a metal body
        AudioClip Clack(string n, float len, float body, float weight)
        {
            var d = new float[(int)(sr * (len + 0.12f))];
            float lp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * 4500f / sr);
            float second = len * 0.35f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                float e1 = Mathf.Exp(-t / 0.006f);
                float e2 = t > second ? Mathf.Exp(-(t - second) / 0.009f) * 0.8f : 0f;
                float thump = Mathf.Sin(2f * Mathf.PI * body * t) * Mathf.Exp(-t / (0.03f * weight)) * 0.6f * weight;
                d[i] = lp * (e1 + e2) + thump;
            }
            return Make(n, d);
        }

        AudioClip Page()
        {
            // switch + a short paper slide
            var d = new float[(int)(sr * 0.32f)];
            float lp = 0f, hp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * 5000f / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float nz = Noise();
                lp += a * (nz - lp);
                hp = nz - lp;
                float sw = lp * Mathf.Exp(-t / 0.006f);
                float slide = t > 0.03f ? hp * 0.35f * Mathf.Sin(Mathf.Clamp01((t - 0.03f) / 0.26f) * Mathf.PI) : 0f;
                d[i] = sw + slide;
            }
            return Make("mPage", d);
        }

        AudioClip Thunk()
        {
            var d = new float[(int)(sr * 0.14f)];
            float lp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * 700f / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                d[i] = (lp * 2f + Mathf.Sin(2f * Mathf.PI * 140f * t) * 0.6f) * Mathf.Exp(-t / 0.03f);
            }
            return Make("mDenied", d);
        }

        AudioClip Bell()
        {
            // a low two-tone teletype bell
            var d = new float[(int)(sr * 0.7f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float f = t < 0.12f ? 880f : 660f;
                float lt = t < 0.12f ? t : t - 0.12f;
                float env = Mathf.Exp(-lt / 0.22f) * Mathf.Min(1f, lt / 0.003f);
                d[i] = (Mathf.Sin(2f * Mathf.PI * f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * f * 2.76f * t)) * env * 0.5f;
            }
            return Make("mBell", d);
        }

        AudioClip Relay()
        {
            var d = new float[(int)(sr * 0.25f)];
            float lp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * 6000f / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                float e = Mathf.Exp(-t / 0.004f) + (t > 0.09f ? Mathf.Exp(-(t - 0.09f) / 0.004f) : 0f);
                d[i] = lp * e + Mathf.Sin(2f * Mathf.PI * 50f * t) * 0.15f * Mathf.Exp(-t / 0.1f);
            }
            return Make("mRelay", d);
        }

        AudioClip PingClip(string n, float freq, float len, float tail)
        {
            // a sonar ping: a sine with a soft attack and a long, slightly detuned echo tail
            var d = new float[(int)(sr * len)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Min(1f, t / 0.01f) * Mathf.Exp(-t / (0.35f + tail));
                float echo = t > 0.42f ? Mathf.Exp(-(t - 0.42f) / (0.6f + tail)) * 0.35f * Mathf.Sin(2f * Mathf.PI * freq * 0.997f * t) : 0f;
                d[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env + echo;
            }
            return Make(n, d);
        }

        AudioClip Radio()
        {
            // a radio squelch: a 4 ms open click, a band-passed noise burst (1.2-3.5 kHz) and a short 1 kHz tone tail
            var d = new float[(int)(sr * 0.27f)];
            float lpLow = 0f, lpHigh = 0f;
            float aLow = 1f - Mathf.Exp(-2f * Mathf.PI * 1200f / sr), aHigh = 1f - Mathf.Exp(-2f * Mathf.PI * 3500f / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float nz = Noise();
                lpLow += aLow * (nz - lpLow);
                lpHigh += aHigh * (nz - lpHigh);
                float band = lpHigh - lpLow;
                float burst = t < 0.18f ? Mathf.Min(1f, t / 0.003f) * (1f - 0.35f * t / 0.18f) : Mathf.Exp(-(t - 0.18f) / 0.004f);
                float click = t < 0.004f ? nz * (1f - t / 0.004f) * 0.8f : 0f;
                float tail = t >= 0.18f && t < 0.24f ? Mathf.Sin(2f * Mathf.PI * 1000f * t) * 0.35f * (1f - (t - 0.18f) / 0.06f) : 0f;
                d[i] = band * 2.2f * burst + click + tail;
            }
            return Make("mRadio", d);
        }

        AudioClip Strike()
        {
            // a marker scratch: high-passed noise whose cutoff sweeps down (above 3 kHz) with a rough ~40 Hz flutter
            var d = new float[(int)(sr * 0.24f)];
            float lp = 0f, phase = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float cut = Mathf.Lerp(8000f, 3000f, Mathf.Clamp01(t / 0.2f));
                float a = 1f - Mathf.Exp(-2f * Mathf.PI * cut / sr);
                float nz = Noise();
                lp += a * (nz - lp);
                float hp = nz - lp;
                phase += 2f * Mathf.PI * (40f + Noise() * 12f) / sr;
                float flutter = 0.55f + 0.45f * Mathf.Sin(phase);
                float env = Mathf.Min(1f, t / 0.006f) * (t < 0.2f ? 1f : Mathf.Exp(-(t - 0.2f) / 0.01f));
                d[i] = hp * flutter * env;
            }
            return Make("mStrike", d);
        }

        AudioClip Stamp()
        {
            // a rubber stamp on wood: a dull body thump and a short slap
            var d = new float[(int)(sr * 0.3f)];
            float lp = 0f, a = 1f - Mathf.Exp(-2f * Mathf.PI * 1600f / sr);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                d[i] = lp * Mathf.Exp(-t / 0.012f) * 1.4f + Mathf.Sin(2f * Mathf.PI * (95f - 40f * t) * t) * Mathf.Exp(-t / 0.07f);
            }
            return Make("mStamp", d);
        }
    }
}
