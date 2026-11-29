using UnderPressure.Radio.Logic;
using UnityEngine;

namespace UnderPressure.Radio
{
    /// <summary>
    /// Procedural sound of the radio and sonar station (MAIN_GDD › Radyo ve sonar): the Morse tone, radio static and the
    /// clicks, beeps and buzzers of the controls. No audio files: everything is synthesised so it needs no assets.
    /// </summary>
    /// <remarks>
    /// The Morse tone is generated on the audio thread from a snapshot the main thread publishes (the word's marks and
    /// the NetworkTime the signal started), mapped through the DSP clock, so each beep starts on the sample the mark
    /// reaches the read line instead of on a frame boundary.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class RadioAudio : MonoBehaviour
    {
        public enum Cue { KnobTick, Button, DirButton, Key, SignalLock, Accepted, Rejected, Rotated, PowerOff, PowerOn }

        RadioSonarConfig config;
        AudioSource loopSource;
        AudioSource[] oneShots;
        int nextOneShot;
        AudioClip tick, button, dirButton, key, signalLock, accepted, rejected, rotated, powerOff, powerOn;
        int sampleRate;

        // Snapshot read by the audio thread (written on the main thread; the arrays are replaced, never edited).
        volatile bool morseActive;

        /// <summary>True while a Morse signal is sounding (the cabin ambience ducks under it).</summary>
        public bool MorseActive => morseActive;
        MorseTimeline cachedLoop;
        int[] markStart = new int[0];
        int[] markEnd = new int[0];
        int loopUnits = 1;
        double signalStart;
        double unitSeconds = 0.12;
        double leadIn;
        double dspToNet;      // NetworkTime ≈ dspTime + dspToNet
        bool dspSynced;
        float toneHz = 700f, toneVolume = 0.35f, rampSeconds = 0.006f;
        float staticTarget;

        // Audio-thread state.
        double phase;
        float env;
        float staticLevel;
        float pinkB0, pinkB1, pinkB2;
        uint noiseSeed = 22222;
        int crackleCountdown;

        public void Init(RadioSonarConfig cfg)
        {
            config = cfg;
            sampleRate = AudioSettings.outputSampleRate;
            loopSource = GetComponent<AudioSource>();
            SetupSpatial(loopSource);
            // A constant-1 looping clip makes Unity hand OnAudioFilterRead the spatial gain in the buffer; we multiply by it.
            var ones = AudioClip.Create("RadioCarrier", sampleRate, 1, sampleRate, false);
            var data = new float[sampleRate];
            for (int i = 0; i < data.Length; i++)
                data[i] = 1f;
            ones.SetData(data, 0);
            loopSource.clip = ones;
            loopSource.loop = true;
            loopSource.playOnAwake = false;
            loopSource.volume = 1f;
            loopSource.Play();

            oneShots = new AudioSource[6];
            for (int i = 0; i < oneShots.Length; i++)
            {
                var go = new GameObject("RadioOneShot_" + i);
                go.transform.SetParent(transform, false);
                oneShots[i] = go.AddComponent<AudioSource>();
                SetupSpatial(oneShots[i]);
                oneShots[i].playOnAwake = false;
            }

            tick = MakeTick();
            button = MakeButton();
            dirButton = MakeDirButton();
            key = MakeKey();
            signalLock = MakeSignalLock();
            accepted = MakeAccepted();
            rejected = MakeRejected();
            rotated = MakeRotated();
            powerOff = MakePowerOff();
            powerOn = MakePowerOn();
        }

        void SetupSpatial(AudioSource s)
        {
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Logarithmic;
            s.minDistance = config != null ? config.audioMinDistance : 1.2f;
            s.maxDistance = config != null ? config.audioMaxDistance : 14f;
            s.dopplerLevel = 0f;
        }

        /// <summary>Plays a control sound at a world position (the part that made it).</summary>
        public void Play(Cue cue, Vector3 position, float volumeScale = 1f)
        {
            if (oneShots == null)
                return;
            AudioClip clip;
            float pitchJitter = 0.04f;
            switch (cue)
            {
                case Cue.KnobTick: clip = tick; pitchJitter = 0.08f; break;
                case Cue.Button: clip = button; break;
                case Cue.DirButton: clip = dirButton; pitchJitter = 0.03f; break;
                case Cue.Key: clip = key; pitchJitter = 0.07f; break;
                case Cue.SignalLock: clip = signalLock; pitchJitter = 0f; break;
                case Cue.Accepted: clip = accepted; pitchJitter = 0f; break;
                case Cue.Rejected: clip = rejected; pitchJitter = 0f; break;
                case Cue.PowerOff: clip = powerOff; pitchJitter = 0.02f; break;
                case Cue.PowerOn: clip = powerOn; pitchJitter = 0.02f; break;
                default: clip = rotated; pitchJitter = 0f; break;
            }
            AudioSource s = oneShots[nextOneShot];
            nextOneShot = (nextOneShot + 1) % oneShots.Length;
            s.transform.position = position;
            s.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            float baseVolume = config == null ? 0.5f : cue == Cue.DirButton ? config.dirButtonVolume : config.uiSoundVolume;
            s.PlayOneShot(clip, Mathf.Clamp01(baseVolume * volumeScale));
        }

        /// <summary>Main thread, every frame: what the radio is receiving.</summary>
        public void UpdateSignal(RadioModuleState state, MorseTimeline loop, double networkSignalStart, double networkNow,
            bool powered = true)
        {
            if (config == null)
                return;
            toneHz = config.toneHz;
            toneVolume = config.toneVolume;
            rampSeconds = Mathf.Max(0.001f, config.toneRampMs * 0.001f);
            unitSeconds = config.morseUnitSeconds;
            leadIn = config.morseLeadInSeconds;
            staticTarget = !powered ? 0f
                : state == RadioModuleState.Locked ? config.staticVolumeLocked
                : state == RadioModuleState.Signal ? config.staticVolumeSignal : config.staticVolumeUnlocked;

            // Map the network clock onto the DSP clock (smoothed: dspTime advances per audio buffer).
            double measured = networkNow - AudioSettings.dspTime;
            if (!dspSynced || System.Math.Abs(measured - dspToNet) > 0.25)
            {
                dspToNet = measured;
                dspSynced = true;
            }
            else
                dspToNet += (measured - dspToNet) * 0.05;

            if (loop == null || !powered)
            {
                morseActive = false;
                return;
            }
            if (!ReferenceEquals(loop, cachedLoop))
            {
                cachedLoop = loop;
                var s = new int[loop.Marks.Count];
                var e = new int[loop.Marks.Count];
                for (int i = 0; i < s.Length; i++)
                {
                    s[i] = loop.Marks[i].StartUnit;
                    e[i] = loop.Marks[i].EndUnit;
                }
                markStart = s;
                markEnd = e;
                loopUnits = Mathf.Max(1, loop.LoopUnits);
            }
            signalStart = networkSignalStart;
            morseActive = true;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            int sr = sampleRate > 0 ? sampleRate : 48000;
            double dsp = AudioSettings.dspTime;
            double dt = 1.0 / sr;
            int[] starts = markStart, ends = markEnd;
            bool active = morseActive && starts.Length > 0 && starts.Length == ends.Length;
            double rampStep = dt / rampSeconds;
            double phaseStep = 2.0 * System.Math.PI * toneHz * dt;
            float staticStep = (float)(dt / 0.15);

            for (int i = 0; i < data.Length; i += channels)
            {
                bool on = false;
                if (active)
                {
                    double net = dsp + (i / channels) * dt + dspToNet;
                    double unit = (net - signalStart - leadIn) / unitSeconds;
                    if (unit >= 0)
                    {
                        double u = unit % loopUnits;
                        for (int m = 0; m < starts.Length; m++)
                        {
                            if (u < starts[m])
                                break;
                            if (u < ends[m])
                            {
                                on = true;
                                break;
                            }
                        }
                    }
                }

                env = (float)(on ? System.Math.Min(1.0, env + rampStep) : System.Math.Max(0.0, env - rampStep));
                phase += phaseStep;
                if (phase > 2.0 * System.Math.PI)
                    phase -= 2.0 * System.Math.PI;
                // Slightly rich sine (a touch of 3rd harmonic) reads as an old receiver rather than a test tone.
                float tone = (float)(System.Math.Sin(phase) * 0.85 + System.Math.Sin(phase * 3.0) * 0.12);
                float sEnv = env * env * (3f - 2f * env);
                float sample = tone * sEnv * toneVolume;

                // Static: pink noise, ducked under the tone, with rare crackles.
                float target = staticTarget * (1f - 0.6f * sEnv);
                staticLevel += (target - staticLevel) * staticStep;
                float white = NextNoise();
                pinkB0 = 0.99765f * pinkB0 + white * 0.0990460f;
                pinkB1 = 0.96300f * pinkB1 + white * 0.2965164f;
                pinkB2 = 0.57000f * pinkB2 + white * 1.0526913f;
                float pink = (pinkB0 + pinkB1 + pinkB2 + white * 0.1848f) * 0.25f;
                float crackle = 0f;
                if (--crackleCountdown <= 0)
                {
                    crackleCountdown = (int)(sr * (0.03f + 0.25f * (NextNoise() * 0.5f + 0.5f)));
                    crackle = NextNoise() * 0.8f;
                }
                sample += (pink + crackle) * staticLevel;

                for (int c = 0; c < channels; c++)
                    data[i + c] *= sample; // data holds the spatial gain of the constant-1 carrier clip
            }
        }

        float NextNoise()
        {
            noiseSeed ^= noiseSeed << 13;
            noiseSeed ^= noiseSeed >> 17;
            noiseSeed ^= noiseSeed << 5;
            return (noiseSeed & 0xFFFFFF) / 8388608f - 1f;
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
                // 2 ms fade-in and fade-out against clicks.
                float edge = Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.002f);
                d[i] = Mathf.Clamp(f(t, r) * edge, -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        AudioClip MakeTick() => Make("RadioTick", 0.03f, (t, r) =>
            (Noise(r) * 0.6f + Mathf.Sin(2f * Mathf.PI * 2400f * t) * 0.5f) * Mathf.Exp(-t * 260f));

        AudioClip MakeButton() => Make("RadioButton", 0.09f, (t, r) =>
            Mathf.Sin(2f * Mathf.PI * 170f * t) * Mathf.Exp(-t * 45f) * 0.8f
            + Noise(r) * Mathf.Exp(-t * 400f) * 0.5f
            + (t > 0.045f ? Noise(r) * Mathf.Exp(-(t - 0.045f) * 500f) * 0.25f : 0f));

        // Direction button: a sharp contact snap, a low "thock" from the panel and the latch catching ~35 ms later.
        AudioClip MakeDirButton() => Make("RadioDirButton", 0.16f, (t, r) =>
        {
            float snap = (Noise(r) * 0.9f + Mathf.Sin(2f * Mathf.PI * 3200f * t) * 0.6f) * Mathf.Exp(-t * 700f);
            float thock = Mathf.Sin(2f * Mathf.PI * 105f * t) * Mathf.Exp(-t * 32f) * 1.1f
                        + Mathf.Sin(2f * Mathf.PI * 230f * t) * Mathf.Exp(-t * 55f) * 0.55f;
            float lt = t - 0.035f;
            float latch = lt > 0f ? (Noise(r) * 0.6f + Mathf.Sin(2f * Mathf.PI * 1900f * lt) * 0.4f) * Mathf.Exp(-lt * 450f) : 0f;
            return Mathf.Clamp((snap + thock + latch) * 0.85f, -1f, 1f);
        });

        AudioClip MakeKey() => Make("RadioKey", 0.05f, (t, r) =>
            (Noise(r) * 0.55f + Mathf.Sin(2f * Mathf.PI * 1250f * t) * 0.35f) * Mathf.Exp(-t * 160f)
            + Mathf.Sin(2f * Mathf.PI * 240f * t) * Mathf.Exp(-t * 70f) * 0.3f);

        AudioClip MakeSignalLock() => Make("RadioSignalLock", 0.22f, (t, r) =>
        {
            float f = t < 0.09f ? 880f : 1320f;
            float local = t < 0.09f ? t : t - 0.09f;
            return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * t)) * 0.18f * Mathf.Exp(-local * 18f);
        });

