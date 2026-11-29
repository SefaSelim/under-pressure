using UnderPressure.Radio.Logic;
using UnityEngine;

namespace UnderPressure.Radio
{
    /// <summary>
    /// Every tunable value of the radio and sonar module (MAIN_GDD › Radyo ve sonar). Nothing gameplay-related is
    /// hard-coded in the station, the presenter or the audio.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Radio Sonar Config", fileName = "RadioSonarConfig")]
    public sealed class RadioSonarConfig : ScriptableObject
    {
        [Header("Rules")]
        [Tooltip("Code words. The first is always the first system's word; later ones are picked at random from the rest.")]
        public string[] words = { "DAL", "YOL", "BOT", "SIS", "KUM", "BUZ" };   // three letters (user, 2026-11-29)

        [Tooltip("Seconds the sonar stays open before the American system changes. Counts only while the sonar is open.")]
        [Min(5f)] public float openSeconds = 240f;

        [Min(1)] public int maxCodeLength = 8;

        public RadioRanges ranges = RadioRanges.Default;

        [Header("Morse")]
        [Tooltip("Length of one Morse unit (a dot), seconds. 0.12 s is about 10 words per minute.")]
        [Range(0.05f, 0.4f)] public float morseUnitSeconds = 0.12f;

        [Tooltip("Units: dot, dash, gap inside a letter, gap between letters, gap after the word. The letter gap is " +
                 "three times the old 4 (user decision 2026-11-28: letters must be easy to tell apart).")]
        public MorseTiming morseTiming = new MorseTiming
        {
            dotUnits = 1, dashUnits = 3, symbolGapUnits = 1, letterGapUnits = 12, wordGapUnits = 24,
        };

        [Tooltip("Seconds between the signal locking and the first mark reaching the read line (the strip scrolls in).")]
        [Range(0f, 3f)] public float morseLeadInSeconds = 1.2f;

        [Header("Audio")]
        [Range(200f, 1500f)] public float toneHz = 700f;
        [Range(0f, 1f)] public float toneVolume = 0.35f;
        [Tooltip("Rise and fall of each beep, milliseconds (stops clicks).")]
        [Range(1f, 20f)] public float toneRampMs = 6f;
        [Range(0f, 1f)] public float staticVolumeLocked = 0.10f;
        [Range(0f, 1f)] public float staticVolumeSignal = 0.025f;
        [Range(0f, 1f)] public float staticVolumeUnlocked = 0.015f;
        [Range(0f, 1f)] public float uiSoundVolume = 0.5f;
        [Tooltip("Volume of the K/D/G/B direction buttons (a heavier, louder clack than the keys).")]
        [Range(0f, 1f)] public float dirButtonVolume = 0.95f;
        [Min(0.1f)] public float audioMinDistance = 1.2f;
        [Min(1f)] public float audioMaxDistance = 14f;

        [Header("Knobs")]
        [Tooltip("Degrees added to the rest rotation per step of the left knob (about local Y). The dial spans 270°.")]
        public float leftDegreesPerStep = -2.7f;
        [Tooltip("Value the left knob shows at its rest rotation (the middle of the dial).")]
        public int leftRestValue = 50;
        public float rightDegreesPerStep = -1.35f;
        public int rightRestValue = 100;
        [Tooltip("Knob turn smoothing time, seconds.")]
        [Range(0.005f, 0.3f)] public float knobSmoothTime = 0.05f;

        [Header("Interaction")]
        [Tooltip("How far the player can reach a control, metres from the camera.")]
        [Min(0.5f)] public float reachMeters = 2.0f;
        [Tooltip("The server accepts input only from players this close to the station, metres.")]
        [Min(1f)] public float serverRangeMeters = 4.5f;
        [Tooltip("Horizontal mouse movement per knob step while dragging, pixels.")]
        [Min(1f)] public float dragPixelsPerStep = 5f;
        [Min(1)] public int wheelStep = 1;
        [Min(1)] public int wheelStepWithShift = 10;
        [Tooltip("Seconds between knob updates sent to the server while turning.")]
        [Range(0.02f, 0.3f)] public float knobSendInterval = 0.06f;
        [Tooltip("Press depth of buttons and keys, metres.")]
        [Range(0.001f, 0.02f)] public float pressDepth = 0.006f;
        [Tooltip("Depth a latched direction button stays in, metres.")]
        [Range(0f, 0.01f)] public float latchedDepth = 0.003f;

        [Header("Screens")]
        [Tooltip("Text and mark colour: pale green ink on a dark green monochrome screen (user decision, 2026-11-28).")]
        public Color phosphor = new Color(0.62f, 0.93f, 0.62f, 1f);
        public Color phosphorDim = new Color(0.32f, 0.58f, 0.36f, 1f);
        [Tooltip("Strongest ink: the mark under the read line, flashes.")]
        public Color highlight = new Color(0.88f, 1f, 0.86f, 1f);
        public Color screenBackground = new Color(0.04f, 0.17f, 0.08f, 1f);
        public Color errorTint = new Color(1f, 0.42f, 0.32f, 1f);
        [Tooltip("Lock lamp glow (the lamp is a real light, not a screen).")]
        public Color lampColor = new Color(0.45f, 1f, 0.55f, 1f);
        [Tooltip("How far the text ink bleeds into the screen (0 = sharp).")]
        [Range(0f, 1f)] public float textBleed = 0.55f;
        [Tooltip("Morse units visible across the radio strip.")]
        [Range(16f, 160f)] public float stripVisibleUnits = 72f;
        [Tooltip("Read line position across the strip, 0 = left edge, 1 = right edge.")]
        [Range(0.05f, 0.5f)] public float readLine = 0.2f;
        [Tooltip("Seconds the sonar screen shows interference and 'SİSTEM DEĞİŞTİ' after a system change.")]
        [Min(0f)] public float rotationNoticeSeconds = 3f;

        public RadioModuleSettings ModuleSettings => new RadioModuleSettings
        {
            ranges = ranges,
            words = words,
            openSeconds = openSeconds,
            maxCodeLength = maxCodeLength,
        };
    }
}
