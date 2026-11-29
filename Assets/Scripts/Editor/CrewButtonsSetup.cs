using TMPro;
using UnderPressure.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/Crew Buttons (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): a small olive steel plate
    /// with two brass-ringed push buttons on the aft door's lower panel, under the volume wheels: the red one opens the
    /// "invite a friend" list, the amber one the "join a game" list (CrewPanel, in the main menu's look). Built under
    /// scene root <c>Cabin_Settings</c> as <c>Crew_Buttons</c>; re-running replaces it. Saves the scene.
    /// </summary>
    public static class CrewButtonsSetup
    {
        const string Dir = "Assets/Models/CabinDecor/CrewButtons/";
        static readonly Vector3 PlateCentre = new Vector3(0.29f, 0.66f, 0f);   // z from the door surface
        const float DoorZFallback = -4.172f;

        [MenuItem("Under Pressure/Setup/Crew Buttons")]
        public static string Run()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Models/CabinDecor/CrewButtons"))
                AssetDatabase.CreateFolder("Assets/Models/CabinDecor", "CrewButtons");
            Material plate = Mat("M_CrewPlate", new Color(0.17f, 0.2f, 0.14f), 0.55f, 0.35f, Color.black);
            Material brass = Mat("M_CrewBrass", new Color(0.72f, 0.52f, 0.22f), 1f, 0.55f, Color.black);
            Material red = Mat("M_CrewCapRed", new Color(0.55f, 0.07f, 0.05f), 0.1f, 0.72f, new Color(0.55f, 0.05f, 0.03f));
            Material amber = Mat("M_CrewCapAmber", new Color(0.85f, 0.5f, 0.1f), 0.1f, 0.72f, new Color(0.6f, 0.32f, 0.04f));
            Material bolt = Mat("M_CrewBolt", new Color(0.35f, 0.33f, 0.28f), 0.8f, 0.4f, Color.black);
            var cfg = AssetDatabase.LoadAssetAtPath<MainMenuConfig>("Assets/Art/MainMenu/MainMenuConfig.asset");
            AudioClip click = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/PS1/Hull/hull_bolt_tick.wav");

            GameObject root = GameObject.Find("Cabin_Settings");
            if (root == null) root = new GameObject("Cabin_Settings");
            Transform old = root.transform.Find("Crew_Buttons");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            float z = DoorZ(new Vector2(PlateCentre.x, PlateCentre.y)) ?? DoorZFallback;
            var plateRoot = new GameObject("Crew_Buttons");
            plateRoot.transform.SetParent(root.transform, false);
            plateRoot.transform.SetPositionAndRotation(new Vector3(PlateCentre.x, PlateCentre.y, z), Quaternion.identity);   // +Z: out of the door

            Prim(PrimitiveType.Cube, "Plate", plateRoot.transform, new Vector3(0f, 0f, 0.006f), Vector3.zero, new Vector3(0.15f, 0.36f, 0.012f), plate);
            foreach (var c in new[] { new Vector2(-0.06f, 0.16f), new Vector2(0.06f, 0.16f), new Vector2(-0.06f, -0.16f), new Vector2(0.06f, -0.16f) })
                Prim(PrimitiveType.Sphere, "Bolt", plateRoot.transform, new Vector3(c.x, c.y, 0.0125f), Vector3.zero, new Vector3(0.011f, 0.011f, 0.006f), bolt);

            Button(plateRoot.transform, "Crew_Button_Invite", CrewPanel.Mode.Invite, 0.075f, "DAVET ET", red, brass, cfg, click);
            Button(plateRoot.transform, "Crew_Button_Join", CrewPanel.Mode.Join, -0.105f, "OYUNA KATIL", amber, brass, cfg, click);

            EditorSceneManager.MarkSceneDirty(plateRoot.scene);
            EditorSceneManager.SaveScene(plateRoot.scene);
            string msg = $"[CrewButtonsSetup] Crew_Buttons at {plateRoot.transform.position:F3} (door z {z:F3}), config {(cfg != null)}, click {(click != null)}";
            Debug.Log(msg);
            return msg;
        }

        static void Button(Transform parent, string name, CrewPanel.Mode mode, float y, string label, Material capMat, Material ringMat,
                           MainMenuConfig cfg, AudioClip click)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            Prim(PrimitiveType.Cylinder, "Bezel", go.transform, new Vector3(0f, 0f, 0.016f), new Vector3(90f, 0f, 0f), new Vector3(0.078f, 0.004f, 0.078f), ringMat);
            Transform cap = Prim(PrimitiveType.Cylinder, "Cap", go.transform, new Vector3(0f, 0f, 0.024f), new Vector3(90f, 0f, 0f), new Vector3(0.056f, 0.006f, 0.056f), capMat);

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 0.058f, 0.0125f);
            textGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);   // TMP faces -Z; the player looks at the door's front
            var t = textGo.AddComponent<TextMeshPro>();
            if (cfg != null && cfg.itemFont != null) t.font = cfg.itemFont;
            t.text = label;
            t.color = new Color(0.9f, 0.86f, 0.76f);
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.05f;
            t.fontSizeMax = 0.24f;
            t.characterSpacing = 4f;
            t.rectTransform.sizeDelta = new Vector2(0.13f, 0.026f);

            var b = go.AddComponent<CrewButton>();
            b.mode = mode;
            b.config = cfg;
            b.cap = cap;
            b.clickClip = click;
        }

        static Transform Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 euler, Vector3 scale, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(type);
            g.name = name;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localEulerAngles = euler;
            g.transform.localScale = scale;
            g.GetComponent<MeshRenderer>().sharedMaterial = m;
            return g.transform;
        }

        static Material Mat(string name, Color c, float metallic, float smooth, Color emission)
        {
            string path = Dir + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smooth);
            if (emission.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        // Surface depth of the aft door at a point (temporary mesh colliders, like the volume wheels' setup).
        static float? DoorZ(Vector2 xy)
        {
            var temp = new System.Collections.Generic.List<MeshCollider>();
            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (mf.sharedMesh == null || mf.GetComponent<Collider>() != null) continue;
                if ((mf.transform.position - new Vector3(0f, 1.1f, -4.2f)).sqrMagnitude > 4f) continue;
                if (mf.GetComponentInParent<CrewButton>() != null) continue;
                var mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                temp.Add(mc);
            }
            Physics.SyncTransforms();
            float? z = null;
            if (Physics.Raycast(new Vector3(xy.x, xy.y, -3.6f), Vector3.back, out RaycastHit h, 1.5f))
                z = h.point.z;
            foreach (MeshCollider mc in temp) Object.DestroyImmediate(mc);
            return z;
        }
    }
}