        AudioClip MakeAccepted() => Make("RadioAccepted", 0.9f, (t, r) =>
        {
            float a = Mathf.Sin(2f * Mathf.PI * 784f * t) * Mathf.Exp(-t * 5f);
            float b = t > 0.14f ? Mathf.Sin(2f * Mathf.PI * 1175f * t) * Mathf.Exp(-(t - 0.14f) * 4.5f) : 0f;
            float c = t > 0.28f ? Mathf.Sin(2f * Mathf.PI * 1568f * t) * Mathf.Exp(-(t - 0.28f) * 4f) : 0f;
            return (a + b + c) * 0.3f;
        });

        AudioClip MakeRejected() => Make("RadioRejected", 0.5f, (t, r) =>
        {
            float gate = (t < 0.2f || t > 0.26f) ? 1f : 0f;
            float sq = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 138f * t)) * 0.5f + Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 141f * t)) * 0.5f;
            return sq * 0.22f * gate * Mathf.Exp(-t * 1.8f);
        });

        // Power off: the CRT flyback whine dropping away under a soft thump and a static crackle.
        AudioClip MakePowerOff() => Make("RadioPowerOff", 0.7f, (t, r) =>
        {
            float thump = Mathf.Sin(2f * Mathf.PI * 90f * t) * Mathf.Exp(-t * 22f) * 0.6f;
            float f = Mathf.Lerp(7800f, 1200f, Mathf.Sqrt(Mathf.Clamp01(t / 0.5f)));
            float whine = Mathf.Sin(2f * Mathf.PI * f * t) * 0.06f * Mathf.Exp(-t * 5f);
            float crackle = Noise(r) * 0.35f * Mathf.Exp(-t * 14f);
            return thump + whine + crackle;
        });

        // Power on: the degauss thunk, a rising flyback whine and the valve hum swelling in.
        AudioClip MakePowerOn() => Make("RadioPowerOn", 1.0f, (t, r) =>
        {
            float thunk = (Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.7f + Noise(r) * 0.4f * Mathf.Exp(-t * 60f)) * Mathf.Exp(-t * 9f);
            float f = Mathf.Lerp(900f, 7600f, Mathf.Clamp01(t / 0.6f));
            float whine = Mathf.Sin(2f * Mathf.PI * f * t) * 0.05f * Mathf.Clamp01(t * 5f) * Mathf.Exp(-t * 2.2f);
            float hum = Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.12f * Mathf.Clamp01(t * 3f) * Mathf.Exp(-t * 2.5f);
            return thunk + whine + hum;
        });

        AudioClip MakeRotated() => Make("RadioRotated", 1.3f, (t, r) =>
        {
            float f = Mathf.Lerp(1100f, 380f, t / 1.3f) * (1f + 0.04f * Mathf.Sin(2f * Mathf.PI * 9f * t));
            float sweep = Mathf.Sin(2f * Mathf.PI * f * t) * 0.25f * Mathf.Exp(-t * 1.4f);
            float burst = Noise(r) * 0.45f * Mathf.Exp(-t * 3.5f);
            return sweep + burst;
        });
    }
}
