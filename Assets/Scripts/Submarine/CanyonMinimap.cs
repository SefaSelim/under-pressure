using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The minimap of the canyon network (MAIN_GDD: Kanyon ağı — minimap): a top-down picture of the passages,
    /// clearings and the station drawn from <see cref="CanyonMapData"/>, plus where the submarine is and where it points.
    /// It is not shown anywhere yet (the user will choose where it goes); a screen or a cabin display reads
    /// <see cref="MapTexture"/> and the positions below.
    /// </summary>
    /// <remarks>
    /// Positions are given in map coordinates 0–1 (u to the east, v to the north) over the network's bounds plus a
    /// margin, so the same numbers work for any display size. The texture is made once, on first use.
    /// Every peer can draw it: it only reads the drive's simulated pose.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CanyonMinimap : MonoBehaviour
    {
        public CanyonMapData map;
        public SubmarineDrive drive;

        [Tooltip("Texture size along the longer side, pixels.")]
        public int resolution = 512;
        [Tooltip("Margin around the network, metres.")]
        public float margin = 30f;
        public Color rockColor = new Color(0.02f, 0.05f, 0.06f, 1f);
        public Color waterColor = new Color(0.10f, 0.42f, 0.44f, 1f);
        public Color edgeColor = new Color(0.30f, 0.75f, 0.72f, 1f);
        public Color stationColor = new Color(1f, 0.75f, 0.25f, 1f);
        [Tooltip("Mark the station on the picture (off = the crew must find it).")]
        public bool showStation = true;

        Texture2D texture;
        Vector2 min, size;

        /// <summary>The map picture (made on first use).</summary>
        public Texture2D MapTexture
        {
            get
            {
                if (texture == null)
                    Draw();
                return texture;
            }
        }

        /// <summary>World size the picture covers, metres (x = east-west, y = north-south).</summary>
        public Vector2 WorldSize { get { Frame(); return size; } }

        /// <summary>A simulation-space position (x, z) as map coordinates 0–1.</summary>
        public Vector2 ToMap(Vector2 world)
        {
            Frame();
            return new Vector2((world.x - min.x) / size.x, (world.y - min.y) / size.y);
        }

        /// <summary>The submarine on the map, 0–1.</summary>
        public Vector2 SubmarinePosition => drive != null ? ToMap(SimXZ()) : Vector2.zero;

        /// <summary>Which way the bow points, degrees clockwise from map north.</summary>
        public float SubmarineHeading => drive != null ? drive.SimHeading : 0f;

        public Vector2 StationPosition => map != null && map.Station != null ? ToMap(map.Station.pos) : Vector2.zero;
        public Vector2 StartPosition => map != null && map.StartNode != null ? ToMap(map.StartNode.pos) : Vector2.zero;

        Vector2 SimXZ()
        {
            Vector3 p = drive.SimPosition3;
            return new Vector2(p.x, p.z);
        }

        void Frame()
        {
            if (map == null)
            {
                min = Vector2.zero; size = Vector2.one;
                return;
            }
            min = map.boundsMin - Vector2.one * margin;
            size = map.boundsMax - map.boundsMin + Vector2.one * margin * 2f;
            size.x = Mathf.Max(size.x, 1f); size.y = Mathf.Max(size.y, 1f);
        }

        /// <summary>World position (x, z) of the picture's lower-left corner, metres.</summary>
        public Vector2 WorldMin { get { Frame(); return min; } }

        /// <summary>
        /// Signed distance to the open water (metres; negative in the water, positive in the rock) on a grid over the
        /// picture's frame, row by row from the south-west corner. Only pixels within <paramref name="reach"/> metres
        /// (at least two pixels) of a passage are measured; the rest stay float.MaxValue. The sonar screen builds its 3D
        /// terrain from it.
        /// </summary>
        public float[] DistanceField(float metresPerPixel, out int w, out int h, float reach = 0f)
        {
            Frame();
            w = Mathf.Max(1, Mathf.RoundToInt(size.x / metresPerPixel));
            h = Mathf.Max(1, Mathf.RoundToInt(size.y / metresPerPixel));
            int width = w, height = h;
            var dist = new float[w * h];
            for (int i = 0; i < dist.Length; i++) dist[i] = float.MaxValue;

            // Each shape only touches the pixels near it.
            void Stamp(Vector2 a, Vector2 b, float r)
            {
                float grow = r + Mathf.Max(2f * metresPerPixel, reach);
                Vector2 lo = Vector2.Min(a, b) - Vector2.one * grow;
                Vector2 hi = Vector2.Max(a, b) + Vector2.one * grow;
                int x0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - min.x) / metresPerPixel));
                int x1 = Mathf.Min(width - 1, Mathf.CeilToInt((hi.x - min.x) / metresPerPixel));
                int y0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - min.y) / metresPerPixel));
                int y1 = Mathf.Min(height - 1, Mathf.CeilToInt((hi.y - min.y) / metresPerPixel));
                Vector2 ab = b - a;
                float len2 = ab.sqrMagnitude;
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        var p = new Vector2(min.x + (x + 0.5f) * metresPerPixel, min.y + (y + 0.5f) * metresPerPixel);
                        float t = len2 > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2) : 0f;
                        float d = Vector2.Distance(p, a + ab * t) - r;
                        int k = y * width + x;
                        if (d < dist[k]) dist[k] = d;
                    }
            }
            if (map != null)
            {
                foreach (CanyonMapData.Edge e in map.edges)
                    for (int i = 0; i + 1 < e.points.Length; i++)
                        Stamp(e.points[i], e.points[i + 1], e.half);
                foreach (CanyonMapData.Node n in map.nodes)
                    if (n.radius > 0f)
                        Stamp(n.pos, n.pos, n.radius);
            }
            return dist;
        }

        void Draw()
        {
            Frame();
            float metresPerPixel = Mathf.Max(size.x, size.y) / Mathf.Max(16, resolution);
            float[] dist = DistanceField(metresPerPixel, out int w, out int h);
            var px = new Color[w * h];
            float edgeWidth = 1.5f * metresPerPixel;
            for (int i = 0; i < px.Length; i++)
            {
                float d = dist[i];
                Color c = d > 0f ? rockColor : waterColor;
                float e = 1f - Mathf.Clamp01(Mathf.Abs(d) / edgeWidth);
                px[i] = Color.Lerp(c, edgeColor, e);
            }
            if (showStation && map != null && map.Station != null)
            {
                Vector2 s = map.Station.pos;
                int cx = Mathf.RoundToInt((s.x - min.x) / metresPerPixel), cy = Mathf.RoundToInt((s.y - min.y) / metresPerPixel);
                int r = Mathf.Max(2, Mathf.RoundToInt(6f / metresPerPixel));
                for (int y = -r; y <= r; y++)
                    for (int x = -r; x <= r; x++)
                        if (x * x + y * y <= r * r && cx + x >= 0 && cx + x < w && cy + y >= 0 && cy + y < h)
                            px[(cy + y) * w + cx + x] = stationColor;
            }
            texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "CanyonMinimap", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels(px);
            texture.Apply(false, false);   // kept readable: a display may sample it
        }

        void OnDestroy()
        {
            if (texture != null)
                Destroy(texture);
        }
    }
}
