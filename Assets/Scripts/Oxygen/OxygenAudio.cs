using UnityEngine;

namespace UnderPressure.Oxygen
{
    /// <summary>
    /// Procedural sound of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), no audio files, like
    /// <see cref="Power.PowerAudio"/>:
    /// <list type="bullet">
    /// <item>loops: the siren (a slow wail from 75 %, a fast harsh wail from 90 %, cross-faded), the "psss" of each
    /// valve while venting (pitch falls with the pressure);</item>
    /// <item>one-shots: steel groans of the swelling cylinders (more often the higher the pressure), the pump engaging,
    /// the locked pump of a lone player, the valve cracking open and seating, and the burst with the ringing after it.</item>
    /// </list>
    /// </summary>
    /// <remarks>Local presentation; <see cref="OxygenPresenter"/> drives it on every peer. Where the cabin's recorded
    /// pack (<see cref="Audio.CabinSoundConfig"/>, <c>Assets/Audio/PS1/Oxygen</c>) has a clip it is played instead of, or
    /// layered over, the synthesised cue: pump grab/push/return, the valve release hiss, a recorded gas layer under the
    /// vent loop, the cylinder strain (alternating with the synth groans), the burst's hit over the synth tail, the
    /// faint leak of the swelling cylinders from 50 % and the gauge ticks from 70 %. Without the config the old synth
    /// sounds play alone.</remarks>
    [DisallowMultipleComponent]
    public sealed class OxygenAudio : MonoBehaviour
    {
        public enum Cue { PumpEngage, PumpLocked, PumpRelease, ValveOpen, ValveClose, Groan, Blast, Ringing, PumpPush }

        OxygenConfig cfg;
        int sampleRate;
        AudioSource sirenSlow, sirenFast, hissA, hissB;
        AudioSource[] oneShots;
        AudioSource flat;
        int next;
        AudioClip engage, locked, release, valveOpen, valveClose, blast, ringing;
        AudioClip[] groans;
        bool ready;

        // Recorded layers (null without the cabin sound config).
        Audio.CabinSoundConfig rec;
        AudioSource ventA2, ventB2, leakA, leakB, gauge;
        int groanTurn;
        float gaugeNextAt, gaugeLastShown = -1f, gaugeVentFrom = -1f;
        struct Pending { public float at; public Cue cue; public Vector3 pos; public float vol; }
        readonly System.Collections.Generic.List<Pending> pending = new System.Collections.Generic.List<Pending>();

        public void Init(OxygenConfig config, Transform horn, Transform ventA, Transform ventB, Transform station)
        {
            cfg = config;
            sampleRate = AudioSettings.outputSampleRate;
            float min = cfg != null ? cfg.audioMinDistance : 1.5f;
            float max = cfg != null ? cfg.audioMaxDistance : 22f;

            sirenSlow = Source("O2_SirenSlow", horn != null ? horn : station, min * 2f, max * 1.5f, true);
            sirenFast = Source("O2_SirenFast", horn != null ? horn : station, min * 2f, max * 1.5f, true);
            sirenSlow.clip = MakeWail("O2WailSlow", 2.4f, 470f, 830f, false);
            sirenFast.clip = MakeWail("O2WailFast", 0.6f, 620f, 1080f, true);
            hissA = Source("O2_HissA", ventA != null ? ventA : station, min * 0.6f, max, true);
            hissB = Source("O2_HissB", ventB != null ? ventB : station, min * 0.6f, max, true);
            AudioClip hiss = MakeHiss();
            hissA.clip = hiss;
            hissB.clip = hiss;
            foreach (AudioSource s in new[] { sirenSlow, sirenFast, hissA, hissB })
            {
                s.volume = 0f;
                s.Play();
            }
            hissB.timeSamples = hiss.samples / 2; // the two valves never phase together

            oneShots = new AudioSource[8]; // recorded cues layer over the synth ones
            for (int i = 0; i < oneShots.Length; i++)
                oneShots[i] = Source("O2_OneShot_" + i, station, min, max, false);
            var fg = new GameObject("O2_Flat");
            fg.transform.SetParent(transform, false);
            flat = fg.AddComponent<AudioSource>();
            flat.playOnAwake = false;
            flat.spatialBlend = 0f;

            engage = MakeEngage();
            locked = MakeLocked();
            release = MakeRelease();
            valveOpen = MakeValveOpen();
            valveClose = MakeValveClose();
            blast = MakeBlast();
            ringing = MakeRinging();
            groans = new[] { MakeGroan("O2Groan0", 1.3f, 62f), MakeGroan("O2Groan1", 1.0f, 81f), MakeGroan("O2Groan2", 1.6f, 54f) };

            rec = Audio.CabinSoundConfig.Load();
            if (rec != null && rec.oxyBottleHiss != null)
            {
                ventA2 = Source("O2_VentRecA", ventA != null ? ventA : station, min * 0.6f, max, true);
                ventB2 = Source("O2_VentRecB", ventB != null ? ventB : station, min * 0.6f, max, true);
                foreach (AudioSource s in new[] { ventA2, ventB2 })
                {
                    s.clip = rec.oxyBottleHiss;
                    s.volume = 0f;
                    s.Play();
                }
                ventB2.timeSamples = rec.oxyBottleHiss.samples / 2;
            }
            ready = true;
        }

