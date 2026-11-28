using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Tuning for the submarine drive and the helm controls (MAIN_GDD: Sürüş — the wheel steers left/right, the
    /// notched speed lever sets the speed, the nose lever tilts the bow up/down to change depth; the hull sways and
    /// banks into turns; the helm gauges follow the values). Asset: Assets/Settings/Gameplay/SubmarineDriveSettings.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Submarine Drive Settings", fileName = "SubmarineDriveSettings")]
    public sealed class SubmarineDriveSettings : ScriptableObject
    {
        [Header("Speed (notched lever)")]
        [Tooltip("Speed of each lever notch, m/s: Stop, Slow, Half, Full.")]
        public float[] speedNotches = { 0f, 1.5f, 3f, 5f };

        [Tooltip("Notch the submarine starts in (index into speedNotches).")]
        public int startNotch = 2;

        [Tooltip("How fast the speed changes toward the notch, m/s per second.")]
        public float speedChangeRate = 0.6f;

        [Tooltip("Speed at which turning, swaying and banking are at their nominal strength, m/s.")]
        public float referenceSpeed = 3f;

        [Header("Turning")]
        [Tooltip("Heading change at full wheel lock and reference speed, degrees per second (scales with speed).")]
        public float maxTurnRate = 10f;

        [Header("Nose and depth")]
        [Tooltip("Nose angle at full nose lever, degrees.")]
        public float maxNoseAngle = 10f;

        [Tooltip("How fast the nose tilts toward the lever's angle, degrees per second.")]
        public float noseChangeRate = 4f;

        [Tooltip("Lowest the submarine can go, metres from the start height (negative = deeper).")]
        public float minDepth = -8f;

        [Tooltip("Highest the submarine can go, metres from the start height.")]
        public float maxDepth = 3f;

        [Header("Sway and banking (visual)")]
        [Tooltip("Roll into a turn at full lock and reference speed, degrees (also the most it ever banks).")]
        public float maxBank = 6f;

        [Tooltip("How fast the bank follows the turn, 1/s.")]
        public float bankResponse = 1.5f;

        [Tooltip("Gentle side-to-side roll while moving, degrees.")]
        public float swayRoll = 0.8f;

        [Tooltip("Gentle nose bob while moving, degrees.")]
        public float swayPitch = 0.3f;

        [Tooltip("Sway left when stopped, as a fraction of the moving sway.")]
        public float swayAtRest = 0.25f;

        [Tooltip("How much of the hull's roll/pitch the player's head keeps level (0 = the view rolls with the cabin, 1 = the view stays level and the cabin appears to lean).")]
        [Range(0f, 1f)] public float cameraLean = 0.6f;

        [Header("Wheel")]
        [Tooltip("Wheel lock each way, degrees of wheel rotation.")]
        public float wheelMax = 135f;

        [Tooltip("How often a held control sends its value, seconds.")]
        public float steerSendInterval = 0.05f;

        [Header("Grabbing")]
        [Tooltip("How far a control can be grabbed from, metres (camera to the grabbed point).")]
        public float interactDistance = 2.2f;

        [Tooltip("The wheel can be grabbed up to this many rim radii from its centre (rim, spokes and hub).")]
        public float grabReach = 1.25f;

        [Tooltip("Points closer to the wheel centre than this (metres) give no direction: grabbing there and dragging the pointer through it does nothing.")]
        public float minGrabRadius = 0.03f;

        [Tooltip("A lever is grabbed when the crosshair passes this close to its arm or knob, metres.")]
        public float leverGrabRadius = 0.06f;

        [Tooltip("Lever swing per metre the crosshair moves up/down at the knob, as a multiple of the arm's own swing.")]
        public float leverDragGain = 1f;

        [Tooltip("Farther than this from a control (metres) the grab is let go (the player walked away).")]
        public float releaseDistance = 3f;

        [Header("Client smoothing")]
        [Tooltip("How fast a client pulls its predicted pose to the server's, 1/s.")]
        public float correctionRate = 3f;

        public int NotchCount => speedNotches != null ? speedNotches.Length : 0;

        public float NotchSpeed(int notch) =>
            NotchCount == 0 ? 0f : speedNotches[Mathf.Clamp(notch, 0, NotchCount - 1)];

        public float MaxSpeed
        {
            get
            {
                float m = 0f;
                if (speedNotches != null)
                    foreach (float s in speedNotches) m = Mathf.Max(m, s);
                return m;
            }
        }
    }
}
