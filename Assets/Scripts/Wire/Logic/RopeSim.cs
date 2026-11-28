// 2026-11-28, v0.9-power-notes. Position-based (Verlet) rope solver for the helm wire cabinet cables.
// Unity-free (asmdef UnderPressure.Wire.Logic, noEngineReferences): System.Numerics.Vector3 only.
// One Step moves all ropes together: Verlet integration of free joints (gravity, damping, floor friction),
// then `iterations` rounds of distance constraints (alternating sweep direction), segment-segment contacts
// (between ropes and non-neighbouring segments of the same rope) and a box clamp of free joints.
// Pinned joints have infinite mass: the solver never writes their positions. Allocation-free per call.
using System;
using System.Collections.Generic;
using System.Numerics;

namespace UnderPressure.Wire.Logic
{
    /// <summary>One cable: a chain of joints kept <see cref="Spacing"/> apart.</summary>
    public sealed class Rope
    {
        readonly Vector3[] pos;
        readonly Vector3[] prev;
        readonly bool[] pinned;
        readonly Vector3[] subPrev;
        readonly Vector3[] pinTarget;

        /// <summary>Copies the joints; the rope starts at rest (Prev = Pos).</summary>
        public Rope(Vector3[] initialJoints, float spacing)
        {
            if (initialJoints == null) throw new ArgumentNullException(nameof(initialJoints));
            if (initialJoints.Length < 2) throw new ArgumentException("A rope needs at least two joints.", nameof(initialJoints));
            if (!(spacing > 0f) || float.IsInfinity(spacing)) throw new ArgumentOutOfRangeException(nameof(spacing));
            pos = (Vector3[])initialJoints.Clone();
            prev = (Vector3[])initialJoints.Clone();
            pinned = new bool[initialJoints.Length];
            subPrev = (Vector3[])initialJoints.Clone();
            pinTarget = new Vector3[initialJoints.Length];
            Spacing = spacing;
        }

        public int Count => pos.Length;
        public float Spacing { get; }

        /// <summary>
        /// The last this-many joints are not kept inside the box (0 = all are). Used while the plug end is held or
        /// sits in a socket outside the box, so the cable can reach it instead of stretching against the box wall.
        /// </summary>
        public int BoxFreeTail { get; set; }
        public Vector3[] Pos => pos;
        public bool[] Pinned => pinned;
        /// <summary>Pinned joints: position at the end of the last Step (start of the caller's move).</summary>
        internal Vector3[] Prev => prev;
        /// <summary>Position at the start of the last substep (Verlet velocity of free joints).</summary>
        internal Vector3[] SubPrev => subPrev;
        /// <summary>Scratch for Step: where each pinned joint must end this step.</summary>
        internal Vector3[] PinTarget => pinTarget;

        /// <summary>Pins joint i at a position with no velocity (Prev is set too).</summary>
        public void Pin(int i, Vector3 at)
        {
            pos[i] = at;
            prev[i] = at;
            subPrev[i] = at;
            pinned[i] = true;
        }

        /// <summary>Moves a pinned joint (dragged plug). Prev is kept, so the motion since the last Step
        /// counts as the joint's velocity if it is unpinned. Pins the joint if it was free.</summary>
        public void MovePinned(int i, Vector3 at)
        {
            pos[i] = at;
            pinned[i] = true;
        }

        /// <summary>Frees joint i; it keeps the velocity of its last pinned motion.</summary>
        public void Unpin(int i)
        {
            pinned[i] = false;
        }
    }

    /// <summary>Axis-aligned box the free joints are kept inside.</summary>
    public struct RopeBox
    {
        public Vector3 Min, Max;
    }

    public static class RopeSim
    {
        /// <summary>Fraction of horizontal velocity a joint resting on the box floor loses per step.</summary>
        const float FloorFriction = 0.6f;
        /// <summary>A joint within this distance of Min.y counts as touching the floor.</summary>
        const float FloorContactSlop = 0.002f;
        /// <summary>Largest inertial move of a free joint per step, in spacings (keeps a fling from exploding).</summary>
        const float MaxStepInSpacings = 4f;
        /// <summary>Forward+backward distance sweeps per substep (cheap next to the contacts; keeps long chains stiff).</summary>
        const int DistanceSweepPairs = 2;
        /// <summary>Lower bound of the contact constraint's denominator (see SolveContact).</summary>
        const float MinContactDenominator = 0.25f;

