// A few large, slow solitary fish cruising long smooth loops (each its own ellipse with a gentle depth
// wave), now and then crossing the view ahead of the forward glass. Draw-only, safe in edit mode.
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Sea
{
    [ExecuteAlways]
    public class FishCruisers : MonoBehaviour
    {
        public Mesh fishMesh;
        public Material material;
        [Min(1)] public int count = 3;
        public Vector2 sizeRange = new Vector2(4f, 6f);          // mesh is ~0.25 m long, so 1–1.5 m fish
        public Vector2 radiusXRange = new Vector2(4f, 7f);       // across the canyon (walls are ~10 m out)
        public Vector2 radiusZRange = new Vector2(12f, 28f);      // along the canyon
        public Vector2 periodRange = new Vector2(50f, 90f);       // seconds per loop
        public float depthWave = 2.5f;
        public Transform hull;
        public int seed = 7;
        [Tooltip("Not drawn farther than this from the camera, metres (loops are up to ~30 m across).")]
        public float cullDistance = 140f;
        [Tooltip("Travels with the submarine: once this far behind the bow the loops are moved ahead and fade in.")]
        public bool travel;
        public float travelBehind = 45f;
        public Vector2 travelAhead = new Vector2(50f, 60f);
        public float travelSide = 3f;
        float _appear = 1f;

        float[] _radiusX, _radiusZ, _period, _phase, _size, _height, _dir;
        Vector3[] _offset;
        double _lastTime;
        float _time;

        void OnEnable() => Init();
        void OnValidate() { if (isActiveAndEnabled) Init(); }

        void Init()
        {
            var r = new System.Random(seed);
            _radiusX = new float[count]; _radiusZ = new float[count]; _period = new float[count];
            _phase = new float[count]; _size = new float[count]; _height = new float[count];
            _dir = new float[count]; _offset = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                _radiusX[i] = Mathf.Lerp(radiusXRange.x, radiusXRange.y, (float)r.NextDouble());
                _radiusZ[i] = Mathf.Lerp(radiusZRange.x, radiusZRange.y, (float)r.NextDouble());
                _period[i] = Mathf.Lerp(periodRange.x, periodRange.y, (float)r.NextDouble());
                _phase[i] = (float)r.NextDouble() * Mathf.PI * 2f;
                _size[i] = Mathf.Lerp(sizeRange.x, sizeRange.y, (float)r.NextDouble());
                _height[i] = ((float)r.NextDouble() * 2f - 1f) * 3f;
                _dir[i] = r.NextDouble() < 0.5 ? 1f : -1f;
                _offset[i] = new Vector3(((float)r.NextDouble() * 2f - 1f) * 1.5f, 0f, ((float)r.NextDouble() * 2f - 1f) * 6f);
            }
            _lastTime = 0;
        }

        Vector3 PathPoint(int i, float t)
        {
            float a = _phase[i] + _dir[i] * t * Mathf.PI * 2f / _period[i];
            var local = _offset[i] + new Vector3(Mathf.Cos(a) * _radiusX[i], _height[i] + Mathf.Sin(a * 2f) * depthWave * 0.5f, Mathf.Sin(a) * _radiusZ[i]);
            return transform.TransformPoint(local);
        }

        void Update()
        {
            if (fishMesh == null || material == null || _size == null || _size.Length != count) return;
            float dt = SeaLifeUtil.Step(ref _lastTime);
            _time += dt;
            Transform h = SeaLifeUtil.FindHull(hull);
            if (travel && SeaLifeUtil.Recycle(transform, h, travelBehind, travelAhead, travelSide)) _appear = 0f;
            _appear = Mathf.MoveTowards(_appear, 1f, dt / 3f);
            if (SeaLifeUtil.Culled(transform.position, cullDistance)) return;
            var rp = new RenderParams(material) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, layer = gameObject.layer };
            for (int i = 0; i < count; i++)
            {
                Vector3 p = PathPoint(i, _time);
                Vector3 ahead = PathPoint(i, _time + 0.5f);
                // Keep the loop clear of the hull: lift the fish out along the push direction.
                p += SeaLifeUtil.HullPush(h, p, 4f) * 4f;
                Vector3 v = ahead - p;
                Quaternion rot = Quaternion.LookRotation(v.sqrMagnitude > 1e-5f ? v.normalized : transform.forward, transform.up);
                Graphics.RenderMesh(rp, fishMesh, 0, Matrix4x4.TRS(p, rot, Vector3.one * (_size[i] * Mathf.SmoothStep(0f, 1f, _appear))));
            }
        }
    }
}
