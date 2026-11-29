using UnityEngine;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// The R-48 radio the tutorial voice speaks from (MAIN_GDD › Eğitim telsizi). Plays a line through a radio chain —
    /// band-pass (high-pass + low-pass), a touch of distortion and a quiet static bed — with a press-to-talk click
    /// first, out of the loudspeaker grille. While it talks the whole radio swells very slightly with the voice and
    /// trembles, and the red display shows a running voice wire in place of the frequency digits (flat when silent).
    /// Local presentation on every peer (TutorialPresenter tells it what to play).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TutorialRadio : MonoBehaviour
    {
        [Tooltip("Muffled radio band: frequencies below / above are cut, Hz.")]
        public float highPass = 420f, lowPass = 2700f;
        [Range(0f, 1f)] public float distortion = 0.22f;
        [Tooltip("How much of the 3D position you hear (0 = everywhere the same, 1 = fully from the radio).")]
        [Range(0f, 1f)] public float spatial = 0.7f;

        [Header("Talking")]
        [Tooltip("Growth of the whole radio at full voice (0.018 = 1.8 %). It grows from the middle of its feet.")]
        [Range(0f, 0.05f)] public float pulse = 0.018f;
        [Tooltip("Tremble along the table top while talking: most offset, metres, and how fast it changes.")]
        public float shake = 0.0012f;
        public float shakeRate = 38f;

        [Header("R-48 parts (Under Pressure/Setup/Tutorial)")]
        [Tooltip("Loudspeaker grille: the voice comes from here.")]
        public Transform speaker;
        [Tooltip("The case: the swelling is centred under it.")]
        public Renderer body;
        [Tooltip("Display glass; its first material is the dark glass.")]
        public Renderer screen;
        [Tooltip("The lit frequency digits, hidden: the voice wire takes their place.")]
        public Renderer digits;
        [Tooltip("The unlit digit segments on the glass, painted over with the glass material.")]
        public Material unlitSegments;
        public Material traceMaterial;

        [Header("Voice wire (display's local metres)")]
        [Tooltip("Left and right end of the wire; the MGTS legend stays to the right of it.")]
        public Vector2 traceSpan = new Vector2(-0.072f, 0.043f);
        [Tooltip("Most the wire rises above or falls below the middle.")]
        public float traceHeight = 0.012f;
        public float traceWidth = 0.0014f;
        [Tooltip("New points per second; with 72 points the wire holds the last 1.2 s of the voice.")]
        public float traceRate = 60f;

        // The display leans back 10 degrees: its face normal and up direction, and how far the wire sits off the glass.
        static readonly Vector3 FaceNormal = new Vector3(0f, 0.17365f, -0.98481f);
        static readonly Vector3 FaceUp = new Vector3(0f, 0.98481f, 0.17365f);
        const float TraceLift = 0.0012f;
        const int TracePoints = 72;

        AudioSource voice, staticBed, fx;
        Vector3 restPosition, restScale, pivotOffset;
        float level;
        readonly float[] samples = new float[256];
        double voiceAt;
        AudioClip pending;

        LineRenderer trace;
        readonly Vector3[] points = new Vector3[TracePoints];
        readonly float[] heights = new float[TracePoints];
        float traceClock, phase;

        public bool Talking => voice != null && (voice.isPlaying || pending != null);

        /// <summary>Loudness of the voice now, 0..1, smoothed: drives the swell, the tremble and the wire.</summary>
        public float Level => level;

        void Awake()
        {
            restPosition = transform.localPosition;
            restScale = transform.localScale;
            if (body != null)
            {
                // From the origin to the point under the middle of the case, in the parent's space.
                Vector3 under = transform.InverseTransformPoint(body.bounds.center);
                under.y = 0f;
                pivotOffset = transform.localRotation * Vector3.Scale(restScale, under);
            }
            voice = Source("Voice", true);
            UnderPressure.Settings.AudioLevels.Route(voice, UnderPressure.Settings.AudioChannel.Voice);
            staticBed = Source("Static", false);
            staticBed.loop = true;
            fx = Source("Fx", false);
            BuildTrace();
        }

        AudioSource Source(string name, bool radioChain)
        {
            var go = new GameObject(name);
            go.transform.SetParent(speaker != null ? speaker : transform, false);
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

        void BuildTrace()
        {
            if (screen == null || traceMaterial == null)
            {
                Debug.LogWarning("[Tutorial] radio display parts are not set (run Under Pressure/Setup/Tutorial).", this);
                return;
            }
            if (digits != null) digits.enabled = false;
            Material[] mats = screen.sharedMaterials;
            for (int i = 1; i < mats.Length; i++)
                if (mats[i] == unlitSegments) mats[i] = mats[0];
            screen.sharedMaterials = mats;

            var go = new GameObject("Voice_Trace");
            go.transform.SetParent(screen.transform, false);
            trace = go.AddComponent<LineRenderer>();
            trace.useWorldSpace = false;
            trace.sharedMaterial = traceMaterial;
            trace.widthMultiplier = traceWidth;
            trace.numCornerVertices = 2;
            trace.numCapVertices = 2;
            trace.generateLightingData = true;
            trace.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trace.receiveShadows = false;
            trace.positionCount = TracePoints;
            DrawTrace();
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
            voice.Stop();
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
            float target = 0f;
            if (voice.isPlaying)
            {
                voice.GetOutputData(samples, 0);
                float sum = 0f;
                foreach (float x in samples) sum += x * x;
                target = Mathf.Clamp01(Mathf.Sqrt(sum / samples.Length) * 6f);
            }
            else if (staticBed.isPlaying && pending == null)
                staticBed.Stop();   // the line ended: the carrier drops
            level = Mathf.Lerp(level, target, 1f - Mathf.Exp(-20f * Time.deltaTime));
            if (target <= 0f && level < 0.004f) level = 0f;   // back to rest exactly
            Move();
            RunTrace(Time.deltaTime);
        }

        void Move()
        {
            float grow = pulse * level;
            float t = Time.time * shakeRate;
            // Only along the table top, so the feet never leave it.
            Vector3 tremble = new Vector3(Mathf.PerlinNoise(t, 0.3f) - 0.5f, 0f, Mathf.PerlinNoise(t, 5.1f) - 0.5f);
            transform.localScale = restScale * (1f + grow);
            transform.localPosition = restPosition - pivotOffset * grow + tremble * (2f * shake * level);
        }

        /// <summary>The wire runs right to left like a pulse monitor; its swing is how loud the voice is.</summary>
        void RunTrace(float dt)
        {
            if (trace == null)
                return;
            traceClock = Mathf.Min(traceClock + dt * traceRate, TracePoints);
            bool moved = false;
            for (; traceClock >= 1f; traceClock -= 1f)
            {
                System.Array.Copy(heights, 1, heights, 0, TracePoints - 1);
                // Two unrelated waves, so the peaks differ in height and spacing like speech.
                phase += 1.05f;
                float wave = 0.72f * Mathf.Sin(phase) + 0.28f * Mathf.Sin(phase * 2.37f + 1.3f);
                heights[TracePoints - 1] = Mathf.Clamp(level * 1.35f, 0f, 1f) * wave;
                moved = true;
            }
            if (moved) DrawTrace();
        }

        void DrawTrace()
        {
            for (int i = 0; i < TracePoints; i++)
            {
                float x = Mathf.Lerp(traceSpan.x, traceSpan.y, i / (TracePoints - 1f));
                points[i] = new Vector3(x, 0f, 0f) + FaceNormal * TraceLift + FaceUp * (heights[i] * traceHeight);
            }
            trace.SetPositions(points);
        }

        void OnDisable()
        {
            if (voice == null) return;
            Silence();
            level = 0f;
            transform.localPosition = restPosition;
            transform.localScale = restScale;
        }
    }
}
