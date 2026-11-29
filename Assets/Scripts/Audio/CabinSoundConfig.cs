using System;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>Where in the cabin a hull sound comes from (points in the submarine's local space).</summary>
    public enum HullAnchor { Anywhere = 0, Pipes = 1, AftHatch = 2, TopHatch = 3, UsDevice = 4 }

    /// <summary>One recorded hull stress sound and its own random timer (MAIN_GDD › Ses ve ortam).</summary>
    [Serializable]
    public sealed class HullSound
    {
        public string id;
        public AudioClip clip;
        public bool enabled = true;
        [Tooltip("Seconds between two plays (random in the range), before the phase multiplier.")]
        public Vector2 interval = new Vector2(20f, 40f);
        public Vector2 volume = new Vector2(0.3f, 0.45f);
        public Vector2 pitch = new Vector2(0.94f, 1.06f);
        [Tooltip("Off = heard the same everywhere (2D, the whole hull rings).")]
        public bool spatial = true;
        public HullAnchor anchor = HullAnchor.Anywhere;
        public float minDistance = 1.5f;
        public float maxDistance = 16f;
        [Range(0, 256)] public int priority = 150;
        [Tooltip("A big sound: at least bigGap seconds from the last big one, the beds pull back before it, silent while " +
                 "the oxygen siren sounds.")]
        public bool big;
        [Tooltip("Plays per run, rolled at the start (0, 0 = no limit).")]
        public Vector2Int perRun = Vector2Int.zero;
        [Tooltip("Not before this many seconds of play.")]
        public float earliest;
        [Tooltip("Plays during the calm first seconds (calmSeconds) too.")]
        public bool calm;
        [Range(0f, 1f)] public float burstChance;
        public Vector2Int burstCount = new Vector2Int(2, 3);
        public Vector2 burstGap = new Vector2(0.3f, 0.9f);
    }

    /// <summary>
    /// Every recorded sound of the cabin (the PS1 22 kHz pack, <c>Assets/Audio/PS1</c>) and how it is played: the two
    /// ambience beds, the hull stress scheduler, the footsteps and the oxygen station's recorded cues
    /// (MAIN_GDD › Ses ve ortam, Oksijen basınç istasyonu). Numbers from the sound-designer spec (2026-11-29); tune by
    /// ear. Loaded from <c>Resources/Audio/UP_CabinSound</c>; filled by <c>Under Pressure/Setup/Cabin Sound</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Cabin Sound Config", fileName = "UP_CabinSound")]
    public sealed class CabinSoundConfig : ScriptableObject
    {
        public const string ResourcePath = "Audio/UP_CabinSound";

        static CabinSoundConfig cached;
        static bool looked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            looked = false;
        }

        /// <summary>The project's config, or null when it is missing (callers fall back to their old sound).</summary>
        public static CabinSoundConfig Load()
        {
            if (!looked)
            {
                cached = Resources.Load<CabinSoundConfig>(ResourcePath);
                looked = true;
            }
            return cached;
        }

        [Header("Ambience beds")]
        [Tooltip("Both beds are levelled to this loudness first (PackClips); the volumes below are the mix.")]
        [Range(-40f, 0f)] public float bedLoudnessDb = -20f;
        public AudioClip deepPressure;
        [Range(0f, 1f)] public float deepPressureVolume = 0.32f;
        public AudioClip waterBed;
        [Range(0f, 1f)] public float waterBedVolume = 0.40f;
        [Range(0f, 1f)] public float waterBedSpatial = 0.8f;
        public float waterBedMinDistance = 2f;
        public float waterBedMaxDistance = 14f;
        [Tooltip("Water bed source, submarine local space (the forward glass).")]
        public Vector3 waterBedPoint = new Vector3(0f, 1.8f, 4.6f);
        [Tooltip("Seconds the beds take to come in when the player arrives in the cabin.")]
        public float fadeInSeconds = 3f;
        [Tooltip("Seconds everything fades out when the boat is lost (oxygen burst, sunk).")]
        public float fadeOutSeconds = 1.2f;

        [Header("Ducking")]
        [Range(0f, 1f)] public float morseDuck = 0.6f;
        [Range(0f, 1f)] public float sirenBedDuck = 0.7f;
        [Range(0f, 1f)] public float bigPreDuck = 0.7f;
        [Tooltip("Seconds the beds pull back before a big hull sound.")]
        public float bigPreDuckSeconds = 0.8f;

        [Header("Power cut")]
        [Range(0f, 1f)] public float cutDeepLevel = 0.12f / 0.32f;
        [Range(0f, 1f)] public float cutWaterLevel = 0.25f / 0.40f;
        public float cutDipSeconds = 0.25f;
        [Tooltip("Silence after the lights go before the one long groan, seconds.")]
        public Vector2 cutGroanDelay = new Vector2(1.5f, 2.0f);
        [Range(0f, 1f)] public float cutGroanVolume = 0.9f;
        public Vector2 cutGroanPitch = new Vector2(0.90f, 0.95f);
        public float cutRecoverSeconds = 3f;

        [Header("Hull sounds on events (HullFeelAudio)")]
        [Range(0f, 1f)] public float impactVolume = 0.9f;
        [Tooltip("Rock hits at least this strong (0–1) land the deep thud; weaker ones knock and strain.")]
        [Range(0f, 1f)] public float impactHeavyFrom = 0.45f;
        [Range(0f, 1f)] public float impactRivetChance = 0.35f;
        [Tooltip("Scrape value (0–1) from which the grinding screech sounds.")]
        [Range(0f, 1f)] public float grindFrom = 0.2f;
        [Range(0f, 1f)] public float grindVolume = 0.6f;
        [Range(0f, 1f)] public float torpedoHitVolume = 1f;

        [Header("Hull scheduler")]
        [Tooltip("All random hull intervals × this (lower = livelier hull).")]
        [Range(0.2f, 2f)] public float intervalScale = 0.55f;
        [Tooltip("Every hull clip is levelled to this loudness first (PackClips), so the volumes in the table are the mix.")]
        [Range(-40f, 0f)] public float hullLoudnessDb = -14f;
        public HullSound[] hull = new HullSound[0];
        public float minGap = 2.5f;
        public float bigGap = 25f;
        [Min(1)] public int maxSimultaneous = 2;
        [Tooltip("Only the calm sounds play this long at the start, at calmMultiplier × their intervals.")]
        public float calmSeconds = 45f;
        public float calmMultiplier = 1.3f;
        [Tooltip("From this many seconds the intervals shorten (the second half of a run).")]
        public float lateSeconds = 240f;
        public float lateMultiplier = 0.8f;
        [Tooltip("Interval multiplier while a mandatory event runs (power cut, wire fault, torpedo wave).")]
        public float eventMultiplier = 0.6f;
        [Tooltip("While the oxygen siren sounds: only clips this short, at sirenHullVolume.")]
        public float sirenMaxClipSeconds = 1.2f;
        [Range(0f, 1f)] public float sirenHullVolume = 0.7f;
        public float sirenBigHoldSeconds = 5f;
        [Tooltip("Two plays in a row of an anywhere-sound are at least this far apart, metres.")]
        public float emitterSpread = 2f;

        [Header("Hull emitter points (submarine local space)")]
        public Vector3 cabinMin = new Vector3(-1.7f, 0.4f, -4.1f);
        public Vector3 cabinMax = new Vector3(1.7f, 2.3f, 4.3f);
        public Vector3[] pipePoints = { new Vector3(-0.8f, 2.25f, -3f), new Vector3(0.8f, 2.25f, -1f), new Vector3(-0.6f, 2.25f, 1.5f), new Vector3(0.7f, 2.25f, 3.2f) };
        public Vector3 aftHatchPoint = new Vector3(0f, 1.2f, -4.3f);
        public Vector3 topHatchPoint = new Vector3(0f, 2.4f, -1.5f);
        public Vector3 usDevicePoint = new Vector3(-1.6f, 1.1f, 0.8f);

        [Header("Footsteps")]
        public AudioClip stepOwn;
        public AudioClip stepRemote;
        [Tooltip("Metres between steps walking and running (the run plays the walk animation faster).")]
        public float stride = 0.75f;
        public float crouchStride = 0.55f;
        public float firstStep = 0.15f;
        [Tooltip("Below this speed the player stands, m/s.")]
        public float standSpeed = 0.3f;
        [Tooltip("Steps are levelled to this loudness (dBFS RMS of the loudest 50 ms, PackClips) before the volumes " +
                 "below; the recordings are ~20 dB quieter than the rest of the pack. 0 = as recorded.")]
        [Range(-40f, 0f)] public float stepLoudnessDb = -11f;
        [Range(0f, 1f)] public float walkVolume = 0.75f;
        [Range(0f, 1f)] public float runVolume = 0.9f;
        [Range(0f, 1f)] public float crouchVolume = 0.42f;
        public Vector2 stepVolumeJitter = new Vector2(0.88f, 1f);
        public float stepPitchJitter = 0.04f;
        public float leftPitch = 0.97f;
        public float rightPitch = 1.025f;
        public float runPitch = 1.03f;
        public float crouchPitch = 0.96f;
        public float stepMinInterval = 0.12f;
        public float remoteMinDistance = 1f;
        public float remoteMaxDistance = 12f;

        [Header("Fuse panel door (recorded creak over the synth latch)")]
        public AudioClip doorOpenCreak;
        public AudioClip doorCloseCreak;
        [Range(-40f, 0f)] public float doorLoudnessDb = -15f;
        [Range(0f, 1f)] public float doorOpenVolume = 0.75f;
        [Range(0f, 1f)] public float doorCloseVolume = 0.6f;
        [Tooltip("Pitch up: the creak of a small panel door, not a pressure hatch.")]
        public Vector2 doorOpenPitch = new Vector2(1.22f, 1.32f);
        public Vector2 doorClosePitch = new Vector2(1.05f, 1.15f);
        [Range(0f, 1f)] public float doorSynthUnder = 0.55f;

        [Header("Oxygen station (recorded cues)")]
        [Range(-40f, 0f)] public float oxyLoudnessDb = -14f;
        public AudioClip oxyPumpGrab;
        public AudioClip oxyPumpPush;
        public AudioClip oxyPumpReturn;
        public AudioClip oxyReleaseHiss;
        public AudioClip oxyBottleHiss;
        public AudioClip oxyBottleStrain;
        public AudioClip oxyExplosion;
        public AudioClip oxyGaugeTick;
        [Range(0f, 1f)] public float oxyVentLayer = 0.5f;
        [Range(0f, 1f)] public float oxyLeakMin = 0.04f;
        [Range(0f, 1f)] public float oxyLeakMax = 0.18f;
        public Vector2 oxyGaugeVolume = new Vector2(0.25f, 0.4f);
        [Tooltip("Gauge ticks while filling: one every this many seconds at 70 % → 100 %.")]
        public Vector2 oxyGaugeInterval = new Vector2(1.2f, 0.35f);
        public float oxyGaugeFrom = 70f;
        [Tooltip("While venting: one tick per this many percent lost.")]
        public float oxyGaugeVentStep = 5f;
    }
}
