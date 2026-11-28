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
    public sealed class HelmWheel : MonoBehaviour, IHelmControl
    {
        public SubmarineDrive drive;

        [Tooltip("Name of the submarine root in the scene.")]
        public string submarineName = "UnderPressure_Submarine";
        public string rimName = "Helm_Bakelite_Wheel_Rim";
        [Header("Centre mark")]
        [Tooltip("Hub part the centre mark sits on (its face toward the player).")]
        public string hubName = "Helm_Wheel_Hub_Cap";
        [Tooltip("Centre mark: ivory dot diameter and dark ring diameter, metres.")]
        public float markDot = 0.022f, markRing = 0.036f;
        [Tooltip("Materials for the mark, found by name on the console (the levers use them).")]
        public string markDotMaterial = "UP_paper", markRingMaterial = "UP_ink";
        [Tooltip("Straight-ahead mark: a faint worn band on the top of the rim (turns with the wheel), width along the rim, metres.")]
        public float topMarkWidth = 0.014f;
        [Tooltip("Band brightness: the hub dot's ivory times this (low = faint, worn).")]
        [Range(0f, 1f)] public float topMarkStrength = 0.45f;

        [Tooltip("Name shown above the crosshair while it is on the wheel.")]
        public string label = "DİREKSİYON";
        public string Label => label;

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

        // ---- IHelmControl (drag state is local: only the local player drags on this machine)
        Vector3 lastRadial;
        float dragValue;

        public HelmControlId ControlId => HelmControlId.Wheel;
        public Vector3 GrabCenter => Center;

        public bool TryAim(Ray ray, SubmarineDriveSettings s, out float distance)
        {
            if (!TryPlanePoint(ray, out Vector3 point, out distance) || distance > s.interactDistance)
                return false;
            float r = Radial(point).magnitude;
            return r <= Radius * s.grabReach && r >= s.minGrabRadius;
        }

        public void BeginDrag(Ray ray, float value, SubmarineDriveSettings s)
        {
            dragValue = value;
            lastRadial = TryPlanePoint(ray, out Vector3 point, out _) ? Radial(point) : Vector3.zero;
        }

        public float Drag(Ray ray, SubmarineDriveSettings s)
        {
            if (TryPlanePoint(ray, out Vector3 point, out _))
            {
                Vector3 radial = Radial(point);
                if (radial.magnitude >= s.minGrabRadius && lastRadial.sqrMagnitude > 0f)
                {
                    // Turn by the angle the crosshair swept around the centre since last frame, stopping at the lock.
                    // SignedAngle about the axis (pointing away from the player) is negative for a clockwise sweep
                    // as the player sees it; clockwise = positive wheel = steer right.
                    float delta = -Vector3.SignedAngle(lastRadial, radial, Axis);
                    dragValue = Mathf.Clamp(dragValue + delta, -s.wheelMax, s.wheelMax);
                }
                if (radial.magnitude >= s.minGrabRadius)
                    lastRadial = radial;
            }
            return dragValue;
        }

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
            BuildCentreMark(sub);
            BuildTopMark(sub, rim, thin);
            Ready = true;
        }

        /// <summary>
        /// A small inlaid mark on the hub's face (an ivory dot in a dark ring) so the wheel's centre reads at a glance
        /// (user, 2026-11-28). It turns with the wheel; it has no collider.
        /// </summary>
        void BuildCentreMark(Transform sub)
        {
            Transform hub = null;
            foreach (Part p in parts) if (p.t.name == hubName) hub = p.t;
            float front = 0f;   // how far toward the player (along -Axis) the hub's face is from the centre
            if (hub != null && hub.GetComponent<MeshFilter>() != null)
            {
                Bounds hb = hub.GetComponent<MeshFilter>().sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 c = hb.center + Vector3.Scale(hb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    front = Mathf.Max(front, -Vector3.Dot(hub.TransformPoint(c) - Center, Axis));
                }
            }
            Material dotMat = null, ringMat = null;
            var roots = new System.Collections.Generic.List<Transform> { sub };
            if (drive != null && drive.speedLever != null) roots.Add(drive.speedLever.transform.root);
            foreach (Transform root in roots)
                foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
                    foreach (Material m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        if (dotMat == null && m.name == markDotMaterial) dotMat = m;
                        if (ringMat == null && m.name == markRingMaterial) ringMat = m;
                    }
            Mesh disc = DiscMesh(24);
            Quaternion face = Quaternion.LookRotation(-Axis, Vector3.ProjectOnPlane(sub.up, Axis));   // disc normal toward the player
            GameObject Make(string name, Material mat, float diameter, float lift)
            {
                var go = new GameObject(name);
                go.transform.SetParent(hub != null ? hub : transform, true);
                go.transform.SetPositionAndRotation(Center - Axis * (front + lift), face);
                go.transform.localScale = Vector3.one;
                go.transform.localScale = new Vector3(diameter / go.transform.lossyScale.x * go.transform.localScale.x,
                                                      diameter / go.transform.lossyScale.y * go.transform.localScale.y,
                                                      0.001f / go.transform.lossyScale.z * go.transform.localScale.z);
                go.AddComponent<MeshFilter>().sharedMesh = disc;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat != null ? mat : (hub != null ? hub.GetComponent<Renderer>()?.sharedMaterial : null);
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                return go;
            }
            Make("Helm_Wheel_CentreRing", ringMat, markRing, 0.0008f);
            Make("Helm_Wheel_CentreDot", dotMat, markDot, 0.0016f);
        }

        /// <summary>
        /// A faint worn band across the top of the rim when the wheel is straight (user, 2026-11-28: show the wheel's
        /// middle, but not loudly), like the tape mark on a car's wheel. Parented to the rim, so it turns with it and
        /// its position tells how far the wheel is turned. No collider, no shadow.
        /// </summary>
        void BuildTopMark(Transform sub, Transform rim, float tube)
        {
            Renderer rimRenderer = rim.GetComponent<Renderer>();
            Material rimMat = rimRenderer != null ? rimRenderer.sharedMaterial : null;
            Material ivory = null;
            foreach (Renderer r in sub.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material m in r.sharedMaterials)
                    if (m != null && m.name == markDotMaterial) { ivory = m; break; }
                if (ivory != null) break;
            }
            if (rimMat == null && ivory == null)
                return;
            // A muted, worn ivory: the hub dot's ivory darkened (the rim's own texture is dark with a white tint, so
            // tinting the rim material would not give a soft light band).
            var mat = new Material(ivory != null ? ivory : rimMat) { name = "Helm_Wheel_TopMark (runtime)" };
            if (mat.HasProperty("_BaseColor"))
            {
                Color c = mat.GetColor("_BaseColor") * topMarkStrength;
                c.a = 1f;
                mat.SetColor("_BaseColor", c);
            }
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.2f);

            Vector3 up = Vector3.ProjectOnPlane(sub.up, Axis).normalized;      // 12 o'clock on the rim
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Helm_Wheel_TopMark";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(rim, true);
            go.transform.SetPositionAndRotation(Center + up * Radius, Quaternion.LookRotation(Axis, up));
            // LookRotation(Axis, up): local x runs along the rim there, y outward, z along the axis. Slightly larger than
            // the tube so it wraps it like a painted band (the rim's scale is uniform).
            Vector3 world = new Vector3(topMarkWidth, tube * 1.06f, tube * 1.06f);
            Vector3 ls = rim.lossyScale;
            go.transform.localScale = new Vector3(world.x / Mathf.Max(1e-5f, ls.x), world.y / Mathf.Max(1e-5f, ls.y), world.z / Mathf.Max(1e-5f, ls.z));
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>A flat unit disc (diameter 1) in the XY plane, drawn from both sides, lit as facing +Z.</summary>
        static Mesh DiscMesh(int seg)
        {
            var v = new Vector3[seg + 1];
            var n = new Vector3[seg + 1];
            var tri = new int[seg * 6];
            v[0] = Vector3.zero; n[0] = Vector3.forward;
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                v[i + 1] = new Vector3(Mathf.Cos(a) * 0.5f, Mathf.Sin(a) * 0.5f, 0f);
                n[i + 1] = Vector3.forward;   // local +Z faces the player
                int j = (i + 1) % seg + 1;
                tri[i * 6] = 0; tri[i * 6 + 1] = i + 1; tri[i * 6 + 2] = j;      // one side
                tri[i * 6 + 3] = 0; tri[i * 6 + 4] = j; tri[i * 6 + 5] = i + 1;  // the other side
            }
            var m = new Mesh { name = "HelmCentreDisc", vertices = v, normals = n, triangles = tri };
            m.RecalculateBounds();
            return m;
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