        /// <summary>Upper bound on grid cells per axis (a far-off pinned joint makes cells larger, not more).</summary>
        const int MaxCellsPerAxis = 32;
        /// <summary>The candidate pair list is rebuilt every this many substeps ...</summary>
        const int PairRebuildEvery = 4;
        /// <summary>Contacts are solved on every this many substeps (and always on the last).</summary>
        const int ContactEvery = 2;
        /// <summary>... with boxes grown by this much more than half the contact distance, so joints may move
        /// about this far between rebuilds without a contact being missed (1.2 cm over 4 substeps of 1/360 s
        /// is 1.1 m/s; faster joints are caught at the next rebuild).</summary>
        const float PairSkin = 0.012f;

        // Broadphase scratch (uniform grid over the segments' bounds), reused across calls and grown only when
        // needed, so Step does not allocate once warmed up. Not thread-safe: call Step from one thread.
        static int[] segRope = new int[0], segIndex = new int[0];
        static float[] minX = new float[0], maxX = new float[0], minY = new float[0], maxY = new float[0],
                       minZ = new float[0], maxZ = new float[0];
        static int[] cellStart = new int[0], cellCursor = new int[0], entries = new int[0];
        static int[] pairA = new int[0], pairB = new int[0];
        static int pairCount;

        static void EnsureSegments(int n)
        {
            if (n <= segRope.Length) return;
            int c = Math.Max(n, segRope.Length * 2);
            segRope = new int[c]; segIndex = new int[c];
            minX = new float[c]; maxX = new float[c]; minY = new float[c]; maxY = new float[c];
            minZ = new float[c]; maxZ = new float[c];
        }

        static int CellOf(float v, float origin, float inv, int n)
        {
            int k = (int)((v - origin) * inv);
            return k < 0 ? 0 : (k >= n ? n - 1 : k);
        }

        static int GridCount(float extent, float cell)
        {
            if (!(extent > 0f) || !(cell > 0f)) return 1;
            float k = extent / cell;
            if (!(k < MaxCellsPerAxis)) return MaxCellsPerAxis;
            return k < 1f ? 1 : (int)k;
        }

