using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// How the helm of the new boat feels and sounds (MAIN_GDD › Sürüş): heavy, worn steel. Presentation only: nothing
    /// here changes how the boat turns, dives or speeds up. Asset: Assets/Settings/Gameplay/HelmFeelConfig.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Helm Feel Config", fileName = "HelmFeelConfig")]
    public sealed class HelmFeelConfig : ScriptableObject
    {
        [Header("Weight (x = follow speed in Hz, y = damping, z = first response)")]
        [Tooltip("The wheel: lower x = heavier, y under 1 = swings past and back, z over 0 = answers the hand at once.")]
        public Vector3 wheelSpring = new Vector3(3.6f, 0.85f, 0.45f);
        public Vector3 speedLeverSpring = new Vector3(8f, 0.5f, 0.3f);
        public Vector3 noseLeverSpring = new Vector3(5f, 0.8f, 0.4f);

        [Header("Speed lever notches")]
        [Tooltip("How hard the lever clings to a notch before it jumps to the next (1 = not at all).")]
        [Range(1f, 5f)] public float notchStrength = 2.4f;
        [Tooltip("Extra kick when it falls into a notch, notches per second.")]
        public float notchKick = 2.5f;

        [Header("End stops")]
        [Tooltip("How far the wheel springs back off its stop, degrees per second at the hardest hit.")]
        public float wheelRebound = 120f;
        [Tooltip("Wheel speed that counts as the hardest hit, degrees per second.")]
        public float wheelHardSpeed = 320f;
        [Tooltip("Camera shake of the hardest wheel stop, for the player who holds it (0–1; the menu's camera shake scales it).")]
        [Range(0f, 1f)] public float stopTrauma = 0.22f;

        [Header("Wheel gear")]
        [Tooltip("A gear tooth ticks every this many degrees.")]
        public float gearStep = 11.25f;
        [Tooltip("Wheel speed at which the gear is at its loudest, degrees per second.")]
        public float gearLoudSpeed = 160f;

        [Header("Sounds")]
        public AudioClip gearTick;
        public AudioClip gearTurn;
        public AudioClip endStop;
        [Range(0f, 1f)] public float gearTickVolume = 0.35f;
        [Range(0f, 1f)] public float gearTurnVolume = 0.3f;
        [Range(0f, 1f)] public float endStopVolume = 0.7f;
        [Range(0f, 1f)] public float notchVolume = 0.6f;
        [Range(0f, 1f)] public float leverSlideVolume = 0.16f;
        [Tooltip("Full volume up to x metres from the control, quietest beyond y.")]
        public Vector2 controlRange = new Vector2(0.9f, 11f);

        [Header("Engine hum (through the hull)")]
        [Range(0f, 1f)] public float engineVolume = 0.2f;
        [Tooltip("Pitch at the slowest notch and at full speed.")]
        public Vector2 enginePitch = new Vector2(0.72f, 1.28f);
        [Tooltip("Seconds the hum takes to follow the lever: the engine answers before the boat does.")]
        public float engineFollow = 1.1f;
        [Tooltip("Name of the room the hum comes from (under the submarine).")]
        public string engineRoom = "PF_SubV2_Room06_Motor_Aku";
        [Tooltip("Full volume up to x metres from the engine room's middle, quietest at y; the whole boat hears it.")]
        public Vector2 engineRange = new Vector2(6f, 70f);
    }
}
