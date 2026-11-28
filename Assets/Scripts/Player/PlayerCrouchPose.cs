using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// The crouch as the other players see it (MAIN_GDD: Oyuncular ve bağlantı — Ctrl ile çömelme): there is no crouch
    /// clip, so the walk/idle pose is bent after the Animator every frame by <see cref="PlayerMotor.CrouchAmount"/>:
    /// the hips come down, each leg is solved as a two-bone chain so the feet stay where the clip put them (knees bend
    /// forward), and the spine leans a little forward. Sits on the Body next to the Animator (added by PlayerAvatar).
    /// </summary>
    /// <remarks>
    /// Runs in LateUpdate on the animated pose, which the Animator rewrites every frame, so nothing accumulates.
    /// The hip drop is a share of the eye drop (the lean brings the head down the rest of the way). Local visual on
    /// every peer from the synced crouch flag.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerCrouchPose : MonoBehaviour
    {
        public PlayerMotor motor;
        [Tooltip("Hip drop at full crouch, as a share of the eye drop (PlayerMotor.crouchDrop).")]
        [Range(0f, 1f)] public float hipShare = 0.72f;
        [Tooltip("Forward lean of the spine at full crouch, degrees (split over spine and chest).")]
        public float lean = 22f;

        Animator animator;
        Transform hips, spine, chest;
        Transform lThigh, lKnee, lFoot, rThigh, rKnee, rFoot;

        void Awake()
        {
            animator = GetComponent<Animator>();
            if (animator == null || !animator.isHuman)
                return;
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            lThigh = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            lKnee = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            lFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rThigh = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            rKnee = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            rFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        }

        void LateUpdate()
        {
            if (motor == null || hips == null || lThigh == null || rThigh == null)
                return;
            float k = Mathf.SmoothStep(0f, 1f, motor.CrouchAmount);
            if (k <= 0.001f)
                return;
            Transform root = motor.transform;
            Vector3 up = root.up, fwd = root.forward, right = root.right;

            // Feet where the clip put them (world), before anything moves.
            Vector3 lFootPos = lFoot.position, rFootPos = rFoot.position;
            Quaternion lFootRot = lFoot.rotation, rFootRot = rFoot.rotation;

            // Hips down (and a touch back, so the weight stays over the feet).
            float drop = motor.crouchDrop * hipShare * k;
            hips.position += -up * drop - fwd * (0.08f * k);

            SolveLeg(lThigh, lKnee, lFoot, lFootPos, fwd);
            SolveLeg(rThigh, rKnee, rFoot, rFootPos, fwd);
            lFoot.rotation = lFootRot;
            rFoot.rotation = rFootRot;

            // Lean forward over the knees.
            float a = lean * k;
            if (spine != null) spine.rotation = Quaternion.AngleAxis(a * 0.5f, right) * spine.rotation;
            if (chest != null) chest.rotation = Quaternion.AngleAxis(a * 0.5f, right) * chest.rotation;
        }

        /// <summary>Two-bone solve: keeps the foot at <paramref name="target"/>, bending the knee toward <paramref name="bendDir"/>.</summary>
        static void SolveLeg(Transform thigh, Transform knee, Transform foot, Vector3 target, Vector3 bendDir)
        {
            Vector3 h = thigh.position;
            float a = Vector3.Distance(h, knee.position);
            float b = Vector3.Distance(knee.position, foot.position);
            Vector3 toTarget = target - h;
            float d = Mathf.Clamp(toTarget.magnitude, Mathf.Abs(a - b) + 0.001f, a + b - 0.001f);
            Vector3 dir = toTarget.normalized;
            // Angle at the hip between the hip→foot line and the thigh (law of cosines).
            float cosA = Mathf.Clamp((a * a + d * d - b * b) / (2f * a * d), -1f, 1f);
            float sinA = Mathf.Sqrt(1f - cosA * cosA);
            Vector3 perp = Vector3.ProjectOnPlane(bendDir, dir).normalized;
            Vector3 kneeTarget = h + dir * (a * cosA) + perp * (a * sinA);

            thigh.rotation = Quaternion.FromToRotation(knee.position - h, kneeTarget - h) * thigh.rotation;
            knee.rotation = Quaternion.FromToRotation(foot.position - knee.position, target - knee.position) * knee.rotation;
        }
    }
}
