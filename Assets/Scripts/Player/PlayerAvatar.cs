using Mirror;
using UnderPressure.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Player
{
    /// <summary>
    /// What each player looks like. The local player sees no limbs of their own (the full body still casts its
    /// shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in
    /// full. Drives the Animator's <c>Speed</c>; <see cref="PlayerLookIK"/> turns the head and chest with the look,
    /// <see cref="PlayerHelmIK"/> puts the hands on the wheel while steering.
    /// </summary>
    /// <remarks>
    /// The camera is not parented to the player: it is moved in LateUpdate, so it survives the player object being
    /// destroyed when the host closes or a join switches rooms. Purely local visuals; nothing networked here.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerAvatar : NetworkBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");

        public PlayerMotor motor;
        public Animator animator;

        [Tooltip("The full body renderer(s): shadows only for the local player.")]
        public Renderer[] bodyRenderers;

        [Tooltip("Smoothing for the remote walk speed, 1/s.")]
        public float speedSmoothing = 10f;

        /// <summary>The local player's crosshair/prompt overlay (null on remote players).</summary>
        public CrosshairHUD Hud { get; private set; }

        Camera viewCamera;
        Vector3 lastPosition;
        float smoothedSpeed;

        void Awake()
        {
            lastPosition = transform.position;
        }

        public override void OnStartLocalPlayer()
        {
            foreach (Renderer r in bodyRenderers)
                if (r != null)
                    r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            viewCamera = Camera.main;
            if (viewCamera == null)
                Debug.LogError("[Player] no Main Camera in the scene to look through.");
            Hud = CrosshairHUD.Create();
        }

        public override void OnStopLocalPlayer()
        {
            viewCamera = null;
            if (Hud != null)
                Destroy(Hud.gameObject);
            Hud = null;
        }

        void OnDestroy()
        {
            if (Hud != null)
                Destroy(Hud.gameObject);
        }

        void Update()
        {
            if (animator == null)
                return;
            float speed;
            if (isLocalPlayer && motor != null)
            {
                speed = motor.PlanarSpeed;
            }
            else
            {
                Vector3 delta = transform.position - lastPosition;
                delta.y = 0f;
                float measured = Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;
                // A jump to the helm (seat snap) is not walking.
                if (measured > 12f)
                    measured = 0f;
                smoothedSpeed = Mathf.Lerp(smoothedSpeed, measured, 1f - Mathf.Exp(-speedSmoothing * Time.deltaTime));
                speed = smoothedSpeed;
            }
            lastPosition = transform.position;
            animator.SetFloat(SpeedId, speed);
        }

        void LateUpdate()
        {
            if (isLocalPlayer && viewCamera != null && motor != null && motor.cameraPivot != null)
                viewCamera.transform.SetPositionAndRotation(motor.cameraPivot.position, motor.cameraPivot.rotation);
        }
    }
}
