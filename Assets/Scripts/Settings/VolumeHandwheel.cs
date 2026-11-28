using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Settings
{
    /// <summary>
    /// A small steel handwheel by the aft hatch that sets one volume (MAIN_GDD: Ayarlar — ses çarkları): effects, music
    /// or speech. Used like the helm wheel: hold the left mouse button on it and turn it with the view; like a valve,
    /// counter-clockwise opens it (louder) and clockwise closes it (quieter). The wheel's turn shows the level (0 % at its start, 100 % after <see cref="fullTurn"/> degrees), it
    /// ticks every few percent, and the name and level show above the crosshair. Saved on this computer; local only.
    /// </summary>
    public sealed class VolumeHandwheel : CabinHandwheel, IAimDragTarget
    {
        [Header("Volume")]
        public AudioChannel channel = AudioChannel.Sfx;
        public string label = "EFEKT SESİ";
        [Tooltip("Turn from 0 % to 100 %, degrees.")]
        public float fullTurn = 300f;
        [Tooltip("A tick every this much volume (0..1).")]
        public float tickStep = 0.05f;

        bool dragging;
        Vector3 lastDir;
        float value;
        int lastTick;

        public override string Label => label + "  ·  %" + Mathf.RoundToInt(value * 100f);
        public string DragLabel => Label;

        protected override void Start()
        {
            base.Start();
            value = AudioLevels.Get(channel);
            lastTick = Mathf.RoundToInt(value / Mathf.Max(0.01f, tickStep));
            SetAngle(-value * fullTurn);
        }

        public bool BeginDrag(Ray ray)
        {
            if (!Ready || !PlaneDir(ray, out lastDir))
                return false;
            dragging = true;
            return true;
        }

        public void DragTo(Ray ray)
        {
            if (!dragging || !PlaneDir(ray, out Vector3 dir))
                return;
            // Like a valve: counter-clockwise (as the player sees it) opens = louder, clockwise closes = quieter
            // (user, 2026-11-29: the first version ran the other way). The wheel follows the crosshair either way.
            float delta = -Vector3.SignedAngle(lastDir, dir, axis);
            lastDir = dir;
            float before = value;
            value = Mathf.Clamp01(value + delta / Mathf.Max(1f, fullTurn));
            SetAngle(-value * fullTurn);
            AudioLevels.Set(channel, value);

            int tick = Mathf.RoundToInt(value / Mathf.Max(0.01f, tickStep));
            if (tick != lastTick)
            {
                lastTick = tick;
                PlayOnce(tickClip, 0.8f, 0.9f + 0.25f * value);
            }
            float speed = Time.deltaTime > 0f ? Mathf.Abs(value - before) * fullTurn / Time.deltaTime : 0f;
            TurnSound(Mathf.Clamp01(speed / 240f) * 0.5f);
        }

        public void EndDrag()
        {
            dragging = false;
            TurnSound(0f);
            AudioLevels.Save();
        }

        void Update()
        {
            if (!dragging)
                TurnSound(0f);
        }

        /// <summary>Where the crosshair ray meets the wheel's plane, as a direction from its centre.</summary>
        bool PlaneDir(Ray ray, out Vector3 dir)
        {
            dir = default;
            var plane = new Plane(axis, center);
            if (!plane.Raycast(ray, out float d) || d <= 0f)
                return false;
            Vector3 v = Vector3.ProjectOnPlane(ray.GetPoint(d) - center, axis);
            if (v.sqrMagnitude < 1e-6f)
                return false;
            dir = v.normalized;
            return true;
        }
    }
}
