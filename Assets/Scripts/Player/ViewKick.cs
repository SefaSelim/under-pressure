using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// Small, local-only camera kick (pitch / roll impulses on an under-damped spring) layered on top of the look
    /// direction. Purely visual: it never changes the player's look or what the crosshair aims at after it settles.
    /// <see cref="PlayerAvatar"/> applies <see cref="Evaluate"/> to the camera every LateUpdate.
    /// </summary>
    public static class ViewKick
    {
        /// <summary>Global multiplier for accessibility (0 turns kicks off).</summary>
        public static float Scale = 1f;

        const float Stiffness = 260f;   // rad/s² per degree: ~2.6 Hz
        const float Damping = 16f;      // slightly under-damped: one soft overshoot
        const float MaxDegrees = 4f;

        static Vector2 offset;    // x = pitch (down is +), y = roll, degrees
        static Vector2 velocity;
        static int lastFrame = -1;
        static Quaternion cached = Quaternion.identity;

        // Domain reload is off in Enter Play Mode options: clear the statics at every Play Mode start.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Scale = 1f;
            offset = velocity = Vector2.zero;
            lastFrame = -1;
            cached = Quaternion.identity;
        }

        /// <summary>Adds an impulse: velocity in degrees per second (pitch down positive, roll right positive).</summary>
        public static void Add(float pitchVelocity, float rollVelocity)
        {
            velocity += new Vector2(pitchVelocity, rollVelocity) * Mathf.Max(0f, Scale);
        }

        /// <summary>The rotation to multiply onto the camera this frame (stepped once per frame).</summary>
        public static Quaternion Evaluate(float dt)
        {
            if (Time.frameCount == lastFrame)
                return cached;
            lastFrame = Time.frameCount;
            if (offset.sqrMagnitude < 1e-6f && velocity.sqrMagnitude < 1e-4f)
            {
                offset = velocity = Vector2.zero;
                cached = Quaternion.identity;
                return cached;
            }
            // Semi-implicit Euler in small sub-steps so a frame hitch cannot blow the spring up.
            dt = Mathf.Min(dt, 0.1f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(dt / 0.008f));
            float h = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                velocity += (-Stiffness * offset - Damping * velocity) * h;
                offset += velocity * h;
            }
            offset = Vector2.ClampMagnitude(offset, MaxDegrees);
            cached = Quaternion.Euler(offset.x, 0f, -offset.y);
            return cached;
        }
    }
}
