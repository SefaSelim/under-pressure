using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>The helm's grabbable controls (MAIN_GDD: Sürüş). The id is what travels in the drive's commands.</summary>
    public enum HelmControlId : byte
    {
        Wheel = 0,   // degrees, positive = steer right
        Speed = 1,   // lever position in notches (0 = Stop … last = Full); the server rounds it
        Nose = 2,    // -1 … 1, positive = nose down
    }

    /// <summary>
    /// A control the local player grabs with the left mouse button and drags with the view (crosshair stays centred).
    /// Implemented by <see cref="HelmWheel"/> and <see cref="HelmLever"/>; used by PlayerInteractor. Drag state is
    /// local to this machine (only the local player drags here).
    /// </summary>
    public interface IHelmControl
    {
        HelmControlId ControlId { get; }
        bool Ready { get; }

        /// <summary>Name shown above the crosshair while it is on this control (MAIN_GDD: Sürüş).</summary>
        string Label { get; }

        /// <summary>Point used for reach and release distance checks.</summary>
        Vector3 GrabCenter { get; }

        /// <summary>Is the crosshair ray on this control within <paramref name="reach"/>? <paramref name="distance"/> = how far along the ray.</summary>
        bool TryAim(Ray ray, SubmarineDriveSettings settings, out float distance);

        /// <summary>Starts a drag from the current <paramref name="value"/>.</summary>
        void BeginDrag(Ray ray, float value, SubmarineDriveSettings settings);

        /// <summary>Follows the crosshair; returns the control's new (clamped) value.</summary>
        float Drag(Ray ray, SubmarineDriveSettings settings);
    }
}
