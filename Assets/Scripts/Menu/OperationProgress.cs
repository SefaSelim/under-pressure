using System;
using UnderPressure.Menu.Logic;
using UnityEngine;

namespace UnderPressure.Menu
{
    /// <summary>
    /// This player's operation progress on this computer (PlayerPrefs): how many operations from the first are finished.
    /// The host's number decides what the lobby can pick; every crew member who finishes an operation gets it in their
    /// own save too (user decision 2026-12-08). Rules in <see cref="OperationCatalog"/>.
    /// </summary>
    public static class OperationProgress
    {
        const string Key = "UP.Operations.Completed";

        /// <summary>Raised after the saved number changed (here or by an Editor command).</summary>
        public static event Action Changed;

        public static int Completed => OperationCatalog.ClampCompleted(PlayerPrefs.GetInt(Key, 0));

        /// <summary>Records <paramref name="index"/> as finished (a replay of a finished one changes nothing).</summary>
        public static void MarkCompleted(int index) => Set(OperationCatalog.AfterCompleting(Completed, index));

        public static void Set(int completed)
        {
            completed = OperationCatalog.ClampCompleted(completed);
            if (completed == Completed && PlayerPrefs.HasKey(Key))
                return;
            PlayerPrefs.SetInt(Key, completed);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Changed = null;
    }
}
