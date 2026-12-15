using System.Text;
using Mirror;
using TMPro;
using UnderPressure.Hydrophone;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure › Setup › Hydrophone: puts the networked "Hydrophone" object (station + presenter) into the new
    /// boat's test scene and checks that the radar room's headset, hook and receiver CRT are found (MAIN_GDD › Hidrofon).
    /// Safe to run again.
    /// </summary>
    public static class HydrophoneSetup
    {
        const string ScenePath = "Assets/Scenes/SubmarineV2_Test.unity";
        const string FontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        const string TraceMaterial = "Assets/Settings/Gameplay/M_HydrophoneTrace.mat";

        [MenuItem("Under Pressure/Setup/Hydrophone")]
        public static string Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return Report("FAIL: stop Play Mode first", false);
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                return Report("FAIL: open " + ScenePath + " first (open now: " + scene.path + ")", false);

            var sb = new StringBuilder();
            GameObject go = null;
            foreach (GameObject r in scene.GetRootGameObjects())
                if (r.name == HydrophoneStation.ObjectName)
                    go = r;
            bool created = go == null;
            if (created) go = new GameObject(HydrophoneStation.ObjectName);
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            if (go.GetComponent<HydrophoneStation>() == null) go.AddComponent<HydrophoneStation>();
            var p = go.GetComponent<HydrophonePresenter>();
            if (p == null) p = go.AddComponent<HydrophonePresenter>();
            p.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            p.traceMaterial = AssetDatabase.LoadAssetAtPath<Material>(TraceMaterial);
            if (p.traceMaterial == null)
            {
                // unlit particle shader: takes the line's vertex colour, so the trace glows phosphor green in the dark
                var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "M_HydrophoneTrace" };
                m.SetColor("_BaseColor", Color.white);
                AssetDatabase.CreateAsset(m, TraceMaterial);
                p.traceMaterial = m;
                sb.AppendLine("created " + TraceMaterial);
            }
            EditorUtility.SetDirty(go);
            EditorUtility.SetDirty(p);
            sb.AppendLine("scene object: " + (created ? "created " : "updated ") + HydrophoneStation.ObjectName);

            bool ok = p.font != null && p.traceMaterial != null;
            sb.AppendLine("font " + (p.font != null) + ", trace material " + (p.traceMaterial != null));
            foreach (string part in new[] { HydrophoneStation.HookName, "Hydro_Headset", "Sonar_US_Waveform_Phosphor_Glass", "Sonar_Olive_Cast_Case" })
            {
                int n = 0;
                foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
                    if (t.name == part && t.gameObject.scene == scene) n++;
                sb.AppendLine(part + ": " + n + (n == 1 ? "" : "  <- expected 1"));
                ok &= n == 1;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            sb.AppendLine("scene saved");
            return Report(sb.ToString(), ok);
        }

        static string Report(string text, bool ok)
        {
            text = "[HydrophoneSetup] " + (ok ? "ALL PASS" : "FAIL") + "\n" + text;
            if (ok) Debug.Log(text);
            else Debug.LogError(text);
            return text;
        }
    }
}