        static void BuildPairs(IReadOnlyList<Rope> ropes, float contactDistance)
        {
            int ropeCount = ropes.Count;
            int total = 0;
            float maxSpacing = 0f;
            for (int r = 0; r < ropeCount; r++)
            {
                Rope rope = ropes[r];
                if (rope == null) continue;
                total += rope.Count - 1;
                if (rope.Spacing > maxSpacing) maxSpacing = rope.Spacing;
            }
            pairCount = 0;
            if (total < 2) return;
            EnsureSegments(total);

            // Segment boxes grown by half the contact distance: two boxes overlap when the gap may be < contact.
            float m = contactDistance * 0.5f + PairSkin;
            float gx0 = float.MaxValue, gy0 = float.MaxValue, gz0 = float.MaxValue;
            float gx1 = float.MinValue, gy1 = float.MinValue, gz1 = float.MinValue;
            int n = 0;
            for (int r = 0; r < ropeCount; r++)
            {
                Rope rope = ropes[r];
                if (rope == null) continue;
                Vector3[] p = rope.Pos;
                for (int i = 0; i < p.Length - 1; i++)
                {
                    Vector3 a = p[i], b = p[i + 1];
                    segRope[n] = r;
                    segIndex[n] = i;
                    float x0, x1, y0, y1, z0, z1;
                    if (a.X < b.X) { x0 = a.X - m; x1 = b.X + m; } else { x0 = b.X - m; x1 = a.X + m; }
                    if (a.Y < b.Y) { y0 = a.Y - m; y1 = b.Y + m; } else { y0 = b.Y - m; y1 = a.Y + m; }
                    if (a.Z < b.Z) { z0 = a.Z - m; z1 = b.Z + m; } else { z0 = b.Z - m; z1 = a.Z + m; }
                    minX[n] = x0; maxX[n] = x1; minY[n] = y0; maxY[n] = y1; minZ[n] = z0; maxZ[n] = z1;
                    if (x0 < gx0) gx0 = x0;
                    if (x1 > gx1) gx1 = x1;
                    if (y0 < gy0) gy0 = y0;
                    if (y1 > gy1) gy1 = y1;
                    if (z0 < gz0) gz0 = z0;
                    if (z1 > gz1) gz1 = z1;
                    n++;
                }
            }
            if (!(gx1 >= gx0) || !(gy1 >= gy0) || !(gz1 >= gz0)) return; // non-finite input: skip contacts

            // Grid: cells about one segment plus the contact distance wide.
            float cell = maxSpacing + 2f * m;
            int nx = GridCount(gx1 - gx0, cell), ny = GridCount(gy1 - gy0, cell), nz = GridCount(gz1 - gz0, cell);
            float ix = nx / MathF.Max(gx1 - gx0, 1e-6f), iy = ny / MathF.Max(gy1 - gy0, 1e-6f), iz = nz / MathF.Max(gz1 - gz0, 1e-6f);
            int cells = nx * ny * nz;
            if (cellStart.Length < cells + 1)
            {
                cellStart = new int[Math.Max(cells + 1, cellStart.Length * 2)];
                cellCursor = new int[cellStart.Length];
            }
            for (int c = 0; c <= cells; c++) cellStart[c] = 0;

            // Counting sort of the segments into every cell their box touches.
            int entryCount = 0;
            for (int k = 0; k < n; k++)
            {
                int x0 = CellOf(minX[k], gx0, ix, nx), x1 = CellOf(maxX[k], gx0, ix, nx);
                int y0 = CellOf(minY[k], gy0, iy, ny), y1 = CellOf(maxY[k], gy0, iy, ny);
                int z0 = CellOf(minZ[k], gz0, iz, nz), z1 = CellOf(maxZ[k], gz0, iz, nz);
                for (int z = z0; z <= z1; z++)
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    cellStart[(z * ny + y) * nx + x + 1]++;
                    entryCount++;
                }
            }
            for (int c = 0; c < cells; c++) cellStart[c + 1] += cellStart[c];
            if (entries.Length < entryCount) entries = new int[Math.Max(entryCount, entries.Length * 2)];
            for (int c = 0; c < cells; c++) cellCursor[c] = cellStart[c];
            for (int k = 0; k < n; k++)
            {
                int x0 = CellOf(minX[k], gx0, ix, nx), x1 = CellOf(maxX[k], gx0, ix, nx);
                int y0 = CellOf(minY[k], gy0, iy, ny), y1 = CellOf(maxY[k], gy0, iy, ny);
                int z0 = CellOf(minZ[k], gz0, iz, nz), z1 = CellOf(maxZ[k], gz0, iz, nz);
                for (int z = z0; z <= z1; z++)
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    entries[cellCursor[(z * ny + y) * nx + x]++] = k;
            }

