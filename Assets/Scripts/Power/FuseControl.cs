using UnderPressure.Interaction;
using UnderPressure.Power.Logic;
using UnityEngine;

namespace UnderPressure.Power
{
    /// <summary>
    /// One clickable part of the fuse panel: the door, or one fuse (its trigger box sits on the fuse's fixed body, so the
    /// moving lever never moves the target). Added at runtime by <see cref="PowerFusePresenter"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FuseControl : MonoBehaviour, IAimTarget
    {
        public bool isDoor;
        public int fuseIndex = -1;

        PowerFusePresenter presenter;
        string fuseLabel;

        public void Init(PowerFusePresenter owner, bool door, int index)
        {
            presenter = owner;
            isDoor = door;
            fuseIndex = index;
            fuseLabel = door ? "SİGORTA KAPAĞI" : "SİGORTA  ·  " + FuseCode.FromIndex(index);
        }

        public bool CanAim => presenter != null && (isDoor || presenter.FusesReachable);

        public float Reach => presenter != null && presenter.Config != null ? presenter.Config.reachMeters : 2f;

        public string Label => fuseLabel;

        public string Hint
        {
            get
            {
                if (presenter == null)
                    return null;
                if (isDoor)
                    return presenter.DoorShownOpen ? "sol tık: kapat" : "sol tık: aç";
                return presenter.IsLatched(fuseIndex) ? "indirilmiş" : "sol tık: indir";
            }
        }

        public void SetHovered(bool on) => presenter?.SetHover(this, on);

        public void Click()
        {
            if (presenter == null)
                return;
            if (isDoor)
                presenter.LocalToggleDoor();
            else
                presenter.LocalFlip(fuseIndex);
        }
    }
}
