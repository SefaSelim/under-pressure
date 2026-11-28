// 2026-11-28, v0.9-power-notes. EditMode tests for the Unity-free rope solver (RopeSim) used by the helm wire cabinet.
// Sizes match the cabinet cables: 29 joints, spacing 0.03429 m, contact distance 0.024 m, cabinet box.
using System;
using System.Collections.Generic;
using System.Numerics;
using NUnit.Framework;
using UnderPressure.Wire.Logic;

namespace UnderPressure.Wire.Tests
{
    public class RopeSimTests
    {
        const int Joints = 29;
        const float Spacing = 0.03429f;
        const float Contact = 0.024f;
        const float Dt = 1f / 30f;
        const int Iterations = 12;
        const float Damping = 0.98f;
        static readonly Vector3 Gravity = new Vector3(0f, -9.81f, 0f);

        static RopeBox CabinetBox => new RopeBox
        {
            Min = new Vector3(-0.43f, 0.171f, 3.955f),
            Max = new Vector3(0.30f, 0.64f, 4.15f),
        };

        static Rope Line(Vector3 start, Vector3 direction, int count = Joints)
        {
            Vector3 dir = Vector3.Normalize(direction);
            var joints = new Vector3[count];
            for (int i = 0; i < count; i++) joints[i] = start + dir * (Spacing * i);
            return new Rope(joints, Spacing);
        }

        /// <summary>A rope laid along straight runs (direction, segment count), last run cut or padded to 28 segments.
        /// The cabinet is 0.73 m wide and the cable 0.96 m long, so cabinet ropes need a bend.</summary>
        static Rope Path(Vector3 start, params (Vector3 dir, int segs)[] runs)
        {
            var joints = new Vector3[Joints];
            joints[0] = start;
            int k = 1, run = 0, used = 0;
            while (k < Joints)
            {
                if (run < runs.Length - 1 && used >= runs[run].segs) { run++; used = 0; }
                joints[k] = joints[k - 1] + Vector3.Normalize(runs[run].dir) * Spacing;
                used++;
                k++;
            }
            return new Rope(joints, Spacing);
        }

        /// <summary>Along +x, down, then along +x again: fits the cabinet when start.y is 0.50 or more.</summary>
        static Rope Hook(Vector3 start) =>
            Path(start, (Vector3.UnitX, 16), (-Vector3.UnitY, 8), (Vector3.UnitX, 4));

        /// <summary>On one level: along +x, toward +z, back along -x.</summary>
        static Rope Flat(Vector3 start) =>
            Path(start, (Vector3.UnitX, 18), (Vector3.UnitZ, 3), (-Vector3.UnitX, 7));

        /// <summary>The caller's reach limit for a held plug: at most 27 x spacing x 0.95 from joint 1.</summary>
        static Vector3 HeldPlug(Rope rope, Vector3 wanted)
        {
            Vector3 from = rope.Pos[1];
            Vector3 d = wanted - from;
            float max = 27f * Spacing * 0.95f;
            float len = d.Length();
            return len > max ? from + d * (max / len) : wanted;
        }

        static void PinGland(Rope rope)
        {
            rope.Pin(0, rope.Pos[0]);
            rope.Pin(1, rope.Pos[1]);
        }

        static void Run(IReadOnlyList<Rope> ropes, RopeBox box, int steps, float contact = Contact)
        {
            for (int s = 0; s < steps; s++) RopeSim.Step(ropes, Dt, Gravity, box, Iterations, contact, Damping);
        }

        static bool Finite(Vector3 v) =>
            !float.IsNaN(v.X) && !float.IsNaN(v.Y) && !float.IsNaN(v.Z) &&
            !float.IsInfinity(v.X) && !float.IsInfinity(v.Y) && !float.IsInfinity(v.Z);

        static bool Inside(Vector3 p, RopeBox box) =>
            p.X >= box.Min.X && p.X <= box.Max.X &&
            p.Y >= box.Min.Y && p.Y <= box.Max.Y &&
            p.Z >= box.Min.Z && p.Z <= box.Max.Z;

