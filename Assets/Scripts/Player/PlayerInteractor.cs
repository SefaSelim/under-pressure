using Mirror;
using UnderPressure.SubmarineSystems;
using UnderPressure.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Player
{
    /// <summary>
    /// Local player's hands-free use of the helm controls (MAIN_GDD: Sürüş): the wheel, the notched speed lever and
    /// the nose lever. Put the crosshair on a control (the crosshair dot turns into a hand icon, faded when someone
    /// else holds that control), hold the left mouse button and drag; the hand stays while dragging. The crosshair
    /// stays in the centre and the view keeps turning with the mouse: the wheel turns so the grabbed point follows the
    /// crosshair, a lever swings forward when the view moves up. Releasing leaves the control where it is (the speed
    /// lever settles in its nearest notch). No seat, nothing is drawn of the player.
    /// </summary>
    /// <remarks>
    /// The server decides who holds each control (<see cref="SubmarineDrive.Owner"/>, one player per control); this
    /// machine moves its own control at once (preview) and sends the value; the final value travels with the release
    /// so it cannot be lost.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerInteractor : NetworkBehaviour
    {
        PlayerMotor motor;
        PlayerAvatar avatar;
        SubmarineDrive drive;

        IHelmControl held;        // the control being dragged, null when none
        float localValue;
        float lastSend;
        float lastSentValue = float.NaN;
        HelmControlId releasedId;
        float releaseHoldUntil;   // keep showing our own value until the server's catches up

        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            avatar = GetComponent<PlayerAvatar>();
        }

        bool FindDrive()
        {
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            return drive != null && drive.settings != null;
        }

        void Update()
        {
            if (!isLocalPlayer || motor == null || !FindDrive())
                return;

            SubmarineDriveSettings s = drive.settings;
            CrosshairHUD hud = avatar != null ? avatar.Hud : null;
            Camera cam = Camera.main;
            Mouse mouse = Mouse.current;
            // At the periscope the main camera is outside the hull: no helm controls (MAIN_GDD › Periskop).
            bool blocked = motor.InputIsBlocked || motor.stationLocked || motor.handsFull || cam == null || mouse == null;
            Ray ray = cam != null ? new Ray(cam.transform.position, cam.transform.forward) : default;

            if (held != null)
            {
                uint owner = drive.Owner(held.ControlId);
                bool heldByOther = owner != 0 && owner != netId;
                bool tooFar = cam == null || Vector3.Distance(cam.transform.position, held.GrabCenter) > s.releaseDistance;
                bool locked = held.ControlId == HelmControlId.Wheel && drive.HelmLocked;   // helm wiring just broke
                if (blocked || !mouse.leftButton.isPressed || heldByOther || tooFar || locked)
                {
                    Release(s);
                }
                else
                {
                    DragHeld(ray, s);
                    if (hud != null)
                    {
                        hud.SetHandIcon(true);   // holding: the crosshair stays yellow
                        hud.SetHelmLabel(held.Label);
                        UpdateWarning(hud, s);
                    }
                    return;
                }
            }

            // Let go a moment ago: keep our value on screen until the server's synced value matches it.
            if (releaseHoldUntil > 0f && (Time.unscaledTime > releaseHoldUntil
                                          || Mathf.Abs(SyncedValue(releasedId) - localValue) < 0.01f))
            {
                drive.SetPreview(releasedId, false, 0f);
                releaseHoldUntil = 0f;
            }

            IHelmControl aimed = blocked ? null : Aimed(ray, s);
            bool free = aimed != null && (drive.Owner(aimed.ControlId) == 0 || drive.Owner(aimed.ControlId) == netId)
                        && !(aimed.ControlId == HelmControlId.Wheel && drive.HelmLocked);   // broken helm wiring: locked
            if (hud != null)
            {
                hud.SetHandIcon(aimed != null, free);
                hud.SetHelmLabel(aimed != null ? aimed.Label : null);   // DİREKSİYON / HIZ KOLU / YÜKSEKLİK KOLU
                UpdateWarning(hud, s);
            }

            if (aimed != null && free && mouse.leftButton.wasPressedThisFrame)
                Grab(aimed, ray, s);
        }

        DetectionAlert alert;

        // Merge v0.20 (2026-11-29): the helm hints are kept in the settings but not shown; the user's decision is that
        // no instruction lines appear at the crosshair, only the short names (DİREKSİYON, HIZ KOLU, YÜKSEKLİK KOLU).
        static string HintFor(IHelmControl c, SubmarineDriveSettings s) =>
            c.ControlId == HelmControlId.Speed ? s.speedLeverHint :
            c.ControlId == HelmControlId.Nose ? s.noseLeverHint : s.wheelHint;

        /// <summary>Detection height: above it the crew is warned (MAIN_GDD: Sürüş). Not while surfacing at the exit.</summary>
        void UpdateWarning(CrosshairHUD hud, SubmarineDriveSettings s)
        {
            bool high = !drive.surfacing && drive.SimDepth > s.detectionDepth;
            if (alert == null) alert = drive.GetComponent<DetectionAlert>();
            int stage = alert != null ? alert.stage : 0;
            string text = !high && stage == 0 ? null
                        : stage >= 3 ? string.Format(s.detectionTorpedoWarning, alert.lastVolley)
                        : stage >= 1 ? s.detectionModuleWarning
                        : s.detectionWarning;
            hud.SetWarning(text, stage >= 3 ? 0.9f : 2f);
        }

        /// <summary>The control under the crosshair (the nearest along the ray), or null.</summary>
        IHelmControl Aimed(Ray ray, SubmarineDriveSettings s)
        {
            IHelmControl best = null;
            float bestDistance = float.MaxValue;
            foreach (IHelmControl c in drive.Controls)
            {
                if (c == null || !c.Ready || !c.TryAim(ray, s, out float d) || d >= bestDistance)
                    continue;
                best = c;
                bestDistance = d;
            }
            return best;
        }

        float SyncedValue(HelmControlId id)
        {
            switch (id)
            {
                case HelmControlId.Wheel: return drive.wheel;
                case HelmControlId.Speed: return drive.speedNotch;
                default: return drive.noseTarget;
            }
        }

        void Grab(IHelmControl c, Ray ray, SubmarineDriveSettings s)
        {
            if (releaseHoldUntil > 0f)
            {
                drive.SetPreview(releasedId, false, 0f);
                releaseHoldUntil = 0f;
            }
            held = c;
            localValue = drive.VisualValue(c.ControlId);
            c.BeginDrag(ray, localValue, s);
            drive.SetPreview(c.ControlId, true, localValue);
            drive.CmdGrab(c.ControlId);
        }

        void DragHeld(Ray ray, SubmarineDriveSettings s)
        {
            localValue = held.Drag(ray, s);
            drive.SetPreview(held.ControlId, true, localValue);
            if (drive.Owner(held.ControlId) == netId && Time.unscaledTime - lastSend >= s.steerSendInterval
                && !Mathf.Approximately(localValue, lastSentValue))
            {
                drive.CmdSetControl(held.ControlId, localValue);
                lastSentValue = localValue;
                lastSend = Time.unscaledTime;
            }
        }

        void Release(SubmarineDriveSettings s)
        {
            HelmControlId id = held.ControlId;
            if (id == HelmControlId.Speed)
                localValue = Mathf.Round(localValue);   // the speed lever settles in its nearest notch
            drive.SetPreview(id, true, localValue);
            drive.CmdRelease(id, localValue);
            held = null;
            lastSentValue = float.NaN;
            releasedId = id;
            releaseHoldUntil = Time.unscaledTime + 1f;
        }

        void OnDisable()
        {
            if (held != null && drive != null && isLocalPlayer)
                Release(drive.settings);
        }
    }
}
