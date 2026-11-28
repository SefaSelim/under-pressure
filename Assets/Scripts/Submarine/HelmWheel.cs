using Mirror;
using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Turns the helm wheel model, keeps the two grip points on its rim, and draws the pilot's own hands
    /// (wrist onward) on those grips (MAIN_GDD: Oyuncular — the pilot sees only their hands on the wheel; the other
    /// player sees the full body, its hands put on the same grips by PlayerHelmIK).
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

        [Header("Grips")]
        [Tooltip("Grip angle from the top of the wheel, degrees (10 and 2 o'clock = 60).")]
        public float gripAngle = 60f;
        [Tooltip("How far the fingers wrap over the rim, degrees toward the front.")]
        public float fingerWrap = 40f;

        [Header("Pilot's hands (wrist onward)")]
        [Tooltip("Submariner_HelmHands model; children named Hand_L and Hand_R, origin on the rim tube centre line (fingers curled around it), +Z fingers at the knuckles, +Y back of hand.")]
        public GameObject handsModel;
        [Tooltip("Wrist (hand bone) position in the grip frame; printed by build_helm_hands.py. The remote body's hand IK goes here.")]
        public Vector3 wristOffset = new Vector3(0f, 0.0655f, -0.1017f);
        public Material handsMaterial;

        /// <summary>Rim centre in world space at rest.</summary>
        public Vector3 Center { get; private set; }
        /// <summary>Wheel axis (normal of the rim plane), pointing away from the pilot.</summary>
        public Vector3 Axis { get; private set; }
        public float Radius { get; private set; }
        public Transform LeftGrip { get; private set; }
        public Transform RightGrip { get; private set; }
        /// <summary>Where the pilot stands: on the floor behind the wheel, facing the wheel.</summary>
        public Vector3 StandPoint { get; private set; }
        public float StandYaw { get; private set; }
        public bool Ready { get; private set; }

        struct Part { public Transform t; public Vector3 pos; public Quaternion rot; }
        Part[] parts;
        Vector3 restLeftPos, restRightPos;
        Quaternion restLeftRot, restRightRot;
        GameObject leftHand, rightHand;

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
            Vector3 pilotSide = sub.forward;   // the pilot stands behind the wheel, looking along the bow (+Z)
            if (Vector3.Dot(axis, pilotSide) < 0f)
                axis = -axis;
            Axis = axis;

            // Rim tube centre radius from the mesh bounds (mesh data is not readable at runtime): outer radius
            // minus half the tube thickness (the thin axis is the tube's width).
            Vector3 worldSize = Vector3.Scale(size, rim.lossyScale);
            float thin = Mathf.Min(worldSize.x, Mathf.Min(worldSize.y, worldSize.z));
            float outer = Mathf.Max(worldSize.x, Mathf.Max(worldSize.y, worldSize.z)) * 0.5f;
            Radius = outer - thin * 0.5f;

            // Grips at 10 and 2 o'clock as the pilot sees it.
            Vector3 top = Vector3.ProjectOnPlane(Vector3.up, Axis).normalized;
            if (top.sqrMagnitude < 0.01f)
                top = Vector3.ProjectOnPlane(sub.up, Axis).normalized;
            Vector3 right = Vector3.Cross(top, Axis).normalized;    // points to the pilot's right
            if (Vector3.Dot(right, sub.right) < 0f)
                right = -right;
            LeftGrip = MakeGrip("Helm_Grip_L", top, -right, out restLeftPos, out restLeftRot);
            RightGrip = MakeGrip("Helm_Grip_R", top, right, out restRightPos, out restRightRot);

            float standBack = drive != null && drive.settings != null ? drive.settings.standBehindWheel : 0.55f;
            Vector3 flatAxis = Vector3.ProjectOnPlane(Axis, Vector3.up).normalized;
            Vector3 stand = Center - flatAxis * standBack;
            stand.y = sub.position.y;   // the deck is at the submarine root's height
            StandPoint = stand;
            StandYaw = Quaternion.LookRotation(flatAxis, Vector3.up).eulerAngles.y;

            BuildHands();
            Ready = true;
        }

        Transform MakeGrip(string name, Vector3 top, Vector3 side, out Vector3 restPos, out Quaternion restRot)
        {
            float a = gripAngle * Mathf.Deg2Rad;
            Vector3 radial = (top * Mathf.Cos(a) + side * Mathf.Sin(a)).normalized;
            float w = fingerWrap * Mathf.Deg2Rad;
            // Fingers point out over the rim and wrap toward the front; the back of the hand faces the pilot.
            Vector3 fingers = (radial * Mathf.Cos(w) + Axis * Mathf.Sin(w)).normalized;
            Vector3 back = (-Axis * Mathf.Cos(w) + radial * Mathf.Sin(w)).normalized;
            restPos = Center + radial * Radius;
            restRot = Quaternion.LookRotation(fingers, back);
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(restPos, restRot);
            return go.transform;
        }

        void BuildHands()
        {
            if (handsModel == null)
                return;
            var model = Instantiate(handsModel, transform);
            model.name = "Helm_Hands";
            foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
            {
                if (child.name.StartsWith("Hand_L"))
                    leftHand = Attach(child, LeftGrip);
                else if (child.name.StartsWith("Hand_R"))
                    rightHand = Attach(child, RightGrip);
            }
            Destroy(model);
            SetHandsVisible(false);
        }

        GameObject Attach(Transform hand, Transform grip)
        {
            hand.SetParent(grip, false);
            hand.localPosition = Vector3.zero;
            hand.localRotation = Quaternion.identity;
            hand.localScale = Vector3.one;
            foreach (Renderer r in hand.GetComponentsInChildren<Renderer>(true))
            {
                if (handsMaterial != null)
                    r.sharedMaterial = handsMaterial;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            return hand.gameObject;
        }

        void SetHandsVisible(bool visible)
        {
            if (leftHand != null) leftHand.SetActive(visible);
            if (rightHand != null) rightHand.SetActive(visible);
        }

        void LateUpdate()
        {
            if (!Ready || drive == null)
                return;
            Quaternion turn = Quaternion.AngleAxis(drive.VisualWheel, Axis);
            foreach (Part p in parts)
            {
                if (p.t == null) continue;
                p.t.SetPositionAndRotation(Center + turn * (p.pos - Center), turn * p.rot);
            }
            LeftGrip.SetPositionAndRotation(Center + turn * (restLeftPos - Center), turn * restLeftRot);
            RightGrip.SetPositionAndRotation(Center + turn * (restRightPos - Center), turn * restRightRot);

            // Hands only for the local pilot.
            NetworkIdentity local = NetworkClient.localPlayer;
            SetHandsVisible(local != null && drive.helmOwner != 0 && drive.helmOwner == local.netId);
        }
    }
}
