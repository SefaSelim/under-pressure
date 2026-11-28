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
    /// Repeatable setup for the opening intro (MAIN_GDD › Açılış introsu): emblem texture import (the height map
    /// becomes a normal map), the medal's two materials, the config asset with its links, and the scene object
    /// <c>Intro</c> with <see cref="IntroDirector"/>. Idempotent; run from the menu or the Unity CLI. Saves the scene.
    /// The emblem pictures come from <c>Tools/Intro/make_emblem.py</c>.
    /// </summary>
    public static class IntroSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/IntroConfig.asset";
        const string ArtDir = "Assets/Art/Intro";
        const string AlbedoPath = ArtDir + "/Emblem_Albedo.png";
        const string HeightPath = ArtDir + "/Emblem_Height.png";
        const string FrontPath = ArtDir + "/M_IntroMedalFront.mat";
        const string BackPath = ArtDir + "/M_IntroMedalBack.mat";
        const string ScreenFontPath = "Assets/Fonts/VT323/VT323 SDF.asset";
        const string TitleFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        const string AgentModelPath = "Assets/Characters/Submariner/Character_01.fbx";   // the current player character (2026-11-28)
        const string AgentControllerPath = "Assets/Characters/Submariner/Sailor.controller";
        const string RootName = "Intro";
        const string SubtitleFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        const string VoiceFolder = "Assets/Audio/Intro/Voice/";

        // Voice-over (Assets/Audio/Intro/Voice/VOICE_LINES.md): id, shot, seconds into the shot, Turkish subtitle.
        // Shot lengths below give every shot room for its lines as recorded (2026-11-28, ~4 s per line).
        static readonly (string id, int shot, float offset, string subtitle)[] VoiceTable =
        {
            ("VO_01", 0, 0.5f, "Yoldaşlar. Amerikalılar buna\n«Project Silent» diyor."),
            ("VO_02", 0, 7.2f, "Teknelerimizi duyuyor.\nBiz onu duyamıyoruz."),
            ("VO_03", 1, 0.6f, "Sesinden teknenin sınıfını tanır.\nBazen teknenin kendisini bile."),
            ("VO_04", 1, 5.9f, "Onu aldınız.\nAma Norfolk'ta fark edildiniz."),
            ("VO_05", 2, 0.5f, "Şimdi donanmaları sizi arıyor.\nMuhripler denize açıldı bile."),
            ("VO_06", 2, 5.2f, "Rotanız Severomorsk. Eve."),
            ("VO_07", 3, 0.6f, "Derinde kalın. Sessiz gidin.\nHer ses, ardınızda bir iz."),
            ("VO_08", 4, 0.4f, "Cihaz huysuz:\nenerji, soğutma, güvenlik."),
            ("VO_09", 4, 5.5f, "Tekne arıza verecek.\nBirlikte kalın."),
            ("VO_10", 5, 0.8f, "Şimdiden arkanızdalar. Dinleyin."),
            ("VO_11", 6, 0.4f, "İyi şanslar, yoldaşlar.\nVatan bekliyor."),
        };
        static readonly float[] VoicedShotSeconds = { 11.8f, 10.5f, 9.8f, 8.8f, 10f, 6.5f, 5f };

        /// <summary>Links the recorded lines, their subtitles and the subtitle font, and fits the shot lengths to them.</summary>
        public static string ApplyVoice(IntroConfig cfg)
        {
            var sb = new StringBuilder();
            cfg.subtitleFont = Load<TMP_FontAsset>(SubtitleFontPath, "subtitle font", sb);
            var lines = new System.Collections.Generic.List<IntroConfig.VoiceLine>();
            foreach (var v in VoiceTable)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(VoiceFolder + v.id + ".wav");
                if (clip == null) sb.AppendLine("voice: MISSING " + v.id + ".wav");
                lines.Add(new IntroConfig.VoiceLine { id = v.id, clip = clip, shot = v.shot, offset = v.offset, subtitle = v.subtitle.Replace("\\n", "\n") });
            }
            cfg.voiceLines = lines.ToArray();
            cfg.medalSeconds = VoicedShotSeconds[0]; cfg.dossierSeconds = VoicedShotSeconds[1]; cfg.mapSeconds = VoicedShotSeconds[2];
            cfg.diveSeconds = VoicedShotSeconds[3]; cfg.cabinSeconds = VoicedShotSeconds[4]; cfg.sonarSeconds = VoicedShotSeconds[5];
            cfg.titleSeconds = VoicedShotSeconds[6];
            EditorUtility.SetDirty(cfg);
            sb.AppendLine("voice: " + lines.Count + " lines");
            return sb.ToString();
        }

        [MenuItem("Under Pressure/Setup/Intro")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            ImportTextures(sb);
            Material front = EnsureFront(sb);
            Material back = EnsureBack(sb);
            IntroConfig cfg = EnsureConfig(sb);
            cfg.medalModel = Load<GameObject>(ArtDir + "/Medal/ProjectSilent_Medal.fbx", "two-sided medal", sb);
            cfg.atlanticChart = Load<Texture2D>(ArtDir + "/Chart/NorthAtlanticChart.png", "Atlantic chart", sb);
            cfg.medalFront = front;
            cfg.medalBack = back;
            cfg.screenFont = Load<TMP_FontAsset>(ScreenFontPath, "screen font", sb);
            cfg.titleFont = Load<TMP_FontAsset>(TitleFontPath, "title font", sb);
            cfg.agentModel = Load<GameObject>(AgentModelPath, "agent model", sb);
            cfg.agentController = Load<RuntimeAnimatorController>(AgentControllerPath, "agent controller", sb);
            // Existing configs carry the recorded subtitles and their edited timings.
            if (cfg.voiceLines == null || cfg.voiceLines.Length == 0)
                sb.Append(ApplyVoice(cfg));
            EditorUtility.SetDirty(cfg);
            sb.AppendLine(EnsureSceneObject(cfg));
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[IntroSetup]\n" + sb);
            return sb.ToString();
        }

        static void ImportTextures(StringBuilder sb)
        {
            if (AssetImporter.GetAtPath(AlbedoPath) is TextureImporter a)
            {
                a.textureType = TextureImporterType.Default;
                a.sRGBTexture = true;
                a.mipmapEnabled = true;
                a.maxTextureSize = 1024;
                a.anisoLevel = 4;
                a.wrapMode = TextureWrapMode.Clamp;
                a.SaveAndReimport();
                sb.AppendLine("albedo: imported");
            }
            else
                sb.AppendLine("albedo: MISSING " + AlbedoPath + " (run Tools/Intro/make_emblem.py)");

            if (AssetImporter.GetAtPath(HeightPath) is TextureImporter h)
            {
                h.textureType = TextureImporterType.NormalMap;
                h.convertToNormalmap = true;
                h.heightmapScale = 0.06f;
                h.normalmapFilter = TextureImporterNormalFilter.Sobel;
                h.mipmapEnabled = true;
                h.maxTextureSize = 1024;
                h.wrapMode = TextureWrapMode.Clamp;
                h.SaveAndReimport();
                sb.AppendLine("height: imported as normal map");
            }
            else
                sb.AppendLine("height: MISSING " + HeightPath);
        }

        static Material EnsureMaterial(string path, string name, StringBuilder sb, out bool created)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            created = mat == null;
            if (created)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(sh) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }

        static Material EnsureFront(StringBuilder sb)
        {
            Material m = EnsureMaterial(FrontPath, "M_IntroMedalFront", sb, out bool created);
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath));
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Metallic", 0.8f);
            m.SetFloat("_Smoothness", 0.62f);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(HeightPath);
            m.SetTexture("_BumpMap", normal);
            m.SetFloat("_BumpScale", 1f);
            if (normal != null) m.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(m);
            sb.AppendLine($"front material: {(created ? "created" : "updated")}");
            return m;
        }

        static Material EnsureBack(StringBuilder sb)
        {
            Material m = EnsureMaterial(BackPath, "M_IntroMedalBack", sb, out bool created);
            m.SetColor("_BaseColor", new Color(0.62f, 0.63f, 0.64f));
            m.SetFloat("_Metallic", 0.85f);
            m.SetFloat("_Smoothness", 0.5f);
            EditorUtility.SetDirty(m);
            sb.AppendLine($"back material: {(created ? "created" : "updated")}");
            return m;
        }

        static IntroConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<IntroConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<IntroConfig>();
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

        static string EnsureSceneObject(IntroConfig cfg)
        {
            GameObject go = GameObject.Find(RootName);
            bool created = go == null;
            if (created)
                go = new GameObject(RootName);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var d = go.GetComponent<IntroDirector>();
            if (d == null)
                d = go.AddComponent<IntroDirector>();
            d.config = cfg;
            EditorUtility.SetDirty(go);
            return $"scene object: {(created ? "created" : "updated")} {RootName}";
        }
    }
}