        static float SegmentDistance(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
        {
            // Closest points by alternating projection, refined until stable; independent of the solver's routine.
            Vector3 d1 = q1 - p1, d2 = q2 - p2;
            float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2);
            float s = 0.5f, t = 0.5f;
            for (int k = 0; k < 64; k++)
            {
                Vector3 x = p1 + d1 * s;
                t = e > 1e-12f ? Math.Clamp(Vector3.Dot(x - p2, d2) / e, 0f, 1f) : 0f;
                Vector3 y = p2 + d2 * t;
                s = a > 1e-12f ? Math.Clamp(Vector3.Dot(y - p1, d1) / a, 0f, 1f) : 0f;
            }
            float best = Vector3.Distance(p1 + d1 * s, p2 + d2 * t);
            // Endpoint checks guard against a slow alternating-projection corner case.
            best = MathF.Min(best, PointSegment(p1, p2, d2, e));
            best = MathF.Min(best, PointSegment(q1, p2, d2, e));
            best = MathF.Min(best, PointSegment(p2, p1, d1, a));
            best = MathF.Min(best, PointSegment(q2, p1, d1, a));
            return best;
        }

        static float PointSegment(Vector3 x, Vector3 p, Vector3 d, float dd)
        {
            float u = dd > 1e-12f ? Math.Clamp(Vector3.Dot(x - p, d) / dd, 0f, 1f) : 0f;
            return Vector3.Distance(x, p + d * u);
        }

        /// <summary>Smallest distance between segments that the solver keeps apart (other ropes, and |i-j| > 2).</summary>
        static float MinContactDistance(IReadOnlyList<Rope> ropes)
        {
            float best = float.MaxValue;
            for (int a = 0; a < ropes.Count; a++)
            for (int b = a; b < ropes.Count; b++)
            {
                Vector3[] pa = ropes[a].Pos, pb = ropes[b].Pos;
                for (int i = 0; i < pa.Length - 1; i++)
                for (int j = a == b ? i + 3 : 0; j < pb.Length - 1; j++)
                {
                    if (ropes[a].Pinned[i] && ropes[a].Pinned[i + 1] && ropes[b].Pinned[j] && ropes[b].Pinned[j + 1]) continue;
                    float d = SegmentDistance(pa[i], pa[i + 1], pb[j], pb[j + 1]);
                    if (d < best) best = d;
                }
            }
            return best;
        }

        static float MaxSpeed(Rope rope, Vector3[] before, float dt)
        {
            float max = 0f;
            for (int i = 0; i < rope.Count; i++)
                max = MathF.Max(max, Vector3.Distance(rope.Pos[i], before[i]) / dt);
            return max;
        }

        [Test]
        public void Constructor_CopiesJoints_AndStartsAtRest()
        {
            var joints = new Vector3[Joints];
            for (int i = 0; i < Joints; i++) joints[i] = new Vector3(i * Spacing, 0.4f, 4.05f);
            var rope = new Rope(joints, Spacing);
            joints[3] = new Vector3(9f, 9f, 9f);

            Assert.That(rope.Count, Is.EqualTo(Joints));
            Assert.That(rope.Spacing, Is.EqualTo(Spacing));
            Assert.That(rope.Pos[3].X, Is.EqualTo(3 * Spacing).Within(1e-6f));
            Assert.That(rope.Pinned[3], Is.False);
        }

        [Test]
        public void HangingRope_Settles_SegmentLengthsWithinFivePercent()
        {
            var tall = new RopeBox { Min = new Vector3(-3f, -3f, -3f), Max = new Vector3(3f, 3f, 3f) };
            var rope = Line(new Vector3(0f, 1f, 0f), Vector3.UnitX);
            PinGland(rope);
            var ropes = new[] { rope };

            Run(ropes, tall, 600);
            var before = (Vector3[])rope.Pos.Clone();
            Run(ropes, tall, 1);

            for (int i = 0; i < rope.Count - 1; i++)
            {
                float len = Vector3.Distance(rope.Pos[i], rope.Pos[i + 1]);
                Assert.That(len, Is.EqualTo(Spacing).Within(Spacing * 0.05f), $"segment {i} length {len:F5}");
            }
            Assert.That(rope.Pos[Joints - 1].Y, Is.LessThan(rope.Pos[1].Y - 0.5f * Spacing * (Joints - 2)), "rope hangs down");
            Assert.That(MaxSpeed(rope, before, Dt), Is.LessThan(0.02f), "rope has come to rest");
        }

