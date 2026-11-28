// Sea floor life for the ocean map rebuild (2026-11-28, user decisions in MAIN_GDD › Kabin ve görüş):
// - seagrass meadows on the sand of the passages and clearings (short blades, sway, bend away from the hull),
// - kelp groves standing across the passages so the submarine sometimes drives through them (tall strands, same
//   sway and hull push in the shader: purely visual, no collision, nothing networked),
// - glowing corals at the foot of the canyon walls (bamboo coral, tube clusters, sea fans; cold cyan / green glow)
//   spaced so the way ahead is always dotted with light, with a few small real lights among them.
// Everything sits on the sand by the same height function the seabed tiles use (nothing floats), under the
// "Flora" group, which the submarine's collision skips (SubmarineDrive.collisionSkipGroups).
// Look: low poly, flat facets, few colours (PS1 / retro), as the rest of the world.
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        public const string FloraGroup = "Flora";

        // Hull capsule in world space (the submarine never moves; the world moves round it). Measured from the
        // submarine's renderers: z -9.9 … 6.3, keel at y -1.6, hull radius about 3 m.
        static readonly Vector4 HullA = new Vector4(0f, 1.4f, -7.4f, 0f), HullB = new Vector4(0f, 1.4f, 3.6f, 0f);

        static Material FloraMaterial(string name, Color baseColor, float swayAmp, float swaySpeed, float bendReach)
        {
            return LitMaterial(name, baseColor, m =>
            {
                m.SetFloat("_Wrap", 0.6f); m.SetFloat("_AmbientStrength", AmbientWorld * 1.15f);
                m.SetFloat("_Cull", (float)CullMode.Off); m.SetFloat("_TwoSided", 1f);
                Keyword(m, "_SWAY", "_Sway", true);
                m.SetFloat("_SwayAmp", swayAmp); m.SetFloat("_SwaySpeed", swaySpeed);
                m.SetVector("_HullA", HullA); m.SetVector("_HullB", HullB);
                m.SetVector("_HullRadius", new Vector4(3.0f, bendReach, 0f, 0f));
                m.SetVector("_SnapRes", SnapRes);
                m.enableInstancing = true;
            });
        }

        static Material CoralMaterial(string name, Color glow)
        {
            return LitMaterial(name, new Color(1f, 1f, 1f), m =>
            {
                m.SetFloat("_Wrap", 0.45f); m.SetFloat("_AmbientStrength", AmbientWorld * 1.3f);
                m.SetFloat("_Cull", (float)CullMode.Off); m.SetFloat("_TwoSided", 1f);   // generated twigs: either winding
                m.SetColor("_EmissionColor", glow);
                m.SetFloat("_EmissionMask", 1f); m.SetFloat("_GlowBreath", 0.45f); m.SetFloat("_GlowBreathSpeed", 0.7f);
                m.SetVector("_SnapRes", SnapRes);
                m.enableInstancing = true;
            });
        }

        static void BuildFlora(Transform flora, CanyonMapData map, System.Random rng)
        {
            Material grassMat = FloraMaterial("M_Env_Seagrass", new Color(1f, 1f, 1f), 0.14f, 1.1f, 1.6f);
            Material kelpMat = FloraMaterial("M_Env_Kelp", new Color(1f, 1f, 1f), 0.55f, 0.45f, 3.2f);
            Material coralCyan = CoralMaterial("M_Env_CoralCyan", new Color(0.10f, 0.85f, 1.00f) * 3.4f);
            Material coralGreen = CoralMaterial("M_Env_CoralGreen", new Color(0.25f, 1.00f, 0.55f) * 3.0f);

            Transform meadows = Child(flora, "Seagrass");
            Transform groves = Child(flora, "Kelp");
            Transform corals = Child(flora, "Corals");
            Transform lights = Child(flora, "Coral_Lights");

            // ---- seagrass: blade variants drawn instanced (ScatterField) per 20 m cell, only where a slow noise says
            // "meadow" (2026-11-28: baked meshes made the asset ~500 MB; only the placements are stored now)
            var bladeMeshes = new Mesh[12];
            var vr = new System.Random(377);
            for (int v = 0; v < bladeMeshes.Length; v++)
            {
                var vb = new MeshBits();
                AddBlade(vb, vr, Vector3.zero, 0.6f + 1.5f * v / (bladeMeshes.Length - 1f), Rand(vr, 0.11f, 0.2f), 3,
                         Color.Lerp(new Color(0.34f, 0.46f, 0.18f), new Color(0.56f, 0.60f, 0.24f), (float)vr.NextDouble()));
                bladeMeshes[v] = Save(vb.ToMesh(), "Seagrass_Blade_" + v);
            }
            int blades = 0, cells = 0;
            const float cell = 20f;
            for (float cz = Mathf.Floor(map.boundsMin.y / cell) * cell; cz < map.boundsMax.y; cz += cell)
                for (float cx = Mathf.Floor(map.boundsMin.x / cell) * cell; cx < map.boundsMax.x; cx += cell)
                {
                    var centre = new Vector2(cx + cell * 0.5f, cz + cell * 0.5f);
                    if (map.SignedDistance(centre) > cell * 0.75f || OceanFall(map, centre.x, centre.y) > 12f) continue;   // none down the ocean slope
                    var place = new List<Vector4>(); var size = new List<Vector4>();
                    // clumps: a centre, then blades scattered close round it (meadows read as tufts, not stubble)
                    for (int clump = 0; clump < 26; clump++)
                    {
                        var cc = new Vector2(cx + Rand(rng, 0f, cell), cz + Rand(rng, 0f, cell));
                        float meadow = Fbm(new Vector3(cc.x * 0.045f, 3.1f, cc.y * 0.045f), 311);
                        if (meadow < 0.46f) continue;
                        float k = Mathf.InverseLerp(0.46f, 0.72f, meadow);
                        int count = rng.Next(8, 14 + Mathf.RoundToInt(18 * k));
                        float spread = Rand(rng, 0.5f, 1.4f);
                        for (int i = 0; i < count; i++)
                        {
                            var p = cc + new Vector2(Rand(rng, -1f, 1f), Rand(rng, -1f, 1f)) * spread;
                            if (map.SignedDistance(p) > -1.2f) continue;                 // not against the rock
                            // sunk 0.3 m: the faceted sand and the start floor differ by up to 0.2 m
                            int variant = Mathf.Clamp(Mathf.RoundToInt((float)rng.NextDouble() * (3f + 8f * k)), 0, bladeMeshes.Length - 1);
                            float sc = Rand(rng, 0.85f, 1.2f);
                            place.Add(new Vector4(p.x - centre.x, FloorHeight(map, p.x, p.y) - 0.3f, p.y - centre.y, Rand(rng, 0f, 360f)));
                            size.Add(new Vector4(sc, sc, sc, variant));
                            blades++;
                        }
                    }
                    if (place.Count == 0) continue;
                    var field = new GameObject("Meadow_" + cx + "_" + cz).AddComponent<ScatterField>();
                    field.transform.SetParent(meadows, false);
                    field.transform.localPosition = new Vector3(centre.x, 0f, centre.y);
                    field.meshes = bladeMeshes; field.material = grassMat; field.cullDistance = 125f;
                    field.placements = place.ToArray(); field.sizes = size.ToArray();
                    cells++;
                }

            // ---- kelp groves: across the passages every 70–110 m, and one or two in each clearing
            int strands = 0, groveCount = 0;
            void Grove(Vector2 c, float radius, int count, string name)
            {
                var b = new MeshBits();
                for (int i = 0; i < count; i++)
                {
                    float a = Rand(rng, 0f, Mathf.PI * 2f), r = Mathf.Sqrt((float)rng.NextDouble()) * radius;
                    var p = c + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                    if (map.SignedDistance(p) > -1.5f) continue;
                    AddKelp(b, rng, new Vector3(p.x, FloorHeight(map, p.x, p.y) - 0.15f, p.y), Rand(rng, 6.5f, 11f));
                    strands++;
                }
                if (b.Empty) return;
                AddRenderer(groves, name, Save(b.ToMesh(), name), kelpMat, Vector3.zero, 0f, ShadowCastingMode.Off);
                groveCount++;
            }
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                float length = (e.points.Length - 1) * 2f;
                for (float s = Rand(rng, 25f, 55f); s < length - 20f; s += Rand(rng, 70f, 110f))
                {
                    int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, e.points.Length - 1);
                    Grove(e.points[i], Mathf.Min(e.half * 0.8f, 9f), rng.Next(16, 26), "Grove_" + ei + "_" + Mathf.RoundToInt(s));
                }
            }
            foreach (CanyonMapData.Node n in map.nodes)
            {
                if (n.kind != CanyonMapData.NodeKind.Clearing) continue;
                int g = rng.Next(1, 3);
                for (int k = 0; k < g; k++)
                {
                    float a = Rand(rng, 0f, Mathf.PI * 2f);
                    Grove(n.pos + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * n.radius * Rand(rng, 0.2f, 0.55f), 8f, rng.Next(14, 22), "Grove_" + n.id + "_" + k);
                }
            }

            // ---- glowing corals: coral variants, then spots along the wall feet of every passage and clearing
            var bamboo = new List<Mesh>(); var tubes = new List<Mesh>(); var fans = new List<Mesh>();
            for (int i = 0; i < 5; i++) bamboo.Add(Save(BuildBambooCoral(new System.Random(700 + i)), "Coral_Bamboo_" + i));
            for (int i = 0; i < 4; i++) tubes.Add(Save(BuildTubeCoral(new System.Random(720 + i)), "Coral_Tubes_" + i));
            for (int i = 0; i < 4; i++) fans.Add(Save(BuildFanCoral(new System.Random(740 + i)), "Coral_Fan_" + i));
            int coralCount = 0, lightCount = 0, spot = 0;
            float sinceLight = 0f;
            // Corals are drawn instanced (ScatterField) per 40 m cell and glow colour: only placements are stored.
            var coralVariants = new List<Mesh>();
            coralVariants.AddRange(bamboo); coralVariants.AddRange(tubes); coralVariants.AddRange(fans);
            var coralChunks = new Dictionary<(int, int, bool), (List<Vector4> place, List<Vector4> size)>();
            void AddCoral(Mesh m, Vector3 pos, float yaw, float scale, bool green, Vector2 at)
            {
                var key = (Mathf.FloorToInt(at.x / 40f), Mathf.FloorToInt(at.y / 40f), green);
                if (!coralChunks.TryGetValue(key, out var lists)) coralChunks[key] = lists = (new List<Vector4>(), new List<Vector4>());
                Vector2 c = new Vector2((key.Item1 + 0.5f) * 40f, (key.Item2 + 0.5f) * 40f);
                lists.place.Add(new Vector4(pos.x - c.x, pos.y, pos.z - c.y, yaw));
                lists.size.Add(new Vector4(scale, scale, scale, coralVariants.IndexOf(m)));
            }
            void CoralSpot(Vector2 p, Vector2 towardWall, bool allowLight)
            {
                Vector2 side = new Vector2(towardWall.y, -towardWall.x);
                int n = rng.Next(2, 5);
                for (int k = 0; k < n; k++)
                {
                    Vector2 q = p + side * Rand(rng, -1.6f, 1.6f) + towardWall * Rand(rng, -0.6f, 0.6f);
                    if (map.SignedDistance(q) > -0.4f || OceanFall(map, q.x, q.y) > 0.5f) continue;   // against the rock, never out in the open ocean
                    double roll = rng.NextDouble();
                    Mesh m = roll < 0.45 ? bamboo[rng.Next(bamboo.Count)] : roll < 0.8 ? tubes[rng.Next(tubes.Count)] : fans[rng.Next(fans.Count)];
                    float scale = roll < 0.45 ? Rand(rng, 1.4f, 2.4f) : roll < 0.8 ? Rand(rng, 1.3f, 2.2f) : Rand(rng, 1.5f, 2.6f);
                    float yaw = roll >= 0.8 ? Mathf.Atan2(towardWall.x, towardWall.y) * Mathf.Rad2Deg + 90f + Rand(rng, -25f, 25f) : Rand(rng, 0f, 360f);
                    AddCoral(m, new Vector3(q.x, FloorHeight(map, q.x, q.y) - 0.12f * scale, q.y), yaw, scale, spot % 3 == 2, q);
                    coralCount++;
                }
                if (allowLight && sinceLight >= 26f)
                {
                    sinceLight = 0f;
                    var l = new GameObject("Coral_Light_" + (lightCount++).ToString("000")).AddComponent<Light>();
                    l.transform.SetParent(lights, false);
                    Vector2 lp = p - towardWall * 1.2f;
                    l.transform.localPosition = new Vector3(lp.x, FloorHeight(map, lp.x, lp.y) + 1.6f, lp.y);
                    l.type = LightType.Point;
                    l.color = (spot % 3 == 2) ? new Color(0.35f, 1f, 0.6f) : new Color(0.25f, 0.85f, 1f);
                    l.intensity = 1.6f; l.range = 11f; l.shadows = LightShadows.None;
                    l.lightmapBakeType = LightmapBakeType.Realtime;
                    l.gameObject.AddComponent<UniversalAdditionalLightData>();
                }
                spot++;
            }
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                float length = (e.points.Length - 1) * 2f;
                int sideFlip = rng.Next(2) * 2 - 1;
                for (float s = Rand(rng, 3f, 8f); s < length; )
                {
                    float step = Rand(rng, 5f, 9f);
                    int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, e.points.Length - 2);
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    Vector2 nrm = new Vector2(t.y, -t.x) * sideFlip;
                    CoralSpot(e.points[i] + nrm * (e.half - Rand(rng, 1.2f, 2.6f)), nrm, true);
                    sideFlip = -sideFlip;
                    s += step; sinceLight += step;
                }
            }
            foreach (CanyonMapData.Node n in map.nodes)
            {
                if (n.kind != CanyonMapData.NodeKind.Clearing) continue;   // no corals out in the open ocean
                float circ = 2f * Mathf.PI * n.radius;
                for (float s = 0f; s < circ; s += Rand(rng, 7f, 12f))
                {
                    float a = s / n.radius;
                    var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    sinceLight += 9f;
                    CoralSpot(n.pos + dir * (n.radius - Rand(rng, 1.5f, 3f)), dir, true);
                }
            }
            foreach (var kv in coralChunks)
            {
                var field = new GameObject("Corals_" + kv.Key.Item1 + "_" + kv.Key.Item2 + (kv.Key.Item3 ? "_G" : "_C")).AddComponent<ScatterField>();
                field.transform.SetParent(corals, false);
                field.transform.localPosition = new Vector3((kv.Key.Item1 + 0.5f) * 40f, 0f, (kv.Key.Item2 + 0.5f) * 40f);
                field.meshes = coralVariants.ToArray(); field.material = kv.Key.Item3 ? coralGreen : coralCyan; field.cullDistance = 140f;
                field.placements = kv.Value.place.ToArray(); field.sizes = kv.Value.size.ToArray();
            }
            Debug.Log($"[UnderwaterWorldBuilder] flora: {blades} seagrass blades in {cells} meadows, {strands} kelp strands in {groveCount} groves, {coralCount} corals in {coralChunks.Count} chunks, {lightCount} coral lights");
        }

        static Transform Child(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        // ------------------------------------------------------------------ combined meshes with vertex colour
        // Vertex colour alpha carries the bend weight (seaweed) or the glow mask (corals).
        sealed class MeshBits
        {
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<Color> c = new List<Color>();
            public readonly List<int> t = new List<int>();
            public bool Empty => t.Count == 0;

            /// <summary>One flat-shaded triangle (own vertices, facet normal).</summary>
            public void Tri(Vector3 a, Vector3 b, Vector3 d, Color ca, Color cb, Color cd)
            {
                Vector3 nrm = Vector3.Cross(b - a, d - a).normalized;
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(d);
                n.Add(nrm); n.Add(nrm); n.Add(nrm);
                c.Add(ca); c.Add(cb); c.Add(cd);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
            }

            public void Quad(Vector3 a, Vector3 b, Vector3 cc, Vector3 d, Color ca, Color cb, Color c2, Color cd)
            {
                Tri(a, cc, b, ca, c2, cb);
                Tri(b, cc, d, cb, c2, cd);
            }

            public Mesh ToMesh()
            {
                var m = new Mesh { indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                m.SetVertices(v); m.SetNormals(n); m.SetColors(c); m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        static Color WithA(Color c, float a) { c.a = a; return c; }

        /// <summary>A grass blade: a tapering, leaning strip of <paramref name="segs"/> segments; alpha 0 at the root, 1 at the tip.</summary>
        static void AddBlade(MeshBits b, System.Random rng, Vector3 root, float height, float width, int segs, Color col)
        {
            float yaw = Rand(rng, 0f, Mathf.PI * 2f);
            var side = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
            var lean = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)) * Rand(rng, 0.1f, 0.45f) * height;
            Vector3 prevL = root - side * width * 0.5f, prevR = root + side * width * 0.5f;
            float prevT = 0f;
            Color dark = col * 0.6f; dark.a = 0f;
            for (int s = 1; s <= segs; s++)
            {
                float u = s / (float)segs;
                Vector3 c = root + Vector3.up * height * u + lean * u * u;
                float w = width * (1f - u * 0.85f);
                Vector3 l = c - side * w * 0.5f, r = c + side * w * 0.5f;
                Color a0 = WithA(Color.Lerp(dark, col, prevT), prevT), a1 = WithA(Color.Lerp(dark, col, u), u);
                if (s == segs)
                    b.Tri(prevL, c, prevR, a0, a1, a0);
                else
                    b.Quad(prevL, prevR, l, r, a0, a0, a1, a1);
                prevL = l; prevR = r; prevT = u;
            }
        }

        /// <summary>A kelp strand: a slowly twisting stem ribbon with a leaf every metre or so; alpha = share of the height.</summary>
        static void AddKelp(MeshBits b, System.Random rng, Vector3 root, float height)
        {
            int segs = Mathf.Clamp(Mathf.RoundToInt(height / 0.8f), 6, 16);
            float twist = Rand(rng, 0f, Mathf.PI * 2f), twistRate = Rand(rng, -0.25f, 0.25f);
            var drift = new Vector3(Rand(rng, -1f, 1f), 0f, Rand(rng, -1f, 1f)) * 0.12f * height;
            Color stem = Color.Lerp(new Color(0.42f, 0.38f, 0.16f), new Color(0.52f, 0.50f, 0.20f), (float)rng.NextDouble());
            Color leaf = Color.Lerp(stem, new Color(0.62f, 0.58f, 0.24f), 0.5f);
            Vector3 Centre(float u) => root + Vector3.up * height * u + drift * u * u;
            Vector3 Side(float u) { float a = twist + twistRate * height * u; return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); }
            for (int s = 0; s < segs; s++)
            {
                float u0 = s / (float)segs, u1 = (s + 1) / (float)segs;
                float w0 = 0.10f + 0.06f * Mathf.Sin(u0 * Mathf.PI), w1 = 0.10f + 0.06f * Mathf.Sin(u1 * Mathf.PI);
                Vector3 c0 = Centre(u0), c1 = Centre(u1), s0 = Side(u0), s1 = Side(u1);
                b.Quad(c0 - s0 * w0, c0 + s0 * w0, c1 - s1 * w1, c1 + s1 * w1, WithA(stem, u0), WithA(stem, u0), WithA(stem, u1), WithA(stem, u1));
                if (s > 0 && s < segs - 1)
                {
                    // a leaf: a long, narrow, slightly drooping blade off the stem, alternating sides
                    float dir = (s % 2 == 0) ? 1f : -1f;
                    Vector3 sideDir = s1 * dir;
                    float len = Rand(rng, 0.9f, 1.7f), wid = Rand(rng, 0.26f, 0.42f);
                    Vector3 basePt = c1;
                    Vector3 tip = basePt + sideDir * len + Vector3.up * len * 0.25f;
                    Vector3 across = Vector3.Cross(sideDir, Vector3.up).normalized * wid * 0.5f;
                    Vector3 mid = (basePt + tip) * 0.5f + Vector3.down * 0.05f;
                    Color cl = WithA(leaf, u1);
                    b.Tri(basePt, mid + across, mid - across, cl, cl, cl);
                    b.Tri(mid - across, mid + across, tip, cl, cl, cl);
                }
            }
        }

        // ------------------------------------------------------------------ coral variants (local, root at origin)

        /// <summary>A thin square prism from a to b (faceted twig); the glow mask runs from alpha0 at a to alpha1 at b.</summary>
        static void Twig(MeshBits b, Vector3 a, Vector3 tip, float ra, float rb, Color ca, Color cb)
        {
            Vector3 axis = (tip - a).normalized;
            Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            Vector3 w = Vector3.Cross(axis, u);
            Vector3[] ring = { u, w, -u, -w };
            for (int i = 0; i < 4; i++)
            {
                Vector3 d0 = ring[i], d1 = ring[(i + 1) % 4];
                b.Quad(a + d0 * ra, a + d1 * ra, tip + d0 * rb, tip + d1 * rb, ca, ca, cb, cb);
            }
            b.Tri(tip + ring[0] * rb, tip + ring[1] * rb, tip + ring[2] * rb, cb, cb, cb);
            b.Tri(tip + ring[0] * rb, tip + ring[2] * rb, tip + ring[3] * rb, cb, cb, cb);
        }

        /// <summary>Bamboo coral: a pale jointed stalk with a few upward branches; their last quarter glows.</summary>
        static Mesh BuildBambooCoral(System.Random rng)
        {
            var b = new MeshBits();
            Color bone = new Color(0.78f, 0.74f, 0.62f), joint = new Color(0.35f, 0.30f, 0.26f);
            void Branch(Vector3 from, Vector3 dir, float len, float r, int depth)
            {
                int segs = 3;
                Vector3 p = from;
                for (int s = 0; s < segs; s++)
                {
                    float u0 = s / (float)segs, u1 = (s + 1) / (float)segs;
                    dir = (dir + new Vector3(Rand(rng, -0.25f, 0.25f), 0.15f, Rand(rng, -0.25f, 0.25f))).normalized;
                    Vector3 q = p + dir * len / segs;
                    float g0 = depth == 0 ? 0f : Mathf.InverseLerp(0.6f, 1f, u0), g1 = depth == 0 ? 0f : Mathf.InverseLerp(0.6f, 1f, u1);
                    Color c0 = WithA(s % 2 == 0 ? bone : Color.Lerp(bone, joint, 0.5f), g0), c1 = WithA(bone, g1);
                    Twig(b, p, q, r * (1f - u0 * 0.5f), r * (1f - u1 * 0.5f), c0, c1);
                    if (depth < 2 && s >= 1 && rng.NextDouble() < 0.8)
                        Branch(q, (dir + new Vector3(Rand(rng, -1f, 1f), 0.4f, Rand(rng, -1f, 1f))).normalized, len * 0.6f, r * 0.6f, depth + 1);
                    p = q;
                }
            }
            Branch(Vector3.zero, Vector3.up, Rand(rng, 1.2f, 1.9f), 0.05f, 0);
            for (int k = 0; k < 2; k++)
                Branch(new Vector3(0f, 0.3f, 0f), (Vector3.up + new Vector3(Rand(rng, -0.7f, 0.7f), 0f, Rand(rng, -0.7f, 0.7f))).normalized, Rand(rng, 0.7f, 1.1f), 0.035f, 1);
            return b.ToMesh();
        }

        /// <summary>A cluster of stubby tube sponges/corals on a small rock; their rims glow.</summary>
        static Mesh BuildTubeCoral(System.Random rng)
        {
            var b = new MeshBits();
            Color body = Color.Lerp(new Color(0.48f, 0.30f, 0.24f), new Color(0.55f, 0.46f, 0.30f), (float)rng.NextDouble());
            Color rock = new Color(0.30f, 0.32f, 0.30f, 0f);
            // the little rock it grows on
            Twig(b, new Vector3(0f, -0.15f, 0f), new Vector3(0f, 0.12f, 0f), 0.45f, 0.28f, rock, rock);
            int n = rng.Next(5, 10);
            for (int i = 0; i < n; i++)
            {
                float a = Rand(rng, 0f, Mathf.PI * 2f), r = Rand(rng, 0f, 0.32f);
                var basePt = new Vector3(Mathf.Sin(a) * r, 0.05f, Mathf.Cos(a) * r);
                var tip = basePt + new Vector3(Rand(rng, -0.12f, 0.12f), Rand(rng, 0.25f, 0.9f), Rand(rng, -0.12f, 0.12f));
                float rad = Rand(rng, 0.05f, 0.11f);
                // six-sided tube with a glowing rim (last 20 %)
                Vector3 axis = (tip - basePt).normalized;
                Vector3 u = Vector3.Cross(axis, Vector3.right).normalized, w = Vector3.Cross(axis, u);
                Vector3 rimStart = Vector3.Lerp(basePt, tip, 0.8f);
                for (int k = 0; k < 6; k++)
                {
                    float a0 = k * Mathf.PI / 3f, a1 = (k + 1) * Mathf.PI / 3f;
                    Vector3 d0 = (u * Mathf.Cos(a0) + w * Mathf.Sin(a0)) * rad, d1 = (u * Mathf.Cos(a1) + w * Mathf.Sin(a1)) * rad;
                    b.Quad(basePt + d0 * 0.8f, basePt + d1 * 0.8f, rimStart + d0, rimStart + d1, WithA(body, 0f), WithA(body, 0f), WithA(body, 0f), WithA(body, 0f));
                    Color glowRim = WithA(Color.Lerp(body, Color.white, 0.4f), 1f);
                    b.Quad(rimStart + d0, rimStart + d1, tip + d0 * 1.15f, tip + d1 * 1.15f, WithA(body, 0.6f), WithA(body, 0.6f), glowRim, glowRim);
                    b.Tri(tip, tip + d1 * 0.6f, tip + d0 * 0.6f, WithA(body * 0.3f, 0.5f), WithA(body * 0.3f, 0.5f), WithA(body * 0.3f, 0.5f));
                }
            }
            return b.ToMesh();
        }

        /// <summary>A sea fan: a flat, open lattice of thin rays in a vertical plane (local XY); the outer edge glows.</summary>
        static Mesh BuildFanCoral(System.Random rng)
        {
            var b = new MeshBits();
            Color c = Color.Lerp(new Color(0.55f, 0.22f, 0.26f), new Color(0.62f, 0.42f, 0.30f), (float)rng.NextDouble());
            int rays = rng.Next(7, 11);
            float spread = Rand(rng, 1.6f, 2.3f), len = Rand(rng, 0.8f, 1.3f);
            var tips = new List<Vector3>();
            for (int i = 0; i < rays; i++)
            {
                float a = -spread * 0.5f + spread * i / (rays - 1);
                var tip = new Vector3(Mathf.Sin(a) * len, 0.15f + Mathf.Cos(a) * len, Rand(rng, -0.05f, 0.05f));
                tips.Add(tip);
                var mid = tip * 0.5f + new Vector3(Rand(rng, -0.06f, 0.06f), 0f, 0f);
                Twig(b, Vector3.zero, mid, 0.03f, 0.022f, WithA(c, 0f), WithA(c, 0.2f));
                Twig(b, mid, tip, 0.022f, 0.014f, WithA(c, 0.2f), WithA(c, 1f));
            }
            // cross threads between neighbouring rays (the fan's net), two rows
            for (int i = 0; i + 1 < tips.Count; i++)
                foreach (float f in new[] { 0.55f, 0.85f })
                    Twig(b, tips[i] * f, tips[i + 1] * f, 0.01f, 0.01f, WithA(c, f * f), WithA(c, f * f));
            return b.ToMesh();
        }
    }
}
