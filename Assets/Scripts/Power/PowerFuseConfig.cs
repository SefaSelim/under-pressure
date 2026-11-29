using UnityEngine;

namespace UnderPressure.Power
{
    /// <summary>
    /// Every tunable value of the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler).
    /// Asset: <c>Assets/Settings/Gameplay/PowerFuseConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Power Fuse Config", fileName = "PowerFuseConfig")]
    public sealed class PowerFuseConfig : ScriptableObject
    {
        [Header("Event timing (seconds)")]
        [Tooltip("Base time between power cuts; counted from game start, then from each power return.")]
        [Min(10f)] public float outageInterval = 240f;
        [Tooltip("Random ± spread around the interval.")]
        [Min(0f)] public float outageJitter = 30f;
        [Tooltip("After a wrong fuse, clicks are ignored for this long (the crackle).")]
        [Min(0f)] public float wrongLockoutSeconds = 0.65f;

        [Header("Interaction")]
        [Tooltip("Crosshair reach from the eye, metres.")]
        [Min(0.3f)] public float reachMeters = 2f;
        [Tooltip("The server ignores input from players farther than this from the panel.")]
        [Min(0.5f)] public float serverRangeMeters = 3.5f;

        [Header("Door")]
        public Vector3 doorOpenEuler = new Vector3(0f, 0f, -135f);
        [Min(1f)] public float doorStiffness = 70f;
        [Min(0f)] public float doorDamping = 11f;

        [Header("Lever")]
        public Vector3 leverDownEuler = new Vector3(-64f, 0f, 0f);
        [Min(1f)] public float leverStiffness = 900f;
        [Min(0f)] public float leverDamping = 26f;
        [Tooltip("A wrong lever stays down this long before it springs back up.")]
        [Min(0f)] public float wrongLeverHoldSeconds = 0.45f;

        [Header("Lamps")]
        [Tooltip("Lit lamp materials (emission on) in letter order Z S A F: green, blue, orange, purple.")]
        public Material[] lampMaterials = new Material[4];
        [Tooltip("Delay between lamps lighting one after another.")]
        [Min(0f)] public float lampStagger = 0.09f;
        [Tooltip("Pause after the outage begins before the first lamp lights.")]
        [Min(0f)] public float lampFirstDelay = 0.55f;

        [Header("Ship lights")]
        [Tooltip("Cabin lamps, diffusers and ambient with the power fully on, as a share of the scene's own values: a little " +
                 "dim even when every light is on (user, 2026-11-29: the lit cabin was too bright).")]
        [Range(0.3f, 1f)] public float fullLightLevel = 0.8f;
        [Tooltip("Ambient light kept during the outage (0 = black, 1 = unchanged).")]
        [Range(0f, 1f)] public float outageAmbient = 0.08f;
        [Tooltip("Sea light through the forward glass and the outside floodlights during the outage (0–1 of full).")]
        [Range(0f, 1f)] public float outageSeaLight = 0.4f;
        [Tooltip("Unlit scene texts (chalk chart, dial numbers) during the outage (0–1 of full).")]
        [Range(0f, 1f)] public float outageTextLevel = 0.3f;
        [Tooltip("How long the lights take to die when the power cuts.")]
        [Min(0.05f)] public float cutSeconds = 0.75f;
        [Tooltip("How long the lights take to catch when the power returns.")]
        [Min(0.05f)] public float restoreSeconds = 0.9f;
        [Tooltip("Wrong fuse: how long the power sputters before it drops again.")]
        [Min(0.05f)] public float sputterSeconds = 0.55f;
        [Tooltip("Wrong fuse: brightest the sputter reaches (0–1 of full).")]
        [Range(0f, 1f)] public float sputterPeak = 0.6f;

        [Header("Camera kick (local player who pulled the lever)")]
        [Min(0f)] public float kickPitchVelocity = 22f;
        [Min(0f)] public float kickWrongRollVelocity = 14f;

        [Header("Audio")]
        [Range(0f, 1f)] public float panelVolume = 0.8f;
        [Range(0f, 1f)] public float shipVolume = 0.75f;
        [Tooltip("Electrical hum heard in the cabin while the power is on.")]
        [Range(0f, 1f)] public float humVolume = 0.05f;
        [Min(0.1f)] public float audioMinDistance = 1.2f;
        [Min(1f)] public float audioMaxDistance = 14f;
    }
}
