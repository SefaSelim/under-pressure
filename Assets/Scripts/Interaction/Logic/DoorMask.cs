namespace UnderPressure.Interaction.Logic
{
    /// <summary>Up to eight doors, open or closed, in one byte: bit n = door n (counted from 0) is open.</summary>
    public static class DoorMask
    {
        public static bool IsOpen(byte mask, int door) => door >= 0 && door < 8 && (mask & (1 << door)) != 0;

        /// <summary>The mask with one door opened or closed; unchanged when there is no such door.</summary>
        public static byte Set(byte mask, int door, bool open, int doors)
        {
            if (door < 0 || door >= doors || door >= 8)
                return mask;
            return (byte)(open ? mask | (1 << door) : mask & ~(1 << door));
        }
    }
}
