using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The hose while a bottle is off its rest: a low-poly rubber tube along a curve from the head of the bottle to the
    /// nozzle in the hand, rebuilt every frame. The model's own hose is stiff and is hidden meanwhile.
    /// </summary>
    public sealed class ExtinguisherHose
    {
        const int Rings = 13, Sides = 6;

        readonly GameObject go;
        readonly Mesh mesh;
        readonly Vector3[] verts = new Vector3[Rings * Sides];
        readonly Vector3[] normals = new Vector3[Rings * Sides];

        public ExtinguisherHose(Transform parent, Material material)
        {
            go = new GameObject("Extinguisher_Hose");
            go.transform.SetParent(parent, false);
            mesh = new Mesh { name = "ExtinguisherHose" };
            mesh.MarkDynamic();
            var uv = new Vector2[verts.Length];
            var tris = new int[(Rings - 1) * Sides * 6];
            int k = 0;
            for (int r = 0; r < Rings; r++)
                for (int s = 0; s < Sides; s++)
                {
                    uv[r * Sides + s] = new Vector2(s / (float)Sides, r * 0.35f);
                    if (r == Rings - 1)
                        continue;
                    int a = r * Sides + s, b = r * Sides + (s + 1) % Sides;
                    tris[k++] = a; tris[k++] = b; tris[k++] = a + Sides;
                    tris[k++] = b; tris[k++] = b + Sides; tris[k++] = a + Sides;
                }
            mesh.vertices = verts;
            mesh.uv = uv;
            mesh.triangles = tris;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            go.SetActive(false);
        }

        public void SetVisible(bool on)
        {
            if (go != null && go.activeSelf != on)
                go.SetActive(on);
        }

        /// <summary>World points and directions: out of the head at <paramref name="from"/>, into the nozzle at <paramref name="to"/>.</summary>
        /// <param name="squirm">Sideways writhing under pressure, metres.</param>
        public void Draw(Vector3 from, Vector3 fromDir, Vector3 to, Vector3 toDir, float radius, float squirm)
        {
            Transform t = go.transform;
            t.SetPositionAndRotation(from, Quaternion.identity);
            float reach = Mathf.Max(0.12f, Vector3.Distance(from, to) * 0.6f);
            Vector3 p1 = from + fromDir * reach, p2 = to - toDir * reach;
            // The slack hangs.
            p1 += Vector3.down * 0.05f;
            p2 += Vector3.down * 0.07f;
            Vector3 side = Vector3.Cross(to - from, Vector3.up);
            side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
            float time = Time.time;

            Vector3 up = side;
            for (int r = 0; r < Rings; r++)
            {
                float u = r / (float)(Rings - 1), v = 1f - u;
                Vector3 p = from * (v * v * v) + p1 * (3f * v * v * u) + p2 * (3f * v * u * u) + to * (u * u * u);
                Vector3 d = (p1 - from) * (3f * v * v) + (p2 - p1) * (6f * v * u) + (to - p2) * (3f * u * u);
                d = d.sqrMagnitude > 1e-8f ? d.normalized : toDir;
                if (squirm > 0f)
                    p += side * (Mathf.Sin(time * 43f - u * 9f) * squirm * Mathf.Sin(u * Mathf.PI));
                // Carry the frame along the curve, so the tube does not twist.
                up = Vector3.ProjectOnPlane(up, d);
                up = up.sqrMagnitude > 1e-6f ? up.normalized : Vector3.Cross(d, Vector3.up).normalized;
                Vector3 right = Vector3.Cross(up, d);
                for (int s = 0; s < Sides; s++)
                {
                    float a = s * Mathf.PI * 2f / Sides;
                    Vector3 n = right * Mathf.Cos(a) + up * Mathf.Sin(a);
                    verts[r * Sides + s] = p - from + n * radius;
                    normals[r * Sides + s] = n;
                }
            }
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.RecalculateBounds();
        }

        public void Destroy()
        {
            if (mesh != null) Object.Destroy(mesh);
            if (go != null) Object.Destroy(go);
        }
    }
}
