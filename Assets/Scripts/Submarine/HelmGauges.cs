using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The helm console's dials come alive (MAIN_GDD: Sürüş): each needle follows the value it shows (KURS = heading,
    /// METR = depth, RUL = wheel angle, the far-left dial = speed) with a slight, constant tremble, and lags and settles
    /// like a real needle. KURS is a compass: a full turn of the needle is a full turn of the submarine, and it always
    /// takes the short way round. Purely visual, on every peer, from the drive's predicted values.
    /// </summary>
    /// <remarks>
    /// The dials were moved in the scene (Mahmut's overrides), away from their old needle pivots, so each needle is
    /// rotated about its own dial's centre (the spindle) and face normal (the dial face's thinnest axis), from its
    /// rest pose. No prefab or hierarchy change.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HelmGauges : MonoBehaviour
    {
        public enum Source { Heading, Depth, Wheel, Speed, Nose }

        [System.Serializable]
        public sealed class Gauge
        {
            public string label;
            [Tooltip("Path suffix of the needle under the submarine (names repeat, so include parents).")]
            public string needle;
            [Tooltip("Path suffix of the spindle (the dial's centre).")]
            public string centre;
            [Tooltip("Path suffix of the dial face (its thinnest axis is the face normal).")]
            public string dial;
            public Source source;
            [Tooltip("Value at the left end and right end of the sweep.")]
            public float min, max;
            [Tooltip("Total needle sweep, degrees, centred on the dial's top.")]
            public float sweep = 240f;
            [Tooltip("Tremble amplitude, degrees.")]
            public float jitter = 1.2f;

            [System.NonSerialized] public Transform needleT;
            [System.NonSerialized] public Vector3 restPos, centreP, normal;
            [System.NonSerialized] public Quaternion restRot;
            [System.NonSerialized] public float restAngle, angle, velocity, seed;
        }

        public SubmarineDrive drive;
        public string submarineName = "UnderPressure_Submarine";

        [Tooltip("How quickly needles follow, 1/s.")]
        public float needleResponse = 6f;
        [Tooltip("1 = settles without overshoot; lower = the needle swings past the value and back, like a worn one.")]
        [Range(0.2f, 1f)] public float needleDamping = 1f;
        [Tooltip("Tremble speed: slow wander and fast flutter, Hz.")]
        public float wanderHz = 1.3f, flutterHz = 9f;
        [Tooltip("Extra tremble at full speed, as a multiple.")]
        public float jitterAtFullSpeed = 1.6f;
        [Tooltip("Overall tremble strength on top of each gauge's jitter (2026-11-28: user asked for a harsher tremble).")]
        public float jitterScale = 2.2f;
        [Tooltip("Share of the fast flutter in the tremble (the rest is the slow wander).")]
        public float flutterShare = 0.8f;

        public Gauge[] gauges =
        {
            new Gauge { label = "KURS", needle = "Helm_Heading_Needle_Pivot/Helm_Heading_Needle", centre = "Helm_Heading/Helm_Heading_Spindle",
                        dial = "Helm_Heading/Helm_Heading_Ivory_Dial", source = Source.Heading, min = -180f, max = 180f, sweep = 360f },
            new Gauge { label = "METR", needle = "Helm_Depth_Needle_Pivot/Helm_Depth_Needle", centre = "Helm_Depth/Helm_Depth_Spindle",
                        dial = "Helm_Depth/Helm_Depth_Ivory_Dial", source = Source.Depth, min = 3f, max = -8f, sweep = 240f },
            new Gauge { label = "RUL", needle = "Helm_Rudder_Needle_Pivot/Helm_Rudder_Needle", centre = "Helm_Rudder/Helm_Rudder_Spindle",
                        dial = "Helm_Rudder/Helm_Rudder_Ivory_Dial", source = Source.Wheel, min = -135f, max = 135f, sweep = 240f },
            new Gauge { label = "SKOR (left RUL dial)", needle = "Helm_Rudder/Helm_Rudder_Needle", centre = "Helm_Rudder/Helm_Rudder_Spindle (1)",
                        dial = "Helm_Rudder/Helm_Rudder_Ivory_Dial (1)", source = Source.Speed, min = 0f, max = 5f, sweep = 240f },
        };

        bool ready;

        void Start()
        {
            if (drive == null)
                drive = GetComponent<SubmarineDrive>();
            Transform sub = SeaLifeUtil.FindRoot(submarineName);
            if (sub == null)
                return;
            Transform[] all = sub.GetComponentsInChildren<Transform>(true);
            int i = 0;
            foreach (Gauge g in gauges)
            {
                g.needleT = FindPath(all, g.needle);
                Transform c = FindPath(all, g.centre);
                Transform d = FindPath(all, g.dial);
                if (g.needleT == null || c == null || d == null)
                {
                    Debug.LogWarning("[Gauges] parts missing for " + g.label);
                    g.needleT = null;
                    continue;
                }
                g.restPos = g.needleT.position;
                g.restRot = g.needleT.rotation;
                g.centreP = Centre(c);
                g.normal = FaceNormal(d);

                // Rest angle: needle direction from the centre, measured clockwise from the dial's top.
                Vector3 up = Vector3.ProjectOnPlane(Vector3.up, g.normal).normalized;
                Vector3 dir = Vector3.ProjectOnPlane(Centre(g.needleT) - g.centreP, g.normal);
                g.restAngle = dir.sqrMagnitude > 1e-8f ? Vector3.SignedAngle(up, dir, g.normal) : 0f;
                g.angle = g.restAngle;
                g.seed = 17.3f * ++i;
            }
            ready = true;
        }

        public static Transform FindPath(Transform[] all, string suffix)
        {
            if (string.IsNullOrEmpty(suffix))
                return null;
            string[] parts = suffix.Split('/');
            foreach (Transform t in all)
            {
                Transform x = t;
                bool ok = true;
                for (int k = parts.Length - 1; k >= 0; k--)
                {
                    if (x == null || x.name != parts[k]) { ok = false; break; }
                    x = x.parent;
                }
                if (ok)
                    return t;
            }
            return null;
        }

        static Vector3 Centre(Transform t)
        {
            Renderer r = t.GetComponent<Renderer>();
            return r != null ? r.bounds.center : t.position;
        }

        /// <summary>Dial face normal pointing toward the viewer (the cabin, away from the bow and upward).</summary>
        static Vector3 FaceNormal(Transform dial)
        {
            MeshFilter mf = dial.GetComponent<MeshFilter>();
            Vector3 size = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.size : Vector3.one;
            Vector3 local = size.x <= size.y && size.x <= size.z ? Vector3.right : size.y <= size.z ? Vector3.up : Vector3.forward;
            Vector3 n = dial.TransformDirection(local).normalized;
            if (Vector3.Dot(n, Vector3.up - Vector3.forward) < 0f)
                n = -n;
            return n;
        }

        float Value(Source s)
        {
            switch (s)
            {
                case Source.Heading: return Mathf.DeltaAngle(0f, drive.SimHeading);
                case Source.Depth: return drive.SimDepth;
                case Source.Wheel: return drive.VisualWheel;
                case Source.Speed: return drive.SimSpeed;
                default: return drive.SimNose;
            }
        }

        void LateUpdate()
        {
            if (!ready || drive == null || drive.settings == null)
                return;
            float dt = Time.deltaTime;
            float t = Time.time;
            float maxSpeed = Mathf.Max(0.01f, drive.settings.MaxSpeed);
            float shake = Mathf.Lerp(1f, jitterAtFullSpeed, Mathf.Clamp01(drive.SimSpeed / maxSpeed));
            foreach (Gauge g in gauges)
            {
                if (g.needleT == null)
                    continue;
                float u = Mathf.Approximately(g.max, g.min) ? 0.5f : Mathf.Clamp01(Mathf.InverseLerp(g.min, g.max, Value(g.source)));
                float target = (u - 0.5f) * g.sweep;
                if (g.sweep >= 359f)
                    target = g.angle + Mathf.DeltaAngle(g.angle, target);   // a compass: no swing back across the dial
                // Tremble: a slow wander plus a small fast flutter (Perlin, so it never repeats exactly).
                float wander = (Mathf.PerlinNoise(g.seed, t * wanderHz) - 0.5f) * 2f;
                float flutter = (Mathf.PerlinNoise(g.seed + 5.1f, t * flutterHz) - 0.5f) * 2f;
                target += (wander * g.jitter + flutter * g.jitter * flutterShare) * shake * jitterScale;

                // Damped follow (critical at 1).
                float k = needleResponse;
                g.velocity += ((target - g.angle) * k * k - 2f * k * needleDamping * g.velocity) * dt;
                g.angle += g.velocity * dt;

                // Angles are measured about the face normal (same sense as the rest angle); turn from the rest pose.
                Quaternion turn = Quaternion.AngleAxis(g.angle - g.restAngle, g.normal);
                g.needleT.SetPositionAndRotation(g.centreP + turn * (g.restPos - g.centreP), turn * g.restRot);
            }
        }
    }
}
