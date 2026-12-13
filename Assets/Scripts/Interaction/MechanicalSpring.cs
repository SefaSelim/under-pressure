using UnderPressure.Fire;
using UnityEngine;

namespace UnderPressure.Interaction
{
    /// <summary>
    /// The weight of a steel control: it trails the hand a little and settles in its place. Runs in small steps, so it
    /// moves the same at 30 and 144 frames per second.
    /// </summary>
    public sealed class MechanicalSpring
    {
        const float StepTime = 1f / 240f;

        readonly SecondOrderDynamics spring;
        float from;

        public float Value => spring.Value;
        public float Velocity => spring.Velocity;

        public MechanicalSpring(float frequency, float damping, float response, float start)
        {
            spring = new SecondOrderDynamics(frequency, damping, response, start);
            from = start;
        }

        /// <summary>New tuning without a jump (the config can be changed while playing).</summary>
        public void Tune(float frequency, float damping, float response) => spring.SetParameters(frequency, damping, response);

        public void Kick(float velocity) => spring.AddVelocity(velocity);

        public float Step(float goal, float dt)
        {
            if (dt <= 0f)
                return spring.Value;
            dt = Mathf.Min(dt, 0.25f);
            int n = Mathf.Max(1, Mathf.CeilToInt(dt / StepTime));
            for (int i = 1; i <= n; i++)
                spring.Update(dt / n, Mathf.Lerp(from, goal, i / (float)n));
            from = goal;
            return spring.Value;
        }
    }
}
