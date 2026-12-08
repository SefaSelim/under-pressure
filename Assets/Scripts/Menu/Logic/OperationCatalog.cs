namespace UnderPressure.Menu.Logic
{
    /// <summary>One operation (stage) the crew can pick in the lobby.</summary>
    public readonly struct OperationInfo
    {
        public readonly string Name;        // KAÇIŞ
        public readonly string Cyrillic;    // ОПЕРАЦИЯ «ПОБЕГ»
        public readonly string Briefing;    // one Turkish line
        public readonly string Scene;       // the scene the dive loads
        // the lobby dossier's texts (Docs/MainMenu/OPERATION_DOSSIERS.md)
        public readonly string FileNo, Date, Secrecy, Mission, Goal, Note, Caption;
        public readonly string[] Threats;

        public OperationInfo(string name, string cyrillic, string briefing, string scene,
            string fileNo, string date, string secrecy, string mission, string goal, string[] threats, string note, string caption)
        {
            Name = name;
            Cyrillic = cyrillic;
            Briefing = briefing;
            Scene = scene;
            FileNo = fileNo;
            Date = date;
            Secrecy = secrecy;
            Mission = mission;
            Goal = goal;
            Threats = threats;
            Note = note;
            Caption = caption;
        }
    }

    /// <summary>
    /// The operations in their play order and the unlock rules (MAIN_GDD › Steam sürümü › Operasyon seçimi). Progress
    /// is linear, so it is one number: how many operations from the first are finished (0…<see cref="Count"/>).
    /// Operation i is open when every one before it is finished. Pure rules, no Unity (tested in EditMode).
    /// </summary>
    public static class OperationCatalog
    {
        /// <summary>Until their own maps exist every operation loads the new submarine's test scene (user decision 2026-12-08).</summary>
        public const string TestScene = "SubmarineV2_Test";

        static readonly OperationInfo[] all =
        {
            new OperationInfo("KAÇIŞ", "ОПЕРАЦИЯ «ПОБЕГ»", "Çalınan Amerikan sonarıyla Sovyet sularına kaçın.", TestScene,
                "ДЕЛО № 0417-С/1", "14 MART 1985 · KUZEY ATLANTİK", "ÇOK GİZLİ · YALNIZ EKİP",
                "Amerikan denizaltısı ve sonarı artık bizde. Kanyon boyunca peşimizdeki Amerikan denizaltılarından kurtulun, sonarı sağlam halde Sovyet sularına ulaştırın. Geri dönüş yok.",
                "Sonarla birlikte Sovyet sularına ulaşmak.",
                new[] { "Peşimizdeki Amerikan denizaltıları", "Bize atılan torpidolar", "Arızalar: elektrik, sonar, kablo" },
                "Sonarı kaybedersek eve dönmenin anlamı yok.", "GANİMET: AMERİKAN SONARI · FOTO 1/3"),
            new OperationInfo("AV", "ОПЕРАЦИЯ «ОХОТА»", "Amerikan gemilerinin arasından geçin, uçak gemisini torpidolayıp açık denize kaçın.", TestScene,
                "ДЕЛО № 0417-С/2", "2 NİSAN 1985 · NORVEÇ DENİZİ", "ÇOK GİZLİ · OKU VE YAK",
                "Amerikan filosu bizi arıyor. Küçük gemilerin altından sessizce geçin, uçak gemisini radarda bulun ve torpidolayın. Sonra tam hızla açık denize kaçın.",
                "Uçak gemisini vurmak; düşman izimizi kaybedene dek kaçmak.",
                new[] { "Her yanımızda Amerikan gemileri", "Altından geçtiğimiz küçük gemiler dinler", "Ateşten sonra bütün filo peşimizde" },
                "Ateş edince artık saklanmak yok. Koşun.", "HEDEF: UÇAK GEMİSİ · HAVA FOTOĞRAFI"),
            new OperationInfo("BUZ ALTI", "ОПЕРАЦИЯ «ПОДО ЛЬДОМ»", "Arktik buzunun altındaki Sovyet üssüne gizli yükü götürün.", TestScene,
                "ДЕЛО № 0417-С/3", "18 KASIM 1985 · ARKTİK, BUZ ALTI", "ÖZEL DOSYA · KOPYASI YOK",
                "Gizli bir yükü buzun altındaki Sovyet üssüne götürün. Yüzeye çıkmak yok; havayı yalnız buz açıklıklarında tazeleyin. Buzun altında bir Amerikan denizaltısı dinliyor.",
                "Üsse varmak ve buzu kırıp yüzeye çıkmak.",
                new[] { "Azalan hava, yüzeye çıkış yok", "Buzun altında dinleyen Amerikan denizaltısı", "Buz çatlakları ve mayınlar" },
                "Buz sesi taşır. Nefesinizi bile tutun.", "GİZLİ YÜK · AÇMAK YASAK"),
        };

        public static int Count => all.Length;

        public static OperationInfo Get(int index) => all[Clamp(index)];

        public static bool IsValid(int index) => index >= 0 && index < all.Length;

        /// <summary>Clamps a stored or received count of finished operations to 0…Count.</summary>
        public static int ClampCompleted(int completed) => completed < 0 ? 0 : completed > all.Length ? all.Length : completed;

        public static bool IsCompleted(int completed, int index) => IsValid(index) && index < ClampCompleted(completed);

        /// <summary>Open when every operation before it is finished (the first is always open).</summary>
        public static bool IsUnlocked(int completed, int index) => IsValid(index) && index <= ClampCompleted(completed);

        /// <summary>The pick when the lobby opens: the first one not finished; the last one when all are finished.</summary>
        public static int DefaultPick(int completed) => Clamp(ClampCompleted(completed));

        /// <summary>The finished count after <paramref name="index"/> is completed (never goes down; a replay keeps it).</summary>
        public static int AfterCompleting(int completed, int index)
        {
            int c = ClampCompleted(completed);
            if (!IsValid(index))
                return c;
            return index + 1 > c ? index + 1 : c;
        }

        static int Clamp(int index) => index < 0 ? 0 : index >= all.Length ? all.Length - 1 : index;
    }
}
