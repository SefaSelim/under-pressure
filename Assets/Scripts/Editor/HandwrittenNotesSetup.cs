using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Rewrites the handwritten notes of the submarine in Caveat Brush, the chalk Morse chart's font (user decision
    /// 2026-11-28): the fuse door sticky note, the sonar crew note and the helm wire cabinet's instruction paper. The
    /// FBX text meshes are hidden and a TextMeshPro takes each one's place, as a sibling under the same parent so it
    /// moves with it (the fuse door swings). Idempotent: earlier copies are replaced. Run from the menu.
    /// </summary>
    public static class HandwrittenNotesSetup
    {
        const string FontPath = "Assets/Fonts/CaveatBrush/Caveat Brush SDF.asset";
        const string Prefix = "Hand_";
        // Dark graphite ink: unlit text, so it stays under the paper colour and does not glow in the dim cabin.
        public static readonly Color Ink = new Color(0.08f, 0.08f, 0.10f, 0.9f);

        struct Note
        {
            public string mesh, text, paper;
            public TextAlignmentOptions align;
            public float tilt;
            public Note(string mesh, string text, string paper, TextAlignmentOptions align, float tilt)
            {
                this.mesh = mesh; this.text = text; this.paper = paper; this.align = align; this.tilt = tilt;
            }
        }

        // Texts read from the Blender source (text bodies and the rendered meshes).
        static readonly Note[] Notes =
        {
            new Note("Fuse_Door_Note_Text",
                "Yeşil<pos=58%>= Z\nMavi<pos=58%>= S\nTuruncu<pos=58%>= A\nMor<pos=58%>= F",
                "Fuse_Door_Note", TextAlignmentOptions.Left, 0f),
            new Note("Sonar_Note_Hand", "DIAL -> FAN", "Sonar_Note_Paper", TextAlignmentOptions.Center, 0f),
            new Note("Wire_Note_Header", "POST 01 / RUDDER", "Wire_Note_Paper", TextAlignmentOptions.Center, -1f),
            new Note("Wire_Note_Red_Letter", "K", "Wire_Note_Paper", TextAlignmentOptions.Center, 0f),
            new Note("Wire_Note_Green_Letter", "Y", "Wire_Note_Paper", TextAlignmentOptions.Center, 0f),
            new Note("Wire_Note_Blue_Letter", "M", "Wire_Note_Paper", TextAlignmentOptions.Center, 0f),
            new Note("Wire_Note_Yellow_Letter", "S", "Wire_Note_Paper", TextAlignmentOptions.Center, 0f),
        };

        [MenuItem("Under Pressure/Setup/Handwritten Notes (Caveat Brush)")]
        public static string Run()
        {
            var sb = new StringBuilder();
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
            {
                sb.AppendLine("FAIL no font asset " + FontPath + " (run Under Pressure/Setup/Radio Sonar Station first)");
                Debug.LogError("[HandwrittenNotes]\n" + sb);
                return sb.ToString();
            }

            int made = 0;
            foreach (Note n in Notes)
            {
                Transform src = FindInScene(n.mesh);
                if (src == null)
                {
                    sb.AppendLine("FAIL " + n.mesh + " not in the open scene");
                    continue;
                }
                sb.AppendLine(Place(n, src, font));
                made++;
            }

            EditorUtility.SetDirty(font);
            foreach (Texture2D tex in font.atlasTextures)
                if (tex != null) EditorUtility.SetDirty(tex);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine($"{made}/{Notes.Length} notes in Caveat Brush; scene saved");
            Debug.Log("[HandwrittenNotes]\n" + sb);
            return sb.ToString();
        }

        static string Place(Note n, Transform src, TMP_FontAsset font)
        {
            Transform parent = src.parent;
            string holderName = Prefix + n.mesh;
            Transform old = parent.Find(holderName);
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            // The glyphs lie in the mesh's local XY plane; use the mesh's own bounds (Renderer.bounds is empty once
            // the mesh is hidden on a re-run).
            Bounds b = src.GetComponent<MeshFilter>().sharedMesh.bounds;
            Vector3 centre = src.TransformPoint(b.center);
            Vector3 size = Vector3.Scale(b.size, Abs(src.lossyScale));
            Vector3 normal = src.TransformDirection(Vector3.forward).normalized;

            // TextMeshPro is read looking along its +Z, so its +Z must point into the paper.
            Transform paper = parent.Find(n.paper) ?? FindInScene(n.paper);
            Vector3 toPaper = paper != null ? paper.position - centre : -normal;
            Vector3 forward = Vector3.Dot(normal, toPaper) >= 0f ? normal : -normal;
            Vector3 up = src.TransformDirection(Vector3.up).normalized;
            Quaternion rot = Quaternion.LookRotation(forward, up) * Quaternion.Euler(0f, 0f, n.tilt);

            var holder = new GameObject(holderName);
            holder.transform.SetParent(parent, false);
            holder.transform.SetPositionAndRotation(centre - forward * 0.0006f, rot);
            // Plain holder carries the pose; the TextMeshPro sits at local zero (see RadioSonarSetup.MakeWorldText).
            var go = new GameObject(holderName + "_Text");
            go.transform.SetParent(holder.transform, false);
            var t = go.AddComponent<TextMeshPro>();
            t.rectTransform.anchoredPosition = Vector2.zero;
            t.rectTransform.localPosition = Vector3.zero;
            t.rectTransform.localRotation = Quaternion.identity;
            t.font = font;
            t.text = n.text;
            t.color = Ink;
            t.alignment = n.align;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.fontStyle = FontStyles.Normal;
            t.lineSpacing = -4f;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.005f;
            t.fontSizeMax = 2f;
            // A little room around the old text: handwriting is wider than the print it replaces.
            float w = Mathf.Max(size.x, size.y) * 1.15f;
            float h = Mathf.Min(size.x, size.y) * 1.25f;
            if (n.mesh == "Fuse_Door_Note_Text") { w = size.x * 1.1f; h = size.y * 1.1f; }
            t.rectTransform.sizeDelta = new Vector2(w, h);
            t.ForceMeshUpdate(true, true);

            src.gameObject.SetActive(false);
            return $"{n.mesh}: hidden, \"{n.text.Replace("\n", " | ")}\" at {centre:F3}, box {w:F3}×{h:F3}, size {t.fontSize:F4}";
        }

        static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        static Transform FindInScene(string name)
        {
            foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name)
                        return t;
            return null;
        }
    }
}
