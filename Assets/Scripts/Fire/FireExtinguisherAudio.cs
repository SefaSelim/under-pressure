using UnderPressure.Audio;
using UnderPressure.Settings;
using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The sounds of the fire extinguishers: recorded gas from the sound pack under wet foam, knocks and clicks made in
    /// code like the other stations (<see cref="Oxygen.OxygenAudio"/>). All 3D, on the effects channel, heard by every
    /// peer from its own picture of the bottle; nothing networked.
    /// </summary>
    public sealed class FireExtinguisherAudio : MonoBehaviour
    {
        public enum Cue { Grab, Squeeze, Blast, LetGo, Dry, Sputter, Hang, SetDown, Full, Splat, Drip }

        sealed class Voice
        {
            public AudioSource gas, wet;
            public float level, wetLevel;
        }

        const int SampleRate = 44100;

        FireExtinguisherConfig cfg;
        CabinSoundConfig rec;
        Voice[] voices;
        AudioSource[] oneShots;
        AudioClip wetLoop, gasLoop, clack, dry, clank, thud, tick, strap, puff;
        AudioClip[] splats;
        int next;
        float splatAt;

        public void Init(FireExtinguisherConfig config, int bottles)
        {
            cfg = config;
            rec = CabinSoundConfig.Load();
            voices = new Voice[bottles];
            oneShots = new AudioSource[10];
            for (int i = 0; i < oneShots.Length; i++)
                oneShots[i] = Source("Extinguisher_OneShot_" + i, false);

            wetLoop = MakeWet();
            gasLoop = rec != null && rec.oxyBottleHiss != null ? rec.oxyBottleHiss : wetLoop;
            // Lever on its stop: a short tinny bite.
            clack = Make("ExtClack", 0.12f, (t, r) =>
                (Noise(r) * 0.6f + Sin(2350f, t) * 0.4f) * Mathf.Exp(-t * 420f) + Sin(410f, t) * Mathf.Exp(-t * 60f) * 0.4f);
            // Empty: the same lever with nothing behind it, then its spring.
            dry = Make("ExtDry", 0.2f, (t, r) =>
            {
                float k = t - 0.07f;
                return (Noise(r) * 0.4f + Sin(1500f, t) * 0.35f) * Mathf.Exp(-t * 380f)
                       + (k > 0f ? (Noise(r) * 0.25f + Sin(980f, k) * 0.25f) * Mathf.Exp(-k * 300f) : 0f);
            });
            // Steel bottle into a steel bracket.
            clank = Make("ExtClank", 0.55f, (t, r) =>
            {
                float k = t - 0.085f;
                float ring = (Sin(612f, t) * 0.35f + Sin(1507f, t) * 0.22f + Sin(2790f, t) * 0.1f) * Mathf.Exp(-t * 13f);
                float body = Sin(118f, t) * Mathf.Exp(-t * 34f) * 0.7f;
                float latch = k > 0f ? (Noise(r) * 0.5f + Sin(3100f, k) * 0.3f) * Mathf.Exp(-k * 260f) * 0.7f : 0f;
                return (Noise(r) * Mathf.Exp(-t * 300f) * 0.6f + ring + body + latch) * 0.8f;
            });
            // Set down on the deck plates: a deep knock and the rim settling.
            thud = Make("ExtThud", 0.5f, (t, r) =>
            {
                float knock = (Sin(92f, t) * 0.9f + Sin(176f, t) * 0.4f) * Mathf.Exp(-t * 26f) + Noise(r) * Mathf.Exp(-t * 240f) * 0.35f;
                float k = t - 0.13f, k2 = t - 0.22f;
                float rim = (k > 0f ? Sin(720f, k) * Mathf.Exp(-k * 70f) * 0.22f : 0f)
                            + (k2 > 0f ? Sin(760f, k2) * Mathf.Exp(-k2 * 80f) * 0.12f : 0f);
                return (knock + rim) * 0.9f;
            });
            // The refill valve closes: one dry tick.
            tick = Make("ExtFull", 0.14f, (t, r) => (Sin(1850f, t) * 0.5f + Noise(r) * 0.4f) * Mathf.Exp(-t * 260f)
                                                    + Sin(930f, t) * Mathf.Exp(-t * 48f) * 0.25f);
            // Buckle and strap: three small metal taps.
            strap = Make("ExtStrap", 0.3f, (t, r) =>
                0.7f * (Tap(t, 3300f, r) + Tap(t - 0.055f, 3630f, r) + Tap(t - 0.13f, 4080f, r)));
            // The last breath: air and a few spits.
            puff = Make("ExtPuff", 0.6f, (t, r) =>
            {
                float spit = Mathf.PerlinNoise(t * 38f, 0.4f) > 0.45f ? 1f : 0.25f;
                return Noise(r) * Mathf.Clamp01(t * 60f) * Mathf.Exp(-t * 7f) * spit * 0.75f;
            });
            splats = new AudioClip[4];
            for (int i = 0; i < splats.Length; i++)
            {
                float f = 210f + i * 55f;
                splats[i] = Make("ExtSplat" + i, 0.16f, (t, r) =>
                    Mathf.Sin(2f * Mathf.PI * (f + 900f * t) * t) * Mathf.Exp(-t * 46f) * 0.55f
                    + Noise(r) * Mathf.Exp(-t * 90f) * 0.35f);
            }
        }

        AudioSource Source(string name, bool loop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Logarithmic;
            s.minDistance = cfg.audioMinDistance;
            s.maxDistance = cfg.audioMaxDistance;
            s.dopplerLevel = 0f;
            AudioLevels.Route(s, AudioChannel.Sfx);
            return s;
        }

        /// <summary>The loops of one bottle, every frame: the foam while it sprays, a faint gas hum while it fills.</summary>
        public void Step(int bottle, Vector3 at, float spray, float charge, bool filling, float dt)
        {
            if (voices == null || bottle >= voices.Length)
                return;
            Voice v = voices[bottle];
            if (v == null)
            {
                if (spray <= 0f && !filling)
                    return;
                v = voices[bottle] = new Voice
                {
                    gas = Source("Extinguisher_Gas_" + bottle, true), wet = Source("Extinguisher_Wet_" + bottle, true),
                };
                v.gas.clip = gasLoop;
                v.wet.clip = wetLoop;
            }
            bool foam = spray > 0f;
            float gasGoal = foam ? cfg.hissVolume * spray : filling ? cfg.fillVolume : 0f;
            float wetGoal = foam ? cfg.wetVolume * spray * Mathf.Clamp01(charge / 0.08f) : 0f;   // at the end only air is left
            float k = 1f - Mathf.Exp(-dt * (gasGoal > v.level ? 45f : foam ? 30f : 11f));
            v.level += (gasGoal - v.level) * k;
            v.wetLevel += (wetGoal - v.wetLevel) * k;
            // Thinner and higher as the pressure goes; while filling it creeps up with the gauge.
            float low = 1f - Mathf.Clamp01(charge / 0.2f);
            v.gas.pitch = filling ? Mathf.Lerp(0.5f, 0.8f, charge) : 0.95f + 0.4f * low;
            v.wet.pitch = 1f + 0.18f * low;
            Drive(v.gas, v.level, at);
            Drive(v.wet, v.wetLevel, at);
        }

        static void Drive(AudioSource s, float level, Vector3 at)
        {
            if (level > 0.002f)
            {
                s.transform.position = at;
                s.volume = level;
                if (!s.isPlaying)
                    s.Play();
            }
            else if (s.isPlaying)
                s.Stop();
        }

        public void Play(Cue cue, Vector3 at, float volume = 1f)
        {
            if (oneShots == null)
                return;
            float h = cfg.handlingVolume * volume;
            switch (cue)
            {
                case Cue.Grab:
                    Shot(strap, at, h * 0.6f, 0.08f);
                    if (rec != null) Shot(Pack(rec.oxyPumpGrab), at, h * 0.8f, 0.06f);
                    break;
                case Cue.Squeeze: Shot(clack, at, h * 0.8f, 0.07f); break;
                case Cue.Blast:
                    if (rec != null) Shot(Pack(rec.oxyReleaseHiss), at, cfg.hissVolume * 0.9f * volume, 0.06f);
                    break;
                case Cue.LetGo: Shot(clack, at, h * 0.45f, 0.07f, 0.8f); break;
                case Cue.Dry: Shot(dry, at, h * 0.8f, 0.06f); break;
                case Cue.Sputter: Shot(puff, at, h * 0.8f, 0.06f); break;
                case Cue.Hang: Shot(clank, at, h, 0.05f); break;
                case Cue.SetDown: Shot(thud, at, h, 0.06f); break;
                case Cue.Full: Shot(tick, at, h * 0.6f, 0.02f); break;
                case Cue.Drip: Shot(cfg.drip, at, h * 0.35f, 0.15f, 1.2f); break;
                case Cue.Splat:
                    if (Time.time < splatAt)
                        return;   // a full jet lands 12 times a second: not every one is heard
                    splatAt = Time.time + Random.Range(0.07f, 0.16f);
                    Shot(splats[Random.Range(0, splats.Length)], at, cfg.splatVolume * volume * Random.Range(0.6f, 1f), 0.16f);
                    break;
            }
        }

        AudioClip Pack(AudioClip c) => PackClips.Loud(c, rec.oxyLoudnessDb);

        void Shot(AudioClip clip, Vector3 at, float volume, float jitter, float pitch = 1f)
        {
            if (clip == null)
                return;
            // A source that is still sounding would move and re-pitch its clip: take a free one when there is one.
            AudioSource s = oneShots[next];
            for (int k = 0; k < oneShots.Length && s.isPlaying; k++)
            {
                next = (next + 1) % oneShots.Length;
                s = oneShots[next];
            }
            next = (next + 1) % oneShots.Length;
            s.transform.position = at;
            s.pitch = pitch * (1f + Random.Range(-jitter, jitter));
            s.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        void OnDestroy()
        {
            foreach (AudioClip c in new[] { wetLoop, clack, dry, clank, thud, tick, strap, puff })
                if (c != null) Destroy(c);
            if (splats == null)
                return;
            foreach (AudioClip c in splats)
                if (c != null) Destroy(c);
        }

        // ------------------------------------------------------------ synthesis

        delegate float Synth(float t, System.Random r);

        static AudioClip Make(string name, float seconds, Synth f)
        {
            int n = Mathf.RoundToInt(seconds * SampleRate);
            var d = new float[n];
            var r = new System.Random(name.Length * 7919 + name[name.Length - 1]);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                d[i] = Mathf.Clamp(f(t, r) * Mathf.Clamp01(t / 0.001f) * Mathf.Clamp01((seconds - t) / 0.008f), -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);
        static float Sin(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);
        static float Tap(float t, float hz, System.Random r) =>
            t > 0f ? (Sin(hz, t) * 0.3f + Noise(r) * 0.4f) * Mathf.Exp(-t * 190f) : 0f;

        // Wet foam under pressure: low rushing noise with a bubbling gargle; 1.6 s, ends cross-faded into a loop.
        static AudioClip MakeWet()
        {
            int n = Mathf.RoundToInt(1.8f * SampleRate), fade = Mathf.RoundToInt(0.2f * SampleRate);
            var raw = new float[n];
            var r = new System.Random(1985);
            float a = 0f, b = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate, w = Noise(r);
                a += (w - a) * 0.2f;      // the rush
                b += (w - b) * 0.035f;    // the weight under it
                float gargle = 0.45f + 1.75f * Mathf.PerlinNoise(t * 46f, 0.31f) * Mathf.PerlinNoise(t * 17f, 2.7f);
                raw[i] = Mathf.Clamp((a * 0.95f + b * 1.7f) * gargle, -1f, 1f);
            }
            var d = new float[n - fade];
            for (int i = 0; i < d.Length; i++)
            {
                float u = i < fade ? i / (float)fade : 1f;
                d[i] = u >= 1f ? raw[i] : raw[i] * Mathf.Sqrt(u) + raw[d.Length + i] * Mathf.Sqrt(1f - u);
            }
            var clip = AudioClip.Create("ExtWetLoop", d.Length, 1, SampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }
    }
}
