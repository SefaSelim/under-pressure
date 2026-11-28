using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Keeps the submarine's hull out of the rocks and the sea floor (MAIN_GDD: Sürüş — kayalar denizaltıyı durdurur).
    /// </summary>
    /// <remarks>
    /// The world root is moved every frame, so its rocks are not given colliders in the game scene (hundreds of moving
    /// static colliders, and rocks that could push players). Instead a separate local physics scene holds a still copy
    /// of the environment's collision (one MeshCollider per rock and seabed mesh, at its pose relative to the world
    /// root, which is the submarine's simulation space) and the hull shapes (a capsule along the hull plus a box for
    /// the sail/tower, measured from the submarine's renderers). Each step the hull is placed at the simulated pose and
    /// pushed out of every overlapping collider with <see cref="Physics.ComputePenetration"/>.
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
        }

        Scene scene;
        PhysicsScene physics;
        readonly List<Collider> hull = new List<Collider>();
        readonly Collider[] hits = new Collider[64];
        Vector3 capsuleA, capsuleB;
        float capsuleRadius;
        Vector3 towerCenter, towerHalf;
        bool hasTower;
        public int ColliderCount { get; private set; }
        public bool Ready { get; private set; }

        /// <summary>Builds the collision scene. <paramref name="worldRoot"/> must be at its rest pose or any pose: poses are taken relative to it.</summary>
        public void Build(Transform worldRoot, Transform submarine, string[] skipGroups, float hullMargin)
        {
            if (worldRoot == null || submarine == null)
                return;
            scene = SceneManager.CreateScene("SubmarineCollision_" + System.Guid.NewGuid().ToString("N").Substring(0, 8),
                new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            physics = scene.GetPhysicsScene();

            var skip = new HashSet<string>(skipGroups ?? new string[0]);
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
                var mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                ColliderCount++;
            }

            MeasureHull(submarine, hullMargin);
            var hullGo = new GameObject("C_Hull");
            SceneManager.MoveGameObjectToScene(hullGo, scene);
            var cap = hullGo.AddComponent<CapsuleCollider>();
            cap.direction = 2;
            cap.center = (capsuleA + capsuleB) * 0.5f;
            cap.radius = capsuleRadius;
            cap.height = Vector3.Distance(capsuleA, capsuleB) + 2f * capsuleRadius;
            hull.Add(cap);
            if (hasTower)
            {
                var box = hullGo.AddComponent<BoxCollider>();
                box.center = towerCenter;
                box.size = towerHalf * 2f;
                hull.Add(box);
            }
            Physics.SyncTransforms();
            Ready = true;
        }

        static bool InSkippedGroup(Transform t, Transform root, HashSet<string> skip)
        {
            for (Transform p = t; p != null && p != root; p = p.parent)
                if (skip.Contains(p.name))
                    return true;
            return false;
        }

        /// <summary>Capsule along the hull (z) from the hull's renderers; a box for whatever stands above it (the sail).</summary>
        void MeasureHull(Transform submarine, float margin)
        {
            Matrix4x4 toSub = submarine.worldToLocalMatrix;
            bool any = false;
            Bounds all = default;
            var boxes = new List<Bounds>();
            foreach (Renderer r in submarine.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || !r.enabled)
                    continue;
                Bounds b = TransformBounds(toSub, r.bounds);
                boxes.Add(b);
                if (!any) { all = b; any = true; } else all.Encapsulate(b);
            }
            if (!any)
            {
                all = new Bounds(Vector3.zero, new Vector3(5f, 5f, 16f));
            }

            // The hull's round body: half its width; its centre line at the middle of the width-sized band
            // above the keel.
            capsuleRadius = all.extents.x * 0.82f + margin;   // dive planes stick out past the round hull
            float centreY = all.min.y + capsuleRadius;
            float halfLen = Mathf.Max(0f, all.extents.z - capsuleRadius);
            capsuleA = new Vector3(all.center.x, centreY, all.center.z - halfLen);
            capsuleB = new Vector3(all.center.x, centreY, all.center.z + halfLen);

            // Anything above the capsule's top is the sail/tower.
            float top = centreY + capsuleRadius;
            bool t = false;
            Bounds tower = default;
            foreach (Bounds b in boxes)
            {
                if (b.max.y <= top + 0.2f)
                    continue;
                if (!t) { tower = b; t = true; } else tower.Encapsulate(b);
            }
            if (t)
            {
                float minY = Mathf.Max(tower.min.y, centreY);
                towerCenter = new Vector3(tower.center.x, (minY + tower.max.y) * 0.5f, tower.center.z);
                towerHalf = new Vector3(tower.extents.x + margin, (tower.max.y - minY) * 0.5f + margin, tower.extents.z + margin);
                hasTower = true;
            }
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
            for (int iter = 0; iter < 4; iter++)
            {
                bool moved = false;
                Vector3 a = pos + rot * capsuleA, b = pos + rot * capsuleB;
                int n = physics.OverlapCapsule(a, b, capsuleRadius + 0.05f, hits, ~0, QueryTriggerInteraction.Ignore);
                if (hasTower)
                    n = AddTower(n, pos, rot);
                for (int i = 0; i < n; i++)
                {
                    Collider other = hits[i];
                    if (other == null || hull.Contains(other))
                        continue;
                    foreach (Collider h in hull)
                    {
                        if (!Physics.ComputePenetration(h, pos, rot, other, other.transform.position, other.transform.rotation,
                                out Vector3 dir, out float dist) || dist <= 0f)
                            continue;
                        pos += dir * dist;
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
            return result;
        }

        int AddTower(int n, Vector3 pos, Quaternion rot)
        {
            if (n >= hits.Length)
                return n;
            var extra = new Collider[16];
            int m = physics.OverlapBox(pos + rot * towerCenter, towerHalf + Vector3.one * 0.05f, extra, rot, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < m && n < hits.Length; i++)
            {
                bool dup = false;
                for (int j = 0; j < n; j++) if (hits[j] == extra[i]) { dup = true; break; }
                if (!dup) hits[n++] = extra[i];
            }
            return n;
        }

        public void Dispose()
        {
            if (scene.IsValid() && scene.isLoaded)
                SceneManager.UnloadSceneAsync(scene);
            Ready = false;
        }

        /// <summary>For checks: the hull capsule in submarine space.</summary>
        public string Describe() =>
            $"capsule r {capsuleRadius:F2} from {capsuleA:F2} to {capsuleB:F2}; tower {(hasTower ? towerCenter.ToString("F2") + " half " + towerHalf.ToString("F2") : "none")}; rock colliders {ColliderCount}";
    }
}
