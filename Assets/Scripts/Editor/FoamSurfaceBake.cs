using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnderPressure.Fire;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Copies the visible boat into plain meshes for <see cref="FoamSurface"/>: one per room, positions only. Runs by
    /// itself, before every build and at the first Play after the boat has changed, so nobody has to bake anything after
    /// editing a room. The models' import settings stay as they are.
    /// </summary>
    /// <remarks>
    /// For a build the meshes go into a Resources folder that exists only meanwhile. Not a scene step
    /// (IProcessSceneWithReport): a build takes an unchanged scene from its cache and skips those, even when a room's
    /// mesh has changed (measured 2026-12-13).
    /// </remarks>
    public sealed class FoamSurfaceBake : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        const string Folder = "Assets/FoamSurfaceBuild";
        const float MinSize = 0.03f;   // smaller parts (bolts, screws) cannot carry a lump

        static Mesh[] last;
        static int lastKey;

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            AssetDatabase.DeleteAsset(Folder);   // a build that failed may have left it
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            {
                if (!s.enabled || !AssetDatabase.GetDependencies(s.path, false).Any(d => d.EndsWith("/FireExtinguisherSystem.cs")))
                    continue;
                // Open already? Use it: a second copy makes Mirror complain about doubled scene ids and counts as a build error.
                Scene scene = SceneManager.GetSceneByPath(s.path);
                bool open = scene.IsValid() && scene.isLoaded;
                if (!open)
                    scene = EditorSceneManager.OpenPreviewScene(s.path);
                Mesh[] meshes;
                try { meshes = Bake(scene); }
                finally { if (!open) EditorSceneManager.ClosePreviewScene(scene); }
                Directory.CreateDirectory(Folder + "/Resources");
                AssetDatabase.Refresh();
                var data = ScriptableObject.CreateInstance<FoamSurfaceData>();
                data.meshes = meshes;
                string name = FoamSurfaceData.NameFor(Path.GetFileNameWithoutExtension(s.path));
                AssetDatabase.CreateAsset(data, Folder + "/Resources/" + name + ".asset");
                foreach (Mesh m in meshes)
                    AssetDatabase.AddObjectToAsset(m, data);
                AssetDatabase.SaveAssetIfDirty(data);
                Debug.Log($"[Fire] foam surface for the build: {name}, {meshes.Length} meshes, {meshes.Sum(m => m.GetIndexCount(0)) / 3} triangles");
            }
        }

        public void OnPostprocessBuild(BuildReport report) => AssetDatabase.DeleteAsset(Folder);

        [InitializeOnLoadMethod]
        static void Register() => FoamSurface.EditorBake = Cached;

        static Mesh[] Cached(Scene scene)
        {
            List<MeshRenderer> parts = Parts(scene);
            int key = parts.Count;
            unchecked
            {
                foreach (MeshRenderer r in parts)
                    key = (key * 397 ^ r.GetComponent<MeshFilter>().sharedMesh.vertexCount) * 397 ^ r.bounds.GetHashCode();
            }
            if (last != null && key == lastKey && last.All(m => m != null))
                return last;
            if (last != null)
                foreach (Mesh m in last)
                    if (m != null) Object.DestroyImmediate(m);
            last = Bake(parts);
            lastKey = key;
            foreach (Mesh m in last)
                m.hideFlags = HideFlags.HideAndDontSave;   // kept for the next Play
            return last;
        }

        static Mesh[] Bake(Scene scene) => Bake(Parts(scene));

        // Everything that is drawn on the boat a fire station hangs in, without the bottles (they are carried away),
        // printing, dirt layers and parts too small to matter.
        static List<MeshRenderer> Parts(Scene scene)
        {
            var stations = new List<FireStationParts>();
            foreach (GameObject root in scene.GetRootGameObjects())
                FireExtinguisherSystem.Collect(root.transform, stations);
            var bottles = new HashSet<Transform>(stations.Select(s => s.bottle));
            var parts = new List<MeshRenderer>();
            foreach (Transform boat in stations.Select(s => s.root.root).Distinct())
                Walk(boat, bottles, parts);
            return parts;
        }

        static void Walk(Transform t, HashSet<Transform> bottles, List<MeshRenderer> into)
        {
            if (!t.gameObject.activeSelf || bottles.Contains(t) || t.name.EndsWith("_Exterior"))
                return;
            if (t.TryGetComponent(out MeshRenderer r) && r.enabled && t.TryGetComponent(out MeshFilter f) && f.sharedMesh != null
                && !t.TryGetComponent(out TMPro.TMP_Text _))
            {
                Vector3 size = r.bounds.size;
                if (Mathf.Max(size.x, size.y, size.z) >= MinSize)
                    into.Add(r);
            }
            foreach (Transform c in t)
                Walk(c, bottles, into);
        }

        static bool Sticks(Material m)
            => m == null || !(m.name.StartsWith("UP_ink") || m.name.Contains("grime") || m.shader.name.Contains("TextMeshPro"));

        static Mesh[] Bake(List<MeshRenderer> parts)
        {
            var meshes = new List<Mesh>();
            var read = new Dictionary<Mesh, Mesh.MeshDataArray>();
            var points = new Dictionary<Mesh, Vector3[]>();
            foreach (IGrouping<Transform, MeshRenderer> room in parts.GroupBy(r => Room(r.transform)))
            {
                var verts = new List<Vector3>();
                var tris = new List<int>();
                foreach (MeshRenderer r in room)
                    Add(r, read, points, verts, tris);
                if (tris.Count == 0)
                    continue;
                var mesh = new Mesh { name = "FoamSurface_" + room.Key.name, indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(verts);
                mesh.SetTriangles(tris, 0);
                meshes.Add(mesh);
            }
            foreach (Mesh.MeshDataArray a in read.Values)
                a.Dispose();
            return meshes.ToArray();
        }

        static Transform Room(Transform t)
        {
            while (t.parent != null && t.parent.parent != null && t.parent.parent.parent != null)
                t = t.parent;
            return t;
        }

        static void Add(MeshRenderer r, Dictionary<Mesh, Mesh.MeshDataArray> read, Dictionary<Mesh, Vector3[]> points,
                        List<Vector3> verts, List<int> tris)
        {
            Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
            if (!read.TryGetValue(mesh, out Mesh.MeshDataArray array))
                read[mesh] = array = MeshUtility.AcquireReadOnlyMeshData(mesh);   // also reads meshes without Read/Write
            Material[] materials = r.sharedMaterials;
            Matrix4x4 m = r.localToWorldMatrix;
            Mesh.MeshData data = array[0];
            if (!points.TryGetValue(mesh, out Vector3[] local))
            {
                using var all = new NativeArray<Vector3>(data.vertexCount, Allocator.TempJob);
                data.GetVertices(all);
                points[mesh] = local = all.ToArray();
            }
            // One vertex per place: normals and UVs had split them.
            var placed = new Dictionary<Vector3Int, int>();
            int Place(int i)
            {
                Vector3 p = m.MultiplyPoint3x4(local[i]);
                Vector3Int cell = Vector3Int.RoundToInt(p * 5000f);
                if (!placed.TryGetValue(cell, out int at))
                {
                    placed[cell] = at = verts.Count;
                    verts.Add(p);
                }
                return at;
            }
            bool flip = m.determinant < 0f;
            // In Play Mode the static parts already share one batched mesh: only this renderer's own pieces of it.
            bool batched = r.isPartOfStaticBatch;
            int first = batched ? r.subMeshStartIndex : 0;
            int end = batched ? Mathf.Min(first + materials.Length, data.subMeshCount) : data.subMeshCount;
            for (int s = first; s < end; s++)
            {
                SubMeshDescriptor sub = data.GetSubMesh(s);
                if (sub.topology != MeshTopology.Triangles || (s - first < materials.Length && !Sticks(materials[s - first])))
                    continue;
                using var index = new NativeArray<int>(sub.indexCount, Allocator.Temp);
                data.GetIndices(index, s);
                for (int i = 0; i + 2 < index.Length; i += 3)
                {
                    int a = Place(index[i]), b = Place(index[i + 1]), c = Place(index[i + 2]);
                    if (a == b || b == c || a == c)
                        continue;
                    tris.Add(a);
                    tris.Add(flip ? c : b);
                    tris.Add(flip ? b : c);
                }
            }
        }
    }
}
