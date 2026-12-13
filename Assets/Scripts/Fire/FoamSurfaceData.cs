using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>The visible boat as plain meshes, for <see cref="FoamSurface"/>. Exists only while a build is made.</summary>
    public sealed class FoamSurfaceData : ScriptableObject
    {
        public Mesh[] meshes;

        /// <summary>Its name under Resources, one per scene with extinguishers.</summary>
        public static string NameFor(string scene) => "FoamSurface_" + scene;
    }
}
