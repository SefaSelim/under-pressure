using System.IO;
using System.Text;
using Mirror;
using UnderPressure.Oxygen;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): config asset, the
    /// soft steam material, and the networked <c>OxygenPressureStation</c> at the station model. Idempotent; run from
    /// the menu or the Unity CLI. Saves the scene.
    /// </summary>
    public static class OxygenStationSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/OxygenConfig.asset";
        const string SteamMaterialPath = "Assets/Models/Gemi/Materials/UP_o2_steam.mat";
        const string SoftDotPath = "Assets/Models/Gemi/Textures/UP_spark_dot.png";
        const string SparkMaterialPath = "Assets/Models/Gemi/Materials/UP_wire_spark.mat";
        const string FontPath = "Assets/Fonts/VT323/VT323-Regular.ttf";
        // Not "OxygenStation": the cabin's block collider already has that name (the crosshair looks through it).
        const string StationName = "OxygenPressureStation";
        const string ModelName = "Oxygen_Station";

        [MenuItem("Under Pressure/Setup/Oxygen Pressure Station")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            OxygenConfig cfg = EnsureConfig(sb);
            cfg.steamMaterial = EnsureSteamMaterial(sb);
            cfg.sparkMaterial = AssetDatabase.LoadAssetAtPath<Material>(SparkMaterialPath);
            sb.AppendLine("spark material: " + (cfg.sparkMaterial != null ? "linked" : "MISSING (run Wire Cabinet Station setup)"));
            if (cfg.endFont == null)
                cfg.endFont = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            sb.AppendLine("end font: " + (cfg.endFont != null ? cfg.endFont.name : "MISSING (default font)"));
            EditorUtility.SetDirty(cfg);
            sb.AppendLine(EnsureStation(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[O2Setup]\n" + sb);
            return sb.ToString();
        }

        static OxygenConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<OxygenConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<OxygenConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        // Soft alpha-blended puff (not additive: steam must read pale against the bright cabin paint too).
        static Material EnsureSteamMaterial(StringBuilder sb)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(SoftDotPath);
            if (tex == null)
                sb.AppendLine("steam material: soft dot texture MISSING (run Wire Cabinet Station setup first)");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SteamMaterialPath);
            bool created = mat == null;
            if (created)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (sh == null)
                {
                    sb.AppendLine("steam material: FAIL no URP Particles/Unlit shader");
                    return null;
                }
                mat = new Material(sh) { name = "UP_o2_steam" };
                AssetDatabase.CreateAsset(mat, SteamMaterialPath);
            }
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f); // alpha
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            if (mat.HasProperty("_SoftParticlesEnabled"))
            {
                mat.SetFloat("_SoftParticlesEnabled", 1f);
                mat.EnableKeyword("_SOFTPARTICLES_ON");
            }
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetOverrideTag("RenderType", "Transparent");
            if (tex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.8f));
            EditorUtility.SetDirty(mat);
            sb.AppendLine($"steam material: {(created ? "created" : "updated")} {SteamMaterialPath}");
            return mat;
        }

        static string EnsureStation(OxygenConfig cfg)
        {
            GameObject model = GameObject.Find(ModelName);
            if (model == null)
                return "station: FAIL no " + ModelName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // At the middle of the model's meshes (the group pivot may sit at the submarine origin): the server's range
            // check measures from here.
            go.transform.SetPositionAndRotation(MeshCenter(model), Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<OxygenStation>(go);
            station.config = cfg;
            Ensure<OxygenPresenter>(go);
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
