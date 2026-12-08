using UnderPressure.Menu;
using UnderPressure.Menu.Logic;
using UnityEditor;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Dev commands for this computer's operation progress (PlayerPrefs) while operations cannot be won yet. In the
    /// lobby the host's locks update at once; a client's own save changes too but its lobby shows the host's.
    /// </summary>
    static class OperationProgressMenu
    {
        const string Root = "Under Pressure/Dev/Operasyon İlerlemesi/";

        [MenuItem(Root + "Sıfırla (hiçbiri bitmedi)", false, 0)]
        static void Reset() => SetTo(0);

        [MenuItem(Root + "KAÇIŞ bitti", false, 11)]
        static void One() => SetTo(1);

        [MenuItem(Root + "AV bitti", false, 12)]
        static void Two() => SetTo(2);

        [MenuItem(Root + "Hepsi bitti", false, 13)]
        static void All() => SetTo(OperationCatalog.Count);

        [MenuItem(Root + "Göster", false, 30)]
        static void Show() => Debug.Log($"[Ops] finished operations on this computer: {OperationProgress.Completed}/{OperationCatalog.Count}");

        static void SetTo(int completed)
        {
            OperationProgress.Set(completed);
            Show();
        }
    }
}
