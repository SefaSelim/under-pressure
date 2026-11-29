using UnderPressure.Interaction;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Handbook
{
    /// <summary>
    /// A faded red page arrow lying in a page's outer margin (MAIN_GDD: Mürettebat el kitabı): aimed with the
    /// crosshair it brightens, a left click turns the page. Built and shown by <see cref="CrewHandbook"/>.
    /// </summary>
    public sealed class HandbookArrow : MonoBehaviour, IAimTarget
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        const float Stroke = 0.4f;          // arm thickness as a share of the arrow's width
        const float Glow = 0.35f;           // stays readable in the dim cabin
        const float AimThickness = 0.03f;   // the aim box stands above the book's, so the ray finds the arrow first

        CrewHandbook book;
        int step;
        MeshRenderer shape;
        Mesh mesh;
        MaterialPropertyBlock block;

        public bool Hovered { get; private set; }

        public void Build(CrewHandbook owner, int direction, Material material)
        {
            book = owner;
            step = direction;
            Vector2 size = owner.config.arrowSize;
            mesh = Chevron(size.x, size.y, size.x * Stroke, direction);
            var filter = gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            shape = gameObject.AddComponent<MeshRenderer>();
            shape.sharedMaterial = material;
            shape.shadowCastingMode = ShadowCastingMode.Off;
            block = new MaterialPropertyBlock();
            BoxCollider box = AimTriggerBox.Fit(transform, new[] { filter }, AimThickness);
            box.size = Vector3.Scale(box.size, new Vector3(1.5f, 1f, 1.15f));
            Paint();
            Show(false);
        }

        public void Show(bool on) => shape.enabled = on;

        void Paint()
        {
            Color c = Hovered ? book.config.arrowHoverColor : book.config.arrowColor;
            block.SetColor(BaseColor, c);
            block.SetColor(EmissionColor, c * Glow);
            shape.SetPropertyBlock(block);
        }

        /// <summary>A flat "&lt;" or "&gt;" facing up.</summary>
        static Mesh Chevron(float width, float height, float stroke, int direction)
        {
            float x = width * 0.5f * direction, z = height * 0.5f, s = stroke * direction;
            var v = new[]
            {
                new Vector3(x, 0f, 0f),             // 0 tip
                new Vector3(x - s, 0f, 0f),         // 1 inner corner
                new Vector3(-x + s, 0f, z),         // 2 far end, outer
                new Vector3(-x, 0f, z),             // 3 far end, inner
                new Vector3(-x + s, 0f, -z),        // 4 near end, outer
                new Vector3(-x, 0f, -z),            // 5 near end, inner
            };
            int[] t = { 0, 2, 3, 0, 3, 1, 0, 5, 4, 0, 1, 5 };
            for (int i = 0; i < t.Length; i += 3)   // wind every triangle to face up
                if (Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]).y < 0f)
                    (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
            var m = new Mesh { name = "HandbookArrow", vertices = v, triangles = t };
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        void OnDestroy()
        {
            if (mesh != null)
                Destroy(mesh);
        }

        // ------------------------------------------------------------------ IAimTarget

        public bool CanAim => book != null && book.CanTurn(step);
        public float Reach => book != null ? book.config.reach : 0f;
        public string Label => book == null ? null : step < 0 ? book.config.previousLabel : book.config.nextLabel;
        public string Hint => null;

        public void SetHovered(bool on)
        {
            Hovered = on;
            if (shape != null)
                Paint();
        }

        public void Click() => book.Turn(step);
    }
}
