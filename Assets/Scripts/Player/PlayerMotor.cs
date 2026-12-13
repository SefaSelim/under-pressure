using Mirror;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Player
{
    /// <summary>
    /// First-person walking and looking for the local player: Move/Look from the project-wide Input System actions,
    /// a CharacterController with gravity, Sprint (Shift) to run, Ctrl held to crouch, right mouse button held to zoom;
    /// no jump (MAIN_GDD: Oyuncular ve baglanti).
    /// </summary>
    /// <remarks>
    /// Owner-driven: the owner moves itself and NetworkTransform (client to server) carries position and yaw;
    /// <see cref="pitch"/> and <see cref="crouching"/> are client-to-server SyncVars so the other player sees where this
    /// one looks and that it crouches (the body pose is <see cref="PlayerCrouchPose"/>).
    /// Esc frees the cursor, a click locks it again; no input while the invite list or Steam overlay is open.
    /// </remarks>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class PlayerMotor : NetworkBehaviour
    {
        [Tooltip("Walking speed, m/s.")]
        public float walkSpeed = 2.0f;

        [Tooltip("Running speed while Sprint (Shift) is held, m/s.")]
        public float runSpeed = 4.0f;

        [Tooltip("Degrees per pixel of mouse movement.")]
        public float lookSensitivity = 0.1f;

        [Tooltip("Up/down look limit, degrees.")]
        public float pitchLimit = 80f;

        public float gravity = -9.81f;

        [Header("Crouch (Ctrl held)")]
        [Tooltip("How far the eyes come down when fully crouched, metres.")]
        public float crouchDrop = 0.7f;
        [Tooltip("Walking speed while crouched, m/s (no running).")]
        public float crouchSpeed = 1.0f;
        [Tooltip("How fast the body goes down and up, crouch amount per second.")]
        public float crouchRate = 5f;

        [Header("Zoom (right mouse button held)")]
        [Tooltip("Field of view while zoomed, as a fraction of the normal one.")]
        [Range(0.2f, 1f)] public float zoomFovFactor = 0.42f;
        [Tooltip("How fast the view zooms in and out, 1/s.")]
        public float zoomRate = 10f;
        [Tooltip("Look sensitivity while zoomed, as a fraction of the normal one.")]
        [Range(0.1f, 1f)] public float zoomLookFactor = 0.5f;

        [Tooltip("Turns up and down with the view; the camera follows it.")]
        public Transform cameraPivot;

        /// <summary>Up/down look angle in degrees (positive = down), owner to server to others.</summary>
        [SyncVar] public float pitch;

        /// <summary>Ctrl held: the owner crouches (owner to server to others).</summary>
        [SyncVar] public bool crouching;

        /// <summary>0 standing … 1 fully crouched, eased on every peer from <see cref="crouching"/>.</summary>
        public float CrouchAmount { get; private set; }

        /// <summary>0 normal view … 1 fully zoomed (owner only).</summary>
        public float ZoomAmount { get; private set; }

        /// <summary>Horizontal speed this frame, m/s (owner only; others measure it from their transform).</summary>
        public float PlanarSpeed { get; private set; }

        /// <summary>True while the owner holds Sprint and moves (owner only).</summary>
        public bool IsRunning { get; private set; }

        /// <summary>True when local input is blocked (window unfocused, overlay open, cursor free).</summary>
        public bool InputIsBlocked => InputBlocked;

        /// <summary>Set by a station while the player drags a knob: no looking.</summary>
        [System.NonSerialized] public bool lookLocked;

        /// <summary>
        /// Set while the player looks through the periscope (MAIN_GDD › Periskop): no walking, crouching or turning the
        /// body, and Esc does not free the cursor (the periscope reads E / Esc to step away). The station moves the body.
        /// </summary>
        [System.NonSerialized] public bool stationLocked;

        /// <summary>
        /// Set while the player carries something with both hands (a fire extinguisher, MAIN_GDD › Yangın söndürme):
        /// walking, running, crouching and talking stay; nothing else can be used except an
        /// <see cref="Interaction.IHandsFullTarget"/>.
        /// </summary>
        [System.NonSerialized] public bool handsFull;

        /// <summary>A station used Esc this frame (stepping away from the periscope): it does not free the cursor too.</summary>
        [System.NonSerialized] public int escapeConsumedFrame = -1;

        CharacterController controller;
        InputAction moveAction;
        InputAction lookAction;
        InputAction sprintAction;
        float localPitch;
        float verticalSpeed;

        // Unfocused windows take no input: with Run In Background on, two instances on one PC (and an Editor
        // in the background) would otherwise both read the same keyboard and mouse.
        static bool InputBlocked => !Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen
                                    || Cursor.lockState != CursorLockMode.Locked;

        float pivotBaseY;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot != null)
                pivotBaseY = cameraPivot.localPosition.y;
        }

        void LateUpdate()
        {
            // Every peer eases the crouch so the eyes (owner) and the body pose (everyone) go down smoothly.
            CrouchAmount = Mathf.MoveTowards(CrouchAmount, crouching ? 1f : 0f, crouchRate * Time.deltaTime);
            if (cameraPivot != null)
            {
                Vector3 lp = cameraPivot.localPosition;
                lp.y = pivotBaseY - crouchDrop * Mathf.SmoothStep(0f, 1f, CrouchAmount);
                cameraPivot.localPosition = lp;
            }
        }

        public override void OnStartLocalPlayer()
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions != null)
            {
                moveAction = actions.FindAction("Player/Move", throwIfNotFound: false);
                lookAction = actions.FindAction("Player/Look", throwIfNotFound: false);
                sprintAction = actions.FindAction("Player/Sprint", throwIfNotFound: false);
                actions.FindActionMap("Player", throwIfNotFound: false)?.Enable();
            }
            if (moveAction == null || lookAction == null)
                Debug.LogError("[Player] Player/Move or Player/Look is missing from the project-wide input actions.");
            localPitch = 0f;
            LockCursor(true);
        }

        public override void OnStopLocalPlayer()
        {
            LockCursor(false);
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Update()
        {
            if (!isLocalPlayer)
                return;

            HandleCursor();
            bool blocked = InputBlocked;

            // Look: yaw on the body, pitch on the camera pivot. Mouse delta is already per frame.
            Mouse mouseNow = Mouse.current;
            bool zoom = !blocked && mouseNow != null && mouseNow.rightButton.isPressed;
            ZoomAmount = Mathf.MoveTowards(ZoomAmount, zoom ? 1f : 0f, zoomRate * Time.deltaTime);
            float sens = lookSensitivity * UnderPressure.Menu.GameSettings.MouseSensitivity * Mathf.Lerp(1f, zoomLookFactor, ZoomAmount);
            Vector2 look = !blocked && !lookLocked && !stationLocked && lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
            if (UnderPressure.Menu.GameSettings.InvertY) look.y = -look.y;   // main menu › Oynanış (cached per frame: cheap PlayerPrefs read)
            transform.Rotate(0f, look.x * sens, 0f, Space.Self);
            localPitch = Mathf.Clamp(localPitch - look.y * sens, -pitchLimit, pitchLimit);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(localPitch, 0f, 0f);
            if (Mathf.Abs(localPitch - pitch) > 0.25f)
                pitch = localPitch;

            if (stationLocked)
            {
                // At the periscope: the station places the body; nothing walks, crouches or falls here.
                if (crouching)
                    crouching = false;
                IsRunning = false;
                verticalSpeed = 0f;
                PlanarSpeed = 0f;
                return;
            }

            // Walk.
            Vector2 move = !blocked && moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            Vector3 planar = transform.right * move.x + transform.forward * move.y;
            Keyboard kbNow = Keyboard.current;
            bool crouch = !blocked && kbNow != null && (kbNow.leftCtrlKey.isPressed || kbNow.rightCtrlKey.isPressed);
            if (crouch != crouching)
                crouching = crouch;
            IsRunning = !crouch && !blocked && sprintAction != null && sprintAction.IsPressed() && move.sqrMagnitude > 0.01f;
            planar = Vector3.ClampMagnitude(planar, 1f) * (crouch ? crouchSpeed : IsRunning ? runSpeed : walkSpeed);

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -1f;
            verticalSpeed += gravity * Time.deltaTime;

            controller.Move((planar + Vector3.up * verticalSpeed) * Time.deltaTime);
            Vector3 v = controller.velocity;
            PlanarSpeed = new Vector3(v.x, 0f, v.z).magnitude;
        }

        void HandleCursor()
        {
            if (!Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen)
                return;
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (Cursor.lockState == CursorLockMode.Locked && kb != null && kb.escapeKey.wasPressedThisFrame && !stationLocked
                && Time.frameCount != escapeConsumedFrame)
            {
                // Esc in the dive opens the settings window (MAIN_GDD › Ayarlar), not during the ending films (Esc skips
                // them there); without the menu's look it only frees the cursor
                bool ending = UnderPressure.Intro.EndingRun.Any || UnderPressure.Intro.OutroDirector.Playing;
                if (ending || !UnderPressure.Menu.InGameSettings.Open())
                    LockCursor(false);
            }
            else if (Cursor.lockState != CursorLockMode.Locked && mouse != null && mouse.leftButton.wasPressedThisFrame)
                LockCursor(true);
        }
    }
}
