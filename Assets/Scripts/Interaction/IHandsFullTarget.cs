namespace UnderPressure.Interaction
{
    /// <summary>
    /// An <see cref="IAimTarget"/> that can still be used while the player carries something with both hands (the empty
    /// bracket of a fire station). Everything else is off then (<see cref="Player.PlayerMotor.handsFull"/>).
    /// </summary>
    public interface IHandsFullTarget : IAimTarget
    {
    }
}
