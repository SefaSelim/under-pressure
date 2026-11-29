using UnityEngine;

namespace UnderPressure.Power
{
    /// <summary>
    /// Procedural sound of the ship's electricity and the fuse panel (MAIN_GDD › Sigorta kutusu). No audio files:
    /// <list type="bullet">
    /// <item>a ship-wide loop: the mains hum while the power is on (it goes silent in the outage, so the silence sells
    /// the dark) and an electrical crackle/buzz that follows <see cref="ShipPower.Instability"/>, so every flicker is
    /// heard on the same frame it is seen;</item>
    /// <item>one-shots: the breaker clunk with a dying whine, the power-up surge, and at the panel the door creak and
    /// latch, the lever clack and spring, a lamp relay tick and the wrong-fuse arc.</item>
    /// </list>
    /// </summary>
    /// <remarks>Local presentation; the station calls <see cref="Play"/> on every peer when the server's event arrives.</remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class PowerAudio : MonoBehaviour
    {
        public enum Cue { DoorOpen, DoorClose, LeverDown, LeverUp, LampTick, WrongArc, PowerDown, PowerUp }

        public PowerFuseConfig config;
        public ShipPower power;

        AudioSource loopSource;
        AudioSource[] oneShots;
        AudioSource shipSource;
        int nextOneShot;
        int sampleRate;
        AudioClip doorOpen, doorClose, leverDown, leverUp, lampTick, wrongArc, powerDown, powerUp;

        // Main thread → audio thread.
        volatile float humTarget;
        volatile float crackleTarget;

        // Audio thread state.
        double humPhase;
        float humLevel, crackleLevel;
        uint seed = 7919;
        float lowNoise;
        int popCountdown;
        float popEnv;
        float popSign = 1f;

        bool ready;

        public void Init(PowerFuseConfig cfg, ShipPower shipPower)
        {
            config = cfg;
            power = shipPower;
            sampleRate = AudioSettings.outputSampleRate;

            loopSource = GetComponent<AudioSource>();
            var ones = AudioClip.Create("PowerCarrier", sampleRate, 1, sampleRate, false);
            var data = new float[sampleRate];
            for (int i = 0; i < data.Length; i++)
                data[i] = 1f;
            ones.SetData(data, 0);
            loopSource.clip = ones;
            loopSource.loop = true;
            loopSource.playOnAwake = false;
            loopSource.spatialBlend = 0f; // the whole ship's wiring
            loopSource.volume = 1f;
            loopSource.Play();

            oneShots = new AudioSource[6]; // the door creak (PS1 pack) rides beside the synth latch
            for (int i = 0; i < oneShots.Length; i++)
            {
                var go = new GameObject("PowerOneShot_" + i);
                go.transform.SetParent(transform, false);
                AudioSource s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.spatialBlend = 1f;
                s.rolloffMode = AudioRolloffMode.Logarithmic;
                s.minDistance = cfg != null ? cfg.audioMinDistance : 1.2f;
                s.maxDistance = cfg != null ? cfg.audioMaxDistance : 14f;
                s.dopplerLevel = 0f;
                oneShots[i] = s;
            }
            var shipGo = new GameObject("PowerShipOneShot");
            shipGo.transform.SetParent(transform, false);
            shipSource = shipGo.AddComponent<AudioSource>();
            shipSource.playOnAwake = false;
            shipSource.spatialBlend = 0.25f; // mostly everywhere, a little from the panel side
            shipSource.dopplerLevel = 0f;
            shipSource.minDistance = 3f;
            shipSource.maxDistance = 30f;

            doorOpen = MakeDoorOpen();
            doorClose = MakeDoorClose();
            leverDown = MakeLeverDown();
            leverUp = MakeLeverUp();
            lampTick = MakeLampTick();
            wrongArc = MakeWrongArc();
            powerDown = MakePowerDown();
            powerUp = MakePowerUp();
            ready = true;
        }

        void Update()
        {
            if (!ready || config == null)
                return;
            float level = power != null ? Mathf.Clamp01(power.Level) : 1f;
            humTarget = level * config.humVolume;
            crackleTarget = (power != null ? power.Instability : 0f) * config.shipVolume * 0.55f;
        }

        /// <summary>Plays a cue: panel cues at <paramref name="position"/>, ship cues everywhere.</summary>
        public void Play(Cue cue, Vector3 position, float volumeScale = 1f)
        {
            if (!ready)
                return;
            AudioClip clip;
            bool ship = false;
            float jitter = 0.05f;
            switch (cue)
            {
                case Cue.DoorOpen: clip = doorOpen; jitter = 0.04f; break;
                case Cue.DoorClose: clip = doorClose; break;
                case Cue.LeverDown: clip = leverDown; jitter = 0.06f; break;
                case Cue.LeverUp: clip = leverUp; jitter = 0.07f; break;
                case Cue.LampTick: clip = lampTick; jitter = 0.12f; break;
                case Cue.WrongArc: clip = wrongArc; jitter = 0.05f; break;
                case Cue.PowerDown: clip = powerDown; ship = true; jitter = 0.02f; break;
                default: clip = powerUp; ship = true; jitter = 0.02f; break;
            }
            float baseVolume = config == null ? 0.7f : ship ? config.shipVolume : config.panelVolume;
            AudioSource s;
            if (ship)
            {
                s = shipSource;
                s.transform.position = position;
            }
            else
            {
                s = oneShots[nextOneShot];
                nextOneShot = (nextOneShot + 1) % oneShots.Length;
                s.transform.position = position;
            }
            s.pitch = 1f + Random.Range(-jitter, jitter);
            bool door = cue == Cue.DoorOpen || cue == Cue.DoorClose;
            Audio.CabinSoundConfig rec = door ? Audio.CabinSoundConfig.Load() : null;
            AudioClip creak = rec == null ? null : cue == Cue.DoorOpen ? rec.doorOpenCreak : rec.doorCloseCreak;
            if (creak != null)
            {
                // The recorded hinge creak of the steel door (PS1 pack), the synth latch stays under it for the click.
                s.PlayOneShot(clip, Mathf.Clamp01(baseVolume * volumeScale * rec.doorSynthUnder));
                AudioSource c = oneShots[nextOneShot];
                nextOneShot = (nextOneShot + 1) % oneShots.Length;
                c.transform.position = position;
                Vector2 pr = cue == Cue.DoorOpen ? rec.doorOpenPitch : rec.doorClosePitch;
                c.pitch = Random.Range(pr.x, pr.y);
                float v = cue == Cue.DoorOpen ? rec.doorOpenVolume : rec.doorCloseVolume;
                c.PlayOneShot(Audio.PackClips.Loud(creak, rec.doorLoudnessDb), Mathf.Clamp01(v * volumeScale));
                return;
            }
            s.PlayOneShot(clip, Mathf.Clamp01(baseVolume * volumeScale));
        }

        // ------------------------------------------------------------ loop (audio thread)

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (!ready)
                return;
            int sr = sampleRate > 0 ? sampleRate : 48000;
            float smooth = 1f - Mathf.Exp(-1f / (0.035f * sr)); // ~35 ms glide, no zipper noise
            double step = 2.0 * System.Math.PI * 100.0 / sr;    // 50 Hz mains → 100 Hz transformer hum
            float hT = humTarget, cT = crackleTarget;
            for (int i = 0; i < data.Length; i += channels)
            {
                humLevel += (hT - humLevel) * smooth;
                crackleLevel += (cT - crackleLevel) * smooth * 3f;

                humPhase += step;
                if (humPhase > 2.0 * System.Math.PI)
                    humPhase -= 2.0 * System.Math.PI;
                double p = humPhase;
                float hum = (float)(System.Math.Sin(p) * 0.45 + System.Math.Sin(2 * p) * 0.3
                                    + System.Math.Sin(3 * p) * 0.18 + System.Math.Sin(4 * p) * 0.1);
                float white = NextNoise();
                lowNoise += (white - lowNoise) * 0.02f;
                float sample = (hum + lowNoise * 0.5f) * humLevel;

                if (crackleLevel > 0.0005f)
                {
                    // Arcing buzz: a clipped 100 Hz edge plus random pops whose density rises with the instability.
                    float buzz = Mathf.Clamp((float)System.Math.Sin(p) * 6f, -1f, 1f) * 0.35f + white * 0.25f;
                    if (--popCountdown <= 0)
                    {
                        float density = 0.004f + 0.05f * (1f - crackleLevel);
                        popCountdown = (int)(sr * density * (0.3f + (NextNoise() * 0.5f + 0.5f)));
                        popEnv = 0.6f + 0.4f * (NextNoise() * 0.5f + 0.5f);
                        popSign = NextNoise() > 0f ? 1f : -1f;
                    }
                    popEnv *= 0.992f;
                    float pop = popEnv * (white * 0.7f + popSign * 0.3f);
                    sample += (buzz + pop) * crackleLevel;
                }

                sample = Mathf.Clamp(sample, -1f, 1f);
                for (int c = 0; c < channels; c++)
                    data[i + c] *= sample;
            }
        }

