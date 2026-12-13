using Mirror;
using UnderPressure.SubmarineSystems;
using UnderPressure.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Player
{
    /// <summary>
    /// What each player looks like. The local player sees no limbs of their own (the full body still casts its
    /// shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in
    /// full. Drives the Animator's <c>Speed</c>; <see cref="PlayerLookIK"/> turns the head and chest with the look.
    /// </summary>
    /// <remarks>
    /// The camera is not parented to the player: it is moved in LateUpdate, so it survives the player object being
    /// destroyed when the host closes or a join switches rooms. The head stays partly level while the hull rolls and
    /// pitches (<see cref="SubmarineDriveSettings.cameraLean"/>), so the cabin appears to lean into turns
    /// (MAIN_GDD: Sürüş). Purely local visuals; nothing networked here.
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

        /// <summary>
        /// While set, the view is taken from this transform instead of the eyes (the periscope's outer head, MAIN_GDD ›
        /// Periskop): position and rotation as they are, no head lean, at <see cref="viewOverrideFov"/>.
        /// </summary>
        [System.NonSerialized] public Transform viewOverride;
        [System.NonSerialized] public float viewOverrideFov;
        [System.NonSerialized] public float viewOverrideNearClip;

        /// <summary>The local player's crosshair/prompt overlay (null on remote players).</summary>
        public CrosshairHUD Hud { get; private set; }

        Camera viewCamera;
        float baseFov;
        float baseNearClip;
        SubmarineDrive drive;
        Vector3 lastPosition;
        float smoothedSpeed;

        void Awake()
        {
            lastPosition = transform.position;
            // Crouch pose on the body (every peer: the others see this player crouch).
            if (animator != null && animator.GetComponent<PlayerCrouchPose>() == null)
                animator.gameObject.AddComponent<PlayerCrouchPose>().motor = motor;
            // One shadow per character: from the light that lights it most (every peer).
            if (animator != null && animator.GetComponent<CharacterShadowLight>() == null)
                animator.gameObject.AddComponent<CharacterShadowLight>();
            // Periscope pose (eyes on the eyepiece, hands on the grips), driven by the periscope on every peer.
            if (animator != null && animator.GetComponent<PlayerPeriscopePose>() == null)
                animator.gameObject.AddComponent<PlayerPeriscopePose>();
            // Both hands on a carried fire extinguisher, driven by its presenter on every peer.
            if (animator != null && animator.GetComponent<PlayerCarryPose>() == null)
                animator.gameObject.AddComponent<PlayerCarryPose>().motor = motor;
            // Boots on the deck (every peer: own steps flat, the other player's from their feet).
            if (GetComponent<UnderPressure.Audio.PlayerFootsteps>() == null)
                gameObject.AddComponent<UnderPressure.Audio.PlayerFootsteps>().motor = motor;
        }

        public override void OnStartLocalPlayer()
        {
            foreach (Renderer r in bodyRenderers)
                if (r != null)
                    r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            viewCamera = Camera.main;
            if (viewCamera == null)
                Debug.LogError("[Player] no Main Camera in the scene to look through.");
            else
            {
                baseFov = UnderPressure.Menu.GameSettings.FieldOfView;   // main menu › Oynanış (default = the scene camera's 62.6°)
                viewCamera.fieldOfView = baseFov;
                baseNearClip = viewCamera.nearClipPlane;
            }
            Hud = CrosshairHUD.Create();
            var steps = GetComponent<UnderPressure.Audio.PlayerFootsteps>();
            if (steps != null)
            {
                steps.local = true;
                steps.Configure();
            }
            // The deep-water ambience starts once this player is in the cabin (not during the intro).
            UnderPressure.Audio.CabinAmbience.Ensure();
            // The calm background music too (waits for the opening, goes away for the ending films).
            UnderPressure.Audio.GameMusic.Ensure();
        }

        public override void OnStopLocalPlayer()
        {
            UnderPressure.Menu.InGameSettings.CloseAny();
            viewOverride = null;
            if (viewCamera != null && baseFov > 0f)
            {
                viewCamera.fieldOfView = baseFov;
                viewCamera.nearClipPlane = baseNearClip;
            }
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
                // A teleport-sized jump (spawn, room switch) is not walking.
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
            if (!isLocalPlayer || viewCamera == null || motor == null || motor.cameraPivot == null)
                return;
            if (baseFov > 0f)
                baseFov = UnderPressure.Menu.GameSettings.FieldOfView;   // live: the in-game settings window (Esc) can change it
            float zoom = Mathf.SmoothStep(0f, 1f, motor.ZoomAmount);
            if (viewOverride != null)
            {
                // Through the periscope: the outer head is fixed to the hull, so it rolls and pitches with it.
                viewCamera.transform.SetPositionAndRotation(viewOverride.position, viewOverride.rotation);
                float fov = viewOverrideFov > 0f ? viewOverrideFov : baseFov;
                viewCamera.fieldOfView = fov * Mathf.Lerp(1f, motor.zoomFovFactor, zoom);
                if (viewOverrideNearClip > 0f)
                    viewCamera.nearClipPlane = viewOverrideNearClip;
                return;
            }
            if (baseNearClip > 0f && !Mathf.Approximately(viewCamera.nearClipPlane, baseNearClip))
                viewCamera.nearClipPlane = baseNearClip;
            // Station view kick (v0.12: oxygen burst etc.) on top of the head pose.
            Quaternion rot = motor.cameraPivot.rotation * ViewKick.Evaluate(Time.deltaTime);
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            if (drive != null && drive.settings != null)
            {
                // The cabin is the frame here; an upright head turns against the hull's roll and pitch.
                float lean = drive.settings.cameraLean;
                rot = Quaternion.AngleAxis(-drive.Roll * lean, Vector3.forward)
                    * Quaternion.AngleAxis(-drive.Pitch * drive.settings.cameraPitchLean, Vector3.right) * rot;
                if (drive.impactFeel != null)
                    rot = rot * drive.impactFeel.ShakeRotation;   // hull impact shake, in view space
            }
            viewCamera.transform.SetPositionAndRotation(motor.cameraPivot.position, rot);
            // Right mouse button: zoom in (narrower field of view).
            if (baseFov > 0f)
                viewCamera.fieldOfView = baseFov * Mathf.Lerp(1f, motor.zoomFovFactor, zoom);
        }
    }
}
