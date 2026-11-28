using System.IO;
using System.Text;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Power;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler):
    /// config asset, four lit-lamp materials, the networked <c>PowerFuseStation</c> at the panel and the
    /// <c>MandatoryEventDirector</c>. Idempotent; run from the menu or the Unity CLI.
    /// </summary>
    public static class PowerFuseSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/PowerFuseConfig.asset";
        const string MaterialDir = "Assets/Models/Gemi/Materials";
        const string OffMaterialPath = "Assets/Models/Gemi/Materials/UP_white.mat";
        const string StationName = "PowerFuseStation";
        const string DirectorName = "MandatoryEventDirector";
        const string PanelName = "Station_Fuse_Box";

        // Letter order Z S A F = Yeşil, Mavi, Turuncu, Mor (the note on the door). Hues kept far apart so blue and
        // purple never read alike in the dark; emission is HDR so Bloom gives them a glow.
        static readonly (string name, Color baseColor, Color emission)[] LampColors =
        {
            ("UP_lamp_green", new Color(0.32f, 0.95f, 0.36f), new Color(0.35f, 2.6f, 0.45f)),
            ("UP_lamp_blue", new Color(0.25f, 0.5f, 1f), new Color(0.3f, 0.85f, 3.0f)),
            ("UP_lamp_orange", new Color(1f, 0.52f, 0.12f), new Color(3.0f, 1.15f, 0.12f)),
            ("UP_lamp_purple", new Color(0.78f, 0.28f, 1f), new Color(2.1f, 0.35f, 2.9f)),
        };

        [MenuItem("Under Pressure/Setup/Power Fuse Station")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            PowerFuseConfig cfg = EnsureConfig(sb);
            EnsureLampMaterials(cfg, sb);
            sb.AppendLine(EnsureStation(cfg));
            sb.AppendLine(EnsureDirector());
            sb.AppendLine(LinkRadio());
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[PowerSetup]\n" + sb);
            return sb.ToString();
        }

        static PowerFuseConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<PowerFuseConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<PowerFuseConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        static void EnsureLampMaterials(PowerFuseConfig cfg, StringBuilder sb)
        {
            var template = AssetDatabase.LoadAssetAtPath<Material>(OffMaterialPath);
            if (template == null)
            {
                sb.AppendLine("lamps: FAIL no " + OffMaterialPath);
                return;
            }
            if (cfg.lampMaterials == null || cfg.lampMaterials.Length != LampColors.Length)
                cfg.lampMaterials = new Material[LampColors.Length];
            for (int i = 0; i < LampColors.Length; i++)
            {
                (string name, Color baseColor, Color emission) = LampColors[i];
                string path = $"{MaterialDir}/{name}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                bool created = mat == null;
                if (created)
                {
                    mat = new Material(template) { name = name };
                    AssetDatabase.CreateAsset(mat, path);
                }
                mat.SetColor("_BaseColor", baseColor);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
                mat.SetColor("_EmissionColor", emission);
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                EditorUtility.SetDirty(mat);
                cfg.lampMaterials[i] = mat;
                sb.AppendLine($"lamps: {(created ? "created" : "updated")} {path}");
            }
            EditorUtility.SetDirty(cfg);
        }

        static string EnsureStation(PowerFuseConfig cfg)
        {
            GameObject panel = GameObject.Find(PanelName);
            if (panel == null)
                return "station: FAIL no " + PanelName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // At the panel: the server's range check and the panel's 3D sound both measure from here.
            go.transform.SetPositionAndRotation(panel.transform.position, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<PowerFuseStation>(go);
            station.config = cfg;
            var src = Ensure<AudioSource>(go);
            src.playOnAwake = false;
            var ship = Ensure<ShipPower>(go);
            ship.config = cfg;
            var audio = Ensure<PowerAudio>(go);
            audio.config = cfg;
            audio.power = ship;
            var presenter = Ensure<PowerFusePresenter>(go);
            presenter.shipPower = ship;
            presenter.powerAudio = audio;
            EditorUtility.SetDirty(go);
            return $"station: {(created ? "created" : "updated")} at {go.transform.position:F3}";
        }

        static string EnsureDirector()
        {
            GameObject go = GameObject.Find(DirectorName);
            bool created = go == null;
            if (created)
                go = new GameObject(DirectorName);
            var d = Ensure<MandatoryEventDirector>(go);
            if (created)
                d.minGapSeconds = 60f;
            Ensure<MandatoryEventDevKeys>(go);
            EditorUtility.SetDirty(go);
            return $"director: {(created ? "created" : "updated")} (gap {d.minGapSeconds:0} s)";
        }

        /// <summary>The radio and sonar run on the ship's power (user decision 2026-11-28): give the radio station its source.</summary>
        static string LinkRadio()
        {
            var radio = Object.FindAnyObjectByType<UnderPressure.Radio.RadioSonarStation>();
            var power = Object.FindAnyObjectByType<PowerFuseStation>();
            if (radio == null || power == null)
                return "radio power: FAIL " + (radio == null ? "no RadioSonarStation" : "no PowerFuseStation");
            radio.power = power;
            EditorUtility.SetDirty(radio);
            return "radio power: RadioSonarStation.power = PowerFuseStation";
        }

        static T Ensure<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }
    }
}