        /// <summary>Places the recorded leak loops on the cylinders and the tick on the gauge (after <see cref="Init"/>).</summary>
        public void InitRecorded(Vector3 bottleA, Vector3 bottleB, Transform gaugeAt)
        {
            if (!ready || rec == null)
                return;
            if (rec.oxyBottleHiss != null)
            {
                leakA = Source("O2_LeakA", transform, 0.8f, 6f, true);
                leakB = Source("O2_LeakB", transform, 0.8f, 6f, true);
                leakA.transform.position = bottleA;
                leakB.transform.position = bottleB;
                foreach (AudioSource s in new[] { leakA, leakB })
                {
                    s.clip = rec.oxyBottleHiss;
                    s.volume = 0f;
                    s.priority = 160;
                    s.Play();
                }
                leakB.timeSamples = rec.oxyBottleHiss.samples / 2;
            }
            if (rec.oxyGaugeTick != null)
            {
                gauge = Source("O2_GaugeTick", gaugeAt != null ? gaugeAt : transform, 1f, 8f, false);
                gauge.rolloffMode = AudioRolloffMode.Linear;
            }
        }

        /// <summary>
        /// Per frame: the faint leak of the cylinders (from 50 %, louder and higher as the pressure climbs, gone while
        /// the valves blow) and the gauge's ticks (from 70 % while filling, faster toward 100 %; while venting one per
        /// few percent lost). Also plays the delayed cues.
        /// </summary>
        public void UpdatePressureSounds(float shown, bool venting, bool burst, float dt)
        {
            if (!ready)
                return;
            FlushPending();
            if (rec == null)
                return;
            if (leakA != null)
            {
                float goal = burst || venting || shown < 50f ? 0f
                    : Mathf.Lerp(rec.oxyLeakMin, rec.oxyLeakMax, Mathf.InverseLerp(50f, 100f, shown));
                float k = 1f - Mathf.Exp(-dt / (venting ? 0.15f : 0.5f));
                float pitch = Mathf.Lerp(0.92f, 1.05f, Mathf.InverseLerp(50f, 100f, shown));
                foreach (AudioSource s in new[] { leakA, leakB })
                {
                    s.volume += (goal - s.volume) * k;
                    s.pitch = pitch;
                }
            }
            if (gauge == null || burst)
                return;
            if (venting)
            {
                if (gaugeVentFrom < 0f) gaugeVentFrom = shown;
                if (gaugeVentFrom - shown >= rec.oxyGaugeVentStep)
                {
                    gaugeVentFrom = shown;
                    Tick();
                }
            }
            else
            {
                gaugeVentFrom = -1f;
                if (shown >= rec.oxyGaugeFrom && shown > gaugeLastShown && Time.time >= gaugeNextAt)
                {
                    float u = Mathf.InverseLerp(rec.oxyGaugeFrom, 100f, shown);
                    gaugeNextAt = Time.time + Mathf.Lerp(rec.oxyGaugeInterval.x, rec.oxyGaugeInterval.y, u);
                    Tick();
                }
            }
            gaugeLastShown = shown;
        }

        void Tick()
        {
            gauge.pitch = Random.Range(0.92f, 1.08f);
            gauge.PlayOneShot(L(rec.oxyGaugeTick), Random.Range(rec.oxyGaugeVolume.x, rec.oxyGaugeVolume.y));
        }

