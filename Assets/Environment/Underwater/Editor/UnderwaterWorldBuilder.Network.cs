// The canyon network after the hand-placed start section (2026-11-28, replaces the single 1.3 km corridor):
// a braided maze of passages that split and rejoin, five clearings, three dead ends with turning bulbs and one
// station at the top-right (the only "right place"). Layout from the level-designer pass after the user's drawing:
//   correct route S → J1 → C2 → C4 → J3 → G (≈ 990 m); decoy strand J2 → J4 → C5 → D2; hook C3 → D1; fork J3 → D3.
// Writes Env_CanyonMap.asset (CanyonMapData): the same shapes the submarine is kept inside and the minimap draws.
// Rocks: two wall rows along every passage and around every clearing/bulb, left out wherever they would stand in
// another passage or clearing (so junctions and clearing mouths open up); seabed tiles near the network; sea life.
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        const float SeabedY = -12f;           // the trench floor the start section ends on
        const string MapAssetPath = WorldDir + "/Env_CanyonMap.asset";
        const float StartZ = -38f, NetworkStartZ = 95f;
        // 2026-11-28 (user): same map, a bit more room between the rocks: every passage 5 m wider (2.5 m a side),
        // every clearing, bulb and the station area 2 m more radius.
        const float PassageWiden = 2.5f, ClearingWiden = 2f;

        struct NetNode { public string id; public float x, z; public CanyonMapData.NodeKind kind; public float radius; public NetNode(string id, float x, float z, CanyonMapData.NodeKind k, float r) { this.id = id; this.x = x; this.z = z; kind = k; radius = r; } }
        struct NetEdge { public string a, b; public float half; public float[] via; public NetEdge(string a, string b, float half, params float[] via) { this.a = a; this.b = b; this.half = half; this.via = via; } }

        static readonly NetNode[] NetNodes =
        {
            new NetNode("S",  0,    95,   CanyonMapData.NodeKind.Start, 0),
            new NetNode("J1", 0,    205,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("C1", -100, 335,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("C2", 105,  350,  CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("J2", 0,    480,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("C3", -165, 600,  CanyonMapData.NodeKind.Clearing, 40),
            new NetNode("C4", 140,  620,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("J4", -5,   690,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("C5", -25,  850,  CanyonMapData.NodeKind.Clearing, 42),
            new NetNode("J3", 150,  830,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("D1", -95,  935,  CanyonMapData.NodeKind.DeadEnd, 24),
            new NetNode("D2", 5,    1015, CanyonMapData.NodeKind.DeadEnd, 26),
            new NetNode("D3", 222,  880,  CanyonMapData.NodeKind.DeadEnd, 24),
            new NetNode("G",  210,  995,  CanyonMapData.NodeKind.Station, 38),
        };

        static readonly NetEdge[] NetEdges =
        {
            new NetEdge("S",  "J1", 11, 4, 150),
            new NetEdge("J1", "C1", 10, -50, 250),
            new NetEdge("J1", "C2", 9,  55, 262),
            new NetEdge("C1", "J2", 9,  -40, 395),
            new NetEdge("C2", "J2", 10, 50, 400),
            new NetEdge("C1", "C3", 11, -140, 440, -175, 520),
            new NetEdge("C2", "C4", 8,  150, 440, 160, 530),
            new NetEdge("J2", "J4", 13, -12, 580),
            new NetEdge("C3", "J4", 8,  -85, 635),
            new NetEdge("J4", "C4", 8,  70, 640),
            new NetEdge("J4", "C5", 12, 5, 770),
            new NetEdge("C3", "C5", 9,  -140, 720, -85, 815),
            new NetEdge("C3", "D1", 10, -235, 710, -240, 860, -200, 985, -120, 1005),
            new NetEdge("C5", "D2", 8,  -15, 930, -5, 975),
            new NetEdge("C4", "J3", 9,  175, 700, 165, 770),
            new NetEdge("J3", "D3", 8,  190, 848),
            new NetEdge("J3", "G",  8,  145, 900, 165, 965),
        };
        static readonly string[] CorrectRoute = { "S", "J1", "C2", "C4", "J3", "G" };

        static Vector3 Dir(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); }
        static Vector3 RightOf(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, -Mathf.Sin(r)); }
        static float Rand(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);
        static Vector3 X0Z(Vector2 p, float y = 0f) => new Vector3(p.x, y, p.y);

        /// <summary>The network as map data (also saved as an asset).</summary>
        static CanyonMapData BuildMapData()
        {
            var map = AssetDatabase.LoadAssetAtPath<CanyonMapData>(MapAssetPath);
            if (map == null)
            {
                map = ScriptableObject.CreateInstance<CanyonMapData>();
                AssetDatabase.CreateAsset(map, MapAssetPath);
            }
            var nodes = new List<CanyonMapData.Node>();
            foreach (NetNode n in NetNodes)
                nodes.Add(new CanyonMapData.Node { id = n.id, pos = new Vector2(n.x, n.z), kind = n.kind, radius = n.radius > 0f ? n.radius + ClearingWiden : 0f });

            var edges = new List<CanyonMapData.Edge>();
            // The hand-placed start section is the first passage: straight from the back wall to the network.
            edges.Add(new CanyonMapData.Edge { a = "Start_Back", b = "S", half = 10f, points = CanyonMapData.SmoothLine(new[] { new Vector2(0f, StartZ), new Vector2(0f, NetworkStartZ) }, 2f) });
            foreach (NetEdge e in NetEdges)
            {
                var ctrl = new List<Vector2>();
                NetNode a = System.Array.Find(NetNodes, n => n.id == e.a), b = System.Array.Find(NetNodes, n => n.id == e.b);
                ctrl.Add(new Vector2(a.x, a.z));
                for (int i = 0; i + 1 < e.via.Length; i += 2) ctrl.Add(new Vector2(e.via[i], e.via[i + 1]));
                ctrl.Add(new Vector2(b.x, b.z));
                edges.Add(new CanyonMapData.Edge { a = e.a, b = e.b, half = e.half + PassageWiden, points = CanyonMapData.SmoothLine(ctrl, 2f) });
            }
            // Junctions open up a little more than the widest passage that meets there (no scraping at the corner).
            foreach (CanyonMapData.Node n in nodes)
            {
                if (n.kind != CanyonMapData.NodeKind.Junction) continue;
                float widest = 0f;
                var dirs = new List<Vector2>();
                foreach (CanyonMapData.Edge e in edges)
                {
                    if (e.a != n.id && e.b != n.id) continue;
                    widest = Mathf.Max(widest, e.half);
                    Vector2 away = e.a == n.id ? e.points[Mathf.Min(10, e.points.Length - 1)] : e.points[Mathf.Max(0, e.points.Length - 11)];
                    dirs.Add((away - n.pos).normalized);
                }
                n.radius = widest + 4f;
                // Two passages leaving at a sharp angle make a hairpin: open a turning pocket there (no reverse gear).
                for (int i = 0; i < dirs.Count; i++)
                    for (int j = i + 1; j < dirs.Count; j++)
                        if (Vector2.Angle(dirs[i], dirs[j]) < 75f)
                            n.radius = Mathf.Max(n.radius, 24f);
            }
            Vector2 mn = new Vector2(float.MaxValue, float.MaxValue), mx = -mn;
            foreach (CanyonMapData.Edge e in edges) foreach (Vector2 p in e.points) { mn = Vector2.Min(mn, p - Vector2.one * e.half); mx = Vector2.Max(mx, p + Vector2.one * e.half); }
            foreach (CanyonMapData.Node n in nodes) { mn = Vector2.Min(mn, n.pos - Vector2.one * n.radius); mx = Vector2.Max(mx, n.pos + Vector2.one * n.radius); }

            map.nodes = nodes.ToArray();
            map.edges = edges.ToArray();
            map.correctRoute = CorrectRoute;
            map.boundsMin = mn; map.boundsMax = mx;
            EditorUtility.SetDirty(map);
            return map;
        }

        static void BuildNetwork(Transform worldRoot, System.Func<string, Transform> group, Material rockMat, Material seabedMat,
                                 Mesh fishMesh, Material fishMat, Material bigFishMat, Mesh jellyMesh, Material jellyMat)
        {
            var rng = new System.Random(4242);
            CanyonMapData map = BuildMapData();

            // Variant pool (base sizes; instances are scaled per axis).
            var slabs = new List<Mesh>(); var columns = new List<Mesh>(); var buttresses = new List<Mesh>(); var boulders = new List<Mesh>();
            for (int i = 0; i < 8; i++) slabs.Add(Save(BuildRock(new Piece("v", "slab", Kind.Slab, 0, 0, 0, 6, 20, 5, 0, 0.5f + 0.03f * i), 900 + i), "Var_Slab_" + i));
            for (int i = 0; i < 6; i++) columns.Add(Save(BuildRock(new Piece("v", "col", Kind.Column, 0, 0, 0, 4, 24, 4, 0, 0.6f + 0.02f * i), 920 + i), "Var_Column_" + i));
            for (int i = 0; i < 4; i++) buttresses.Add(Save(BuildRock(new Piece("v", "but", Kind.Buttress, 0, 0, 0, 8, 28, 8, 0, 0.6f), 940 + i), "Var_Buttress_" + i));
            for (int i = 0; i < 6; i++) boulders.Add(Save(BuildRock(new Piece("v", "bo", Kind.Boulder, 0, 0, 0, 3, 3, 3, 0, 0.7f + 0.02f * i), 960 + i), "Var_Boulder_" + i));

            Transform walls = group("Network_Walls");
            Transform back = group("Network_Back");
            Transform clearingRocks = group("Network_Clearings");
            int n = 0, skipped = 0;

            void Place(Transform parent, Mesh m, Vector3 baseSize, Vector3 pos, float yaw, float tilt, Vector3 size, ShadowCastingMode shadows)
            {
                var go = new GameObject("Rock_" + (n++).ToString("0000"));
                go.transform.SetParent(parent, false);
                go.transform.localPosition = pos;
                go.transform.localRotation = Quaternion.Euler(tilt, yaw, 0f);
                go.transform.localScale = new Vector3(size.x / baseSize.x, size.y / baseSize.y, size.z / baseSize.z);
                go.AddComponent<MeshFilter>().sharedMesh = m;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = rockMat; r.shadowCastingMode = shadows; r.receiveShadows = true;
            }

            // A wall rock of footprint radius r at p is kept only when it stays out of every other open shape.
            bool Clear(Vector2 p, float r, int ownEdge, int ownNode) => map.SignedDistance(p, ownEdge, ownNode) > r * 0.75f;

            void WallRock(Vector2 p, float yaw, int ownEdge, int ownNode, float k, bool backRow)
            {
                double roll = rng.NextDouble();
                int type = backRow ? 0 : roll < 0.5 ? 0 : roll < 0.72 ? 1 : 2;   // slab, column, buttress
                float height = (backRow ? Rand(rng, 26f, 38f) : Rand(rng, 22f, 34f)) * k;
                Vector3 size = type == 0 ? new Vector3(Rand(rng, 5f, 8f) * k, height, Rand(rng, 4f, 6f) * k)
                             : type == 1 ? new Vector3(Rand(rng, 3.5f, 5f) * k, height * 1.1f, Rand(rng, 3.5f, 5f) * k)
                             : new Vector3(Rand(rng, 7f, 9f) * k, height, Rand(rng, 6f, 8f) * k);
                float foot = Mathf.Max(size.x, size.z) * 0.5f;
                if (!Clear(p, foot, ownEdge, ownNode)) { skipped++; return; }
                Mesh m = type == 0 ? slabs[rng.Next(slabs.Count)] : type == 1 ? columns[rng.Next(columns.Count)] : buttresses[rng.Next(buttresses.Count)];
                Vector3 baseSize = type == 0 ? new Vector3(6, 20, 5) : type == 1 ? new Vector3(4, 24, 4) : new Vector3(8, 28, 8);
                Vector3 pos = X0Z(p, SeabedY - 1.5f + size.y * 0.5f);
                Place(backRow ? back : walls, m, baseSize, pos, yaw + 90f + Rand(rng, -12f, 12f), Rand(rng, -7f, 7f), size,
                      backRow ? ShadowCastingMode.Off : ShadowCastingMode.On);
            }

            // ---- passage walls (the start section has its own hand-placed walls: edge 0 is skipped)
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                Vector2[] pts = e.points;
                float total = (pts.Length - 1) * 2f;
                foreach (int side in new[] { -1, 1 })
                {
                    for (float s = 0f; s < total; s += Rand(rng, 4f, 6f))
                    {
                        int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, pts.Length - 2);
                        Vector2 t = (pts[i + 1] - pts[i]).normalized;
                        Vector2 nrm = new Vector2(t.y, -t.x);   // right of travel
                        float h = Mathf.Atan2(t.x, t.y) * Mathf.Rad2Deg;
                        float k = Rand(rng, 0.85f, 1.2f);
                        float inward = Rand(rng, 0f, 1.2f), outward = Rand(rng, 0f, 2.5f);
                        WallRock(pts[i] + nrm * side * (e.half + 2.5f * k - inward + outward), h, ei, -1, k, false);
                    }
                    for (float s = 0f; s < total; s += Rand(rng, 8f, 12f))
                    {
                        int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, pts.Length - 2);
                        Vector2 t = (pts[i + 1] - pts[i]).normalized;
                        Vector2 nrm = new Vector2(t.y, -t.x);
                        float h = Mathf.Atan2(t.x, t.y) * Mathf.Rad2Deg;
                        WallRock(pts[i] + nrm * side * (e.half + 9f + Rand(rng, 3f, 8f)), h, ei, -1, 1f, true);
                    }
                }
            }

            // ---- clearings, dead-end bulbs and the station area: a ring of rock with gaps where passages come in
            for (int ni = 0; ni < map.nodes.Length; ni++)
            {
                CanyonMapData.Node node = map.nodes[ni];
                bool ring = node.kind == CanyonMapData.NodeKind.Clearing || node.kind == CanyonMapData.NodeKind.DeadEnd || node.kind == CanyonMapData.NodeKind.Station;
                if (!ring) continue;
                float circ = 2f * Mathf.PI * node.radius;
                for (float s = 0f; s < circ; s += Rand(rng, 4.5f, 6.5f))
                {
                    float a = s / node.radius;
                    var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    float k = Rand(rng, 0.9f, 1.3f);
                    float h = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;   // tangent heading: the slab's length runs around
                    WallRock(node.pos + dir * (node.radius + 2.5f * k - Rand(rng, 0f, 1.2f) + Rand(rng, 0f, 2.5f)), h, -1, ni, k, false);
                }
                for (float s = 0f; s < 2f * Mathf.PI * (node.radius + 14f); s += Rand(rng, 9f, 13f))
                {
                    float a = s / (node.radius + 14f);
                    var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    float h = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
                    WallRock(node.pos + dir * (node.radius + 10f + Rand(rng, 3f, 8f)), h, -1, ni, 1f, true);
                }
                // A few boulders on the clearing floor, away from the middle (room to turn).
                if (node.kind == CanyonMapData.NodeKind.Clearing)
                    for (int b = 0; b < 6; b++)
                    {
                        float a = Rand(rng, 0f, Mathf.PI * 2f);
                        float r = Rand(rng, 0.55f, 0.85f) * node.radius;
                        float bs = Rand(rng, 1.5f, 3.2f);
                        Vector2 p = node.pos + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                        Place(clearingRocks, boulders[rng.Next(boulders.Count)], new Vector3(3, 3, 3), X0Z(p, SeabedY + bs * 0.25f),
                              Rand(rng, 0, 360), Rand(rng, -10, 10), new Vector3(bs, bs * 0.8f, bs), ShadowCastingMode.On);
                    }
            }

            // ---- the station (the one right place)
            BuildStation(group("Station"), map);

            // ---- glowing coral and swaying seaweed (under Life: no collision, the hull passes through them)
            BuildCoralAndKelp(group("Life"), map, new System.Random(777));

            // ---- seabed tiles (100 m), only near the network
            Transform seabed = group("Seabed");
            for (float tz = 120f; tz < map.boundsMax.y + 60f; tz += 100f)
                for (float tx = Mathf.Floor((map.boundsMin.x - 60f) / 100f) * 100f; tx < map.boundsMax.x + 60f; tx += 100f)
                {
                    float near = float.MaxValue;
                    for (int j = 0; j <= 4; j++) for (int i = 0; i <= 4; i++)
                        near = Mathf.Min(near, map.SignedDistance(new Vector2(tx + i * 25f, tz + j * 25f)));
                    if (near > 45f) continue;
                    var mesh = Save(BuildSeabedTile(map, tx, tz, 100f, 2.5f), "Seabed_" + tx + "_" + tz);
                    var go = new GameObject("SB_" + tx + "_" + tz);
                    go.transform.SetParent(seabed, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterial = seabedMat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
                }

            // ---- sea life: schools along the passages, jellyfish and big fish in the clearings
            Transform life = group("Life");
            int seed = 500;
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                for (int i = 20; i < e.points.Length - 20; i += rng.Next(30, 46))
                {
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    float h = Mathf.Atan2(t.x, t.y) * Mathf.Rad2Deg;
                    var school = new GameObject("School_N" + seed).AddComponent<FishSchool>();
                    school.transform.SetParent(life, false);
                    school.transform.localPosition = X0Z(e.points[i] + new Vector2(t.y, -t.x) * Rand(rng, -0.4f, 0.4f) * e.half, Rand(rng, -7f, 4f));
                    school.transform.localRotation = Quaternion.Euler(0f, h, 0f);
                    school.fishMesh = fishMesh; school.material = fishMat; school.count = rng.Next(18, 36);
                    school.areaSize = new Vector3(Mathf.Min(9f, e.half), 5f, 14f); school.seed = seed++;
                }
            }
            foreach (CanyonMapData.Node node in map.nodes)
            {
                if (node.kind != CanyonMapData.NodeKind.Clearing && node.kind != CanyonMapData.NodeKind.Station) continue;
                var jellies = new GameObject("Jellyfish_" + node.id).AddComponent<JellyfishField>();
                jellies.transform.SetParent(life, false);
                jellies.transform.localPosition = X0Z(node.pos, Rand(rng, 2f, 7f));
                jellies.jellyMesh = jellyMesh; jellies.material = jellyMat; jellies.count = rng.Next(4, 9);
                jellies.areaSize = new Vector3(node.radius * 1.2f, 9f, node.radius * 1.2f); jellies.seed = seed++;
                if (node.kind != CanyonMapData.NodeKind.Clearing) continue;
                var cruisers = new GameObject("Cruisers_" + node.id).AddComponent<FishCruisers>();
                cruisers.transform.SetParent(life, false);
                cruisers.transform.localPosition = X0Z(node.pos, 1.5f);
                cruisers.fishMesh = fishMesh; cruisers.material = bigFishMat; cruisers.count = 2; cruisers.seed = seed++;
            }
            Debug.Log($"[UnderwaterWorldBuilder] network: {map.edges.Length} passages, {map.nodes.Length} nodes, rocks {n} (left out {skipped}), bounds {map.boundsMin}..{map.boundsMax}");
        }

        // ================= coral and seaweed =================
        // Soft glowing coral clusters at the foot of the walls and round the clearings (pink, orange, cyan; a few carry
        // a small real light), and clumps of tall seaweed on the floor that sway with the current and whip aside as the
        // submarine passes (Lit_Env_Underwater _SWAY). Both live under Life, which the hull collision skips.
        static void BuildCoralAndKelp(Transform life, CanyonMapData map, System.Random rng)
        {
            Transform coralRoot = new GameObject("Coral").transform; coralRoot.SetParent(life, false);
            Transform kelpRoot = new GameObject("Seaweed").transform; kelpRoot.SetParent(life, false);

            Color[] glow = { new Color(1f, 0.35f, 0.55f), new Color(1f, 0.55f, 0.25f), new Color(0.3f, 0.95f, 0.9f) };
            var coralMats = new Material[glow.Length];
            for (int i = 0; i < glow.Length; i++)
            {
                Color g = glow[i];
                coralMats[i] = LitMaterial("M_Env_Coral_" + i, Color.Lerp(g, Color.white, 0.25f) * 0.6f, m =>
                {
                    m.SetColor("_EmissionColor", g * 0.55f);
                    m.SetFloat("_Wrap", 0.5f); m.SetFloat("_AmbientStrength", 1.5f);
                });
            }
            var kelpMat = LitMaterial("M_Env_Seaweed", new Color(0.30f, 0.40f, 0.18f), m =>
            {
                Keyword(m, "_SWAY", "_Sway", true);
                m.SetFloat("_SwayHeight", 9f); m.SetFloat("_SwayAmp", 0.7f); m.SetFloat("_SwaySpeed", 0.8f);
                m.SetFloat("_SwayWake", 2.4f); m.SetFloat("_SwayWakeRadius", 15f);
                m.SetFloat("_Wrap", 0.6f); m.SetFloat("_AmbientStrength", 1.3f);
            });

            var coralMeshes = new List<Mesh>();
            for (int i = 0; i < 6; i++) coralMeshes.Add(Save(CoralMesh(new System.Random(1300 + i)), "Coral_" + i));
            var kelpMeshes = new List<Mesh>();
            for (int i = 0; i < 6; i++) kelpMeshes.Add(Save(KelpMesh(new System.Random(1400 + i)), "Seaweed_" + i));

            int corals = 0, lights = 0, kelps = 0;
            void Coral(Vector2 p, float yaw)
            {
                int c = rng.Next(glow.Length);
                var go = new GameObject("Coral_" + corals++);
                go.transform.SetParent(coralRoot, false);
                go.transform.localPosition = X0Z(p, SeabedY + 0.2f);
                go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                go.transform.localScale = Vector3.one * Rand(rng, 0.8f, 1.6f);
                go.AddComponent<MeshFilter>().sharedMesh = coralMeshes[rng.Next(coralMeshes.Count)];
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = coralMats[c]; r.shadowCastingMode = ShadowCastingMode.Off;
                if (rng.NextDouble() < 0.22)
                {
                    var l = new GameObject("Glow").AddComponent<Light>();
                    l.transform.SetParent(go.transform, false);
                    l.transform.localPosition = new Vector3(0f, 0.8f, 0f);
                    l.type = LightType.Point; l.color = glow[c]; l.intensity = 1.2f; l.range = 6f; l.shadows = LightShadows.None;
                    l.gameObject.AddComponent<UniversalAdditionalLightData>();
                    lights++;
                }
            }
            void Kelp(Vector2 p)
            {
                var go = new GameObject("Seaweed_" + kelps++);
                go.transform.SetParent(kelpRoot, false);
                go.transform.localPosition = X0Z(p, SeabedY - 0.2f);
                go.transform.localRotation = Quaternion.Euler(0f, Rand(rng, 0f, 360f), 0f);
                go.transform.localScale = Vector3.one * Rand(rng, 0.8f, 1.25f);   // the scale also gives each clump its own phase
                go.AddComponent<MeshFilter>().sharedMesh = kelpMeshes[rng.Next(kelpMeshes.Count)];
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = kelpMat; r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // Along the passages: coral at the foot of the walls, seaweed in patches near the sides (the middle stays open).
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                for (int i = 4; i < e.points.Length - 4; i += rng.Next(5, 12))
                {
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    Vector2 nrm = new Vector2(t.y, -t.x);
                    int side = rng.NextDouble() < 0.5 ? -1 : 1;
                    Vector2 p = e.points[i] + nrm * side * (e.half - Rand(rng, 0.3f, 1.6f));
                    if (map.SignedDistance(p, ei) < 2f) continue;   // not in another passage or clearing
                    Coral(p, Rand(rng, 0f, 360f));
                }
                for (int i = 8; i < e.points.Length - 8; i += rng.Next(14, 30))
                {
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    Vector2 nrm = new Vector2(t.y, -t.x);
                    int side = rng.NextDouble() < 0.5 ? -1 : 1;
                    int n = rng.Next(3, 7);
                    for (int k = 0; k < n; k++)
                    {
                        Vector2 p = e.points[i] + t * Rand(rng, -4f, 4f) + nrm * side * Rand(rng, e.half * 0.45f, e.half - 1f);
                        Kelp(p);
                    }
                }
            }
            // Clearings: a ring of coral and a few seaweed meadows.
            foreach (CanyonMapData.Node node in map.nodes)
            {
                bool open = node.kind == CanyonMapData.NodeKind.Clearing || node.kind == CanyonMapData.NodeKind.Station;
                if (!open) continue;
                int count = Mathf.RoundToInt(node.radius * 0.6f);
                for (int i = 0; i < count; i++)
                {
                    float a = Rand(rng, 0f, Mathf.PI * 2f);
                    Coral(node.pos + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (node.radius - Rand(rng, 0.5f, 3f)), Rand(rng, 0f, 360f));
                }
                for (int m = 0; m < 4; m++)
                {
                    float a = Rand(rng, 0f, Mathf.PI * 2f);
                    Vector2 c = node.pos + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * node.radius * Rand(rng, 0.45f, 0.8f);
                    for (int k = 0; k < 6; k++) Kelp(c + new Vector2(Rand(rng, -4f, 4f), Rand(rng, -4f, 4f)));
                }
            }
            Debug.Log($"[UnderwaterWorldBuilder] coral {corals} (lights {lights}), seaweed clumps {kelps}");
        }

        /// <summary>A coral cluster ~1-1.5 m: a few branching, tapering fingers from a low base (flat-shaded).</summary>
        static Mesh CoralMesh(System.Random r)
        {
            var tris = new List<Vector3>();
            void Finger(Vector3 a, Vector3 b, float ra, float rb)
            {
                const int seg = 6;
                Vector3 axis = (b - a).normalized;
                Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
                Vector3 w = Vector3.Cross(axis, u);
                for (int i = 0; i < seg; i++)
                {
                    float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                    Vector3 d0 = u * Mathf.Cos(a0) + w * Mathf.Sin(a0), d1 = u * Mathf.Cos(a1) + w * Mathf.Sin(a1);
                    Vector3 p0 = a + d0 * ra, p1 = a + d1 * ra, q0 = b + d0 * rb, q1 = b + d1 * rb;
                    tris.Add(p0); tris.Add(q0); tris.Add(p1);
                    tris.Add(p1); tris.Add(q0); tris.Add(q1);
                    tris.Add(q0); tris.Add(b + axis * rb); tris.Add(q1);   // rounded tip
                }
            }
            int fingers = r.Next(4, 8);
            for (int f = 0; f < fingers; f++)
            {
                float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                Vector3 baseP = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * (float)(r.NextDouble() * 0.25);
                Vector3 dir = (Vector3.up + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * (0.2f + 0.5f * (float)r.NextDouble())).normalized;
                float len = 0.5f + 0.6f * (float)r.NextDouble();
                Vector3 mid = baseP + dir * len;
                Finger(baseP, mid, 0.09f, 0.06f);
                int br = r.Next(1, 3);
                for (int b = 0; b < br; b++)
                {
                    float ba = ang + ((float)r.NextDouble() - 0.5f) * 2f;
                    Vector3 bdir = (Vector3.up * 0.8f + new Vector3(Mathf.Cos(ba), 0f, Mathf.Sin(ba)) * 0.6f).normalized;
                    Finger(mid, mid + bdir * len * 0.6f, 0.06f, 0.035f);
                }
            }
            return FlatMesh(tris, 1300, false);
        }

        /// <summary>A seaweed clump: 5-9 tall ribbon blades (both sides), root at y = 0, 5-11 m.</summary>
        static Mesh KelpMesh(System.Random r)
        {
            var tris = new List<Vector3>();
            int blades = r.Next(5, 10);
            for (int bl = 0; bl < blades; bl++)
            {
                float h = 5f + 6f * (float)r.NextDouble();   // tops reach the window line from the floor
                float w = 0.16f + 0.14f * (float)r.NextDouble();
                float ang = (float)r.NextDouble() * 360f;
                Vector3 root = new Vector3((float)r.NextDouble() - 0.5f, 0f, (float)r.NextDouble() - 0.5f) * 0.8f;
                float lean = ((float)r.NextDouble() - 0.5f) * 0.6f, twist = ((float)r.NextDouble() - 0.5f) * 3f;
                const int seg = 10;
                Vector3 prevL = default, prevR = default;
                for (int i = 0; i <= seg; i++)
                {
                    float t = i / (float)seg;
                    float width = w * Mathf.Sin(Mathf.Lerp(0.25f, 1f, t) * Mathf.PI) + 0.02f;   // narrow at the root and tip
                    Quaternion q = Quaternion.Euler(0f, ang + twist * t * 57.3f, 0f);
                    Vector3 c = root + new Vector3(lean * t * t * h * 0.3f, t * h, 0f);
                    Vector3 side = q * Vector3.right * width;
                    Vector3 L = c - side, R = c + side;
                    if (i > 0)
                    {
                        tris.Add(prevL); tris.Add(L); tris.Add(prevR);
                        tris.Add(prevR); tris.Add(L); tris.Add(R);
                        tris.Add(prevL); tris.Add(prevR); tris.Add(L);   // back face
                        tris.Add(prevR); tris.Add(R); tris.Add(L);
                    }
                    prevL = L; prevR = R;
                }
            }
            return FlatMesh(tris, 1400, false);
        }

        static Mesh BuildSeabedTile(CanyonMapData map, float x0, float z0, float tile, float cell)
        {
            int nCells = Mathf.RoundToInt(tile / cell);
            var hgt = new Vector3[(nCells + 1) * (nCells + 1)];
            for (int j = 0; j <= nCells; j++)
                for (int i = 0; i <= nCells; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell;
                    float sd = map.SignedDistance(new Vector2(x, z));
                    float n = Fbm(new Vector3(x * 0.08f, 0f, z * 0.08f), 77) * 2f - 1f;
                    float rise = Mathf.Clamp01((sd + 2f) / 14f) * 4f;   // talus apron toward the walls
                    hgt[j * (nCells + 1) + i] = new Vector3(x, SeabedY + n * 0.8f + rise, z);
                }
            var tris = new List<Vector3>();
            for (int j = 0; j < nCells; j++)
                for (int i = 0; i < nCells; i++)
                {
                    Vector3 a = hgt[j * (nCells + 1) + i], b = hgt[j * (nCells + 1) + i + 1], c = hgt[(j + 1) * (nCells + 1) + i], d = hgt[(j + 1) * (nCells + 1) + i + 1];
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            return FlatMesh(tris, 77, true);
        }

        // ================= station =================
        // A small research station on the floor of the last clearing, at its far side (the submarine comes in facing
        // it): a round platform on legs, a habitat dome with lit windows, two cylinder modules, a mast with a warm
        // beacon, and floodlights on the pad. Everything is real rock-free geometry the hull collides with.
        static void BuildStation(Transform parent, CanyonMapData map)
        {
            CanyonMapData.Node g = map.Station;
            if (g == null) return;
            CanyonMapData.Edge entry = System.Array.Find(map.edges, e => e.b == g.id || e.a == g.id);
            Vector2 inDir = Vector2.up;
            if (entry != null)
            {
                Vector2[] p = entry.points;
                inDir = entry.b == g.id ? (p[p.Length - 1] - p[p.Length - 6]).normalized : (p[0] - p[5]).normalized;
            }
            Vector2 c2 = g.pos + inDir * (g.radius * 0.38f);
            float yaw = Mathf.Atan2(inDir.x, inDir.y) * Mathf.Rad2Deg;

            var hull = LitMaterial("M_Env_StationHull", new Color(0.45f, 0.50f, 0.48f), m => { m.SetFloat("_Wrap", 0.3f); });
            var dark = LitMaterial("M_Env_StationDark", new Color(0.12f, 0.14f, 0.14f), m => { m.SetFloat("_Wrap", 0.3f); });
            var glow = LitMaterial("M_Env_StationLight", new Color(1f, 0.85f, 0.55f), m =>
            {
                m.SetColor("_EmissionColor", new Color(1f, 0.72f, 0.35f) * 2.2f);
                m.EnableKeyword("_EMISSION");
                m.SetFloat("_AmbientStrength", 2f);
            });

            var root = new GameObject("Station_Goal").transform;
            root.SetParent(parent, false);
            root.localPosition = X0Z(c2, SeabedY);
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Mesh cyl = Save(CylinderMesh(16), "Station_Cylinder");
            Mesh sph = Save(SphereMesh(14, 8), "Station_Sphere");
            Mesh box = Save(BoxMesh(), "Station_Box");
            void Part(string name, Mesh m, Material mat, Vector3 pos, Vector3 euler, Vector3 scale, ShadowCastingMode sh = ShadowCastingMode.On)
            {
                var go = new GameObject(name);
                go.transform.SetParent(root, false);
                go.transform.localPosition = pos; go.transform.localRotation = Quaternion.Euler(euler); go.transform.localScale = scale;
                go.AddComponent<MeshFilter>().sharedMesh = m;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mat; r.shadowCastingMode = sh; r.receiveShadows = true;
            }
            // Legs and platform (unit cylinder: radius 0.5, height 1, centred).
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad;
                Part("Leg_" + i, cyl, dark, new Vector3(Mathf.Sin(a) * 9f, 1.5f, Mathf.Cos(a) * 9f), Vector3.zero, new Vector3(1.2f, 3f, 1.2f));
            }
            Part("Platform", cyl, hull, new Vector3(0f, 3.4f, 0f), Vector3.zero, new Vector3(22f, 1.2f, 22f));
            for (int i = 0; i < 16; i++)   // marker lamps round the pad's edge
            {
                float a = i * 22.5f * Mathf.Deg2Rad;
                Part("Rim_Lamp_" + i, box, glow, new Vector3(Mathf.Sin(a) * 10.8f, 4.05f, Mathf.Cos(a) * 10.8f), new Vector3(0f, i * 22.5f, 0f), new Vector3(0.5f, 0.15f, 0.5f), ShadowCastingMode.Off);
            }
            // Habitat dome and its window band.
            Part("Dome", sph, hull, new Vector3(0f, 4f, 2f), Vector3.zero, new Vector3(11f, 9f, 11f));
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                Part("Window_" + i, box, glow, new Vector3(Mathf.Sin(a) * 5.3f, 6.2f, 2f + Mathf.Cos(a) * 5.3f), new Vector3(0f, i * 36f, 0f), new Vector3(1.2f, 0.7f, 0.3f), ShadowCastingMode.Off);
            }
            // Two modules lying on the pad, left and right.
            Part("Module_L", cyl, hull, new Vector3(-6.5f, 5.6f, -2.5f), new Vector3(90f, 0f, 0f), new Vector3(4f, 4.5f, 4f));
            Part("Module_R", cyl, hull, new Vector3(6.5f, 5.6f, -2.5f), new Vector3(90f, 0f, 0f), new Vector3(4f, 4.5f, 4f));
            Part("Module_L_Cap", sph, dark, new Vector3(-6.5f, 5.6f, -4.75f), Vector3.zero, new Vector3(4f, 4f, 2f));
            Part("Module_R_Cap", sph, dark, new Vector3(6.5f, 5.6f, -4.75f), Vector3.zero, new Vector3(4f, 4f, 2f));
            // Mast and beacon.
            Part("Mast", cyl, dark, new Vector3(0f, 12f, 2f), Vector3.zero, new Vector3(0.7f, 9f, 0.7f));
            Part("Beacon", sph, glow, new Vector3(0f, 17f, 2f), Vector3.zero, new Vector3(1.4f, 1.4f, 1.4f), ShadowCastingMode.Off);

            var beacon = new GameObject("Beacon_Light").AddComponent<Light>();
            beacon.transform.SetParent(root, false);
            beacon.transform.localPosition = new Vector3(0f, 17f, 2f);
            beacon.type = LightType.Point; beacon.color = new Color(1f, 0.72f, 0.4f); beacon.intensity = 3f; beacon.range = 40f;
            beacon.shadows = LightShadows.None;
            beacon.gameObject.AddComponent<UniversalAdditionalLightData>();   // URP adds it anyway; keep it in the prefab, not as a scene override
            foreach (int side in new[] { -1, 1 })
            {
                var flood = new GameObject(side < 0 ? "Flood_L" : "Flood_R").AddComponent<Light>();
                flood.transform.SetParent(root, false);
                flood.transform.localPosition = new Vector3(side * 8f, 9f, -9f);
                flood.transform.localRotation = Quaternion.Euler(55f, side * -15f + 180f, 0f);
                flood.type = LightType.Spot; flood.spotAngle = 70f; flood.color = new Color(0.85f, 0.95f, 1f); flood.intensity = 1.2f; flood.range = 26f;
                flood.shadows = LightShadows.None;
                flood.gameObject.AddComponent<UniversalAdditionalLightData>();
            }
        }

        static Mesh CylinderMesh(int seg)
        {
            var tris = new List<Vector3>();
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                Vector3 b0 = new Vector3(Mathf.Sin(a0) * 0.5f, -0.5f, Mathf.Cos(a0) * 0.5f), b1 = new Vector3(Mathf.Sin(a1) * 0.5f, -0.5f, Mathf.Cos(a1) * 0.5f);
                Vector3 t0 = b0 + Vector3.up, t1 = b1 + Vector3.up;
                tris.Add(b0); tris.Add(t0); tris.Add(b1);
                tris.Add(b1); tris.Add(t0); tris.Add(t1);
                tris.Add(new Vector3(0, 0.5f, 0)); tris.Add(t1); tris.Add(t0);
                tris.Add(new Vector3(0, -0.5f, 0)); tris.Add(b0); tris.Add(b1);
            }
            return PlainMesh(tris, true);
        }

        static Mesh SphereMesh(int seg, int rings)
        {
            var tris = new List<Vector3>();
            Vector3 P(int i, int j)
            {
                float th = Mathf.PI * j / rings, ph = Mathf.PI * 2f * i / seg;
                return new Vector3(Mathf.Sin(th) * Mathf.Sin(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Cos(ph)) * 0.5f;
            }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < seg; i++)
                {
                    Vector3 a = P(i, j), b = P(i + 1, j), c = P(i, j + 1), d = P(i + 1, j + 1);
                    if (j > 0) { tris.Add(a); tris.Add(b); tris.Add(c); }
                    if (j < rings - 1) { tris.Add(b); tris.Add(d); tris.Add(c); }
                }
            return PlainMesh(tris, true);
        }

        static Mesh BoxMesh()
        {
            var tris = new List<Vector3>();
            Vector3[] c =
            {
                new Vector3(-.5f, -.5f, -.5f), new Vector3(.5f, -.5f, -.5f), new Vector3(.5f, .5f, -.5f), new Vector3(-.5f, .5f, -.5f),
                new Vector3(-.5f, -.5f, .5f), new Vector3(.5f, -.5f, .5f), new Vector3(.5f, .5f, .5f), new Vector3(-.5f, .5f, .5f),
            };
            int[] q = { 0, 3, 2, 1, 4, 5, 6, 7, 0, 1, 5, 4, 3, 7, 6, 2, 0, 4, 7, 3, 1, 2, 6, 5 };
            for (int f = 0; f < 6; f++)
            {
                Vector3 a = c[q[f * 4]], b = c[q[f * 4 + 1]], cc = c[q[f * 4 + 2]], d = c[q[f * 4 + 3]];
                tris.Add(a); tris.Add(b); tris.Add(cc);
                tris.Add(a); tris.Add(cc); tris.Add(d);
            }
            return PlainMesh(tris);
        }

        /// <summary>Faceted mesh with flat normals and white vertex colour (the station is man-made, no rock shading).</summary>
        static Mesh PlainMesh(List<Vector3> tris, bool flip = false)
        {
            var verts = tris.ToArray();
            if (flip)   // the cylinder and sphere are listed anticlockwise; Unity's front faces are clockwise
                for (int t = 0; t < verts.Length; t += 3) { Vector3 tmp = verts[t + 1]; verts[t + 1] = verts[t + 2]; verts[t + 2] = tmp; }
            var norms = new Vector3[verts.Length];
            var cols = new Color[verts.Length];
            var idx = new int[verts.Length];
            for (int t = 0; t < verts.Length; t += 3)
            {
                Vector3 nrm = Vector3.Cross(verts[t + 1] - verts[t], verts[t + 2] - verts[t]).normalized;
                for (int k = 0; k < 3; k++) { norms[t + k] = nrm; cols[t + k] = Color.white; idx[t + k] = t + k; }
            }
            var m = new Mesh();
            m.vertices = verts; m.normals = norms; m.colors = cols; m.SetTriangles(idx, 0);
            m.RecalculateBounds();
            return m;
        }
    }
}
