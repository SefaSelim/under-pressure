using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The space the submarine's centre may move in: the open water of the canyon network
    /// (MAIN_GDD: Kanyon ağı — ağın dışına çıkılamaz). The rock walls stop the hull where they stand; between two wall
    /// rocks there are gaps, so this lane closes them like invisible walls. It is the union of every passage (its centre
    /// line and half width) and every clearing, junction, dead-end bulb and the station area, from <see cref="CanyonMapData"/>,
    /// shrunk by half the hull's width (less <see cref="slack"/>, so real rock is met first wherever it stands).
    /// </summary>
    public sealed class CanyonLane
    {
        CanyonMapData map;
        float inset;
        /// <summary>How far past the open water's edge (less half the hull) the centre may go, metres.</summary>
        public float slack = 0.6f;

        public bool Ready => map != null && map.edges != null && map.edges.Length > 0;
        public CanyonMapData Map => map;

        public void Build(CanyonMapData data, float hullHalfWidth)
        {
            map = data;
            inset = Mathf.Max(0f, hullHalfWidth - slack);
        }

        /// <summary>Moves <paramref name="pos"/> back inside the network. Returns true when it had to.</summary>
        public bool Clamp(ref Vector3 pos)
        {
            if (!Ready)
                return false;
            var p = new Vector2(pos.x, pos.z);
            if (map.SignedDistance(p) <= -inset + 0.001f)
                return false;
            Vector2 q = map.ClosestInside(p, inset);
            if ((q - p).sqrMagnitude < 1e-8f)
                return false;
            pos.x = q.x;
            pos.z = q.y;
            return true;
        }

        /// <summary>For checks.</summary>
        public string Describe(Vector3 pos)
        {
            if (!Ready) return "lane not ready";
            float d = map.SignedDistance(new Vector2(pos.x, pos.z));
            return $"network: {map.edges.Length} passages, {map.nodes.Length} nodes; here {-d:F1} m inside the open water (centre may go to {inset:F1} m from the edge)";
        }
    }
}
