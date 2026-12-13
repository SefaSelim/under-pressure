using UnderPressure.Interaction;
using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// A helm lever on the console right of the wheel (MAIN_GDD: Sürüş): SKOR is the notched speed lever
    /// (Stop / Slow / Half / Full), DIFF the nose lever (forward = nose down, back = nose up). Grabbed with the left
    /// mouse button like the wheel; moving the view up pushes the lever forward. The lever arm is drawn at the
    /// drive's value for this control (the holder's own input on their machine).
    /// </summary>
    /// <remarks>
    /// Sits on a lever instance from Helm_Levers.fbx: a child named "*_Arm" whose origin is the pivot; the arm swings
    /// about its parent's X axis. Which way is "forward" (toward the bow) is measured at start, so the model's axis
    /// conversion does not matter.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HelmLever : MonoBehaviour, IHelmControl
    {
        public SubmarineDrive drive;
        public HelmControlId controlId = HelmControlId.Speed;

        [Tooltip("Weight, clicks and stops of the controls. Empty: the lever follows the value exactly (jam boat).")]
        public HelmFeel feel;

        [Tooltip("Swing each way from upright, degrees.")]
        public float maxAngle = 35f;

        [Tooltip("Name suffix of the swinging arm child (origin at the pivot).")]
        public string armSuffix = "_Arm";

        [Tooltip("Exact name of the arm anywhere under the submarine (SubmarineV2: the lever model sits in the room's prefab). Empty: the child with the suffix above.")]
        public string armName = "";

        [Tooltip("Knob radius, metres (the grab point is the knob's centre).")]
        public float knobRadius = 0.022f;

        [Tooltip("Submarine root (its forward is the bow).")]
        public string submarineName = "UnderPressure_Submarine";

        Transform arm;
        Quaternion restLocal;
        float sign = 1f;
        Vector3 tipLocal;
        float armLength = 0.12f;

        // drag state (local player only)
        Plane dragPlane;
        Vector3 dragUp;
        Vector3 lastPoint;
        float dragAngle;

        public HelmControlId ControlId => controlId;

        [Tooltip("Name shown above the crosshair while it is on the lever (empty: by control, HIZ KOLU / YÜKSEKLİK KOLU).")]
        public string label = "";
        public string Label => !string.IsNullOrEmpty(label) ? label
            : controlId == HelmControlId.Speed ? "HIZ KOLU" : "YÜKSEKLİK KOLU";
        public bool Ready { get; private set; }
        public Vector3 GrabCenter => Knob;
        public Vector3 Pivot => arm != null ? arm.position : transform.position;
        public Vector3 Knob => arm != null ? arm.TransformPoint(tipLocal) : transform.position;

        void Start()
        {
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            Transform sub = SeaLifeUtil.FindRoot(submarineName);
            if (!string.IsNullOrEmpty(armName))
                arm = ModelPart.Find(sub, armName);
            else
                foreach (Transform t in GetComponentsInChildren<Transform>(true))
                    if (t != transform && t.name.EndsWith(armSuffix))
                        arm = t;
            if (arm == null)
            {
                Debug.LogWarning("[Lever] no arm (" + (string.IsNullOrEmpty(armName) ? "*" + armSuffix : armName) + ") for " + name);
                return;
            }
            restLocal = arm.localRotation;

            // The knob is the arm mesh's far end (the arm stands up along its local +Y at rest).
            MeshFilter mf = arm.GetComponent<MeshFilter>();
            float top = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.max.y : 0.14f;
            tipLocal = new Vector3(0f, top - knobRadius, 0f);
            armLength = Mathf.Max(0.02f, Vector3.Distance(arm.TransformPoint(tipLocal), arm.position));

            // Positive angle = knob toward the bow.
            Vector3 bow = sub != null ? sub.forward : Vector3.forward;
            SetAngle(10f); Vector3 a = Knob;
            SetAngle(-10f); Vector3 b = Knob;
            if (Vector3.Dot(a - b, bow) < 0f)
                sign = -1f;
            SetAngle(0f);
            Ready = true;
        }

        void SetAngle(float angle) =>
            arm.localRotation = Quaternion.AngleAxis(sign * angle, Vector3.right) * restLocal;

        int Notches => drive != null && drive.settings != null ? Mathf.Max(2, drive.settings.NotchCount) : 4;

        /// <summary>Lever angle for a control value (forward positive).</summary>
        public float AngleFor(float value)
        {
            if (controlId == HelmControlId.Speed)
                return Mathf.Lerp(-maxAngle, maxAngle, Mathf.Clamp01(value / (Notches - 1)));
            return Mathf.Clamp(value, -1f, 1f) * maxAngle;   // nose: forward = nose down = positive
        }

        public float ValueFor(float angle)
        {
            float u = maxAngle > 0f ? Mathf.Clamp(angle / maxAngle, -1f, 1f) : 0f;
            if (controlId == HelmControlId.Speed)
                return (u + 1f) * 0.5f * (Notches - 1);
            return u;
        }

        void LateUpdate()
        {
            if (!Ready || drive == null)
                return;
            SetAngle(AngleFor(feel != null ? feel.Shown(controlId) : drive.VisualValue(controlId)));
        }

        // ------------------------------------------------------------------ IHelmControl

        public bool TryAim(Ray ray, SubmarineDriveSettings s, out float distance)
        {
            distance = 0f;
            if (!Ready)
                return false;
            // Nearest the view ray passes to the arm (pivot → knob), sampled; the knob counts with its radius.
            Vector3 p = Pivot, q = Knob;
            float best = float.MaxValue;
            for (int i = 0; i <= 8; i++)
            {
                Vector3 x = Vector3.Lerp(p, q, i / 8f);
                float along = Vector3.Dot(x - ray.origin, ray.direction);
                if (along <= 0f)
                    continue;
                float gap = Vector3.Distance(ray.origin + ray.direction * along, x) - (i == 8 ? knobRadius : 0f);
                if (gap < best) { best = gap; distance = along; }
            }
            return best <= s.leverGrabRadius && distance <= s.interactDistance;
        }

        public void BeginDrag(Ray ray, float value, SubmarineDriveSettings s)
        {
            dragAngle = AngleFor(value);
            dragPlane = new Plane(-ray.direction, Knob);
            dragUp = Vector3.ProjectOnPlane(Vector3.up, ray.direction).normalized;
            lastPoint = dragPlane.Raycast(ray, out float t) ? ray.GetPoint(t) : Knob;
        }

        public float Drag(Ray ray, SubmarineDriveSettings s)
        {
            if (dragPlane.Raycast(ray, out float t))
            {
                Vector3 point = ray.GetPoint(t);
                // Moving the view up pushes the lever forward (toward the bow).
                float up = Vector3.Dot(point - lastPoint, dragUp);
                dragAngle = Mathf.Clamp(dragAngle + up / armLength * Mathf.Rad2Deg * s.leverDragGain, -maxAngle, maxAngle);
                lastPoint = point;
            }
            return ValueFor(dragAngle);
        }
    }
}