            // Pairs: each pair is tested once, in the cell holding the low corner of the two boxes' overlap.
            for (int cz = 0; cz < nz; cz++)
            for (int cy = 0; cy < ny; cy++)
            for (int cx = 0; cx < nx; cx++)
            {
                int c = (cz * ny + cy) * nx + cx;
                int start = cellStart[c], end = cellStart[c + 1];
                for (int e1 = start; e1 < end; e1++)
                {
                    int sa = entries[e1];
                    for (int e2 = e1 + 1; e2 < end; e2++)
                    {
                        int sb = entries[e2];
                        int ra = segRope[sa], rb = segRope[sb], ia = segIndex[sa], ib = segIndex[sb];
                        if (ra == rb)
                        {
                            int gap = ia - ib;
                            if (gap < 0) gap = -gap;
                            if (gap <= 2) continue;
                        }
                        float ox = MathF.Max(minX[sa], minX[sb]);
                        if (ox > MathF.Min(maxX[sa], maxX[sb])) continue;
                        float oy = MathF.Max(minY[sa], minY[sb]);
                        if (oy > MathF.Min(maxY[sa], maxY[sb])) continue;
                        float oz = MathF.Max(minZ[sa], minZ[sb]);
                        if (oz > MathF.Min(maxZ[sa], maxZ[sb])) continue;
                        if (CellOf(ox, gx0, ix, nx) != cx || CellOf(oy, gy0, iy, ny) != cy || CellOf(oz, gz0, iz, nz) != cz) continue;
                        Rope ropeA = ropes[ra], ropeB = ropes[rb];
                        if (ropeA.Pinned[ia] && ropeA.Pinned[ia + 1] && ropeB.Pinned[ib] && ropeB.Pinned[ib + 1]) continue;
                        if (pairCount == pairA.Length)
                        {
                            int grown = Math.Max(64, pairA.Length * 2);
                            Array.Resize(ref pairA, grown);
                            Array.Resize(ref pairB, grown);
                        }
                        pairA[pairCount] = sa;
                        pairB[pairCount] = sb;
                        pairCount++;
                    }
                }
            }
        }

        static void SolvePairs(IReadOnlyList<Rope> ropes, float contactDistance, float cd2)
        {
            for (int k = 0; k < pairCount; k++)
            {
                int sa = pairA[k], sb = pairB[k];
                Rope ropeA = ropes[segRope[sa]], ropeB = ropes[segRope[sb]];
                SolveContact(ropeA.Pos, ropeA.Pinned, segIndex[sa], ropeB.Pos, ropeB.Pinned, segIndex[sb], contactDistance, cd2);
            }
        }

