using Mirror;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Player
{
    /// <summary>
    /// First-person walking and looking for the local player: Move/Look from the project-wide Input System actions,
    /// a CharacterController with gravity, Sprint (Shift) to run; no jump (MAIN_GDD: Oyuncular ve baglanti). While
    /// seated at the helm (EnterSeat/ExitSeat, driven by PlayerInteractor) walking stops and mouse X becomes
    /// LookDeltaX for the wheel (MAIN_GDD: Sürüş).
    /// </summary>
    /// <remarks>
    /// Owner-driven: the owner moves itself and NetworkTransform (client to server) carries position and yaw;
    /// <see cref="pitch"/> is a client-to-server SyncVar so the other player sees where this one looks.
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

        [Tooltip("Turns up and down with the view; the camera follows it.")]
        public Transform cameraPivot;

        /// <summary>Up/down look angle in degrees (positive = down), owner to server to others.</summary>
        [SyncVar] public float pitch;

        /// <summary>Horizontal speed this frame, m/s (owner only; others measure it from their transform).</summary>
        public float PlanarSpeed { get; private set; }

        /// <summary>True while the owner holds Sprint and moves (owner only).</summary>
        public bool IsRunning { get; private set; }

        /// <summary>True while this player steers at the helm (owner only): no walking, view locked.</summary>
        public bool Seated { get; private set; }

        /// <summary>Raw horizontal look input this frame in pixels (owner only); the helm uses it to steer.</summary>
        public float LookDeltaX { get; private set; }

        /// <summary>True when local input is blocked (window unfocused, overlay open, cursor free).</summary>
        public bool InputIsBlocked => InputBlocked;

        CharacterController controller;
        Vector3 seatedFrom;
        InputAction moveAction;
        InputAction lookAction;
        InputAction sprintAction;
        float localPitch;
        float verticalSpeed;

        // Unfocused windows take no input: with Run In Background on, two instances on one PC (and an Editor
        // in the background) would otherwise both read the same keyboard and mouse.
        static bool InputBlocked => !Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen
                                    || Cursor.lockState != CursorLockMode.Locked;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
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
            Vector2 look = !blocked && lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
            LookDeltaX = look.x;

            if (Seated)
            {
                // At the helm the view is locked; the mouse turns the wheel (PlayerInteractor reads LookDeltaX).
                PlanarSpeed = 0f;
                IsRunning = false;
                if (Mathf.Abs(localPitch - pitch) > 0.25f)
                    pitch = localPitch;
                return;
            }

            transform.Rotate(0f, look.x * lookSensitivity, 0f, Space.Self);
            localPitch = Mathf.Clamp(localPitch - look.y * lookSensitivity, -pitchLimit, pitchLimit);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(localPitch, 0f, 0f);
            if (Mathf.Abs(localPitch - pitch) > 0.25f)
                pitch = localPitch;

            // Walk.
            Vector2 move = !blocked && moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            Vector3 planar = transform.right * move.x + transform.forward * move.y;
            IsRunning = !blocked && sprintAction != null && sprintAction.IsPressed() && move.sqrMagnitude > 0.01f;
            planar = Vector3.ClampMagnitude(planar, 1f) * (IsRunning ? runSpeed : walkSpeed);

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -1f;
            verticalSpeed += gravity * Time.deltaTime;

            controller.Move((planar + Vector3.up * verticalSpeed) * Time.deltaTime);
            Vector3 v = controller.velocity;
            PlanarSpeed = new Vector3(v.x, 0f, v.z).magnitude;
        }

        /// <summary>
        /// Owner only: stand at the helm facing the wheel, view locked at <paramref name="seatPitch"/>.
        /// The owner-driven NetworkTransform carries the new position to the other player.
        /// </summary>
        public void EnterSeat(Vector3 standPoint, float yaw, float seatPitch)
        {
            if (Seated)
                return;
            seatedFrom = transform.position;
            Seated = true;
            controller.enabled = false;
            transform.SetPositionAndRotation(standPoint, Quaternion.Euler(0f, yaw, 0f));
            localPitch = seatPitch;
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(localPitch, 0f, 0f);
            verticalSpeed = 0f;
        }

        /// <summary>Owner only: leave the helm and walk again from where the player stood before.</summary>
        public void ExitSeat()
        {
            if (!Seated)
                return;
            Seated = false;
            transform.position = seatedFrom;
            controller.enabled = true;
        }

        void HandleCursor()
        {
            if (!Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen)
                return;
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (Cursor.lockState == CursorLockMode.Locked && kb != null && kb.escapeKey.wasPressedThisFrame)
                LockCursor(false);
            else if (Cursor.lockState != CursorLockMode.Locked && mouse != null && mouse.leftButton.wasPressedThisFrame)
                LockCursor(true);
        }
    }
}
