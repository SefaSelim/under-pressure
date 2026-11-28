// Under Pressure/Setup/Tutorial: builds the start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi).
//  - Assets/Settings/Gameplay/TutorialConfig.asset: the four lessons (sonar code, helm wires, fuse box, oxygen), their
//    spotlight targets, the lines and subtitles read from Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md with the clips
//    of the same names, the radio sound effects and the subtitle font;
//  - scene root "Tutorial" (NetworkIdentity + TutorialDirector + TutorialPresenter);
//  - scene root "Tutorial_Radio": a stand-in cube on the sonar field table (the real radio model replaces it later).
// Re-runnable: it updates what it made. Saves the scene.
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Mirror;
using TMPro;
using UnderPressure.Tutorial;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    public static class TutorialSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/TutorialConfig.asset";
        const string VoiceDir = "Assets/Audio/Tutorial/Voice/";
        const string SfxDir = "Assets/Audio/Tutorial/";
        const string LinesFile = VoiceDir + "TUTORIAL_LINES.md";
        const string SubtitleFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        const string RadioMaterialPath = "Assets/Settings/Gameplay/M_Tutorial_RadioStandIn.mat";
        const string TableName = "Sonar_Field_Table_Worktop";

        [MenuItem("Under Pressure/Setup/Tutorial")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            TutorialConfig cfg = AssetDatabase.LoadAssetAtPath<TutorialConfig>(ConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<TutorialConfig>();
                AssetDatabase.CreateAsset(cfg, ConfigPath);
                sb.AppendLine("config: created");
            }
            FillConfig(cfg, sb);
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssets();
            sb.AppendLine(EnsureSceneObjects(cfg));
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[TutorialSetup]\n" + sb);
            return sb.ToString();
        }

        static void FillConfig(TutorialConfig cfg, StringBuilder sb)
        {
            // Lessons in order; spotlight targets are the station roots (world positions noted for reference).
            cfg.steps = new[]
            {
                Step(TutorialConfig.Puzzle.Sonar, "RadioSonarStation", new Vector3(0f, 0.05f, 0f), new Vector3(1.1f, 1.35f, -0.5f), "TUT_R"),      // (-1.33, 1.22, 1.88)
                Step(TutorialConfig.Puzzle.HelmWires, "WireCabinetStation", new Vector3(0f, 0.1f, -0.3f), new Vector3(0.2f, 0.9f, -1.7f), "TUT_W"), // (0, 0.47, 3.94) under the helm
                Step(TutorialConfig.Puzzle.FuseBox, "PowerFuseStation", Vector3.zero, new Vector3(-1.1f, 0.95f, 0.9f), "TUT_F"),                    // (1.34, 1.55, -4.35)
                Step(TutorialConfig.Puzzle.Oxygen, "OxygenPressureStation", new Vector3(0f, 0.4f, 0.3f), new Vector3(-1.4f, 1.4f, -0.2f), "TUT_O"), // (1.74, 1.0, 1.62)
            };
            cfg.openingLine = "TUT_00";
            cfg.endingLine = "TUT_99";

            var lines = new List<TutorialConfig.Line>();
            string md = File.ReadAllText(LinesFile, Encoding.UTF8);
            foreach (Match m in Regex.Matches(md, @"(?m)^\| (TUT_\w+) \| [^|]* \| (.+?) \|\s*$"))
            {
                string id = m.Groups[1].Value;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(VoiceDir + id + ".wav");
                if (clip == null) sb.AppendLine("line: MISSING clip " + id);
                lines.Add(new TutorialConfig.Line { id = id, clip = clip, subtitle = m.Groups[2].Value.Trim() });
            }
            cfg.lines = lines.ToArray();
            sb.AppendLine("lines: " + lines.Count);
            cfg.clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Click.wav");
            cfg.staticClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Static.wav");
            cfg.cutoffClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Cutoff.wav");
            cfg.subtitleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SubtitleFontPath);
        }

        static TutorialConfig.Step Step(TutorialConfig.Puzzle p, string target, Vector3 aim, Vector3 lamp, string prefix) =>
            new TutorialConfig.Step
            {
                puzzle = p, target = target, aimOffset = aim, lampOffset = lamp,
                intro = prefix + "0", hints = new[] { prefix + "1", prefix + "2", prefix + "3" },
            };

        static string EnsureSceneObjects(TutorialConfig cfg)
        {
            var sb = new StringBuilder();
            GameObject root = GameObject.Find("Tutorial");
            if (root == null)
            {
                root = new GameObject("Tutorial");
                root.AddComponent<NetworkIdentity>();
                sb.AppendLine("scene: + Tutorial");
            }
            var director = root.GetComponent<TutorialDirector>();
            if (director == null) director = root.AddComponent<TutorialDirector>();
            director.config = cfg;
            if (root.GetComponent<TutorialPresenter>() == null) root.AddComponent<TutorialPresenter>();
            EditorUtility.SetDirty(director);

            GameObject radio = GameObject.Find(cfg.radioName);
            if (radio == null)
            {
                radio = GameObject.CreatePrimitive(PrimitiveType.Cube);
                radio.name = cfg.radioName;
                Object.DestroyImmediate(radio.GetComponent<Collider>());   // a prop: nothing should aim at or bump it
                sb.AppendLine("scene: + " + cfg.radioName);
            }
            radio.transform.localScale = new Vector3(0.26f, 0.17f, 0.13f);
            // On the sonar field table, at its aft end (away from the screens), resting on the top.
            Renderer table = FindRenderer(TableName);
            if (table != null)
            {
                Bounds b = table.bounds;
                radio.transform.position = new Vector3(b.center.x + b.extents.x * 0.25f, b.max.y + 0.085f, b.min.z + 0.25f);
                radio.transform.rotation = Quaternion.Euler(0f, 74f, 0f);
                sb.AppendLine($"radio: on {TableName} at {radio.transform.position:F2}");
            }
            else
            {
                radio.transform.position = new Vector3(-1.4f, 0.85f, -3.1f);
                sb.AppendLine("radio: table not found, placed at " + radio.transform.position);
            }
            var mat = AssetDatabase.LoadAssetAtPath<Material>(RadioMaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Tutorial_RadioStandIn" };
                mat.SetColor("_BaseColor", new Color(0.22f, 0.25f, 0.2f));
                mat.SetFloat("_Smoothness", 0.25f);
                AssetDatabase.CreateAsset(mat, RadioMaterialPath);
            }
            radio.GetComponent<Renderer>().sharedMaterial = mat;
            if (radio.GetComponent<TutorialRadio>() == null) radio.AddComponent<TutorialRadio>();
            return sb.ToString();
        }

        static Renderer FindRenderer(string name)
        {
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (r.name == name)
                    return r;
            return null;
        }
    }
}
