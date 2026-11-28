// Slowly drifting jellyfish with a faint bioluminescent pulse (the pulse itself is in the
// Lit_Env_Underwater shader, _PULSE). Each jelly bobs and drifts on its own slow noise path inside an
// area and keeps clear of the hull. Draw-only (instanced), safe in edit mode.
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Sea
{
    [ExecuteAlways]
    public class JellyfishField : MonoBehaviour
    {
        public Mesh jellyMesh;
        public Material material;
        [Min(1)] public int count = 8;
        public Vector3 areaSize = new Vector3(30f, 10f, 40f);
        public Vector2 sizeRange = new Vector2(0.35f, 0.8f);
        public float driftSpeed = 0.12f;
        public Transform hull;
        public int seed = 21;
        [Tooltip("Not drawn farther than this from the camera, metres.")]
        public float cullDistance = 120f;
        [Tooltip("Travels with the submarine: each jelly stays put in the water, and one that falls out of the area " +
                 "around the submarine comes back on the far side (fading in from small), so there are always jellies to pass.")]
        public bool travel;
        [Tooltip("Width of the fade at the edge of the area while travelling, metres.")]
        public float travelFade = 6f;

        Vector3[] _home;
        float[] _size, _noise;
        Matrix4x4[] _matrices;
        double _lastTime;
        float _time;

        void OnEnable() => Init();
        void OnValidate() { if (isActiveAndEnabled) Init(); }

        void Init()
        {
            var r = new System.Random(seed);
            _home = new Vector3[count]; _size = new float[count]; _noise = new float[count];
            _matrices = new Matrix4x4[count];
            for (int i = 0; i < count; i++)
            {
                _home[i] = new Vector3(((float)r.NextDouble() - 0.5f) * areaSize.x, ((float)r.NextDouble() - 0.5f) * areaSize.y, ((float)r.NextDouble() - 0.5f) * areaSize.z);
                _size[i] = Mathf.Lerp(sizeRange.x, sizeRange.y, (float)r.NextDouble());
                _noise[i] = (float)r.NextDouble() * 100f;
            }
            _lastTime = 0;
        }

        void Update()
        {
            if (jellyMesh == null || material == null || _home == null || _home.Length != count) return;
            _time += SeaLifeUtil.Step(ref _lastTime);
            Transform h = SeaLifeUtil.FindHull(hull);
            bool around = travel && Application.isPlaying && h != null;
            if (!around && SeaLifeUtil.Culled(transform.position, cullDistance)) return;
            // Travelling: the area is centred on the submarine (in this object's axes) and each jelly's home wraps
            // around inside it, so the ones left behind reappear ahead.
            Vector3 sub = around ? transform.InverseTransformPoint(h.position) : Vector3.zero;
            float t = _time * driftSpeed;
            for (int i = 0; i < count; i++)
            {
                float n = _noise[i];
                // Slow wandering a few metres around home, with a gentle up-down bob.
                Vector3 home = _home[i];
                float fade = 1f;
                if (around)
                {
                    Vector3 d = home - sub;
                    d.x = SeaLifeUtil.Wrap(d.x, areaSize.x);
                    d.z = SeaLifeUtil.Wrap(d.z, areaSize.z);
                    home = new Vector3(sub.x + d.x, home.y, sub.z + d.z);
                    float edge = Mathf.Min(areaSize.x * 0.5f - Mathf.Abs(d.x), areaSize.z * 0.5f - Mathf.Abs(d.z));
                    fade = Mathf.SmoothStep(0f, 1f, edge / Mathf.Max(0.01f, travelFade));
                }
                Vector3 local = home + new Vector3(
                    (Mathf.PerlinNoise(n, t) - 0.5f) * 6f,
                    (Mathf.PerlinNoise(t, n + 3f) - 0.5f) * 3f + Mathf.Sin(_time * 0.6f + n) * 0.25f,
                    (Mathf.PerlinNoise(n + 7f, t) - 0.5f) * 6f);
                Vector3 p = transform.TransformPoint(local);
                p += SeaLifeUtil.HullPush(h, p, 2f) * 2f;
                // Slight tilt as it drifts.
                Quaternion rot = Quaternion.Euler(Mathf.Sin(_time * 0.3f + n) * 12f, n * 37f, Mathf.Cos(_time * 0.25f + n) * 12f);
                _matrices[i] = Matrix4x4.TRS(p, rot, Vector3.one * (_size[i] * fade));
            }
            var rp = new RenderParams(material)
            {
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
                layer = gameObject.layer,
                worldBounds = new Bounds(around ? transform.TransformPoint(sub) : transform.position, areaSize + Vector3.one * 10f)
            };
            Graphics.RenderMeshInstanced(rp, jellyMesh, 0, _matrices, count);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.6f, 0.9f, 1f, 0.4f);
            Gizmos.DrawWireCube(Vector3.zero, areaSize);
        }
    }
}
