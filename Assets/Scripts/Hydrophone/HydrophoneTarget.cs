using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Hydrophone
{
    /// <summary>The hanging headset under the shared crosshair: "KULAKLIK"; a click or E puts it on.</summary>
    public sealed class HydrophoneTarget : MonoBehaviour, IAimTarget
    {
        HydrophonePresenter presenter;

        public void Init(HydrophonePresenter owner) => presenter = owner;

        public bool CanAim => presenter != null && presenter.CanWear;
        public float Reach => presenter != null ? presenter.Reach : 2.2f;
        public string Label => "KULAKLIK";
        public string Hint => "E: tak";

        public void SetHovered(bool on)
        {
            if (presenter != null) presenter.SetHovered(on);
        }

        public void Click()
        {
            if (presenter != null) presenter.ClickHeadset();
        }
    }
}
