// The canyon corridor's centreline and width (MAIN_GDD: Kanyon), shared by the Editor world builder (which places
// the rock walls along it) and the submarine (which keeps the hull inside the canyon, see CanyonLane).
// Deterministic: the builder seeds System.Random(4242) and calls BuildCentreline first, so both get the same route.
using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Sea
{
    public static class CanyonRoute
    {
        public const float CorridorStartZ = 95f;
        public const float CorridorEndZ = 1350f;
        public const float MinHalfWidth = 7f;        // 13–14 m narrows for a ~7 m hull
        public const int Seed = 4242;

        public struct Sample { public Vector3 p; public float h; public float s; public float half; public float asym; public float curvature; }

        public static Vector3 Dir(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)); }
        public static Vector3 RightOf(float h) { float r = h * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0f, -Mathf.Sin(r)); }
        static float Rand(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        /// <summary>The route as the builder made it (a fresh generator with <see cref="Seed"/>).</summary>
        public static List<Sample> Build() => BuildCentreline(new System.Random(Seed));

        public static List<Sample> BuildCentreline(System.Random rng)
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

        public static float HalfOnSide(Sample sm, int side) => Mathf.Max(MinHalfWidth, sm.half * (1f + side * sm.asym));
    }
}
