using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Replaces the helm wire cabinet's geometric shapes (triangle, square, star, pentagon) with four military icons
    /// (user decision 2026-11-28): dog tag on a ball chain, medal on a ribbon, star, combat boot. Each icon is drawn
    /// from signed distance shapes into textures, so the outlines stay clean at any size:
    /// - the maintenance card gets an old printed-form look: an ink plate over a cable-coloured fill plate that is
    ///   slightly off register and worn, with the paper showing through (transparent quads over the paper);
    /// - the four keyed sockets get a raised brass badge: bevelled brass rim and one brass detail over dark enamel
    ///   (normal and metallic maps, alpha-clipped quads on the iron plates).
    /// The FBX shape meshes are hidden, not deleted. Idempotent: earlier copies are replaced. Run from the menu.
    /// Card fill colours are read from the old fill meshes' materials, so the colour table stays the same.
    /// </summary>
    public static class WireCabinetIconsSetup
    {
        const string TexDir = "Assets/Models/Gemi/Textures/WireIcons";
        const string MeshPath = TexDir + "/WireCabinetIcons_Meshes.asset";
        const string CardMatPath = "Assets/Models/Gemi/Materials/UP_wire_icons_card.mat";
        const string SocketMatPath = "Assets/Models/Gemi/Materials/UP_wire_icons_socket.mat";
        const string Prefix = "WireIcon_";
        const int Cell = 512;
        const float IconSpan = 0.88f;      // the icon's [-1, 1] box covers this share of its quad
        const float CardQuad = 0.054f;     // m; the old card shapes were 0.041–0.048 m with their ink edge
        const float SocketQuad = 0.068f;   // m; on a 0.085 m iron plate

        // Card print (icon units, the icon box is 2 wide).
        const float CardOutline = 0.075f;  // half width of the outline (≈ 8 % of the icon height, art direction)
        const float CardDetail = 0.04f;    // half width of interior lines (at least half the outline)
        const float CardGap = 0.035f;      // paper gap inside the outline on dark fills
        static readonly Vector2 Misregister = new Vector2(0.04f, -0.03f);   // fill plate offset, same for all
        static readonly Color Ink = new Color(0.10f, 0.09f, 0.085f);
        const float InkAlpha = 0.93f;

        // Socket badge.
        const float SocketRim = 0.11f;     // half width of the raised brass rim (≈ 11 % of the icon height)
        const float SocketDetail = 0.05f;  // half width of the raised brass detail
        static readonly Color BrassBright = new Color(0.66f, 0.50f, 0.24f);
        static readonly Color BrassTarnish = new Color(0.28f, 0.21f, 0.10f);
        static readonly Color Enamel = new Color(0.035f, 0.034f, 0.030f);

        enum Icon { DogTag, Medal, Star, Boot }
        // Index = Icon: which old shape each icon replaces (same order as the GDD's columns).
        static readonly string[] OldShapes = { "Triangle", "Square", "Star", "Pentagon" };
        static readonly string[] IconNames = { "DogTag", "Medal", "Star", "Boot" };
        static readonly string[] Rows = { "Red", "Green", "Blue", "Yellow" };

        delegate float Sdf(Vector2 p);
        delegate float StrokeSdf(Vector2 p, float halfWidth);
        enum Kind { Layer, Ink, Hole }

        class Op
        {
            public Kind kind;
            public Sdf sdf;                 // Layer, Hole
            public StrokeSdf stroke;        // Ink: signed distance for a given half width
            public Sdf clip;                // optional: the stroke is cut to where clip < 0
            public float shade = 1f;        // Layer: fill brightness
            public bool interior;           // Ink: a detail inside a fill (paper-coloured cut on dark fills)
            public bool socketOnly;
            public float strokeScale = 1f;  // Ink: half width multiplier
        }

        [MenuItem("Under Pressure/Setup/Wire Cabinet Military Icons")]
        public static string Run()
        {
            var sb = new StringBuilder();
            Transform cabinet = FindInScene("Helm_Wire_Cabinet");
            if (cabinet == null)
            {
                sb.AppendLine("FAIL Helm_Wire_Cabinet not in the open scene");
                Debug.LogError("[WireIcons]\n" + sb);
                return sb.ToString();
            }

            // Remove earlier copies first (their meshes live in the container asset rebuilt below).
            var stale = new List<GameObject>();
            foreach (Transform t in cabinet.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith(Prefix)) stale.Add(t.gameObject);
            foreach (GameObject g in stale) Object.DestroyImmediate(g);

            Directory.CreateDirectory(TexDir);
            var icons = new List<Op>[4];
            for (int i = 0; i < 4; i++) icons[i] = Build((Icon)i);

            // ---- Card: 4 × 4 atlas, one cell per card cell, coloured like the old fill meshes. ----
            var cardFill = new Color[4, 4];
            var cardSources = new Transform[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    Transform fill = FindUnder(cabinet, $"Wire_Note_{Rows[r]}_{OldShapes[c]}");
                    cardSources[r, c] = fill;
                    Color col = new Color(0.5f, 0.5f, 0.5f);
                    if (fill != null)
                    {
                        Material m = fill.GetComponent<MeshRenderer>().sharedMaterial;
                        if (m != null && m.HasProperty("_BaseColor")) col = m.GetColor("_BaseColor");
                    }
                    cardFill[r, c] = PrintColour(col);
                }

            int atlas = Cell * 4;
            var cardPixels = new Color[atlas * atlas];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    RenderCardCell(icons[c], cardFill[r, c], cardPixels, atlas, c * Cell, (3 - r) * Cell, r * 4 + c);
            string cardTex = TexDir + "/WireIcons_Card.png";
            WritePng(cardTex, cardPixels, atlas, atlas);

            // ---- Sockets: 4 × 1 atlas (albedo + alpha, normal, metallic/smoothness). ----
            int sw = Cell * 4, sh = Cell;
            var alb = new Color[sw * sh];
            var nrm = new Color[sw * sh];
            var msk = new Color[sw * sh];
            for (int i = 0; i < 4; i++)
                RenderSocketCell(icons[i], alb, nrm, msk, sw, i * Cell, 0, 40 + i);
            string sAlb = TexDir + "/WireIcons_Socket_Albedo.png";
            string sNrm = TexDir + "/WireIcons_Socket_Normal.png";
            string sMsk = TexDir + "/WireIcons_Socket_Mask.png";
            WritePng(sAlb, alb, sw, sh);
            WritePng(sNrm, nrm, sw, sh);
            WritePng(sMsk, msk, sw, sh);

            AssetDatabase.Refresh();
            ConfigureTexture(cardTex, TextureImporterType.Default, true, true);
            ConfigureTexture(sAlb, TextureImporterType.Default, true, true);
            ConfigureTexture(sNrm, TextureImporterType.NormalMap, false, false);
            ConfigureTexture(sMsk, TextureImporterType.Default, false, false);

            Material cardMat = MakeCardMaterial(AssetDatabase.LoadAssetAtPath<Texture2D>(cardTex));
            Material socketMat = MakeSocketMaterial(AssetDatabase.LoadAssetAtPath<Texture2D>(sAlb),
                AssetDatabase.LoadAssetAtPath<Texture2D>(sNrm), AssetDatabase.LoadAssetAtPath<Texture2D>(sMsk));

            // ---- Meshes and scene objects ----
            if (AssetDatabase.LoadAssetAtPath<Object>(MeshPath) != null) AssetDatabase.DeleteAsset(MeshPath);
            var meshes = new List<Mesh>();
            Transform paper = FindUnder(cabinet, "Wire_Note_Paper");

            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    Transform fill = cardSources[r, c];
                    Transform edge = FindUnder(cabinet, $"Wire_Note_{Rows[r]}_{OldShapes[c]}_Edge");
                    if (fill == null || edge == null || paper == null)
                    {
                        sb.AppendLine($"FAIL card {Rows[r]} {OldShapes[c]}: source mesh missing");
                        continue;
                    }
                    Vector3 centre = MeshCentre(edge);
                    Vector3 front = Front(edge, centre - MeshCentre(paper));
                    // Just in front of the paper's face.
                    float paperFront = Vector3.Dot(MeshCentre(paper), front) + Extent(paper, front);
                    centre += front * (paperFront + 0.0004f - Vector3.Dot(centre, front));
                    var rect = new Rect(c * 0.25f, (3 - r) * 0.25f, 0.25f, 0.25f);
                    string name = $"{Prefix}Note_{Rows[r]}_{IconNames[c]}";
                    meshes.Add(Place(cabinet, name, centre, front, CardQuad, rect, cardMat, false));
                    fill.gameObject.SetActive(false);
                    edge.gameObject.SetActive(false);
                    sb.AppendLine($"card {Rows[r]} {OldShapes[c]} → {IconNames[c]} fill {Hex(cardFill[r, c])} at {centre:F4}");
                }

            for (int i = 0; i < 4; i++)
            {
                Transform shape = FindUnder(cabinet, $"Wire_Socket_{OldShapes[i]}_Shape");
                Transform hole = FindUnder(cabinet, $"Wire_Socket_{OldShapes[i]}_Hole");
                Transform plate = FindUnder(cabinet, $"Wire_Socket_{OldShapes[i]}_Base");
                if (shape == null || hole == null || plate == null)
                {
                    sb.AppendLine($"FAIL socket {OldShapes[i]}: source mesh missing");
                    continue;
                }
                Vector3 plateCentre = MeshCentre(plate);
                Vector3 front = Front(plate, MeshCentre(shape) - plateCentre);
                Vector3 centre = plateCentre; // the icon sits in the middle of the octagon
                float plateFront = Vector3.Dot(plateCentre, front) + Extent(plate, front);
                centre += front * (plateFront + 0.0015f - Vector3.Dot(centre, front));
                var rect = new Rect(i * 0.25f, 0f, 0.25f, 1f);
                string name = $"{Prefix}Socket_{IconNames[i]}";
                meshes.Add(Place(cabinet, name, centre, front, SocketQuad, rect, socketMat, true));
                shape.gameObject.SetActive(false);
                hole.gameObject.SetActive(false);
                sb.AppendLine($"socket {OldShapes[i]} → {IconNames[i]} at {centre:F4}");
            }

            AssetDatabase.CreateAsset(meshes[0], MeshPath);
            for (int i = 1; i < meshes.Count; i++) AssetDatabase.AddObjectToAsset(meshes[i], MeshPath);
            AssetDatabase.SaveAssets();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            sb.AppendLine($"{meshes.Count}/20 icons placed; scene saved");
            Debug.Log("[WireIcons]\n" + sb);
            return sb.ToString();
        }

        // ------------------------------------------------------------------ icons

        static List<Op> Build(Icon icon)
        {
            var ops = new List<Op>();
            switch (icon)
            {
                case Icon.DogTag:
                {
                    // One tag tilted 15°, punched hole, a ball chain arc threaded through it ending in beads.
                    var c = new Vector2(0.06f, -0.24f);
                    const float tilt = -15f;
                    Vector2 hole = c + Rot(new Vector2(0f, 0.36f), tilt);
                    var cc = new Vector2(-0.02f, 0.52f);
                    float cr = (hole - cc).magnitude;
                    float ha = Mathf.Atan2(hole.y - cc.y, hole.x - cc.x) * Mathf.Rad2Deg;
                    ops.Add(Layer(p => RBox(p, c, new Vector2(0.36f, 0.54f), 0.2f, tilt)));
                    ops.Add(new Op { kind = Kind.Hole, sdf = p => Circle(p, hole, 0.07f) });
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, interior = true,
                        stroke = (p, w) => Mathf.Abs((p - hole).magnitude - 0.07f - w) - w
                    });
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, strokeScale = 1.2f,
                        stroke = (p, w) =>
                        {
                            float d = Arc(p, cc, cr, 22f, 360f + ha, w);
                            for (int b = 0; b < 3; b++)
                                d = Mathf.Min(d, Circle(p, cc + cr * Dir(6f - b * 15f), w * 1.35f));
                            return d;
                        }
                    });
                    break;
                }
                case Icon.Medal:
                {
                    // Trapezoid ribbon with one stripe, plain disc with one inner ring (no star: the star is its own icon).
                    Vector2[] ribbon =
                    {
                        new Vector2(-0.50f, 0.94f), new Vector2(0.50f, 0.94f),
                        new Vector2(0.30f, 0.0f), new Vector2(-0.30f, 0.0f)
                    };
                    var disc = new Vector2(0f, -0.46f);
                    ops.Add(Layer(p => Poly(p, ribbon), 0.82f));
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, interior = true,
                        stroke = (p, w) => Segment(p, new Vector2(0f, 0.84f), new Vector2(0f, 0.08f), w)
                    });
                    ops.Add(Layer(p => Circle(p, disc, 0.47f)));
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, interior = true,
                        stroke = (p, w) => Mathf.Abs((p - disc).magnitude - 0.27f) - w
                    });
                    break;
                }
                case Icon.Star:
                {
                    // Fat five-point star; on the sockets the Soviet facet ridges, plain on the card.
                    var c = new Vector2(0f, -0.05f);
                    Vector2[] pts = StarPoints(c, 0.98f, 0.98f * 0.47f);
                    ops.Add(Layer(p => Poly(p, pts)));
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, socketOnly = true, strokeScale = 0.8f,
                        stroke = (p, w) =>
                        {
                            float d = float.MaxValue;
                            for (int k = 0; k < 10; k += 2) d = Mathf.Min(d, Segment(p, c, pts[k], w));
                            return d;
                        }
                    });
                    break;
                }
                case Icon.Boot:
                {
                    // Side view, toe to the right: the only wide, L-shaped mass. Thick sole and one cuff line.
                    Vector2[] upper =
                    {
                        new Vector2(-0.52f, 0.80f), new Vector2(0.06f, 0.80f), new Vector2(0.10f, 0.14f),
                        new Vector2(0.30f, 0.01f), new Vector2(0.58f, -0.11f), new Vector2(0.80f, -0.24f),
                        new Vector2(0.92f, -0.40f), new Vector2(0.92f, -0.56f), new Vector2(-0.62f, -0.56f),
                        new Vector2(-0.65f, -0.24f), new Vector2(-0.56f, 0.20f)
                    };
                    ops.Add(Layer(p => Poly(p, upper)));
                    ops.Add(new Op
                    {
                        kind = Kind.Ink, interior = true,
                        stroke = (p, w) => Segment(p, new Vector2(-0.56f, 0.58f), new Vector2(0.12f, 0.58f), w),
                        clip = p => Poly(p, upper)
                    });
                    ops.Add(Layer(p => RBox(p, new Vector2(0.15f, -0.68f), new Vector2(0.80f, 0.13f), 0.06f, 0f), 0.6f));
                    break;
                }
            }
            return ops;
        }

        static Op Layer(Sdf sdf, float shade = 1f) => new Op { kind = Kind.Layer, sdf = sdf, shade = shade };

        // ------------------------------------------------------------------ card print

        /// <summary>Print colours: dark fills lifted to charcoal, whites cooled so they read brighter than the warm
        /// paper, orange lifted so it stays apart from purple in greyscale.</summary>
        static Color PrintColour(Color c)
        {
            float lum = Lum(c);
            if (lum < 0.15f) return new Color(0.16f, 0.155f, 0.15f);
            if (lum > 0.5f) return new Color(0.80f, 0.80f, 0.77f);
            if (c.r > 0.45f && c.g < 0.4f && c.b < 0.2f) return new Color(0.68f, 0.34f, 0.09f);
            return c;
        }

        static void RenderCardCell(List<Op> ops, Color fill, Color[] dst, int stride, int ox, int oy, int seed)
        {
            bool dark = Lum(fill) < 0.25f;
            float px = 2f / (Cell * IconSpan);
            for (int y = 0; y < Cell; y++)
                for (int x = 0; x < Cell; x++)
                {
                    var p = new Vector2(((x + 0.5f) / Cell * 2f - 1f) / IconSpan, ((y + 0.5f) / Cell * 2f - 1f) / IconSpan);
                    Vector2 pf = p - Misregister;

                    // Fill plate (shifted), then knock-outs (paper) and ink plate (aligned).
                    Color fc = Color.clear;
                    float fa = 0f, ia = 0f, knock = 0f;
                    foreach (Op op in ops)
                    {
                        switch (op.kind)
                        {
                            case Kind.Layer:
                            {
                                float c = Cov(op.sdf(pf), px);
                                fc = fill * (op.shade * c) + fc * (1f - c);   // premultiplied
                                fa = c + fa * (1f - c);
                                float d = op.sdf(p);
                                float under = Cov(d, px);
                                ia *= 1f - under;
                                knock *= 1f - under;
                                ia = Over(ia, Cov(Mathf.Abs(d) - CardOutline, px));
                                if (dark)
                                    knock = Over(knock, Cov(Mathf.Abs(d + CardOutline + CardGap * 0.5f) - CardGap * 0.5f, px));
                                break;
                            }
                            case Kind.Hole:
                            {
                                float c = Cov(op.sdf(p), px);
                                knock = Over(knock, c);
                                ia *= 1f - c;
                                break;
                            }
                            case Kind.Ink:
                            {
                                if (op.socketOnly) break;
                                float d = op.stroke(p, CardDetail * op.strokeScale);
                                if (op.clip != null) d = Mathf.Max(d, op.clip(p));
                                float c = Cov(d, px);
                                if (op.interior && dark) knock = Over(knock, c);
                                else ia = Over(ia, c);
                                break;
                            }
                        }
                    }

                    if (fa > 1e-4f) fc /= fa;
                    // Wear: blotchy, keeps at least ~80 % of the fill; the ink wears a little too.
                    float wear = Noise(p * 3.2f, seed) * 0.65f + Noise(p * 9f, seed + 7) * 0.35f;
                    fa *= (1f - knock) * Mathf.Lerp(1f, 0.45f, Smooth(0.60f, 0.78f, wear));
                    float inkWear = Noise(p * 6f, seed + 13);
                    ia *= InkAlpha * Mathf.Lerp(1f, 0.7f, Smooth(0.68f, 0.85f, inkWear));
                    // Paper tooth: a fine grain on both plates.
                    float grain = 0.92f + 0.08f * Noise(p * 40f, seed + 3);
                    fa *= grain;

                    float a = ia + fa * (1f - ia);
                    Color col = a > 1e-4f ? (Ink * ia + fc * (fa * (1f - ia))) / a : Ink;
                    col.a = a;
                    dst[(oy + y) * stride + ox + x] = col;
                }
        }

        // ------------------------------------------------------------------ socket badge

        static void RenderSocketCell(List<Op> ops, Color[] alb, Color[] nrm, Color[] msk, int stride, int ox, int oy, int seed)
        {
            float px = 2f / (Cell * IconSpan);
            var height = new float[Cell * Cell];
            var brass = new float[Cell * Cell];
            var alpha = new float[Cell * Cell];
            for (int y = 0; y < Cell; y++)
                for (int x = 0; x < Cell; x++)
                {
                    var p = new Vector2(((x + 0.5f) / Cell * 2f - 1f) / IconSpan, ((y + 0.5f) / Cell * 2f - 1f) / IconSpan);
                    float h = 0f, b = 1f, a = 0f;
                    foreach (Op op in ops)
                    {
                        switch (op.kind)
                        {
                            case Kind.Layer:
                            {
                                float d = op.sdf(p);
                                float c = Cov(d, px);
                                h = Mathf.Lerp(h, 0f, c);
                                b = Mathf.Lerp(b, 0f, c);
                                a = Over(a, c);
                                float rc = Cov(Mathf.Abs(d) - SocketRim, px);
                                float prof = Mathf.Clamp01(1f - Mathf.Abs(d) / SocketRim);
                                h = Mathf.Lerp(h, 1f - (1f - prof) * (1f - prof), rc);
                                b = Mathf.Lerp(b, 1f, rc);
                                a = Over(a, rc);
                                break;
                            }
                            case Kind.Hole:
                            {
                                float c = Cov(op.sdf(p), px);
                                h = Mathf.Lerp(h, -0.35f, c);
                                b = Mathf.Lerp(b, 0f, c);
                                break;
                            }
                            case Kind.Ink:
                            {
                                float w = SocketDetail * op.strokeScale;
                                float d = op.stroke(p, w);
                                if (op.clip != null) d = Mathf.Max(d, op.clip(p));
                                float c = Cov(d, px);
                                float prof = Mathf.Clamp01(-d / w);
                                float rh = 0.8f * (1f - (1f - prof) * (1f - prof));
                                h = Mathf.Lerp(h, Mathf.Max(rh, h * b), c);
                                b = Mathf.Lerp(b, 1f, c);
                                a = Over(a, c);
                                break;
                            }
                        }
                    }
                    int i = y * Cell + x;
                    height[i] = h;
                    brass[i] = b;
                    alpha[i] = a;
                }

            // Height in pixels for the normal map: the rim stands about 1 mm proud (≈ 7 px at this size).
            const float heightPx = 6.5f;
            for (int y = 0; y < Cell; y++)
                for (int x = 0; x < Cell; x++)
                {
                    int i = y * Cell + x;
                    float hl = height[y * Cell + Mathf.Max(x - 1, 0)], hr = height[y * Cell + Mathf.Min(x + 1, Cell - 1)];
                    float hd = height[Mathf.Max(y - 1, 0) * Cell + x], hu = height[Mathf.Min(y + 1, Cell - 1) * Cell + x];
                    var n = new Vector3(-(hr - hl) * 0.5f * heightPx, -(hu - hd) * 0.5f * heightPx, 1f).normalized;

                    var p = new Vector2(x / (float)Cell, y / (float)Cell);
                    float mottle = 0.88f + 0.24f * Noise(p * 24f, seed);
                    float h = Mathf.Clamp01(height[i]);
                    // Raised edges polished bright, the low parts of the brass tarnished.
                    Color brassCol = Color.Lerp(BrassTarnish, BrassBright, Mathf.Pow(h, 0.7f)) * mottle;
                    // Enamel darkens a little next to the rim (soft occlusion from the recess).
                    Color enamel = Enamel * (0.8f + 0.2f * Noise(p * 30f, seed + 5));
                    Color col = Color.Lerp(enamel, brassCol, brass[i]);
                    col.a = alpha[i];

                    int o = (oy + y) * stride + ox + x;
                    alb[o] = alpha[i] > 0.01f ? col : new Color(BrassTarnish.r, BrassTarnish.g, BrassTarnish.b, 0f);
                    nrm[o] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                    float smooth = Mathf.Lerp(0.55f, 0.30f + 0.40f * h, brass[i]);
                    msk[o] = new Color(Mathf.Lerp(0.05f, 0.85f, brass[i]), 0f, 0f, smooth);
                }
        }

        // ------------------------------------------------------------------ assets and placement

        static void WritePng(string path, Color[] pixels, int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        static void ConfigureTexture(string path, TextureImporterType type, bool srgb, bool alpha)
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = type;
            imp.sRGBTexture = srgb;
            imp.alphaSource = alpha ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            imp.alphaIsTransparency = alpha;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.anisoLevel = 4;
            imp.maxTextureSize = 2048;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
        }

        static Material MakeCardMaterial(Texture2D tex)
        {
            Material m = LoadOrCreate(CardMatPath);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Metallic", 0f);
            m.SetFloat("_Smoothness", 0.04f);
            // Transparent, alpha blended: the paper under the quad shows through the worn print.
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_AlphaClip", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_ReceiveShadows", 1f);
            // Matte print: no specular at all, or URP keeps reflections on the fully transparent parts of the quad
            // ("preserve specular") and every icon shows a pale square on the paper.
            m.SetFloat("_BlendModePreserveSpecular", 0f);
            m.SetFloat("_SpecularHighlights", 0f);
            m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.DisableKeyword("_ALPHAMODULATE_ON");
            m.SetFloat("_CastShadows", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false);
            // Kept out of the depth-normals prepass too, or screen-space AO draws the quad as a pale square.
            m.SetShaderPassEnabled("DepthNormals", false);
            m.SetShaderPassEnabled("MotionVectors", false);
            m.SetShaderPassEnabled("ShadowCaster", false);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material MakeSocketMaterial(Texture2D albedo, Texture2D normal, Texture2D mask)
        {
            Material m = LoadOrCreate(SocketMatPath);
            m.SetTexture("_BaseMap", albedo);
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BumpMap", normal);
            m.SetFloat("_BumpScale", 1f);
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_MetallicGlossMap", mask);
            m.EnableKeyword("_METALLICSPECGLOSSMAP");
            m.SetFloat("_Metallic", 1f);
            m.SetFloat("_Smoothness", 1f);
            m.SetFloat("_Surface", 0f);
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.5f);
            m.SetFloat("_CastShadows", 0f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = (int)RenderQueue.AlphaTest;
            m.SetShaderPassEnabled("ShadowCaster", false);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material LoadOrCreate(string path)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static Mesh Place(Transform parent, string name, Vector3 centre, Vector3 front, float size, Rect uv,
            Material mat, bool socket)
        {
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, front).normalized;
            // The quad's face points along its local -Z: local +Z looks away from the viewer.
            Quaternion rot = Quaternion.LookRotation(-front, up);

            float h = size * 0.5f;
            var mesh = new Mesh { name = name };
            mesh.vertices = new[]
            {
                new Vector3(-h, -h, 0f), new Vector3(-h, h, 0f), new Vector3(h, h, 0f), new Vector3(h, -h, 0f)
            };
            mesh.uv = new[]
            {
                new Vector2(uv.xMin, uv.yMin), new Vector2(uv.xMin, uv.yMax),
                new Vector2(uv.xMax, uv.yMax), new Vector2(uv.xMax, uv.yMin)
            };
            mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            mesh.tangents = new[]
            {
                new Vector4(1, 0, 0, -1), new Vector4(1, 0, 0, -1), new Vector4(1, 0, 0, -1), new Vector4(1, 0, 0, -1)
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(centre, rot);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;
            GameObjectUtility.SetStaticEditorFlags(go, 0);
            return mesh;
        }

        static Vector3 MeshCentre(Transform t) => t.TransformPoint(t.GetComponent<MeshFilter>().sharedMesh.bounds.center);

        /// <summary>Half thickness of a mesh along a world direction.</summary>
        static float Extent(Transform t, Vector3 dir)
        {
            Vector3 local = t.InverseTransformDirection(dir);
            Vector3 e = Vector3.Scale(t.GetComponent<MeshFilter>().sharedMesh.bounds.extents, Abs(t.lossyScale));
            return Mathf.Abs(local.x) * e.x + Mathf.Abs(local.y) * e.y + Mathf.Abs(local.z) * e.z;
        }

        /// <summary>The flat mesh's normal (its thinnest local axis), signed to agree with hint.</summary>
        static Vector3 Front(Transform t, Vector3 hint)
        {
            Vector3 s = t.GetComponent<MeshFilter>().sharedMesh.bounds.size;
            Vector3 axis = s.x <= s.y && s.x <= s.z ? Vector3.right : s.y <= s.z ? Vector3.up : Vector3.forward;
            Vector3 n = t.TransformDirection(axis).normalized;
            return Vector3.Dot(n, hint) >= 0f ? n : -n;
        }

        static Transform FindUnder(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        static Transform FindInScene(string name)
        {
            foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            {
                Transform t = FindUnder(root.transform, name);
                if (t != null) return t;
            }
            return null;
        }

        // ------------------------------------------------------------------ maths

        static float Cov(float d, float px) => Mathf.Clamp01(0.5f - d / px);
        static float Over(float a, float b) => b + a * (1f - b);
        static float Lum(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        static float Smooth(float e0, float e1, float x) { float t = Mathf.Clamp01((x - e0) / (e1 - e0)); return t * t * (3f - 2f * t); }
        static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

        static Vector2 Rot(Vector2 p, float deg)
        {
            float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(c * p.x - s * p.y, s * p.x + c * p.y);
        }

        static Vector2 Dir(float deg) => new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));

        static float Circle(Vector2 p, Vector2 c, float r) => (p - c).magnitude - r;

        static float RBox(Vector2 p, Vector2 c, Vector2 half, float r, float deg)
        {
            Vector2 q = Rot(p - c, -deg);
            var d = new Vector2(Mathf.Abs(q.x) - half.x + r, Mathf.Abs(q.y) - half.y + r);
            return new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude + Mathf.Min(Mathf.Max(d.x, d.y), 0f) - r;
        }

        static float Segment(Vector2 p, Vector2 a, Vector2 b, float hw)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - hw;
        }

        /// <summary>Stroke along a circle arc from a0 to a1 degrees, counter-clockwise, round ends.</summary>
        static float Arc(Vector2 p, Vector2 c, float r, float a0, float a1, float hw)
        {
            Vector2 q = p - c;
            float a = Mathf.Atan2(q.y, q.x) * Mathf.Rad2Deg;
            if (Mathf.Repeat(a - a0, 360f) <= a1 - a0) return Mathf.Abs(q.magnitude - r) - hw;
            return Mathf.Min((p - (c + r * Dir(a0))).magnitude, (p - (c + r * Dir(a1))).magnitude) - hw;
        }

        static float Poly(Vector2 p, Vector2[] v)
        {
            float d = Vector2.Dot(p - v[0], p - v[0]);
            float s = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                Vector2 e = v[j] - v[i], w = p - v[i];
                Vector2 b = w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                d = Mathf.Min(d, Vector2.Dot(b, b));
                bool c1 = p.y >= v[i].y, c2 = p.y < v[j].y, c3 = e.x * w.y > e.y * w.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
            }
            return s * Mathf.Sqrt(d);
        }

        static Vector2[] StarPoints(Vector2 c, float outer, float inner)
        {
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
                pts[i] = c + (i % 2 == 0 ? outer : inner) * Dir(90f + i * 36f);
            return pts;
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
            }
        }

        /// <summary>Smooth value noise in [0, 1].</summary>
        static float Noise(Vector2 p, int seed)
        {
            int x0 = Mathf.FloorToInt(p.x), y0 = Mathf.FloorToInt(p.y);
            float fx = p.x - x0, fy = p.y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash(x0, y0, seed), b = Hash(x0 + 1, y0, seed);
            float c = Hash(x0, y0 + 1, seed), d = Hash(x0 + 1, y0 + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }
    }
}