        [Test]
        public void TwoRopesDroppedAcross_EndApart_AtLeastNinetyPercentOfContactDistance()
        {
            var box = CabinetBox;
            var lower = Flat(new Vector3(-0.40f, 0.25f, 4.02f));
            var upper = Path(new Vector3(-0.40f, 0.30f, 3.965f), (new Vector3(1f, 0f, 0.25f), 20), (-Vector3.UnitX, 8));
            var ropes = new[] { lower, upper };

            Run(ropes, box, 600);

            float min = MinContactDistance(ropes);
            Assert.That(min, Is.GreaterThanOrEqualTo(0.9f * Contact), $"closest segments {min:F4} m");
            Assert.That(min, Is.LessThan(1.5f * Contact), $"ropes should lie on each other (closest {min:F4} m)");
            bool rodeOver = false;
            foreach (var rope in ropes)
                for (int i = 0; i < rope.Count; i++)
                    if (rope.Pos[i].Y > box.Min.Y + 0.5f * Contact) rodeOver = true;
            Assert.That(rodeOver, Is.True, "one rope rides over the other where they cross");
        }

        [Test]
        public void RopeFoldedOnItself_NonNeighbourSegmentsStayApart()
        {
            // A hairpin: the second half starts right above the first half and falls onto it.
            var joints = new Vector3[Joints];
            int half = Joints / 2;
            for (int i = 0; i < Joints; i++)
            {
                float x = i <= half ? -0.40f + i * Spacing : -0.40f + (2 * half - i) * Spacing;
                float y = i <= half ? 0.20f : 0.20f + 0.03f;
                joints[i] = new Vector3(x, y, 4.05f);
            }
            // Keep the turn joint consistent with the spacing.
            var rope = new Rope(joints, Spacing);
            var ropes = new[] { rope };

            Run(ropes, CabinetBox, 600);

            float min = MinContactDistance(ropes);
            Assert.That(min, Is.GreaterThanOrEqualTo(0.9f * Contact), $"closest non-neighbour segments {min:F4} m");
        }

        [Test]
        public void FreeJoints_StayInsideTheBox_WhilePlugsAreDragged()
        {
            var box = CabinetBox;
            var ropes = new Rope[4];
            for (int r = 0; r < 4; r++)
            {
                ropes[r] = Hook(new Vector3(-0.40f, 0.60f - 0.03f * r, 3.98f + 0.05f * r));
                PinGland(ropes[r]);
                ropes[r].Pin(Joints - 1, ropes[r].Pos[Joints - 1]);
            }

            for (int s = 0; s < 900; s++)
            {
                float t = s * Dt;
                for (int r = 0; r < 4; r++)
                {
                    var target = new Vector3(-0.1f + 0.35f * MathF.Sin(1.3f * t + r), 0.40f + 0.20f * MathF.Cos(2.1f * t + r), 3.98f);
                    ropes[r].MovePinned(Joints - 1, target);
                }
                RopeSim.Step(ropes, Dt, Gravity, box, Iterations, Contact, Damping);

                for (int r = 0; r < 4; r++)
                for (int i = 0; i < Joints; i++)
                {
                    if (ropes[r].Pinned[i]) continue;
                    if (!Inside(ropes[r].Pos[i], box)) Assert.Fail($"step {s} rope {r} joint {i} at {ropes[r].Pos[i]}");
                }
            }
        }

