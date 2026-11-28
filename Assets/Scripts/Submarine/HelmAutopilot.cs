using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// A quiet steering help while a mandatory event runs (MAIN_GDD: Sürüş — event sırasında gizli yardım; user,
    /// 2026-11-29): the crew is busy fixing something, so the submarine gently follows the nearest passage of the canyon
    /// instead of drifting into a wall. It only adds a small turn rate (at most <c>autopilotMaxTurn</c> °/s) towards a
    /// point a little ahead on the nearest passage's centre line; the wheel does not move and the hull's lean does not
    /// show it, so the players are not told. The moment no event runs, steering is fully manual again.
    /// </summary>
    /// <remarks>Server only (the drive integrates on the server). The target is refreshed a few times a second.</remarks>
    public sealed class HelmAutopilot
    {
        float nextRefresh;
        Vector2 target;
        bool hasTarget;

        /// <summary>
        /// Extra turn rate (°/s, positive = right) for this frame. <paramref name="pos"/> is the submarine in map
        /// space (x, z), <paramref name="heading"/> in degrees (0 = +Z, positive = right).
        /// </summary>
        public float TurnRate(CanyonMapData map, Vector2 pos, float heading, float speed, SubmarineDriveSettings s, float now)
        {
            if (map == null || map.edges == null || s == null || speed <= 0.05f)
                return 0f;
            Vector2 fwd = new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
            if (!hasTarget || now >= nextRefresh)
            {
                nextRefresh = now + 0.2f;
                hasTarget = FindTarget(map, pos, fwd, Mathf.Max(1f, s.autopilotLookAhead), out target);
            }
            if (!hasTarget)
                return 0f;
            Vector2 to = target - pos;
            if (to.sqrMagnitude < 0.01f)
                return 0f;
            float want = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
            float delta = Mathf.DeltaAngle(heading, want);
            float speedScale = s.referenceSpeed > 0f ? Mathf.Min(1.5f, speed / s.referenceSpeed) : 1f;
            return Mathf.Clamp(delta * s.autopilotGain, -s.autopilotMaxTurn, s.autopilotMaxTurn) * speedScale;
        }

        /// <summary>
        /// The point <paramref name="lookAhead"/> metres further along the nearest passage's centre line, in the
        /// direction the bow already points (so it never turns the submarine around).
        /// </summary>
        static bool FindTarget(CanyonMapData map, Vector2 p, Vector2 fwd, float lookAhead, out Vector2 target)
        {
            target = default;
            float best = float.MaxValue;
            Vector2[] bestLine = null;
            int bestSeg = -1;
            float bestT = 0f;
            foreach (CanyonMapData.Edge e in map.edges)
            {
                Vector2[] pts = e != null ? e.points : null;
                if (pts == null || pts.Length < 2) continue;
                for (int i = 0; i + 1 < pts.Length; i++)
                {
                    Vector2 a = pts[i], ab = pts[i + 1] - a;
                    float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                    float d = (p - (a + ab * t)).sqrMagnitude;
                    if (d < best) { best = d; bestLine = pts; bestSeg = i; bestT = t; }
                }
            }
            if (bestLine == null)
                return false;
            // Walk along the line from the closest point, forwards or backwards, whichever matches the bow.
            Vector2 segDir = (bestLine[bestSeg + 1] - bestLine[bestSeg]).normalized;
            int step = Vector2.Dot(segDir, fwd) >= 0f ? 1 : -1;
            Vector2 cur = Vector2.Lerp(bestLine[bestSeg], bestLine[bestSeg + 1], bestT);
            int next = step > 0 ? bestSeg + 1 : bestSeg;
            float left = lookAhead;
            while (left > 0f && next >= 0 && next < bestLine.Length)
            {
                float len = Vector2.Distance(cur, bestLine[next]);
                if (len >= left)
                {
                    cur = Vector2.MoveTowards(cur, bestLine[next], left);
                    left = 0f;
                    break;
                }
                left -= len;
                cur = bestLine[next];
                next += step;
            }
            // At the end of a passage (a clearing or junction): keep the passage's direction past its end.
            if (left > 0f)
                cur += (step > 0 ? segDir : -segDir) * left;
            target = cur;
            return true;
        }
    }
}
