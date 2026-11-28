using System;
using System.Collections.Generic;

namespace UnderPressure.Radio.Logic
{
    /// <summary>Morse timing in units. MAIN_GDD › Radyo ve sonar: letters are clearly apart.</summary>
    [Serializable]
    public struct MorseTiming
    {
        public int dotUnits;
        public int dashUnits;
        public int symbolGapUnits;
        public int letterGapUnits;
        public int wordGapUnits;

        /// <summary>Standard 1/3/1 marks; letter gap 4 (standard is 3, a bit longer reads easier); 10 after the word.</summary>
        public static MorseTiming Default => new MorseTiming
        {
            dotUnits = 1, dashUnits = 3, symbolGapUnits = 1, letterGapUnits = 4, wordGapUnits = 10,
        };

        public MorseTiming Sanitized()
        {
            MorseTiming t = this;
            t.dotUnits = Math.Max(1, t.dotUnits);
            t.dashUnits = Math.Max(t.dotUnits + 1, t.dashUnits);
            t.symbolGapUnits = Math.Max(1, t.symbolGapUnits);
            t.letterGapUnits = Math.Max(t.symbolGapUnits + 1, t.letterGapUnits);
            t.wordGapUnits = Math.Max(t.letterGapUnits + 1, t.wordGapUnits);
            return t;
        }
    }

    /// <summary>One sounding mark (dot or dash) on the loop.</summary>
    public readonly struct MorseMark
    {
        public readonly int StartUnit;
        public readonly int LengthUnits;
        public readonly bool IsDash;
        public readonly int LetterIndex;

        public MorseMark(int startUnit, int lengthUnits, bool isDash, int letterIndex)
        {
            StartUnit = startUnit;
            LengthUnits = lengthUnits;
            IsDash = isDash;
            LetterIndex = letterIndex;
        }

        public int EndUnit => StartUnit + LengthUnits;
    }

    /// <summary>A word as a looping row of marks. The loop is the word followed by the word gap.</summary>
    public sealed class MorseTimeline
    {
        public string Word { get; }
        public IReadOnlyList<MorseMark> Marks { get; }

        /// <summary>Units in one loop (the word plus the trailing word gap).</summary>
        public int LoopUnits { get; }

        /// <summary>Start unit of each letter (for drawing letter gaps or separators).</summary>
        public IReadOnlyList<int> LetterStarts { get; }

        internal MorseTimeline(string word, List<MorseMark> marks, List<int> letterStarts, int loopUnits)
        {
            Word = word;
            Marks = marks;
            LetterStarts = letterStarts;
            LoopUnits = loopUnits;
        }

        /// <summary>Index of the mark sounding at this loop position (units, wrapped), or -1 in a gap.</summary>
        public int MarkAt(double unit)
        {
            if (LoopUnits <= 0)
                return -1;
            double u = unit % LoopUnits;
            if (u < 0)
                u += LoopUnits;
            for (int i = 0; i < Marks.Count; i++)
            {
                MorseMark m = Marks[i];
                if (u >= m.StartUnit && u < m.EndUnit)
                    return i;
                if (u < m.StartUnit)
                    break;
            }
            return -1;
        }

        public bool IsOnAt(double unit) => MarkAt(unit) >= 0;
    }

    /// <summary>International Morse for A–Z. MAIN_GDD › Radyo ve sonar.</summary>
    public static class MorseCode
    {
        static readonly string[] Table =
        {
            ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--",
            "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
        };

        /// <summary>Dots and dashes for A–Z (upper or lower case); null for anything else.</summary>
        public static string Pattern(char c)
        {
            c = char.ToUpperInvariant(c);
            if (c < 'A' || c > 'Z')
                return null;
            return Table[c - 'A'];
        }

        public static bool IsEncodable(string word)
        {
            if (string.IsNullOrEmpty(word))
                return false;
            foreach (char c in word)
                if (Pattern(c) == null)
                    return false;
            return true;
        }

        /// <summary>Builds one loop: marks, symbol gaps inside a letter, letter gaps between, the word gap at the end.</summary>
        public static MorseTimeline BuildTimeline(string word, MorseTiming timing)
        {
            if (!IsEncodable(word))
                throw new ArgumentException($"Only A–Z can be sent in Morse: '{word}'", nameof(word));
            MorseTiming t = timing.Sanitized();
            word = word.ToUpperInvariant();

            var marks = new List<MorseMark>();
            var letterStarts = new List<int>();
            int unit = 0;
            for (int li = 0; li < word.Length; li++)
            {
                if (li > 0)
                    unit += t.letterGapUnits;
                letterStarts.Add(unit);
                string p = Pattern(word[li]);
                for (int si = 0; si < p.Length; si++)
                {
                    if (si > 0)
                        unit += t.symbolGapUnits;
                    bool dash = p[si] == '-';
                    int len = dash ? t.dashUnits : t.dotUnits;
                    marks.Add(new MorseMark(unit, len, dash, li));
                    unit += len;
                }
            }
            unit += t.wordGapUnits;
            return new MorseTimeline(word, marks, letterStarts, unit);
        }
    }
}
