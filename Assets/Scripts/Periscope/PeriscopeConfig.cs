using UnityEngine;

namespace UnderPressure.Periscope
{
    /// <summary>
    /// Every tunable value of the periscope (MAIN_GDD › Periskop). Model part names and travel limits come from
    /// SYSTEM_MAP › Periscope hookup. Asset: <c>Assets/Settings/Gameplay/PeriscopeConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Periscope Config", fileName = "PeriscopeConfig")]
    public sealed class PeriscopeConfig : ScriptableObject
    {
        [Header("Lift (GDD: rest 1.94 m, aimed at −10 cm, in use eyepiece at 1.62 m)")]
        [Tooltip("Drop while the local player aims at it, metres.")]
        [Range(0f, 0.4f)] public float hoverDrop = 0.10f;
        [Tooltip("Drop while someone looks through it, metres (do not exceed 0.40: the tube must stay in its sleeve).")]
        [Range(0f, 0.4f)] public float useDrop = 0.40f;
        [Tooltip("Time to slide between rest and the hover drop, seconds.")]
        [Min(0.01f)] public float hoverSeconds = 0.18f;
        [Tooltip("Time to slide all the way down or back up when used, seconds.")]
        [Min(0.01f)] public float useSeconds = 0.45f;

        [Header("Turning (GDD: 360° with the mouse)")]
        [Tooltip("Degrees of periscope turn per pixel of mouse movement.")]
        [Min(0.001f)] public float yawPerPixel = 0.08f;
        [Tooltip("1 or −1: flips the turn if the model's axis comes in mirrored (mouse right must turn the view right).")]
        public float yawSign = 1f;
        [Tooltip("How fast the other player's periscope follows the synced turn, 1/s.")]
        [Min(0.1f)] public float remoteFollowRate = 14f;
        [Tooltip("Seconds between turn updates sent to the server while turning.")]
        [Min(0.01f)] public float yawSendInterval = 0.05f;

        [Header("Interaction")]
        [Tooltip("Farthest distance from the eye at which E works, metres.")]
        [Min(0.3f)] public float reachMeters = 2.4f;
        [Tooltip("The server ignores players farther than this from the periscope along the floor, metres.")]
        [Min(0.5f)] public float serverRangeMeters = 3.0f;
        [Tooltip("Time for the player to step to the eyepiece when using it, seconds.")]
        [Min(0.01f)] public float stepInSeconds = 0.3f;
        [Tooltip("The body stands this much closer to the eyepiece than the model's stand point, metres (puts the mask's " +
                 "eyes into the eyecup; measured on the submariner: head 0.37 m behind the eyepiece at the stand point).")]
        [Range(0f, 0.3f)] public float standCloser = 0.2f;

        [Header("View (from the outer head)")]
        [Tooltip("Field of view through the periscope, degrees (right mouse button still zooms on top of it).")]
        [Range(10f, 90f)] public float viewFov = 50f;
        [Tooltip("Fixed downward tilt of the view, degrees: the propeller (aft) and the bow deck sit below the head's level " +
                 "line (the propeller ~32° down), so the GDD's aft view needs it. Not a mouse control.")]
        [Range(0f, 45f)] public float viewTiltDown = 22f;
        [Tooltip("Near clip plane through the periscope, metres (the head glass sits right in front of the view point).")]
        [Min(0.01f)] public float viewNearClip = 0.05f;
        [Tooltip("Black blink when the eyes go to the eyepiece or leave it, seconds.")]
        [Min(0f)] public float blinkSeconds = 0.35f;

        [Header("Propeller (seen when looking aft)")]
        [Tooltip("Propeller turn per metre per second of submarine speed, degrees per second.")]
        public float propellerDegreesPerMeter = 90f;
        [Tooltip("Propeller shaft in the propeller pivot's local space.")]
        public Vector3 propellerAxis = Vector3.up;
    }
}
