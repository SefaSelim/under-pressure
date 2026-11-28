using UnityEngine;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// The radio on the table that the tutorial voice speaks from (a stand-in cube for now; the real radio model will
    /// replace it). Plays a line through a radio chain — band-pass (high-pass + low-pass), a touch of distortion and a
    /// quiet static bed — with a press-to-talk click first, and trembles while it talks (by the voice's loudness).
    /// Local presentation on every peer (TutorialPresenter tells it what to play).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TutorialRadio : MonoBehaviour
    {
        [Tooltip("Muffled radio band: frequencies below / above are cut, Hz.")]
        public float highPass = 420f, lowPass = 2700f;
        [Range(0f, 1f)] public float distortion = 0.22f;
        [Tooltip("Tremble while talking: most offset, metres, and how fast it changes.")]
        public float shake = 0.0035f;
        public float shakeRate = 38f;
        [Tooltip("How much of the 3D position you hear (0 = everywhere the same, 1 = fully from the radio).")]
        [Range(0f, 1f)] public float spatial = 0.7f;

        AudioSource voice, staticBed, fx;
        Vector3 rest;
        float level;
        readonly float[] samples = new float[256];
        double voiceAt;
        AudioClip pending;

        public bool Talking => voice != null && (voice.isPlaying || pending != null);

        void Awake()
        {
            rest = transform.localPosition;
            voice = Source("Voice", true);
            UnderPressure.Settings.AudioLevels.Route(voice, UnderPressure.Settings.AudioChannel.Voice);
            staticBed = Source("Static", false);
            staticBed.loop = true;
            fx = Source("Fx", false);
        }

        AudioSource Source(string name, bool radioChain)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = spatial;
            s.minDistance = 1.5f;
            s.maxDistance = 14f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.dopplerLevel = 0f;
            if (radioChain)
            {
                go.AddComponent<AudioHighPassFilter>().cutoffFrequency = highPass;
                var lp = go.AddComponent<AudioLowPassFilter>();
                lp.cutoffFrequency = lowPass;
                lp.lowpassResonanceQ = 1.4f;
                go.AddComponent<AudioDistortionFilter>().distortionLevel = distortion;
            }
            return s;
        }

        /// <summary>Click, then the line, with static under it.</summary>
        public void Say(AudioClip line, AudioClip click, AudioClip staticLoop, float voiceVolume, float staticVolume)
        {
            if (click != null) fx.PlayOneShot(click, 0.8f);
            voice.Stop();
            voice.volume = voiceVolume;
            pending = line;
            voiceAt = AudioSettings.dspTime + 0.12;
            if (staticLoop != null)
            {
                staticBed.clip = staticLoop;
                staticBed.volume = staticVolume;
                if (!staticBed.isPlaying) staticBed.Play();
            }
        }

        /// <summary>The signal breaks up: cut the voice, play the jammed crackle, then silence.</summary>
        public void Cut(AudioClip cutoff)
        {
            pending = null;
            if (cutoff != null) fx.PlayOneShot(cutoff, 1f);
            staticBed.Stop();
        }

        public void Silence()
        {
            pending = null;
            voice.Stop();
            staticBed.Stop();
        }

        void Update()
        {
            if (pending != null && AudioSettings.dspTime >= voiceAt)
            {
                voice.clip = pending;
                voice.Play();
                pending = null;
            }
            // Loudness of what the voice is playing now drives the tremble.
            float target = 0f;
            if (voice.isPlaying)
            {
                voice.GetOutputData(samples, 0);
                float sum = 0f;
                foreach (float x in samples) sum += x * x;
                target = Mathf.Clamp01(Mathf.Sqrt(sum / samples.Length) * 6f);
            }
            else if (staticBed.isPlaying && !voice.isPlaying && pending == null)
                staticBed.Stop();   // the line ended: the carrier drops
            level = Mathf.Lerp(level, target, 1f - Mathf.Exp(-20f * Time.deltaTime));
            float t = Time.time * shakeRate;
            Vector3 o = new Vector3(Mathf.PerlinNoise(t, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t) - 0.5f, Mathf.PerlinNoise(t, 5.1f) - 0.5f);
            transform.localPosition = rest + o * (2f * shake * level);
        }
    }
}
