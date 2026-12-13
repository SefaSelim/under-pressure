using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The weight of a thing in the player's hands: it trails behind a turning view and settles on a spring, swings
    /// with the steps, is pushed back by the foam and shivers while it sprays. A full bottle is heavy and late, an empty
    /// one light and quick. Gives an offset and a tilt in eye space; local picture only.
    /// </summary>
    public sealed class HeldItemMotion
    {
        readonly SecondOrderDynamics3 spring = new SecondOrderDynamics3(2f, 0.6f, 0f, Vector3.zero);
        Quaternion lastLook = Quaternion.identity;
        bool hasLook;
        float stepPhase, bobAmount;

        /// <summary>Eye-space offset, metres.</summary>
        public Vector3 Offset { get; private set; }

        /// <summary>Eye-space tilt on top of the hold.</summary>
        public Quaternion Tilt { get; private set; } = Quaternion.identity;

        public void Reset()
        {
            spring.Reset(Vector3.zero);
            hasLook = false;
            stepPhase = bobAmount = 0f;
            Offset = Vector3.zero;
            Tilt = Quaternion.identity;
        }

        /// <summary>A push, metres per second in eye space (the first blast, the bottle landing in the hands).</summary>
        public void Push(Vector3 velocity) => spring.AddVelocity(velocity);

        /// <param name="flow">Strength of the foam, 0..1.</param>
        /// <param name="motion">0..1: how much swing the player's settings allow.</param>
        /// <param name="shake">0..1: how much shiver the player's settings allow.</param>
        public void Step(FireExtinguisherConfig cfg, Quaternion look, float speed, float charge, float flow,
                         float motion, float shake, float dt)
        {
            if (dt <= 0f)
                return;
            Vector3 turn = Vector3.zero;
            if (hasLook)
            {
                Vector3 f = Quaternion.Inverse(lastLook) * (look * Vector3.forward);   // the new look seen from the old one
                turn = new Vector3(Mathf.Atan2(f.x, f.z), Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)), 0f) * (Mathf.Rad2Deg / dt);
            }
            lastLook = look;
            hasLook = true;

            // Trails behind: the view turns right, the bottle is still on the left.
            Vector3 goal = Vector3.ClampMagnitude(-turn * cfg.swayPerDegree, cfg.swayMax) * motion;
            goal.z -= cfg.recoilHold * flow;
            spring.SetParameters(Mathf.Lerp(cfg.springHz.y, cfg.springHz.x, charge), cfg.springDamping, 0f);
            // Small steps: a long frame must not throw a heavy bottle around.
            int n = Mathf.Clamp(Mathf.CeilToInt(dt / 0.012f), 1, 12);
            for (int i = 0; i < n; i++)
                spring.Update(Mathf.Min(dt, 0.14f) / n, goal, Vector3.zero);

            // Steps: side to side once per two steps, down on every step.
            float walk = Mathf.Clamp(speed / 2f, 0f, 2.1f);
            bobAmount = Mathf.Lerp(bobAmount, speed > 0.3f ? walk : 0f, 1f - Mathf.Exp(-7f * dt));
            stepPhase = Mathf.Repeat(stepPhase + speed / 0.75f * Mathf.PI * dt, Mathf.PI * 2f);
            float amp = cfg.walkBob * bobAmount * motion;
            var bob = new Vector3(Mathf.Sin(stepPhase) * amp, -Mathf.Abs(Mathf.Cos(stepPhase)) * amp * 1.3f, 0f);

            float t = Time.time;
            float s = cfg.shiver * flow * shake;
            var shiver = new Vector3(Mathf.PerlinNoise(t * 31f, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t * 37f) - 0.5f,
                                     Mathf.PerlinNoise(t * 29f, 5.1f) - 0.5f) * (2f * s);

            Offset = spring.Value + bob + shiver;
            Vector3 lean = spring.Value + bob;
            Tilt = Quaternion.Euler(-lean.z * 160f - lean.y * 60f, lean.x * 60f, -lean.x * 150f + shiver.x * 250f);
        }
    }
}
