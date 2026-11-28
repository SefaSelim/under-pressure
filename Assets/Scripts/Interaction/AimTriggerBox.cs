using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Interaction
{
    /// <summary>
    /// Fits a runtime trigger <see cref="BoxCollider"/> on a host transform around a set of meshes, so clickable model
    /// parts need no saved colliders in the FBX or the prefab.
    /// </summary>
    public static class AimTriggerBox
    {
        /// <summary>
        /// Adds (or reuses) a trigger box on <paramref name="host"/> that encloses the mesh bounds of
        /// <paramref name="meshes"/>, expressed in the host's local space. Thin parts get at least
        /// <paramref name="minThickness"/> metres on every axis so a ray at an angle still finds them.
        /// </summary>
        public static BoxCollider Fit(Transform host, IEnumerable<MeshFilter> meshes, float minThickness = 0.01f)
        {
            var box = host.GetComponent<BoxCollider>();
            if (box == null)
                box = host.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;

            bool any = false;
            var b = new Bounds();
            foreach (MeshFilter mf in meshes)
            {
                if (mf == null || mf.sharedMesh == null)
                    continue;
                Bounds mb = mf.sharedMesh.bounds;
                Vector3 c = mb.center, e = mb.extents;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = c + Vector3.Scale(e, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 local = host.InverseTransformPoint(mf.transform.TransformPoint(corner));
                    if (!any) { b = new Bounds(local, Vector3.zero); any = true; }
                    else b.Encapsulate(local);
                }
            }
            if (!any)
                b = new Bounds(Vector3.zero, Vector3.one * 0.02f);

            Vector3 lossy = host.lossyScale;
            Vector3 size = b.size;
            for (int i = 0; i < 3; i++)
            {
                float s = Mathf.Abs(lossy[i]) > 1e-5f ? Mathf.Abs(lossy[i]) : 1f;
                size[i] = Mathf.Max(size[i], minThickness / s);
            }
            box.center = b.center;
            box.size = size;
            return box;
        }
    }
}
