using System;

namespace UnderPressure.Oxygen.Logic
{
    /// <summary>What a <see cref="OxygenPressure.Step"/> call changed. One value per step (None when nothing notable happened).</summary>
    [Flags]
    public enum OxygenStep
    {
        None = 0,

        /// <summary>Both pumps held at or above <see cref="OxygenRules.VentMinPressure"/>: a vent began (no drop yet).</summary>
        VentStarted = 1,

        /// <summary>A pump was let go mid-vent: the vent stops and the pressure stays where it dropped to.</summary>
        VentStopped = 2,

        /// <summary>The vent ran its full duration: pressure is 0 and <see cref="OxygenPressure.NeedsRelease"/> is set.</summary>
        VentFinished = 4,

        /// <summary>The pressure reached <see cref="OxygenRules.Max"/>: the station exploded (terminal until Reset).</summary>
        Exploded = 8,
    }

    /// <summary>Tunable numbers of the oxygen pressure station. MAIN_GDD › Oksijen basınç istasyonu.</summary>
    public sealed class OxygenRules
    {
        /// <summary>Fill segment ends (%): a segment runs from the previous end (0 for the first) up to this value.</summary>
        public float[] SegmentEnd = { 50f, 75f, 100f };

        /// <summary>Fill rate (%/s) of each segment, same index as <see cref="SegmentEnd"/>.</summary>
        public float[] SegmentRate = { 1.25f, 50f / 60f, 0.625f };

        /// <summary>Pressure (%) at which the station explodes.</summary>
        public float Max = 100f;

        /// <summary>A vent can only start at or above this pressure (%).</summary>
        public float VentMinPressure = 50f;

        /// <summary>Vent duration at full pressure; duration = max(<see cref="VentMinSeconds"/>, VentFullSeconds * pStart / Max).</summary>
        public float VentFullSeconds = 7f;

        /// <summary>Shortest possible vent (s).</summary>
        public float VentMinSeconds = 3f;
    }

    /// <summary>
    /// Server-side rules of the oxygen pressure station, free of Unity so they can be unit tested.
    /// MAIN_GDD › Oksijen basınç istasyonu.
    /// </summary>
    /// <remarks>
    /// The pressure fills piecewise over time; two players holding both pumps vent it linearly to 0.
    /// Transition table for <see cref="Step"/> (dt &lt;= 0 or Exploded: nothing changes, None):
    /// <code>
    /// Venting | not both pumps                         | Filling  (pressure kept, VentStopped; no fill this step)
    /// Venting | both pumps, elapsed &lt; duration         | Venting  (pressure = start * (1 - elapsed / duration), None)
    /// Venting | both pumps, elapsed &gt;= duration        | Filling  (pressure 0, NeedsRelease, VentFinished)
    /// Filling | NeedsRelease and not both pumps        | Filling  (NeedsRelease cleared, step continues below)
    /// Filling | both pumps, !NeedsRelease, p &gt;= min    | Venting  (VentStarted; no drop this step)
    /// Filling | filling                                | Filling  (p rises; reaching Max: Exploded)
    /// </code>
    /// Pressure and vent time are kept in double so one big step equals many small ones. Step does not allocate.
    /// </remarks>
    public sealed class OxygenPressure
    {
        static readonly OxygenRules DefaultRules = new OxygenRules();

        double pressure;
        double ventElapsed;
        bool ventStarted;

        public OxygenPressure(OxygenRules rules)
        {
            Rules = rules ?? new OxygenRules();
        }

        public OxygenRules Rules { get; }

        /// <summary>Current pressure, 0..<see cref="OxygenRules.Max"/> (%).</summary>
        public float Pressure => (float)pressure;

        /// <summary>True while both pumps are held and the pressure is dropping.</summary>
        public bool Venting { get; private set; }

        /// <summary>True once the pressure reached Max; nothing changes until <see cref="Reset"/>.</summary>
        public bool Exploded { get; private set; }

        /// <summary>True after a finished vent until at least one pump is let go; blocks a new vent.</summary>
        public bool NeedsRelease { get; private set; }

        /// <summary>Pressure when the current or last vent started.</summary>
        public float VentStartPressure { get; private set; }

        /// <summary>Duration in seconds of the current or last vent.</summary>
        public float VentDuration { get; private set; }

        /// <summary>0..1 progress of the current or last vent (1 when finished, kept after a stop); 0 when none started.</summary>
        public float VentProgress
        {
            get
            {
                if (!ventStarted)
                    return 0f;
                if (!(VentDuration > 0f))
                    return 1f;
                double t = ventElapsed / VentDuration;
                return t >= 1.0 ? 1f : (float)t;
            }
        }

        /// <summary>Fill rate (%/s) at that pressure: the rate of the segment containing it (a boundary belongs to the next segment), 0 at or above Max.</summary>
        public float FillRate(float pressure) => RateAt(Rules, pressure);

