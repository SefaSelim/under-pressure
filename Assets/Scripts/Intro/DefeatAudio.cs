using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Sound of the defeat ending (MAIN_GDD › Kötü son): the PS1 pack's hull sounds for the dying boat (groans, steel
    /// strain, rivets, a distant boom, the metal screech, the steam hiss), a muffled alarm, a deep pressure rumble, the
    /// sonar's ping that gets no echo, terminal ticks, and the radio's static with its squelch. Synthesised parts are
    /// made like the opening's. 2D, local, routed as music (the game's effects are muted while an ending runs).
    /// </summary>
    public sealed class DefeatAudio : MonoBehaviour
    {
        const int Rate = 44100;
        const float PackLoudnessDb = -14f;   // the PS1 clips are levelled to this before the mix (PackClips)

        DefeatConfig cfg;
        AudioSource[] shots;
        int next;
        AudioSource rumble, alarm, radio;
        float rumbleTarget, alarmTarget, radioTarget, master = 1f;
        AudioClip ping, tick, squelchOn, squelchOff;

        public void Init(DefeatConfig config)
        {
            cfg = config;
            shots = new AudioSource[6];
            for (int i = 0; i < shots.Length; i++) shots[i] = Source(false, null);
            rumble = Source(true, MakeRumble());
            alarm = Source(true, MakeAlarm());
            radio = Source(true, MakeStatic());
            ping = Make("DefeatPing", 2.4f, (t, r) =>
            {
                // The opening's sonar ping, but nothing comes back: no echo.
                float f = 1180f * (1f - 0.02f * t);
                return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 2.2f) * Mathf.Clamp01(t / 0.01f) * 0.35f;
            });
            tick = Make("DefeatTick", 0.035f, (t, r) => (Noise(r) * 0.5f + Mathf.Sin(2f * Mathf.PI * 2100f * t) * 0.4f) * Mathf.Exp(-t * 220f));
            squelchOn = Make("DefeatSquelchOn", 0.35f, (t, r) => Noise(r) * Mathf.Exp(-t * 700f) * 0.8f
                + Noise(r) * Mathf.Clamp01((t - 0.02f) / 0.03f) * Mathf.Exp(-t * 9f) * 0.25f);
            squelchOff = Make("DefeatSquelchOff", 0.28f, (t, r) => Noise(r) * Mathf.Exp(-t * 700f) * 0.8f + Noise(r) * Mathf.Exp(-t * 30f) * 0.25f);
        }

        AudioSource Source(bool loop, AudioClip clip)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.loop = loop;
            s.clip = clip;
            s.volume = 0f;
            UnderPressure.Settings.AudioLevels.Route(s, UnderPressure.Settings.AudioChannel.Music);
            if (loop) s.Play();
            return s;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            Ease(rumble, rumbleTarget, dt, 0.8f);
            Ease(alarm, alarmTarget, dt, 1.5f);
            Ease(radio, radioTarget, dt, 2f);
        }

        void Ease(AudioSource s, float target, float dt, float rate)
        {
            if (s != null) s.volume = Mathf.MoveTowards(s.volume, target * cfg.volume * master, dt * rate);
        }

        /// <summary>Beds 0..1: the deep rumble, the muffled alarm, the radio's static.</summary>
        public void SetBeds(float rumbleLevel, float alarmLevel, float radioLevel, bool snap = false)
        {
            rumbleTarget = rumbleLevel; alarmTarget = alarmLevel; radioTarget = radioLevel;
            if (!snap) return;
            rumble.volume = rumbleTarget * cfg.volume * master;
            alarm.volume = alarmTarget * cfg.volume * master;
            radio.volume = radioTarget * cfg.volume * master;
        }

        /// <summary>Muffles the alarm as if heard through water (pitch drop).</summary>
        public void SetAlarmPitch(float p) { if (alarm != null) alarm.pitch = p; }

        public void SetMaster(float k) => master = Mathf.Clamp01(k);

        public void Silence()
        {
            SetBeds(0f, 0f, 0f, true);
            foreach (var s in shots) if (s != null) s.Stop();
        }

        public void Groan() => Pack(Random.value < 0.5f ? cfg.groanLow : cfg.groanSwell, 0.9f, Random.Range(0.85f, 0.95f));
        public void Strain() => Pack(cfg.steelStrain, 0.75f, Random.Range(0.9f, 1.05f));
        public void Rivet() => Pack(cfg.rivetPop, 0.7f, Random.Range(0.95f, 1.1f));
        public void Boom() => Pack(cfg.distantBoom, 0.9f, 0.8f);
        public void Screech() => Pack(cfg.metalScreech, 0.6f, 0.75f);
        public void Hiss() => Pack(cfg.steamHiss, 0.7f, 0.9f);
        public void Ping() => Play(ping, 0.8f, 1f);
        public void Tick() => Play(tick, 0.35f, Random.Range(0.85f, 1.2f));
        public void SquelchOn() => Play(squelchOn, 0.6f, 1f);
        public void SquelchOff() => Play(squelchOff, 0.6f, 1f);

        void Pack(AudioClip clip, float gain, float pitch)
        {
            if (clip == null) return;
            Play(UnderPressure.Audio.PackClips.Loud(clip, PackLoudnessDb), gain, pitch);
        }

        void Play(AudioClip clip, float gain, float pitch)
        {
            if (clip == null || shots == null) return;
            AudioSource s = shots[next];
            next = (next + 1) % shots.Length;
            s.Stop();
            s.clip = clip;
            s.pitch = pitch;
            s.volume = gain * cfg.volume * master;
            s.Play();
        }

        // ------------------------------------------------------------------ synthesis

        delegate float Synth(float t, System.Random r);

        static AudioClip Make(string name, float seconds, Synth f)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
            var d = new float[n];
            var r = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = Mathf.Clamp(f(t, r) * Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.01f), -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        // Deep pressure: low beating sines and slow filtered noise; whole cycles so it loops (4 s).
        static AudioClip MakeRumble() => Make("DefeatRumble", 4f, (t, r) =>
            (Mathf.Sin(2f * Mathf.PI * 31f * t) * 0.4f + Mathf.Sin(2f * Mathf.PI * 31.5f * t) * 0.35f
             + Mathf.Sin(2f * Mathf.PI * 62f * t) * 0.08f * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 0.25f * t))) * 0.7f);

        // A two-tone klaxon, softened (sines, not squares) so it reads as heard through the hull (2 s loop).
        static AudioClip MakeAlarm() => Make("DefeatAlarm", 2f, (t, r) =>
        {
            float f = Mathf.Repeat(t, 1f) < 0.5f ? 660f : 520f;
            float s = Mathf.Sin(2f * Mathf.PI * f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.15f;
            float gate = Mathf.Clamp01(Mathf.Repeat(t, 0.5f) / 0.02f) * Mathf.Clamp01((0.5f - Mathf.Repeat(t, 0.5f)) / 0.02f);
            return s * gate * 0.4f;
        });

        // Radio static: band-limited hiss with crackles (3 s loop; the seam is under the crackle).
        static AudioClip MakeStatic()
        {
            const float sec = 3f;
            int n = Mathf.RoundToInt(sec * Rate);
            var d = new float[n];
            var r = new System.Random(77);
            float lp = 0f, hp = 0f;
            for (int i = 0; i < n; i++)
            {
                float x = Noise(r);
                lp += 0.35f * (x - lp);           // ~4 kHz low-pass
                hp += 0.02f * (lp - hp);          // ~150 Hz high-pass
                float v = (lp - hp) * 0.45f;
                if (r.NextDouble() < 0.0009) v += Noise(r) * 0.9f;   // crackle
                d[i] = v;
            }
            var clip = AudioClip.Create("DefeatStatic", n, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }
    }
}