        float NextNoise()
        {
            seed ^= seed << 13;
            seed ^= seed >> 17;
            seed ^= seed << 5;
            return (seed & 0xFFFFFF) / 8388608f - 1f;
        }

        // ------------------------------------------------------------ synthesised one-shots

        delegate float Synth(float t, System.Random r);

        AudioClip Make(string name, float seconds, Synth f)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * sampleRate));
            var d = new float[n];
            var r = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sampleRate;
                float edge = Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.004f);
                d[i] = Mathf.Clamp(f(t, r) * edge, -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);
        static float Sin(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        // Door: an old hinge groan (a wavering resonance sweeping up) then the door swinging free.
        AudioClip MakeDoorOpen() => Make("PowerDoorOpen", 0.55f, (t, r) =>
        {
            float unlatch = (Noise(r) * 0.7f + Sin(2600f, t) * 0.4f) * Mathf.Exp(-t * 600f);
            float ct = t - 0.03f;
            float creak = 0f;
            if (ct > 0f)
            {
                float f = 420f + 520f * ct + 60f * Mathf.Sin(2f * Mathf.PI * 13f * ct);
                float grain = 0.6f + 0.4f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 47f * ct));
                creak = (Mathf.Sin(2f * Mathf.PI * f * ct) * 0.5f + Mathf.Sin(2f * Mathf.PI * f * 2.02f * ct) * 0.2f)
                        * grain * Mathf.Clamp01(ct * 30f) * Mathf.Exp(-ct * 5.5f) * 0.55f;
            }
            float sheet = Sin(140f, t) * Mathf.Exp(-t * 18f) * 0.35f;
            return unlatch + creak + sheet;
        });

        // Door close: the steel door hits the frame (low thud + sheet rattle) and the latch catches.
        AudioClip MakeDoorClose() => Make("PowerDoorClose", 0.32f, (t, r) =>
        {
            float thud = (Sin(95f, t) * 1.0f + Sin(190f, t) * 0.4f) * Mathf.Exp(-t * 26f);
            float rattle = Noise(r) * Mathf.Exp(-t * 60f) * 0.5f + Sin(1150f, t) * Mathf.Exp(-t * 38f) * 0.18f;
            float lt = t - 0.045f;
            float latch = lt > 0f ? (Noise(r) * 0.6f + Sin(3100f, lt) * 0.5f) * Mathf.Exp(-lt * 520f) : 0f;
            return (thud + rattle + latch) * 0.85f;
        });

        // Lever down: bakelite toggle snapping over centre (sharp click), a heavy contact thock, a short metal ring.
        AudioClip MakeLeverDown() => Make("PowerLeverDown", 0.28f, (t, r) =>
        {
            float click = (Noise(r) * 0.9f + Sin(3800f, t) * 0.5f) * Mathf.Exp(-t * 900f);
            float thock = (Sin(118f, t) * 1.0f + Sin(260f, t) * 0.5f) * Mathf.Exp(-t * 34f);
            float ring = (Sin(2150f, t) * 0.25f + Sin(3420f, t) * 0.12f) * Mathf.Exp(-t * 22f);
            float ct = t - 0.012f;
            float contact = ct > 0f ? Noise(r) * Mathf.Exp(-ct * 300f) * 0.45f : 0f;
            return (click + thock + ring + contact) * 0.9f;
        });

        // Lever up: the spring flings it back (short twang) and it knocks against its stop.
        AudioClip MakeLeverUp() => Make("PowerLeverUp", 0.24f, (t, r) =>
        {
            float twang = Mathf.Sin(2f * Mathf.PI * (900f - 500f * t) * t) * Mathf.Exp(-t * 30f) * 0.3f;
            float kt = t - 0.03f;
            float knock = kt > 0f ? (Sin(160f, kt) * 0.8f + Noise(r) * 0.6f * Mathf.Exp(-kt * 400f)) * Mathf.Exp(-kt * 40f) : 0f;
            return twang + knock * 0.8f;
        });

        // Lamp relay: a tiny dry tick and a faint filament ping.
        AudioClip MakeLampTick() => Make("PowerLampTick", 0.08f, (t, r) =>
            (Noise(r) * 0.6f + Sin(1800f, t) * 0.4f) * Mathf.Exp(-t * 380f) + Sin(5200f, t) * Mathf.Exp(-t * 70f) * 0.08f);

        // Wrong fuse: a sizzling arc at the contacts with a 100 Hz edge, breaking up.
        AudioClip MakeWrongArc() => Make("PowerWrongArc", 0.6f, (t, r) =>
        {
            float gate = Mathf.PerlinNoise(t * 38f, 0.3f) > 0.42f ? 1f : 0.25f;
            float buzz = Mathf.Clamp(Mathf.Sin(2f * Mathf.PI * 100f * t) * 8f, -1f, 1f) * 0.35f;
            float sizzle = Noise(r) * 0.8f;
            float zap = Noise(r) * Mathf.Exp(-t * 90f) * 0.9f;
            return ((buzz + sizzle) * gate * Mathf.Exp(-t * 4.2f) + zap) * 0.75f;
        });

        // Power down: the main breaker clunks and the ship's motors and transformers spin down.
        AudioClip MakePowerDown() => Make("PowerDown", 2.2f, (t, r) =>
        {
            float clunk = (Sin(70f, t) * 1.0f + Sin(150f, t) * 0.5f + Noise(r) * 0.6f * Mathf.Exp(-t * 80f)) * Mathf.Exp(-t * 14f);
            float f = Mathf.Lerp(240f, 30f, Mathf.Sqrt(Mathf.Clamp01(t / 2.0f)));
            float whine = (Mathf.Sin(2f * Mathf.PI * f * t) * 0.3f + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.15f)
                          * Mathf.Exp(-t * 1.4f);
            return (clunk + whine) * 0.8f;
        });

        // Power up: the breaker slams in, a rising transformer whine, the hum swelling back.
        AudioClip MakePowerUp() => Make("PowerUp", 1.6f, (t, r) =>
        {
            float slam = (Sin(85f, t) * 0.9f + Noise(r) * 0.5f * Mathf.Exp(-t * 90f)) * Mathf.Exp(-t * 16f);
            float u = Mathf.Clamp01(t / 1.1f);
            float f = Mathf.Lerp(60f, 420f, u * u);
            float whine = (Mathf.Sin(2f * Mathf.PI * f * t) * 0.22f + Mathf.Sin(2f * Mathf.PI * f * 3f * t) * 0.06f)
                          * Mathf.Clamp01(t * 6f) * Mathf.Exp(-t * 1.6f);
            float swell = Sin(100f, t) * Mathf.Clamp01(t * 2f) * Mathf.Exp(-t * 2.2f) * 0.3f;
            return (slam + whine + swell) * 0.8f;
        });
    }
}
