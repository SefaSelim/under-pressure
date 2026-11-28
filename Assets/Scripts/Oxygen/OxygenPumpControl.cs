using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Oxygen
{
    /// <summary>
    /// One pump handle of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu): aimed at with the crosshair and held
    /// with the left button (<see cref="IAimDragTarget"/>: press = take hold, release = let go). Its trigger box sits on
    /// the pump pivot. Added at runtime by <see cref="OxygenPresenter"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OxygenPumpControl : MonoBehaviour, IAimDragTarget
    {
        public int pump = -1;

        OxygenPresenter presenter;
        string label;

        public void Init(OxygenPresenter owner, int pumpIndex)
        {
            presenter = owner;
            pump = pumpIndex;
            label = pumpIndex == OxygenStation.PumpA ? "POMPA A  ·  01-A" : "POMPA B  ·  02-B";
        }

        public bool CanAim => presenter != null && presenter.Station != null && !presenter.Station.Exploded;

        public float Reach => presenter != null && presenter.Config != null ? presenter.Config.reachMeters : 2.2f;

        public string Label => label;

        public string Hint => presenter != null ? presenter.HintFor(pump) : null;

        public string DragLabel => presenter != null ? presenter.HoldLabelFor(pump) : null;

        public void SetHovered(bool on) { }

        public void Click() { }

        public bool BeginDrag(Ray ray) => presenter != null && presenter.LocalPress(pump);

        public void DragTo(Ray ray) { }

        public void EndDrag() => presenter?.LocalRelease(pump);
    }
}
