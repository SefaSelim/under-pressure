using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>
    /// What the crosshair can click on (MAIN_GDD › Yangın söndürme): a bottle (hanging or on the deck) or the empty
    /// bracket of a fire station. Sits on the collider; added at runtime by <see cref="FireExtinguisherPresenter"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FireExtinguisherTarget : MonoBehaviour, IHandsFullTarget
    {
        FireExtinguisherPresenter presenter;
        int index;
        bool bracket;

        /// <param name="index">The bottle's number, or the station's when <paramref name="bracket"/>.</param>
        public void Init(FireExtinguisherPresenter owner, int index, bool bracket)
        {
            presenter = owner;
            this.index = index;
            this.bracket = bracket;
        }

        public bool CanAim => presenter != null && (bracket ? presenter.CanPutBack(index) : presenter.CanTake(index));

        public float Reach => presenter != null && presenter.Config != null ? presenter.Config.reachMeters : 2.2f;

        public string Label => presenter == null ? null : bracket ? "YANGIN İSTASYONU" : presenter.BottleLabel(index);

        public string Hint => null;

        public void SetHovered(bool on)
        {
            if (presenter != null)
                presenter.SetHovered(this, on);
        }

        public void Click()
        {
            if (presenter == null)
                return;
            if (bracket) presenter.ClickBracket(index);
            else presenter.ClickBottle(index);
        }
    }
}
