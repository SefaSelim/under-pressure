using TMPro;
using UnderPressure.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/Crew Buttons (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): one push button on the aft
    /// door's lower panel, under the volume wheels, built from the torpedo fire button's own pieces (iron base, dark bezel,
    /// cap, paper plate) with a green cap and "EKİP" on the plate; it opens the crew terminal (invite / join tabs).
    /// Built under scene root <c>Cabin_Settings</c> as <c>Crew_Button</c>; re-running replaces it (and the old two-button
    /// plate <c>Crew_Buttons</c>). Saves the scene.
    /// </summary>
    public static class CrewButtonsSetup
    {
        const string Dir = "Assets/Models/CabinDecor/CrewButtons/";
        const string Source = "Torpedo_Fire_Button";
        static readonly Vector2 Spot = new Vector2(0.29f, 0.70f);   // on the door (x, y); z from the door surface
        const float DoorZFallback = -4.172f;

        [MenuItem("Under Pressure/Setup/Crew Buttons")]
        public static string Run()
        {
            GameObject src = GameObject.Find(Source);
            if (src == null) return "[CrewButtonsSetup] no " + Source + " in the scene";
            if (!AssetDatabase.IsValidFolder("Assets/Models/CabinDecor/CrewButtons"))
                AssetDatabase.CreateFolder("Assets/Models/CabinDecor", "CrewButtons");

            // the cap in another colour: a copy of the fire button's cap material, Soviet green
            Transform srcCapBody = src.transform.Find("Fire_Button_Cap/Fire_Button_Cap_Body");
            Material srcCap = srcCapBody != null ? srcCapBody.GetComponent<Renderer>().sharedMaterial : null;
            string capPath = Dir + "M_CrewCap.mat";
            var cap = AssetDatabase.LoadAssetAtPath<Material>(capPath);
            if (cap == null)
            {
                cap = srcCap != null ? new Material(srcCap) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(cap, capPath);
            }
            var green = new Color(0.16f, 0.46f, 0.17f);
            cap.SetColor("_BaseColor", green);
            if (cap.HasProperty("_Color")) cap.SetColor("_Color", green);
            cap.EnableKeyword("_EMISSION");
            cap.SetColor("_EmissionColor", new Color(0.05f, 0.22f, 0.05f));
            cap.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            EditorUtility.SetDirty(cap);
            // the two-button version's materials are no longer used
            foreach (string old in new[] { "M_CrewPlate", "M_CrewBrass", "M_CrewCapRed", "M_CrewCapAmber", "M_CrewBolt" })
                AssetDatabase.DeleteAsset(Dir + old + ".mat");

            GameObject root = GameObject.Find("Cabin_Settings");
            if (root == null) root = new GameObject("Cabin_Settings");
            foreach (string n in new[] { "Crew_Buttons", "Crew_Button" })
            {
                Transform old = root.transform.Find(n);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }

            float z = DoorZ(Spot) ?? DoorZFallback;
            var button = new GameObject("Crew_Button");
            button.transform.SetParent(root.transform, false);
            button.transform.SetPositionAndRotation(new Vector3(Spot.x, Spot.y, z), Quaternion.identity);   // forward = out of the door

            // copy the fire button's pieces (not its behaviour) into a model child, then turn the model so the cap points
            // out of the door and the plate hangs below the button
            var model = new GameObject("Model");
            model.transform.SetParent(button.transform, false);
            model.transform.localScale = src.transform.lossyScale;   // the fire button was enlarged through its parents
            foreach (Transform child in src.transform)
            {
                GameObject copy = Object.Instantiate(child.gameObject, model.transform, false);
                copy.name = child.name.Replace("Fire_Button", "Crew_Button");
                copy.transform.localPosition = child.localPosition;
                copy.transform.localRotation = child.localRotation;
                copy.transform.localScale = child.localScale;
            }
            Transform capT = model.transform.Find("Crew_Button_Cap");
            Transform baseT = model.transform.Find("Crew_Button_Base");
            Transform plateT = model.transform.Find("Crew_Button_Plate");
            foreach (Renderer r in capT.GetComponentsInChildren<Renderer>()) r.sharedMaterial = cap;
            Vector3 localOut = (Centre(capT) - Centre(baseT)).normalized;
            Vector3 localToPlate = Vector3.ProjectOnPlane(Centre(plateT) - Centre(baseT), localOut).normalized;
            // local (out, -toPlate) → world (+Z, +Y)
            model.transform.localRotation = Quaternion.LookRotation(Vector3.forward, Vector3.up) *
                                            Quaternion.Inverse(Quaternion.LookRotation(localOut, -localToPlate));
            TextMeshPro label = model.GetComponentInChildren<TextMeshPro>();
            if (label != null) label.text = "EKİP";
            // the name plate hangs clear below the ring (as on the torpedo module)
            plateT.position += Vector3.down * 0.03f + Vector3.forward * 0.004f;
            if (label != null) label.transform.position += Vector3.down * 0.03f + Vector3.forward * 0.004f;

            // a dark mounting plate with four screws, like the torpedo module's, then the button in front of it
            const float Thick = 0.012f;
            Material dark = null, iron = null;
            GameObject module = GameObject.Find("Torpedo_Joystick_Base");
            if (module != null)
                foreach (Material m in module.GetComponent<Renderer>().sharedMaterials)
                {
                    if (m == null) continue;
                    if (m.name == "UP_dark") dark = m;
                    if (m.name == "UP_iron") iron = m;
                }
            Bounds b = WorldBounds(model.transform);
            model.transform.position += new Vector3(0f, 0f, z + Thick - b.min.z + 0.001f);
            b = WorldBounds(model.transform);
            float pw = b.size.x + 0.05f, ph = b.size.y + 0.05f;
            Vector3 pc = new Vector3(b.center.x, b.center.y, z + Thick * 0.5f);
            Box(button.transform, "Crew_Button_Mount", pc, new Vector3(pw, ph, Thick), dark);
            foreach (var (sx, sy) in new[] { (-1f, 1f), (1f, 1f), (-1f, -1f), (1f, -1f) })
            {
                GameObject screw = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                screw.name = "Crew_Button_Screw";
                Object.DestroyImmediate(screw.GetComponent<Collider>());
                screw.transform.SetParent(button.transform, true);
                screw.transform.position = pc + new Vector3(sx * (pw * 0.5f - 0.014f), sy * (ph * 0.5f - 0.014f), Thick * 0.5f + 0.001f);
                screw.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                screw.transform.localScale = new Vector3(0.011f, 0.0015f, 0.011f);
                if (iron != null) screw.GetComponent<Renderer>().sharedMaterial = iron;
            }

            var crew = button.AddComponent<CrewButton>();
            crew.mode = CrewPanel.Mode.Invite;
            crew.label = "EKİP TERMİNALİ";
            crew.config = AssetDatabase.LoadAssetAtPath<MainMenuConfig>("Assets/Art/MainMenu/MainMenuConfig.asset");
            crew.cap = capT;
            crew.travel = 0.008f;
            crew.clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/PS1/Hull/hull_bolt_tick.wav");
            AssetDatabase.SaveAssets();

            EditorSceneManager.MarkSceneDirty(button.scene);
            EditorSceneManager.SaveScene(button.scene);
            Bounds fb = WorldBounds(model.transform);
            string msg = $"[CrewButtonsSetup] Crew_Button at {button.transform.position:F3}, bounds {fb.center:F3} size {fb.size:F3}, door z {z:F3}, " +
                         $"label {(label != null ? label.text : "none")}, config {(crew.config != null)}";
            Debug.Log(msg);
            return msg;
        }

        static void Box(Transform parent, string name, Vector3 worldCentre, Vector3 size, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(parent, true);
            g.transform.SetPositionAndRotation(worldCentre, Quaternion.identity);
            g.transform.localScale = size;
            if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        }

        static Vector3 Centre(Transform t)
        {
            Bounds b = WorldBounds(t);
            return t.parent != null ? t.parent.InverseTransformPoint(b.center) : b.center;
        }

        static Bounds WorldBounds(Transform t)
        {
            Renderer[] rs = t.GetComponentsInChildren<Renderer>();
            Bounds b = new Bounds(t.position, Vector3.zero);
            bool any = false;
            foreach (Renderer r in rs)
            {
                if (r is TMPro.TMP_SubMesh) continue;
                if (!any) { b = r.bounds; any = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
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