        /// <summary>One step for all ropes. damping = fraction of velocity kept per step (0..1).</summary>
        public static void Step(IReadOnlyList<Rope> ropes, float dt, Vector3 gravity, RopeBox box,
                                int iterations, float contactDistance, float damping)
        {
            if (ropes == null) return;
            int ropeCount = ropes.Count;
            if (ropeCount == 0) return;
            if (!(dt > 0f) || float.IsInfinity(dt)) return;
            if (!(damping >= 0f)) damping = 0f;      // also catches NaN
            if (damping > 1f) damping = 1f;
            if (iterations < 1) iterations = 1;
            if (!Finite(gravity)) gravity = Vector3.Zero;
            if (!(contactDistance > 0f) || float.IsInfinity(contactDistance)) contactDistance = 0f;

            // Substepping ("small steps"): `iterations` substeps of one constraint round each. For a long chain this
            // is far stiffer than `iterations` rounds after one big step, because gravity's per-substep error
            // (g * h^2) shrinks with the square of the substep while the solver still runs `iterations` rounds.
            int substeps = iterations;
            float h = dt / substeps;
            Vector3 gravityMove = gravity * (h * h);
            float keep = substeps == 1 ? damping : MathF.Pow(damping, 1f / substeps);
            float keepOnFloor = MathF.Pow(1f - FloorFriction, 1f / substeps);
            float floorY = box.Min.Y + FloorContactSlop;
            float cd2 = contactDistance * contactDistance;

            // Pinned joints moved by the caller since the last Step travel there in even parts over the substeps.
            for (int r = 0; r < ropeCount; r++)
            {
                Rope rope = ropes[r];
                if (rope == null) continue;
                Vector3[] p = rope.Pos, q = rope.Prev, target = rope.PinTarget;
                bool[] pin = rope.Pinned;
                for (int i = 0; i < p.Length; i++)
                {
                    if (!pin[i]) continue;
                    target[i] = p[i];
                    if (!Finite(q[i])) q[i] = p[i];
                }
            }

            for (int sub = 0; sub < substeps; sub++)
            {
                bool last = sub == substeps - 1;
                float f = (sub + 1) / (float)substeps;

                // Integrate free joints; place pinned joints on their path.
                for (int r = 0; r < ropeCount; r++)
                {
                    Rope rope = ropes[r];
                    if (rope == null) continue;
                    Vector3[] p = rope.Pos, q = rope.Prev, target = rope.PinTarget;
                    Vector3[] subPrev = rope.SubPrev;
                    bool[] pin = rope.Pinned;
                    float maxMove = rope.Spacing * MaxStepInSpacings / substeps;
                    float maxMove2 = maxMove * maxMove;
                    for (int i = 0; i < p.Length; i++)
                    {
                        if (pin[i])
                        {
                            p[i] = last ? target[i] : q[i] + (target[i] - q[i]) * f;
                            continue;
                        }
                        Vector3 cur = p[i];
                        Vector3 v = (cur - subPrev[i]) * keep;
                        if (cur.Y <= floorY)
                        {
                            v.X *= keepOnFloor;
                            v.Z *= keepOnFloor;
                        }
                        float v2 = v.LengthSquared();
                        if (v2 > maxMove2) v *= maxMove / MathF.Sqrt(v2);
                        subPrev[i] = cur;
                        p[i] = cur + v + gravityMove;
                    }
                }

                // Distance constraints: a forward and a backward sweep (cheap next to the contacts).
                for (int r = 0; r < ropeCount; r++)
                {
                    Rope rope = ropes[r];
                    if (rope == null) continue;
                    Vector3[] p = rope.Pos;
                    bool[] pin = rope.Pinned;
                    float rest = rope.Spacing;
                    int segs = p.Length - 1;
                    for (int sweep = 0; sweep < DistanceSweepPairs; sweep++)
                    {
                        for (int i = 0; i < segs; i++) SolveDistance(p, pin, i, i + 1, rest);
                        for (int i = segs - 1; i >= 0; i--) SolveDistance(p, pin, i, i + 1, rest);
                    }
                }

                // Segment-segment contacts (sweep-and-prune broadphase on x, then AABB, then closest points).
                // Contacts run on every ContactEvery-th substep (always on the last one), which halves their cost;
                // the candidate list is rebuilt on every PairRebuildEvery-th substep.
                if (contactDistance > 0f)
                {
                    if (sub % PairRebuildEvery == 0) BuildPairs(ropes, contactDistance);
                    if (last || sub % ContactEvery == ContactEvery - 1) SolvePairs(ropes, contactDistance, cd2);
                }

                // Box clamp of free joints (last, so free joints always end inside).
                for (int r = 0; r < ropeCount; r++)
                {
                    Rope rope = ropes[r];
                    if (rope == null) continue;
                    Vector3[] p = rope.Pos;
                    bool[] pin = rope.Pinned;
                    int clampEnd = p.Length - Math.Max(0, rope.BoxFreeTail);
                    for (int i = 0; i < clampEnd; i++)
                    {
                        if (pin[i]) continue;
                        p[i] = Vector3.Min(Vector3.Max(p[i], box.Min), box.Max);
                    }
                }
            }

            // Prev = Pos for every joint, so a later MovePinned travels from here. Pinned joints hand their last
            // substep's motion to SubPrev, so an unpinned plug carries only that velocity.
            // Free joints: repair anything non-finite (cannot normally happen) so NaN never spreads.
            for (int r = 0; r < ropeCount; r++)
            {
                Rope rope = ropes[r];
                if (rope == null) continue;
                Vector3[] p = rope.Pos, q = rope.Prev;
                bool[] pin = rope.Pinned;
                for (int i = 0; i < p.Length; i++)
                {
                    if (pin[i])
                    {
                        // Velocity if unpinned later = its motion over the last substep.
                        rope.SubPrev[i] = p[i] - (p[i] - q[i]) / substeps;
                        q[i] = p[i];
                        continue;
                    }
                    if (!Finite(p[i]))
                    {
                        Vector3 safe = Finite(rope.SubPrev[i]) ? rope.SubPrev[i] : (box.Min + box.Max) * 0.5f;
                        p[i] = safe;
                        rope.SubPrev[i] = safe;
                    }
                    else if (!Finite(rope.SubPrev[i])) rope.SubPrev[i] = p[i];
                    q[i] = p[i];
                }
            }
        }

