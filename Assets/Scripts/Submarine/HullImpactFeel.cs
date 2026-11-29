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

        [Header("Scraping along rock")]
        [Tooltip("Shake kept up while grinding along rock at full scrape (trauma floor).")]
        public float scrapeTrauma = 0.55f;
        [Tooltip("Time between grinding bumps at full scrape / at a light scrape, seconds.")]
        public Vector2 scrapeBumpInterval = new Vector2(0.22f, 0.7f);

        AudioSource source;
        float trauma;
        float seed;
        float scrape;
        float nextBump;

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
            // The recorded hull (thud, strain, rivet, grinding screech) on the same hits (PS1 pack).
            recorded = GetComponent<Audio.HullFeelAudio>();
            if (recorded == null)
                recorded = gameObject.AddComponent<Audio.HullFeelAudio>();
        }

        Audio.HullFeelAudio recorded;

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
            if (recorded != null)
                recorded.Impact(strength);
        }

        /// <summary>Shakes the hull without the rock-impact sound (a torpedo launch or hit brings its own sound);
        /// <paramref name="amount"/> 0–1 is added to the trauma.</summary>
        public void AddTrauma(float amount) => trauma = Mathf.Clamp01(trauma + Mathf.Max(0f, amount));

        /// <summary>How hard the hull grinds along rock this frame, 0–1 (from the drive's synced value).</summary>
        public void SetScrape(float value)
        {
            scrape = Mathf.Clamp01(value);
            if (recorded != null)
                recorded.Scrape(scrape);
        }

        void Update()
        {
            trauma = Mathf.Max(0f, trauma - traumaDecay * Time.deltaTime);
            if (scrape > 0.05f)
            {
                // Grinding along the wall: the hull keeps knocking on the rock — bumps and a steady shake.
                trauma = Mathf.Max(trauma, scrapeTrauma * Mathf.Sqrt(scrape));
                nextBump -= Time.deltaTime;
                if (nextBump <= 0f)
                {
                    nextBump = Mathf.Lerp(scrapeBumpInterval.y, scrapeBumpInterval.x, scrape) * Random.Range(0.7f, 1.3f);
                    trauma = Mathf.Clamp01(trauma + 0.15f + 0.2f * scrape);
                    if (impactClip != null && source != null)
                    {
                        source.pitch = Random.Range(0.9f, 1.15f);
                        source.PlayOneShot(impactClip, volume * (0.25f + 0.45f * scrape));
                    }
                }
            }
            else
                nextBump = 0f;
            float s = trauma * trauma * shakeScale * UnderPressure.Menu.GameSettings.CameraShake;   // main menu › Oynanış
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
