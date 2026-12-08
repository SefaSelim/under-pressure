using UnityEngine;

namespace UnderPressure.Voice
{
    /// <summary>
    /// Tuning for the proximity voice chat (MAIN_GDD › Ses iletişimi — yakın ses). Lives at
    /// <c>Resources/Audio/UP_VoiceChat.asset</c>; when the asset is missing the defaults below are used.
    /// Distances are 🧪 starting values to be tuned in playtests.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Voice Chat Config", fileName = "UP_VoiceChat")]
    public sealed class VoiceChatConfig : ScriptableObject
    {
        public const string ResourcePath = "Audio/UP_VoiceChat";

        [Header("Hearing (remote players)")]
        [Tooltip("Full volume up to this distance, metres.")]
        public float minDistance = 1.5f;
        [Tooltip("Silent from this distance, metres.")]
        public float maxDistance = 18f;
        [Tooltip("Volume by distance / maxDistance (Unity custom rolloff). Empty = linear from min to max.")]
        public AnimationCurve rolloff = new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(0.083f, 1f), new Keyframe(0.33f, 0.6f), new Keyframe(0.67f, 0.2f), new Keyframe(1f, 0f));
        [Tooltip("Stereo width of a close voice, degrees.")]
        public float spread = 20f;
        [Tooltip("Gain on the decoded voice before the 3D fade.")]
        [Range(0f, 8f)] public float playbackGain = 3f;
        [Tooltip("Soft limiter knee on the listener: louder samples are rounded off instead of clipping (0..1).")]
        [Range(0.3f, 1f)] public float limiterKnee = 0.7f;
        [Tooltip("Height of the mouth above the player's feet when the head bone is not found, metres.")]
        public float mouthHeight = 1.6f;

        [Header("Steel compartment echo (AudioReverbFilter, millibels / seconds)")]
        public float dryLevel = 0f;
        public float room = -1200f;
        public float roomHF = -500f;
        public float roomLF = -300f;
        public float decayTime = 0.8f;
        public float decayHFRatio = 0.7f;
        public float reflectionsLevel = -400f;
        public float reflectionsDelay = 0.008f;
        public float reverbLevel = -200f;
        public float reverbDelay = 0.011f;
        public float hfReference = 5000f;
        public float lfReference = 250f;
        public float diffusion = 80f;
        public float density = 70f;
        [Tooltip("Cuts mic rumble below this frequency, Hz (0 = off).")]
        public float highPassHz = 110f;

        [Header("Network")]
        [Tooltip("How long captured voice is gathered before it is sent, seconds.")]
        public float sendInterval = 0.04f;
        [Tooltip("Voice buffered on the listener before playback starts, seconds (absorbs network jitter).")]
        public float jitterBuffer = 0.1f;
        [Tooltip("More than this buffered and the oldest voice is dropped to catch up, seconds.")]
        public float maxBuffered = 0.4f;
        [Tooltip("Server cap per speaker, bytes per second (Steam voice is ~2-4 KB/s, the fallback codec ~8 KB/s).")]
        public int maxBytesPerSecond = 16000;

        [Header("Microphone")]
        [Tooltip("Automatic gain (fallback mic path; Steam does its own): the speech level it aims for, RMS 0..1.")]
        [Range(0.02f, 0.4f)] public float agcTargetRms = 0.12f;
        [Tooltip("Most the automatic gain may raise a quiet mic, times.")]
        [Range(1f, 20f)] public float agcMaxGain = 10f;
        [Tooltip("Below this RMS a frame is treated as background noise: the gain is not raised for it.")]
        public float agcNoiseFloor = 0.004f;
        [Tooltip("Open mic: keeps sending this long after the voice drops under the threshold, seconds.")]
        public float openMicRelease = 0.35f;
        [Tooltip("The speaking marker stays on this long after the last voice packet, seconds.")]
        public float speakingHold = 0.25f;

        static VoiceChatConfig cached;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cached = null;

        /// <summary>The asset, or a default instance when it is missing.</summary>
        public static VoiceChatConfig Get()
        {
            if (cached == null)
            {
                cached = Resources.Load<VoiceChatConfig>(ResourcePath);
                if (cached == null)
                    cached = CreateInstance<VoiceChatConfig>();
            }
            return cached;
        }
    }
}