        static void SolveDistance(Vector3[] p, bool[] pin, int i, int j, float rest)
        {
            float wi = pin[i] ? 0f : 1f, wj = pin[j] ? 0f : 1f;
            float w = wi + wj;
            if (w <= 0f) return;
            Vector3 d = p[j] - p[i];
            float len = d.Length();
            if (len < 1e-9f) return;
            float k = (len - rest) / (len * w);
            if (wi > 0f) p[i] += d * (k * wi);
            if (wj > 0f) p[j] -= d * (k * wj);
        }

        static void SolveContact(Vector3[] pa, bool[] pinA, int i, Vector3[] pb, bool[] pinB, int j,
                                 float contactDistance, float cd2)
        {
            float w1 = pinA[i] ? 0f : 1f, w2 = pinA[i + 1] ? 0f : 1f;
            float w3 = pinB[j] ? 0f : 1f, w4 = pinB[j + 1] ? 0f : 1f;
            if (w1 + w2 + w3 + w4 <= 0f) return;

            Vector3 p1 = pa[i], q1 = pa[i + 1], p2 = pb[j], q2 = pb[j + 1];
            Vector3 d1 = q1 - p1, d2 = q2 - p2;
            ClosestSegmentSegment(p1, d1, p2, d2, out float s, out float t);
            Vector3 n = (p2 + d2 * t) - (p1 + d1 * s);
            float dist2 = n.LengthSquared();
            if (dist2 >= cd2) return;

            float dist = MathF.Sqrt(dist2);
            if (dist > 1e-7f) n /= dist;
            else
            {
                // Touching centrelines: any direction perpendicular to the segments will do.
                n = Vector3.Cross(d1, d2);
                if (n.LengthSquared() < 1e-14f) n = Vector3.Cross(d1, Vector3.UnitY);
                if (n.LengthSquared() < 1e-14f) n = Vector3.Cross(d1, Vector3.UnitX);
                float nl = n.Length();
                if (nl < 1e-9f) return;
                n /= nl;
                dist = 0f;
            }

            float a1 = 1f - s, a2 = s, b1 = 1f - t, b2 = t;
            float denom = w1 * a1 * a1 + w2 * a2 * a2 + w3 * b1 * b1 + w4 * b2 * b2;
            // Floor the denominator: when the contact sits at a pinned joint (weight factor of the free joint
            // near 0), exact PBD would push the free joint by penetration / s, i.e. metres. Floored, no joint
            // moves more than 4 x the penetration per contact; the remaining iterations do the rest.
            if (denom < MinContactDenominator) denom = MinContactDenominator;
            float lambda = (contactDistance - dist) / denom;
            if (w1 > 0f) pa[i] = p1 - n * (lambda * a1);
            if (w2 > 0f) pa[i + 1] = q1 - n * (lambda * a2);
            if (w3 > 0f) pb[j] = p2 + n * (lambda * b1);
            if (w4 > 0f) pb[j + 1] = q2 + n * (lambda * b2);
        }

        /// <summary>Closest points of segments p1 + s*d1 and p2 + t*d2, s and t in 0..1 (Ericson 5.1.9).</summary>
        static void ClosestSegmentSegment(Vector3 p1, Vector3 d1, Vector3 p2, Vector3 d2, out float s, out float t)
        {
            const float Eps = 1e-12f;
            Vector3 r = p1 - p2;
            float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r);
            if (a <= Eps && e <= Eps) { s = 0f; t = 0f; return; }
            if (a <= Eps) { s = 0f; t = Clamp01(f / e); return; }
            float c = Vector3.Dot(d1, r);
            if (e <= Eps) { t = 0f; s = Clamp01(-c / a); return; }
            float b = Vector3.Dot(d1, d2);
            float denom = a * e - b * b;
            s = denom > 1e-6f * a * e ? Clamp01((b * f - c * e) / denom) : 0f;
            t = (b * s + f) / e;
            if (t < 0f) { t = 0f; s = Clamp01(-c / a); }
            else if (t > 1f) { t = 1f; s = Clamp01((b - c) / a); }
        }

        static float Clamp01(float x) => x < 0f ? 0f : (x > 1f ? 1f : (x >= 0f ? x : 0f));

        static bool Finite(Vector3 v) => Finite(v.X) && Finite(v.Y) && Finite(v.Z);
        static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);
    }
}
