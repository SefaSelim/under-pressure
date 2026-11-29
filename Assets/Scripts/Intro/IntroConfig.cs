using TMPro;
using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Tuning and asset links for the opening intro (MAIN_GDD › Açılış introsu). Built by
    /// <c>Under Pressure/Setup/Intro</c>; every value can be changed in the asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Intro Config", fileName = "IntroConfig")]
    public sealed class IntroConfig : ScriptableObject
    {
        [Header("Play")]
        [Tooltip("Off: the game starts straight in the cabin, as before.")]
        public bool playIntro = true;
        [Tooltip("Also play in the Editor's Play Mode (turn off while testing other things).")]
        public bool playInEditor = true;
        [Tooltip("Seconds of the fade to black after Space / Enter / Esc.")]
        public float skipFade = 0.45f;
        [Tooltip("Seconds Tab must be held to skip the intro (a bar fills at the top right).")]
        public float skipHoldSeconds = 1.2f;
        public string skipHintText = "SPACE BASILI TUT  ·  GEÇ";
        [Tooltip("Editor only, for tuning: start at this shot (0 medal, 1 dossier, 2 map, 3 dive, 4 cabin, 5 sonar, 6 title).")]
        [Range(0, 6)] public int editorStartShot;

        [Header("Shot lengths (s)")]
        public float medalSeconds = 8f;
        public float dossierSeconds = 8.5f;
        public float mapSeconds = 7.5f;
        public float diveSeconds = 8f;
        public float cabinSeconds = 7f;
        public float sonarSeconds = 6f;
        public float titleSeconds = 4f;

        [Header("Medal")]
        [Tooltip("Unit-radius, double-sided presentation model, facing the intro camera along -Z.")]
        public GameObject medalModel;
        public Material medalFront;
        public Material medalBack;
        [Tooltip("Coin radius (m) and thickness as a share of the radius.")]
        public float medalRadius = 1f;
        public float medalThickness = 0.08f;
        public Color keyLight = new Color(1f, 0.96f, 0.9f);
        public float keyIntensity = 1.6f;
        public Color rimLight = new Color(0.55f, 0.68f, 1f);
        public float rimIntensity = 2.5f;
        public string medalTitle = "PROJECT SILENT";

        [Header("Screens")]
        public Texture2D atlanticChart;
        public TMP_FontAsset screenFont;
        public TMP_FontAsset titleFont;
        public Color phosphor = new Color(0.62f, 0.93f, 0.62f, 1f);
        public Color phosphorDim = new Color(0.32f, 0.58f, 0.36f, 1f);
        public Color screenBackground = new Color(0.03f, 0.08f, 0.04f, 1f);
        public Color titleColor = new Color(0.86f, 0.88f, 0.9f, 1f);
        public string gameTitle = "PROJECT SILENT";

        [Header("Cabin shot")]
        [Tooltip("Full-body character for the two agents (seen from behind).")]
        public GameObject agentModel;
        public RuntimeAnimatorController agentController;
        [Tooltip("Same as the player prefab's Body scale (the Submariner model, 0.99).")]
        public float agentScale = 0.9906598f;
        [Tooltip("Where the agents stand (world, the cabin's floor) and the way they face (yaw, degrees): at the helm, at the sonar screens.")]
        public Vector3 helmSpot = new Vector3(0f, 0f, 3.35f);
        public float helmYaw = 0f;
        public Vector3 sonarSpot = new Vector3(-0.72f, 0f, 1.18f);
        public float sonarYaw = -90f;

        [Header("Sound")]
        [Range(0f, 1f)] public float volume = 0.8f;

        [Header("Voice-over (Russian, Turkish subtitles)")]
        [Tooltip("The Soviet handler's lines, each starting at a time inside a shot (Assets/Audio/Intro/Voice).")]
        public VoiceLine[] voiceLines = new VoiceLine[0];
        [Range(0f, 1f)] public float voiceVolume = 1f;
        [Tooltip("Show the Turkish subtitle while a line plays.")]
        public bool subtitles = true;
        [Tooltip("Subtitle font (needs the Turkish letters; PT Mono).")]
        public TMP_FontAsset subtitleFont;
        public Color subtitleColor = new Color(0.95f, 0.93f, 0.86f, 1f);
        public float subtitleSize = 38f;

        [System.Serializable]
        public sealed class VoiceLine
        {
            public string id;
            public AudioClip clip;
            [Tooltip("Shot the line belongs to: 0 medal, 1 dossier, 2 map, 3 dive, 4 cabin, 5 sonar, 6 title.")]
            [Range(0, 6)] public int shot;
            [Tooltip("Seconds into that shot when the line starts.")]
            public float offset;
            [Tooltip("Turkish subtitle; \n breaks the line.")]
            [TextArea] public string subtitle;
        }
    }
}
