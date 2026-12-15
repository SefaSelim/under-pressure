using System.Text;
using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Lockers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure › Setup › Crew Lockers: puts the networked "CrewLockers" object into the new boat's test scene and
    /// checks that the berthing room's four door pivots are found (MAIN_GDD › Dolaplar). Safe to run again.
    /// </summary>
    public static class CrewLockersSetup
    {
        const string ScenePath = "Assets/Scenes/SubmarineV2_Test.unity";

        [MenuItem("Under Pressure/Setup/Crew Lockers")]
        public static string Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return Report("stop Play Mode first", false);
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                return Report("open " + ScenePath + " first (open now: " + scene.path + ")", false);

            GameObject go = System.Array.Find(scene.GetRootGameObjects(), r => r.name == CrewLockers.ObjectName);
            var sb = new StringBuilder("scene object: " + (go == null ? "created " : "kept ") + CrewLockers.ObjectName + "\n");
            if (go == null) go = new GameObject(CrewLockers.ObjectName);
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var lockers = go.GetComponent<CrewLockers>();
            if (lockers == null) lockers = go.AddComponent<CrewLockers>();
            if (go.GetComponent<CrewLockersPresenter>() == null) go.AddComponent<CrewLockersPresenter>();

            bool ok = lockers.Root != null;
            sb.AppendLine(CrewLockers.RootName + ": " + ok);
            for (int i = 0; i < CrewLockers.Count; i++)
            {
                bool found = ModelPart.Find(lockers.Root, CrewLockers.PivotName(i)) != null;
                ok &= found;
                sb.AppendLine(CrewLockers.PivotName(i) + ": " + found);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            sb.AppendLine("scene saved");
            return Report(sb.ToString(), ok);
        }

        static string Report(string text, bool ok)
        {
            text = "[CrewLockersSetup] " + (ok ? "ALL PASS" : "FAIL") + "\n" + text;
            if (ok) Debug.Log(text);
            else Debug.LogError(text);
            return text;
        }
    }
}
