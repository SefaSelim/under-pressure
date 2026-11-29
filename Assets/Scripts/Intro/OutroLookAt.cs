using UnityEngine;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Turns a finale stand-in's head toward a point through the Humanoid look-at IK (shot 3 of the victory finale: the
    /// sonar man lifts his head and the two comrades look at each other). Sits next to the Animator; recomputed from the
    /// animated pose every frame, like <see cref="UnderPressure.Player.PlayerLookIK"/>. Needs IK Pass on the layer.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class OutroLookAt : MonoBehaviour
    {
        public Vector3 target;
        [Range(0f, 1f)] public float weight;
        [Range(0f, 1f)] public float bodyWeight = 0.15f;
        [Range(0f, 1f)] public float headWeight = 0.9f;

        Animator animator;

        void Awake() => animator = GetComponent<Animator>();

        void OnAnimatorIK(int layerIndex)
        {
            if (animator == null)
                return;
            animator.SetLookAtWeight(weight, bodyWeight, headWeight, 0f, 0.6f);
            animator.SetLookAtPosition(target);
        }
    }
}
