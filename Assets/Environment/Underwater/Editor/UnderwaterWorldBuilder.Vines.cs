// Glowing vines on the canyon walls (2026-11-28, user: "like Minecraft glow berries, underwater fireflies"): thin
// vines hang down the rock faces with small amber berries that glow and twinkle (shader glow breathing, out of step
// along the wall), plus a few small real lights among them that breathe and blink (GlowPulse) and softly light the
// rock and the sand, so the passage reads as a corridor. Every vine is laid onto the rock surface found by rays
// (temporary colliders on the walls and the canyon sides), so nothing hangs in the water. Visual only, group Flora.
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        static void BuildGlowVines(Transform world, Transform flora, CanyonMapData map, System.Random rng)
        {
            Material vineMat = LitMaterial("M_Env_GlowVine", new Color(1f, 1f, 1f), m =>
            {
                m.SetFloat("_Wrap", 0.5f); m.SetFloat("_AmbientStrength", AmbientWorld * 1.2f);
                m.SetColor("_EmissionColor", new Color(1.0f, 0.72f, 0.28f) * 3.2f);
                m.SetFloat("_EmissionMask", 1f); m.SetFloat("_GlowBreath", 0.85f); m.SetFloat("_GlowBreathSpeed", 2.2f);
                m.SetFloat("_Cull", (float)CullMode.Off); m.SetFloat("_TwoSided", 1f);
                m.SetVector("_SnapRes", SnapRes);
                m.enableInstancing = true;
            });

            // Temporary colliders on the rock and the ground, for the rays (removed again below).
            var temp = new List<MeshCollider>();
            foreach (string g in new[] { "Network_Walls", "Network_Clearings", "Seabed" })
            {
                Transform t = world.Find(g);
                if (t == null) continue;
                foreach (MeshFilter mf in t.GetComponentsInChildren<MeshFilter>())
                    if (mf.sharedMesh != null && mf.GetComponent<Collider>() == null)
                    {
                        var mc = mf.gameObject.AddComponent<MeshCollider>();
                        mc.sharedMesh = mf.sharedMesh;
                        temp.Add(mc);
                    }
            }
            Physics.SyncTransforms();
            // The layered rocks fold some faces inward: rays must stop at the first surface whichever way it faces,
            // or a vine could be laid on an inner fold, hidden inside the rock.
            bool backfaces = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;

            Transform lights = Child(flora, "Glow_Lights");
            Transform vinesRoot = Child(flora, "Glow_Vines");
            var chunks = new Dictionary<(int, int), MeshBits>();
            int vines = 0, berries = 0, lightCount = 0;
            Color stem = new Color(0.20f, 0.30f, 0.13f, 0f), leaf = new Color(0.26f, 0.40f, 0.16f, 0f);

            // One vine: start on the wall at height h along the ray from c in direction dir, then follow the rock down.
            void Vine(Vector2 c, Vector2 dir, float reach)
            {
                float floor = FloorHeight(map, c.x, c.y);
                float h = floor + Rand(rng, 3.5f, 10f);
                var d3 = new Vector3(dir.x, 0f, dir.y);
                if (!Physics.Raycast(new Vector3(c.x, h, c.y), d3, out RaycastHit hit, reach)) return;
                var pts = new List<Vector3>();
                float length = Rand(rng, 2.5f, 6.5f);
                Vector3 p = hit.point - d3 * 0.06f;
                pts.Add(p);
                for (float down = 0.4f; down <= length; down += 0.4f)
                {
                    Vector3 o = new Vector3(p.x, hit.point.y - down, p.z) - d3 * 1.2f;
                    if (o.y < floor + 0.6f) break;
                    if (!Physics.Raycast(o, d3, out RaycastHit h2, 3f)) break;   // a gap: the vine ends at the edge
                    pts.Add(h2.point - d3 * 0.06f + new Vector3(Rand(rng, -0.05f, 0.05f), 0f, Rand(rng, -0.05f, 0.05f)));
                }
                if (pts.Count < 4) return;
                var key = (Mathf.FloorToInt(c.x / 40f), Mathf.FloorToInt(c.y / 40f));
                if (!chunks.TryGetValue(key, out MeshBits b)) chunks[key] = b = new MeshBits();
                Vector3 side = Vector3.Cross(Vector3.up, d3).normalized * 0.03f;
                for (int i = 0; i + 1 < pts.Count; i++)
                {
                    b.Quad(pts[i] - side, pts[i] + side, pts[i + 1] - side, pts[i + 1] + side, stem, stem, stem, stem);
                    if (rng.NextDouble() < 0.45)   // a small leaf
                    {
                        Vector3 m = (pts[i] + pts[i + 1]) * 0.5f, s = side.normalized * (rng.NextDouble() < 0.5 ? 1f : -1f);
                        b.Tri(m, m + s * 0.16f + Vector3.down * 0.05f - d3 * 0.04f, m + Vector3.down * 0.12f, leaf, leaf, leaf);
                    }
                    if (i > 0 && rng.NextDouble() < 0.7)   // a cluster of glowing berries
                    {
                        int n = rng.Next(1, 4);
                        for (int k = 0; k < n; k++)
                        {
                            Vector3 bc = pts[i] - d3 * Rand(rng, 0.06f, 0.14f) + new Vector3(Rand(rng, -0.08f, 0.08f), Rand(rng, -0.1f, 0f), Rand(rng, -0.08f, 0.08f));
                            Berry(b, bc, Rand(rng, 0.09f, 0.15f));
                            berries++;
                        }
                    }
                }
                vines++;
                if (vines % 3 == 0)
                {
                    var l = new GameObject("Glow_Light_" + (lightCount++).ToString("000")).AddComponent<Light>();
                    l.transform.SetParent(lights, false);
                    l.transform.localPosition = pts[pts.Count / 2] - d3 * 0.7f;
                    l.type = LightType.Point; l.color = new Color(1f, 0.72f, 0.32f);
                    l.intensity = 0.9f; l.range = 7.5f; l.shadows = LightShadows.None;
                    l.lightmapBakeType = LightmapBakeType.Realtime;
                    l.gameObject.AddComponent<UniversalAdditionalLightData>();
                    l.gameObject.AddComponent<GlowPulse>();
                }
            }

            for (int ei = 1; ei < map.edges.Length; ei++)
            {
                CanyonMapData.Edge e = map.edges[ei];
                float length = (e.points.Length - 1) * 2f;
                int sideFlip = rng.Next(2) * 2 - 1;
                for (float s = Rand(rng, 4f, 10f); s < length; s += Rand(rng, 9f, 16f))
                {
                    int i = Mathf.Clamp(Mathf.RoundToInt(s / 2f), 0, e.points.Length - 2);
                    Vector2 c = e.points[i];
                    if (OceanFall(map, c.x, c.y) > 0f) continue;
                    Vector2 t = (e.points[i + 1] - e.points[i]).normalized;
                    Vector2 nrm = new Vector2(t.y, -t.x) * sideFlip;
                    Vine(c, nrm, e.half + 14f);
                    sideFlip = -sideFlip;
                }
            }
            foreach (CanyonMapData.Node n in map.nodes)
            {
                if (n.kind != CanyonMapData.NodeKind.Clearing) continue;
                for (float s = 0f; s < 2f * Mathf.PI * n.radius; s += Rand(rng, 10f, 16f))
                {
                    float a = s / n.radius;
                    Vine(n.pos, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), n.radius + 14f);
                }
            }

            foreach (var kv in chunks)
            {
                string name = "Vines_" + kv.Key.Item1 + "_" + kv.Key.Item2;
                AddRenderer(vinesRoot, name, Save(kv.Value.ToMesh(), name), vineMat, Vector3.zero, 0f, ShadowCastingMode.Off);
            }
            Physics.queriesHitBackfaces = backfaces;
            foreach (MeshCollider mc in temp) Object.DestroyImmediate(mc);
            Debug.Log($"[UnderwaterWorldBuilder] glow vines: {vines} vines, {berries} berries, {lightCount} lights, {chunks.Count} chunks");
        }

        /// <summary>A small faceted berry (octahedron), fully glowing (alpha 1).</summary>
        static void Berry(MeshBits b, Vector3 c, float r)
        {
            Color glow = new Color(1f, 0.86f, 0.55f, 1f);
            Vector3 up = c + Vector3.up * r * 1.1f, dn = c + Vector3.down * r * 1.1f;
            Vector3[] ring = { c + Vector3.right * r, c + Vector3.forward * r, c + Vector3.left * r, c + Vector3.back * r };
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = ring[i], d = ring[(i + 1) % 4];
                b.Tri(up, d, a, glow, glow, glow);
                b.Tri(dn, a, d, glow, glow, glow);
            }
        }
    }
}
