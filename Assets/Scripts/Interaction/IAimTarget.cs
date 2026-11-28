namespace UnderPressure.Interaction
{
    /// <summary>
    /// Something the local player's centre crosshair can aim at and left-click (the fuse panel's door and fuses).
    /// <see cref="UnderPressure.Radio.StationInteractor"/> handles the radio's own controls first and falls back to
    /// this interface, so every station shares one crosshair, one label and one click.
    /// </summary>
    public interface IAimTarget
    {
        /// <summary>False while the target cannot be used (the ray then passes on to what is behind it).</summary>
        bool CanAim { get; }

        /// <summary>Farthest distance from the eye the click works, in metres.</summary>
        float Reach { get; }

        /// <summary>Main label under the crosshair.</summary>
        string Label { get; }

        /// <summary>Smaller second line under the label, or null.</summary>
        string Hint { get; }

        void SetHovered(bool on);

        /// <summary>Left click while aimed at it.</summary>
        void Click();
    }
}
