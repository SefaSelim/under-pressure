using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// What every player in the cabin feels when the hull hits rock (MAIN_GDD: Sürüş — çarpma): a muffled thud through
    /// the hull and a short camera shake, both scaled by how hard the hit was. The server decides the hit
    /// (<see cref="SubmarineDrive"/>) and every peer plays it; the shake is read by the local player's camera.
    /// </summary>
    /// <remarks>
    /// Shake follows the trauma model: a hit adds trauma (0–1), the shake is trauma² × smooth noise, trauma decays
    /// over time. Rotation only (the player's position is never moved).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HullImpactFeel : MonoBehaviour
    {
        [Tooltip("The hull impact sound (Assets/Audio/Submarine/SFX_Hull_Impact.wav).")]
        public AudioClip impactClip;
        [Range(0f, 1f)] public float volume = 0.9f;
        [Tooltip("Pitch range for variety; harder hits play lower.")]
        public Vector2 pitchRange = new Vector2(0.82f, 1.05f);

        [Header("Shake")]
        [Tooltip("Largest shake, degrees (pitch, yaw, roll).")]
        public Vector3 maxShake = new Vector3(2.2f, 1.6f, 3.2f);
        [Tooltip("Shake noise frequency, Hz.")]
        public float shakeFrequency = 14f;
        [Tooltip("Trauma lost per second.")]
        public float traumaDecay = 1.1f;
        [Tooltip("Global multiplier (accessibility).")]
        [Range(0f, 1f)] public float shakeScale = 1f;

        AudioSource source;
        float trauma;
        float seed;

        /// <summary>Camera shake to apply on top of the view this frame.</summary>
        public Quaternion ShakeRotation { get; private set; } = Quaternion.identity;
        public float Trauma => trauma;
        /// <summary>Hits played on this peer, and the last one's strength (for checks).</summary>
        public int PlayedCount { get; private set; }
        public float LastStrength { get; private set; }

        void Awake()
        {
            source = GetComponent<AudioSource>();
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;   // the whole hull rings: heard the same everywhere in the cabin
            source.loop = false;
            seed = Random.value * 100f;
        }

        /// <summary>Plays one hit; <paramref name="strength"/> 0–1.</summary>
        public void Play(float strength)
        {
            strength = Mathf.Clamp01(strength);
            PlayedCount++;
            LastStrength = strength;
            trauma = Mathf.Clamp01(trauma + 0.35f + 0.65f * strength);
            if (impactClip != null && source != null)
            {
                source.pitch = Mathf.Lerp(pitchRange.y, pitchRange.x, strength) * Random.Range(0.97f, 1.03f);
                source.PlayOneShot(impactClip, volume * (0.45f + 0.55f * strength));
            }
        }

        void Update()
        {
            trauma = Mathf.Max(0f, trauma - traumaDecay * Time.deltaTime);
            float s = trauma * trauma * shakeScale;
            if (s <= 0f)
            {
                ShakeRotation = Quaternion.identity;
                return;
            }
            float t = Time.time * shakeFrequency;
            float x = (Mathf.PerlinNoise(seed, t) * 2f - 1f) * maxShake.x * s;
            float y = (Mathf.PerlinNoise(seed + 13.1f, t) * 2f - 1f) * maxShake.y * s;
            float z = (Mathf.PerlinNoise(seed + 27.7f, t) * 2f - 1f) * maxShake.z * s;
            ShakeRotation = Quaternion.Euler(x, y, z);
        }
    }
}
