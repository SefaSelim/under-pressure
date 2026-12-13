using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>
    /// Every tunable value of the fire extinguishers (MAIN_GDD › Yangın söndürme). View offsets are in metres in the
    /// space of the eyes (x right, y up, z forward); body offsets are in the space of the player's feet.
    /// Asset: <c>Assets/Settings/Gameplay/FireExtinguisherConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Fire Extinguisher Config", fileName = "FireExtinguisherConfig")]
    public sealed class FireExtinguisherConfig : ScriptableObject
    {
        [Header("Rules (GDD numbers)")]
        [Tooltip("A full bottle sprays this long, seconds.")]
        [Min(0.5f)] public float drainSeconds = 8f;
        [Tooltip("An empty bottle fills on a station in this time, seconds.")]
        [Min(0.5f)] public float fillSeconds = 20f;

        [Header("Interaction")]
        [Min(0.3f)] public float reachMeters = 2.2f;
        [Tooltip("The server ignores players farther than this from the bottle or the station.")]
        [Min(0.5f)] public float serverRangeMeters = 3.5f;
        [Tooltip("How far in front of the feet a bottle is set down, metres.")]
        [Min(0.1f)] public float dropDistance = 0.55f;

        [Header("Held, as the carrier sees it (eye space)")]
        [Tooltip("The carry handle on top of the bottle.")]
        public Vector3 viewHandle = new Vector3(0.3f, -0.13f, 0.62f);
        [Tooltip("x = the top leans away from the player, y = which side of the bottle faces them (180 = the label), z = roll.")]
        public Vector3 viewEuler = new Vector3(9f, 200f, -5f);
        [Tooltip("The nozzle (the back of it, where the hose comes in).")]
        public Vector3 viewNozzle = new Vector3(0.09f, -0.17f, 0.56f);
        [Tooltip("The nozzle points at the spot this far along the crosshair, metres.")]
        [Min(0.5f)] public float aimDistance = 3f;

        [Header("Held, as the others see it (from the feet)")]
        public Vector3 bodyHandle = new Vector3(0.2f, 1.0f, 0.3f);
        public Vector3 bodyEuler = new Vector3(6f, 0f, 0f);
        public Vector3 bodyNozzle = new Vector3(-0.12f, 1.14f, 0.44f);

        [Header("Weight in the hands")]
        [Tooltip("Spring of a full bottle and of an empty one, Hz (the heavy one answers later).")]
        public Vector2 springHz = new Vector2(1.7f, 3f);
        [Range(0.2f, 1.5f)] public float springDamping = 0.55f;
        [Tooltip("How far the bottle trails behind a turning view, metres per (degree per second).")]
        [Min(0f)] public float swayPerDegree = 0.00035f;
        [Min(0f)] public float swayMax = 0.07f;
        [Tooltip("Swing while walking, metres (a run swings about twice as much).")]
        [Min(0f)] public float walkBob = 0.011f;
        [Tooltip("The kick when the foam starts, metres per second toward the player.")]
        [Min(0f)] public float recoilKick = 0.42f;
        [Tooltip("Pushed back this far while spraying, metres.")]
        [Min(0f)] public float recoilHold = 0.018f;
        [Tooltip("Shiver while spraying, metres.")]
        [Min(0f)] public float shiver = 0.0022f;
        [Tooltip("Camera kick at the first blast, degrees per second.")]
        public float viewKick = -9f;

        [Header("Moves between places")]
        [Min(0.05f)] public float takeSeconds = 0.35f;
        [Min(0.05f)] public float putBackSeconds = 0.32f;
        [Min(0.05f)] public float dropSeconds = 0.26f;
        [Tooltip("How high the bottle arcs on the way, metres.")]
        public float moveArc = 0.08f;
        [Tooltip("The lever goes down this far when squeezed, degrees.")]
        public float leverDegrees = 15f;

        [Header("Foam jet")]
        public Material sprayMaterial;
        [Tooltip("Off-white and below the cabin's bloom threshold (0.95): foam must not glow.")]
        public Color foamColor = new Color(0.93f, 0.92f, 0.86f, 1f);
        [Min(1f)] public float jetSpeed = 9.5f;
        [Tooltip("Air drag on the foam, 1/s: range = speed / drag.")]
        [Min(0.1f)] public float jetDrag = 2.1f;
        [Tooltip("Half angle of the jet, degrees.")]
        [Range(0.5f, 20f)] public float jetAngle = 5.5f;
        [Min(0f)] public float jetRate = 150f;
        [Min(0f)] public float dropletRate = 26f;
        [Min(0f)] public float mistRate = 12f;

        [Header("Foam that sticks")]
        public Material blobMaterial;
        [Range(8, 500)] public int blobMax = 420;
        [Tooltip("Foam landings per second from one full jet.")]
        [Min(0f)] public float blobRate = 64f;
        [Tooltip("Radius of a fresh blob, metres.")]
        public Vector2 blobRadius = new Vector2(0.016f, 0.042f);
        [Tooltip("One lump grows up to this radius, metres; after that the pile gets thicker.")]
        [Min(0.02f)] public float blobRadiusMax = 0.05f;
        public Vector2 blobSeconds = new Vector2(10f, 12f);
        [Tooltip("Foam on a wall slides down this fast at first, metres per second.")]
        [Min(0f)] public float blobSag = 0.018f;

        [Header("Hose and lamp")]
        public Material hoseMaterial;
        [Min(0.002f)] public float hoseRadius = 0.0115f;
        public Material lampMaterial;
        public Color lampFilling = new Color(1f, 0.55f, 0.1f);
        public Color lampFull = new Color(0.25f, 1f, 0.35f);
        [Min(0f)] public float lampEmission = 2.2f;

        [Header("Sound")]
        [Tooltip("A drop of water, for the foam that drips off the nozzle.")]
        public AudioClip drip;
        [Min(0.1f)] public float audioMinDistance = 1.2f;
        [Min(1f)] public float audioMaxDistance = 16f;
        [Range(0f, 1f)] public float hissVolume = 0.5f;
        [Range(0f, 1f)] public float wetVolume = 0.42f;
        [Range(0f, 1f)] public float splatVolume = 0.3f;
        [Range(0f, 1f)] public float handlingVolume = 0.7f;
        [Range(0f, 1f)] public float fillVolume = 0.09f;
    }
}
