using UnityEngine;

namespace UnderPressure.Interaction
{
    /// <summary>
    /// An <see cref="IAimTarget"/> that is held and dragged with the left mouse button instead of clicked (the helm
    /// wire cabinet's plugs). <see cref="UnderPressure.Radio.StationInteractor"/> calls <see cref="BeginDrag"/> on the
    /// press, <see cref="DragTo"/> every frame with the crosshair ray while the button is held (the target keeps the
    /// drag even when the crosshair leaves it), and <see cref="EndDrag"/> on release or when input is blocked.
    /// </summary>
    public interface IAimDragTarget : IAimTarget
    {
        /// <summary>Left button pressed on it. False = nothing to drag (the interactor does nothing else).</summary>
        bool BeginDrag(Ray ray);

        /// <summary>The crosshair ray of this frame while dragging.</summary>
        void DragTo(Ray ray);

        /// <summary>Button released (or input blocked): let go.</summary>
        void EndDrag();

        /// <summary>Label shown under the crosshair while dragging, or null.</summary>
        string DragLabel { get; }
    }
}
