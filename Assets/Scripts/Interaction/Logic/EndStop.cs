using System;

namespace UnderPressure.Interaction.Logic
{
    /// <summary>
    /// Tells when a control runs onto the end of its travel, once per arrival: it must come back by a margin before the
    /// stop counts again, so a hand pressing against it does not knock on and on.
    /// </summary>
    public struct EndStop
    {
        bool resting;

        /// <summary>The control starts here: an end it already rests on makes no sound.</summary>
        public void Reset(float value, float min, float max) => resting = value <= min || value >= max;

        /// <summary>0 = nothing; otherwise how hard it hit, 0.2–1, from its speed in units per second.</summary>
        public float Step(float value, float speed, float min, float max, float rearm, float hardSpeed)
        {
            bool atEnd = value <= min || value >= max;
            if (!atEnd)
            {
                if (value > min + rearm && value < max - rearm)
                    resting = false;
                return 0f;
            }
            if (resting)
                return 0f;
            resting = true;
            return Math.Max(0.2f, Math.Min(1f, hardSpeed > 0f ? Math.Abs(speed) / hardSpeed : 1f));
        }
    }
}
