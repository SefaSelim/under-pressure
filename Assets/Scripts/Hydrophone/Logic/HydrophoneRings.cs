using System;
using System.Collections.Generic;

namespace UnderPressure.Hydrophone.Logic
{
    /// <summary>
    /// The hydrophone's range rings (MAIN_GDD › Hidrofon): 0–150, 150–250, 250–500, 500–750, 750–1000 m. The wearer
    /// picks one ring with the mouse wheel; a ring is listened to for <see cref="ListenSeconds"/> and holds a contact when
    /// an enemy submarine is inside it (presence only, no bearing). Pure rules, no Unity.
    /// </summary>
    public static class HydrophoneRings
    {
        static readonly float[] Edges = { 0f, 150f, 250f, 500f, 750f, 1000f };

        public const float ListenSeconds = 4.5f;
        public static int Count => Edges.Length - 1;
        public static float Inner(int ring) => Edges[Clamp(ring)];
        public static float Outer(int ring) => Edges[Clamp(ring) + 1];

        static int Clamp(int ring) => Math.Max(0, Math.Min(Count - 1, ring));

        /// <summary>The ring a distance falls in (inner edge included, outer excluded; 0 m is ring 0), or -1 beyond.</summary>
        public static int RingOf(float distance)
        {
            if (float.IsNaN(distance) || distance < 0f)
                return -1;
            for (int i = 0; i < Count; i++)
                if (distance < Edges[i + 1])
                    return i;
            return -1;
        }

        /// <summary>True when any of the distances lies in <paramref name="ring"/>.</summary>
        public static bool AnyIn(int ring, IEnumerable<float> distances)
        {
            if (ring < 0 || ring >= Count || distances == null)
                return false;
            foreach (float d in distances)
                if (RingOf(d) == ring)
                    return true;
            return false;
        }

        /// <summary>The ring after one wheel notch: wheel up goes out (farther), down comes in; stops at both ends.</summary>
        public static int Step(int ring, int notches) => Clamp(Clamp(ring) + Math.Sign(notches));

        /// <summary>Screen text of a ring, for example "250–500 m".</summary>
        public static string Label(int ring) => $"{Inner(ring):0}–{Outer(ring):0} m";
    }
}
