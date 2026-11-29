using UnityEngine;

namespace UnderPressure.Oxygen
{
    /// <summary>
    /// Every tunable value of the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu). The pressure rules
    /// themselves (fill curve, vent duration) are fed into <see cref="Logic.OxygenRules"/>.
    /// Asset: <c>Assets/Settings/Gameplay/OxygenConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Oxygen Config", fileName = "OxygenConfig")]
    public sealed class OxygenConfig : ScriptableObject
    {
        [Header("Pressure (GDD numbers)")]
        [Tooltip("Fill segments: pressure each segment ends at (%).")]
        public float[] segmentEnd = { 50f, 75f, 100f };
        [Tooltip("Fill rate of each segment (% per second): 0→50 in 40 s, 50→75 in 30 s, 75→100 in 40 s.")]
        public float[] segmentRate = { 1.25f, 50f / 60f, 0.625f };
        [Tooltip("A vent can start from this pressure.")]
        [Range(0f, 100f)] public float ventMinPressure = 50f;
        [Tooltip("Vent time at 100 %: 7 s × pressure / 100.")]
        [Min(0.5f)] public float ventFullSeconds = 7f;
        [Min(0.1f)] public float ventMinSeconds = 3f;

        [Header("Thresholds")]
        [Range(0f, 100f)] public float alarmYellow = 75f;
        [Range(0f, 100f)] public float alarmRed = 90f;

        [Header("Interaction")]
        [Min(0.3f)] public float reachMeters = 2.2f;
        [Tooltip("The server ignores pump input from players farther than this from the station.")]
        [Min(0.5f)] public float serverRangeMeters = 3.5f;
        [Tooltip("A lone press shows the 'second player needed' warning after this delay (a simultaneous press of the other " +
                 "player has time to arrive first).")]
        [Min(0f)] public float lonePressWarnDelay = 0.3f;

        [Header("Game over")]
        [Tooltip("Seconds from the explosion to the restart (the text stays on screen meanwhile).")]
        [Min(1f)] public float restartSeconds = 6f;
        public Font endFont;

        [Header("Look")]
        [Tooltip("Sweep of the gauge needle per percent (degrees, around local Y).")]
        public float needleDegreesPerPercent = -2.7f;
        [Tooltip("Pump travel at full press (local -Z), metres.")]
        [Min(0f)] public float pumpTravel = 0.16f;
        [Tooltip("Blend shape weight at 100 % (90 ≈ 15 % wider).")]
        [Min(0f)] public float swellMaxWeight = 90f;
        public Color barGreen = new Color(0.35f, 0.88f, 0.43f);
        public Color barYellow = new Color(1f, 0.76f, 0.15f);
        public Color barRed = new Color(1f, 0.22f, 0.15f);
        [Min(0f)] public float barEmission = 1.6f;
        public Color alarmYellowColor = new Color(1f, 0.66f, 0.06f);
        public Color alarmRedColor = new Color(1f, 0.08f, 0.04f);
        [Tooltip("Spin of the siren reflectors, degrees per second (yellow / red).")]
        public float spinYellow = 360f;
        public float spinRed = 720f;
        public Material steamMaterial;
        public Material sparkMaterial;

        [Header("Feel")]
        [Tooltip("Explosion camera kick for a player standing at the station (scaled down with distance).")]
        [Min(0f)] public float blastKickPitch = 90f;
        [Min(0f)] public float blastKickRoll = 70f;
        [Range(0f, 1f)] public float sirenVolume = 0.385f;   // user 2026-11-29: sirens 30 % quieter (was 0.55)
        [Range(0f, 1f)] public float hissVolume = 0.7f;
        [Range(0f, 1f)] public float creakVolume = 0.45f;
        [Range(0f, 1f)] public float blastVolume = 1f;
        [Min(0.5f)] public float audioMinDistance = 1.5f;
        [Min(2f)] public float audioMaxDistance = 22f;

        public Logic.OxygenRules ToRules() => new Logic.OxygenRules
        {
            SegmentEnd = (float[])segmentEnd.Clone(),
            SegmentRate = (float[])segmentRate.Clone(),
            Max = 100f,
            VentMinPressure = ventMinPressure,
            VentFullSeconds = ventFullSeconds,
            VentMinSeconds = ventMinSeconds,
        };
    }
}
