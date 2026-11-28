using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Sea
{
    /// <summary>
    /// The canyon network as data (MAIN_GDD: Kanyon ağı): passages (centre lines with a half width), clearings,
    /// junctions, dead-end bulbs and the station. Written by the Editor world builder together with the rocks, read at
    /// runtime by the submarine (it may not leave the network) and by the minimap. Top-down, simulation space (x, z),
    /// metres; the start section is the first passage.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Canyon Map", fileName = "Env_CanyonMap")]
    public sealed class CanyonMapData : ScriptableObject
    {
        /// <summary>Station: the exit (2026-11-28: the open ocean at the north end, no longer a research station).
        /// Waypoint: a point where a passage changes width (the narrowing exit corridor); it opens nothing.</summary>
        public enum NodeKind { Start, Junction, Clearing, DeadEnd, Station, Waypoint }

        [Serializable]
        public sealed class Node
        {
            public string id;
            public Vector2 pos;
            public NodeKind kind;
            /// <summary>Open radius around the node, metres (junctions: the widened crossing).</summary>
            public float radius;
        }

        [Serializable]
        public sealed class Edge
        {
            public string a, b;
            public float half;
            /// <summary>Centre line, about 2 m apart, from node a to node b.</summary>
            public Vector2[] points;
            [NonSerialized] public Rect box;   // centre line bounds grown by the half width (built on first use)
        }

        public Node[] nodes = new Node[0];
        public Edge[] edges = new Edge[0];
        [Tooltip("Node ids of the shortest way from the start to the station (for reference; never shown in game).")]
        public string[] correctRoute = new string[0];
        public Vector2 boundsMin, boundsMax;

        bool prepared;

        public Node Find(string id) => Array.Find(nodes, n => n.id == id);
        public Node Station => Array.Find(nodes, n => n.kind == NodeKind.Station);
        public Node StartNode => Array.Find(nodes, n => n.kind == NodeKind.Start);

        void Prepare()
        {
            if (prepared)
                return;
            foreach (Edge e in edges)
            {
                if (e.points == null || e.points.Length == 0) { e.box = Rect.zero; continue; }
                Vector2 mn = e.points[0], mx = e.points[0];
                foreach (Vector2 p in e.points) { mn = Vector2.Min(mn, p); mx = Vector2.Max(mx, p); }
                mn -= Vector2.one * e.half; mx += Vector2.one * e.half;
                e.box = Rect.MinMaxRect(mn.x, mn.y, mx.x, mx.y);
            }
            prepared = true;
        }

        void OnValidate() => prepared = false;
        void OnEnable() => prepared = false;

        /// <summary>
        /// Distance from <paramref name="p"/> to the open water of the network: negative inside (how far from the
        /// nearest side), positive outside. <paramref name="skipEdge"/> / <paramref name="skipNode"/> leave one shape out.
        /// </summary>
        public float SignedDistance(Vector2 p, int skipEdge = -1, int skipNode = -1)
        {
            Prepare();
            float best = float.MaxValue;
            for (int i = 0; i < edges.Length; i++)
            {
                if (i == skipEdge) continue;
                Edge e = edges[i];
                if (e.points == null || e.points.Length == 0) continue;
                // Cheap reject: the box distance is a lower bound.
                float bx = Mathf.Max(e.box.xMin - p.x, 0f, p.x - e.box.xMax);
                float by = Mathf.Max(e.box.yMin - p.y, 0f, p.y - e.box.yMax);
                // Lower bound of this passage's distance: outside its grown box at least the box distance, inside it
                // at least -half. Skip it when even that cannot beat what was found.
                float boxDist = Mathf.Sqrt(bx * bx + by * by);
                float lower = boxDist > 0f ? boxDist : -e.half;
                if (lower >= best)
                    continue;
                float d = DistanceToLine(e.points, p, out _) - e.half;
                if (d < best) best = d;
            }
            for (int i = 0; i < nodes.Length; i++)
            {
                if (i == skipNode || nodes[i].radius <= 0f) continue;
                float d = Vector2.Distance(p, nodes[i].pos) - nodes[i].radius;
                if (d < best) best = d;
            }
            return best;
        }

        /// <summary>
        /// The nearest point to <paramref name="p"/> that is at least <paramref name="inset"/> metres inside the open
        /// water (p itself when it already is).
        /// </summary>
        public Vector2 ClosestInside(Vector2 p, float inset)
        {
            if (SignedDistance(p) <= -inset)
                return p;
            Vector2 best = p;
            float bestD = float.MaxValue;
            foreach (Edge e in edges)
            {
                float r = e.half - inset;
                if (r <= 0f || e.points == null || e.points.Length == 0) continue;
                DistanceToLine(e.points, p, out Vector2 axis);
                Vector2 d = p - axis;
                Vector2 c = d.sqrMagnitude > 1e-6f ? axis + d.normalized * r : axis;
                float dist = (c - p).sqrMagnitude;
                if (dist < bestD) { bestD = dist; best = c; }
            }
            foreach (Node n in nodes)
            {
                float r = n.radius - inset;
                if (r <= 0f) continue;
                Vector2 d = p - n.pos;
                Vector2 c = d.sqrMagnitude > 1e-6f ? n.pos + d.normalized * r : n.pos;
                float dist = (c - p).sqrMagnitude;
                if (dist < bestD) { bestD = dist; best = c; }
            }
            return best;
        }

        public static float DistanceToLine(Vector2[] pts, Vector2 p, out Vector2 closest)
        {
            closest = pts[0];
            float best = float.MaxValue;
            for (int i = 0; i + 1 < pts.Length; i++)
            {
                Vector2 a = pts[i], ab = pts[i + 1] - a;
                float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                Vector2 c = a + ab * t;
                float d = (p - c).sqrMagnitude;
                if (d < best) { best = d; closest = c; }
            }
            if (pts.Length == 1)
                best = (p - pts[0]).sqrMagnitude;
            return Mathf.Sqrt(best);
        }

        /// <summary>A smooth curve (Catmull-Rom) through the control points, resampled every <paramref name="step"/> metres.</summary>
        public static Vector2[] SmoothLine(IList<Vector2> ctrl, float step)
        {
            var dense = new List<Vector2>();
            int n = ctrl.Count;
            for (int i = 0; i + 1 < n; i++)
            {
                Vector2 p0 = ctrl[Mathf.Max(0, i - 1)], p1 = ctrl[i], p2 = ctrl[i + 1], p3 = ctrl[Mathf.Min(n - 1, i + 2)];
                int k = Mathf.Max(4, Mathf.CeilToInt(Vector2.Distance(p1, p2) / (step * 0.25f)));
                for (int j = 0; j < k; j++)
                {
                    float t = j / (float)k, t2 = t * t, t3 = t2 * t;
                    dense.Add(0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3));
                }
            }
            dense.Add(ctrl[n - 1]);
            var outPts = new List<Vector2> { dense[0] };
            float acc = 0f;
            for (int i = 1; i < dense.Count; i++)
            {
                acc += Vector2.Distance(dense[i - 1], dense[i]);
                if (acc >= step) { outPts.Add(dense[i]); acc = 0f; }
            }
            if (outPts[outPts.Count - 1] != dense[dense.Count - 1])
                outPts.Add(dense[dense.Count - 1]);
            return outPts.ToArray();
        }
    }
}
