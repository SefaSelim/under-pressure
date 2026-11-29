using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Tuning for the defeat ending "Sessizlik" (MAIN_GDD › Kötü son): five shots after the oxygen cylinders burst or the
    /// boat is torpedoed, then the black PROJECT SILENT card, which stays. Fonts, stand-ins, cinema bars and the card come
    /// from the victory's <see cref="OutroConfig"/>. Built by <c>Under Pressure/Setup/Outro</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Defeat Config", fileName = "DefeatConfig")]
    public sealed class DefeatConfig : ScriptableObject
    {
        [Header("Play")]
        [Tooltip("Off: a loss shows the old red end screen and restarts the game.")]
        public bool playDefeat = true;
        [Tooltip("Seconds of the game's own blast / hit (flash, sound, shake) before the film cuts in.")]
        public float handover = 1f;
        [Tooltip("Editor only, for tuning: start at this shot (0 last moment, 1 sinking, 2 contact lost, 3 no answer, 4 card).")]
        [Range(0, 4)] public int editorStartShot;

        [Header("Shot lengths (s)")]
        public float lastMomentSeconds = 5f;
        public float sinkingSeconds = 7f;
        public float contactLostSeconds = 7f;
        public float noAnswerSeconds = 7.5f;
        public float cardSeconds = 2f;

        [Header("Look")]
        public Material sprayMaterial;
        public Color alarmColor = new Color(1f, 0.12f, 0.06f);
        public float alarmIntensity = 6f;
        [Tooltip("How fast the boat sinks past the camera in shot 2 (m/s).")]
        public float sinkSpeed = 0.9f;
        public Color phosphor = new Color(0.62f, 0.93f, 0.62f, 1f);
        public Color phosphorDim = new Color(0.32f, 0.58f, 0.36f, 1f);
        public Color screenBackground = new Color(0.03f, 0.08f, 0.04f, 1f);

        [Header("Sound (PS1 pack)")]
        [Range(0f, 1f)] public float volume = 0.8f;
        public AudioClip groanLow, groanSwell, steelStrain, rivetPop, distantBoom, metalScreech, steamHiss;

        [Header("Radio (the opening's handler, no answer)")]
        public IntroConfig.VoiceLine[] voiceLines = new IntroConfig.VoiceLine[0];
        [Tooltip("How long each subtitle stays while its recording is missing (s), by line index.")]
        public float[] missingClipSeconds = { 1.6f, 2.1f, 1.8f };
        [Range(0f, 1f)] public float voiceVolume = 1f;
    }
}
