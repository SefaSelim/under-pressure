using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from
    /// <see cref="PlayerMotor.pitch"/>), through the Humanoid look-at IK. Sits on the Body (next to the Animator);
    /// the Animator layer needs IK Pass on.
    /// </summary>
    /// <remarks>
    /// The IK is recomputed from the animated pose every frame, so it never accumulates (a bone rotated by hand
    /// in LateUpdate did, and bent the body over backwards). Local visual only.
    /// </remarks>
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public sealed class PlayerLookIK : MonoBehaviour
    {
        public PlayerMotor motor;

        [Range(0f, 1f)] public float bodyWeight = 0.25f;
        [Range(0f, 1f)] public float headWeight = 0.8f;
        [Range(0f, 1f)] public float clampWeight = 0.6f;

        [Tooltip("How quickly the look follows the synced pitch, 1/s.")]
        public float followSpeed = 12f;

        Animator animator;
        float smoothedPitch;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (motor == null || motor.cameraPivot == null)
                return;
            smoothedPitch = Mathf.Lerp(smoothedPitch, motor.pitch, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));
            Transform root = motor.transform;
            Vector3 direction = Quaternion.AngleAxis(smoothedPitch, root.right) * root.forward;
            animator.SetLookAtWeight(1f, bodyWeight, headWeight, 0f, clampWeight);
            animator.SetLookAtPosition(motor.cameraPivot.position + direction * 3f);
        }
    }
}
