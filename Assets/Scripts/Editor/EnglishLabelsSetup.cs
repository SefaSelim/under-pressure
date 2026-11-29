using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/English Labels (user, 2026-11-29: the boat is American, so its own panels read English; the two
    /// Soviet radios on the desk keep their Russian). The Russian (transliterated) letters modelled into the helm and
    /// torpedo meshes are hidden and an English TextMeshPro label is laid in the same place, plane and colour; scene texts
    /// are rewritten. Labels live under scene root <c>English_Labels</c>; re-running rebuilds them. Saves the scene.
    /// </summary>
    public static class EnglishLabelsSetup
    {
        const string RootName = "English_Labels";

        // (label mesh, English text, how much wider than the old word the new one may grow)
        static readonly (string mesh, string text, float widen)[] Meshes =
        {
            ("Torpedo_Joystick_Legend_Text", "TORPEDO", 1.0f),
            ("Torpedo_Screen_Plate_Text", "DISPLAY T-1", 1.2f),
            ("Lever_SKOR_Name_Text", "SPEED · HIZ", 1.15f),
            ("Lever_DIFF_Name_Text", "TRIM · DERİNLİK", 1.05f),
            ("Helm_Rudder_Scale_Legend (1)", "SPEED", 1.5f),    // the far-left dial shows speed (HelmGauges)
            ("Helm_Rudder_Scale_Legend", "RUDDER", 1.7f),
            ("Helm_Heading_Scale_Legend", "HEADING", 1.4f),
            ("Helm_Depth_Scale_Legend", "DEPTH", 1.2f),
            ("Helm_Reset_Legend", "RUDDER / RESET", 1.0f),
            ("Helm_Bureau_Lettering", "POST 01   /   SSN-417", 1.0f),
            ("Wire_Cabinet_Junction_Print", "RUDDER  27 V", 1.15f),
        };

        static readonly (string obj, string text)[] Texts =
        {
            ("Fire_Button_Label", "FIRE"),
            ("Hand_Wire_Note_Header_Text", "POST 01 / RUDDER"),
        };

        [MenuItem("Under Pressure/Setup/English Labels")]
        public static string Run()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/PTMono/PT Mono SDF.asset");
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            var root = new GameObject(RootName);
            var log = new List<string>();

            foreach (var (meshName, text, widen) in Meshes)
            {
                MeshRenderer r = Find<MeshRenderer>(meshName);
                if (r == null) { log.Add(meshName + ": not found"); continue; }
                Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
                Transform t = r.transform;

                // the label's plane: its thinnest local axis (text meshes can be double-sided, so the normals do not tell);
                // the readable side is the one facing the cabin (the helm stands at smaller Z than the console)
                Bounds lb0 = mesh.bounds;
                Vector3 thin = lb0.size.x <= lb0.size.y && lb0.size.x <= lb0.size.z ? Vector3.right
                             : lb0.size.y <= lb0.size.z ? Vector3.up : Vector3.forward;
                Vector3 n = t.TransformDirection(thin).normalized;
                Vector3 toViewer = new Vector3(0f, 1.5f, 2.5f) - t.TransformPoint(lb0.center);
                if (Vector3.Dot(n, toViewer) < 0f) n = -n;
                // "up" on the label: world up flattened into its plane; a label lying flat reads away from the helm (+Z)
                Vector3 up = Vector3.ProjectOnPlane(Vector3.up, n);
                if (up.sqrMagnitude < 0.09f) up = Vector3.ProjectOnPlane(Vector3.forward, n);
                up.Normalize();
                Vector3 right = Vector3.Cross(up, n).normalized;   // reading direction as seen from the front

                // extent of the old letters along the reading direction and up
                Bounds lb = mesh.bounds;
                float w = 0f, h = 0f;
                Vector3 centre = t.TransformPoint(lb.center);
                foreach (Vector3 c in Corners(lb))
                {
                    Vector3 d = t.TransformPoint(c) - centre;
                    w = Mathf.Max(w, Mathf.Abs(Vector3.Dot(d, right)) * 2f);
                    h = Mathf.Max(h, Mathf.Abs(Vector3.Dot(d, up)) * 2f);
                }

                var go = new GameObject("EN_" + meshName);
                go.transform.SetParent(root.transform, false);
                go.transform.SetPositionAndRotation(centre + n * 0.0004f, Quaternion.LookRotation(-n, up));
                var tmp = go.AddComponent<TextMeshPro>();
                if (font != null) tmp.font = font;
                tmp.text = text;
                Color col = r.sharedMaterial.HasProperty("_BaseColor") ? r.sharedMaterial.GetColor("_BaseColor") : r.sharedMaterial.color;
                tmp.color = r.sharedMaterial.name.Contains("ink")
                    ? new Color(0.09f, 0.08f, 0.07f, 1f)   // printed ink on the cream plates and dials
                    : new Color(col.r * 0.92f, col.g * 0.92f, col.b * 0.92f, 1f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 0.005f;
                tmp.fontSizeMax = 2f;
                tmp.characterSpacing = 2f;
                tmp.rectTransform.sizeDelta = new Vector2(w * widen, h * 1.05f);
                if (meshName.Contains("_Scale_Legend"))
                {
                    // the four dial legends share one size (auto-size made DEPTH half as big as the others)
                    tmp.enableAutoSizing = false;
                    tmp.fontSize = 0.1f;
                    tmp.rectTransform.sizeDelta = new Vector2(0.05f, h * 1.05f);
                }
                tmp.ForceMeshUpdate();
                r.enabled = false;   // the Russian letters stay in the model, hidden
                log.Add($"{meshName} → \"{text}\" ({w * 100f:F1}×{h * 100f:F1} cm)");
            }

            foreach (var (objName, text) in Texts)
            {
                TMP_Text t = Find<TMP_Text>(objName);
                if (t == null) { log.Add(objName + ": not found"); continue; }
                Undo.RecordObject(t, "English label");
                t.text = text;
                EditorUtility.SetDirty(t);
                log.Add($"{objName} → \"{text}\"");
            }

            EditorSceneManager.MarkSceneDirty(root.scene);
            EditorSceneManager.SaveScene(root.scene);
            string msg = "[EnglishLabelsSetup]\n" + string.Join("\n", log);
            Debug.Log(msg);
            return msg;
        }

        static T Find<T>(string name) where T : Component
        {
            foreach (T c in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (c.name == name) return c;
            return null;
        }

        static IEnumerable<Vector3> Corners(Bounds b)
        {
            for (int i = 0; i < 8; i++)
                yield return b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
        }
    }
}
