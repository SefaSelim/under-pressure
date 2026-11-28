using System.IO;
using System.Text;
using Mirror;
using UnderPressure.Power;
using UnderPressure.Wire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the helm wire fault (MAIN_GDD › Dümen elektriği): config asset, the additive spark
    /// material and its soft dot texture, and the networked <c>WireCabinetStation</c> at the cabinet, linked to the fuse
    /// panel's power and sound. Idempotent; run from the menu or the Unity CLI. Saves the scene.
    /// </summary>
    public static class WireCabinetSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/WireCabinetConfig.asset";
        const string SparkTexturePath = "Assets/Models/Gemi/Textures/UP_spark_dot.png";
        const string SparkMaterialPath = "Assets/Models/Gemi/Materials/UP_wire_spark.mat";
        const string StationName = "WireCabinetStation";
        const string CabinetName = "Helm_Wire_Cabinet";

        [MenuItem("Under Pressure/Setup/Wire Cabinet Station")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            WireCabinetConfig cfg = EnsureConfig(sb);
            cfg.sparkMaterial = EnsureSparkMaterial(sb);
            EditorUtility.SetDirty(cfg);
            sb.AppendLine(EnsureStation(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[WireSetup]\n" + sb);
            return sb.ToString();
        }

        static WireCabinetConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<WireCabinetConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<WireCabinetConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        static Material EnsureSparkMaterial(StringBuilder sb)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(SparkTexturePath);
            if (tex == null)
            {
                const int size = 64;
                var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
                float r = size * 0.5f;
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                    // A hot core with a soft falloff: reads as a point at a distance, as a glow up close.
                    float a = Mathf.Clamp01(Mathf.Exp(-d * d * 6f) * 1.15f - 0.02f);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
                t.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(SparkTexturePath));
                File.WriteAllBytes(SparkTexturePath, t.EncodeToPNG());
                Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(SparkTexturePath);
                if (AssetImporter.GetAtPath(SparkTexturePath) is TextureImporter ti)
                {
                    ti.alphaIsTransparency = true;
                    ti.mipmapEnabled = true;
                    ti.wrapMode = TextureWrapMode.Clamp;
                    ti.SaveAndReimport();
                }
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>(SparkTexturePath);
                sb.AppendLine("spark texture: created " + SparkTexturePath);
            }

            var mat = AssetDatabase.LoadAssetAtPath<Material>(SparkMaterialPath);
            bool created = mat == null;
            if (created)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (sh == null)
                {
                    sb.AppendLine("spark material: FAIL no URP Particles/Unlit shader");
                    return null;
                }
                mat = new Material(sh) { name = "UP_wire_spark" };
                AssetDatabase.CreateAsset(mat, SparkMaterialPath);
            }
            // Transparent, additive, HDR-hot colour so Bloom gives the sparks a glow.
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetOverrideTag("RenderType", "Transparent");
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(4f, 3.2f, 2.2f, 1f));
            EditorUtility.SetDirty(mat);
            sb.AppendLine($"spark material: {(created ? "created" : "updated")} {SparkMaterialPath}");
            return mat;
        }

        static string EnsureStation(WireCabinetConfig cfg)
        {
            GameObject cabinet = GameObject.Find(CabinetName);
            if (cabinet == null)
                return "station: FAIL no " + CabinetName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // At the cabinet: the server's range check measures from here.
            go.transform.SetPositionAndRotation(cabinet.transform.position, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<WireCabinetStation>(go);
            station.config = cfg;
            station.power = Object.FindAnyObjectByType<PowerFuseStation>();
            var presenter = Ensure<WireCabinetPresenter>(go);
            presenter.powerAudio = Object.FindAnyObjectByType<PowerAudio>();
            EditorUtility.SetDirty(go);
            return $"station: {(created ? "created" : "updated")} at {go.transform.position:F3}; power " +
                   (station.power != null ? "linked" : "MISSING") + ", audio " + (presenter.powerAudio != null ? "linked" : "MISSING");
        }

        static T Ensure<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }
    }
}
