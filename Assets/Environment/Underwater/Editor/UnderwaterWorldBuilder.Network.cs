// The canyon network after the hand-placed start section (2026-11-28 ocean map rebuild, user decision: every way
// leads out). A braided network that only runs north: from the first room C0 three mouths open; a wide spine runs
// straight north (C0 > CM1 > CM2 > CN) and side branches zigzag beside it and rejoin it in clearings; two narrow outer
// detours pass a west room (CFW) and an east room (OEX). Everything from CM2 north was moved 45 m south (2026-11-28)
// and the exit corridor kept short, so the routes take about 7.4 to 8.2 minutes at Half. No dead ends: every one of the 9 routes reaches the exit
// through the antechamber CN. 2026-11-28 (user): no station at the end: from CN one corridor runs north and narrows
// step by step (waypoints X1–X3), then the canyon ends and the submarine comes out into the open ocean (node G, kind
// Station = the exit): no walls, the floor falls away into the deep. (Surfacing and the cutscene: programmers.)
// Layout and timing table: production/levels/ocean-map/layout.md (level-designer pass).
// Writes Env_CanyonMap.asset (CanyonMapData): the same shapes the submarine is kept inside and the minimap draws.
// Rocks: two wall rows along every passage and around every clearing, left out wherever they would stand in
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
        // 2026-11-28 (ocean map rebuild): the network floor is raised from -12 to -6, the start section's own floor
        // level (about 4.4 m under the keel at the start depth), so the sand, the seagrass and the kelp are seen
        // through the window; deep dives meet the sand.
        const float SeabedY = -6.5f;          // the network floor (the start section's trench ends on it); with minDepth -3.6 the hull clears the flat sand
        const string MapAssetPath = WorldDir + "/Env_CanyonMap.asset";
        const float StartZ = -38f, NetworkStartZ = 95f;
        // 2026-11-28 (user): same map, a bit more room between the rocks: every passage 5 m wider (2.5 m a side),
        // every clearing, bulb and the station area 2 m more radius.
        const float PassageWiden = 2.5f, ClearingWiden = 2f;

        struct NetNode { public string id; public float x, z; public CanyonMapData.NodeKind kind; public float radius; public NetNode(string id, float x, float z, CanyonMapData.NodeKind k, float r) { this.id = id; this.x = x; this.z = z; kind = k; radius = r; } }
        struct NetEdge { public string a, b; public float half; public float[] via; public NetEdge(string a, string b, float half, params float[] via) { this.a = a; this.b = b; this.half = half; this.via = via; } }

        static readonly NetNode[] NetNodes =
        {
            new NetNode("S",   0,    95,   CanyonMapData.NodeKind.Start, 0),
            new NetNode("C0",  0,    190,  CanyonMapData.NodeKind.Clearing, 32),
            new NetNode("CW1", -92,  370,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("CE1", 92,   372,  CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("OW1", -185, 550,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("CM1", 0,    550,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("OE1", 185,  556,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("OEX", 255,  690,  CanyonMapData.NodeKind.Clearing, 30),
            new NetNode("CW2", -94,  730,  CanyonMapData.NodeKind.Clearing, 40),
            new NetNode("CE2", 92,   734,  CanyonMapData.NodeKind.Clearing, 38),
            new NetNode("CFW", -250, 735,  CanyonMapData.NodeKind.Clearing, 30),
            new NetNode("OW2", -188, 865,  CanyonMapData.NodeKind.Clearing, 22),
            new NetNode("CM2", 0,    865,  CanyonMapData.NodeKind.Clearing, 38),
            new NetNode("OE2", 188,  869,  CanyonMapData.NodeKind.Clearing, 22),
            new NetNode("CW3", -112, 1000, CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("CE3", 112,  1003, CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("CN",  0,    1145, CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("X1",  0,    1205, CanyonMapData.NodeKind.Waypoint, 0),
            new NetNode("X2",  0,    1250, CanyonMapData.NodeKind.Waypoint, 0),
            new NetNode("X3",  0,    1290, CanyonMapData.NodeKind.Waypoint, 0),
            new NetNode("G",   0,    1542, CanyonMapData.NodeKind.Station, OceanRadius),   // the open ocean
        };

        static readonly NetEdge[] NetEdges =
        {
            new NetEdge("S",   "C0",  11, 3, 142),
            new NetEdge("C0",  "CW1", 10, -45, 272),
            new NetEdge("C0",  "CM1", 12, -4, 370),
            new NetEdge("C0",  "CE1", 10, 45, 273),
            new NetEdge("CW1", "OW1", 9,  -135, 455, -172, 520),
            new NetEdge("CW1", "CM1", 9,  -48, 465),
            new NetEdge("CE1", "CM1", 9,  47, 467),
            new NetEdge("CE1", "OE1", 9,  135, 457, 172, 526),
            new NetEdge("OW1", "CW2", 9,  -150, 630),
            new NetEdge("OW1", "CFW", 8,  -235, 615),
            new NetEdge("OE1", "CE2", 9,  140, 646),
            new NetEdge("OE1", "OEX", 9,  228, 612),
            new NetEdge("CFW", "OW2", 8,  -246, 820),
            new NetEdge("OEX", "OE2", 9,  260, 770, 240, 826),
            new NetEdge("CM1", "CM2", 12, -12, 655, 10, 760),
            new NetEdge("CW2", "CM2", 9,  -48, 799),
            new NetEdge("CW2", "OW2", 9,  -135, 792, -170, 840),
            new NetEdge("CE2", "CM2", 9,  46, 800),
            new NetEdge("CE2", "OE2", 9,  135, 795, 172, 844),
            new NetEdge("OW2", "CW3", 10, -150, 933),
            new NetEdge("OE2", "CE3", 10, 150, 936),
            new NetEdge("CM2", "CN",  12, 12, 1000),
            new NetEdge("CW3", "CN",  10, -70, 1077),
            new NetEdge("CE3", "CN",  10, 70, 1079),
            new NetEdge("CN",  "X1",  10),     // the exit corridor narrows: 25 m, 21 m, 18 m wide
            new NetEdge("X1",  "X2",  8),
            new NetEdge("X2",  "X3",  6.5f),
            new NetEdge("X3",  "G",   6.5f),   // runs out of the canyon into the ocean
        };
        // Depth variety (level-designer, production/levels/ocean-map/layout.md): three rock arches. The layout's two sand
        // ridges (C0-CM1, OEX-OE2) were left out after the Play Mode replay: a hull at the deepest depth that met the
        // ridge wedged its stern in the sand while nosing up, which would block a route.
        static readonly FeatureSpot[] FeatureSpots =
        {
            new FeatureSpot("CM1", "CM2", 0.50f, true,  24f),    // arch on the spine
            new FeatureSpot("CFW", "OW2", 0.30f, true,  22f),    // arch on the west detour
            new FeatureSpot("X1",  "X2",  0.55f, true,  18f),    // an arch over the narrowing exit corridor
        };
        static readonly string[] CorrectRoute = { "S", "C0", "CM1", "CM2", "CN", "X1", "X2", "X3", "G" };
        /// <summary>Radius of the open ocean at the exit (the submarine is kept inside it, beyond what the fog shows).</summary>
        const float OceanRadius = 230f;
        /// <summary>How far the floor falls inside the ocean (over the first ~70 m past the canyon's end).</summary>
        const float OceanDrop = 55f;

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
            PrepareFeatures(map);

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
                    for (float s = 0f; s < total && false; s += Rand(rng, 8f, 12f))   // back row: replaced by the canyon side (CliffLift)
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
                bool ring = node.kind == CanyonMapData.NodeKind.Clearing || node.kind == CanyonMapData.NodeKind.DeadEnd;   // the ocean (Station) has no walls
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
                for (float s = 0f; s < 2f * Mathf.PI * (node.radius + 14f) && false; s += Rand(rng, 9f, 13f))   // back ring: replaced by the canyon side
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
                        if (map.SignedDistance(p, -1, ni) < 4f) continue;   // never in a passage mouth (the way through stays clear at any depth)
                        Place(clearingRocks, boulders[rng.Next(boulders.Count)], new Vector3(3, 3, 3), X0Z(p, FloorHeight(map, p.x, p.y) + bs * 0.15f),   // seated on the uneven sand
                              Rand(rng, 0, 360), Rand(rng, -10, 10), new Vector3(bs, bs * 0.8f, bs), ShadowCastingMode.On);
                    }
            }

            // ---- rock arches over a few passages (depth variety; the ridges are part of the floor height)
            BuildArches(walls, rockMat, map);

            // (2026-11-28: no research station any more; the exit is the open ocean. BuildStation is kept unused.)

            // ---- seabed tiles (100 m), only near the network
            Transform seabed = group("Seabed");
            for (float tz = 120f; tz < map.boundsMax.y + 60f; tz += 100f)
                for (float tx = Mathf.Floor((map.boundsMin.x - 60f) / 100f) * 100f; tx < map.boundsMax.x + 60f; tx += 100f)
                {
                    float near = float.MaxValue;
                    for (int j = 0; j <= 4; j++) for (int i = 0; i <= 4; i++)
                        near = Mathf.Min(near, map.SignedDistance(new Vector2(tx + i * 25f, tz + j * 25f)));
                    if (near > 45f) continue;
                    var mesh = Save(BuildSeabedTile(map, tx, tz, 100f, 2.5f), "Seabed_" + tx + "_" + tz);   // 2.5 m cells (asset size)
                    var go = new GameObject("SB_" + tx + "_" + tz);
                    go.transform.SetParent(seabed, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterial = seabedMat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
                }

            // ---- seagrass, kelp groves and glowing corals (visual only; the collision skips the Flora group)
            BuildFlora(group(FloraGroup), map, rng);
            BuildGlowVines(worldRoot, group(FloraGroup), map, rng);

            // ---- sea life: schools along the passages, jellyfish and big fish in the clearings
            Transform life = group("Life");
            int seed = 500;
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                for (int i = 12; i < e.points.Length - 12; i += rng.Next(18, 28))   // 2026-11-28: a school every ~35-55 m (user: life along the whole way)
                {
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    float h = Mathf.Atan2(t.x, t.y) * Mathf.Rad2Deg;
                    var school = new GameObject("School_N" + seed).AddComponent<FishSchool>();
                    school.transform.SetParent(life, false);
                    { Vector2 sp = e.points[i] + new Vector2(t.y, -t.x) * Rand(rng, -0.4f, 0.4f) * e.half; school.transform.localPosition = X0Z(sp, FloorHeight(map, sp.x, sp.y) + Rand(rng, 3.5f, 9f)); }   // above the sand (area 5 m tall)
                    school.transform.localRotation = Quaternion.Euler(0f, h, 0f);
                    school.fishMesh = fishMesh; school.material = fishMat; school.count = rng.Next(18, 36);
                    school.areaSize = new Vector3(Mathf.Min(9f, e.half), 5f, 14f); school.seed = seed++;
                }
            }
            // 2026-11-28 (user): jellyfish and big fish now and then along the passages too, not only in the clearings.
            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                for (int i = rng.Next(20, 50); i < e.points.Length - 15; i += rng.Next(55, 85))
                {
                    Vector2 p = e.points[i];
                    if (OceanFall(map, p.x, p.y) > 0f) continue;
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    float h = Mathf.Atan2(t.x, t.y) * Mathf.Rad2Deg;
                    if (rng.NextDouble() < 0.55)
                    {
                        var jf = new GameObject("Jellyfish_P" + seed).AddComponent<JellyfishField>();
                        jf.transform.SetParent(life, false);
                        jf.transform.localPosition = X0Z(p, FloorHeight(map, p.x, p.y) + Rand(rng, 6f, 10f));
                        jf.jellyMesh = jellyMesh; jf.material = jellyMat; jf.count = rng.Next(3, 6);
                        jf.areaSize = new Vector3(e.half * 1.4f, 7f, 24f); jf.seed = seed++;
                    }
                    else
                    {
                        var cr = new GameObject("Cruisers_P" + seed).AddComponent<FishCruisers>();
                        cr.transform.SetParent(life, false);
                        cr.transform.localPosition = X0Z(p, FloorHeight(map, p.x, p.y) + Rand(rng, 6f, 8f));
                        cr.transform.localRotation = Quaternion.Euler(0f, h, 0f);
                        cr.fishMesh = fishMesh; cr.material = bigFishMat; cr.count = rng.Next(1, 3); cr.seed = seed++;
                        cr.sizeRange = new Vector2(8f, 13f);                       // 2-3 m
                        cr.radiusXRange = new Vector2(e.half * 0.4f, e.half * 0.7f);
                        cr.radiusZRange = new Vector2(14f, 24f);
                    }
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

        /// <summary>Sand ripples: low, long waves across the current (faceted by the 2 m grid, PS1 style).</summary>
        static float SandRipple(float x, float z)
        {
            float bend = Fbm(new Vector3(x * 0.02f, 7f, z * 0.02f), 91) * 6f;
            return 0.16f * Mathf.Sin(x * 0.55f + z * 0.95f + bend);
        }

        /// <summary>The network's sea floor height at (x, z): sand with low mounds and ripples, rising toward the walls,
        /// and the low ridges the crew climbs over. The seabed tiles are built from it, and every plant and coral is
        /// seated on it.</summary>
        static float FloorHeight(CanyonMapData map, float x, float z)
        {
            float sd = map.SignedDistance(new Vector2(x, z));
            float n = Fbm(new Vector3(x * 0.08f, 0f, z * 0.08f), 77) * 2f - 1f;
            float rise = Mathf.Clamp01((sd + 2f) / 14f) * 4f;   // talus apron toward the walls
            float fall = OceanFall(map, x, z);
            return SeabedY + n * 0.5f + rise + SandRipple(x, z) + RidgeLift(x, z) - fall   // low mounds: a hull at the deepest allowed depth clears the flat sand
                   + (fall > 0f ? 0f : CliffLift(x, z, sd));
        }

        // 2026-11-28 (user: gaps in the walls, the walls had only one side): behind the wall rocks the ground itself
        // rises as a continuous, steep, layered canyon side up to a plateau high above anything the submarine can reach
        // (its top at the highest allowed depth is ~11.5 m), so no gap shows open water or the void behind the rocks.
        // It starts just outside the open water the hull may use (the lane keeps the hull edge within +0.6 m).
        const float CliffStart = 0.8f, CliffRun = 7f, RimHeight = 21f;

        static float CliffLift(float x, float z, float sd)
        {
            if (sd <= CliffStart) return 0f;
            float u = Mathf.Clamp01((sd - CliffStart) / CliffRun);
            // steep, with a ledge part way up (a sedimentary step), and a ragged rim
            float profile = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u * 1.8f)) * 0.55f + Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u * 1.8f - 0.8f)) * 0.45f;
            float rim = RimHeight + (Fbm(new Vector3(x * 0.035f, 5f, z * 0.035f), 133) - 0.5f) * 12f;
            return profile * (rim - SeabedY);
        }

        /// <summary>Past the canyon's end the sand slopes away into the deep ocean (0 in the canyon).</summary>
        static float OceanFall(CanyonMapData map, float x, float z)
        {
            CanyonMapData.Node g = map.Station;
            if (g == null) return 0f;
            float rim = g.pos.y - g.radius;          // the canyon ends where the ocean circle begins (its south edge)
            float past = z - rim - 10f;
            return past <= 0f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(past / 70f)) * OceanDrop;
        }

        static Mesh BuildSeabedTile(CanyonMapData map, float x0, float z0, float tile, float cell)
        {
            int nCells = Mathf.RoundToInt(tile / cell);
            var hgt = new Vector3[(nCells + 1) * (nCells + 1)];
            for (int j = 0; j <= nCells; j++)
                for (int i = 0; i <= nCells; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell;
                    hgt[j * (nCells + 1) + i] = new Vector3(x, FloorHeight(map, x, z), z);
                }
            var tris = new List<Vector3>();
            for (int j = 0; j < nCells; j++)
                for (int i = 0; i < nCells; i++)
                {
                    Vector3 a = hgt[j * (nCells + 1) + i], b = hgt[j * (nCells + 1) + i + 1], c = hgt[(j + 1) * (nCells + 1) + i], d = hgt[(j + 1) * (nCells + 1) + i + 1];
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            return CanyonGroundMesh(tris);
        }

        /// <summary>Flat-shaded ground: sand on the floor, layered rock (grey-green beds of different tones) on the
        /// steep canyon sides and the plateau, on the sand material (vertex colour turns it to rock).</summary>
        static Mesh CanyonGroundMesh(List<Vector3> tris)
        {
            var verts = new Vector3[tris.Count]; var norms = new Vector3[tris.Count]; var cols = new Color[tris.Count]; var idx = new int[tris.Count];
            Color rock = new Color(0.40f, 0.50f, 0.60f);   // x sand base (0.80, 0.72, 0.54) = grey-green rock like M_Env_Rock
            for (int t = 0; t < tris.Count; t += 3)
            {
                Vector3 a = tris[t], b = tris[t + 1], c = tris[t + 2];
                Vector3 n = Vector3.Cross(b - a, c - a).normalized;
                Vector3 mid = (a + b + c) / 3f;
                float k = Fbm(mid * 0.35f, 82);
                Color col;
                bool isRock = n.y < 0.8f || mid.y > SeabedY + 3.5f;
                if (isRock)
                {
                    int bed = Mathf.FloorToInt(mid.y / 2.1f + Fbm(new Vector3(mid.x * 0.05f, 0f, mid.z * 0.05f), 87) * 0.8f);
                    float tone = Hash(bed, 31, 7, 59);
                    col = rock * Mathf.Lerp(0.72f, 1.15f, tone) * Mathf.Lerp(0.85f, 1.08f, k);
                    if (n.y > 0.7f) col = Color.Lerp(col, new Color(0.62f, 0.62f, 0.58f), 0.45f);   // silt on ledges and the plateau
                }
                else
                {
                    float shade = Mathf.Lerp(0.86f, 1.08f, k);
                    col = new Color(shade, shade, shade * 0.97f);
                }
                col.a = 1f;
                for (int q = 0; q < 3; q++) { verts[t + q] = tris[t + q]; norms[t + q] = n; cols[t + q] = col; idx[t + q] = t + q; }
            }
            var m = new Mesh { indexFormat = verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.vertices = verts; m.normals = norms; m.colors = cols; m.SetTriangles(idx, 0);
            m.RecalculateBounds();
            return m;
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
                Part("Leg_" + i, cyl, dark, new Vector3(Mathf.Sin(a) * 9f, 1.0f, Mathf.Cos(a) * 9f), Vector3.zero, new Vector3(1.2f, 4f, 1.2f));   // 1 m into the sand: the floor round the pad is uneven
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
