using TMPro;
using UnityEngine;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// Tuning and lines for the start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi): the radio voice teaches each
    /// puzzle once, in order, in a darkened cabin with a spotlight on the puzzle; hints escalate after a delay or a
    /// wrong action; at the end the signal is jammed and the lights come back. Built by Under Pressure/Setup/Tutorial
    /// (lines from Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md).
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Tutorial Config", fileName = "TutorialConfig")]
    public sealed class TutorialConfig : ScriptableObject
    {
        /// <summary>RadioTuning: knobs and direction until the Morse signal comes; SonarCode: decode it with the chalk
        /// chart and type the word on the sonar keyboard.</summary>
        public enum Puzzle { SonarCode = 0, HelmWires = 1, FuseBox = 2, Oxygen = 3, RadioTuning = 4, Torpedo = 5, Helm = 6, ExitValves = 7, Invite = 8 }

        [System.Serializable]
        public sealed class Spot
        {
            [Tooltip("Scene object the light points at.")]
            public string target;
            [Tooltip("Offset from the target's position to the point the light aims at, metres.")]
            public Vector3 aimOffset;
            [Tooltip("Where the light hangs, from the aim point, metres (clear of the console and walls).")]
            public Vector3 lampOffset = new Vector3(0f, 1.5f, 0f);
            [Tooltip("This light's cone, degrees; 0 = the shared spotAngle (a big target such as the Morse chart gets a wider one).")]
            public float angle;
        }

        [System.Serializable]
        public sealed class Line
        {
            public string id;
            public AudioClip clip;
            [TextArea] public string subtitle;
            [Tooltip("Seconds from the start of the voice at which each subtitle page after the first appears (one per " +
                     "page break), found from the pauses in the recording by the setup menu. Empty: pages are timed by length.")]
            public float[] pageTimes = new float[0];
        }

        /// <summary>Subtitle page size, characters (about two lines).</summary>
        public const int SubtitlePageChars = 120;

        /// <summary>Marks where the next recorded part of a line begins in its subtitle text ("//").</summary>
        public const string PartMark = "//";

        /// <summary>The subtitle's recorded parts (split at <see cref="PartMark"/>), trimmed.</summary>
        public static string[] SplitParts(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new[] { string.Empty };
            string[] parts = text.Split(new[] { PartMark }, System.StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++)
                parts[i] = System.Text.RegularExpressions.Regex.Replace(parts[i].Trim(), @"\s+", " ");
            return parts;
        }

        /// <summary>Splits a subtitle into pages of about <paramref name="max"/> characters, at sentence ends where it can;
        /// a page never spans two recorded parts.</summary>
        public static System.Collections.Generic.List<string> SplitPages(string text, int max = SubtitlePageChars) =>
            SplitPages(text, out _, max);

        /// <summary>As <see cref="SplitPages(string,int)"/>; <paramref name="partOf"/> tells which part each page is from.</summary>
        public static System.Collections.Generic.List<string> SplitPages(string text, out System.Collections.Generic.List<int> partOf,
                                                                         int max = SubtitlePageChars)
        {
            var result = new System.Collections.Generic.List<string>();
            partOf = new System.Collections.Generic.List<int>();
            string[] parts = SplitParts(text);
            for (int p = 0; p < parts.Length; p++)
            {
                string[] sentences = System.Text.RegularExpressions.Regex.Split(parts[p], @"(?<=[.!?…])\s+");
                string cur = "";
                foreach (string sen in sentences)
                {
                    if (sen.Length == 0) continue;
                    if (cur.Length > 0 && cur.Length + 1 + sen.Length > max)
                    {
                        result.Add(cur);
                        partOf.Add(p);
                        cur = sen;
                    }
                    else
                        cur = cur.Length > 0 ? cur + " " + sen : sen;
                }
                if (cur.Length > 0) { result.Add(cur); partOf.Add(p); }
            }
            if (result.Count == 0) { result.Add(string.Empty); partOf.Add(0); }
            return result;
        }

        [System.Serializable]
        public sealed class Step
        {
            public Puzzle puzzle;
            [Tooltip("Spotlights on while this lesson runs (the rest of the cabin stays dark).")]
            public Spot[] spots = new Spot[0];
            [Tooltip("Objects the crew must use in this lesson; they get a softly blinking white outline. Scene object " +
                     "names, '*' matches any text (Keyboard_Key_*_Pivot).")]
            public string[] outlines = new string[0];
            [Tooltip("Ids of the opening line and its hints (each harsher and more explicit; 0–3 of them: a lesson with " +
                     "no hints only informs and moves on, user 2026-11-29).")]
            public string intro;
            public string[] hints = new string[3];
        }

        [Header("Play")]
        [Tooltip("Off: no tutorial; the game starts with the lights on and the events on their timers.")]
        public bool playTutorial = true;
        [Tooltip("Players the crew needs: the tutorial starts with the first one, but does not go past the invite lesson " +
                 "(the first) and cannot be skipped until this many are aboard (user, 2026-11-29; the game is for two).")]
        public int playersToStart = 2;
        [Tooltip("Pause after the first player is in the cabin, seconds.")]
        public float startDelay = 3f;

        [Header("Flow")]
        [Tooltip("Seconds without solving (after a line ends) before the next hint.")]
        public float hintDelay = 20f;
        [Tooltip("Pause after a puzzle is solved before the next one, seconds.")]
        public float stepGap = 2.5f;
        [Tooltip("Oxygen pressure set when the oxygen lesson starts (it can be vented from 50 %), percent.")]
        public float oxygenStartPressure = 62f;
        [Tooltip("Until the oxygen lesson the pressure is held at or below this; during it, at or below oxygenCap.")]
        public float oxygenHoldPressure = 25f;
        public float oxygenCap = 85f;
        [Tooltip("Helm lesson: turning the wheel this far either way ends it, degrees (the boat stays still).")]
        public float helmLessonWheel = 45f;

        public Step[] steps = new Step[0];
        public string openingLine = "TUT_00";
        public string endingLine = "TUT_99";
        public Line[] lines = new Line[0];

        [Header("Look")]
        [Tooltip("Scene object of the radio on the table (carries TutorialRadio); the voice comes from it.")]
        public string radioName = "TwoWayRadio";
        [Tooltip("Scene lights that stay on in a power cut but are turned off while the tutorial runs (back on at the end), " +
                 "each kept on during its own lesson. The helm status light goes dark with the wire cabinet's lamp.")]
        public DarkLight[] darkLights =
        {
            new DarkLight { name = "Wire_Cabinet_Light", litIn = Puzzle.HelmWires },
            new DarkLight { name = "Fuse_Box_Light", litIn = Puzzle.FuseBox },
            new DarkLight { name = "Fuse_Door_Light", litIn = Puzzle.FuseBox },
        };

        [System.Serializable]
        public sealed class DarkLight
        {
            public string name;
            [Tooltip("The lesson during which this light stays on.")]
            public Puzzle litIn;
        }
        [Header("Outlines (what to use now)")]
        public Color outlineColor = Color.white;
        [Tooltip("Outline width, pixels.")]
        [Range(0f, 10f)] public float outlineWidth = 6f;
        [Tooltip("One blink (bright, dim, bright), seconds.")]
        public float blinkPeriod = 1.2f;
        [Tooltip("Outline opacity at the dim point of the blink.")]
        [Range(0f, 1f)] public float blinkMin = 0.2f;

        [Header("Skip")]
        [Tooltip("Seconds the skip key (Tab) must be held to skip the tutorial for everyone.")]
        public float skipHoldSeconds = 2f;
        public string skipHint = "SPACE BASILI TUT  ·  EĞİTİMİ ATLA";
        [Tooltip("Shown in red instead of the skip hint when someone tries to skip before the second player is aboard.")]
        public string waitingForCrewText = "İKİNCİ OYUNCU BEKLENİYOR";
        public Color waitingForCrewColor = new Color(0.92f, 0.22f, 0.18f, 1f);

        public Color spotColor = new Color(1f, 0.92f, 0.78f);
        public float spotIntensity = 7f;
        public float spotAngle = 42f;
        public float spotRange = 6f;

        [Header("Radio sound")]
        public AudioClip clickClip;
        public AudioClip staticClip;
        public AudioClip cutoffClip;
        [Range(0f, 1f)] public float voiceVolume = 1f;
        [Range(0f, 1f)] public float staticVolume = 0.12f;

        [Header("Subtitles")]
        public bool subtitles = true;
        public TMP_FontAsset subtitleFont;
        public Color subtitleColor = new Color(0.95f, 0.93f, 0.86f, 1f);
        public float subtitleSize = 34f;

        public int LineIndex(string id)
        {
            for (int i = 0; i < lines.Length; i++)
                if (lines[i] != null && lines[i].id == id)
                    return i;
            return -1;
        }

        public float LineLength(int index) =>
            index >= 0 && index < lines.Length && lines[index] != null && lines[index].clip != null ? lines[index].clip.length : 3f;
    }
}
