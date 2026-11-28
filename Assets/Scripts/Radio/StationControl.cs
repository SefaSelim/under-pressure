using UnderPressure.Radio.Logic;
using UnityEngine;

namespace UnderPressure.Radio
{
    public enum StationControlKind : byte
    {
        KnobLeft,
        KnobRight,
        Direction,
        Key,
        Backspace,
        Enter,
    }

    /// <summary>
    /// One clickable part of the radio and sonar station (a knob, a direction button or a key).
    /// Added at runtime by <see cref="RadioSonarPresenter"/>; builds its own trigger box from the part's meshes so the
    /// FBX and the prefab get no colliders. Animates its own press and hover.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StationControl : MonoBehaviour
    {
        public StationControlKind kind;
        public RadioDirection direction;
        public char letter;
        public string label;

        /// <summary>Local axis the part moves along when pressed (buttons +Y, keys −Z; SYSTEM_MAP).</summary>
        public Vector3 pressAxis = Vector3.zero;

        public RadioSonarStation Station { get; private set; }

        Vector3 restPosition;
        Vector3 restScale;
        float pressDepth = 0.006f;
        float latchedDepth;
        float pressAmount;      // 0..1 current
        float pressVelocity;
        float pressHoldUntil;
        float hover;            // 0..1
        bool hovered;

        public bool IsKnob => kind == StationControlKind.KnobLeft || kind == StationControlKind.KnobRight;
        public int KnobSide => kind == StationControlKind.KnobRight ? 1 : 0;

        public void Init(RadioSonarStation station, float depth, float latched)
        {
            Station = station;
            pressDepth = depth;
            latchedDepth = latched;
            restPosition = transform.localPosition;
            restScale = transform.localScale;
            BuildTrigger();
        }

        void BuildTrigger()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null)
                box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;

            bool any = false;
            var b = new Bounds();
            foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null)
                    continue;
                // Skip nested controls (none today, but keeps a parent from swallowing a child's box).
                StationControl owner = mf.GetComponentInParent<StationControl>();
                if (owner != null && owner != this)
                    continue;
                Bounds mb = mf.sharedMesh.bounds;
                Vector3 c = mb.center, e = mb.extents;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = c + Vector3.Scale(e, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 local = transform.InverseTransformPoint(mf.transform.TransformPoint(corner));
                    if (!any) { b = new Bounds(local, Vector3.zero); any = true; }
                    else b.Encapsulate(local);
                }
            }
            if (!any)
                b = new Bounds(Vector3.zero, Vector3.one * 0.02f);

            // Thin parts (screens, key caps) get a minimum thickness so a ray at an angle still finds them.
            Vector3 lossy = transform.lossyScale;
            Vector3 size = b.size;
            for (int i = 0; i < 3; i++)
            {
                float s = Mathf.Abs(lossy[i]) > 1e-5f ? Mathf.Abs(lossy[i]) : 1f;
                size[i] = Mathf.Max(size[i], 0.01f / s);
            }
            box.center = b.center;
            box.size = size;
        }

        /// <summary>Plays the press: in quickly, out on a spring.</summary>
        public void Press()
        {
            pressHoldUntil = Time.unscaledTime + 0.07f;
            pressAmount = 1f;
            pressVelocity = 0f;
        }

        public void SetHovered(bool on) => hovered = on;

        void LateUpdate()
        {
            if (Station == null)
                return;
            float dt = Time.unscaledDeltaTime;

            // Hover: a small, quick swell so the player knows what the click will hit.
            hover = Mathf.MoveTowards(hover, hovered ? 1f : 0f, dt * 10f);
            float swell = 1f + 0.05f * Mathf.SmoothStep(0f, 1f, hover);
            transform.localScale = restScale * swell;

            if (pressAxis == Vector3.zero)
                return;

            float target = 0f;
            if (Time.unscaledTime < pressHoldUntil)
                target = 1f;
            else if (kind == StationControlKind.Direction && Station.Pressed == direction && pressDepth > 0f)
                target = latchedDepth / pressDepth;

            // Under-damped spring back for a little mechanical bounce.
            const float stiffness = 900f, damping = 30f;
            float accel = stiffness * (target - pressAmount) - damping * pressVelocity;
            pressVelocity += accel * dt;
            pressAmount += pressVelocity * dt;
            pressAmount = Mathf.Clamp(pressAmount, -0.25f, 1.1f);
            // pressAxis is the part's own local axis and pressDepth is in metres; localPosition lives in the parent's
            // (possibly scaled) space, so convert through world space.
            Vector3 worldOffset = transform.TransformDirection(pressAxis.normalized) * (pressDepth * pressAmount);
            Transform parent = transform.parent;
            transform.localPosition = restPosition + (parent != null ? parent.InverseTransformVector(worldOffset) : worldOffset);
        }

        void OnDisable()
        {
            if (Station == null)
                return;
            transform.localPosition = restPosition;
            transform.localScale = restScale;
        }
    }
}
