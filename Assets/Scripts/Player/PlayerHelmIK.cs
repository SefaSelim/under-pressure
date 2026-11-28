using Mirror;
using UnderPressure.SubmarineSystems;
using UnityEngine;

namespace UnderPressure.Player
{
    /// <summary>
    /// Puts both hands of a player's body on the helm wheel grips while that player steers (MAIN_GDD: the other
    /// player sees the pilot's full body with the hands on the wheel, at the same grips where the pilot sees their
    /// own hands). Humanoid hand IK on the Body's Animator; runs on every peer from the synced helm owner.
    /// </summary>
    /// <remarks>
    /// Unity's Humanoid hand goal rotation: identity = T-pose hand, fingers along -X (left) / +X (right), palm down.
    /// The grip frame is +Z fingers, +Y back of hand, so the goal is rebuilt from those two directions.
    /// </remarks>
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public sealed class PlayerHelmIK : MonoBehaviour
    {
        public PlayerMotor motor;

        [Tooltip("How fast the hands move onto / off the wheel, 1/s.")]
        public float blendSpeed = 6f;
        [Range(0f, 1f)] public float rotationWeight = 0.85f;
        [Tooltip("Elbow hint: metres out to the side, down and back from each grip.")]
        public Vector3 elbowHint = new Vector3(0.35f, -0.35f, -0.25f);

        Animator animator;
        NetworkIdentity identity;
        SubmarineDrive drive;
        HelmWheel helm;
        float weight;

        void Awake()
        {
            animator = GetComponent<Animator>();
            identity = GetComponentInParent<NetworkIdentity>();
        }

        bool OnHelm()
        {
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            if (drive != null && helm == null)
                helm = drive.GetComponent<HelmWheel>();
            return identity != null && drive != null && helm != null && helm.Ready
                   && drive.helmOwner != 0 && drive.helmOwner == identity.netId;
        }

        void Update()
        {
            float target = OnHelm() ? 1f : 0f;
            weight = Mathf.MoveTowards(weight, target, blendSpeed * Time.deltaTime);
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (weight <= 0f || helm == null || !helm.Ready)
                return;
            Transform root = motor != null ? motor.transform : transform.root;
            Apply(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, helm.LeftGrip, root, -1f);
            Apply(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, helm.RightGrip, root, 1f);
        }

        void Apply(AvatarIKGoal goal, AvatarIKHint hint, Transform grip, Transform root, float side)
        {
            Vector3 fingers = grip.forward;
            Vector3 back = grip.up;
            // T-pose hand: fingers along -X (left) / +X (right), back of hand +Y.
            Vector3 xAxis = side < 0f ? -fingers : fingers;
            Quaternion rot = Quaternion.LookRotation(Vector3.Cross(xAxis, back), back);

            animator.SetIKPositionWeight(goal, weight);
            animator.SetIKRotationWeight(goal, weight * rotationWeight);
            Vector3 wrist = grip.TransformPoint(helm.wristOffset);   // the hand bone is the wrist, not the grip
            animator.SetIKPosition(goal, wrist);
            animator.SetIKRotation(goal, rot);

            Vector3 hintPos = wrist + root.right * (elbowHint.x * side) + Vector3.up * elbowHint.y + root.forward * elbowHint.z;
            animator.SetIKHintPositionWeight(hint, weight);
            animator.SetIKHintPosition(hint, hintPos);
        }
    }
}