        [Test]
        public void PinnedEndMovedFast_TwoThousandSteps_NoNaN()
        {
            var box = CabinetBox;
            var a = Hook(new Vector3(-0.40f, 0.55f, 4.00f));
            var b = Hook(new Vector3(-0.40f, 0.58f, 4.10f));
            PinGland(a);
            PinGland(b);
            a.Pin(Joints - 1, a.Pos[Joints - 1]);
            var ropes = new[] { a, b };

            for (int s = 0; s < 2000; s++)
            {
                // About 6 m/s, and every few seconds far beyond the rope's reach and outside the box.
                float t = s * Dt;
                float reach = (s / 150) % 2 == 0 ? 0.5f : 2.0f;
                a.MovePinned(Joints - 1, new Vector3(reach * MathF.Cos(12f * t), 0.4f + reach * MathF.Sin(12f * t), 3.92f));
                RopeSim.Step(ropes, Dt, Gravity, box, Iterations, Contact, Damping);

                foreach (var rope in ropes)
                for (int i = 0; i < rope.Count; i++)
                    if (!Finite(rope.Pos[i])) Assert.Fail($"step {s} joint {i} is {rope.Pos[i]}");
            }

            // Let go: the plug flies with its last step's motion only, then settles inside the box.
            a.Unpin(Joints - 1);
            Run(ropes, box, 300);
            var before = (Vector3[])a.Pos.Clone();
            Run(ropes, box, 1);
            for (int i = 2; i < a.Count; i++) Assert.That(Inside(a.Pos[i], box), Is.True, $"joint {i} after release");
            Assert.That(MaxSpeed(a, before, Dt), Is.LessThan(0.05f), "released rope comes to rest");
        }

        [Test]
        public void PinnedJoints_NeverMove_EvenOutsideTheBoxAndUnderContact()
        {
            var box = CabinetBox;
            // Rope a: fully pinned beyond the front of the box (z 3.92, like a plugged end) and inside it.
            var a = Line(new Vector3(-0.40f, 0.30f, 3.92f), Vector3.UnitX);
            for (int i = 0; i < a.Count; i++) a.Pin(i, a.Pos[i] + new Vector3(0f, 0f, i % 2 == 0 ? 0f : 0.06f));
            // Rope b falls right onto it.
            var b = Hook(new Vector3(-0.40f, 0.62f, 3.96f));
            PinGland(b);
            var ropes = new[] { a, b };
            var pinnedA = (Vector3[])a.Pos.Clone();
            Vector3 gland0 = b.Pos[0], gland1 = b.Pos[1];

            int touching = 0;
            for (int s = 0; s < 300; s++)
            {
                RopeSim.Step(ropes, Dt, Gravity, box, Iterations, Contact, Damping);
                if (s % 10 == 9 && MinContactDistance(ropes) < 1.2f * Contact) touching++;
                for (int i = 0; i < a.Count; i++)
                    if (a.Pos[i] != pinnedA[i]) Assert.Fail($"step {s} pinned joint {i} moved to {a.Pos[i]}");
                if (b.Pos[0] != gland0 || b.Pos[1] != gland1) Assert.Fail($"step {s} gland joints moved");
            }
            Assert.That(touching, Is.GreaterThan(0), "rope b should press on the pinned rope");
        }

        [Test]
        public void PlugAtSocketOutsideBox_SettlesWithoutJitter()
        {
            var box = CabinetBox;
            var rope = Hook(new Vector3(-0.40f, 0.55f, 4.05f));
            PinGland(rope);
            var ropes = new[] { rope };
            Run(ropes, box, 200);

            // Plug into a socket: the plug joint sits at z 3.92, in front of the free box; the caller also pins
            // joint 27 behind it along the socket's insertion axis (+z here).
            var plug = new Vector3(0.10f, 0.45f, 3.92f);
            rope.Pin(Joints - 1, plug);
            rope.Pin(Joints - 2, plug + Vector3.UnitZ * Spacing);
            Run(ropes, box, 600);
            var before = (Vector3[])rope.Pos.Clone();
            Run(ropes, box, 1);

            Assert.That(MaxSpeed(rope, before, Dt), Is.LessThan(0.02f), "no jitter at the socket");
            for (int i = 0; i < rope.Count - 1; i++)
            {
                float len = Vector3.Distance(rope.Pos[i], rope.Pos[i + 1]);
                Assert.That(len, Is.EqualTo(Spacing).Within(Spacing * 0.05f), $"segment {i} length {len:F5}");
            }
        }

