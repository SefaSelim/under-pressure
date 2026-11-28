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

        [Tooltip("Wheel degrees per pixel of horizontal mouse movement while steering.")]
        public float wheelPerPixel = 0.25f;

        [Tooltip("How often the helm owner sends the wheel angle, seconds.")]
        public float steerSendInterval = 0.05f;

        [Header("Helm")]
        [Tooltip("How far the helm can be reached from, metres (camera ray).")]
        public float interactDistance = 2.2f;

        [Tooltip("Camera pitch while steering, degrees (positive = down).")]
        public float seatedPitch = 14f;

        [Tooltip("Distance behind the wheel centre where the pilot stands, metres.")]
        public float standBehindWheel = 0.55f;

        [Header("Client smoothing")]
        [Tooltip("How fast a client pulls its predicted pose to the server's, 1/s.")]
        public float correctionRate = 3f;
    }
}
