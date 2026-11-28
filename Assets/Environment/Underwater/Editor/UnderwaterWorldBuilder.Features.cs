// Depth features of the ocean map (2026-11-28, user decision: the map gets depth variety, never blocking):
// - ridge: a low sand hump across a passage (crest about 1.4 m under the keel at the start depth); a crew that has
//   dived has to nose up to get over it;
// - arch: a rock bridge over a passage, its underside about 4.5 m over the conning tower at the start depth; a crew
//   that has climbed high has to dive a little to pass under it.
// Places come from the level-designer layout (FeatureSpots in UnderwaterWorldBuilder.Network.cs).
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        struct FeatureSpot
        {
            public string a, b; public float t; public bool arch; public float length;
            public FeatureSpot(string a, string b, float t, bool arch, float length) { this.a = a; this.b = b; this.t = t; this.arch = arch; this.length = length; }
        }

        const float RidgeHeight = 3.0f;        // crest over the sand around it (floor -6, crest about -3, keel -1.6)
        const float ArchUnderside = 11f;       // y of the arch's underside (conning tower top ≈ 6.5 at the start depth)

        struct PlacedFeature { public Vector2 c, tangent; public float half, length; public bool arch; }
        static readonly List<PlacedFeature> s_Features = new List<PlacedFeature>();

        /// <summary>Resolves the feature spots on the built passages (call after the map data is built).</summary>
        static void PrepareFeatures(CanyonMapData map)
        {
            s_Features.Clear();
            foreach (FeatureSpot f in FeatureSpots)
            {
                CanyonMapData.Edge e = System.Array.Find(map.edges, x => (x.a == f.a && x.b == f.b) || (x.a == f.b && x.b == f.a));
                if (e == null || e.points.Length < 3) { Debug.LogWarning($"[UnderwaterWorldBuilder] feature on missing passage {f.a}-{f.b}"); continue; }
                float t = e.a == f.a ? f.t : 1f - f.t;
                int i = Mathf.Clamp(Mathf.RoundToInt(t * (e.points.Length - 1)), 1, e.points.Length - 2);
                s_Features.Add(new PlacedFeature
                {
                    c = e.points[i], tangent = (e.points[i + 1] - e.points[i - 1]).normalized,
                    half = e.half, length = Mathf.Max(8f, f.length), arch = f.arch,
                });
            }
        }

        /// <summary>Extra floor height from the ridges at (x, z): a smooth hump across the passage (cosine profile).</summary>
        static float RidgeLift(float x, float z)
        {
            float lift = 0f;
            var p = new Vector2(x, z);
            foreach (PlacedFeature f in s_Features)
            {
                if (f.arch) continue;
                Vector2 d = p - f.c;
                float along = Vector2.Dot(d, f.tangent);
                float across = Mathf.Abs(Vector2.Dot(d, new Vector2(f.tangent.y, -f.tangent.x)));
                if (Mathf.Abs(along) > f.length * 0.5f || across > f.half + 18f) continue;
                float u = along / (f.length * 0.5f);
                float hump = 0.5f + 0.5f * Mathf.Cos(u * Mathf.PI);
                float fade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(f.half + 6f, f.half + 18f, across));
                lift = Mathf.Max(lift, RidgeHeight * hump * fade);
            }
            return lift;
        }

        /// <summary>Rock arches: a pillar against each wall and a thick layered span over the passage.</summary>
        static void BuildArches(Transform parent, Material rockMat, CanyonMapData map)
        {
            int k = 0;
            foreach (PlacedFeature f in s_Features)
            {
                if (!f.arch) continue;
                float yaw = Mathf.Atan2(f.tangent.x, f.tangent.y) * Mathf.Rad2Deg;
                var nrm = new Vector2(f.tangent.y, -f.tangent.x);
                float span = f.half * 2f + 10f;
                // span: a slab lying across the passage, its underside at ArchUnderside
                float thick = 6f;
                var spanPiece = new Piece("Arch", "Arch_Span_" + k, Kind.Shelf, 0, 0, 0, span, thick, Mathf.Min(f.length, 12f), 0, 0.55f);
                Mesh spanMesh = Save(BuildRock(spanPiece, 980 + k), "Arch_Span_" + k);
                AddRenderer(parent, "Arch_Span_" + k, spanMesh, rockMat, X0Z(f.c, ArchUnderside + thick * 0.5f), yaw, ShadowCastingMode.On);   // local X runs across the passage
                foreach (int side in new[] { -1, 1 })
                {
                    Vector2 foot = f.c + nrm * side * (f.half + 3.5f);
                    float h = ArchUnderside + thick - SeabedY + 2f;
                    var pillar = new Piece("Arch", "Arch_Pillar_" + k + (side < 0 ? "L" : "R"), Kind.Column, 0, 0, 0, 7f, h, 9f, 0, 0.6f);
                    Mesh pm = Save(BuildRock(pillar, 990 + k * 2 + (side < 0 ? 0 : 1)), pillar.name);
                    AddRenderer(parent, pillar.name, pm, rockMat, X0Z(foot, SeabedY - 1.5f + h * 0.5f), yaw, ShadowCastingMode.On);
                }
                k++;
            }
            if (k > 0) Debug.Log($"[UnderwaterWorldBuilder] {k} rock arches");
        }
    }
}
