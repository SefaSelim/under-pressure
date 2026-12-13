using System;

namespace UnderPressure.Interaction.Logic
{
    /// <summary>A small filament lamp: warms up fast, keeps a glow for a moment when it goes out.</summary>
    public static class LampGlow
    {
        /// <summary>The new glow, 0–1. <paramref name="rise"/> and <paramref name="fall"/> are the seconds to get about
        /// 95 % of the way; 0 = at once.</summary>
        public static float Step(float glow, bool on, float rise, float fall, float dt)
        {
            float goal = on ? 1f : 0f, time = on ? rise : fall;
            if (time <= 0f)
                return goal;
            float next = goal + (glow - goal) * (float)Math.Exp(-3f * dt / time);
            return Math.Abs(next - goal) < 0.002f ? goal : next;
        }
    }
}
