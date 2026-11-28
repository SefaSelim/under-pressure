namespace UnderPressure.Radio.Logic
{
    /// <summary>The four radio direction buttons (K, D, G, B). MAIN_GDD › Radyo ve sonar.</summary>
    public enum RadioDirection : byte
    {
        None = 0,
        North = 1,
        East = 2,
        South = 3,
        West = 4,
    }

    public static class RadioDirectionText
    {
        /// <summary>The Turkish word the sonar screen prints (KUZEY, DOĞU, GÜNEY, BATI).</summary>
        public static string Word(RadioDirection d)
        {
            switch (d)
            {
                case RadioDirection.North: return "KUZEY";
                case RadioDirection.East: return "DOĞU";
                case RadioDirection.South: return "GÜNEY";
                case RadioDirection.West: return "BATI";
                default: return "—";
            }
        }

        /// <summary>The letter printed on the button (K, D, G, B).</summary>
        public static string Letter(RadioDirection d)
        {
            switch (d)
            {
                case RadioDirection.North: return "K";
                case RadioDirection.East: return "D";
                case RadioDirection.South: return "G";
                case RadioDirection.West: return "B";
                default: return "-";
            }
        }
    }
}
