using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Steering help while a mandatory event runs (MAIN_GDD: Sürüş — event sırasında otopilot; user, 2026-11-29): the
    /// crew is busy fixing something, so the helm turns the wheel by itself to follow the nearest passage of the canyon
    /// instead of drifting into a wall. It looks ahead along the passage, works out which way the bow must go and turns
    /// the wheel there slowly (no sudden swing). A player who takes the wheel switches it off until the event is over;
    /// when the event ends it brings the wheel back to the middle and the steering is fully manual again.
    /// </summary>
    /// <remarks>
    /// Server only: it writes the drive's <c>wheel</c> SyncVar, so every peer sees the wheel turn (and predicts with it).
    /// The aim point is refreshed a few times a second and eased, and the nearest passage only changes when another is
    /// clearly nearer, so a junction does not make it jump.
    /// </remarks>
    public sealed class HelmAutopilot
    {
        float nextRefresh;
        Vector2 target, smoothTarget;
        bool hasTarget;
        int currentEdge = -1;

        /// <summary>Forget the aim (a new event starts afresh).</summary>
        public void Reset()
        {
            hasTarget = false;
            currentEdge = -1;
        }

        /// <summary>
        /// The wheel angle (degrees, positive = right) the helm should move toward this frame, or 0 with no passage.
        /// <paramref name="pos"/> is the submarine in map space (x, z); <paramref name="heading"/> in degrees (0 = +Z,
        /// positive = right).
        /// </summary>
        public float WheelGoal(CanyonMapData map, Vector2 pos, float heading, SubmarineDriveSettings s, float now, float dt)
        {
            if (map == null || map.edges == null || s == null)
                return 0f;
            Vector2 fwd = new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
            if (!hasTarget || now >= nextRefresh)
            {
                nextRefresh = now + 0.25f;
                if (FindTarget(map, pos, fwd, Mathf.Max(1f, s.autopilotLookAhead), out Vector2 t))
                {
                    if (!hasTarget) smoothTarget = t;
                    target = t;
                    hasTarget = true;
                }
            }
            if (!hasTarget)
                return 0f;
            // Ease the aim point so a new refresh never jerks the wheel.
            smoothTarget = Vector2.Lerp(smoothTarget, target, 1f - Mathf.Exp(-2.5f * dt));
            Vector2 to = smoothTarget - pos;
            if (to.sqrMagnitude < 0.01f)
                return 0f;
            float want = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
            float error = Mathf.DeltaAngle(heading, want);
            return Mathf.Clamp(error * s.autopilotGain, -s.autopilotMaxWheel, s.autopilotMaxWheel);
        }

        /// <summary>
        /// The point <paramref name="lookAhead"/> metres further along the nearest passage's centre line, in the
        /// direction the bow already points (it never turns the submarine around). Keeps the current passage unless
        /// another is at least 2 m nearer.
        /// </summary>
        bool FindTarget(CanyonMapData map, Vector2 p, Vector2 fwd, float lookAhead, out Vector2 result)
        {
            result = default;
            float best = float.MaxValue, currentDist = float.MaxValue;
            int bestEdge = -1, bestSeg = -1, curSeg = -1;
            float bestT = 0f, curT = 0f;
            for (int e = 0; e < map.edges.Length; e++)
            {
                Vector2[] pts = map.edges[e] != null ? map.edges[e].points : null;
                if (pts == null || pts.Length < 2) continue;
                float edgeBest = float.MaxValue;
                int edgeSeg = -1;
                float edgeT = 0f;
                for (int i = 0; i + 1 < pts.Length; i++)
                {
                    Vector2 a = pts[i], ab = pts[i + 1] - a;
                    float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                    float d = (p - (a + ab * t)).magnitude;
                    if (d < edgeBest) { edgeBest = d; edgeSeg = i; edgeT = t; }
                }
                if (edgeBest < best) { best = edgeBest; bestEdge = e; bestSeg = edgeSeg; bestT = edgeT; }
                if (e == currentEdge) { currentDist = edgeBest; curSeg = edgeSeg; curT = edgeT; }
            }
            if (bestEdge < 0)
                return false;
            if (currentEdge >= 0 && curSeg >= 0 && currentDist <= best + 2f)
            {
                bestEdge = currentEdge; bestSeg = curSeg; bestT = curT;
            }
            currentEdge = bestEdge;
            Vector2[] line = map.edges[bestEdge].points;

            // Walk along the line from the closest point, forwards or backwards, whichever matches the bow.
            Vector2 segDir = (line[bestSeg + 1] - line[bestSeg]).normalized;
            int step = Vector2.Dot(segDir, fwd) >= 0f ? 1 : -1;
            Vector2 cur = Vector2.Lerp(line[bestSeg], line[bestSeg + 1], bestT);
            int next = step > 0 ? bestSeg + 1 : bestSeg;
            float left = lookAhead;
            while (left > 0f && next >= 0 && next < line.Length)
            {
                float len = Vector2.Distance(cur, line[next]);
                if (len >= left)
                {
                    cur = Vector2.MoveTowards(cur, line[next], left);
                    left = 0f;
                    break;
                }
                left -= len;
                cur = line[next];
                next += step;
            }
            // Past the end of a passage (a clearing or junction): keep its direction.
            if (left > 0f)
                cur += (step > 0 ? segDir : -segDir) * left;
            result = cur;
            return true;
        }
    }
}
