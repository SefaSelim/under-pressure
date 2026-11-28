using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Tuning for the submarine drive and the helm (MAIN_GDD: Sürüş — constant forward speed, the wheel steers
    /// left/right; depth and speed control come later). Asset: Assets/Settings/Gameplay/SubmarineDriveSettings.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Submarine Drive Settings", fileName = "SubmarineDriveSettings")]
    public sealed class SubmarineDriveSettings : ScriptableObject
    {
        [Header("Drive")]
        [Tooltip("Constant forward speed, m/s.")]
        public float forwardSpeed = 3f;

        [Tooltip("Heading change at full wheel lock, degrees per second.")]
        public float maxTurnRate = 10f;

        [Header("Wheel")]
        [Tooltip("Wheel lock each way, degrees of wheel rotation.")]
        public float wheelMax = 135f;

        [Tooltip("How often the helm owner sends the wheel angle, seconds.")]
        public float steerSendInterval = 0.05f;

        [Header("Helm")]
        [Tooltip("How far the wheel can be grabbed from, metres (camera to the grabbed point).")]
        public float interactDistance = 2.2f;

        [Tooltip("The wheel can be grabbed up to this many rim radii from its centre (rim, spokes and hub).")]
        public float grabReach = 1.25f;

        [Tooltip("Points closer to the centre than this (metres) give no direction: grabbing there and dragging the pointer through it does nothing.")]
        public float minGrabRadius = 0.03f;

        [Tooltip("Screen pixels the drag pointer moves per pixel of mouse movement.")]
        public float pointerSensitivity = 1f;

        [Tooltip("Farther than this from the wheel centre (metres) the grab is let go (the player walked away).")]
        public float releaseDistance = 3f;

        [Header("Client smoothing")]
        [Tooltip("How fast a client pulls its predicted pose to the server's, 1/s.")]
        public float correctionRate = 3f;
    }
}