        [Test]
        public void SpareCableOnFloor_ExtendsWhenPlugIsPulled()
        {
            var box = CabinetBox;
            var rope = Flat(new Vector3(-0.40f, 0.22f, 4.02f));
            PinGland(rope);
            rope.Pin(Joints - 1, rope.Pos[Joints - 1]);
            var ropes = new[] { rope };
            Run(ropes, box, 100);

            // Drag the plug toward a far socket at 1 m/s on the front plane, as the caller does: joint 27 pinned
            // behind the plug, the plug kept within 27 x spacing x 0.95 of joint 1.
            Vector3 start = rope.Pos[Joints - 1];
            // Far corner of the cabinet (a free joint cannot pass x 0.30, so the goal stays inside the box).
            var goal = new Vector3(0.28f, 0.63f, 3.98f);
            int steps = (int)MathF.Ceiling(Vector3.Distance(start, goal) / (1f * Dt));
            float worst = 0f;
            for (int s = 1; s <= steps + 60; s++)
            {
                Vector3 plug = HeldPlug(rope, Vector3.Lerp(start, goal, MathF.Min(1f, s / (float)steps)));
                rope.MovePinned(Joints - 1, plug);
                rope.MovePinned(Joints - 2, plug + Vector3.UnitZ * Spacing);
                RopeSim.Step(ropes, Dt, Gravity, box, Iterations, Contact, Damping);
                for (int i = 0; i < rope.Count - 1; i++)
                    worst = MathF.Max(worst, Vector3.Distance(rope.Pos[i], rope.Pos[i + 1]) / Spacing - 1f);
            }
            Assert.That(worst, Is.LessThan(0.10f), $"worst stretch while pulling {worst:P1}");
            for (int i = 0; i < rope.Count - 1; i++)
            {
                float len = Vector3.Distance(rope.Pos[i], rope.Pos[i + 1]);
                Assert.That(len, Is.EqualTo(Spacing).Within(Spacing * 0.05f), $"segment {i} length {len:F5} after the pull");
            }
        }

        [Test]
        public void RopeOnFloor_ComesToRest()
        {
            var box = CabinetBox;
            var rope = Flat(new Vector3(-0.40f, 0.172f, 4.02f));
            // A sideways shove: the floor friction must stop it.
            for (int i = 0; i < rope.Count; i++) rope.Pos[i] += new Vector3(0.01f, 0f, 0.004f);
            var ropes = new[] { rope };

            Run(ropes, box, 120);
            var before = (Vector3[])rope.Pos.Clone();
            Run(ropes, box, 1);
            Assert.That(MaxSpeed(rope, before, Dt), Is.LessThan(0.005f), "rope resting on the floor");
        }
            [Test]
        public void BoxFreeTail_LetsTheLastJointsReachAPlugOutsideTheBox_WithoutStretch()
        {
            // A plug at a socket outside the free box (main-session fix, 2026-11-28): with the tail exempt the
            // cable reaches it; the rest of the rope still stays inside.
            RopeBox box = new RopeBox { Min = new Vector3(-0.5f, 0f, 0f), Max = new Vector3(0.3f, 0.5f, 0.2f) };
            Rope rope = Line(new Vector3(-0.45f, 0.3f, 0.1f), Vector3.UnitX);
            rope.Pin(0, rope.Pos[0]);
            rope.Pin(1, rope.Pos[1]);
            Vector3 plug = new Vector3(0.4f, 0.3f, -0.03f); // beyond Max.X and below Min.Z
            rope.Pin(Joints - 1, plug);
            rope.Pin(Joints - 2, plug - new Vector3(Spacing, 0f, 0f)); // the cable leaves the plug straight
            rope.BoxFreeTail = 6;
            var ropes = new List<Rope> { rope };
            Run(ropes, box, 240);
            for (int i = 0; i < Joints - 1; i++)
            {
                float len = Vector3.Distance(rope.Pos[i], rope.Pos[i + 1]);
                Assert.That(len, Is.EqualTo(Spacing).Within(Spacing * 0.08f), $"segment {i} length {len:F5}");
            }
            for (int i = 2; i < Joints - 6; i++)
                Assert.That(rope.Pos[i].X <= box.Max.X + 1e-4f && rope.Pos[i].Z >= box.Min.Z - 1e-4f, Is.True, $"joint {i} left the box");
        }
    }
}
