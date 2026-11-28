using System.IO;
using System.Text;
using Mirror;
using TMPro;
using UnderPressure.Radio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable scene setup for the radio and sonar module (MAIN_GDD › Radyo ve sonar): config asset, the networked
    /// station object, the player's interactor, the right dial relabelled 0–200 and the chalk Morse chart on the port
    /// wall (Lining_Bay_05 and _06). Every step is idempotent; run from the menu or the Unity CLI.
    /// </summary>
    public static class RadioSonarSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/RadioSonarConfig.asset";
        const string ChalkTexPath = "Assets/Textures/Radio/Chalk_Noise.png";
        const string ChalkMatPath = "Assets/Textures/Radio/Chalk_CaveatBrush.mat";
        // Period fonts (OFL, Google Fonts; user decision 2026-11-28: the modern font did not fit a Soviet cold-war cabin).
        const string ScreenTtf = "Assets/Fonts/VT323/VT323-Regular.ttf";
        const string ScreenFontPath = "Assets/Fonts/VT323/VT323 SDF.asset";
        const string LabelTtf = "Assets/Fonts/PTMono/PTM55FT.ttf";
        const string LabelFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        // Chalk handwriting (user choice 2026-11-28): Caveat Brush, OFL, Google Fonts.
        const string ChalkTtf = "Assets/Fonts/CaveatBrush/CaveatBrush-Regular.ttf";
        const string ChalkFontPath = "Assets/Fonts/CaveatBrush/Caveat Brush SDF.asset";
        const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";
        const string StationName = "RadioSonarStation";
        const string DialRootName = "Radio_Dial_Right_Labels";
        const string ChalkRootName = "Morse_Chalk_Chart";

        // Port wall inner face and the free areas of the two bays (measured 2026-11-28 from the panel renderers:
        // Port_Lower_Web_05/06 centre x −2.086, 0.056 thick; desk ends at z 2.58).
        const float WallX = -2.058f;

        [MenuItem("Under Pressure/Setup/Radio Sonar Station")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            RadioSonarConfig cfg = EnsureConfig(sb);
            screenFont = EnsureFontAsset(ScreenTtf, ScreenFontPath, sb);
            labelFont = EnsureFontAsset(LabelTtf, LabelFontPath, sb);
            chalkFont = EnsureFontAsset(ChalkTtf, ChalkFontPath, sb);
            sb.AppendLine(EnsureStation(cfg));
            sb.AppendLine(EnsurePlayerInteractor());
            sb.AppendLine(RelabelRightDial());
            sb.AppendLine(BuildChalkChart());
            // Glyphs were added to the dynamic atlases while building the texts; save them with the font assets.
            foreach (TMP_FontAsset fa in new[] { screenFont, labelFont, chalkFont })
            {
                if (fa == null) continue;
                EditorUtility.SetDirty(fa);
                foreach (Texture2D tex in fa.atlasTextures)
                    if (tex != null) EditorUtility.SetDirty(tex);
                if (fa.material != null) EditorUtility.SetDirty(fa.material);
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine("scene saved");
            Debug.Log("[RadioSetup]\n" + sb);
            return sb.ToString();
        }

        static TMP_FontAsset screenFont, labelFont;
        static TMP_FontAsset LabelFont => labelFont != null ? labelFont : TMP_Settings.defaultFontAsset;
        static TMP_FontAsset chalkFont;
        static TMP_FontAsset ChalkFont => chalkFont != null ? chalkFont : LabelFont;

        /// <summary>Dynamic SDF font asset next to the .ttf (glyphs are added on demand, so Turkish letters work).</summary>
        static TMP_FontAsset EnsureFontAsset(string ttfPath, string assetPath, StringBuilder sb)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null)
            {
                sb.AppendLine("font: exists " + assetPath);
                return existing;
            }
            var ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (ttf == null)
            {
                sb.AppendLine("font: FAIL no " + ttfPath + " (falls back to the TMP default)");
                return TMP_Settings.defaultFontAsset;
            }
            TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(fa, assetPath);
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            fa.atlasTextures[0].name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            // Use the TMP default as fallback for symbols the period font lacks (■ □ ● • —).
            fa.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            sb.AppendLine("font: created " + assetPath);
            return fa;
        }

        static RadioSonarConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<RadioSonarConfig>(ConfigPath);
            if (cfg != null)
            {
                sb.AppendLine("config: exists");
                return cfg;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            cfg = ScriptableObject.CreateInstance<RadioSonarConfig>();
            AssetDatabase.CreateAsset(cfg, ConfigPath);
            AssetDatabase.SaveAssets();
            sb.AppendLine("config: created " + ConfigPath);
            return cfg;
        }

        static string EnsureStation(RadioSonarConfig cfg)
        {
            RadioStationParts parts = RadioStationParts.Find();
            if (parts.Root == null)
                return "station: FAIL no " + RadioStationParts.StationRootName + " in the open scene";
            GameObject go = GameObject.Find(StationName);
            bool created = go == null;
            if (created)
                go = new GameObject(StationName);
            // Sit at the radio so its 3D sound comes from there.
            Transform anchor = parts.ScreenRadio != null ? parts.ScreenRadio : parts.Root;
            go.transform.SetPositionAndRotation(anchor.position, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var station = Ensure<RadioSonarStation>(go);
            station.config = cfg;
            var src = Ensure<AudioSource>(go);
            src.playOnAwake = false;
            if (go.GetComponent<RadioAudio>() == null) go.AddComponent<RadioAudio>();
            var presenter = Ensure<RadioSonarPresenter>(go);
            presenter.font = screenFont != null ? screenFont : TMP_Settings.defaultFontAsset;
            EditorUtility.SetDirty(go);
            return $"station: {(created ? "created" : "updated")} at {go.transform.position:F3}; parts missing: {parts.MissingReport()}";
        }

        static string EnsurePlayerInteractor()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                if (root.GetComponent<StationInteractor>() != null)
                    return "player: StationInteractor already on Player.prefab";
                root.AddComponent<StationInteractor>();
                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
                return "player: added StationInteractor to Player.prefab";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ------------------------------------------------------------ right dial 0–200

        static readonly string[] OldNumbers = { "100", "120", "140", "160", "180", "200" };
        static readonly string[] NewNumbers = { "0", "40", "80", "120", "160", "200" };

        static string RelabelRightDial()
        {
            RadioStationParts parts = RadioStationParts.Find();
            if (parts.Root == null || parts.ScreenRadio == null)
                return "dial: FAIL station not found";
            Vector3 viewer = parts.ScreenRadio.TransformDirection(Vector3.down); // screen normal, toward the player
            GameObject dialRoot = GameObject.Find(DialRootName) ?? new GameObject(DialRootName);
            for (int i = dialRoot.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(dialRoot.transform.GetChild(i).gameObject);

            int made = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < OldNumbers.Length; i++)
            {
                Transform old = FindDeep(parts.Root, "Radio_Knob_Right_Number_" + OldNumbers[i]);
                if (old == null)
                {
                    sb.Append(" missing " + OldNumbers[i]);
                    continue;
                }
                var r = old.GetComponent<Renderer>();
                // Renderer.bounds is empty once the old mesh is hidden (a re-run), so use the mesh's own bounds.
                Vector3 centre = old.TransformPoint(old.GetComponent<MeshFilter>().sharedMesh.bounds.center);
                Color paper = r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseColor")
                    ? r.sharedMaterial.GetColor("_BaseColor") : new Color(0.85f, 0.82f, 0.72f);
                float capHeight = old.GetComponent<MeshFilter>().sharedMesh.bounds.size.y * old.lossyScale.y;

                GameObject go = MakeDialText(dialRoot.transform, "Dial_Right_" + NewNumbers[i], NewNumbers[i], paper, capHeight);
                go.transform.SetPositionAndRotation(centre + viewer * 0.0006f, Quaternion.LookRotation(-viewer, Vector3.up));
                old.gameObject.SetActive(false);
                made++;
            }
            // The caption under the knob said "100 – 200".
            Transform caption = FindDeep(parts.Root, "Radio_Knob_Right_Label");
            if (caption != null)
            {
                var cr = caption.GetComponent<Renderer>();
                Color paper = cr.sharedMaterial != null && cr.sharedMaterial.HasProperty("_BaseColor")
                    ? cr.sharedMaterial.GetColor("_BaseColor") : new Color(0.85f, 0.82f, 0.72f);
                float capH = caption.GetComponent<MeshFilter>().sharedMesh.bounds.size.y * caption.lossyScale.y;
                GameObject go = MakeDialText(dialRoot.transform, "Dial_Right_Caption", "0 – 200", paper, capH);
                go.transform.SetPositionAndRotation(caption.TransformPoint(caption.GetComponent<MeshFilter>().sharedMesh.bounds.center) + viewer * 0.0006f, Quaternion.LookRotation(-viewer, Vector3.up));
                caption.gameObject.SetActive(false);
            }
            return $"dial: {made}/6 labels 0–200 placed, caption 0 – 200, old 100–200 meshes hidden{sb}";
        }

        /// <summary>
        /// A plain holder that carries the position, with the TextMeshPro on a child at local zero. A RectTransform
        /// under a non-UI parent saves only its anchored position (0, 0) for x and y, so text placed directly on it came
        /// back at the origin after the scene reloaded (2026-11-28: chalk chart and dial labels fell to x 0, y 0).
        /// </summary>
        static TextMeshPro MakeWorldText(Transform parent, string name)
        {
            var holder = new GameObject(name);
            holder.transform.SetParent(parent, false);
            var go = new GameObject(name + "_Text");
            go.transform.SetParent(holder.transform, false);
            var t = go.AddComponent<TextMeshPro>();
            t.rectTransform.anchoredPosition = Vector2.zero;
            t.rectTransform.localPosition = Vector3.zero;
            t.rectTransform.localRotation = Quaternion.identity;
            return t;
        }

        static GameObject MakeDialText(Transform parent, string name, string text, Color paper, float capHeight)
        {
            TextMeshPro t = MakeWorldText(parent, name);
            GameObject go = t.transform.parent.gameObject;
            t.font = LabelFont;
            t.text = text;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            // Unlit SDF text next to lit paint: slightly under the paper colour so it does not glow.
            t.color = paper * 0.9f;
            t.rectTransform.sizeDelta = new Vector2(0.2f, 0.05f);
            t.fontSize = 0.2f;
            for (int pass = 0; pass < 3; pass++)
            {
                t.ForceMeshUpdate(true, true);
                float h = t.textBounds.size.y;
                if (h > 1e-6f)
                    t.fontSize *= capHeight / h;
            }
            return go;
        }

        // ------------------------------------------------------------ chalk Morse chart

        static readonly string[] Morse =
        {
            ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--",
            "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
        };

        static string BuildChalkChart()
        {
            // Also safe when called on its own (outside RunAll): the chalk font asset must be loaded, or the text falls back
            // to LiberationSans while keeping the chalk material, and the glyphs come out scrambled.
            if (chalkFont == null) chalkFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ChalkFontPath);
            Material chalk = EnsureChalkMaterial();
            GameObject root = GameObject.Find(ChalkRootName) ?? new GameObject(ChalkRootName);
            for (int i = root.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

            // Letters grouped by how many signs they have (user decision 2026-11-28: easier to find), each group one
            // chalk block, the blocks side by side under one transform (Morse_Groups); the user lines them up by hand.
            var holder = new GameObject("Morse_Groups");
            holder.transform.SetParent(root.transform, false);
            holder.transform.SetPositionAndRotation(GroupsOrigin, Quaternion.LookRotation(Vector3.left, Vector3.up));
            holder.transform.localScale = Vector3.one * GroupsScale;
            float[] tilt = { -1.2f, 0.8f, -0.6f, 1.0f };
            for (int n = 1; n <= 4; n++)
            {
                var block = new StringBuilder();
                for (int c = 0; c < 26; c++)
                    if (Morse[c].Length == n)
                        block.Append(Line(c)).Append('\n');
                MakeChalkGroup(holder.transform, "Chalk_Group_" + n, (n - 1) * GroupSpacing,
                    block.ToString().TrimEnd('\n'), chalk, tilt[n - 1]);
            }
            return "chalk: Morse chart in 4 groups by sign count (1: E T, 2: A I M N, 3, 4) side by side under Morse_Groups";
        }

        // Where the grouped chart starts (the first block's centre, on the port wall) and how far apart the blocks are.
        static readonly Vector3 GroupsOrigin = new Vector3(WallX + 0.004f, 0.999f, 2.887f);
        const float GroupsScale = 0.724f;
        const float GroupSpacing = 0.45f;     // local units (x GroupsScale = metres along the wall toward the bow)
        const float GroupFontSize = 0.7f;     // the size the old two-panel chart auto-sized to

        static void MakeChalkGroup(Transform parent, string name, float x, string text, Material mat, float tiltDeg)
        {
            TextMeshPro t = MakeWorldText(parent, name);
            GameObject go = t.transform.parent.gameObject;
            t.font = ChalkFont;
            t.fontSharedMaterial = mat;
            t.text = text;
            t.alignment = TextAlignmentOptions.TopLeft;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.lineSpacing = -6f;
            t.fontStyle = FontStyles.Normal;
            t.color = new Color(0.93f, 0.93f, 0.88f, 0.95f);
            t.enableAutoSizing = false;
            t.fontSize = GroupFontSize;
            t.rectTransform.sizeDelta = new Vector2(0.34f, 1.12f);
            go.transform.localPosition = new Vector3(x, 0f, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, tiltDeg);
        }

        static string Line(int i)
        {
            var s = new StringBuilder();
            s.Append((char)('A' + i)).Append("   ");
            foreach (char m in Morse[i])
                s.Append(m == '.' ? "• " : "— ");
            return s.ToString().TrimEnd();
        }

        static Material EnsureChalkMaterial()
        {
            Texture2D noise = EnsureChalkTexture();
            var mat = AssetDatabase.LoadAssetAtPath<Material>(ChalkMatPath);
            if (mat == null)
            {
                mat = new Material(ChalkFont.material);
                AssetDatabase.CreateAsset(mat, ChalkMatPath);
            }
            mat.SetTexture("_FaceTex", noise);
            mat.SetTextureScale("_FaceTex", new Vector2(6f, 6f));
            if (mat.HasProperty("_OutlineSoftness")) mat.SetFloat("_OutlineSoftness", 0.18f);
            if (mat.HasProperty("_FaceDilate")) mat.SetFloat("_FaceDilate", 0.18f);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            return mat;
        }

        static Texture2D EnsureChalkTexture()
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ChalkTexPath);
            if (tex != null)
                return tex;
            Directory.CreateDirectory(Path.GetDirectoryName(ChalkTexPath));
            const int n = 256;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var rng = new System.Random(1985);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                // Chalk: mostly covered, grain holes, and faint horizontal drag streaks.
                float grain = (float)rng.NextDouble();
                float streak = Mathf.PerlinNoise(x * 0.02f, y * 0.35f);
                float blotch = Mathf.PerlinNoise(x * 0.06f + 13f, y * 0.06f + 7f);
                float a = Mathf.Clamp01(0.55f + 0.5f * streak + 0.25f * blotch - (grain > 0.82f ? 0.7f : 0f));
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            t.Apply();
            File.WriteAllBytes(ChalkTexPath, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(ChalkTexPath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(ChalkTexPath);
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(ChalkTexPath);
        }

        // GetComponent returns a fake null in the Editor, so '??' cannot be used.
        static T Ensure<T>(GameObject go) where T : Component
        {
            T c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        static Transform FindDeep(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name)
                    return t;
            return null;
        }
    }
}
