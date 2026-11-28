using Mirror;
using UnderPressure.SubmarineSystems;
using UnderPressure.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Player
{
    /// <summary>
    /// Local player's use of the helm (MAIN_GDD: Sürüş): look at the helm through the crosshair and press E to take
    /// it; while steering, horizontal mouse movement turns the wheel; E again leaves. The server decides who holds
    /// the helm (<see cref="SubmarineDrive.helmOwner"/>); this only asks and follows.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInteractor : NetworkBehaviour
    {
        [Tooltip("Collider name that counts as the helm (Interior_Collision › HelmStation).")]
        public string helmColliderName = "HelmStation";

        PlayerMotor motor;
        PlayerAvatar avatar;
        SubmarineDrive drive;
        HelmWheel helm;
        InputAction interactAction;
        float localWheel;
        float lastSend;
        float lastSentWheel = float.NaN;
        bool requested;

        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            avatar = GetComponent<PlayerAvatar>();
        }

        public override void OnStartLocalPlayer()
        {
            interactAction = InputSystem.actions?.FindAction("Player/Interact", throwIfNotFound: false);
        }

        bool FindHelm()
        {
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            if (drive != null && helm == null)
                helm = drive.GetComponent<HelmWheel>();
            return drive != null && helm != null && helm.Ready && drive.settings != null;
        }

        void Update()
        {
            if (!isLocalPlayer || motor == null || !FindHelm())
                return;

            bool iAmPilot = drive.helmOwner != 0 && drive.helmOwner == netId;
            // WasPressedThisFrame follows the button itself, so Interact's Hold interaction does not delay it.
            bool interactPressed = !motor.InputIsBlocked && interactAction != null && interactAction.WasPressedThisFrame();
            CrosshairHUD hud = avatar != null ? avatar.Hud : null;

            // Follow the server's decision.
            if (iAmPilot && !motor.Seated)
            {
                motor.EnterSeat(helm.StandPoint, helm.StandYaw, drive.settings.seatedPitch);
                localWheel = drive.wheel;
                requested = false;
            }
            else if (!iAmPilot && motor.Seated)
            {
                motor.ExitSeat();
                drive.SetOwnerPreview(false, 0f);
            }

            if (motor.Seated)
            {
                if (hud != null) { hud.SetCrosshairVisible(false); hud.SetPrompt(null); }
                if (!motor.InputIsBlocked)
                {
                    float max = drive.settings.wheelMax;
                    localWheel = Mathf.Clamp(localWheel + motor.LookDeltaX * drive.settings.wheelPerPixel, -max, max);
                }
                drive.SetOwnerPreview(true, localWheel);
                if (Time.unscaledTime - lastSend >= drive.settings.steerSendInterval && !Mathf.Approximately(localWheel, lastSentWheel))
                {
                    drive.CmdSteer(localWheel);
                    lastSentWheel = localWheel;
                    lastSend = Time.unscaledTime;
                }
                if (interactPressed)
                {
                    drive.CmdSteer(localWheel);
                    drive.CmdLeaveHelm();
                    drive.SetOwnerPreview(false, 0f);
                    motor.ExitSeat();   // the server frees the helm a moment later
                }
                return;
            }

            // Walking: is the crosshair on the helm?
            if (hud != null) hud.SetCrosshairVisible(true);
            bool onHelm = false;
            Camera cam = Camera.main;
            if (cam != null && Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit,
                    drive.settings.interactDistance, ~0, QueryTriggerInteraction.Collide))
                onHelm = hit.collider.name == helmColliderName;

            if (hud != null)
                hud.SetPrompt(onHelm ? (drive.HelmFree ? "E  —  Dümen" : "Dümen dolu") : null);
            if (onHelm && interactPressed && drive.HelmFree && !requested)
            {
                drive.CmdTakeHelm();
                requested = true;
            }
            if (!onHelm)
                requested = false;
        }
    }
}