        void FlushPending()
        {
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (Time.time < pending[i].at)
                    continue;
                Pending p = pending[i];
                pending.RemoveAt(i);
                Play(p.cue, p.pos, p.vol);
            }
        }

        /// <summary>Plays <paramref name="cue"/> after <paramref name="delay"/> seconds (the second valve a beat later).</summary>
        public void PlayLater(Cue cue, Vector3 at, float volume, float delay) =>
            pending.Add(new Pending { at = Time.time + delay, cue = cue, pos = at, vol = volume });

        AudioSource Source(string name, Transform at, float min, float max, bool loop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(at != null ? at : transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Logarithmic;
            s.minDistance = min;
            s.maxDistance = max;
            s.dopplerLevel = 0f;
            return s;
        }

        /// <summary>Siren tier 0 (off), 1 (yellow, slow wail) or 2 (red, fast); cross-faded with a short glide.</summary>
        public void SetSiren(int tier, float dt)
        {
            if (!ready)
                return;
            float v = cfg != null ? cfg.sirenVolume : 0.385f;
            float k = 1f - Mathf.Exp(-dt * 9f);
            sirenSlow.volume += ((tier == 1 ? v : 0f) - sirenSlow.volume) * k;
            sirenFast.volume += ((tier == 2 ? v * 1.1f : 0f) - sirenFast.volume) * k;
        }

        /// <summary>Valve hiss level 0…1 (1 = full blast) and pitch 0…1 (falls as the pressure goes).</summary>
        public void SetHiss(float level, float pitch01, float dt)
        {
            if (!ready)
                return;
            float v = (cfg != null ? cfg.hissVolume : 0.7f) * Mathf.Clamp01(level);
            float k = 1f - Mathf.Exp(-dt * (level > hissA.volume ? 40f : 7f)); // snaps open, sighs shut
            hissA.volume += (v - hissA.volume) * k;
            hissB.volume += (v - hissB.volume) * k;
            float pitch = Mathf.Lerp(0.72f, 1.12f, Mathf.Clamp01(pitch01));
            hissA.pitch = pitch;
            hissB.pitch = pitch * 1.03f;
            if (ventA2 != null)
            {
                // The recorded gas under the synth loop: same envelope and falling pitch, a little body and grit.
                float v2 = v * rec.oxyVentLayer;
                ventA2.volume += (v2 - ventA2.volume) * k;
                ventB2.volume += (v2 - ventB2.volume) * k;
                ventA2.pitch = pitch * 0.96f;
                ventB2.pitch = pitch;
            }
        }

        public void Play(Cue cue, Vector3 at, float volume = 1f)
        {
            if (!ready)
                return;
            if (PlayRecorded(cue, at, ref volume))
                return;
            AudioClip clip;
            float jitter = 0.05f;
            bool flatOut = false;
            switch (cue)
            {
                case Cue.PumpPush: return; // recorded only
                case Cue.PumpEngage: clip = engage; break;
                case Cue.PumpLocked: clip = locked; jitter = 0.07f; break;
                case Cue.PumpRelease: clip = release; jitter = 0.08f; break;
                case Cue.ValveOpen: clip = valveOpen; jitter = 0.03f; break;
                case Cue.ValveClose: clip = valveClose; break;
                case Cue.Groan:
                    clip = groans[Random.Range(0, groans.Length)];
                    jitter = 0.12f;
                    volume *= cfg != null ? cfg.creakVolume : 0.45f;
                    break;
                case Cue.Blast: clip = blast; jitter = 0.02f; volume *= cfg != null ? cfg.blastVolume : 1f; break;
                default: clip = ringing; jitter = 0f; flatOut = true; break;
            }
            AudioSource s;
            if (flatOut)
                s = flat;
            else
            {
                s = NextOneShot(at, 0f, 0f); // min/max set just below
                // The burst is heard through the whole hull.
                s.maxDistance = cue == Cue.Blast ? 80f : (cfg != null ? cfg.audioMaxDistance : 22f);
                s.minDistance = cue == Cue.Blast ? 6f : (cfg != null ? cfg.audioMinDistance : 1.5f);
            }
            s.pitch = 1f + Random.Range(-jitter, jitter);
            s.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        /// <summary>Silences every loop at once (the burst cuts the siren and the valves).</summary>
        public void Kill()
        {
            if (!ready)
                return;
            sirenSlow.volume = sirenFast.volume = hissA.volume = hissB.volume = 0f;
            foreach (AudioSource s in new[] { ventA2, ventB2, leakA, leakB })
                if (s != null) s.volume = 0f;
            pending.Clear();
        }

        /// <summary>A recorded clip levelled with the rest of the pack (<see cref="Audio.PackClips"/>).</summary>
        AudioClip L(AudioClip c) => Audio.PackClips.Loud(c, rec.oxyLoudnessDb);

        AudioSource NextOneShot(Vector3 at, float min, float max)
        {
            // A source that is still sounding would move and re-pitch its clip: take a free one when there is one.
            AudioSource s = oneShots[next];
            for (int k = 0; k < oneShots.Length && s.isPlaying; k++)
            {
                next = (next + 1) % oneShots.Length;
                s = oneShots[next];
            }
            next = (next + 1) % oneShots.Length;
            s.transform.position = at;
            s.minDistance = min;
            s.maxDistance = max;
            return s;
        }

        /// <summary>
        /// The recorded version of a cue, when the pack has one. Returns true when it fully replaced the synth cue;
        /// otherwise it may have layered a recording and scaled <paramref name="volume"/> for the synth that follows.
        /// </summary>
        bool PlayRecorded(Cue cue, Vector3 at, ref float volume)
        {
            if (rec == null)
                return false;
            float min = cfg != null ? cfg.audioMinDistance : 1.5f;
            float max = cfg != null ? cfg.audioMaxDistance : 22f;
            AudioSource s;
            switch (cue)
            {
                case Cue.PumpEngage:
                    if (rec.oxyPumpGrab == null) return false;
                    s = NextOneShot(at, min, max);
                    s.pitch = Random.Range(0.95f, 1.02f);
                    s.PlayOneShot(L(rec.oxyPumpGrab), Mathf.Clamp01(volume * 1.4f));
                    volume *= 0.45f; // the synth clack stays under it for weight
                    return false;
                case Cue.PumpPush:
                    if (rec.oxyPumpPush == null) return true;
                    s = NextOneShot(at, min, max);
                    s.pitch = Random.Range(0.95f, 1.0f);
                    s.PlayOneShot(L(rec.oxyPumpPush), Mathf.Clamp01(volume));
                    return true;
                case Cue.PumpLocked:
                    if (rec.oxyPumpGrab == null) return false;
                    s = NextOneShot(at, min, max);
                    s.pitch = Random.Range(0.80f, 0.85f);
                    s.PlayOneShot(L(rec.oxyPumpGrab), Mathf.Clamp01(volume * 1.2f));
                    volume *= 0.6f;
                    return false;
                case Cue.PumpRelease:
                    if (rec.oxyPumpReturn == null) return false;
                    s = NextOneShot(at, min, max);
                    s.pitch = Random.Range(0.94f, 1.06f);
                    s.PlayOneShot(L(rec.oxyPumpReturn), Mathf.Clamp01(volume * 1.3f));
                    return true;
                case Cue.ValveOpen:
                    if (rec.oxyReleaseHiss == null) return false;
                    s = NextOneShot(at, min * 0.6f, max);
                    s.pitch = Random.Range(0.97f, 1.03f);
                    s.PlayOneShot(L(rec.oxyReleaseHiss), Mathf.Clamp01(volume));
                    volume *= 0.35f; // keep the synth's metallic tick on the front
                    return false;
                case Cue.Groan:
                    if (rec.oxyBottleStrain == null) return false;
                    groanTurn++;
                    if ((groanTurn & 1) == 0) return false; // every other one stays a synth groan
                    s = NextOneShot(at, min, max);
                    float u = Mathf.Clamp01(volume);
                    s.pitch = Mathf.Lerp(0.94f, 1.06f, u) * Random.Range(0.97f, 1.03f);
                    s.PlayOneShot(L(rec.oxyBottleStrain), Mathf.Clamp01(volume * (cfg != null ? cfg.creakVolume : 0.45f) * 1.2f));
                    return true;
                case Cue.Blast:
                    if (rec.oxyExplosion == null) return false;
                    flat.pitch = 1f;
                    flat.priority = 0;
                    flat.PlayOneShot(rec.oxyExplosion, cfg != null ? cfg.blastVolume : 1f); // as recorded: the loudest hit
                    volume *= 0.8f; // the synth keeps the tear and the long rumble behind the recorded hit
                    return false;
            }
            return false;
        }

        // ------------------------------------------------------------ synthesis

        delegate float Synth(float t, System.Random r);

        AudioClip Make(string name, float seconds, Synth f, bool loop = false)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * sampleRate));
            var d = new float[n];
            var r = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sampleRate;
                float edge = loop ? 1f : Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.006f);
                d[i] = Mathf.Clamp(f(t, r) * edge, -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);
        static float Sin(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        // One siren cycle (rise and fall), loop-seamless: the phase is integrated so the frequency sweep has no clicks
        // and the cycle ends on a whole number of waves.
        AudioClip MakeWail(string name, float period, float lo, float hi, bool harsh)
        {
            int n = Mathf.RoundToInt(period * sampleRate);
            var d = new float[n];
            double phase = 0;
            // Mean frequency over a cosine sweep is (lo + hi) / 2; scale so the cycle holds a whole number of waves.
            double waves = System.Math.Round((lo + hi) * 0.5 * period);
            double scale = waves / ((lo + hi) * 0.5 * period);
            for (int i = 0; i < n; i++)
            {
                double u = i / (double)n;
                double f = (lo + (hi - lo) * (0.5 - 0.5 * System.Math.Cos(2 * System.Math.PI * u))) * scale;
                phase += 2 * System.Math.PI * f / sampleRate;
                float s = (float)System.Math.Sin(phase);
                float body = harsh
                    ? Mathf.Clamp(s * 2.6f, -1f, 1f) * 0.55f + (float)System.Math.Sin(phase * 2) * 0.18f
                    : s * 0.6f + (float)System.Math.Sin(phase * 2) * 0.16f + (float)System.Math.Sin(phase * 3) * 0.08f;
                d[i] = body * 0.8f;
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        // High-pressure gas through a valve: bright band noise with a turbulent flutter; 2 s loop, cross-faded ends.
        AudioClip MakeHiss()
        {
            const float seconds = 2f;
            int n = Mathf.RoundToInt(seconds * sampleRate);
            var raw = new float[n];
            var r = new System.Random(4242);
            float lp = 0f, lp2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float w = Noise(r);
                lp += (w - lp) * 0.55f;      // drop the harshest top
                lp2 += (w - lp2) * 0.04f;    // the body under it
                float t = i / (float)sampleRate;
                float flutter = 0.85f + 0.15f * Mathf.PerlinNoise(t * 23f, 0.7f);
                raw[i] = ((w - lp2) * 0.55f + lp * 0.35f) * flutter;
            }
            int fade = sampleRate / 10;
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float v = raw[i];
                if (i < fade)
                {
                    float a = i / (float)fade;
                    v = raw[i] * a + raw[n - fade + i] * (1f - a);
                }
                d[i] = Mathf.Clamp(v * 0.8f, -1f, 1f);
            }
            var clip = AudioClip.Create("O2Hiss", n - fade, 1, sampleRate, false);
            var trimmed = new float[n - fade];
            System.Array.Copy(d, trimmed, n - fade);
            clip.SetData(trimmed, 0);
            return clip;
        }

        // The pump bites: the T handle's collar hits the stop, a brass clack and a short spring.
        AudioClip MakeEngage() => Make("O2Engage", 0.3f, (t, r) =>
        {
            float clack = (Noise(r) * 0.7f + Sin(2900f, t) * 0.4f) * Mathf.Exp(-t * 520f);
            float body = (Sin(150f, t) + Sin(330f, t) * 0.4f) * Mathf.Exp(-t * 28f);
            float ring = Sin(1720f, t) * Mathf.Exp(-t * 18f) * 0.18f;
            return (clack + body + ring) * 0.85f;
        });

        // A lone press: the handle is locked; a dead, dull thunk and a short rattle of the linkage (no travel).
        AudioClip MakeLocked() => Make("O2Locked", 0.32f, (t, r) =>
        {
            float thunk = (Sin(95f, t) * 0.9f + Sin(212f, t) * 0.3f) * Mathf.Exp(-t * 40f);
            float rt = t - 0.04f;
            float rattle = rt > 0f ? Noise(r) * (0.5f + 0.5f * Mathf.Sign(Sin(38f, rt))) * Mathf.Exp(-rt * 24f) * 0.22f : 0f;
            return (thunk + rattle) * 0.9f;
        });

        // Let go: the spring throws the handle back up against its stop.
        AudioClip MakeRelease() => Make("O2Release", 0.26f, (t, r) =>
        {
            float twang = Mathf.Sin(2f * Mathf.PI * (680f - 300f * t) * t) * Mathf.Exp(-t * 26f) * 0.28f;
            float kt = t - 0.05f;
            float knock = kt > 0f ? (Sin(180f, kt) * 0.7f + Noise(r) * 0.5f * Mathf.Exp(-kt * 380f)) * Mathf.Exp(-kt * 36f) : 0f;
            return twang + knock;
        });

        // The valves crack open: a metallic tick, then a sharp gas burst ("PSHHT") that settles into the loop.
        AudioClip MakeValveOpen() => Make("O2ValveOpen", 0.7f, (t, r) =>
        {
            float tick = (Noise(r) * 0.6f + Sin(3600f, t) * 0.5f) * Mathf.Exp(-t * 700f);
            float bt = t - 0.025f;
            float burst = bt > 0f ? Noise(r) * Mathf.Clamp01(bt * 120f) * Mathf.Exp(-bt * 5f) * 0.9f : 0f;
            float thump = Sin(70f, t) * Mathf.Exp(-t * 22f) * 0.5f;
            return tick + burst + thump;
        });

        // Valve seats: a short clunk and the last sigh of gas.
        AudioClip MakeValveClose() => Make("O2ValveClose", 0.55f, (t, r) =>
        {
            float clunk = (Sin(130f, t) * 0.8f + Noise(r) * 0.5f * Mathf.Exp(-t * 300f)) * Mathf.Exp(-t * 30f);
            float sigh = Noise(r) * Mathf.Exp(-t * 9f) * 0.25f;
            return clunk + sigh;
        });

        // Stressed steel: a low groan sliding down with a grainy stick-slip texture and a ping at the end.
        AudioClip MakeGroan(string name, float seconds, float baseHz) => Make(name, seconds, (t, r) =>
        {
            float u = t / seconds;
            float f = baseHz * (1.25f - 0.4f * u) + 6f * Mathf.Sin(2f * Mathf.PI * 3.3f * t);
            float grain = 0.55f + 0.45f * Mathf.PerlinNoise(t * 61f, 0.2f);
            float env = Mathf.Clamp01(t * 5f) * Mathf.Clamp01((seconds - t) * 3f);
            float groan = (Mathf.Sin(2f * Mathf.PI * f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * f * 2.97f * t) * 0.25f
                           + Mathf.Sin(2f * Mathf.PI * f * 5.1f * t) * 0.1f) * grain * env;
            float pt = t - seconds * 0.82f;
            float ping = pt > 0f ? (Sin(1340f, pt) * 0.3f + Sin(2210f, pt) * 0.15f) * Mathf.Exp(-pt * 14f) : 0f;
            return (groan + ping) * 0.8f;
        });

        // The burst: a cracking tear of steel, a deep body blow sliding down, a long rumble, debris clatter.
        AudioClip MakeBlast() => Make("O2Blast", 3.2f, (t, r) =>
        {
            float crack = Noise(r) * Mathf.Exp(-t * 55f) * 1.0f;
            float f = Mathf.Lerp(120f, 28f, Mathf.Sqrt(Mathf.Clamp01(t / 0.9f)));
            float boom = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 2.6f) * 1.1f;
            float rumble = Noise(r) * Mathf.PerlinNoise(t * 9f, 0.5f) * Mathf.Exp(-t * 1.1f) * 0.35f;
            float ct = t - 0.35f;
            float clatter = ct > 0f && Mathf.PerlinNoise(ct * 31f, 0.9f) > 0.63f
                ? (Sin(2300f + 900f * Mathf.PerlinNoise(ct * 7f, 0f), ct) * 0.25f + Noise(r) * 0.2f) * Mathf.Exp(-ct * 1.8f) : 0f;
            float gas = Noise(r) * Mathf.Exp(-t * 0.9f) * 0.25f;
            return Mathf.Clamp((crack + boom + rumble + clatter + gas) * 0.9f, -1f, 1f);
        });

        // Blast deafness: a thin high tone that fades, heard by the local player (2D).
        AudioClip MakeRinging() => Make("O2Ringing", 4.5f, (t, r) =>
            (Sin(3850f, t) * 0.12f + Sin(3870f, t) * 0.06f) * Mathf.Clamp01(t * 3f) * Mathf.Exp(-t * 0.75f));
    }
}
