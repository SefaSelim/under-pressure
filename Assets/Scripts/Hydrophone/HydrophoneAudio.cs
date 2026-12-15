using UnityEngine;

namespace UnderPressure.Hydrophone
{
    /// <summary>
    /// What the hydrophone's headset plays (MAIN_GDD › Hidrofon), made in code like <see cref="Radio.RadioAudio"/>, no
    /// audio files: a heavy sea bed (deep rumble and hiss with a slow swell), a sonar ping every few seconds with its echo,
    /// and with a contact the other boat's screw (beating cavitation); a contact in the near rings also brings crackling,
    /// half-heard voices (a babble of formants through a broken radio band). Only the wearer hears it, flat in both ears.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class HydrophoneAudio : MonoBehaviour
    {
        public AudioSource Source { get; private set; }

        // main thread → audio thread
        volatile bool live;
        volatile float screw;    // 0..1 how loud the other boat's screw is
        volatile float voices;   // 0..1 how loud the voices are

        // audio thread state
        int rate;
        uint seed = 9182736;
        float gain, screwGain, voiceGain;
        float rumble1, rumble2, hissLp, swellPhase;
        double t;
        double nextPing = 1.2;
        float pingAge = 99f;
        double pingPhase;
        float bladePhase, bandLp, bandHp;
        float syllable, syllableLeft, pitch = 120f, pitchTarget = 120f, voicePhase, formant1, formant2, f1Target = 600f, f2Target = 1300f;
        float crackle;

        void Awake()
        {
            rate = AudioSettings.outputSampleRate;
            Source = GetComponent<AudioSource>();
            Source.spatialBlend = 0f;
            Source.playOnAwake = false;
            Source.loop = true;
            Source.volume = 1f;
            Source.bypassListenerEffects = true;
            // a constant-1 clip keeps OnAudioFilterRead running; the samples are replaced there
            var ones = AudioClip.Create("HydrophoneCarrier", rate, 1, rate, false);
            var data = new float[rate];
            for (int i = 0; i < data.Length; i++) data[i] = 1f;
            ones.SetData(data, 0);
            Source.clip = ones;
        }

        /// <summary>Sets what plays: off, or listening with a screw and voices level (0..1).</summary>
        public void Set(bool on, float screwLevel, float voiceLevel)
        {
            live = on;
            screw = screwLevel;
            voices = voiceLevel;
            if (on && !Source.isPlaying) Source.Play();
        }

        float Noise()
        {
            seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
            return (seed & 0xFFFFFF) / 8388608f - 1f;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            float dt = 1f / rate;
            float target = live ? 1f : 0f, sTarget = screw, vTarget = voices;
            for (int i = 0; i < data.Length; i += channels)
            {
                gain += (target - gain) * 0.0004f;
                screwGain += (sTarget - screwGain) * 0.00005f;
                voiceGain += (vTarget - voiceGain) * 0.00005f;
                t += dt;
                float n = Noise();

                // sea bed: two-pole rumble, a little hiss, slow swell
                rumble1 += (n - rumble1) * 0.004f;
                rumble2 += (rumble1 - rumble2) * 0.01f;
                hissLp += (n - hissLp) * 0.25f;
                swellPhase += dt * 0.11f;
                float swell = 0.75f + 0.25f * Mathf.Sin(swellPhase * 2f * Mathf.PI);
                float s = rumble2 * 9f * swell + (n - hissLp) * 0.02f;

                // ping: 1.5 kHz, sharp start, long tail; a fainter echo 0.4 s later
                if (t >= nextPing) { nextPing = t + 6.5; pingAge = 0f; }
                pingAge += dt;
                pingPhase += 1500.0 * dt;
                float ping = Mathf.Exp(-pingAge * 2.2f) * (pingAge < 0.004f ? pingAge / 0.004f : 1f);
                float echoAge = pingAge - 0.4f;
                if (echoAge > 0f) ping += 0.3f * Mathf.Exp(-echoAge * 3f);
                s += ping * 0.22f * Mathf.Sin((float)(pingPhase * 2.0 * System.Math.PI));

                // the other boat's screw: band noise beating at the blade rate
                bladePhase += dt * 5.5f;
                bandLp += (n - bandLp) * 0.08f;
                bandHp += (bandLp - bandHp) * 0.01f;
                float blade = 0.5f + 0.5f * Mathf.Sin(bladePhase * 2f * Mathf.PI);
                s += (bandLp - bandHp) * 1.4f * blade * blade * screwGain;

                // voices: syllables of a buzzing glottal pulse through two moving formants, cut by crackle
                if (voiceGain > 0.001f)
                {
                    syllableLeft -= dt;
                    if (syllableLeft <= 0f)
                    {
                        bool gap = Noise() > 0.55f;
                        syllableLeft = gap ? 0.15f + 0.25f * (Noise() * 0.5f + 0.5f) : 0.08f + 0.14f * (Noise() * 0.5f + 0.5f);
                        syllable = gap ? 0f : 1f;
                        pitchTarget = 105f + 40f * (Noise() * 0.5f + 0.5f);
                        f1Target = 350f + 450f * (Noise() * 0.5f + 0.5f);
                        f2Target = 900f + 1100f * (Noise() * 0.5f + 0.5f);
                    }
                    pitch += (pitchTarget - pitch) * 0.001f;
                    voicePhase += pitch * dt;
                    if (voicePhase > 1f) voicePhase -= 1f;
                    float glottal = voicePhase < 0.12f ? 1f : -0.14f;
                    formant1 += (glottal - formant1) * (f1Target / rate * 6.28f);
                    formant2 += (glottal - formant2) * (f2Target / rate * 6.28f);
                    float voice = (formant1 - formant2) * 0.8f + n * 0.05f;
                    if (Noise() > 0.9993f) crackle = 1f;
                    crackle *= 0.995f;
                    float env = syllable * (1f - crackle);
                    voice = Mathf.Clamp(voice * 3f, -0.6f, 0.6f);   // broken radio band: clipped
                    s += voice * env * 0.18f * voiceGain + n * crackle * 0.25f * voiceGain;
                }

                s *= gain;
                for (int c = 0; c < channels; c++)
                    data[i + c] = s;   // the carrier's 1 is replaced, not multiplied: flat, both ears
            }
        }
    }
}
