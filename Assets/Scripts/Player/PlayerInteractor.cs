using Mirror;
using UnderPressure.SubmarineSystems;
using UnderPressure.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Player
{
    /// <summary>
    /// Local player's hands-free use of the helm wheel (MAIN_GDD: Sürüş): put the crosshair on any part of the wheel
    /// (the crosshair dot turns into a hand icon, faded when someone else holds the wheel), hold the left mouse button
    /// and drag; the hand stays while dragging. The crosshair stays in the centre and the view keeps turning with the
    /// mouse; the wheel turns so the grabbed point keeps pointing at where the crosshair meets the wheel's plane, up
    /// to the wheel's lock. Releasing leaves the wheel where it is. No seat, nothing is drawn of the player.
    /// </summary>
    /// <remarks>
    /// The server decides who holds the wheel (<see cref="SubmarineDrive.helmOwner"/>, one player at a time); this
    /// machine turns its own wheel at once (owner preview) and sends the angle; the final angle travels with the
    /// release so it cannot be lost.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerInteractor : NetworkBehaviour
    {
        PlayerMotor motor;
        PlayerAvatar avatar;
        SubmarineDrive drive;
        HelmWheel helm;

        bool dragging;
        Vector3 lastRadial;       // grabbed direction in the wheel plane, last frame
        float localWheel;
        float lastSend;
        float lastSentWheel = float.NaN;
        float releaseHoldUntil;   // keep showing our own angle until the server's catches up

        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            avatar = GetComponent<PlayerAvatar>();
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

            SubmarineDriveSettings s = drive.settings;
            CrosshairHUD hud = avatar != null ? avatar.Hud : null;
            Camera cam = Camera.main;
            Mouse mouse = Mouse.current;
            bool blocked = motor.InputIsBlocked || cam == null || mouse == null;
            bool heldByOther = drive.helmOwner != 0 && drive.helmOwner != netId;

            if (dragging)
            {
                bool tooFar = Vector3.Distance(cam != null ? cam.transform.position : helm.Center, helm.Center) > s.releaseDistance;
                if (blocked || !mouse.leftButton.isPressed || heldByOther || tooFar)
                {
                    Release();
                }
                else
                {
                    Drag(cam, s);
                    if (hud != null) hud.SetHandIcon(true);   // holding: the hand stays in the dot's place
                    return;
                }
            }

            // Let go a moment ago: keep our angle on screen until the server's synced angle matches it.
            if (releaseHoldUntil > 0f && (Time.unscaledTime > releaseHoldUntil || Mathf.Abs(drive.wheel - localWheel) < 0.5f))
            {
                drive.SetOwnerPreview(false, 0f);
                releaseHoldUntil = 0f;
            }

            Vector3 radial = default;
            bool onWheel = !blocked && AimedAtWheel(cam, s, out radial);
            if (hud != null)
                hud.SetHandIcon(onWheel, !heldByOther);

            if (onWheel && !heldByOther && mouse.leftButton.wasPressedThisFrame)
            {
                dragging = true;
                lastRadial = radial;
                localWheel = drive.VisualWheel;
                releaseHoldUntil = 0f;
                drive.SetOwnerPreview(true, localWheel);
                drive.CmdTakeHelm();
            }
        }

        bool AimedAtWheel(Camera cam, SubmarineDriveSettings s, out Vector3 radial)
        {
            radial = default;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (!helm.TryPlanePoint(ray, out Vector3 point, out float distance) || distance > s.interactDistance)
                return false;
            radial = helm.Radial(point);
            float r = radial.magnitude;
            return r <= helm.Radius * s.grabReach && r >= s.minGrabRadius;
        }

        void Drag(Camera cam, SubmarineDriveSettings s)
        {
            // The view turns with the mouse as usual; the crosshair (screen centre) is the pointer.
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (helm.TryPlanePoint(ray, out Vector3 point, out _))
            {
                Vector3 radial = helm.Radial(point);
                if (radial.magnitude >= s.minGrabRadius)
                {
                    // Turn by the angle the pointer swept around the centre since last frame, stopping at the lock.
                    // SignedAngle about the axis (pointing away from the player) is negative for a clockwise sweep
                    // as the player sees it; clockwise = positive wheel = steer right.
                    float delta = -Vector3.SignedAngle(lastRadial, radial, helm.Axis);
                    localWheel = Mathf.Clamp(localWheel + delta, -s.wheelMax, s.wheelMax);
                    lastRadial = radial;
                }
            }

            drive.SetOwnerPreview(true, localWheel);
            if (drive.helmOwner == netId && Time.unscaledTime - lastSend >= s.steerSendInterval
                && !Mathf.Approximately(localWheel, lastSentWheel))
            {
                drive.CmdSteer(localWheel);
                lastSentWheel = localWheel;
                lastSend = Time.unscaledTime;
            }
        }

        void Release()
        {
            dragging = false;
            drive.CmdLeaveHelm(localWheel);
            lastSentWheel = float.NaN;
            releaseHoldUntil = Time.unscaledTime + 1f;
        }

        void OnDisable()
        {
            if (dragging && drive != null && isLocalPlayer)
                Release();
        }
    }
}
