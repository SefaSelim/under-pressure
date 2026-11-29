using TMPro;
using UnderPressure.Torpedo.Logic;
using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// Every tunable value of the counter-torpedo station (MAIN_GDD › Karşı torpido): the battle rules, the joystick,
    /// the sonar scope and the helm torpedo screen. Asset: <c>Assets/Settings/Gameplay/TorpedoConfig.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Torpedo Config", fileName = "TorpedoConfig")]
    public sealed class TorpedoConfig : ScriptableObject
    {
        [Header("Battle (starting numbers, tune by playing)")]
        public TorpedoSettings battle = new TorpedoSettings();
        [Tooltip("Seconds from the sinking to the restart for both players (like the oxygen burst).")]
        [Min(1f)] public float restartSeconds = 6f;
        [Tooltip("Seconds between contact updates sent to the clients (they extrapolate in between).")]
        [Min(0.02f)] public float contactSendInterval = 0.1f;

        [Header("Joystick")]
        [Tooltip("Farthest distance from the eye the joystick can be grabbed, metres.")]
        [Min(0.3f)] public float reachMeters = 1.6f;
        [Tooltip("The server ignores players farther than this from the joystick along the floor, metres.")]
        [Min(0.5f)] public float serverRangeMeters = 2.6f;
        [Tooltip("Mouse pixels for a full tilt from the centre (old mouse-delta control, no longer used).")]
        [Min(10f)] public float pixelsForFullTilt = 260f;
        [Tooltip("How far the crosshair point must move on the stick's base plane for a full tilt, metres (the view " +
                 "turns freely while the stick is held, like the helm wheel).")]
        [Min(0.01f)] public float metersForFullTilt = 0.12f;
        [Tooltip("Largest tilt of the stick, degrees.")]
        [Range(0f, 35f)] public float stickMaxAngle = 20f;
        [Tooltip("How fast the stick follows the hand or springs back, 1/s.")]
        [Min(1f)] public float stickFollowRate = 22f;
        [Tooltip("How far the button goes in, metres.")]
        [Range(0f, 0.01f)] public float buttonTravel = 0.0025f;
        [Tooltip("Seconds between stick updates sent to the server while held.")]
        [Min(0.01f)] public float stickSendInterval = 0.033f;

        [Header("Sonar scope (Listening_Contact_CRT)")]
        public Shader scopeShader;
        [Tooltip("Font of the scope's labels (VT323, like the station's other screens).")]
        public TMP_FontAsset scopeFont;
        [Tooltip("Seconds for one turn of the sweep.")]
        [Min(0.5f)] public float sweepSeconds = 2.4f;
        [Tooltip("Seconds a contact keeps glowing after the sweep passed it.")]
        [Min(0.1f)] public float afterglowSeconds = 2.2f;
        public Color phosphor = new Color(0.36f, 1f, 0.45f);
        public Color phosphorDim = new Color(0.04f, 0.16f, 0.07f);
        public Color backColor = new Color(0.006f, 0.03f, 0.012f);
        public Color warnColor = new Color(1f, 0.32f, 0.2f);
        [Tooltip("How far in front of the CRT glass the scope picture sits, metres.")]
        [Range(0f, 0.02f)] public float scopeLift = 0.003f;
        [Min(0f)] public float scopeBrightness = 2.2f;

        [Header("Helm torpedo screen (Screen_Torpedo)")]
        public Texture2D screenReady;
        public Texture2D screenLoading;
        public Texture2D screenEmpty;
        [Tooltip("LOADING pictures from 0 % to 100 % (in order): after a shot the screen shows the one for the tube's load, " +
                 "so the bar and the torpedo fill from empty (user, 2026-11-29). Empty: the single Loading picture.")]
        public Texture2D[] screenLoadingFrames = new Texture2D[0];
        [Min(0f)] public float screenEmission = 1.6f;

        [Header("Sound")]
        [Min(0.1f)] public float audioMinDistance = 1.5f;
        [Min(1f)] public float audioMaxDistance = 18f;

        [Header("Sinking")]
        public Font endFont;
    }
}
