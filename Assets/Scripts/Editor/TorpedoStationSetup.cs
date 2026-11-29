using System.IO;
using System.Text;
using Mirror;
using TMPro;
using UnderPressure.Oxygen;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.Torpedo;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the counter-torpedo station (MAIN_GDD › Karşı torpido): the config asset (shader,
    /// screen pictures, fonts), the networked <c>TorpedoStation</c> object at the helm's TORPEDA joystick (station, sonar
    /// scope presenter, presenter) and the <see cref="TorpedoJoystick"/> on the joystick model. Idempotent; run from the
    /// menu or the Unity CLI. Saves the scene.
    /// </summary>
    public static class TorpedoStationSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/TorpedoConfig.asset";
        const string StationName = "TorpedoStation";
        const string JoystickName = "Helm_Torpedo_Joystick";
        const string ShaderName = "UnderPressure/CRT_Sonar_Contacts";
        const string FontPath = "Assets/Fonts/VT323/VT323 SDF.asset";
        const string TexDir = "Assets/Models/Helm/Textures/";
        const string OxygenConfigPath = "Assets/Settings/Gameplay/OxygenConfig.asset";
        const string ButtonName = "Torpedo_Fire_Button";
        const string ButtonMatPath = "Assets/Models/Helm/Materials/UP_torpedo_fire_button.mat";
        const string GemiMat = "Assets/Models/Gemi/Materials/";
        const string LabelFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        // On the joystick module plate, mirrored with the stick about the plate's centre (the stick's box is at local
        // x -0.095, z 0.018; plate top at y 0.008). Twice its first size, with a wider base (user, 2026-11-29).
        static readonly Vector3 ButtonLocal = new Vector3(0.095f, 0.008f, 0.018f);
        const float ButtonScale = 2f;
        const float ButtonBaseWiden = 1.3f;

        [MenuItem("Under Pressure/Setup/Torpedo Station")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            TorpedoConfig cfg = EnsureConfig(sb);
            sb.AppendLine(EnsureStation(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[TorpedoStationSetup]\n" + sb);
            return sb.ToString();
        }

        static TorpedoConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<TorpedoConfig>(ConfigPath);
            if (cfg == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
                cfg = ScriptableObject.CreateInstance<TorpedoConfig>();
                AssetDatabase.CreateAsset(cfg, ConfigPath);
                sb.AppendLine("config: created " + ConfigPath);
            }
            else
                sb.AppendLine("config: exists");
            if (cfg.scopeShader == null) cfg.scopeShader = Shader.Find(ShaderName);
            if (cfg.scopeFont == null) cfg.scopeFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (cfg.screenReady == null) cfg.screenReady = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "T_TorpedoScreen_Ready.png");
            if (cfg.screenLoading == null) cfg.screenLoading = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "T_TorpedoScreen_Loading.png");
            if (cfg.screenLoadingFrames == null || cfg.screenLoadingFrames.Length == 0)
            {
                // the LOADING pictures 0 %…100 % (make_torpedo_screen.py frames), so the screen fills after each shot
                var frames = new System.Collections.Generic.List<Texture2D>();
                for (int i = 0; i <= 20; i++)
                {
                    Texture2D f = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + $"TorpedoLoad/T_TorpedoScreen_Loading_{i:00}.png");
                    if (f != null) frames.Add(f);
                }
                cfg.screenLoadingFrames = frames.ToArray();
            }
            if (cfg.screenEmpty == null) cfg.screenEmpty = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "T_TorpedoScreen_Empty.png");
            if (cfg.endFont == null)
            {
                var o2 = AssetDatabase.LoadAssetAtPath<OxygenConfig>(OxygenConfigPath);
                if (o2 != null) cfg.endFont = o2.endFont;
            }
            EditorUtility.SetDirty(cfg);
            sb.AppendLine($"config: shader {(cfg.scopeShader != null)}, font {(cfg.scopeFont != null)}, " +
                          $"screens {(cfg.screenReady != null)}/{(cfg.screenLoading != null)}/{(cfg.screenEmpty != null)}, endFont {(cfg.endFont != null)}");
            return cfg;
        }

        static string EnsureStation(TorpedoConfig cfg)
        {
            GameObject joystick = GameObject.Find(JoystickName);
            if (joystick == null)
                return "station: FAIL no " + JoystickName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // At the joystick: the server's range check measures from here.
            go.transform.SetPositionAndRotation(joystick.transform.position, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<TorpedoStation>(go);
            station.config = cfg;
            station.radio = Object.FindAnyObjectByType<RadioSonarStation>();
            station.power = Object.FindAnyObjectByType<PowerFuseStation>();
            Ensure<SonarScopePresenter>(go).station = station;
            Ensure<TorpedoPresenter>(go).station = station;
            EditorUtility.SetDirty(go);

            var view = Ensure<TorpedoJoystick>(joystick);
            view.station = station;
            string button = EnsureFireButton(joystick, station);
            EditorUtility.SetDirty(joystick);
            return $"station: {(created ? "created" : "updated")} at {go.transform.position:F3}; links radio {(station.radio != null)}, " +
                   $"power {(station.power != null)}; joystick view on {JoystickName}; {button}";
        }

        /// <summary>
        /// The red fire button (user decision 2026-11-28): steel base, black bezel, a red mushroom cap that glows when the
        /// tube is loaded, and a cream "PUSK" plate in front. Built from Unity's primitives (no colliders), parented to the
        /// joystick module so it sits on its plate. Rebuilt from scratch on every run.
        /// </summary>
        static string EnsureFireButton(GameObject joystick, TorpedoStation station)
        {
            Transform old = joystick.transform.Find(ButtonName);
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            Material iron = AssetDatabase.LoadAssetAtPath<Material>(GemiMat + "UP_iron.mat");
            Material dark = AssetDatabase.LoadAssetAtPath<Material>(GemiMat + "UP_dark.mat");
            Material paper = AssetDatabase.LoadAssetAtPath<Material>(GemiMat + "UP_paper.mat");
            Material ink = AssetDatabase.LoadAssetAtPath<Material>(GemiMat + "UP_ink.mat");
            Material red = EnsureRedMaterial(iron);

            var root = new GameObject(ButtonName);
            root.transform.SetParent(joystick.transform, false);
            root.transform.localPosition = ButtonLocal;
            root.transform.localScale = Vector3.one * ButtonScale;
            Part(root.transform, "Fire_Button_Base", PrimitiveType.Cylinder, new Vector3(0f, 0.006f, 0f),
                 new Vector3(0.062f * ButtonBaseWiden, 0.006f, 0.062f * ButtonBaseWiden), iron);
            Part(root.transform, "Fire_Button_Bezel", PrimitiveType.Cylinder, new Vector3(0f, 0.0145f, 0f), new Vector3(0.050f, 0.0025f, 0.050f), dark);
            var cap = new GameObject("Fire_Button_Cap");
            cap.transform.SetParent(root.transform, false);
            cap.transform.localPosition = new Vector3(0f, 0.017f, 0f);
            Part(cap.transform, "Fire_Button_Cap_Body", PrimitiveType.Cylinder, new Vector3(0f, 0.0045f, 0f), new Vector3(0.040f, 0.0045f, 0.040f), red);
            Part(cap.transform, "Fire_Button_Cap_Dome", PrimitiveType.Sphere, new Vector3(0f, 0.009f, 0f), new Vector3(0.040f, 0.013f, 0.040f), red);
            Part(root.transform, "Fire_Button_Plate", PrimitiveType.Cube, new Vector3(0f, 0.00075f, -0.0475f), new Vector3(0.052f, 0.0015f, 0.017f), paper);

            var label = new GameObject("Fire_Button_Label");
            label.transform.SetParent(root.transform, false);
            label.transform.localPosition = new Vector3(0f, 0.0017f, -0.0475f);
            label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // lies on the plate, read from the player's side
            var tmp = label.AddComponent<TextMeshPro>();
            tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LabelFontPath);
            tmp.text = "FIRE";   // English: the boat is American (user, 2026-11-29)
            tmp.fontSize = 0.12f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = ink != null && ink.HasProperty("_BaseColor") ? ink.GetColor("_BaseColor") : new Color(0.12f, 0.1f, 0.08f);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(0.05f, 0.015f);

            var fire = root.AddComponent<TorpedoFireButton>();
            fire.station = station;
            return "fire button built at local " + ButtonLocal.ToString("F3") + $" (materials iron {(iron != null)}, dark {(dark != null)}, red {(red != null)}, font {(tmp.font != null)})";
        }

        static void Part(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.identity;
            // Unity's cylinder is 2 units tall and 1 wide: size is (diameter, half height, diameter); others are full sizes
            go.transform.localScale = type == PrimitiveType.Cylinder ? new Vector3(size.x, size.y, size.z) : size;
            var mr = go.GetComponent<MeshRenderer>();
            if (mat != null) mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }

        static Material EnsureRedMaterial(Material template)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(ButtonMatPath);
            if (m == null)
            {
                m = template != null ? new Material(template) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, ButtonMatPath);
            }
            m.SetColor("_BaseColor", new Color(0.62f, 0.06f, 0.04f));
            m.SetFloat("_Smoothness", 0.62f);
            m.SetFloat("_Metallic", 0f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", new Color(1f, 0.12f, 0.06f));
            EditorUtility.SetDirty(m);
            return m;
        }

        static T Ensure<T>(GameObject go) where T : Component
        {
            T c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }
    }
}
