using System.IO;
using System.Text;
using TMPro;
using UnderPressure.Intro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable setup for the victory finale "Güvenli sular" (MAIN_GDD › Zafer finali): the sea, sky, spray, strap and
    /// buckle materials, the config asset with its links and radio lines, and the scene object <c>Outro</c> with
    /// <see cref="OutroDirector"/>. Idempotent; run from the menu or the Unity CLI. Saves the scene. The handler's two
    /// recordings go in <c>Assets/Audio/Outro/Voice/</c> as VO_12.wav and VO_13.wav; run the menu again to link them.
    /// </summary>
    public static class OutroSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/OutroConfig.asset";
        const string ArtDir = "Assets/Art/Outro";
        const string SeaShader = "UnderPressure/Sea_Outro_Surface";
        const string SkyShader = "UnderPressure/Sky_Outro_Dawn";
        const string ScreenFontPath = "Assets/Fonts/VT323/VT323 SDF.asset";
        const string TitleFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        const string SubtitleFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        const string AgentModelPath = "Assets/Characters/Submariner/Character_01.fbx";
        const string AgentControllerPath = "Assets/Characters/Submariner/Sailor.controller";
        const string StrapCreakPath = "Assets/Audio/PS1/Hull/hull_strap_creak.wav";
        const string VoiceFolder = "Assets/Audio/Outro/Voice/";
        const string RootName = "Outro";
        const string DefeatConfigPath = "Assets/Settings/Gameplay/DefeatConfig.asset";
        const string DefeatRootName = "Defeat";
        const string HullDir = "Assets/Audio/PS1/Hull/";

        // The defeat's radio (shot 4 "Cevap yok" starts at 19 s): the handler calls, nobody answers.
        // Recordings LOS_00–02 (user, 2026-11-29; planned as VO_14–16).
        static readonly (string id, int shot, float offset, string subtitle)[] DefeatVoiceTable =
        {
            ("LOS_00", 3, 0.8f, "Cevap verin, yoldaşlar."),
            ("LOS_01", 3, 3.0f, "Beni duyuyor musunuz?"),
            ("LOS_02", 3, 5.4f, "Vatan bekliyor."),
        };

        // The handler's two lines in shot 3 (PDF: 10.8–12.6 s and 14.0–16.5 s; shot 3 starts at 10 s).
        // Recordings WIN_00–01 (user, 2026-11-29; planned as VO_12–13).
        static readonly (string id, int shot, float offset, string subtitle)[] VoiceTable =
        {
            ("WIN_00", 2, 0.8f, "Sovyet sularındasınız."),
            ("WIN_01", 2, 4.0f, "Hoş geldiniz, yoldaşlar."),
        };

        [MenuItem("Under Pressure/Setup/Outro")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            Directory.CreateDirectory(ArtDir);
            OutroConfig cfg = EnsureConfig(sb);
            cfg.seaMaterial = Sea(sb);
            cfg.skyMaterial = Sky(sb);
            cfg.dropletMaterial = Droplet(sb);
            cfg.lensMaterial = Ensure(ArtDir + "/M_OutroLens.mat", "UnderPressure/Outro_LensWater", sb);
            cfg.strapMaterial = Lit(ArtDir + "/M_OutroStrap.mat", new Color(0.17f, 0.15f, 0.10f), 0f, 0.08f, sb);
            cfg.buckleMaterial = Lit(ArtDir + "/M_OutroBuckle.mat", new Color(0.56f, 0.56f, 0.53f), 0.85f, 0.42f, sb);
            cfg.titleFont = Load<TMP_FontAsset>(TitleFontPath, "title font", sb);
            cfg.screenFont = Load<TMP_FontAsset>(ScreenFontPath, "screen font", sb);
            cfg.subtitleFont = Load<TMP_FontAsset>(SubtitleFontPath, "subtitle font", sb);
            cfg.agentModel = Load<GameObject>(AgentModelPath, "agent model", sb);
            cfg.agentController = Load<RuntimeAnimatorController>(AgentControllerPath, "agent controller", sb);
            ApplyVoice(cfg, sb);
            EditorUtility.SetDirty(cfg);
            sb.AppendLine(EnsureSceneObject(cfg, Load<AudioClip>(StrapCreakPath, "strap creak", sb)));
            sb.Append(SetupDefeat(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[OutroSetup]\n" + sb);
            return sb.ToString();
        }

        /// <summary>The defeat ending (MAIN_GDD › Kötü son): config, PS1 hull clips, radio lines, scene object <c>Defeat</c>.</summary>
        static string SetupDefeat(OutroConfig shared)
        {
            var sb = new StringBuilder();
            var cfg = AssetDatabase.LoadAssetAtPath<DefeatConfig>(DefeatConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<DefeatConfig>();
                AssetDatabase.CreateAsset(cfg, DefeatConfigPath);
                sb.AppendLine("defeat config: created " + DefeatConfigPath);
            }
            cfg.groanLow = Load<AudioClip>(HullDir + "hull_groan_low.wav", "defeat groan low", sb);
            cfg.groanSwell = Load<AudioClip>(HullDir + "hull_groan_swell.wav", "defeat groan swell", sb);
            cfg.steelStrain = Load<AudioClip>(HullDir + "hull_steel_strain.wav", "defeat steel strain", sb);
            cfg.rivetPop = Load<AudioClip>(HullDir + "hull_rivet_pop.wav", "defeat rivet pop", sb);
            cfg.distantBoom = Load<AudioClip>(HullDir + "hull_distant_boom.wav", "defeat distant boom", sb);
            cfg.metalScreech = Load<AudioClip>(HullDir + "hull_metal_screech.wav", "defeat metal screech", sb);
            cfg.steamHiss = Load<AudioClip>(HullDir + "hull_steam_hiss.wav", "defeat steam hiss", sb);
            if (cfg.voiceLines == null || cfg.voiceLines.Length != DefeatVoiceTable.Length)
            {
                cfg.voiceLines = new IntroConfig.VoiceLine[DefeatVoiceTable.Length];
                for (int i = 0; i < DefeatVoiceTable.Length; i++)
                {
                    var v = DefeatVoiceTable[i];
                    cfg.voiceLines[i] = new IntroConfig.VoiceLine { id = v.id, shot = v.shot, offset = v.offset, subtitle = v.subtitle };
                }
            }
            LinkVoice(cfg.voiceLines, DefeatVoiceTable, sb);
            EditorUtility.SetDirty(cfg);

            GameObject go = GameObject.Find(DefeatRootName);
            bool created = go == null;
            if (created)
                go = new GameObject(DefeatRootName);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var d = go.GetComponent<DefeatDirector>();
            if (d == null)
                d = go.AddComponent<DefeatDirector>();
            d.config = cfg;
            d.shared = shared;
            EditorUtility.SetDirty(go);
            sb.AppendLine($"scene object: {(created ? "created" : "updated")} {DefeatRootName}");
            return sb.ToString();
        }

        /// <summary>Creates the two radio lines once; later runs only link recordings that have arrived (timings kept).</summary>
        static void ApplyVoice(OutroConfig cfg, StringBuilder sb)
        {
            Directory.CreateDirectory(VoiceFolder);
            if (cfg.voiceLines == null || cfg.voiceLines.Length != VoiceTable.Length)
            {
                cfg.voiceLines = new IntroConfig.VoiceLine[VoiceTable.Length];
                for (int i = 0; i < VoiceTable.Length; i++)
                {
                    var v = VoiceTable[i];
                    cfg.voiceLines[i] = new IntroConfig.VoiceLine { id = v.id, shot = v.shot, offset = v.offset, subtitle = v.subtitle };
                }
            }
            LinkVoice(cfg.voiceLines, VoiceTable, sb);
        }

        /// <summary>
        /// Links each line to its recording in <see cref="VoiceFolder"/>, by the table's id at the same index (timings and
        /// subtitles already in the config are kept; an id renamed in the table follows, and its old clip is dropped).
        /// </summary>
        public static void LinkVoice(IntroConfig.VoiceLine[] lines, (string id, int shot, float offset, string subtitle)[] table, StringBuilder sb)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                IntroConfig.VoiceLine l = lines[i];
                if (i < table.Length && l.id != table[i].id)
                {
                    l.id = table[i].id;
                    l.clip = null;
                }
                if (l.clip == null)
                    l.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(VoiceFolder + l.id + ".wav");
                sb.AppendLine($"voice {l.id}: {(l.clip != null ? $"{l.clip.name} {l.clip.length:F2} s" : "no recording yet (subtitle only)")}");
            }
        }

        /// <summary>Links the arrived recordings of both endings without re-running the rest of the setup. Saves the configs.</summary>
        public static string LinkVoiceOnly()
        {
            var sb = new StringBuilder();
            var outro = AssetDatabase.LoadAssetAtPath<OutroConfig>(ConfigPath);
            var defeat = AssetDatabase.LoadAssetAtPath<DefeatConfig>(DefeatConfigPath);
            if (outro != null) { LinkVoice(outro.voiceLines, VoiceTable, sb); EditorUtility.SetDirty(outro); }
            if (defeat != null) { LinkVoice(defeat.voiceLines, DefeatVoiceTable, sb); EditorUtility.SetDirty(defeat); }
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        static Material Sea(StringBuilder sb)
        {
            Material m = Ensure(ArtDir + "/M_OutroSea.mat", SeaShader, sb);
            if (m == null) return null;
            m.SetColor("_DeepColor", new Color(0.045f, 0.07f, 0.075f));
            m.SetColor("_ScatterColor", new Color(0.15f, 0.22f, 0.21f));
            m.SetColor("_SkyZenithColor", new Color(0.30f, 0.34f, 0.38f));
            m.SetColor("_SkyHorizonColor", new Color(0.50f, 0.53f, 0.55f));
            m.SetColor("_SunColor", new Color(1.0f, 0.76f, 0.56f));
            m.SetFloat("_SunStrength", 1.1f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Sky(StringBuilder sb)
        {
            Material m = Ensure(ArtDir + "/M_OutroSky.mat", SkyShader, sb);
            if (m == null) return null;
            m.SetColor("_ZenithColor", new Color(0.27f, 0.31f, 0.35f));
            m.SetColor("_HorizonColor", new Color(0.50f, 0.53f, 0.55f));
            m.SetColor("_BelowColor", new Color(0.12f, 0.16f, 0.17f));
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Droplet(StringBuilder sb)
        {
            Material m = Ensure(ArtDir + "/M_OutroSpray.mat", "Universal Render Pipeline/Particles/Unlit", sb);
            if (m == null) return null;
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetColor("_BaseColor", Color.white);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.SetOverrideTag("RenderType", "Transparent");
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Lit(string path, Color c, float metal, float smooth, StringBuilder sb)
        {
            Material m = Ensure(path, "Universal Render Pipeline/Lit", sb);
            if (m == null) return null;
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_Smoothness", smooth);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Ensure(string path, string shaderName, StringBuilder sb)
        {
            Shader sh = Shader.Find(shaderName);
            if (sh == null)
            {
                sb.AppendLine("MISSING shader " + shaderName);
                return null;
            }
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh) { name = Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(mat, path);
                sb.AppendLine("material created: " + path);
            }
            else if (mat.shader != sh)
                mat.shader = sh;
            return mat;
        }

        static OutroConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<OutroConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            cfg = ScriptableObject.CreateInstance<OutroConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        static T Load<T>(string path, string what, StringBuilder sb) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            sb.AppendLine($"{what}: {(a != null ? a.name : "MISSING " + path)}");
            return a;
        }

        static string EnsureSceneObject(OutroConfig cfg, AudioClip creak)
        {
            GameObject go = GameObject.Find(RootName);
            bool created = go == null;
            if (created)
                go = new GameObject(RootName);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var d = go.GetComponent<OutroDirector>();
            if (d == null)
                d = go.AddComponent<OutroDirector>();
            d.config = cfg;
            d.strapCreak = creak;
            EditorUtility.SetDirty(go);
            return $"scene object: {(created ? "created" : "updated")} {RootName}";
        }
    }
}
