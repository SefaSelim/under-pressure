using System;

namespace UnderPressure.Intro.Logic
{
    /// <summary>
    /// Pure timing of the opening intro (MAIN_GDD › Açılış introsu): a row of shots with lengths, the current shot and
    /// its local time, skipping, and a single "finished" moment. No Unity references, so it is unit tested.
    /// </summary>
    public sealed class IntroTimeline
    {
        readonly float[] lengths;
        readonly float[] starts;

        /// <summary>Seconds since the intro began.</summary>
        public float Time { get; private set; }
        /// <summary>Total length of all shots.</summary>
        public float Length { get; }
        /// <summary>True once the last shot ended or a skip fade ended. Stays true.</summary>
        public bool Finished { get; private set; }
        /// <summary>True from the moment a skip was asked for.</summary>
        public bool Skipping { get; private set; }
        /// <summary>Seconds the skip fade lasts.</summary>
        public float SkipFade { get; }
        float skipTime;

        /// <summary>Raised exactly once, when <see cref="Finished"/> becomes true.</summary>
        public event Action Ended;

        public IntroTimeline(float[] shotLengths, float skipFade = 0.4f)
        {
            if (shotLengths == null || shotLengths.Length == 0)
                throw new ArgumentException("at least one shot", nameof(shotLengths));
            lengths = new float[shotLengths.Length];
            starts = new float[shotLengths.Length];
            float t = 0f;
            for (int i = 0; i < shotLengths.Length; i++)
            {
                lengths[i] = Math.Max(0.05f, shotLengths[i]);
                starts[i] = t;
                t += lengths[i];
            }
            Length = t;
            SkipFade = Math.Max(0f, skipFade);
        }

        public int ShotCount => lengths.Length;

        /// <summary>Index of the shot playing now (the last one once finished).</summary>
        public int Shot
        {
            get
            {
                for (int i = lengths.Length - 1; i >= 0; i--)
                    if (Time >= starts[i])
                        return i;
                return 0;
            }
        }

        public float ShotStart(int shot) => starts[shot];
        public float ShotLength(int shot) => lengths[shot];

        /// <summary>Seconds into the current shot.</summary>
        public float ShotTime => Time - starts[Shot];

        /// <summary>0..1 through the current shot.</summary>
        public float ShotProgress => Clamp01(ShotTime / lengths[Shot]);

        /// <summary>0..1 of the skip fade to black (0 when not skipping).</summary>
        public float SkipProgress => !Skipping ? 0f : SkipFade <= 0f ? 1f : Clamp01(skipTime / SkipFade);

        /// <summary>Moves time on. Returns the shot index that started during this step, or -1.</summary>
        public int Advance(float dt)
        {
            if (Finished || dt <= 0f)
                return -1;
            if (Skipping)
            {
                skipTime += dt;
                if (skipTime >= SkipFade)
                    End();
                return -1;
            }
            int before = Shot;
            Time = Math.Min(Length, Time + dt);
            if (Time >= Length)
            {
                End();
                return -1;
            }
            int after = Shot;
            return after != before ? after : -1;
        }

        /// <summary>Asks to skip: a short fade, then finished. Ignored when already skipping or finished.</summary>
        public void Skip()
        {
            if (Finished || Skipping)
                return;
            Skipping = true;
            skipTime = 0f;
            if (SkipFade <= 0f)
                End();
        }

        /// <summary>Ends at once (a join brought the player in).</summary>
        public void ForceEnd() => End();

        void End()
        {
            if (Finished)
                return;
            Finished = true;
            Ended?.Invoke();
        }

        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
