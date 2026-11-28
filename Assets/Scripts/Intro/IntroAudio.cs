using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Synthesised sounds of the opening intro, made like the radio's (no audio files): a low drone, the medal's
    /// metal swell and ping, terminal ticks, the CRT power-on whine, sonar pings and the title hit. 2D, local only.
    /// </summary>
    public sealed class IntroAudio : MonoBehaviour
    {
        const int SampleRate = 44100;

        AudioSource oneShots;
        AudioSource drone;
        float volume = 0.8f;
        float droneTarget;

        AudioClip swell, ping, tick, crtOn, sonarPing, hit, glitch;

        public void Init(float vol)
        {
            volume = vol;
            oneShots = gameObject.AddComponent<AudioSource>();
            oneShots.playOnAwake = false;
            oneShots.spatialBlend = 0f;
            drone = gameObject.AddComponent<AudioSource>();
            drone.playOnAwake = false;
            drone.spatialBlend = 0f;
            drone.loop = true;
            drone.clip = MakeDrone();
            // The intro's score (drone, swell, hits) counts as music for the volume wheels.
            UnderPressure.Settings.AudioLevels.Route(oneShots, UnderPressure.Settings.AudioChannel.Music);
            UnderPressure.Settings.AudioLevels.Route(drone, UnderPressure.Settings.AudioChannel.Music);
            drone.volume = 0f;
            drone.Play();

            swell = Make("IntroSwell", 3.2f, (t, r) =>
            {
                float env = Mathf.Clamp01(t / 2.6f) * Mathf.Clamp01((3.2f - t) / 0.6f);
                float f = 55f + 20f * t;
                return (Mathf.Sin(2f * Mathf.PI * f * t) * 0.5f + Noise(r) * 0.18f * env) * env * 0.6f;
            });
            // A struck metal coin: inharmonic partials ringing out.
            ping = Make("IntroMedalPing", 3.5f, (t, r) =>
            {
                float s = Mathf.Sin(2f * Mathf.PI * 523f * t) * Mathf.Exp(-t * 1.6f) * 0.45f
                        + Mathf.Sin(2f * Mathf.PI * 1440f * t) * Mathf.Exp(-t * 2.6f) * 0.25f
                        + Mathf.Sin(2f * Mathf.PI * 2830f * t) * Mathf.Exp(-t * 4f) * 0.12f
                        + Mathf.Sin(2f * Mathf.PI * 98f * t) * Mathf.Exp(-t * 3f) * 0.35f;
                return s + Noise(r) * Mathf.Exp(-t * 80f) * 0.3f;
            });
            tick = Make("IntroTick", 0.035f, (t, r) =>
                (Noise(r) * 0.5f + Mathf.Sin(2f * Mathf.PI * 2100f * t) * 0.4f) * Mathf.Exp(-t * 220f));
            crtOn = Make("IntroCrtOn", 1.2f, (t, r) =>
            {
                float thunk = (Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.7f + Noise(r) * 0.4f * Mathf.Exp(-t * 60f)) * Mathf.Exp(-t * 8f);
                float f = Mathf.Lerp(900f, 7600f, Mathf.Clamp01(t / 0.7f));
                float whine = Mathf.Sin(2f * Mathf.PI * f * t) * 0.045f * Mathf.Clamp01(t * 5f) * Mathf.Exp(-t * 1.8f);
                return thunk + whine;
            });
            sonarPing = Make("IntroSonarPing", 2.4f, (t, r) =>
            {
                float f = 1180f * (1f - 0.02f * t);
                float main = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 2.2f) * Mathf.Clamp01(t / 0.01f);
                float echo = t > 0.6f ? Mathf.Sin(2f * Mathf.PI * f * (t - 0.6f)) * Mathf.Exp(-(t - 0.6f) * 3.5f) * 0.25f : 0f;
                return (main + echo) * 0.35f;
            });
            hit = Make("IntroTitleHit", 4f, (t, r) =>
            {
                float boom = Mathf.Sin(2f * Mathf.PI * (42f - 6f * t) * t) * Mathf.Exp(-t * 1.1f) * 0.9f;
                float body = Noise(r) * Mathf.Exp(-t * 9f) * 0.35f;
                float groan = Mathf.Sin(2f * Mathf.PI * 140f * t + 3f * Mathf.Sin(2f * Mathf.PI * 0.7f * t)) * 0.08f * Mathf.Exp(-t * 0.8f);
                return boom + body + groan;
            });
            glitch = Make("IntroGlitch", 0.18f, (t, r) =>
                Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 180f * t)) * 0.15f * (Noise(r) > 0.2f ? 1f : 0.2f) + Noise(r) * 0.2f);
        }

        void Update()
        {
            if (drone != null)
                drone.volume = Mathf.MoveTowards(drone.volume, droneTarget * volume, Time.unscaledDeltaTime * 0.35f);
        }

        public void SetDrone(float level) => droneTarget = Mathf.Clamp01(level);
        public void FadeAll(float k)
        {
            if (oneShots != null) oneShots.volume = 1f - k;
            if (drone != null) drone.volume *= 1f - k;
        }

        public void Swell() => Play(swell, 0.8f);
        public void MedalPing() => Play(ping, 0.9f);
        public void Tick() => Play(tick, 0.35f, Random.Range(0.85f, 1.2f));
        public void CrtOn() => Play(crtOn, 0.8f);
        public void SonarPing() => Play(sonarPing, 0.8f);
        public void TitleHit() => Play(hit, 1f);
        public void Glitch() => Play(glitch, 0.6f, Random.Range(0.8f, 1.3f));

        void Play(AudioClip clip, float gain, float pitch = 1f)
        {
            if (oneShots == null || clip == null)
                return;
            oneShots.pitch = pitch;
            oneShots.PlayOneShot(clip, gain * volume);
        }

        // Hull rumble: low beating sines and slow filtered noise; loops seamlessly (whole cycles of every partial).
        AudioClip MakeDrone()
        {
            const float seconds = 4f;
            return Make("IntroDrone", seconds, (t, r) =>
            {
                float a = Mathf.Sin(2f * Mathf.PI * 41f * t) * 0.35f + Mathf.Sin(2f * Mathf.PI * 41.5f * t) * 0.3f;
                float b = Mathf.Sin(2f * Mathf.PI * 82f * t) * 0.08f * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 0.25f * t));
                return (a + b + Noise(r) * 0.03f) * 0.6f;
            }, fadeEdges: false);
        }

        delegate float Synth(float t, System.Random r);

        static AudioClip Make(string name, float seconds, Synth f, bool fadeEdges = true)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * SampleRate));
            var d = new float[n];
            var r = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float edge = fadeEdges ? Mathf.Clamp01(t / 0.002f) * Mathf.Clamp01((seconds - t) / 0.002f) : 1f;
                d[i] = Mathf.Clamp(f(t, r) * edge, -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);
    }
}
