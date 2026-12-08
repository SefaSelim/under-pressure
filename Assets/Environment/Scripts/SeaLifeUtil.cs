// Shared helpers for the ambient sea life (visual only, client-local, no colliders, no networking).
using UnityEngine;

namespace UnderPressure.Sea
{
    public static class SeaLifeUtil
    {
        // The submarine hull approximated as a capsule in the submarine's local space (bow +Z).
        // Hull renderer bounds are about x ±3.5, y -1.6..6.5 (sail), z -9.9..6.3; life keeps a margin.
        static readonly Vector3 HullA = new Vector3(0f, 1.6f, -10.5f);
        static readonly Vector3 HullB = new Vector3(0f, 1.6f, 7.0f);
        const float HullRadius = 5.0f;

        static Transform s_Hull;
        static double s_NextHullSearch;

        // The submarine is found by name so the life does not need a reference into the submarine prefab.
        // A failed search is retried at most once a second: every school, jellyfish field and cruiser group calls this
        // each frame, and in a scene without the submarine (SubmarineV2_Test) a whole-scene search per call took ~50 ms.
        public static Transform FindHull(Transform assigned)
        {
            if (assigned != null) return assigned;
            if (s_Hull == null)
            {
                double now = Time.realtimeSinceStartupAsDouble;
                if (now < s_NextHullSearch) return null;
                s_Hull = FindRoot("UnderPressure_Submarine");
                if (s_Hull == null) s_NextHullSearch = now + 1.0;
            }
            return s_Hull;
        }

        // Finds a scene ROOT object by name. The submarine prefab contains a child with the same name
        // (the imported model), so a plain GameObject.Find can return that rotated child instead.
        public static Transform FindRoot(string name)
        {
            for (int s = 0; s < UnityEngine.SceneManagement.SceneManager.sceneCount; s++)
            {
                var scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(s);
                if (!scene.isLoaded) continue;
                foreach (var root in scene.GetRootGameObjects())
                    if (root.name == name) return root.transform;
            }
            var go = GameObject.Find(name);
            return go != null ? go.transform : null;
        }

        // Push vector away from the hull capsule (zero when clear). strength grows inside the margin.
        public static Vector3 HullPush(Transform hull, Vector3 worldPos, float margin)
        {
            if (hull == null) return Vector3.zero;
            Vector3 a = hull.TransformPoint(HullA), b = hull.TransformPoint(HullB);
            Vector3 ab = b - a;
            float t = Mathf.Clamp01(Vector3.Dot(worldPos - a, ab) / ab.sqrMagnitude);
            Vector3 closest = a + ab * t;
            Vector3 away = worldPos - closest;
            float d = away.magnitude;
            float limit = HullRadius + margin;
            if (d >= limit || d < 1e-4f) return Vector3.zero;
            return away / d * ((limit - d) / margin);
        }

        /// <summary>
        /// Set by the cabin's window culler (UnderPressure.SubmarineSystems.WindowCulling) while it runs: true when a
        /// sphere (centre, radius) cannot be seen through the bow glass. Null otherwise (everything is drawn).
        /// </summary>
        public static System.Func<Vector3, float, bool> OutsideWindowTest;

        /// <summary>Window culling for draw-only life: nothing of it can be seen through the cabin window.</summary>
        public static bool OutsideWindow(Vector3 centre, float radius) =>
            Application.isPlaying && OutsideWindowTest != null && OutsideWindowTest(centre, radius);

        // Distance culling for draw-only life: far from the camera (or the scene view camera) means skip.
        public static bool Culled(Vector3 worldPos, float distance)
        {
            Camera cam = Camera.main;
            if (cam == null || !Application.isPlaying)
                return false;   // always draw in edit mode
            return (cam.transform.position - worldPos).sqrMagnitude > distance * distance;
        }

        // Travelling life (MAIN_GDD: Çevre): a field marked to travel stays fixed in the water, so the submarine passes
        // it, but once its centre is `behind` metres behind the bow it is moved `ahead` metres in front (a little to
        // one side, same height). Returns true when it moved, so the caller can fade it in. Play Mode only.
        public static bool Recycle(Transform field, Transform hull, float behind, Vector2 ahead, float side)
        {
            if (!Application.isPlaying || field == null || hull == null) return false;
            Vector3 rel = field.position - hull.position;
            if (Vector3.Dot(rel, hull.forward) > -behind) return false;
            float up = Vector3.Dot(rel, hull.up);
            field.position = hull.position + hull.forward * Random.Range(ahead.x, ahead.y)
                           + hull.right * Random.Range(-side, side) + hull.up * up;
            return true;
        }

        // Wraps an offset into a box of the given size centred on zero (toroidal), axis by axis.
        public static float Wrap(float v, float size) => size > 0f ? Mathf.Repeat(v + size * 0.5f, size) - size * 0.5f : v;

        // Time step that also works in edit mode (where Time.deltaTime is not meaningful).
        public static float Step(ref double lastTime)
        {
            double now = Application.isPlaying ? Time.timeAsDouble : Time.realtimeSinceStartupAsDouble;
            float dt = lastTime <= 0 ? 0f : (float)(now - lastTime);
            lastTime = now;
            return Mathf.Clamp(dt, 0f, 0.1f);
        }
    }
}
