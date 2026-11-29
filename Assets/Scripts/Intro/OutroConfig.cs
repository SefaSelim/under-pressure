using TMPro;
using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Tuning and asset links for the victory finale "Güvenli sular" (MAIN_GDD › Zafer finali): four shots after the
    /// boat breaks the surface, then the black PROJECT SILENT card that stays up. Built by
    /// <c>Under Pressure/Setup/Outro</c>; every value can be changed in the asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Outro Config", fileName = "OutroConfig")]
    public sealed class OutroConfig : ScriptableObject
    {
        [Header("Play")]
        [Tooltip("Off: surfacing ends the run with no finale (the game keeps running).")]
        public bool playOutro = true;
        [Tooltip("Seconds Tab must be held to jump to the end card.")]
        public float skipHoldSeconds = 1.2f;
        public string skipHintText = "TAB BASILI TUT  -  GEÇ";
        public float skipFade = 0.45f;
        [Tooltip("Editor only, for tuning: start at this shot (0 water line, 1 strap, 2 two comrades, 3 open sea, 4 card).")]
        [Range(0, 4)] public int editorStartShot;

        [Header("Shot lengths (s) — PDF: 5 / 5 / 8 / 6 / card 2")]
        public float waterlineSeconds = 5f;
        public float strapSeconds = 5f;
        public float comradesSeconds = 8f;
        public float openSeaSeconds = 6f;
        [Tooltip("The card's own timing (wave tail until 1.5 s, silent after). The card then stays on screen.")]
        public float cardSeconds = 2f;

        [Header("Look")]
        public Material seaMaterial;
        public Material skyMaterial;
        public Material dropletMaterial;
        public Material strapMaterial;
        public Material buckleMaterial;
        [Tooltip("Shot 1 is seen through this: sea water on the lens (UnderPressure/Outro_LensWater).")]
        public Material lensMaterial;
        public Color fogColor = new Color(0.50f, 0.53f, 0.55f);
        [Tooltip("The horizon colour the sea reflects at grazing angles (darker than the sky, or the near sea reads as white).")]
        public Color seaReflectHorizon = new Color(0.34f, 0.37f, 0.39f);
        public float fogStart = 60f;
        public float fogEnd = 520f;
        public Color ambientSky = new Color(0.42f, 0.45f, 0.49f);
        public Color ambientEquator = new Color(0.38f, 0.38f, 0.38f);
        public Color ambientGround = new Color(0.12f, 0.14f, 0.14f);
        public Color sunColor = new Color(0.92f, 0.80f, 0.68f);
        public float sunIntensity = 0.9f;
        [Tooltip("Direction toward the low dawn sun (world). Shots 1 and 4 look along -X, so +Z is screen right.")]
        public Vector3 sunDirection = new Vector3(-1f, 0.1f, 0.85f);
        [Tooltip("Sea level (world y) once the boat has risen: the hull just awash, the sail clear.")]
        public float seaLevel = 3.45f;
        [Tooltip("Sea level at the first frame: the first wave covers half the sail.")]
        public float breachSeaLevel = 4.75f;
        [Tooltip("Boat speed in shot 4 (m/s): the sea and the camera slide past the fixed hull.")]
        public float cruiseSpeed = 1.0f;

        [Header("Cabin shot")]
        public GameObject agentModel;
        public RuntimeAnimatorController agentController;
        public float agentScale = 0.9906598f;
        [Tooltip("The helmsman, far ahead at the wheel (world floor point, yaw).")]
        public Vector3 helmSpot = new Vector3(0f, 0f, 3.35f);
        public float helmYaw = 0f;
        [Tooltip("The sonar man, near and on the left, at the American sonar.")]
        public Vector3 sonarSpot = new Vector3(-0.72f, 0f, 1.0f);
        public float sonarYaw = -90f;

        [Header("Screens")]
        public TMP_FontAsset titleFont;
        public TMP_FontAsset screenFont;
        public TMP_FontAsset subtitleFont;
        public Color titleColor = new Color(0.86f, 0.88f, 0.9f, 1f);
        public Color hintColor = new Color(0.32f, 0.58f, 0.36f, 1f);
        public Color hintFill = new Color(0.62f, 0.93f, 0.62f, 1f);
        public string gameTitle = "PROJECT SILENT";
        public Color subtitleColor = new Color(0.95f, 0.93f, 0.86f, 1f);
        public float subtitleSize = 38f;

        [Header("Sound")]
        [Range(0f, 1f)] public float volume = 0.8f;

        [Header("Radio (the opening's Soviet handler, Russian, Turkish subtitles)")]
        public IntroConfig.VoiceLine[] voiceLines = new IntroConfig.VoiceLine[0];
        [Range(0f, 1f)] public float voiceVolume = 1f;
        public bool subtitles = true;
        [Tooltip("How long each line's subtitle stays while its recording is missing (s), by line index (PDF: 1.8, 2.5).")]
        public float[] missingClipSeconds = { 1.8f, 2.5f };
        [Tooltip("Radio squelch opens this long before the first line and closes this long after the last (s).")]
        public float squelchLead = 0.25f;
    }
}
