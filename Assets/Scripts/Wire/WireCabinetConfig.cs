using UnityEngine;

namespace UnderPressure.Wire
{
    /// <summary>
    /// Every tunable value of the helm wire fault and the wire cabinet (MAIN_GDD › Dümen elektriği).
    /// Asset: <c>Assets/Settings/Gameplay/WireCabinetConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Wire Cabinet Config", fileName = "WireCabinetConfig")]
    public sealed class WireCabinetConfig : ScriptableObject
    {
        [Header("Fault timing (seconds)")]
        [Tooltip("The first fault after the game starts (user: around the 2nd minute).")]
        [Min(5f)] public float firstFaultDelay = 120f;
        [Tooltip("Random ± spread around the first fault.")]
        [Min(0f)] public float firstFaultJitter = 15f;
        [Tooltip("Time from a repair to the next fault (user: about 6 minutes).")]
        [Min(10f)] public float faultInterval = 360f;
        [Tooltip("Random ± spread around the interval.")]
        [Min(0f)] public float faultJitter = 30f;
        [Tooltip("A wrong cable's badge glows red this long before every plug pops out and a new LED lights.")]
        [Min(0f)] public float wrongResetSeconds = 2f;
        [Tooltip("After a short circuit, the plugs jump out of the sockets after this delay.")]
        [Min(0f)] public float shortCircuitPopSeconds = 0.35f;

        [Header("Interaction")]
        [Tooltip("Crosshair reach from the eye, metres.")]
        [Min(0.3f)] public float reachMeters = 2.2f;
        [Tooltip("The server ignores input from players farther than this from the cabinet.")]
        [Min(0.5f)] public float serverRangeMeters = 3.5f;
        [Tooltip("A released plug goes into a free socket whose mouth is this close, metres.")]
        [Min(0.005f)] public float snapDistance = 0.05f;
        [Tooltip("The held plug moves on a plane this far in front of the socket faces (cabinet local -Z), metres.")]
        public float dragPlaneOffset = 0.0f;
        [Tooltip("How often the holder sends the plug position to the others, per second.")]
        [Min(2f)] public float holdSendRate = 15f;

        [Header("Cable physics")]
        [Tooltip("Substeps per step (cost grows linearly: about 0.2 ms each for the four cables in the Editor).")]
        [Min(1)] public int iterations = 8;
        [Range(0.5f, 1f)] public float damping = 0.985f;
        [Min(0.005f)] public float contactDistance = 0.024f;
        public Vector3 gravity = new Vector3(0f, -9.81f, 0f);
        [Tooltip("Free joints stay inside this box (submarine space; the submarine sits at the origin).")]
        public Vector3 boxMin = new Vector3(-0.43f, 0.171f, 3.955f);
        public Vector3 boxMax = new Vector3(0.30f, 0.64f, 4.15f);
        [Tooltip("Fixed simulation step.")]
        [Min(0.002f)] public float simStep = 1f / 60f;

        [Header("Lamps")]
        public Color statusGreen = new Color(0.25f, 1f, 0.3f);
        public Color statusRed = new Color(1f, 0.12f, 0.08f);
        [Min(0f)] public float statusEmission = 2.2f;
        [Tooltip("Emission multiplier of the lit state LED over its base colour.")]
        [Min(0f)] public float ledEmission = 4f;
        public Color badgeRed = new Color(1f, 0.08f, 0.05f);
        [Min(0f)] public float badgeEmission = 2.5f;

        [Header("Short circuit")]
        [Tooltip("Additive spark material (made by the setup menu; a saved asset so builds keep its shader).")]
        public Material sparkMaterial;
        [Min(0f)] public float kickPitchVelocity = 30f;
        [Min(0f)] public float kickRollVelocity = 26f;
        [Tooltip("Players within this distance of the cabinet feel the jolt.")]
        [Min(0f)] public float kickRadius = 4f;
        [Tooltip("How long KISA DEVRE stays under the crosshair.")]
        [Min(0f)] public float messageSeconds = 2.5f;
    }
}
