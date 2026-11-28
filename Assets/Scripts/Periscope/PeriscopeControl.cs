using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Periscope
{
    /// <summary>
    /// The periscope body as a crosshair target (MAIN_GDD › Periskop): aimed at, the periscope slides down a little and
    /// asks for E; while the other player looks through it the label says DOLU. Its trigger box sits on a child of the
    /// turning (not the lifting) pivot, so the hover drop never moves it off the crosshair. Added at runtime by
    /// <see cref="PeriscopePresenter"/>; E itself is read by the presenter.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PeriscopeControl : MonoBehaviour, IAimTarget
    {
        PeriscopePresenter presenter;

        public void Init(PeriscopePresenter owner) => presenter = owner;

        public bool CanAim => presenter != null && presenter.Station != null;

        public float Reach => presenter != null && presenter.Config != null ? presenter.Config.reachMeters : 2.4f;

        public string Label => presenter != null && presenter.BusyForLocal ? "PERİSKOP  ·  DOLU" : "PERİSKOP";

        public string Hint => presenter != null && presenter.BusyForLocal ? "diğer oyuncu bakıyor" : "E: bak";

        public void SetHovered(bool on)
        {
            if (presenter != null)
                presenter.LocalHovered = on;
        }

        public void Click() { }
    }
}
