using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// The body pose of a player carrying a fire extinguisher (MAIN_GDD › Yangın söndürme), through the Humanoid IK
    /// pass: the right hand on the carry handle, the left hand on the nozzle. Sits on the Body next to the Animator
    /// (added by <see cref="PlayerAvatar"/>), like <see cref="PlayerPeriscopePose"/>; the look stays with
    /// <see cref="PlayerLookIK"/>.
    /// </summary>
    /// <remarks>
    /// Driven on every peer by the extinguisher's presenter. Grips are given from the player's feet, so the hands never
    /// lag behind a walking body; <see cref="HandOffset"/> tells how far the real hands ended up from them (a crouch
    /// lowers the body after the IK), so the bottle can stay in the hands.
    /// </remarks>
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public sealed class PlayerCarryPose : MonoBehaviour
    {
        public PlayerMotor motor;

        [Tooltip("Seconds to blend fully in or out.")]
        public float blendTime = 0.22f;

        [Header("Right hand (carry handle)")]
        [Tooltip("Wrist from the grip: x = outward, y = up, z = forward, metres.")]
        public Vector3 rightWrist = new Vector3(0.02f, 0.05f, -0.07f);
        [Tooltip("x = fingers tip down, y = fingers turned from the T-pose to the front, z = thumb up, degrees.")]
        public Vector3 rightHand = new Vector3(30f, 90f, 15f);

        [Header("Left hand (nozzle)")]
        public Vector3 leftWrist = new Vector3(0.03f, -0.05f, -0.08f);
        public Vector3 leftHand = new Vector3(60f, 75f, 70f);

        [Tooltip("Elbows from the grip: x = outward, y = up, z = forward, metres.")]
        public Vector3 elbow = new Vector3(0.28f, -0.25f, -0.3f);

        /// <summary>The current blend weight, 0..1 (eased).</summary>
        public float Weight => Mathf.SmoothStep(0f, 1f, weight);

        Animator animator;
        Transform rightBone, leftBone;
        Vector3 rightGrip, leftGrip;   // from the feet
        float weight, goal;
        bool wroteIK;

        void Awake()
        {
            animator = GetComponent<Animator>();
            if (animator != null && animator.isHuman)
            {
                rightBone = animator.GetBoneTransform(HumanBodyBones.RightHand);
                leftBone = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            }
        }

        /// <summary>Hold: grips in the space of the player's feet. Call every frame while carrying.</summary>
        public void Hold(Vector3 rightGripLocal, Vector3 leftGripLocal)
        {
            rightGrip = rightGripLocal;
            leftGrip = leftGripLocal;
            goal = 1f;
        }

        /// <summary>Lets go (blends back to the walk).</summary>
        public void Release() => goal = 0f;

        /// <summary>World distance of the real hand from its grip, after the whole pose is done (LateUpdate).</summary>
        public Vector3 HandOffset(bool right)
        {
            Transform bone = right ? rightBone : leftBone;
            if (bone == null || motor == null || weight <= 0f)
                return Vector3.zero;
            return (bone.position - WristOf(right)) * Weight;
        }

        Vector3 WristOf(bool right)
        {
            Vector3 w = right ? rightWrist : leftWrist;
            if (!right) w.x = -w.x;
            return motor.transform.TransformPoint((right ? rightGrip : leftGrip) + w);
        }

        void Update()
        {
            weight = Mathf.MoveTowards(weight, goal, blendTime > 0.0001f ? Time.deltaTime / blendTime : 1f);
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (animator == null || motor == null)
                return;
            if (weight <= 0f)
            {
                // IK weights stay on the Animator: zero them once after letting go.
                if (wroteIK)
                {
                    wroteIK = false;
                    SetWeights(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, 0f);
                    SetWeights(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, 0f);
                }
                return;
            }
            wroteIK = true;
            SetHand(true, AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, rightGrip, rightHand);
            SetHand(false, AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, leftGrip, leftHand);
        }

        void SetHand(bool right, AvatarIKGoal goalId, AvatarIKHint hintId, Vector3 grip, Vector3 angles)
        {
            float side = right ? 1f : -1f;
            Quaternion frame = motor.transform.rotation;
            // Same hand frame as PlayerPeriscopePose: identity = T-pose hand, palm down, fingers outward.
            Quaternion rot = frame
                             * Quaternion.AngleAxis(angles.x, Vector3.right)
                             * Quaternion.AngleAxis(-side * angles.y, Vector3.up)
                             * Quaternion.AngleAxis(-angles.z, Vector3.right);
            SetWeights(goalId, hintId, Weight);
            animator.SetIKPosition(goalId, WristOf(right));
            animator.SetIKRotation(goalId, rot);
            animator.SetIKHintPosition(hintId, motor.transform.TransformPoint(grip + new Vector3(side * elbow.x, elbow.y, elbow.z)));
        }

        void SetWeights(AvatarIKGoal goalId, AvatarIKHint hintId, float w)
        {
            animator.SetIKPositionWeight(goalId, w);
            animator.SetIKRotationWeight(goalId, w);
            animator.SetIKHintPositionWeight(hintId, 0.8f * w);
        }
    }
}
