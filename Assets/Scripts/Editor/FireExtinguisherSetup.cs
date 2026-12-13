using System.Collections.Generic;
using System.IO;
using System.Text;
using Mirror;
using UnderPressure.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable setup of the fire extinguishers (MAIN_GDD › Yangın söndürme) in SubmarineV2_Test: takes the bottle out
    /// of the station's merged mesh so it can be carried, makes the foam materials and the config, and puts the one
    /// networked object into the scene. Checks every station in the scene and prints PASS or FAIL. Saves the scene.
    /// </summary>
    public static class FireExtinguisherSetup
    {
        const string ScenePath = "Assets/Scenes/SubmarineV2_Test.unity";
        const string StationPrefab = "Assets/Prefabs/SubmarineV2/PF_SubV2_FireStation.prefab";
        // The only room whose own file switches the station's parts off again.
        const string BunkRoomPrefab = "Assets/Prefabs/SubmarineV2/PF_SubV2_Room03_Yatakhane.prefab";
        const string BunkRoomMerged = "MERGED_PF_SubV2_Room03_Yatakhane";
        const string MergedName = "MERGED_PF_SubV2_FireStation";
        const string ConfigPath = "Assets/Settings/Gameplay/FireExtinguisherConfig.asset";
        const string FoamTexture = "Assets/Models/SubmarineV2/Textures/T_SubV2_Foam.png";
        const string LumpTexture = "Assets/Models/SubmarineV2/Textures/T_SubV2_FoamLump.png";
        const string SprayMaterial = "Assets/Models/SubmarineV2/Materials/UP_foam_spray.mat";
        const string BlobMaterial = "Assets/Models/SubmarineV2/Materials/UP_foam_blob.mat";
        const string HoseMaterial = "Assets/Models/Gemi/Materials/UP_rubber.mat";
        const string LampMaterial = "Assets/Models/Gemi/Materials/UP_led_green.mat";
        const string DripClip = "Assets/Audio/PS1/Hull/hull_drip.wav";
        const string ObjectName = "FireExtinguishers";
        const int StationsExpected = 6;
        const int PartsExpected = 25;   // merged on 2026-12-08: Merged/PF_SubV2_FireStation_merged_parts.txt

        [MenuItem("Under Pressure/Setup/Fire Extinguishers")]
        public static string RunAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return Report("FAIL: stop Play Mode first", false);
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                return Report("FAIL: open " + ScenePath + " first (open now: " + scene.path + ")", false);

            var sb = new StringBuilder();
            SplitStation(sb);
            SplitBunkRoom(sb);
            FireExtinguisherConfig cfg = EnsureConfig(sb);
            EnsureObject(cfg, scene, sb);
            AssetDatabase.SaveAssets();
            bool ok = Check(cfg, scene, sb);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            sb.AppendLine("scene saved");
            return Report(sb.ToString(), ok);
        }

        static string Report(string text, bool ok)
        {
            text = "[FireSetup] " + (ok ? "ALL PASS" : "FAIL") + "\n" + text;
            if (ok) Debug.Log(text);
            else Debug.LogError(text);
            return text;
        }

        // ------------------------------------------------------------ the model

        // The performance pass of 2026-12-08 drew the whole station as one mesh: a bottle cannot leave that.
        static void SplitStation(StringBuilder sb)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(StationPrefab);
            try
            {
                int shown = ShowParts(root.transform);
                Transform merged = Find(root.transform, MergedName);
                bool hid = merged != null && merged.gameObject.activeSelf;
                if (hid)
                    merged.gameObject.SetActive(false);
                if (shown > 0 || hid)
                    PrefabUtility.SaveAsPrefabAsset(root, StationPrefab);
                sb.AppendLine($"station prefab: {shown} parts switched on, merged mesh {(hid ? "switched off" : merged != null ? "already off" : "not there")}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static void SplitBunkRoom(StringBuilder sb)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(BunkRoomPrefab);
            try
            {
                Transform station = Find(root.transform, FireExtinguisherSystem.StationName);
                int shown = station != null ? ShowParts(station) : -1;
                int cut = station != null ? CutFromRoomMesh(root.transform, station) : 0;
                if (shown > 0)
                    PrefabUtility.SaveAsPrefabAsset(root, BunkRoomPrefab);
                sb.AppendLine(shown < 0 ? "bunk room prefab: FAIL no fire station"
                    : $"bunk room prefab: {shown} parts switched on, {cut} triangles of the station cut out of the room's merged meshes");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // This room was merged with its fire station inside, so the room's meshes hold a second copy of it. Every triangle
        // that lies exactly on one of the station's own is taken out; nothing else in the room can match.
        static int CutFromRoomMesh(Transform room, Transform station)
        {
            Transform merged = Find(room, BunkRoomMerged);
            if (merged == null)
                return 0;
            var known = new Dictionary<Vector3Int, List<Vector3>>();
            foreach (MeshFilter f in station.GetComponentsInChildren<MeshFilter>(true))
            {
                if (f.sharedMesh == null || IsMerged(f.transform))
                    continue;
                Vector3[] v = f.sharedMesh.vertices;
                int[] tri = f.sharedMesh.triangles;
                Matrix4x4 m = merged.worldToLocalMatrix * f.transform.localToWorldMatrix;
                for (int k = 0; k < tri.Length; k += 3)
                {
                    Vector3 c = m.MultiplyPoint3x4((v[tri[k]] + v[tri[k + 1]] + v[tri[k + 2]]) / 3f);
                    Vector3Int cell = Cell(c);
                    if (!known.TryGetValue(cell, out List<Vector3> list))
                        known[cell] = list = new List<Vector3>();
                    list.Add(c);
                }
            }

            int cut = 0;
            foreach (MeshFilter f in merged.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = f.sharedMesh;
                if (mesh == null)
                    continue;
                Vector3[] v = mesh.vertices;
                Matrix4x4 m = merged.worldToLocalMatrix * f.transform.localToWorldMatrix;
                int before = cut;
                for (int sub = 0; sub < mesh.subMeshCount; sub++)
                {
                    int[] tri = mesh.GetTriangles(sub);
                    var keep = new List<int>(tri.Length);
                    for (int k = 0; k < tri.Length; k += 3)
                    {
                        if (Known(known, m.MultiplyPoint3x4((v[tri[k]] + v[tri[k + 1]] + v[tri[k + 2]]) / 3f)))
                        {
                            cut++;
                            continue;
                        }
                        keep.Add(tri[k]);
                        keep.Add(tri[k + 1]);
                        keep.Add(tri[k + 2]);
                    }
                    if (keep.Count < tri.Length)
                        mesh.SetTriangles(keep, sub, false);
                }
                if (cut > before)
                    EditorUtility.SetDirty(mesh);
            }
            return cut;
        }

        static Vector3Int Cell(Vector3 c) => Vector3Int.FloorToInt(c * 500f);   // 2 mm

        static bool Known(Dictionary<Vector3Int, List<Vector3>> known, Vector3 c)
        {
            Vector3Int at = Cell(c);
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                    for (int z = -1; z <= 1; z++)
                        if (known.TryGetValue(at + new Vector3Int(x, y, z), out List<Vector3> list))
                            foreach (Vector3 p in list)
                                if ((p - c).sqrMagnitude < 1e-7f)   // 0.3 mm
                                    return true;
            return false;
        }

        // A mesh that is not the station's but has corners inside the bottle: a second copy that would stay on the wall.
        static string SecondBottle(FireStationParts s, MeshFilter[] all)
        {
            var box = new Bounds(s.bottleCollider.bounds.center, new Vector3(0.1f, 0.45f, 0.1f));
            foreach (MeshFilter f in all)
            {
                var r = f.GetComponent<MeshRenderer>();
                if (r == null || !r.enabled || f.sharedMesh == null || !r.bounds.Intersects(box) || f.transform.IsChildOf(s.root))
                    continue;
                Vector3[] v = f.sharedMesh.vertices;
                Matrix4x4 m = f.transform.localToWorldMatrix;
                foreach (int k in f.sharedMesh.triangles)
                    if (box.Contains(m.MultiplyPoint3x4(v[k])))
                        return f.name;
            }
            return null;
        }

        // Removes the "renderer off" overrides of this file; returns how many parts came on.
        static int ShowParts(Transform station)
        {
            int n = 0;
            foreach (MeshRenderer r in station.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.enabled || IsMerged(r.transform))
                    continue;
                SerializedProperty p = new SerializedObject(r).FindProperty("m_Enabled");
                if (p.prefabOverride)
                    PrefabUtility.RevertPropertyOverride(p, InteractionMode.AutomatedAction);
                if (!r.enabled)
                    r.enabled = true;
                n++;
            }
            return n;
        }

        static bool IsMerged(Transform t)
        {
            for (; t != null; t = t.parent)
                if (t.name == MergedName)
                    return true;
            return false;
        }

        static Transform Find(Transform t, string name)
        {
            foreach (Transform c in t.GetComponentsInChildren<Transform>(true))
                if (c.name == name)
                    return c;
            return null;
        }

        // ------------------------------------------------------------ assets

        static FireExtinguisherConfig EnsureConfig(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<FireExtinguisherConfig>(ConfigPath);
            bool created = cfg == null;
            if (created)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
                cfg = ScriptableObject.CreateInstance<FireExtinguisherConfig>();
                AssetDatabase.CreateAsset(cfg, ConfigPath);
            }
            // Only empty slots are filled: tuning by hand survives another run.
            if (cfg.sprayMaterial == null) cfg.sprayMaterial = EnsureSpray(sb);
            if (cfg.blobMaterial == null) cfg.blobMaterial = EnsureBlob(sb);
            if (cfg.hoseMaterial == null) cfg.hoseMaterial = AssetDatabase.LoadAssetAtPath<Material>(HoseMaterial);
            if (cfg.lampMaterial == null) cfg.lampMaterial = AssetDatabase.LoadAssetAtPath<Material>(LampMaterial);
            if (cfg.drip == null) cfg.drip = AssetDatabase.LoadAssetAtPath<AudioClip>(DripClip);
            EditorUtility.SetDirty(cfg);
            sb.AppendLine("config: " + (created ? "created " : "exists ") + ConfigPath);
            return cfg;
        }

        // Lit and alpha-blended: the foam is only as bright as the cabin around it.
        static Material EnsureSpray(StringBuilder sb)
        {
            ImportTexture(FoamTexture, true, TextureWrapMode.Clamp);
            Material mat = Create(SprayMaterial, "Universal Render Pipeline/Particles/Simple Lit", sb);
            if (mat == null)
                return null;
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(FoamTexture));
            mat.SetColor("_BaseColor", Color.white);   // the colour comes from the particles
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_SrcBlendAlpha")) mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            if (mat.HasProperty("_DstBlendAlpha")) mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            // Many see-through layers on one another: soft shadows on each were the jet's main cost on the graphics card.
            mat.SetFloat("_ReceiveShadows", 0f);
            mat.EnableKeyword("_RECEIVE_SHADOWS_OFF");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // PS1 look: hard pixels.
        static void ImportTexture(string path, bool alpha, TextureWrapMode wrap)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter imp))
                return;
            if (imp.filterMode == FilterMode.Point && imp.wrapMode == wrap && imp.alphaIsTransparency == alpha && !imp.mipmapEnabled)
                return;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = alpha;
            imp.wrapMode = wrap;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }

        static Material EnsureBlob(StringBuilder sb)
        {
            ImportTexture(LumpTexture, false, TextureWrapMode.Repeat);
            Material mat = Create(BlobMaterial, "Universal Render Pipeline/Lit", sb);
            if (mat == null)
                return null;
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(LumpTexture));
            mat.SetColor("_BaseColor", new Color(0.97f, 0.955f, 0.89f));   // under the cabin's bloom threshold
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.42f);   // wet
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material Create(string path, string shader, StringBuilder sb)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null)
                return mat;
            Shader s = Shader.Find(shader);
            if (s == null)
            {
                sb.AppendLine("material: FAIL no shader " + shader);
                return null;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            mat = new Material(s);
            AssetDatabase.CreateAsset(mat, path);
            sb.AppendLine("material: created " + path);
            return mat;
        }

        // ------------------------------------------------------------ the scene

        static void EnsureObject(FireExtinguisherConfig cfg, Scene scene, StringBuilder sb)
        {
            GameObject go = null;
            foreach (GameObject r in scene.GetRootGameObjects())
                if (r.name == ObjectName)
                    go = r;
            bool created = go == null;
            if (created)
                go = new GameObject(ObjectName);
            if (go.GetComponent<NetworkIdentity>() == null) go.AddComponent<NetworkIdentity>();
            var system = go.GetComponent<FireExtinguisherSystem>();
            if (system == null) system = go.AddComponent<FireExtinguisherSystem>();
            system.config = cfg;
            if (go.GetComponent<FireExtinguisherPresenter>() == null) go.AddComponent<FireExtinguisherPresenter>();
            EditorUtility.SetDirty(go);
            EditorUtility.SetDirty(system);
            sb.AppendLine("scene object: " + (created ? "created " : "updated ") + ObjectName);
        }

        // The same look the crosshair takes (StationInteractor.Aim): from the aisle, 1.2 m in front, eye height. Null = clear.
        static string InTheWay(FireStationParts s)
        {
            Vector3 goal = s.bottleCollider.bounds.center;
            Vector3 eye = goal - s.bottle.up * 1.2f;   // the model's label faces its -Y
            eye.y = s.root.position.y + 1.62f;
            Vector3 d = goal - eye;
            RaycastHit[] hits = Physics.RaycastAll(eye, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            if (hits.Length == 0)
                return "nothing hit at all";
            return hits[0].collider == s.bottleCollider ? null : hits[0].collider.name;
        }

        static bool Check(FireExtinguisherConfig cfg, Scene scene, StringBuilder sb)
        {
            bool ok = true;
            void Line(bool good, string what)
            {
                ok &= good;
                sb.AppendLine((good ? "PASS  " : "FAIL  ") + what);
            }

            Line(cfg.sprayMaterial != null && cfg.sprayMaterial.GetTexture("_BaseMap") != null, "foam spray material and texture");
            Line(cfg.blobMaterial != null && cfg.blobMaterial.enableInstancing && cfg.blobMaterial.GetTexture("_BaseMap") != null,
                 "foam lump material and texture");
            Line(cfg.hoseMaterial != null && cfg.lampMaterial != null && cfg.drip != null, "hose, lamp and drip links");

            var stations = new List<FireStationParts>();
            foreach (GameObject r in scene.GetRootGameObjects())
                FireExtinguisherSystem.Collect(r.transform, stations);
            Line(stations.Count == StationsExpected, $"{stations.Count} of {StationsExpected} fire stations found");

            Physics.SyncTransforms();
            MeshFilter[] meshes = Object.FindObjectsByType<MeshFilter>();
            foreach (FireStationParts s in stations)
            {
                int off = 0, parts = 0, still = 0;
                foreach (MeshRenderer m in s.root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (IsMerged(m.transform))
                        continue;
                    parts++;
                    if (!m.enabled || !m.gameObject.activeInHierarchy) off++;
                    if (m.transform.IsChildOf(s.bottle) && GameObjectUtility.GetStaticEditorFlags(m.gameObject) != 0) still++;
                }
                Transform merged = Find(s.root, MergedName);
                bool mergedOff = merged == null || !merged.gameObject.activeInHierarchy;
                bool whole = s.lever != null && s.hose != null && s.lampLens != null;
                string inWay = InTheWay(s), second = SecondBottle(s, meshes);
                string room = s.root.parent != null ? s.root.parent.name : s.root.name;
                Line(parts >= PartsExpected && off == 0 && still == 0 && mergedOff && whole && inWay == null && second == null,
                     $"{room}: {parts} station parts, {off} hidden, {still} static, merged mesh {(mergedOff ? "off" : "ON")}"
                     + (whole ? "" : ", lever/hose/lamp missing") + (inWay == null ? ", can be aimed at" : ", AIM BLOCKED by " + inWay)
                     + (second == null ? "" : ", SECOND BOTTLE in " + second));
            }
            return ok;
        }
    }
}
