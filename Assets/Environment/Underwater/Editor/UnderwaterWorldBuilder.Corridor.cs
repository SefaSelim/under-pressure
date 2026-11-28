// Procedural canyon corridor after the hand-placed start section: z ≈ 95 → 1350 m (about 7 minutes at 3 m/s).
// Parameters from the level-designer pass (2026-11-28): centreline of straights and eased arcs (radius 45–90 m,
// bends 20–50°, straights ≥ 40 m, heading within ±35°, drift within ±150 m), width 18–34 m with narrows of ≥ 13 m
// every 180–250 m followed by wide stretches, two wall rows, landmarks every ~120–160 m, sea life along the route.
// Rock pieces reuse a small pool of generated variants (scaled/rotated per instance) to keep the asset small.
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        const float CorridorStartZ = 95f;
        const float CorridorEndZ = 1350f;
        const float SeabedY = -12f;           // the trench floor the start section ends on
        const float MinHalfWidth = 7f;        // 13–14 m narrows for a ~7 m hull

        struct Sample { public Vector3 p; public float h; public float s; public float half; public float asym; public float curvature; }

        static Vector3 Dir(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); }
        static Vector3 RightOf(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, -Mathf.Sin(r)); }
        static float Rand(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        static List<Sample> BuildCentreline(System.Random rng)
        {
            const float ds = 2f;
            var list = new List<Sample>();
            Vector3 p = new Vector3(0f, 0f, CorridorStartZ);
            float h = 0f, s = 0f;
            list.Add(new Sample { p = p, h = h, s = s });

            void Straight(float len)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(len / ds));
                for (int i = 0; i < n; i++) { p += Dir(h) * ds; s += ds; list.Add(new Sample { p = p, h = h, s = s }); }
            }
            void Arc(float turn, float radius)
            {
                // Eased: the turn rate rises and falls smoothly over the arc (15 m easing at each end).
                float len = Mathf.Abs(turn * Mathf.Deg2Rad) * radius + 30f;
                int n = Mathf.Max(2, Mathf.CeilToInt(len / ds));
                float sumW = 0f;
                var w = new float[n];
                for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n; w[i] = Mathf.Sin(t * Mathf.PI); sumW += w[i]; }
                for (int i = 0; i < n; i++)
                {
                    float dh = turn * w[i] / sumW;
                    h += dh;
                    p += Dir(h) * ds; s += ds;
                    list.Add(new Sample { p = p, h = h, s = s, curvature = Mathf.Abs(dh / ds) });
                }
            }

            // Continue the start section's left bend, then the first right bend (level-designer).
            Arc(-30f, 60f); Straight(50f); Arc(45f, 70f);
            int lastSign = 1; float lastTurn = 45f;
            while (p.z < CorridorEndZ)
            {
                Straight(Rand(rng, lastTurn > 40f ? 70f : 40f, lastTurn > 40f ? 100f : 80f));
                if (p.z >= CorridorEndZ) break;
                int sign = rng.NextDouble() < 0.7 ? -lastSign : lastSign;
                if (p.x > 120f) sign = -1; else if (p.x < -120f) sign = 1;
                float mag = Rand(rng, 20f, 50f);
                float target = Mathf.Clamp(h + sign * mag, -35f, 35f);
                float turn = target - h;
                if (Mathf.Abs(turn) < 8f) { turn = -Mathf.Sign(h == 0f ? sign : h) * Rand(rng, 20f, 35f); }
                Arc(turn, Rand(rng, 45f, 90f));
                lastSign = (int)Mathf.Sign(turn); lastTurn = Mathf.Abs(turn);
            }

            // Width along the route: noise, narrows every 180–250 m, a wide stretch after each narrow.
            var narrows = new List<float>();
            for (float c = 230f; c < s - 60f; c += Rand(rng, 180f, 250f)) narrows.Add(c);
            float phase = Rand(rng, 0f, 6.28f);
            for (int i = 0; i < list.Count; i++)
            {
                Sample sm = list[i];
                float width = 21f + 3f * Mathf.Sin(sm.s / 120f * 2f * Mathf.PI + phase);
                foreach (float c in narrows)
                {
                    float len = 32f;
                    float d = sm.s - c;
                    float narrow = 1f - Mathf.Clamp01((Mathf.Abs(d) - len * 0.5f) / 30f);       // 30 m transitions
                    float wide = Mathf.Clamp01((d - len * 0.5f) / 30f) * (1f - Mathf.Clamp01((d - 110f) / 30f));
                    width = Mathf.Lerp(width, sm.curvature > 0.0001f ? 15f : 14f, narrow * narrow * (3f - 2f * narrow));
                    width = Mathf.Lerp(width, 31f, wide);
                }
                sm.half = Mathf.Max(width * 0.5f, MinHalfWidth);
                sm.asym = 0.15f * Mathf.Sin(sm.s / 90f + phase * 1.7f);   // one wall pulls back more than the other
                list[i] = sm;
            }
            return list;
        }

        static float HalfOnSide(Sample sm, int side) => Mathf.Max(MinHalfWidth, sm.half * (1f + side * sm.asym));

        static Sample At(List<Sample> line, float s)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, line.Count - 1);
            return line[i];
        }

        static void BuildCorridor(Transform worldRoot, System.Func<string, Transform> group, Material rockMat, Material seabedMat,
                                  Mesh fishMesh, Material fishMat, Material bigFishMat, Mesh jellyMesh, Material jellyMat)
        {
            var rng = new System.Random(4242);
            List<Sample> line = BuildCentreline(rng);
            float total = line[line.Count - 1].s;

            // Variant pool (base sizes; instances are scaled per axis).
            var slabs = new List<Mesh>(); var columns = new List<Mesh>(); var buttresses = new List<Mesh>(); var boulders = new List<Mesh>();
            for (int i = 0; i < 8; i++) slabs.Add(Save(BuildRock(new Piece("v", "slab", Kind.Slab, 0, 0, 0, 6, 20, 5, 0, 0.5f + 0.03f * i), 900 + i), "Var_Slab_" + i));
            for (int i = 0; i < 6; i++) columns.Add(Save(BuildRock(new Piece("v", "col", Kind.Column, 0, 0, 0, 4, 24, 4, 0, 0.6f + 0.02f * i), 920 + i), "Var_Column_" + i));
            for (int i = 0; i < 4; i++) buttresses.Add(Save(BuildRock(new Piece("v", "but", Kind.Buttress, 0, 0, 0, 8, 28, 8, 0, 0.6f), 940 + i), "Var_Buttress_" + i));
            for (int i = 0; i < 6; i++) boulders.Add(Save(BuildRock(new Piece("v", "bo", Kind.Boulder, 0, 0, 0, 3, 3, 3, 0, 0.7f + 0.02f * i), 960 + i), "Var_Boulder_" + i));
            Mesh shelfVar = Save(BuildRock(new Piece("v", "shelf", Kind.Shelf, 0, 0, 0, 10, 3, 8, 0, 0.55f), 980), "Var_Shelf");

            Transform walls = group("Corridor_Walls");
            Transform back = group("Corridor_Silhouettes");
            Transform marks = group("Corridor_Landmarks");
            int n = 0;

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

            // ---- wall rows
            foreach (int side in new[] { -1, 1 })
            {
                int lastType = -1, repeat = 0;
                float band = 0f;
                for (float s = 0f; s < total; s += Rand(rng, 4f, 6f))
                {
                    Sample sm = At(line, s);
                    if (Mathf.Repeat(s, 60f) < 5f) band = Rand(rng, -4f, 4f);   // change the top line every ~60 m
                    float half = HalfOnSide(sm, side);
                    int type;
                    do
                    {
                        double r = rng.NextDouble();
                        type = r < 0.45 ? 0 : r < 0.65 ? 1 : r < 0.75 ? 2 : 3;   // slab, column, buttress, foot boulder
                    } while (type == lastType && repeat >= 3);
                    repeat = type == lastType ? repeat + 1 : 1; lastType = type;
                    float k = Rand(rng, 0.85f, 1.2f);
                    float yaw = sm.h + Rand(rng, -12f, 12f);
                    float tilt = Rand(rng, -8f, 8f);
                    Vector3 right = RightOf(sm.h);
                    float inward = Mathf.Min(Rand(rng, 0f, 1.5f), Mathf.Max(0f, half - MinHalfWidth));
                    float outward = Rand(rng, 0f, 3f);
                    if (type == 3)
                    {
                        float bs = Rand(rng, 2f, 4.5f);
                        Vector3 bp = sm.p + right * side * (half + bs * 0.3f - inward * 0.3f);
                        bp.y = SeabedY + bs * 0.25f;
                        Place(walls, boulders[rng.Next(boulders.Count)], new Vector3(3, 3, 3), bp, Rand(rng, 0, 360), Rand(rng, -10, 10), new Vector3(bs, bs * Rand(rng, 0.7f, 1f), bs * Rand(rng, 0.8f, 1.2f)), ShadowCastingMode.On);
                        continue;
                    }
                    float height = (Rand(rng, 16f, 28f) + band) * k;
                    Vector3 size = type == 0 ? new Vector3(Rand(rng, 5f, 8f) * k, height, Rand(rng, 4f, 6f) * k)
                                 : type == 1 ? new Vector3(Rand(rng, 3.5f, 5f) * k, height * 1.1f, Rand(rng, 3.5f, 5f) * k)
                                 : new Vector3(Rand(rng, 7f, 9f) * k, height, Rand(rng, 6f, 8f) * k);
                    Vector3 pos = sm.p + right * side * (half + size.z * 0.5f - inward + outward);
                    pos.y = SeabedY - 1.5f + size.y * 0.5f;
                    Mesh m = type == 0 ? slabs[rng.Next(slabs.Count)] : type == 1 ? columns[rng.Next(columns.Count)] : buttresses[rng.Next(buttresses.Count)];
                    Vector3 baseSize = type == 0 ? new Vector3(6, 20, 5) : type == 1 ? new Vector3(4, 24, 4) : new Vector3(8, 28, 8);
                    // The slab's long side runs along the wall: yaw + 90 puts its x (width) along the tangent.
                    Place(walls, m, baseSize, pos, yaw + 90f, tilt, size, ShadowCastingMode.On);
                }
                // Back row: taller, sparser, for layered silhouettes in the fog.
                for (float s = 0f; s < total; s += Rand(rng, 8f, 12f))
                {
                    Sample sm = At(line, s);
                    float half = HalfOnSide(sm, side);
                    float height = Rand(rng, 16f, 28f) * 1.3f;
                    Vector3 size = new Vector3(Rand(rng, 7f, 10f), height, Rand(rng, 5f, 7f));
                    Vector3 pos = sm.p + RightOf(sm.h) * side * (half + 6f + Rand(rng, 5f, 10f));
                    pos.y = SeabedY - 1.5f + size.y * 0.5f;
                    Place(back, slabs[rng.Next(slabs.Count)], new Vector3(6, 20, 5), pos, sm.h + 90f + Rand(rng, -15f, 15f), Rand(rng, -6f, 6f), size, ShadowCastingMode.Off);
                }
            }

            // ---- landmarks every ~120–160 m: silhouette at bends, gates after narrows, boulder fields, overhangs
            float nextMark = 120f, lastOverhang = 0f;
            for (int i = 1; i < line.Count - 1; i++)
            {
                Sample sm = line[i];
                if (sm.s < nextMark) continue;
                Vector3 right = RightOf(sm.h);
                bool narrow = sm.half < 8.5f;
                bool bend = sm.curvature > 0.02f;
                if (bend)
                {
                    // Tall silhouette on the outer side of the bend.
                    int outer = line[i + 1].h > sm.h ? -1 : 1;
                    Vector3 pos = sm.p + right * outer * (HalfOnSide(sm, outer) + 8f); pos.y = SeabedY - 1.5f + 18f;
                    Place(marks, columns[rng.Next(columns.Count)], new Vector3(4, 24, 4), pos, Rand(rng, 0, 360), Rand(rng, -4, 4), new Vector3(7f, 36f, 6f), ShadowCastingMode.Off);
                }
                else if (narrow)
                {
                    // Buttress gate: one on each side, just outside the narrow's clear width.
                    foreach (int side in new[] { -1, 1 })
                    {
                        Vector3 pos = sm.p + right * side * (HalfOnSide(sm, side) + 4.5f); pos.y = SeabedY - 1.5f + 15f;
                        Place(marks, buttresses[rng.Next(buttresses.Count)], new Vector3(8, 28, 8), pos, sm.h + Rand(rng, -20, 20), Rand(rng, -5, 5), new Vector3(9f, 30f, 9f), ShadowCastingMode.On);
                    }
                }
                else if (sm.half >= 10f && sm.s - lastOverhang > 350f)
                {
                    // Overhang from one wall, high above the hull (top of hull ≈ 6.5 m).
                    int side = rng.NextDouble() < 0.5 ? -1 : 1;
                    Vector3 pos = sm.p + right * side * (HalfOnSide(sm, side) - 2f); pos.y = 16f;
                    Place(marks, shelfVar, new Vector3(10, 3, 8), pos, sm.h + 90f, Rand(rng, -6, 6), new Vector3(10f, 3f, 8f), ShadowCastingMode.On);
                    lastOverhang = sm.s;
                }
                else
                {
                    // Boulder field outside a 12 m clear lane.
                    for (int b = 0; b < 8; b++)
                    {
                        float off = Rand(rng, 6f, Mathf.Max(6.5f, sm.half - 1.5f)) * (rng.NextDouble() < 0.5 ? -1 : 1);
                        float bs = Rand(rng, 1.5f, 3.5f);
                        Vector3 pos = sm.p + right * off + Dir(sm.h) * Rand(rng, -15f, 15f); pos.y = SeabedY + bs * 0.25f;
                        Place(marks, boulders[rng.Next(boulders.Count)], new Vector3(3, 3, 3), pos, Rand(rng, 0, 360), Rand(rng, -10, 10), new Vector3(bs, bs * 0.8f, bs), ShadowCastingMode.On);
                    }
                }
                nextMark = sm.s + Rand(rng, 120f, 160f);
            }

            // ---- seabed tiles (100 m), only near the route
            Transform seabed = group("Seabed");
            float minX = float.MaxValue, maxX = float.MinValue;
            foreach (var sm in line) { minX = Mathf.Min(minX, sm.p.x); maxX = Mathf.Max(maxX, sm.p.x); }
            for (float tz = 120f; tz < CorridorEndZ + 60f; tz += 100f)
                for (float tx = Mathf.Floor((minX - 90f) / 100f) * 100f; tx < maxX + 90f; tx += 100f)
                {
                    if (!NearRoute(line, tx, tz, 100f, 90f)) continue;
                    var mesh = Save(BuildSeabedTile(line, tx, tz, 100f, 4f), "Seabed_" + tx + "_" + tz);
                    var go = new GameObject("SB_" + tx + "_" + tz);
                    go.transform.SetParent(seabed, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterial = seabedMat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true;
                }

            // ---- sea life along the route
            Transform life = group("Life");
            int seed = 500;
            for (float s = 60f; s < total; s += Rand(rng, 60f, 90f))
            {
                Sample sm = At(line, s);
                float off = Rand(rng, -0.5f, 0.5f) * sm.half;
                if (Mathf.Abs(off) < 4f) off = 4f * Mathf.Sign(off == 0 ? 1 : off);   // keep the lane ahead clearer
                Vector3 pos = sm.p + RightOf(sm.h) * off; pos.y = Rand(rng, -8f, 4f);
                var school = new GameObject("School_R" + seed).AddComponent<FishSchool>();
                school.transform.SetParent(life, false);
                school.transform.localPosition = pos;
                school.transform.localRotation = Quaternion.Euler(0f, sm.h, 0f);
                school.fishMesh = fishMesh; school.material = fishMat; school.count = rng.Next(20, 41);
                school.areaSize = new Vector3(Mathf.Min(10f, sm.half), 5f, 14f); school.seed = seed++;
            }
            for (float s = 150f; s < total; s += Rand(rng, 150f, 200f))
            {
                Sample sm = At(line, s);
                Vector3 pos = sm.p; pos.y = Rand(rng, 2f, 8f);
                var jellies = new GameObject("Jellyfish_R" + seed).AddComponent<JellyfishField>();
                jellies.transform.SetParent(life, false);
                jellies.transform.localPosition = pos;
                jellies.transform.localRotation = Quaternion.Euler(0f, sm.h, 0f);
                jellies.jellyMesh = jellyMesh; jellies.material = jellyMat; jellies.count = rng.Next(3, 8);
                jellies.areaSize = new Vector3(Mathf.Min(12f, sm.half * 1.4f), 8f, 30f); jellies.seed = seed++;
            }
            for (float s = 300f; s < total; s += Rand(rng, 300f, 400f))
            {
                Sample sm = At(line, s);
                if (sm.half < 10f) continue;   // never in narrows
                var cruisers = new GameObject("Cruisers_R" + seed).AddComponent<FishCruisers>();
                cruisers.transform.SetParent(life, false);
                cruisers.transform.localPosition = sm.p + Vector3.up * 1.5f;
                cruisers.transform.localRotation = Quaternion.Euler(0f, sm.h, 0f);
                cruisers.fishMesh = fishMesh; cruisers.material = bigFishMat; cruisers.count = 2; cruisers.seed = seed++;
            }
            Debug.Log($"[UnderwaterWorldBuilder] corridor {total:F0} m, end z {line[line.Count - 1].p.z:F0}, end x {line[line.Count - 1].p.x:F0}, rocks {n}");
        }

        static bool NearRoute(List<Sample> line, float tx, float tz, float tile, float margin)
        {
            foreach (var sm in line)
                if (sm.p.z > tz - margin && sm.p.z < tz + tile + margin && sm.p.x > tx - margin && sm.p.x < tx + tile + margin)
                    return true;
            return false;
        }

        static Mesh BuildSeabedTile(List<Sample> line, float x0, float z0, float tile, float cell)
        {
            int nCells = Mathf.RoundToInt(tile / cell);
            var hgt = new Vector3[(nCells + 1) * (nCells + 1)];
            for (int j = 0; j <= nCells; j++)
                for (int i = 0; i <= nCells; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell;
                    // Nearest route sample by z (the route always moves forward in z).
                    Sample near = line[0];
                    float best = float.MaxValue;
                    foreach (var sm in line)
                    {
                        float dz = sm.p.z - z;
                        if (dz < -40f || dz > 40f) continue;
                        float d = (sm.p.x - x) * (sm.p.x - x) + dz * dz;
                        if (d < best) { best = d; near = sm; }
                    }
                    float lateral = Mathf.Sqrt(best);
                    float n = Fbm(new Vector3(x * 0.08f, 0f, z * 0.08f), 77) * 2f - 1f;
                    float rise = Mathf.Clamp01((lateral - (near.half - 2f)) / 14f) * 4f;   // talus apron toward the walls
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
    }
}
