using System;
using System.Collections.Generic;

namespace UnderPressure.Radio.Logic
{
    /// <summary>
    /// The code words the American system sends. MAIN_GDD › Radyo ve sonar: the first word is always the first in the
    /// list (DAL; it was SOLARK before the words became three letters); after each system change a random word from the rest of the list, never the same twice in a row.
    /// </summary>
    public sealed class WordRotation
    {
        readonly List<string> words = new List<string>();
        readonly Random rng;

        public string Current { get; private set; }

        public WordRotation(IEnumerable<string> list, Random rng)
        {
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            if (list != null)
            {
                foreach (string w in list)
                {
                    string u = (w ?? "").Trim().ToUpperInvariant();
                    if (MorseCode.IsEncodable(u))
                        words.Add(u);
                }
            }
            if (words.Count == 0)
                throw new ArgumentException("The word list needs at least one A–Z word.", nameof(list));
            Current = words[0];
        }

        public IReadOnlyList<string> Words => words;

        /// <summary>Picks the next word from the list after the first, not the current one.</summary>
        public string Next()
        {
            var pool = new List<string>();
            for (int i = 1; i < words.Count; i++)
                if (words[i] != Current)
                    pool.Add(words[i]);
            if (pool.Count == 0)
            {
                // Only one other word (or none): fall back to anything that differs, else keep the current one.
                foreach (string w in words)
                    if (w != Current)
                        pool.Add(w);
            }
            if (pool.Count > 0)
                Current = pool[rng.Next(pool.Count)];
            return Current;
        }
    }
}
