using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// The body pose of a player using the periscope (MAIN_GDD: Periskop — the other players see the user with the
    /// eye against the eyecup and the hands on the handles), through the Humanoid IK pass: both hands on the grips,
    /// elbows out and down, head and chest pulled toward the eyepiece with the look-at. Sits on the Body next to the
    /// Animator (added by PlayerAvatar); the Animator layer needs IK Pass on.
    /// </summary>
    /// <remarks>
    /// Driven on every peer by the periscope station: <see cref="SetTargets"/> blends in, <see cref="ClearTargets"/>
    /// blends out. Recomputed from the animated pose every frame, so nothing accumulates. While <see cref="Active"/>,
    /// <see cref="PlayerLookIK"/> hands its look-at over to this component (blended here, so there is no pop).
    /// Hand rotations are derived from the grip and eye positions only (the grip empties' own axes are not used).
    /// </remarks>
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public sealed class PlayerPeriscopePose : MonoBehaviour
    {
        [Header("Blend")]
        [Tooltip("Seconds to blend fully in or out.")]
        public float blendTime = 0.25f;

        [Header("Look (face into the eyecup)")]
        [Tooltip("The look-at target sits this far beyond the eye point, along head → eye point, metres.")]
        public float lookBeyond = 1f;
        [Tooltip("Look-at body weight: how much the spine/chest bends toward the eyepiece (leans down when the eyes are above it).")]
        [Range(0f, 1f)] public float lookBodyWeight = 0.6f;
        [Tooltip("Look-at head weight.")]
        [Range(0f, 1f)] public float lookHeadWeight = 1f;
        [Tooltip("Look-at clamp weight (0 = unclamped, 1 = no motion).")]
        [Range(0f, 1f)] public float lookClampWeight = 0.35f;

        [Header("Hips")]
        [Tooltip("Extra hip drop at full weight, metres, only applied when the eyes are higher than the eye point. The feet are pinned where the clip put them. 0 = off.")]
        public float hipDrop = 0f;

        [Header("Hands")]
        [Tooltip("Hand IK position/rotation weight at full blend.")]
        [Range(0f, 1f)] public float handWeight = 1f;
        [Tooltip("Wrist goal relative to the grip, in the stance frame of the LEFT hand (x = outward, y = up, z = toward the eyepiece), metres. Mirrored for the right hand. The wrist sits behind and above the bar the fist closes on.")]
        public Vector3 wristOffset = new Vector3(0f, 0.03f, -0.07f);
        [Tooltip("Fingers turned from the T-pose (pointing sideways) to point toward the eyepiece, degrees. Mirrored for the right hand.")]
        public float handYaw = 90f;
        [Tooltip("Fingers tilted down over the bar, degrees (positive = knuckles forward, fingers down).")]
        public float handPitch = 20f;
        [Tooltip("Roll about the fingers, degrees (positive = thumbs turn up).")]
        public float handRoll = 0f;

        [Header("Elbows")]
        [Tooltip("Elbow hint weight at full blend.")]
        [Range(0f, 1f)] public float hintWeight = 0.8f;
        [Tooltip("Elbow hint relative to the grip for the LEFT arm (x = outward, y = up, z = toward the eyepiece), metres. Mirrored for the right arm.")]
        public Vector3 elbowHintOffset = new Vector3(0.25f, -0.3f, -0.2f);

        /// <summary>True while the pose has any weight (blending in, held, or blending out).</summary>
        public bool Active => weight > 0f;

        /// <summary>The current blend weight, 0..1 (eased).</summary>
        public float Weight => Mathf.SmoothStep(0f, 1f, weight);

        Animator animator;
        PlayerLookIK lookIK;
        Transform head;
        Vector3 headLocal;      // head in the Animator object's space at Awake (bind pose), so the look has no feedback
        bool hasHead;

        Transform eyeT, gripLT, gripRT;
        Vector3 eyePos, gripLPos, gripRPos;  // last known world positions (kept for the blend out)
        bool hasTargets;
        float weight, goal;
        bool wroteIK, wroteFeet;   // IK weights persist on the Animator: zero them once after blending out

        void Awake()
        {
            animator = GetComponent<Animator>();
            if (animator != null && animator.isHuman)
            {
                head = animator.GetBoneTransform(HumanBodyBones.Head);
                if (head != null)
                {
                    headLocal = transform.InverseTransformPoint(head.position);
                    hasHead = true;
                }
            }
        }

        /// <summary>Blend into the periscope pose: eye to <paramref name="eye"/>, hands on the two grips.</summary>
        /// <remarks>A null argument behaves like <see cref="ClearTargets"/>.</remarks>
        public void SetTargets(Transform eye, Transform gripLeft, Transform gripRight)
        {
            if (eye == null || gripLeft == null || gripRight == null)
            {
                ClearTargets();
                return;
            }
            eyeT = eye;
            gripLT = gripLeft;
            gripRT = gripRight;
            CacheTargets();
            hasTargets = true;
            goal = 1f;
        }

        /// <summary>Blend out of the periscope pose (the last target positions are held during the blend).</summary>
        public void ClearTargets()
        {
            CacheTargets();
            eyeT = gripLT = gripRT = null;
            goal = 0f;
        }

        void CacheTargets()
        {
            if (eyeT != null) eyePos = eyeT.position;
            if (gripLT != null) gripLPos = gripLT.position;
            if (gripRT != null) gripRPos = gripRT.position;
        }

        void Update()
        {
            float rate = blendTime > 0.0001f ? Time.deltaTime / blendTime : 1f;
            weight = Mathf.MoveTowards(weight, goal, rate);
            if (weight <= 0f && goal <= 0f)
                hasTargets = false;
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (animator == null)
                return;
            if (!hasTargets || weight <= 0f)
            {
                if (wroteIK)
                    ZeroIK();
                return;
            }
            wroteIK = true;
            CacheTargets();
            float w = Weight;

            Transform root = transform;
            Vector3 up = Vector3.up;

            // Stance frame: forward = toward the eyepiece (horizontal), right = character's right.
            Vector3 headRef = hasHead ? root.TransformPoint(headLocal) : root.position + up * (eyePos.y - root.position.y);
            Vector3 fwd = Vector3.ProjectOnPlane(eyePos - root.position, up);
            if (fwd.sqrMagnitude < 1e-4f)
                fwd = Vector3.ProjectOnPlane(root.forward, up);
            fwd.Normalize();
            Vector3 right = Vector3.Cross(up, fwd);
            Quaternion frame = Quaternion.LookRotation(fwd, up);

            // Whichever grip is on the character's left goes to the left hand (robust to swapped arguments).
            Vector3 gl = gripLPos, gr = gripRPos;
            if (Vector3.Dot(gr - gl, right) < 0f)
            {
                Vector3 t = gl; gl = gr; gr = t;
            }

            SetHand(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, gl, frame, -1f, w);
            SetHand(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, gr, frame, 1f, w);

            // Look: a point beyond the eye point along head → eye point, so the face goes into the eyecup.
            Vector3 toEye = eyePos - headRef;
            Vector3 lookDir = toEye.sqrMagnitude > 1e-4f ? toEye.normalized : fwd;
            Vector3 lookPos = eyePos + lookDir * lookBeyond;
            if (lookIK == null)
                lookIK = GetComponent<PlayerLookIK>();
            if (lookIK != null && lookIK.isActiveAndEnabled && lookIK.HasLook)
            {
                // PlayerLookIK stands down while Active; blend from its look to ours in the one call that counts.
                animator.SetLookAtWeight(1f,
                    Mathf.Lerp(lookIK.bodyWeight, lookBodyWeight, w),
                    Mathf.Lerp(lookIK.headWeight, lookHeadWeight, w),
                    0f,
                    Mathf.Lerp(lookIK.clampWeight, lookClampWeight, w));
                animator.SetLookAtPosition(Vector3.Lerp(lookIK.LookPosition, lookPos, w));
            }
            else
            {
                animator.SetLookAtWeight(w, lookBodyWeight, lookHeadWeight, 0f, lookClampWeight);
                animator.SetLookAtPosition(lookPos);
            }

            // Optional hip drop when the eyes are above the eye point; feet pinned where the clip put them.
            if (hipDrop > 0f && headRef.y > eyePos.y)
            {
                Vector3 lf = animator.GetIKPosition(AvatarIKGoal.LeftFoot);
                Vector3 rf = animator.GetIKPosition(AvatarIKGoal.RightFoot);
                Quaternion lfr = animator.GetIKRotation(AvatarIKGoal.LeftFoot);
                Quaternion rfr = animator.GetIKRotation(AvatarIKGoal.RightFoot);
                float drop = Mathf.Min(hipDrop, headRef.y - eyePos.y) * w;
                animator.bodyPosition -= up * drop;
                SetFoot(AvatarIKGoal.LeftFoot, lf, lfr, w);
                SetFoot(AvatarIKGoal.RightFoot, rf, rfr, w);
                wroteFeet = true;
            }
        }

        /// <summary>Writes zero weights once after the blend out, so no goal stays pulled toward a stale point.</summary>
        void ZeroIK()
        {
            wroteIK = false;
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f);
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 0f);
            animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0f);
            if (wroteFeet)
            {
                wroteFeet = false;
                animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 0f);
                animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 0f);
                animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, 0f);
                animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, 0f);
            }
            // The look-at belongs to PlayerLookIK again (it may already have written this frame's look); zero it only without one.
            if (lookIK == null || !lookIK.isActiveAndEnabled || !lookIK.HasLook)
                animator.SetLookAtWeight(0f);
        }

        /// <param name="side">-1 for the left hand, +1 for the right (mirrors the lateral offsets and angles).</param>
        void SetHand(AvatarIKGoal goalId, AvatarIKHint hintId, Vector3 grip, Quaternion frame, float side, float w)
        {
            // Offsets are authored with x = outward: outward is -right for the left hand, +right for the right.
            Vector3 wrist = grip + frame * new Vector3(side * wristOffset.x, wristOffset.y, wristOffset.z);
            // Humanoid hand goals: identity (with the body frame) = T-pose hand, fingers along ∓X, palm down, thumb forward.
            // Yaw turns the fingers toward the eyepiece (left +yaw, right -yaw), pitch tips them down over the bar,
            // roll turns about the fingers (same sign on both hands: -X roll lifts the thumb on either side).
            Quaternion rot = frame
                             * Quaternion.AngleAxis(handPitch, Vector3.right)
                             * Quaternion.AngleAxis(-side * handYaw, Vector3.up)
                             * Quaternion.AngleAxis(-handRoll, Vector3.right);
            Vector3 hint = grip + frame * new Vector3(side * elbowHintOffset.x, elbowHintOffset.y, elbowHintOffset.z);

            float hw = handWeight * w;
            animator.SetIKPositionWeight(goalId, hw);
            animator.SetIKRotationWeight(goalId, hw);
            animator.SetIKPosition(goalId, wrist);
            animator.SetIKRotation(goalId, rot);
            animator.SetIKHintPositionWeight(hintId, hintWeight * w);
            animator.SetIKHintPosition(hintId, hint);
        }

        void SetFoot(AvatarIKGoal goalId, Vector3 pos, Quaternion rot, float w)
        {
            animator.SetIKPositionWeight(goalId, w);
            animator.SetIKRotationWeight(goalId, w);
            animator.SetIKPosition(goalId, pos);
            animator.SetIKRotation(goalId, rot);
        }
    }
}
