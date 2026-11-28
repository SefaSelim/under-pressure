using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The space the submarine may move in sideways and lengthways: the canyon between its walls
    /// (MAIN_GDD: Sürüş — kanyonun dışına çıkılamaz). The rock walls stop the hull where they stand; between two wall
    /// rocks there are gaps, and behind the start the canyon is open, so this lane closes them like invisible walls.
    /// </summary>
    /// <remarks>
    /// The lane follows a centreline: the hand-placed start section is a straight line along +Z from
    /// <see cref="startZ"/> to the corridor, then the generated corridor's route (<see cref="CanyonRoute"/>). At every
    /// centreline point the walls are measured once, by casting rays sideways into the still collision copy; a point
    /// whose ray finds no rock (a gap) takes the nearer walls on either side of it. The hull's centre may go as far out
    /// as the wall less the hull's half width plus <see cref="slack"/>, so real rock is always met first where it exists.
    /// </remarks>
    public sealed class CanyonLane
    {
        struct Point { public Vector3 p; public Vector3 right; public Vector3 dir; public float left; public float rightLimit; }

        readonly List<Point> points = new List<Point>();
        int lastIndex;
        public bool Ready => points.Count > 1;
        public int PointCount => points.Count;
        public int GapCount { get; private set; }

        /// <summary>Start of the canyon behind the submarine's start, z (simulation space).</summary>
        public float startZ = -38f;
        /// <summary>How far past the wall line (less half the hull) the centre may go, metres.</summary>
        public float slack = 0.6f;
        const float RayLength = 45f;
        static readonly float[] ProbeHeights = { -1f, 2f, 5f };   // above the floor boulders, below the overhangs

        public void Build(PhysicsScene physics, float hullHalfWidth)
        {
            points.Clear();
            // Start section: straight along +Z at x = 0.
            for (float z = startZ; z < CanyonRoute.CorridorStartZ; z += 2f)
                points.Add(new Point { p = new Vector3(0f, 0f, z), right = Vector3.right, dir = Vector3.forward });
            var route = CanyonRoute.Build();
            var routeHalf = new List<Vector2>();
            int routeStart = points.Count;
            foreach (CanyonRoute.Sample s in route)
            {
                points.Add(new Point { p = new Vector3(s.p.x, 0f, s.p.z), right = CanyonRoute.RightOf(s.h), dir = CanyonRoute.Dir(s.h) });
                routeHalf.Add(new Vector2(CanyonRoute.HalfOnSide(s, -1), CanyonRoute.HalfOnSide(s, 1)));
            }

            // Measure the walls.
            var left = new float[points.Count];
            var right = new float[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                left[i] = Probe(physics, points[i].p, -points[i].right);
                right[i] = Probe(physics, points[i].p, points[i].right);
                if (i >= routeStart)
                {
                    // In the corridor only the inner wall row counts: a ray through a gap may find the back row.
                    Vector2 h = routeHalf[i - routeStart];
                    if (left[i] > h.x + 9f) left[i] = -1f;   // the inner row stands about half + 1…6 m, the back row half + 11 m and more
                    if (right[i] > h.y + 9f) right[i] = -1f;
                }
            }
            FillGaps(left);
            FillGaps(right);

            for (int i = 0; i < points.Count; i++)
            {
                Point pt = points[i];
                pt.left = Mathf.Max(0.5f, left[i] - hullHalfWidth + slack);
                pt.rightLimit = Mathf.Max(0.5f, right[i] - hullHalfWidth + slack);
                points[i] = pt;
            }
        }

        static float Probe(PhysicsScene physics, Vector3 p, Vector3 dir)
        {
            float best = -1f;
            foreach (float y in ProbeHeights)
                if (physics.Raycast(new Vector3(p.x, y, p.z), dir, out RaycastHit hit, RayLength, ~0, QueryTriggerInteraction.Ignore))
                    best = best < 0f ? hit.distance : Mathf.Min(best, hit.distance);
            return best;
        }

        /// <summary>A point without a wall takes the nearer of the walls found before and after it.</summary>
        void FillGaps(float[] d)
        {
            int n = d.Length;
            var before = new float[n];
            var after = new float[n];
            float last = -1f;
            for (int i = 0; i < n; i++) { if (d[i] >= 0f) last = d[i]; before[i] = last; }
            last = -1f;
            for (int i = n - 1; i >= 0; i--) { if (d[i] >= 0f) last = d[i]; after[i] = last; }
            for (int i = 0; i < n; i++)
            {
                if (d[i] >= 0f)
                    continue;
                GapCount++;
                float a = before[i], b = after[i];
                d[i] = a < 0f ? (b < 0f ? CanyonRoute.MinHalfWidth : b) : b < 0f ? a : Mathf.Min(a, b);
            }
        }

        /// <summary>Moves <paramref name="pos"/> back inside the lane. Returns true when it had to.</summary>
        public bool Clamp(ref Vector3 pos)
        {
            if (!Ready)
                return false;
            int i = Nearest(pos);
            Point pt = points[i];
            Vector3 flat = new Vector3(pos.x - pt.p.x, 0f, pos.z - pt.p.z);
            float side = Vector3.Dot(flat, pt.right);
            bool moved = false;
            if (side > pt.rightLimit) { pos -= pt.right * (side - pt.rightLimit); moved = true; }
            else if (side < -pt.left) { pos += pt.right * (-pt.left - side); moved = true; }
            // The ends of the canyon.
            if (i == 0)
            {
                float along = Vector3.Dot(flat, pt.dir);
                if (along < 0f) { pos -= pt.dir * along; moved = true; }
            }
            else if (i == points.Count - 1)
            {
                float along = Vector3.Dot(flat, pt.dir);
                if (along > 0f) { pos -= pt.dir * along; moved = true; }
            }
            return moved;
        }

        int Nearest(Vector3 pos)
        {
            int best = lastIndex;
            float bestD = float.MaxValue;
            int from = Mathf.Max(0, lastIndex - 40), to = Mathf.Min(points.Count - 1, lastIndex + 40);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = from; i <= to; i++)
                {
                    float dx = pos.x - points[i].p.x, dz = pos.z - points[i].p.z;
                    float d = dx * dx + dz * dz;
                    if (d < bestD) { bestD = d; best = i; }
                }
                if (bestD < 400f || pass == 1)
                    break;
                from = 0; to = points.Count - 1;   // lost (teleport): search everything once
            }
            lastIndex = best;
            return best;
        }

        /// <summary>For checks: the limits at the point nearest <paramref name="pos"/>.</summary>
        public string Describe(Vector3 pos)
        {
            if (!Ready) return "lane not ready";
            int i = Nearest(pos);
            return $"lane point {i}/{points.Count} at {points[i].p:F1} left {points[i].left:F1} right {points[i].rightLimit:F1} gaps {GapCount}";
        }
    }
}
