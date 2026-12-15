using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Lockers
{
    /// <summary>A locker under the shared crosshair: its door leaf, or the opening the closed door covers.</summary>
    public sealed class LockerDoorTarget : MonoBehaviour, IAimTarget
    {
        CrewLockersPresenter presenter;
        int door;

        public void Init(CrewLockersPresenter owner, int index)
        {
            presenter = owner;
            door = index;
        }

        public bool CanAim => presenter != null;
        public float Reach => presenter.reachMeters;
        public string Label => presenter.Label(door);   // the crosshair shows this one line only, so the key stands in it
        public string Hint => null;
        public void SetHovered(bool on)
        {
            if (presenter != null) presenter.SetHovered(this, door, on);
        }
        public void Click() => presenter.Toggle(door);
    }
}
