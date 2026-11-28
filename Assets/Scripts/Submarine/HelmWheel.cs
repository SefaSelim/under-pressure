using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Turns the helm wheel model by <see cref="SubmarineDrive.VisualWheel"/> and answers where a view ray meets the
    /// wheel (MAIN_GDD: Sürüş — the wheel is grabbed anywhere with the left mouse button and dragged; no seat, no
    /// hands are drawn).
    /// </summary>
    /// <remarks>
    /// The wheel parts in the submarine prefab were moved/tilted in the scene, so rotating their old pivot would
    /// swing them off. Instead this finds the parts by name, measures the rim's centre and its plane normal, and
    /// rotates every part about that axis each frame. No prefab or hierarchy change is needed.
    /// The cabin never moves (the world does), so world-space rest poses stay valid.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HelmWheel : MonoBehaviour
    {
        public SubmarineDrive drive;

        [Tooltip("Name of the submarine root in the scene.")]
        public string submarineName = "UnderPressure_Submarine";
        public string rimName = "Helm_Bakelite_Wheel_Rim";
        public string[] partNames =
        {
            "Helm_Bakelite_Wheel_Rim", "Helm_Wheel_Boss", "Helm_Wheel_Hub_Cap",
            "Helm_Wheel_Spoke_0", "Helm_Wheel_Spoke_1", "Helm_Wheel_Spoke_2", "Helm_Wheel_Spoke_3", "Helm_Wheel_Spinner",
        };

        /// <summary>Rim centre in world space.</summary>
        public Vector3 Center { get; private set; }
        /// <summary>Wheel axis (normal of the rim plane), pointing away from the player standing behind it.
        /// Unity's positive angle about it is counter-clockwise as that player sees it, so a wheel angle (positive =
        /// clockwise = steer right) is applied as a negative rotation.</summary>
        public Vector3 Axis { get; private set; }
        /// <summary>Radius of the rim tube's centre line, metres.</summary>
        public float Radius { get; private set; }
        public bool Ready { get; private set; }

        struct Part { public Transform t; public Vector3 pos; public Quaternion rot; }
        Part[] parts;

        void Start()
        {
            if (drive == null)
                drive = GetComponent<SubmarineDrive>();
            Setup();
        }

        void Setup()
        {
            Transform sub = SeaLifeUtil.FindRoot(submarineName);
            if (sub == null)
            {
                Debug.LogWarning("[Helm] submarine not found: " + submarineName);
                return;
            }
            var found = new System.Collections.Generic.List<Part>();
            Transform rim = null;
            foreach (Transform t in sub.GetComponentsInChildren<Transform>(true))
            {
                if (System.Array.IndexOf(partNames, t.name) < 0 || !t.gameObject.activeInHierarchy)
                    continue;
                found.Add(new Part { t = t, pos = t.position, rot = t.rotation });
                if (t.name == rimName)
                    rim = t;
            }
            parts = found.ToArray();
            if (rim == null || rim.GetComponent<MeshFilter>() == null)
            {
                Debug.LogWarning("[Helm] wheel rim not found: " + rimName);
                return;
            }

            // Rim plane: the mesh's thinnest local axis is the wheel axis.
            Mesh mesh = rim.GetComponent<MeshFilter>().sharedMesh;
            Bounds b = mesh.bounds;
            Vector3 size = b.size;
            Vector3 localAxis = size.x <= size.y && size.x <= size.z ? Vector3.right
                              : size.y <= size.z ? Vector3.up : Vector3.forward;
            Center = rim.TransformPoint(b.center);
            Vector3 axis = rim.TransformDirection(localAxis).normalized;
            if (Vector3.Dot(axis, sub.forward) < 0f)   // the player stands behind the wheel, looking along the bow (+Z)
                axis = -axis;
            Axis = axis;

            // Rim tube centre radius from the mesh bounds (mesh data is not readable at runtime): outer radius
            // minus half the tube thickness (the thin axis is the tube's width).
            Vector3 worldSize = Vector3.Scale(size, rim.lossyScale);
            float thin = Mathf.Min(worldSize.x, Mathf.Min(worldSize.y, worldSize.z));
            float outer = Mathf.Max(worldSize.x, Mathf.Max(worldSize.y, worldSize.z)) * 0.5f;
            Radius = outer - thin * 0.5f;
            Ready = true;
        }

        /// <summary>Where <paramref name="ray"/> meets the wheel plane (in front of the ray); false if it is parallel or behind.</summary>
        public bool TryPlanePoint(Ray ray, out Vector3 point, out float distance)
        {
            point = default;
            distance = 0f;
            if (!Ready)
                return false;
            var plane = new Plane(Axis, Center);
            if (!plane.Raycast(ray, out distance) || distance <= 0f)
                return false;
            point = ray.GetPoint(distance);
            return true;
        }

        /// <summary>Offset of a plane point from the centre, in the wheel plane.</summary>
        public Vector3 Radial(Vector3 point) => Vector3.ProjectOnPlane(point - Center, Axis);

        void LateUpdate()
        {
            if (!Ready || drive == null)
                return;
            Quaternion turn = Quaternion.AngleAxis(-drive.VisualWheel, Axis);   // positive wheel = clockwise
            foreach (Part p in parts)
            {
                if (p.t == null) continue;
                p.t.SetPositionAndRotation(Center + turn * (p.pos - Center), turn * p.rot);
            }
        }
    }
}
