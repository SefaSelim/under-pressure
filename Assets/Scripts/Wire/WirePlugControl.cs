using UnderPressure.Interaction;
using UnderPressure.Wire.Logic;
using UnityEngine;

namespace UnderPressure.Wire
{
    /// <summary>
    /// One plug of the helm wire cabinet: aimed at with the crosshair, held with the left button and dragged to a badge
    /// socket (MAIN_GDD › Dümen elektriği). Its trigger box sits on the plug pivot, so it moves with the plug. Added at
    /// runtime by <see cref="WireCabinetPresenter"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WirePlugControl : MonoBehaviour, IAimDragTarget
    {
        public int cable = -1;

        WireCabinetPresenter presenter;
        string label;

        public void Init(WireCabinetPresenter owner, int cableIndex)
        {
            presenter = owner;
            cable = cableIndex;
            label = "KABLO  ·  " + WireSolution.CableName((WireCable)cableIndex);
        }

        public bool CanAim => presenter != null && presenter.Station != null;

        public float Reach => presenter != null && presenter.Config != null ? presenter.Config.reachMeters : 2.2f;

        public string Label => label;

        public string Hint
        {
            get
            {
                if (presenter == null || presenter.Station == null)
                    return null;
                WireCabinetStation s = presenter.Station;
                if (!s.Powered)
                    return "elektrik yok";
                if (!s.FaultActive)
                    return presenter.IsPlugged(cable) ? "takılı" : "arıza yok";
                if (s.PendingReset)
                    return "bekle…";
                if (presenter.HeldByOther(cable))
                    return "başkası tutuyor";
                return presenter.IsPlugged(cable) ? "basılı tut: çıkar ve taşı" : "basılı tut: sürükle";
            }
        }

        public string DragLabel => presenter != null ? presenter.DragLabelFor(cable) : null;

        public void SetHovered(bool on) { }

        public void Click() { }

        public bool BeginDrag(Ray ray) => presenter != null && presenter.LocalBeginDrag(cable, ray);

        public void DragTo(Ray ray) => presenter?.DragTo(ray);

        public void EndDrag() => presenter?.LocalEndDrag();
    }
}
