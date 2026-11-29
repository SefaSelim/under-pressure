// Crew handbook (MAIN_GDD: Mürettebat el kitabı): a closed linen binder with the illustrated cover.
// Built in the Editor because the cabin's Blender is not on this machine; same layout as the CabinDecor props
// (Source~ builder, Textures, Materials, one prefab placed at the scene root).
// Run (Editor open, scripts compiled): unity command script run --file "Assets/Models/CrewManual/Source~/BuildCrewManual.cs" --entry BuildCrewManual.Build
// Pages come from Source~/pages.json through paint_handbook_pages.py (run that first); this writes them into
// CrewHandbookConfig.asset (the config's tuning values are kept). When only the pages changed, run
// --entry BuildCrewManual.BuildPages: it rewrites the page list and leaves the model, materials and prefab alone.
//
// Prefab Decor_CrewManual (origin = bottom centre of the book, local +X = spine → fore edge, +Z = top of the cover):
//   Back_Board, Spine, Page_Block       fixed parts (Page_Block = the right-hand half of the pages)
//   Cover_Hinge                         pivot beside the spine at half the book's page height; local Z 0 → 180 opens
//     Page_Block_Left                   the left-hand half of the pages: it lands on the shelf with the cover
//     Front_Board                       cover board with T_CrewManual_Cover on its top face
//     Corner_Caps                       iron corner caps
// The root carries CrewHandbook (E opens it, arrows turn pages; pages, arrows and the aim boxes are made at runtime).
// No saved colliders.
using System.Collections.Generic;
using UnderPressure.Handbook;
using UnityEditor;
using UnityEngine;

public static class BuildCrewManual
{
    const string Dir = "Assets/Models/CrewManual";
    const float W = 0.44f, D = 0.44f, T = 0.008f, H = 0.042f, Over = 0.008f, SpineT = 0.006f, Leg = 0.048f;

    // Atlas rectangles in pixels (x, y from the top, w, h), as paint_crew_manual.py paints T_CrewManual_Binding.
    static Rect Px(float x, float y, float w, float h) => new Rect(x / 1024f, 1f - (y + h) / 1024f, w / 1024f, h / 1024f);
    static readonly Rect Full = new Rect(0, 0, 1, 1), Back = Px(0, 0, 768, 768), SpineR = Px(800, 0, 128, 1024),
        Pages = Px(0, 784, 768, 240), Plain = Px(40, 60, 120, 120);

    enum F { PX, NX, PY, NY, PZ, NZ }

