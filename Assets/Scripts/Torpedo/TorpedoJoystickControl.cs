using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Player;
using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// The joystick's aim target for the local player's crosshair (<see cref="Radio.StationInteractor"/>): hold the left
    /// mouse button on the grip to take the stick. Like the helm wheel and levers, the view keeps turning and the
    /// crosshair stays in the middle: the stick follows where the crosshair points on the stick's base plane, measured
    /// from where it was grabbed (look up the console = forward, toward the bow; left/right = sideways; user,
    /// 2026-11-29: the view used to lock). Letting go springs the stick back. Firing is the
    /// red button beside it (<see cref="TorpedoFireButton"/>, user decision 2026-11-28), not a mouse button.
    /// </summary>
    public sealed class TorpedoJoystickControl : MonoBehaviour, IAimDragTarget
    {
        TorpedoJoystick view;
        TorpedoStation station;
        bool holding;
        Vector2 tilt;
        Vector2 lastSent = new Vector2(9f, 9f);
        float lastSend;
        bool hovered;
        float grabAt;

        public bool Holding => holding;
        public Vector2 Tilt => tilt;

        public void Init(TorpedoJoystick joystick, TorpedoStation s)
        {
            view = joystick;
            station = s;
        }

        static uint LocalId => NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;

        bool HeldByOther => station != null && station.Holder != 0 && station.Holder != LocalId;

        public bool CanAim => station != null && !station.Sunk;
        public float Reach => station != null && station.config != null ? station.config.reachMeters : 1.6f;
        public string Label => "TORPİDO KUMANDASI";

        public string Hint
        {
            get
            {
                if (HeldByOther) return "diğer oyuncu tutuyor";
                return "sol tık basılı: tut ve nişan al  ·  ateş: sağdaki kırmızı düğme";
            }
        }

        public string DragLabel
        {
            get
            {
                if (station == null) return null;
                if (HeldByOther) return "diğer oyuncu tutuyor";
                return "fareyle nişan al  ·  bırak, kırmızı düğmeye bas";
            }
        }

        public void SetHovered(bool on) => hovered = on;

        public void Click() { }

        public bool BeginDrag(Ray ray)
        {
            if (station == null || station.Sunk || HeldByOther)
                return false;
            if (!PlanePoint(ray, out grabPoint, true))
                return false;
            holding = true;
            grabAt = Time.unscaledTime;
            tilt = Vector2.zero;
            lastSent = new Vector2(9f, 9f);
            station.RequestGrab();
            ViewKick.Add(1.2f, 0f);   // a small nod as the hand takes the stick
            return true;
        }

        public void DragTo(Ray ray)
        {
            if (!holding || station == null)
                return;
            if (station.Holder != LocalId && Time.unscaledTime - grabAt > 0.6f)
            {
                // the server refused the grab or let go (walked away): hands off, give the view back
                tilt = Vector2.zero;
                Unlock();
                return;
            }
            if (HeldByOther || station.Sunk)
            {
                // the server gave it to the other player (or the boat sank): hands off, wait for the button to come up
                tilt = Vector2.zero;
                return;
            }
            TorpedoConfig cfg = station.config;
            if (PlanePoint(ray, out Vector3 p, false))
            {
                float full = cfg != null ? cfg.metersForFullTilt : 0.12f;
                Vector3 d = p - grabPoint;
                tilt = Vector2.ClampMagnitude(new Vector2(Vector3.Dot(d, planeRight), Vector3.Dot(d, planeForward))
                                              / Mathf.Max(0.01f, full), 1f);
            }
            float interval = cfg != null ? cfg.stickSendInterval : 0.033f;
            // the stick travels unreliably: send on change, and resend every 0.2 s so a lost last packet cannot leave the
            // server with an old tilt (the crosshair would keep drifting)
            bool changed = (tilt - lastSent).sqrMagnitude > 1e-6f;
            if (Time.unscaledTime - lastSend >= (changed ? interval : 0.2f))
            {
                station.SendStick(tilt);
                lastSent = tilt;
                lastSend = Time.unscaledTime;
            }
        }

        public void EndDrag()
        {
            if (!holding)
                return;
            holding = false;
            tilt = Vector2.zero;
            Unlock();
            if (station != null)
                station.RequestRelease();
        }

        void Unlock() { }   // the view is never locked any more (kept for the refusal path above)

        Vector3 grabPoint, planeNormal, planeForward, planeRight;

        /// <summary>
        /// Where the crosshair ray meets the plane through the grab point that the stick stands on (its rest "up" as
        /// the normal). <paramref name="setup"/> fixes the plane and its forward (toward the bow) and right axes.
        /// </summary>
        bool PlanePoint(Ray ray, out Vector3 point, bool setup)
        {
            point = default;
            if (setup)
            {
                planeNormal = view != null ? view.BaseUp : Vector3.up;
                planeForward = Vector3.ProjectOnPlane(Vector3.forward, planeNormal).normalized;   // the bow is +Z
                planeRight = Vector3.Cross(planeNormal, planeForward).normalized;
                Vector3 anchor = transform.position;
                var grabPlane = new Plane(planeNormal, anchor);
                if (grabPlane.Raycast(ray, out float g) && g > 0f) { point = ray.GetPoint(g); return true; }
                point = anchor;
                return true;
            }
            var plane = new Plane(planeNormal, grabPoint);
            if (!plane.Raycast(ray, out float dist) || dist <= 0f)
                return false;
            point = ray.GetPoint(dist);
            return true;
        }

        void OnDisable() => EndDrag();
    }
}
