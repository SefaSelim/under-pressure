// A school of small fish (simulated in this object's local space, so it travels with the environment root
// when the world moves past the submarine): boids-lite (cohesion toward a slowly wandering point, separation, alignment,
// keep inside an area, steer around the submarine hull). Drawn with one instanced call; no GameObject
// per fish, nothing is moved in the scene, so it is safe to run in edit mode for previews.
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Sea
{
    [ExecuteAlways]
    public class FishSchool : MonoBehaviour
    {
        [Header("Look")]
        public Mesh fishMesh;
        public Material material;
        [Min(1)] public int count = 30;
        public Vector2 sizeRange = new Vector2(0.8f, 1.2f);

        [Header("Area (local to this object)")]
        public Vector3 areaSize = new Vector3(14f, 6f, 14f);

        [Header("Swimming")]
        public Vector2 speedRange = new Vector2(0.9f, 1.6f);
        public float turnRate = 2.2f;
        public float neighbourDistance = 1.2f;
        public float wanderSpeed = 0.07f;
        public Transform hull;
        public int seed = 1;
        [Tooltip("Not drawn (and not simulated) farther than this from the camera, metres.")]
        public float cullDistance = 110f;
        [Tooltip("Travels with the submarine: once this far behind the bow the school is moved ahead and fades in.")]
        public bool travel;
        public float travelBehind = 35f;
        public Vector2 travelAhead = new Vector2(40f, 55f);
        public float travelSide = 5f;
        float _appear = 1f;

        Vector3[] _pos, _vel;
        float[] _size, _speed;
        Matrix4x4[] _matrices;
        double _lastTime;
        Vector3 _target;
        float _wanderT;

        void OnEnable() => Init();
        void OnValidate() { if (isActiveAndEnabled) Init(); }

        void Init()
        {
            var rng = new System.Random(seed);
            _pos = new Vector3[count]; _vel = new Vector3[count];
            _size = new float[count]; _speed = new float[count];
            _matrices = new Matrix4x4[count];
            for (int i = 0; i < count; i++)
            {
                // Start packed around the centre (local space), swimming the same general way.
                _pos[i] = new Vector3(R(rng) * 2f, R(rng) * 1f, R(rng) * 2f);
                _vel[i] = Vector3.forward + new Vector3(R(rng), R(rng) * 0.2f, R(rng)) * 0.3f;
                _size[i] = Mathf.Lerp(sizeRange.x, sizeRange.y, (float)rng.NextDouble());
                _speed[i] = Mathf.Lerp(speedRange.x, speedRange.y, (float)rng.NextDouble());
            }
            _wanderT = seed * 13.1f;
            _lastTime = 0;
        }

        static float R(System.Random r) => (float)r.NextDouble() * 2f - 1f;

        void Update()
        {
            if (fishMesh == null || material == null || _pos == null || _pos.Length != count) return;
            float dt = SeaLifeUtil.Step(ref _lastTime);
            Transform h = SeaLifeUtil.FindHull(hull);
            if (travel && SeaLifeUtil.Recycle(transform, h, travelBehind, travelAhead, travelSide)) _appear = 0f;
            _appear = Mathf.MoveTowards(_appear, 1f, dt / 3f);
            if (SeaLifeUtil.Culled(transform.position, cullDistance)) return;

            // A slowly wandering goal inside the area (smooth noise), which the school chases.
            _wanderT += dt * wanderSpeed;
            Vector3 half = areaSize * 0.5f;
            Vector3 local = new Vector3(
                (Mathf.PerlinNoise(_wanderT, 0.3f) * 2f - 1f) * half.x,
                (Mathf.PerlinNoise(0.7f, _wanderT) * 2f - 1f) * half.y,
                (Mathf.PerlinNoise(_wanderT + 5.1f, 9.4f) * 2f - 1f) * half.z);
            _target = local;

            Vector3 centre = Vector3.zero, heading = Vector3.zero;
            for (int i = 0; i < count; i++) { centre += _pos[i]; heading += _vel[i]; }
            centre /= count; heading = heading.normalized;

            float nd2 = neighbourDistance * neighbourDistance;
            for (int i = 0; i < count; i++)
            {
                Vector3 p = _pos[i];
                Vector3 steer = (_target - p).normalized * 0.8f      // follow the school's goal
                              + (centre - p) * 0.15f                 // stay together
                              + heading * 0.6f;                      // swim the same way
                for (int j = 0; j < count; j++)                      // do not overlap
                {
                    if (j == i) continue;
                    Vector3 d = p - _pos[j];
                    float m = d.sqrMagnitude;
                    if (m < nd2 && m > 1e-5f) steer += d / m * 0.25f;
                }
                steer += transform.InverseTransformVector(SeaLifeUtil.HullPush(h, transform.TransformPoint(p), 3f)) * 6f; // swerve around the submarine

                Vector3 want = steer.normalized * _speed[i];
                _vel[i] = Vector3.Lerp(_vel[i], want, 1f - Mathf.Exp(-turnRate * dt));
                _pos[i] = p + _vel[i] * dt;

                Vector3 v = _vel[i].sqrMagnitude > 1e-4f ? _vel[i] : Vector3.forward;
                // Keep mostly level like real fish.
                Quaternion rot = transform.rotation * Quaternion.LookRotation(v.normalized, Vector3.up);
                _matrices[i] = Matrix4x4.TRS(transform.TransformPoint(_pos[i]), rot, Vector3.one * (_size[i] * Mathf.SmoothStep(0f, 1f, _appear)));
            }

            var rp = new RenderParams(material)
            {
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = true,
                layer = gameObject.layer,
                worldBounds = new Bounds(transform.TransformPoint(centre), areaSize + Vector3.one * 10f)
            };
            Graphics.RenderMeshInstanced(rp, fishMesh, 0, _matrices, count);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.3f, 0.9f, 1f, 0.5f);
            Gizmos.DrawWireCube(Vector3.zero, areaSize);
        }
    }
}
