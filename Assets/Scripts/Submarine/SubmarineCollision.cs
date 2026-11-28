using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Keeps the submarine's hull out of the rocks and the sea floor, and inside the canyon
    /// (MAIN_GDD: Sürüş — kayalar denizaltıyı durdurur, kanyonun dışına çıkılamaz).
    /// </summary>
    /// <remarks>
    /// The world root is moved every frame, so its rocks are not given colliders in the game scene (hundreds of moving
    /// static colliders, and rocks that could push players). Instead a separate local physics scene holds a still copy
    /// of the environment's collision (one MeshCollider per rock and seabed mesh, at its pose relative to the world
    /// root, which is the submarine's simulation space; rocks as their convex hull, the sea floor as it is) and the hull. The hull is a stack of boxes measured from the
    /// submarine's renderers: the hull is cut into slices along its length, each slice gets one box for the body and
    /// one for whatever stands above it (the sail), so the boxes follow the bow and stern taper and cover every plate
    /// and window. Each step the hull is pushed out of every overlapping collider (<see cref="Physics.ComputePenetration"/>);
    /// if any overlap is left the caller falls back to the last pose that was clear, so the hull never ends up inside rock.
    /// The canyon's sides have gaps between the wall rocks; <see cref="CanyonLane"/> closes them.
    /// </remarks>
    public sealed class SubmarineCollision
    {
        public struct Result
        {
            public bool touching;
            /// <summary>Highest speed into a surface this step, m/s (0 when sliding along it).</summary>
            public float impactSpeed;
            /// <summary>Average push-out direction, simulation space.</summary>
            public Vector3 normal;
            /// <summary>Some overlap could not be removed (the caller keeps the previous pose).</summary>
            public bool blocked;
        }

        /// <summary>
        /// Overlap of the hull boxes the solver accepts, metres. Kept below the boxes' margin around the drawn hull
        /// (hullMargin), so the visible hull never touches rock; a little slack stops it locking up in tight corners.
        /// </summary>
        public const float Tolerance = 0.05f;

        const int Slices = 12;
        const float BodySplitY = 3.0f;   // renderers centred above this are the sail/tower

        Scene scene;
        PhysicsScene physics;
        readonly List<BoxCollider> hull = new List<BoxCollider>();
        readonly Collider[] hits = new Collider[128];
        Bounds hullBounds;
        public int ColliderCount { get; private set; }
        public bool Ready { get; private set; }
        public PhysicsScene Physics3D => physics;
        /// <summary>Half the hull's width (largest box), metres.</summary>
        public float HullHalfWidth => hullBounds.extents.x;
        public Bounds HullBounds => hullBounds;

        public void Build(Transform worldRoot, Transform submarine, string[] skipGroups, string[] floorGroups, float hullMargin, float maxRollDeg, float maxBobDeg)
        {
            if (worldRoot == null || submarine == null)
                return;
            scene = SceneManager.CreateScene("SubmarineCollision_" + System.Guid.NewGuid().ToString("N").Substring(0, 8),
                new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            physics = scene.GetPhysicsScene();

            var skip = new HashSet<string>(skipGroups ?? new string[0]);
            var floor = new HashSet<string>(floorGroups ?? new string[0]);
            Matrix4x4 toSim = worldRoot.worldToLocalMatrix;
            foreach (MeshFilter mf in worldRoot.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null || mf.GetComponent<MeshRenderer>() == null || InSkippedGroup(mf.transform, worldRoot, skip))
                    continue;
                Matrix4x4 m = toSim * mf.transform.localToWorldMatrix;
                var go = new GameObject("C_" + mf.name);
                SceneManager.MoveGameObjectToScene(go, scene);
                go.transform.SetPositionAndRotation(m.GetPosition(), m.rotation);
                go.transform.localScale = m.lossyScale;
                if (InSkippedGroup(mf.transform, worldRoot, floor))
                {
                    // The sea floor keeps its real shape.
                    go.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
                    ColliderCount++;
                    continue;
                }
                // Rocks: a concave mesh has thin fins and nooks the bow can slip through or hook into, and one convex
                // hull per rock would stand metres in front of a curved wall. So each rock is cut into ~3 m cells and
                // every cell collides as its own convex hull: tight to the drawn rock, with nothing to hook into.
                foreach (Mesh chunk in Chunks(mf.sharedMesh))
                {
                    var mc = go.AddComponent<MeshCollider>();
                    mc.convex = true;
                    mc.sharedMesh = chunk;
                    ColliderCount++;
                }
            }

            var hullGo = new GameObject("C_Hull");
            SceneManager.MoveGameObjectToScene(hullGo, scene);
            hullGo.SetActive(false);   // only used through ComputePenetration with explicit poses; never found by queries
            foreach (Bounds b in MeasureHull(submarine, hullMargin, maxRollDeg, maxBobDeg))
            {
                var box = hullGo.AddComponent<BoxCollider>();
                box.center = b.center;
                box.size = b.size;
                hull.Add(box);
                if (hull.Count == 1) hullBounds = b; else hullBounds.Encapsulate(b);
            }
            hullGo.SetActive(true);
            hullGo.transform.position = new Vector3(0f, -10000f, 0f);   // parked far below everything
            Physics.SyncTransforms();
            Ready = hull.Count > 0;
        }

        const float ChunkCell = 3f;
        static readonly Dictionary<Mesh, List<Mesh>> chunkCache = new Dictionary<Mesh, List<Mesh>>();

        /// <summary>
        /// The mesh's triangles grouped by cell (by their centre), one small mesh per cell. Each triangle also gets a
        /// copy pushed 5 cm inward, so no cell is flat (a flat point set cannot be made into a convex hull).
        /// Cached per mesh: the corridor reuses a few rock variants hundreds of times.
        /// </summary>
        static List<Mesh> Chunks(Mesh mesh)
        {
            if (chunkCache.TryGetValue(mesh, out List<Mesh> cached) && cached.TrueForAll(m => m != null))
                return cached;
            var result = new List<Mesh>();
            if (!mesh.isReadable)
            {
                result.Add(mesh);
                chunkCache[mesh] = result;
                return result;
            }
            Vector3[] v = mesh.vertices;
            int[] tri = mesh.triangles;
            Bounds b = mesh.bounds;
            int nx = Mathf.Clamp(Mathf.CeilToInt(b.size.x / ChunkCell), 1, 12);
            int ny = Mathf.Clamp(Mathf.CeilToInt(b.size.y / ChunkCell), 1, 16);
            int nz = Mathf.Clamp(Mathf.CeilToInt(b.size.z / ChunkCell), 1, 12);
            var cells = new Dictionary<int, List<Vector3>>();
            for (int i = 0; i + 2 < tri.Length; i += 3)
            {
                Vector3 a = v[tri[i]], c = v[tri[i + 1]], d = v[tri[i + 2]];
                Vector3 centre = (a + c + d) / 3f;
                int ix = Mathf.Clamp((int)((centre.x - b.min.x) / b.size.x * nx), 0, nx - 1);
                int iy = Mathf.Clamp((int)((centre.y - b.min.y) / b.size.y * ny), 0, ny - 1);
                int iz = Mathf.Clamp((int)((centre.z - b.min.z) / b.size.z * nz), 0, nz - 1);
                int key = (ix * 64 + iy) * 64 + iz;
                if (!cells.TryGetValue(key, out List<Vector3> pts))
                    cells[key] = pts = new List<Vector3>();
                Vector3 inward = -Vector3.Cross(c - a, d - a).normalized * 0.05f;
                pts.Add(a); pts.Add(c); pts.Add(d);
                pts.Add(a + inward); pts.Add(c + inward); pts.Add(d + inward);
            }
            foreach (List<Vector3> pts in cells.Values)
            {
                var m = new Mesh { name = mesh.name + "_chunk" };
                m.SetVertices(pts);
                var idx = new int[pts.Count];
                for (int i = 0; i < idx.Length; i++) idx[i] = i;
                m.SetTriangles(idx, 0);
                result.Add(m);
            }
            chunkCache[mesh] = result;
            return result;
        }

        static bool InSkippedGroup(Transform t, Transform root, HashSet<string> skip)
        {
            for (Transform p = t; p != null && p != root; p = p.parent)
                if (skip.Contains(p.name))
                    return true;
            return false;
        }

        /// <summary>Boxes in submarine space: per slice along z, one for the body and one for the parts above it.</summary>
        static List<Bounds> MeasureHull(Transform submarine, float margin, float rollDeg, float bobDeg)
        {
            Matrix4x4 toSub = submarine.worldToLocalMatrix;
            var parts = new List<Bounds>();
            Bounds all = default;
            foreach (Renderer r in submarine.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || !r.enabled || !r.gameObject.activeInHierarchy)
                    continue;
                Bounds b = TransformBounds(toSub, r.bounds);
                if (parts.Count == 0) all = b; else all.Encapsulate(b);
                parts.Add(b);
            }
            var boxes = new List<Bounds>();
            if (parts.Count == 0)
            {
                boxes.Add(new Bounds(new Vector3(0f, 1.5f, -2f), new Vector3(6f, 7f, 17f)));
                return boxes;
            }
            float z0 = all.min.z, len = all.size.z / Slices;
            for (int i = 0; i < Slices; i++)
            {
                float a = z0 + i * len, b = a + len;
                bool hasBody = false, hasTop = false;
                Bounds body = default, top = default;
                foreach (Bounds p in parts)
                {
                    if (p.max.z < a || p.min.z > b)
                        continue;
                    // Clip the part to this slice.
                    Vector3 mn = p.min, mx = p.max;
                    mn.z = Mathf.Max(mn.z, a); mx.z = Mathf.Min(mx.z, b);
                    var clipped = new Bounds((mn + mx) * 0.5f, mx - mn);
                    if (p.center.y > BodySplitY)
                    {
                        if (!hasTop) { top = clipped; hasTop = true; } else top.Encapsulate(clipped);
                    }
                    else
                    {
                        if (!hasBody) { body = clipped; hasBody = true; } else body.Encapsulate(clipped);
                    }
                }
                if (hasBody) boxes.Add(Grow(body, margin, rollDeg, bobDeg));
                if (hasTop) boxes.Add(Grow(top, margin, rollDeg, bobDeg));
            }
            return boxes;
        }

        /// <summary>
        /// The collision pose has no visual roll/bob; each box grows by how far its corners swing at the largest roll
        /// (sideways and up/down) and bob (up/down and lengthways), so the drawn hull never leaves its box.
        /// </summary>
        static Bounds Grow(Bounds b, float margin, float rollDeg, float bobDeg)
        {
            float sr = Mathf.Sin(rollDeg * Mathf.Deg2Rad), sp = Mathf.Sin(bobDeg * Mathf.Deg2Rad);
            float y = Mathf.Max(Mathf.Abs(b.min.y), Mathf.Abs(b.max.y));
            float x = Mathf.Max(Mathf.Abs(b.min.x), Mathf.Abs(b.max.x));
            float z = Mathf.Max(Mathf.Abs(b.min.z), Mathf.Abs(b.max.z));
            Vector3 grow = new Vector3(margin + y * sr, margin + x * sr + z * sp, margin + y * sp);
            b.Expand(grow * 2f);
            return b;
        }

        static Bounds TransformBounds(Matrix4x4 m, Bounds b)
        {
            Vector3 c = m.MultiplyPoint3x4(b.center);
            Vector3 e = b.extents;
            Vector3 ax = m.MultiplyVector(new Vector3(e.x, 0, 0)), ay = m.MultiplyVector(new Vector3(0, e.y, 0)), az = m.MultiplyVector(new Vector3(0, 0, e.z));
            Vector3 ext = new Vector3(Mathf.Abs(ax.x) + Mathf.Abs(ay.x) + Mathf.Abs(az.x),
                                      Mathf.Abs(ax.y) + Mathf.Abs(ay.y) + Mathf.Abs(az.y),
                                      Mathf.Abs(ax.z) + Mathf.Abs(ay.z) + Mathf.Abs(az.z));
            return new Bounds(c, ext * 2f);
        }

        int Gather(Vector3 pos, Quaternion rot)
        {
            Vector3 c = pos + rot * hullBounds.center;
            int n = physics.OverlapBox(c, hullBounds.extents + Vector3.one * 0.1f, hits, rot, ~0, QueryTriggerInteraction.Ignore);
            return Mathf.Min(n, hits.Length);
        }

        /// <summary>
        /// Pushes the hull at (<paramref name="pos"/>, <paramref name="rot"/>) out of the rocks. <paramref name="velocity"/>
        /// is the hull's velocity this step (simulation space), used for the impact speed.
        /// </summary>
        public Result Resolve(ref Vector3 pos, Quaternion rot, Vector3 velocity)
        {
            var result = new Result();
            if (!Ready)
                return result;
            Vector3 normalSum = Vector3.zero;
            for (int iter = 0; iter < 10; iter++)
            {
                bool moved = false;
                int n = Gather(pos, rot);
                for (int i = 0; i < n; i++)
                {
                    Collider other = hits[i];
                    if (other == null)
                        continue;
                    foreach (BoxCollider h in hull)
                    {
                        if (!Physics.ComputePenetration(h, pos, rot, other, other.transform.position, other.transform.rotation,
                                out Vector3 dir, out float dist) || dist <= 0.0005f)
                            continue;
                        pos += dir * (dist + 0.002f);
                        normalSum += dir;
                        result.touching = true;
                        result.impactSpeed = Mathf.Max(result.impactSpeed, -Vector3.Dot(velocity, dir));
                        moved = true;
                    }
                }
                if (!moved)
                    break;
            }
            result.normal = normalSum.sqrMagnitude > 0f ? normalSum.normalized : Vector3.zero;
            result.blocked = Penetration(pos, rot) > Tolerance;
            return result;
        }

        /// <summary>Deepest overlap of the hull at this pose, metres (0 = clear).</summary>
        public float Penetration(Vector3 pos, Quaternion rot)
        {
            if (!Ready)
                return 0f;
            float worst = 0f;
            int n = Gather(pos, rot);
            for (int i = 0; i < n; i++)
            {
                Collider other = hits[i];
                if (other == null)
                    continue;
                foreach (BoxCollider h in hull)
                    if (Physics.ComputePenetration(h, pos, rot, other, other.transform.position, other.transform.rotation, out _, out float dist))
                        worst = Mathf.Max(worst, dist);
            }
            return worst;
        }

        public void Dispose()
        {
            if (scene.IsValid() && scene.isLoaded)
                SceneManager.UnloadSceneAsync(scene);
            Ready = false;
        }

        /// <summary>For checks.</summary>
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append($"hull boxes {hull.Count}, bounds {hullBounds.min:F2}..{hullBounds.max:F2}; rock colliders {ColliderCount}");
            return sb.ToString();
        }

        public IEnumerable<BoxCollider> HullBoxes => hull;
    }
}
