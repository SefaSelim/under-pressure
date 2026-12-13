using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The foam that sticks where the jet lands (MAIN_GDD › Yangın söndürme): small round lumps that puff up, pile on one
    /// another, slide down walls, spread on the deck and shrink away after some seconds. One pool for the whole boat,
    /// drawn instanced: no objects, no colliders, nothing networked (each peer lands its own from the same jet).
    /// </summary>
    /// <remarks>
    /// A lump always lies on something seen (<see cref="FoamSurface"/>): it is smaller on a thin pipe or an edge, stops
    /// sliding where its wall ends, and comes down when the foam under it melts. A settled lump is worked out again only
    /// now and then; far ones are drawn with fewer triangles, and none when they are out of sight.
    /// </remarks>
    public sealed class FoamBlobs
    {
        const float PuffSeconds = 0.12f;
        const float ShrinkShare = 0.22f;   // the last part of the life
        const float FreshSeconds = 0.6f;   // every frame while it puffs up ...
        const int SettledFrames = 5;       // ... then one frame in this many
        const float CheckSeconds = 0.35f;  // what lies under it
        const float FarSqr = 4f * 4f;      // coarse lumps beyond this, metres squared
        const int Shapes = 3;

        struct Blob
        {
            public Vector3 at, normal;        // where it touches the surface
            public Quaternion turn;
            public float radius, shownRadius, born, life;
            public float most;                // no bigger than what carries it
            public float lift, liftAim;       // on other foam
            public float stepped, nextCheck;
            public bool slides;
            public int mesh;
            public Matrix4x4 drawn;
            public bool visible;
        }

        struct Pending
        {
            public float when, radius;
            public Vector3 at, normal;
        }

        static readonly Unity.Profiling.ProfilerMarker DrawMarker = new Unity.Profiling.ProfilerMarker("Foam.Lumps");
        readonly FireExtinguisherConfig cfg;
        readonly Blob[] blobs;
        readonly List<Pending> pending = new List<Pending>(256);
        readonly FoamSurface surface;
        readonly Mesh[] meshes = new Mesh[Shapes * 2];   // near ones, then the same shapes for far away
        readonly Matrix4x4[][] matrices = new Matrix4x4[Shapes * 2][];
        readonly int[] counts = new int[Shapes * 2];
        int next, alive;

        /// <summary>A lump has just landed here (for its wet little sound).</summary>
        public event System.Action<Vector3> Landed;

        /// <summary>The boat as it is seen; null or not ready: the simple colliders.</summary>
        public FoamSurface Surface => surface != null && surface.Ready ? surface : null;

        public FoamBlobs(FireExtinguisherConfig config, FoamSurface seen)
        {
            cfg = config;
            surface = seen;
            blobs = new Blob[Mathf.Max(8, cfg.blobMax)];
            for (int i = 0; i < meshes.Length; i++)
            {
                meshes[i] = MakeLump(i % Shapes, i >= Shapes);
                matrices[i] = new Matrix4x4[blobs.Length];
            }
        }

        /// <summary>Foam will land here in <paramref name="delay"/> seconds (the time the jet needs to get there).</summary>
        public void Land(Vector3 at, Vector3 normal, float delay, float size)
        {
            if (pending.Count >= 256)
                return;
            pending.Add(new Pending
            {
                when = Time.time + delay, at = at, normal = normal,
                radius = Random.Range(cfg.blobRadius.x, cfg.blobRadius.y) * size,
            });
        }

        void Stick(in Pending p)
        {
            float now = Time.time;
            // On fresh foam: it feeds the lump that is already there, or sits on the pile.
            int under = 0;
            Vector3 push = Vector3.zero;
            for (int i = 0; i < blobs.Length; i++)
            {
                ref Blob b = ref blobs[i];
                if (b.life <= 0f || now - b.born > b.life * (1f - ShrinkShare))
                    continue;
                Vector3 off = Vector3.ProjectOnPlane(p.at - b.at, p.normal);
                float near = off.sqrMagnitude, r2 = b.radius * b.radius;
                if (near > r2 * 1.2f || Vector3.Dot(b.normal, p.normal) < 0.7f)
                    continue;
                under++;
                push += off;
                if (near > r2 * 0.3f || b.radius >= b.most * 0.97f)
                    continue;
                float volume = b.radius * b.radius * b.radius + p.radius * p.radius * p.radius;
                b.radius = Mathf.Min(b.most, Mathf.Pow(volume, 1f / 3f) + 0.003f);
                Landed?.Invoke(p.at);
                return;
            }
            // A pile: the new lump slips outward and lies higher, so the foam swells up instead of making one ball.
            Vector3 slip = Vector3.ProjectOnPlane(push.normalized + Random.insideUnitSphere * 0.8f, p.normal) * (p.radius * Mathf.Min(under, 4) * 0.12f);
            Vector3 at = p.at, normal = p.normal;
            float radius = p.radius, foot = 1f;
            FoamSurface seen = Surface;
            if (seen != null)
            {
                if (seen.Under(at + slip, normal, 0.03f, out RaycastHit hit) && Vector3.Dot(hit.normal, normal) > 0.5f)
                {
                    at = hit.point;
                    normal = hit.normal;
                }
                foot = Mathf.Lerp(0.5f, 1f, Footing(seen, at, normal, radius));
                radius *= foot;
            }
            else
                at += slip;
            float lift = Lift(radius, under);
            blobs[next] = new Blob
            {
                at = at, normal = normal, radius = radius, shownRadius = radius, most = cfg.blobRadiusMax * foot, born = now, stepped = now,
                life = Random.Range(cfg.blobSeconds.x, cfg.blobSeconds.y),
                turn = Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.up),
                mesh = Random.Range(0, Shapes), lift = lift, liftAim = lift, slides = true,
                nextCheck = now + Random.Range(0.5f, 1f) * CheckSeconds,
            };
            next = (next + 1) % blobs.Length;   // the oldest one makes room
            Landed?.Invoke(p.at);
        }

        static float Lift(float radius, int under) => radius * Mathf.Min(under, 8) * 0.26f;

        // How much of the lump's foot lies on something, 0..1: little on a rail or at an edge.
        static float Footing(FoamSurface seen, Vector3 at, Vector3 normal, float radius)
        {
            Vector3 side = Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? Vector3.up : Vector3.right).normalized * (radius * 0.6f);
            Vector3 up = Vector3.Cross(normal, side);
            int held = 0;
            if (seen.Under(at + side, normal, radius, out _)) held++;
            if (seen.Under(at - side, normal, radius, out _)) held++;
            if (seen.Under(at + up, normal, radius, out _)) held++;
            if (seen.Under(at - up, normal, radius, out _)) held++;
            return held * 0.25f;
        }

        // Foam under it melts: it comes down. Its wall ends: it stops there instead of sliding on through the air.
        void Check(ref Blob b, float now)
        {
            b.nextCheck = now + CheckSeconds;
            if (b.liftAim > 0f)
            {
                int under = 0;
                for (int i = 0; i < blobs.Length && under < 8; i++)
                {
                    ref Blob o = ref blobs[i];
                    if (o.life > 0f && o.born < b.born && now - o.born < o.life * (1f - ShrinkShare * 0.5f)
                        && (o.at - b.at).sqrMagnitude < o.radius * o.radius * 1.3f)
                        under++;
                }
                b.liftAim = Mathf.Min(b.liftAim, Lift(b.radius, under));
            }
            FoamSurface seen = Surface;
            if (!b.slides || seen == null)
                return;
            if (seen.Under(b.at + Vector3.ProjectOnPlane(Vector3.down, b.normal) * 0.01f, b.normal, 0.02f, out RaycastHit hit)
                && Vector3.Dot(hit.normal, b.normal) > 0.5f)
                b.at += b.normal * Vector3.Dot(hit.point - b.at, b.normal);
            else
                b.slides = false;
        }

        /// <param name="eye">The camera: far lumps get fewer triangles.</param>
        public void StepAndDraw(Vector3 eye)
        {
            using var scope = DrawMarker.Auto();
            float now = Time.time;
            for (int i = pending.Count - 1; i >= 0; i--)
                if (now >= pending[i].when)
                {
                    Stick(pending[i]);
                    pending.RemoveAt(i);
                    alive = blobs.Length;
                }
            if (alive == 0)
                return;   // nothing on the boat

            System.Array.Clear(counts, 0, counts.Length);
            alive = 0;
            Vector3 low = Vector3.positiveInfinity, high = Vector3.negativeInfinity;
            int turn = Time.frameCount;
            for (int i = 0; i < blobs.Length; i++)
            {
                ref Blob b = ref blobs[i];
                if (b.life <= 0f)
                    continue;
                float age = now - b.born;
                if (age >= b.life)
                {
                    b.life = 0f;
                    continue;
                }
                alive++;
                if (age < FreshSeconds || (i + turn) % SettledFrames == 0)
                    Work(ref b, age, now);
                if (!b.visible)
                    continue;
                low = Vector3.Min(low, b.at);
                high = Vector3.Max(high, b.at);
                int m = (b.at - eye).sqrMagnitude > FarSqr ? b.mesh + Shapes : b.mesh;
                matrices[m][counts[m]++] = b.drawn;
            }

            if (cfg.blobMaterial == null || !SystemInfo.supportsInstancing)   // a host without a screen draws nothing
                return;
            var bounds = new Bounds();
            bounds.SetMinMax(low - Vector3.one * 0.3f, high + Vector3.one * 0.3f);
            var rp = new RenderParams(cfg.blobMaterial)
            {
                worldBounds = bounds,   // out of sight: not drawn at all
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = true,
                lightProbeUsage = LightProbeUsage.Off,
            };
            for (int m = 0; m < meshes.Length; m++)
                if (counts[m] > 0)
                    Graphics.RenderMeshInstanced(rp, meshes[m], 0, matrices[m], counts[m]);
        }

        void Work(ref Blob b, float age, float now)
        {
            float dt = now - b.stepped;
            b.stepped = now;
            if (now >= b.nextCheck)
                Check(ref b, now);
            float u = age / b.life;
            b.shownRadius = Mathf.Lerp(b.shownRadius, b.radius, 1f - Mathf.Exp(-9f * dt));
            b.lift = Mathf.Lerp(b.lift, b.liftAim, 1f - Mathf.Exp(-3f * dt));

            // Lands small, swells past its size, settles.
            float puff = age < PuffSeconds ? Mathf.Lerp(0.25f, 1.14f, age / PuffSeconds)
                       : 1f + 0.14f * Mathf.Exp(-(age - PuffSeconds) * 14f);
            float left = Mathf.Clamp01((1f - u) / ShrinkShare);
            float shrink = left * left * (3f - 2f * left);

            // On a wall it slides down, slower and slower; everywhere it sinks in and gets wider.
            if (b.slides)
            {
                float wall = Mathf.Clamp01(1f - Mathf.Abs(b.normal.y) * 1.4f);
                b.at += Vector3.ProjectOnPlane(Vector3.down, b.normal) * (cfg.blobSag * wall * Mathf.Exp(-age * 0.45f) * dt);
            }
            float sink = Mathf.SmoothStep(0f, 1f, u);
            float tall = Mathf.Lerp(0.78f, 0.4f, sink), wide = Mathf.Lerp(1f, 1.22f, sink);
            float r = b.shownRadius * puff * shrink;
            b.visible = r >= 0.002f;
            if (b.visible)
                b.drawn = Matrix4x4.TRS(b.at + b.normal * (b.lift * shrink), b.turn, new Vector3(r * wide, r * tall, r * wide));
        }

        public void Destroy()
        {
            foreach (Mesh m in meshes)
                if (m != null) Object.Destroy(m);
        }

        // A ball of foam with a few smaller bubbles grown into it, 1 m in radius, smooth-shaded (foam has no hard edges).
        // Coarse enough to show its corners at the rim, like the rest of the boat.
        // Closed underneath, so it also looks right around a thin pipe.
        static Mesh MakeLump(int seed, bool far)
        {
            int rings = far ? 4 : 8, sides = far ? 6 : 10;
            var r = new System.Random(71 + seed * 13);
            var bumps = new Vector4[6];
            for (int i = 0; i < bumps.Length; i++)
            {
                float a = (i + (float)r.NextDouble() * 0.7f) * Mathf.PI * 2f / bumps.Length;
                Vector3 d = new Vector3(Mathf.Cos(a), 0.15f + 0.9f * (float)r.NextDouble(), Mathf.Sin(a)).normalized;
                bumps[i] = new Vector4(d.x, d.y, d.z, 0.12f + 0.14f * (float)r.NextDouble());
            }
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uv = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= rings; i++)
                for (int s = 0; s <= sides; s++)
                {
                    float up = Mathf.Lerp(-Mathf.PI * 0.5f, Mathf.PI * 0.5f, i / (float)rings);
                    float a = (s + (i % 2) * 0.5f) * Mathf.PI * 2f / sides;
                    var d = new Vector3(Mathf.Cos(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(a) * Mathf.Cos(up));
                    float size = 0.86f;
                    foreach (Vector4 b in bumps)
                        size += b.w * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 0.98f, Vector3.Dot(d, b)));
                    verts.Add(d * size);
                    uv.Add(new Vector2(s * 2f / sides, i / (float)rings));
                    if (i == rings || s == sides)
                        continue;
                    int p = i * (sides + 1) + s, q = p + sides + 1;
                    if (i % 2 == 0) { tris.AddRange(new[] { p, q, p + 1, p + 1, q, q + 1 }); }
                    else { tris.AddRange(new[] { p, q, q + 1, p, q + 1, p + 1 }); }
                }
            var mesh = new Mesh { name = "FoamLump_" + seed + (far ? "_far" : "") };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            // One normal across the seam and the top.
            mesh.GetNormals(normals);
            for (int i = 0; i <= rings; i++)
            {
                int first = i * (sides + 1), last = first + sides;
                normals[first] = normals[last] = (normals[first] + normals[last]).normalized;
            }
            for (int s = 0; s <= sides; s++)
            {
                normals[s] = Vector3.down;
                normals[rings * (sides + 1) + s] = Vector3.up;
            }
            mesh.SetNormals(normals);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