    class Part
    {
        public readonly List<Vector3> v = new(); public readonly List<Vector3> n = new(); public readonly List<Vector2> uv = new();
        public readonly List<List<int>> sub = new();
        public List<int> S(int i) { while (sub.Count <= i) sub.Add(new List<int>()); return sub[i]; }
        public void Quad(int s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            var nrm = Vector3.Cross(b - a, d - a).normalized; int o = v.Count;
            v.AddRange(new[] { a, b, c, d }); uv.AddRange(new[] { ua, ub, uc, ud }); for (int i = 0; i < 4; i++) n.Add(nrm);
            S(s).AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 });
        }
        public void Tri(int s, Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc)
        {
            var nrm = Vector3.Cross(b - a, c - a).normalized; int o = v.Count;
            v.AddRange(new[] { a, b, c }); uv.AddRange(new[] { ua, ub, uc }); for (int i = 0; i < 3; i++) n.Add(nrm);
            S(s).AddRange(new[] { o, o + 1, o + 2 });
        }
        // Box face: vertices wound so the normal points out (Unity is clockwise-front).
        public void Face(int s, Vector3 lo, Vector3 hi, F f, Rect r, bool swap = false)
        {
            Vector3 a, b, c, d;
            switch (f)
            {
                case F.PY: a = new(lo.x, hi.y, lo.z); b = new(lo.x, hi.y, hi.z); c = new(hi.x, hi.y, hi.z); d = new(hi.x, hi.y, lo.z); break;
                case F.NY: a = new(lo.x, lo.y, hi.z); b = new(lo.x, lo.y, lo.z); c = new(hi.x, lo.y, lo.z); d = new(hi.x, lo.y, hi.z); break;
                case F.PX: a = new(hi.x, lo.y, lo.z); b = new(hi.x, hi.y, lo.z); c = new(hi.x, hi.y, hi.z); d = new(hi.x, lo.y, hi.z); break;
                case F.NX: a = new(lo.x, lo.y, hi.z); b = new(lo.x, hi.y, hi.z); c = new(lo.x, hi.y, lo.z); d = new(lo.x, lo.y, lo.z); break;
                case F.PZ: a = new(hi.x, lo.y, hi.z); b = new(hi.x, hi.y, hi.z); c = new(lo.x, hi.y, hi.z); d = new(lo.x, lo.y, hi.z); break;
                default: a = new(lo.x, lo.y, lo.z); b = new(lo.x, hi.y, lo.z); c = new(hi.x, hi.y, lo.z); d = new(hi.x, lo.y, lo.z); break;
            }
            // a→b is the face's "up" direction, a→d its "right": u along a→d, v along a→b (swap turns it 90°).
            Vector2 p00 = new(r.xMin, r.yMin), p01 = new(r.xMin, r.yMax), p11 = new(r.xMax, r.yMax), p10 = new(r.xMax, r.yMin);
            if (!swap) Quad(s, a, b, c, d, p00, p01, p11, p10);
            else Quad(s, a, b, c, d, p10, p00, p01, p11);
        }
        public Mesh Bake(string name)
        {
            var m = new Mesh { name = name }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.subMeshCount = sub.Count; for (int i = 0; i < sub.Count; i++) m.SetTriangles(sub[i], i);
            m.RecalculateBounds(); m.RecalculateTangents(); return m;
        }
    }

    const float PageT = H / 2, Mid = T + PageT;    // each half of the pages; the height the open pages lie at

    static Texture2D PageTexture(string name, int maxSize)
    {
        string path = $"{Dir}/Textures/Pages/{name}.png";
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Clamp; imp.maxTextureSize = maxSize; imp.mipmapEnabled = true; imp.anisoLevel = 8;
        imp.npotScale = TextureImporterNPOTScale.None; imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static CrewHandbookConfig Config()
    {
        string path = $"{Dir}/CrewHandbookConfig.asset";
        var config = AssetDatabase.LoadAssetAtPath<CrewHandbookConfig>(path);
        if (config == null) { config = ScriptableObject.CreateInstance<CrewHandbookConfig>(); AssetDatabase.CreateAsset(config, path); }
        // One page per line: image, gif sheet ("-" = none), columns, rows, frames, fps, then the gif's x, y, width, height.
        var lines = System.IO.File.ReadAllLines($"{Dir}/Source~/pages_manifest.tsv");
        var pages = new CrewHandbookConfig.Page[lines.Length];
        for (int i = 0; i < pages.Length; i++)
        {
            var e = lines[i].Split('\t');
            float N(int k) => float.Parse(e[k], System.Globalization.CultureInfo.InvariantCulture);
            pages[i] = new CrewHandbookConfig.Page
            {
                image = PageTexture(e[0], 1024), gifSheet = e[1] == "-" ? null : PageTexture(e[1], 4096),
                columns = (int)N(2), rows = (int)N(3), frames = (int)N(4), framesPerSecond = N(5), gifRect = new Rect(N(6), N(7), N(8), N(9)),
            };
        }
        config.pages = pages; EditorUtility.SetDirty(config); return config;
    }

    // Lit paper with a faint glow of its own picture, so a page stays readable in the dim cabin.
    static Material PaperMat(string name, float glow)
    {
        string path = $"{Dir}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", 0.05f);
        m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        m.SetColor("_EmissionColor", new Color(glow, glow, glow, 1f));
        EditorUtility.SetDirty(m); return m;
    }

    static Material Mat(string name, string tex)
    {
        string path = $"{Dir}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Gemi/Materials/UP_canvas.mat"));
            AssetDatabase.CreateAsset(m, path);
        }
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Dir}/Textures/{tex}.png");
        m.SetTexture("_BaseMap", t); m.SetTexture("_MainTex", t); m.SetColor("_BaseColor", Color.white); m.SetColor("_Color", Color.white);
        EditorUtility.SetDirty(m); return m;
    }

    public static string BuildPages()
    {
        var config = Config();
        AssetDatabase.SaveAssets();
        return config.pages.Length + " pages into " + AssetDatabase.GetAssetPath(config);
    }

    public static string Build()
    {
        foreach (var tex in new[] { "T_CrewManual_Cover", "T_CrewManual_Binding" })
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath($"{Dir}/Textures/{tex}.png");
            imp.wrapMode = TextureWrapMode.Clamp; imp.maxTextureSize = 1024; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var cover = Mat("UP_manual_cover", "T_CrewManual_Cover");
        var binding = Mat("UP_manual_binding", "T_CrewManual_Binding");
        var iron = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Gemi/Materials/UP_iron.mat");
        var paper = PaperMat("UP_manual_page", 0.22f);
        var arrow = PaperMat("UP_manual_arrow", 0.1f);
        var config = Config();

        float x0 = -W / 2, x1 = W / 2, z0 = -D / 2, z1 = D / 2, top = T + H;
        var meshes = new Dictionary<string, Mesh>();

        // Back board: the outside (bottom) shows the back label, the edges plain canvas.
        var p = new Part(); Vector3 lo = new(x0, 0, z0), hi = new(x1, T, z1);
        p.Face(0, lo, hi, F.NY, Back, true); p.Face(0, lo, hi, F.PY, Plain);
        foreach (var f in new[] { F.PX, F.PZ, F.NZ }) p.Face(0, lo, hi, f, Plain);
        meshes["Back_Board"] = p.Bake("CrewManual_Back_Board");

        // Spine: the outer face carries the title strip (text along z).
        p = new Part(); lo = new(x0 - SpineT, 0, z0); hi = new(x0, top + T, z1);
        p.Face(0, lo, hi, F.NX, new Rect(SpineR.xMax, SpineR.yMax, -SpineR.width, -SpineR.height), true); // turned 180° so the title reads with the cover up
        foreach (var f in new[] { F.PY, F.NY, F.PZ, F.NZ, F.PX }) p.Face(0, lo, hi, f, Plain);
        meshes["Spine"] = p.Bake("CrewManual_Spine");

        // Page block in two halves, inset from the boards on the three open edges; page lines run along the edges.
        var halfLines = new Rect(Pages.x, Pages.y, Pages.width, Pages.height / 2);
        p = new Part(); lo = new(x0, T, z0 + Over); hi = new(x1 - Over, Mid, z1 - Over);
        foreach (var f in new[] { F.PX, F.PZ, F.NZ }) p.Face(0, lo, hi, f, halfLines);
        p.Face(0, lo, hi, F.PY, Px(300, 900, 4, 4));
        meshes["Page_Block"] = p.Bake("CrewManual_Page_Block");

        // The other half, in hinge space (x from 0 at the spine, y from the hinge): turned over with the cover.
        p = new Part(); lo = new(0, 0, z0 + Over); hi = new(W - Over, PageT, z1 - Over);
        foreach (var f in new[] { F.PX, F.PZ, F.NZ }) p.Face(0, lo, hi, f, halfLines);
        p.Face(0, lo, hi, F.NY, Px(300, 900, 4, 4));
        meshes["Page_Block_Left"] = p.Bake("CrewManual_Page_Block_Left");

        // Front board in hinge space: the cover image on top, the image's top at +Z.
        p = new Part(); lo = new(0, PageT, z0); hi = new(W, PageT + T, z1);
        p.Face(0, lo, hi, F.PY, Full);
        p.Face(1, lo, hi, F.NY, Plain);
        foreach (var f in new[] { F.PX, F.PZ, F.NZ }) p.Face(1, lo, hi, f, Plain);
        meshes["Front_Board"] = p.Bake("CrewManual_Front_Board");

        // Iron corner caps over the painted corners: a triangle prism wrapping the outer edges.
        p = new Part(); const float e = 0.0015f, cy = T + 0.0018f;
        foreach (var (cx, cz, sx, sz) in new[] { (0f, z0, 1f, 1f), (0f, z1, 1f, -1f), (W, z0, -1f, 1f), (W, z1, -1f, -1f) })
        {
            var c0 = new Vector3(cx - sx * e, PageT, cz - sz * e); var ca = new Vector3(cx + sx * Leg, PageT, cz - sz * e); var cb = new Vector3(cx - sx * e, PageT, cz + sz * Leg);
            Vector3 U(Vector3 q) => new(q.x, PageT + cy, q.z);
            bool flip = sx * sz < 0; var uvs = new[] { Vector2.zero, Vector2.right * 0.1f, Vector2.up * 0.1f };
            if (!flip) p.Tri(0, U(c0), U(cb), U(ca), uvs[0], uvs[2], uvs[1]); else p.Tri(0, U(c0), U(ca), U(cb), uvs[0], uvs[1], uvs[2]);
            void Side(Vector3 a, Vector3 b) { if (!flip) p.Quad(0, a, U(a), U(b), b, Vector2.zero, Vector2.up * .05f, Vector2.one * .05f, Vector2.right * .05f); else p.Quad(0, b, U(b), U(a), a, Vector2.zero, Vector2.up * .05f, Vector2.one * .05f, Vector2.right * .05f); }
            Side(c0, ca); Side(cb, c0); Side(ca, cb);
        }
        meshes["Corners"] = p.Bake("CrewManual_Corners");

        string meshPath = $"{Dir}/Meshes/CrewManual_Meshes.asset";
        AssetDatabase.DeleteAsset(meshPath);
        var holder = new Mesh { name = "CrewManual_Meshes" };
        AssetDatabase.CreateAsset(holder, meshPath);
        foreach (var m in meshes.Values) AssetDatabase.AddObjectToAsset(m, meshPath);
        AssetDatabase.SaveAssets();

        var root = new GameObject("Decor_CrewManual");
        GameObject Add(string name, Transform parent, Mesh mesh, params Material[] mats)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            if (mesh != null) { go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = mats; }
            return go;
        }
        Add("Back_Board", root.transform, meshes["Back_Board"], binding);
        Add("Spine", root.transform, meshes["Spine"], binding);
        Add("Page_Block", root.transform, meshes["Page_Block"], binding);
        var hinge = Add("Cover_Hinge", root.transform, null);
        hinge.transform.localPosition = new Vector3(x0, Mid, 0);
        Add("Page_Block_Left", hinge.transform, meshes["Page_Block_Left"], binding);
        Add("Front_Board", hinge.transform, meshes["Front_Board"], cover, binding);
        Add("Corner_Caps", hinge.transform, meshes["Corners"], iron);
        var book = root.AddComponent<CrewHandbook>();
        book.config = config; book.coverHinge = hinge.transform; book.spine = root.transform.Find("Spine");
        book.pageMaterial = paper; book.arrowMaterial = arrow;
        book.gutter = 0.001f; book.pageOrigin = new Vector3(x0, Mid, z0 + Over + 0.004f);
        book.pageSize = new Vector2(W - Over - 0.005f, D - 2 * Over - 0.008f);
        book.spineOpenScale = T / (top + T);
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Dir}/Decor_CrewManual.prefab");
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        return "built " + AssetDatabase.GetAssetPath(prefab);
    }
}
