using UnderPressure.Interaction;
using UnderPressure.Multiplayer;
using UnderPressure.Player;
using UnderPressure.Radio.Logic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Radio
{
    /// <summary>
    /// Local player's hands on the radio and sonar station (MAIN_GDD › Radyo ve sonar): a centre crosshair aims at a
    /// <see cref="StationControl"/>; the wheel or a left-drag turns a knob and a click presses a button or a key of the
    /// sonar keyboard. The code is typed only by clicking the in-game keys: the real keyboard never types (user decision
    /// 2026-11-28), so W A S D always walk.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class StationInteractor : MonoBehaviour
    {
        PlayerMotor motor;
        StationControl hovered;
        IAimTarget aimTarget;   // fallback target (fuse panel) when no radio control is aimed at
        StationControl dragging;
        IAimDragTarget dragTarget; // a held plug of the wire cabinet
        float dragAccum;
        float wheelAccum;


        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
        }

        bool IsLocal => motor != null && motor.isLocalPlayer;

        static bool InputBlocked => !Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen
                                    || Cursor.lockState != CursorLockMode.Locked;

        void Update()
        {
            if (!IsLocal)
                return;

            // Looking through the periscope: the crosshair ray would start outside the hull (MAIN_GDD › Periskop).
            if (InputBlocked || motor.stationLocked)
            {
                SetHovered(null);
                SetAimTarget(null);
                EndDrag();
                EndTargetDrag();
                return;
            }

            Mouse mouse = Mouse.current;
            Keyboard kb = Keyboard.current;

            if (dragging != null)
            {
                UpdateDrag(mouse);
                return;
            }

            if (dragTarget != null)
            {
                // A held plug: it follows the crosshair until the button is let go, wherever the crosshair points.
                if (mouse == null || !mouse.leftButton.isPressed || !(dragTarget is Object dt && dt != null))
                    EndTargetDrag();
                else if (Camera.main != null)
                    dragTarget.DragTo(new Ray(Camera.main.transform.position, Camera.main.transform.forward));
                return;
            }

            SetHovered(Aim(out IAimTarget other));
            SetAimTarget(hovered == null ? other : null);
            if (aimTarget != null)
            {
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    if (aimTarget is IAimDragTarget d)
                    {
                        Camera cam = Camera.main;
                        if (cam != null && d.BeginDrag(new Ray(cam.transform.position, cam.transform.forward)))
                            dragTarget = d;
                    }
                    else
                        aimTarget.Click();
                }
                return;
            }
            if (hovered == null || mouse == null)
                return;

            RadioSonarStation station = hovered.Station;
            RadioSonarConfig cfg = station != null ? station.config : null;
            if (station == null || cfg == null)
                return;
            if (!station.Powered)
                return; // no power: the controls are dead (the hint says so)

            if (hovered.IsKnob)
            {
                float y = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(y) > 0.01f)
                {
                    // Windows reports 120 per notch, other platforms 1; treat anything as at least one notch.
                    float notches = Mathf.Abs(y) >= 60f ? y / 120f : Mathf.Sign(y);
                    wheelAccum += notches;
                    int whole = (int)wheelAccum;
                    if (whole != 0)
                    {
                        wheelAccum -= whole;
                        bool shift = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
                        station.TurnKnob(hovered.KnobSide, whole * (shift ? cfg.wheelStepWithShift : cfg.wheelStep));
                    }
                }
                if (mouse.leftButton.wasPressedThisFrame)
                    BeginDrag(hovered);
                return;
            }

            if (!mouse.leftButton.wasPressedThisFrame)
                return;

            switch (hovered.kind)
            {
                case StationControlKind.Direction:
                    station.LocalPress((int)hovered.direction);
                    station.PressDirection(hovered.direction);
                    break;
                case StationControlKind.Key:
                    station.LocalPress(RadioSonarStation.PartKeyBase + (hovered.letter - 'A'));
                    station.TypeLetter(hovered.letter);
                    break;
                case StationControlKind.Backspace:
                    station.LocalPress(RadioSonarStation.PartBackspace);
                    station.Backspace();
                    break;
                case StationControlKind.Enter:
                    station.LocalPress(RadioSonarStation.PartEnter);
                    station.Submit();
                    break;
            }
        }

        StationControl Aim(out IAimTarget other)
        {
            other = null;
            Camera cam = Camera.main;
            if (cam == null)
                return null;
            float reach = 2f;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            RaycastHit[] hits = Physics.RaycastAll(ray, 3f, ~0, QueryTriggerInteraction.Collide);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit h in hits)
            {
                if (h.collider.transform.IsChildOf(transform))
                    continue; // own body
                var control = h.collider.GetComponent<StationControl>();
                if (control != null)
                {
                    if (motor.handsFull)
                        return null;
                    if (control.Station != null && control.Station.config != null)
                        reach = control.Station.config.reachMeters;
                    return h.distance <= reach ? control : null;
                }
                var target = h.collider.GetComponent<IAimTarget>();
                if (target != null)
                {
                    if (!target.CanAim)
                        continue; // e.g. a fuse behind the closed door: look on to the door
                    if (motor.handsFull && !(target is IHandsFullTarget))
                        return null; // both hands carry a fire extinguisher (MAIN_GDD › Yangın söndürme)
                    if (h.distance <= target.Reach)
                        other = target;
                    return null;
                }
                if (h.collider.isTrigger)
                    continue;
                // The old station block box encloses the screens and keys (CURRENT_STATE); look through it.
                if (h.collider.name == "ListeningStation")
                    continue;
                // The old helm block box stands in front of the wire cabinet and its card (SYSTEM_MAP); same.
                if (h.collider.name == "HelmStation")
                    continue;
                // The oxygen station's block box encloses both pump handles (SYSTEM_MAP); same.
                if (h.collider.name == "OxygenStation")
                    continue;
                // The manual desk's block box stands over the shelf where the open handbook lies; same.
                if (h.collider.name == "ManualStation")
                    continue;
                return null; // a wall or desk is in the way
            }
            return null;
        }

        void SetHovered(StationControl c)
        {
            if (hovered == c)
                return;
            if (hovered != null)
                hovered.SetHovered(false);
            hovered = c;
            if (hovered != null)
                hovered.SetHovered(true);
            wheelAccum = 0f;
        }

        void SetAimTarget(IAimTarget t)
        {
            if (ReferenceEquals(aimTarget, t))
                return;
            if (aimTarget is Object o && o != null)
                aimTarget.SetHovered(false);
            aimTarget = t;
            aimTarget?.SetHovered(true);
        }

        void BeginDrag(StationControl knob)
        {
            dragging = knob;
            dragAccum = 0f;
            motor.lookLocked = true;
        }

        void UpdateDrag(Mouse mouse)
        {
            if (mouse == null || !mouse.leftButton.isPressed || dragging.Station == null)
            {
                EndDrag();
                return;
            }
            RadioSonarConfig cfg = dragging.Station.config;
            dragAccum += mouse.delta.ReadValue().x / Mathf.Max(1f, cfg.dragPixelsPerStep);
            int steps = (int)dragAccum;
            if (steps != 0)
            {
                dragAccum -= steps;
                dragging.Station.TurnKnob(dragging.KnobSide, steps);
            }
        }

        void EndDrag()
        {
            if (dragging == null)
                return;
            dragging = null;
            if (motor != null)
                motor.lookLocked = false;
        }

        void EndTargetDrag()
        {
            if (dragTarget == null)
                return;
            IAimDragTarget d = dragTarget;
            dragTarget = null;
            if (d is Object o && o != null)
                d.EndDrag();
        }

        void OnDisable()
        {
            EndDrag();
            EndTargetDrag();
            SetHovered(null);
            SetAimTarget(null);
        }

        // ------------------------------------------------------------ short messages (e.g. KISA DEVRE)

        static string flashText, flashHint;
        static float flashUntil;

        // Domain reload is off: clear the message between Play sessions (Time.time restarts at 0).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            flashText = flashHint = null;
            flashUntil = 0f;
        }

        /// <summary>Shows a short red warning above the crosshair of the local player for a few seconds (the hint is no longer shown).</summary>
        public static void Flash(string text, string hint, float seconds)
        {
            flashText = text;
            flashHint = hint;
            flashUntil = Time.time + Mathf.Max(0.1f, seconds);
        }

        // ------------------------------------------------------------ crosshair and label

        // The crosshair itself is the shared one (CrosshairHUD: it turns yellow on something to use; merge
        // decision 2026-11-28): over a control of ours, or while holding one, it is yellow and the name sits above it.
        void LateUpdate()
        {
            if (!IsLocal)
                return;
            if (hud == null)
            {
                var avatar = GetComponent<UnderPressure.Player.PlayerAvatar>();
                hud = avatar != null ? avatar.Hud : null;
                if (hud == null)
                    return;
            }
            bool aiming = (dragTarget is Object dto && dto != null) || dragging != null || hovered != null
                          || (aimTarget is Object ao && ao != null);
            bool shown = Cursor.lockState == CursorLockMode.Locked && !InviteOverlay.IsOpen && !motor.stationLocked;
            hud.SetStationHand(aiming && shown, dragging != null && shown);   // a knob held and turned: double arrow
            Color color = GreenLabel;
            hud.SetLabel(shown ? CurrentLabel(out color) : null, color);
        }

        static readonly Color GreenLabel = new Color(0.75f, 1f, 0.8f, 1f);
        static readonly Color WarnLabel = new Color(1f, 0.25f, 0.18f, 1f);

        /// <summary>
        /// The one line shown above the crosshair (MAIN_GDD: the name of what is under it; no instruction lines):
        /// a warning while one is up, else the dragged item's name, else the control or target's name.
        /// </summary>
        string CurrentLabel(out Color color)
        {
            color = GreenLabel;
            if (Time.time < flashUntil && !string.IsNullOrEmpty(flashText))
            {
                color = WarnLabel;
                return flashText;
            }
            if (dragTarget is Object dto && dto != null)
                return dragTarget.Label;
            StationControl c = dragging != null ? dragging : hovered;
            if (c != null)
                return LabelFor(c);
            if (aimTarget is Object ao && ao != null)
                return aimTarget.Label;
            return null;
        }

        UnderPressure.UI.CrosshairHUD hud;

        static string LabelFor(StationControl c)
        {
            RadioSonarStation s = c.Station;
            switch (c.kind)
            {
                case StationControlKind.KnobLeft: return "SOL DÜĞME  ·  " + (s != null ? s.DisplayKnob(0).ToString() : "");
                case StationControlKind.KnobRight: return "SAĞ DÜĞME  ·  " + (s != null ? s.DisplayKnob(1).ToString("000") : "");
                case StationControlKind.Direction: return "YÖN  ·  " + RadioDirectionText.Word(c.direction);
                case StationControlKind.Key: return c.letter.ToString();
                case StationControlKind.Backspace: return "SİL";
                case StationControlKind.Enter: return "GİR";
                default: return c.label;
            }
        }
    }
}
