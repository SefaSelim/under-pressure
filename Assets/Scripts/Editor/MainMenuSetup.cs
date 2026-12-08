using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnderPressure.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/Main Menu (MAIN_GDD › Ana menü): makes the menu's dynamic TMP fonts (Black Ops One, Barlow
    /// Semi Condensed SemiBold / Bold / Medium; PT Mono, VT323 and Caveat Brush already exist), the additive UI material,
    /// <c>MainMenuConfig.asset</c> (key art, fonts, ambient clips), the key art's import settings, and the
    /// <c>MainMenu</c> scene (camera, the menu controller); puts it first in Build Settings, before the new submarine (the jam cabin stays listed, disabled), and drops the
    /// network prefab into it (the lobby runs on the menu).
    /// Safe to run again: existing assets are updated, not duplicated.
    /// </summary>
    public static class MainMenuSetup
    {
        const string Dir = "Assets/Art/MainMenu/";
        const string FontDir = Dir + "Fonts/";
        const string ScenePath = "Assets/Scenes/MainMenu.unity";
        const string GameScenePath = LobbyNetworkSetup.GameScenePath;
        const string JamScenePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Under Pressure/Setup/Main Menu")]
        public static void Run()
        {
            if (!AssetDatabase.IsValidFolder(Dir + "Fonts")) AssetDatabase.CreateFolder("Assets/Art/MainMenu", "Fonts");

            // key art: full size, no mips, high quality
            var ti = (TextureImporter)AssetImporter.GetAtPath(Dir + "T_MenuKeyArt.png");
            if (ti != null)
            {
                ti.mipmapEnabled = false;
                ti.maxTextureSize = 4096;
                ti.textureCompression = TextureImporterCompression.CompressedHQ;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.SaveAndReimport();
            }

            string cfgPath = Dir + "MainMenuConfig.asset";
            var cfg = AssetDatabase.LoadAssetAtPath<MainMenuConfig>(cfgPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<MainMenuConfig>();
                AssetDatabase.CreateAsset(cfg, cfgPath);
            }
            cfg.keyArt = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "T_MenuKeyArt.png");

            string matPath = Dir + "M_UIAdditive.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader add = Shader.Find("UnderPressure/UI Additive");
            if (mat == null && add != null)
            {
                mat = new Material(add);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            cfg.additive = mat;

            cfg.titleFont = DynamicFont("Assets/Fonts/Black_Ops_One/BlackOpsOne-Regular.ttf", "BlackOpsOne Menu SDF");
            cfg.itemFont = DynamicFont("Assets/Fonts/Barlow_Semi_Condensed/BarlowSemiCondensed-SemiBold.ttf", "Barlow SemiBold Menu SDF");
            cfg.boldFont = DynamicFont("Assets/Fonts/Barlow_Semi_Condensed/BarlowSemiCondensed-Bold.ttf", "Barlow Bold Menu SDF");
            cfg.bodyFont = DynamicFont("Assets/Fonts/Barlow_Semi_Condensed/BarlowSemiCondensed-Medium.ttf", "Barlow Medium Menu SDF");
            cfg.monoFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/PTMono/PT Mono SDF.asset");
            cfg.crtFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/VT323/VT323 SDF.asset");
            cfg.handFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/CaveatBrush/Caveat Brush SDF.asset");

            const string a = "Assets/Audio/PS1/";
            cfg.bedLoop = AssetDatabase.LoadAssetAtPath<AudioClip>(a + "Ambience/amb_deep_pressure.wav");
            cfg.waterLoop = AssetDatabase.LoadAssetAtPath<AudioClip>(a + "Ambience/water_outer_bed.wav");
            cfg.creaks = new[] { "hull_pipe_creak", "hull_strap_creak", "hull_steel_strain", "hull_thermal_contract", "hull_rivet_pop", "hull_hatch_top_creak" }
                .Select(n => AssetDatabase.LoadAssetAtPath<AudioClip>(a + "Hull/" + n + ".wav")).Where(c => c != null).ToArray();
            cfg.groan = AssetDatabase.LoadAssetAtPath<AudioClip>(a + "Hull/hull_groan_swell.wav");
            cfg.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Menu/menu_theme.wav");
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssets();

            BuildScene(cfg);
            SetBuildScenes();
            Debug.Log($"[MainMenuSetup] config {cfgPath}: keyArt {cfg.keyArt != null}, additive {cfg.additive != null}, fonts " +
                      $"{cfg.titleFont != null}/{cfg.itemFont != null}/{cfg.boldFont != null}/{cfg.bodyFont != null}/{cfg.monoFont != null}/{cfg.crtFont != null}/{cfg.handFont != null}, " +
                      $"bed {cfg.bedLoop != null}, water {cfg.waterLoop != null}, creaks {cfg.creaks.Length}, groan {cfg.groan != null}; scene {ScenePath}");
        }

        static TMP_FontAsset DynamicFont(string ttfPath, string name)
        {
            string path = FontDir + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null) return existing;
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null)
            {
                Debug.LogWarning("[MainMenuSetup] missing font " + ttfPath);
                return null;
            }
            TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = name;
            AssetDatabase.CreateAsset(fa, path);
            if (fa.atlasTextures != null)
                foreach (Texture2D t in fa.atlasTextures)
                    if (t != null) { t.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(t, fa); }
            if (fa.material != null)
            {
                fa.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
            }
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            return fa;
        }

        static void BuildScene(MainMenuConfig cfg)
        {
            Scene active = SceneManager.GetActiveScene();
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool opened = scene.IsValid() && scene.isLoaded;
            if (!opened)
                scene = System.IO.File.Exists(ScenePath)
                    ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive)
                    : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            foreach (GameObject root in scene.GetRootGameObjects())
                Object.DestroyImmediate(root);

            var camGo = new GameObject("Main Camera");
            SceneManager.MoveGameObjectToScene(camGo, scene);
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0;   // the menu is all screen-space UI
            camGo.AddComponent<AudioListener>();

            var menuGo = new GameObject("MainMenu");
            SceneManager.MoveGameObjectToScene(menuGo, scene);
            menuGo.AddComponent<MainMenuController>().config = cfg;

            // the lobby runs on the menu: the network manager lives here (Under Pressure/Setup/Lobby Network makes the prefab)
            var netPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LobbyNetworkSetup.PrefabPath);
            if (netPrefab != null)
            {
                var net = (GameObject)PrefabUtility.InstantiatePrefab(netPrefab, scene);
                net.name = "Network";
            }
            else Debug.LogWarning("[Menu] no network prefab yet: run Under Pressure/Setup/Lobby Network");

            EditorSceneManager.SaveScene(scene, ScenePath);
            if (!opened && scene != active)
                EditorSceneManager.CloseScene(scene, true);
        }

        static void SetBuildScenes()
        {
            // the game is the new submarine; the frozen jam cabin stays listed but disabled (user decision 2026-12-08)
            var list = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene(GameScenePath, true) };
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s.path != ScenePath && s.path != GameScenePath) list.Add(s.path == JamScenePath ? new EditorBuildSettingsScene(JamScenePath, false) : s);
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
