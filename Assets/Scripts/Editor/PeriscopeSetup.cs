using System.IO;
using System.Text;
using Mirror;
using UnderPressure.Periscope;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the periscope (MAIN_GDD › Periskop): the config asset and the networked
    /// <c>PeriscopeStation</c> object at the inner periscope. Idempotent; run from the menu or the Unity CLI. Saves the scene.
    /// </summary>
    public static class PeriscopeSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/PeriscopeConfig.asset";
        const string StationName = "PeriscopeStation";
        const string ModelName = "Station_Periscope";

        [MenuItem("Under Pressure/Setup/Periscope")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            PeriscopeConfig cfg = EnsureConfig(sb);
            sb.AppendLine(EnsureStation(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[PeriscopeSetup]\n" + sb);
            return sb.ToString();
        }

        static PeriscopeConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<PeriscopeConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<PeriscopeConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        static string EnsureStation(PeriscopeConfig cfg)
        {
            GameObject model = GameObject.Find(ModelName);
            if (model == null)
                return "station: FAIL no " + ModelName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // At the middle of the periscope's meshes: the server's range check measures from here.
            go.transform.SetPositionAndRotation(MeshCenter(model), Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<PeriscopeStation>(go);
            station.config = cfg;
            Ensure<PeriscopePresenter>(go);
            EditorUtility.SetDirty(go);
            return $"station: {(created ? "created" : "updated")} at {go.transform.position:F3}";
        }

        static Vector3 MeshCenter(GameObject model)
        {
            Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0)
                return model.transform.position;
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs)
                b.Encapsulate(r.bounds);
            return b.center;
        }

        static T Ensure<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }
    }
}
