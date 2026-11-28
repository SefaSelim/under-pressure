using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// First-person arms that always stay on screen and move a little: a walk/run bob tied to the steps, a lag
    /// sway when the view turns, and a slow breathing drift when standing. Sits on the view-arms object under
    /// <c>Player/CameraPivot</c>; purely local and cosmetic (only the local player's arms renderer is on).
    /// </summary>
    /// <remarks>
    /// All smoothing is frame-rate independent (1 - exp(-k dt)). The base pose comes from the model itself
    /// (Submariner_ViewArms.fbx is authored with its origin at the eye); <see cref="offset"/> nudges it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ViewArmsSway : MonoBehaviour
    {
        public PlayerMotor motor;

        [Header("Base placement (camera space)")]
        public Vector3 offset = Vector3.zero;
        public Vector3 rotationOffset = Vector3.zero;

        [Header("Step bob")]
        [Tooltip("Metres of side-to-side / up-down movement at walking speed.")]
        public Vector2 bobAmount = new Vector2(0.010f, 0.012f);
        [Tooltip("Steps per metre walked (one bob cycle = two steps).")]
        public float stepsPerMetre = 1.35f;
        [Tooltip("How much stronger the bob gets when running (1 = same).")]
        public float runBobScale = 1.6f;
        [Tooltip("Degrees of roll swing per step at walking speed.")]
        public float bobRoll = 0.8f;

        [Header("Look sway")]
        [Tooltip("Degrees of arm lag per degree/second of view turn.")]
        public float swayPerDegPerSec = 0.012f;
        public float swayMax = 4f;
        [Tooltip("How fast the sway catches up, 1/s.")]
        public float swayFollow = 9f;

        [Header("Idle breathing")]
        public float breathAmount = 0.0025f;
        public float breathRate = 0.35f;

        float phase;
        float bobWeight;
        Vector2 sway;
        Quaternion lastLook;
        bool hasLast;

        void OnEnable()
        {
            hasLast = false;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;

            float speed = motor != null ? motor.PlanarSpeed : 0f;
            float walk = motor != null && motor.walkSpeed > 0f ? motor.walkSpeed : 2f;

            // Step bob: phase follows distance walked, amplitude follows speed (fades in/out smoothly).
            phase += speed * stepsPerMetre * Mathf.PI * dt;
            float targetWeight = Mathf.Clamp01(speed / walk);
            if (motor != null && motor.IsRunning)
                targetWeight *= runBobScale;
            bobWeight = Mathf.Lerp(bobWeight, targetWeight, 1f - Mathf.Exp(-8f * dt));
            float bx = Mathf.Sin(phase) * bobAmount.x * bobWeight;
            float by = -Mathf.Abs(Mathf.Cos(phase)) * bobAmount.y * bobWeight;
            float roll = Mathf.Sin(phase) * bobRoll * bobWeight;

            // Look sway: the arms lag behind fast turns of the view, then settle.
            Quaternion look = transform.parent != null ? transform.parent.rotation : transform.rotation;
            Vector2 target = Vector2.zero;
            if (hasLast)
            {
                Vector3 e = (Quaternion.Inverse(lastLook) * look).eulerAngles;
                float yawRate = Mathf.DeltaAngle(0f, e.y) / dt;
                float pitchRate = Mathf.DeltaAngle(0f, e.x) / dt;
                target = new Vector2(-yawRate, -pitchRate) * swayPerDegPerSec;
                target = Vector2.ClampMagnitude(target, swayMax);
            }
            lastLook = look;
            hasLast = true;
            sway = Vector2.Lerp(sway, target, 1f - Mathf.Exp(-swayFollow * dt));

            // Breathing when standing still.
            float breath = Mathf.Sin(Time.time * breathRate * Mathf.PI * 2f) * breathAmount * (1f - Mathf.Clamp01(bobWeight));

            transform.localPosition = offset + new Vector3(bx, by + breath, 0f);
            transform.localRotation = Quaternion.Euler(rotationOffset) * Quaternion.Euler(sway.y, sway.x, roll);
        }
    }
}
