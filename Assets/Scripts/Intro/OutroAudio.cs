using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Synthesised sound of the victory finale (MAIN_GDD › Zafer finali), made like the opening's (no audio files except
    /// the strap creak from the PS1 pack): three beds (open-air wind, near water, the engine) and the cues the shot plan
    /// names — the breach and the water running off the plating, the second wave, the last high drip, the buckle's
    /// single metal tick and the webbing creak, one masked breath, the radio squelch, the last wave's tail. 2D, local.
    /// Routed as music, like the opening's score, because the game's effects are muted while the finale runs.
    /// </summary>
    public sealed class OutroAudio : MonoBehaviour
    {
        const int Rate = 44100;

        AudioSource[] shots;
        int nextShot;
        AudioSource wind, sea, engine;
        float windTarget, seaTarget, engineTarget;
        float volume = 0.8f, master = 1f;

        AudioClip breach, pour, wash, drip, buckle, breath, squelchOn, squelchOff, waveTail;
        AudioClip strapCreak;

        public void Init(float vol, AudioClip strapCreakClip)
        {
            volume = vol;
            strapCreak = strapCreakClip;
            shots = new AudioSource[4];
            for (int i = 0; i < shots.Length; i++)
                shots[i] = Source(false, null);
            wind = Source(true, MakeWind());
            sea = Source(true, MakeSeaBed());
            engine = Source(true, MakeEngine());

            breach = MakeBreach();
            pour = MakePour();
            wash = MakeWash(1.9f, 0.55f, "OutroWash");
            waveTail = MakeWash(1.6f, 0.45f, "OutroWaveTail");
            drip = Make("OutroDrip", 0.35f, (t, r) =>
            {
                float f = Mathf.Lerp(2600f, 1500f, Mathf.Clamp01(t / 0.05f));
                return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 18f) * 0.5f * Mathf.Clamp01(t / 0.002f);
            });
            // One metal tick: a hard click, a short bright ring and a dull knock under it.
            buckle = Make("OutroBuckle", 0.5f, (t, r) =>
                Noise(r) * Mathf.Exp(-t * 900f) * 0.9f
                + Mathf.Sin(2f * Mathf.PI * 3150f * t) * Mathf.Exp(-t * 38f) * 0.22f
                + Mathf.Sin(2f * Mathf.PI * 4870f * t) * Mathf.Exp(-t * 55f) * 0.12f
                + Mathf.Sin(2f * Mathf.PI * 380f * t) * Mathf.Exp(-t * 60f) * 0.3f);
            breath = MakeBreath();
            squelchOn = MakeSquelch(true);
            squelchOff = MakeSquelch(false);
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
            if (loop)
                s.Play();
            return s;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            Ease(wind, windTarget, dt, 1.2f);
            Ease(sea, seaTarget, dt, 1.5f);
            Ease(engine, engineTarget, dt, 1.0f);
        }

        void Ease(AudioSource s, float target, float dt, float rate)
        {
            if (s != null)
                s.volume = Mathf.MoveTowards(s.volume, target * volume * master, dt * rate);
        }

        /// <summary>Set the three beds at once (0..1 each); they glide there. A hard cut passes snap = true.</summary>
        public void SetBeds(float windLevel, float seaLevel, float engineLevel, bool snap = false)
        {
            windTarget = windLevel;
            seaTarget = seaLevel;
            engineTarget = engineLevel;
            if (!snap) return;
            if (wind != null) wind.volume = windTarget * volume * master;
            if (sea != null) sea.volume = seaTarget * volume * master;
            if (engine != null) engine.volume = engineTarget * volume * master;
        }

        /// <summary>Master fade (skip, the card's silent last half second).</summary>
        public void SetMaster(float k) => master = Mathf.Clamp01(k);

        /// <summary>Stops every sound now (the card's silence).</summary>
        public void Silence()
        {
            SetBeds(0f, 0f, 0f, true);
            foreach (var s in shots)
                if (s != null) s.Stop();
        }

        public void Breach() => Play(breach, 1f);
        public void PourOff() => Play(pour, 0.7f);
        public void Wash() => Play(wash, 0.8f);
        public void Drip() => Play(drip, 0.5f, Random.Range(0.97f, 1.03f));
        public void Buckle() => Play(buckle, 0.75f);
        public void StrapCreak() { if (strapCreak != null) Play(strapCreak, 0.55f, 1.25f); }
        public void Breath() => Play(breath, 0.55f);
        public void SquelchOn() => Play(squelchOn, 0.6f);
        public void SquelchOff() => Play(squelchOff, 0.6f);
        public void WaveTail() => Play(waveTail, 0.75f);

        void Play(AudioClip clip, float gain, float pitch = 1f)
        {
            if (clip == null || shots == null)
                return;
            AudioSource s = shots[nextShot];
            nextShot = (nextShot + 1) % shots.Length;
            s.Stop();
            s.clip = clip;
            s.pitch = pitch;
            s.volume = gain * volume * master;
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
                float edge = Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.01f);
                d[i] = Mathf.Clamp(f(t, r) * edge, -1f, 1f);
            }
            return Clip(name, d);
        }

        static AudioClip Clip(string name, float[] d)
        {
            var clip = AudioClip.Create(name, d.Length, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        static float[] WhiteNoise(int n, int seed)
        {
            var r = new System.Random(seed);
            var d = new float[n];
            for (int i = 0; i < n; i++) d[i] = Noise(r);
            return d;
        }

        // One-pole low-pass with a cutoff that may move (Hz per sample from a function of time).
        static void LowPass(float[] d, System.Func<float, float> cutoff)
        {
            float y = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float fc = cutoff(i / (float)Rate);
                float a = 1f - Mathf.Exp(-2f * Mathf.PI * fc / Rate);
                y += a * (d[i] - y);
                d[i] = y;
            }
        }

        static void HighPass(float[] d, float fc)
        {
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * fc / Rate);
            float low = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                low += a * (d[i] - low);
                d[i] -= low;
            }
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 1e-5f;
            foreach (float v in d) m = Mathf.Max(m, Mathf.Abs(v));
            float g = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= g;
        }

        // Loops: the last half second is crossfaded into the start so the bed has no seam.
        static AudioClip Loop(string name, float[] d)
        {
            int x = Rate / 2;
            int n = d.Length - x;
            var o = new float[n];
            for (int i = 0; i < n; i++) o[i] = d[i];
            for (int i = 0; i < x; i++)
            {
                float k = i / (float)x;
                o[i] = d[i] * k + d[n + i] * (1f - k);
            }
            return Clip(name, o);
        }

        static AudioClip MakeWind()
        {
            int n = Rate * 9;
            float[] d = WhiteNoise(n, 11);
            LowPass(d, t => 420f + 260f * Mathf.Sin(2f * Mathf.PI * t / 4.5f) + 120f * Mathf.Sin(2f * Mathf.PI * t / 1.5f));
            LowPass(d, t => 900f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] *= 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * t / 4.5f + 1f);   // slow gusts
            }
            Normalize(d, 0.5f);
            return Loop("OutroWind", d);
        }

        static AudioClip MakeSeaBed()
        {
            int n = Rate * 8;
            float[] d = WhiteNoise(n, 23);
            LowPass(d, t => 1400f + 900f * Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * t / 4f)));
            HighPass(d, 120f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                // Small waves lapping: two slow swells and a quicker slap.
                float lap = 0.45f + 0.35f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * t / 4f)), 2f)
                            + 0.2f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * t / 1.6f + 0.7f)), 6f);
                d[i] *= lap;
            }
            Normalize(d, 0.5f);
            return Loop("OutroSea", d);
        }

        static AudioClip MakeEngine()
        {
            int n = Rate * 4;   // whole cycles of every partial: 4 s
            var d = new float[n];
            var r = new System.Random(5);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float s = Mathf.Sin(2f * Mathf.PI * 36f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 72f * t) * 0.22f
                          + Mathf.Sin(2f * Mathf.PI * 108f * t) * 0.08f;
                s *= 0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * 6f * t);   // the diesel's beat
                d[i] = s + Noise(r) * 0.03f;
            }
            Normalize(d, 0.45f);
            return Clip("OutroEngine", d);
        }

        static AudioClip MakeBreach()
        {
            float sec = 3.2f;
            int n = Mathf.RoundToInt(sec * Rate);
            float[] d = WhiteNoise(n, 31);
            LowPass(d, t => Mathf.Lerp(4200f, 700f, Mathf.Clamp01(t / 2.2f)));
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Clamp01(t / 0.04f) * Mathf.Exp(-t * 1.1f);
                float boom = Mathf.Sin(2f * Mathf.PI * (55f - 12f * t) * t) * Mathf.Exp(-t * 3f) * 0.4f;
                d[i] = d[i] * env + boom;
            }
            Normalize(d, 0.85f);
            return Clip("OutroBreach", d);
        }

        // Water sheeting off wet plating: bright crackle that thins to trickles.
        static AudioClip MakePour()
        {
            float sec = 4.6f;
            int n = Mathf.RoundToInt(sec * Rate);
            float[] d = WhiteNoise(n, 41);
            HighPass(d, 900f);
            LowPass(d, t => 6500f);
            var r = new System.Random(43);
            float trickle = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                if (r.NextDouble() < 0.0016) trickle = 1f;
                trickle *= 0.9993f;
                float env = Mathf.Clamp01(t / 0.25f) * Mathf.Lerp(1f, 0.15f, Mathf.Clamp01(t / sec));
                d[i] *= env * (0.55f + 0.45f * trickle);
            }
            Normalize(d, 0.6f);
            return Clip("OutroPour", d);
        }

        static AudioClip MakeWash(float sec, float peak, string name)
        {
            int n = Mathf.RoundToInt(sec * Rate);
            float[] d = WhiteNoise(n, name.GetHashCode());
            LowPass(d, t => Mathf.Lerp(600f, 2600f, Mathf.Sin(Mathf.Clamp01(t / sec) * Mathf.PI)));
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float u = Mathf.Clamp01(t / sec);
                d[i] *= Mathf.Sin(u * Mathf.PI) * (1f - u * 0.4f);
            }
            Normalize(d, peak);
            return Clip(name, d);
        }

        // One slow breath through a mask filter: a hollow, narrow hiss with the valve's small rattle on the out-breath.
        static AudioClip MakeBreath()
        {
            float sec = 2.4f;
            int n = Mathf.RoundToInt(sec * Rate);
            float[] d = WhiteNoise(n, 53);
            HighPass(d, 500f);
            LowPass(d, t => 1500f);
            LowPass(d, t => 1800f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float inhale = t < 1.0f ? Mathf.Sin(Mathf.Clamp01(t / 1.0f) * Mathf.PI) : 0f;
                float exhale = t > 1.15f ? Mathf.Sin(Mathf.Clamp01((t - 1.15f) / 1.15f) * Mathf.PI) * 0.8f : 0f;
                float rattle = t > 1.15f && t < 1.3f ? 0.6f + 0.4f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 70f * t)) : 1f;
                d[i] *= (inhale * 0.7f + exhale) * rattle;
            }
            Normalize(d, 0.5f);
            return Clip("OutroBreath", d);
        }

        static AudioClip MakeSquelch(bool open)
        {
            float sec = open ? 0.35f : 0.28f;
            return Make(open ? "OutroSquelchOn" : "OutroSquelchOff", sec, (t, r) =>
            {
                float click = Noise(r) * Mathf.Exp(-t * 700f) * 0.8f;
                float hiss = Noise(r) * (open ? Mathf.Clamp01((t - 0.02f) / 0.03f) * Mathf.Exp(-t * 9f) : Mathf.Exp(-t * 30f)) * 0.25f;
                float tone = Mathf.Sin(2f * Mathf.PI * (open ? 1150f : 900f) * t) * Mathf.Exp(-t * 40f) * 0.15f;
                return click + hiss + tone;
            });
        }
    }
}
