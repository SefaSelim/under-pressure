using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Sea
{
    /// <summary>
    /// Draws many copies of a few small meshes (seagrass blades, corals) with GPU instancing (MAIN_GDD: Kabin ve görüş ›
    /// Deniz dibi). The world builder stores only where each copy stands (position, yaw, scale, which mesh), so the
    /// project does not carry hundreds of megabytes of baked geometry. One field per ~20–40 m cell; it is skipped when
    /// far from the camera. The placements are local to this transform, which moves with the world root.
    /// Visual only, no collision, every peer on its own; runs in edit mode too (scene view, captures).
    /// </summary>
    [ExecuteAlways]
    [DefaultExecutionOrder(10001)]   // after the window culler (10000) built this frame's portal
    public sealed class ScatterField : MonoBehaviour
    {
        public Mesh[] meshes;
        public Material material;
        [Tooltip("Per copy: x, y, z (local), w = yaw in degrees.")]
        public Vector4[] placements = new Vector4[0];
        [Tooltip("Per copy: x, y, z scale, w = index into meshes.")]
        public Vector4[] sizes = new Vector4[0];
        public float cullDistance = 110f;
        public ShadowCastingMode shadows = ShadowCastingMode.Off;

        const int Batch = 1023;
        Matrix4x4[][] local;
        Matrix4x4[] buffer;
        float reach;   // radius around this object that holds every placed mesh (local units)

        void OnEnable() => Build();
        void OnValidate() { if (isActiveAndEnabled) Build(); }

        void Build()
        {
            if (meshes == null || meshes.Length == 0 || placements == null || sizes == null) { local = null; return; }
            reach = 0f;
            var counts = new int[meshes.Length];
            int n = Mathf.Min(placements.Length, sizes.Length);
            for (int i = 0; i < n; i++) counts[Mathf.Clamp((int)sizes[i].w, 0, meshes.Length - 1)]++;
            local = new Matrix4x4[meshes.Length][];
            for (int m = 0; m < meshes.Length; m++) local[m] = new Matrix4x4[counts[m]];
            var fill = new int[meshes.Length];
            for (int i = 0; i < n; i++)
            {
                int m = Mathf.Clamp((int)sizes[i].w, 0, meshes.Length - 1);
                Vector4 p = placements[i], s = sizes[i];
                local[m][fill[m]++] = Matrix4x4.TRS(new Vector3(p.x, p.y, p.z), Quaternion.Euler(0f, p.w, 0f), new Vector3(s.x, s.y, s.z));
                float meshR = meshes[m] != null ? meshes[m].bounds.center.magnitude + meshes[m].bounds.extents.magnitude : 1f;
                reach = Mathf.Max(reach, new Vector3(p.x, p.y, p.z).magnitude + meshR * Mathf.Max(s.x, Mathf.Max(s.y, s.z)));
            }
            buffer = new Matrix4x4[Batch];
        }

        void LateUpdate()   // after SubmarineDrive moved the world this frame (no one-frame lag against the rocks)
        {
            if (local == null || material == null || SeaLifeUtil.Culled(transform.position, cullDistance))
                return;
            Vector3 ls = transform.lossyScale;
            if (SeaLifeUtil.OutsideWindow(transform.position, reach * Mathf.Max(Mathf.Abs(ls.x), Mathf.Max(Mathf.Abs(ls.y), Mathf.Abs(ls.z)))))
                return;   // none of it can be seen through the cabin window
            Matrix4x4 parent = transform.localToWorldMatrix;
            var rp = new RenderParams(material) { shadowCastingMode = shadows, receiveShadows = true, layer = gameObject.layer };
            for (int m = 0; m < local.Length; m++)
            {
                Matrix4x4[] list = local[m];
                if (meshes[m] == null || list.Length == 0) continue;
                for (int start = 0; start < list.Length; start += Batch)
                {
                    int count = Mathf.Min(Batch, list.Length - start);
                    for (int i = 0; i < count; i++) buffer[i] = parent * list[start + i];
                    Graphics.RenderMeshInstanced(rp, meshes[m], 0, buffer, count);
                }
            }
        }
    }
}