        /// <summary>Vent duration (s) when a vent starts at <paramref name="pressure"/>: max(VentMinSeconds, VentFullSeconds * p / Max).</summary>
        public static float VentSecondsFor(OxygenRules rules, float pressure)
        {
            OxygenRules r = rules ?? DefaultRules;
            float scaled = r.Max > 0f ? r.VentFullSeconds * pressure / r.Max : r.VentFullSeconds;
            return Math.Max(r.VentMinSeconds, scaled);
        }

        /// <summary>Advances the station by <paramref name="dt"/> seconds. See the transition table on the class.</summary>
        public OxygenStep Step(float dt, bool filling, bool pumpA, bool pumpB)
        {
            if (!(dt > 0f) || Exploded)
                return OxygenStep.None;

            bool both = pumpA && pumpB;

            if (Venting)
            {
                if (!both)
                {
                    Venting = false;
                    return OxygenStep.VentStopped;
                }

                ventElapsed += dt;
                if (!(VentDuration > 0f) || ventElapsed >= VentDuration)
                {
                    ventElapsed = VentDuration;
                    pressure = 0.0;
                    Venting = false;
                    NeedsRelease = true;
                    return OxygenStep.VentFinished;
                }

                pressure = VentStartPressure * (1.0 - ventElapsed / VentDuration);
                return OxygenStep.None;
            }

            if (NeedsRelease && !both)
                NeedsRelease = false;

            if (both && !NeedsRelease && Pressure >= Rules.VentMinPressure)
            {
                VentStartPressure = (float)pressure;
                VentDuration = VentSecondsFor(Rules, VentStartPressure);
                ventElapsed = 0.0;
                ventStarted = true;
                Venting = true;
                return OxygenStep.VentStarted;
            }

            if (filling)
            {
                Fill(dt);
                // Decide on the float value callers see, so Pressure >= Max always means Exploded.
                if ((float)pressure >= Rules.Max)
                {
                    pressure = Rules.Max;
                    Exploded = true;
                    Venting = false;
                    return OxygenStep.Exploded;
                }
            }

            return OxygenStep.None;
        }

        /// <summary>Dev/test: sets the pressure clamped to [0, Max), cancels a vent and clears NeedsRelease. Ignored when Exploded.</summary>
        public void SetPressure(float p)
        {
            if (Exploded)
                return;
            float max = Rules.Max;
            if (!(p > 0f))
                p = 0f; // also NaN
            if (p >= max)
                p = BelowMax(max);
            pressure = p;
            Venting = false;
            NeedsRelease = false;
        }

        /// <summary>Back to 0, nothing venting, not exploded, no vent history.</summary>
        public void Reset()
        {
            pressure = 0.0;
            ventElapsed = 0.0;
            ventStarted = false;
            Venting = false;
            Exploded = false;
            NeedsRelease = false;
            VentStartPressure = 0f;
            VentDuration = 0f;
        }

        /// <summary>Integrates the piecewise rate exactly across segment boundaries.</summary>
        void Fill(double dt)
        {
            OxygenRules r = Rules;
            double remaining = dt;
            // Each pass either uses up the time or moves to the next segment end, so this is bounded.
            int guard = SegmentCount(r) + 2;
            while (remaining > 0.0 && pressure < r.Max && guard-- > 0)
            {
                int i = SegmentIndex(r, pressure);
                double rate = RateAt(r, pressure);
                if (!(rate > 0.0))
                    return;
                int n = SegmentCount(r);
                double end = i < n ? Math.Min(r.SegmentEnd[i], r.Max) : r.Max;
                double toEnd = (end - pressure) / rate;
                if (remaining >= toEnd)
                {
                    pressure = end;
                    remaining -= toEnd;
                }
                else
                {
                    pressure += rate * remaining;
                    remaining = 0.0;
                }
            }
        }

        static int SegmentCount(OxygenRules r)
        {
            if (r.SegmentEnd == null || r.SegmentRate == null)
                return 0;
            return Math.Min(r.SegmentEnd.Length, r.SegmentRate.Length);
        }

        /// <summary>Index of the first segment whose end is above p (a boundary belongs to the next one); count when past all ends.</summary>
        static int SegmentIndex(OxygenRules r, double p)
        {
            int n = SegmentCount(r);
            for (int i = 0; i < n; i++)
                if (p < r.SegmentEnd[i])
                    return i;
            return n;
        }

        static float RateAt(OxygenRules r, double p)
        {
            int n = SegmentCount(r);
            if (n == 0 || p >= r.Max)
                return 0f;
            int i = SegmentIndex(r, p);
            if (i >= n)
                i = n - 1; // past the last segment end but below Max: keep the last rate
            return r.SegmentRate[i];
        }

        /// <summary>A float strictly below max, as close as plain float arithmetic gives.</summary>
        static float BelowMax(float max)
        {
            if (!(max > 0f))
                return 0f;
            float below = max * (1f - 1e-6f);
            if (below >= max)
                below = max - 1e-4f;
            return below < max ? below : 0f;
        }
    }
}
