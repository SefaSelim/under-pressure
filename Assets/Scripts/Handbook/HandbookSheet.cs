using System.Collections.Generic;
using UnderPressure.Handbook.Logic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Handbook
{
    /// <summary>
    /// The shape of one sheet of paper hinged at the book's gutter: a grid of points in the book's local space (x out
    /// from the gutter to the right, y up, z toward the far edge), flat or bent by <see cref="PageCurl"/>.
    /// </summary>
    public sealed class HandbookSheet
    {
        public const int Columns = 24, Rows = 8;

        readonly Vector3 origin;     // gutter, near edge, at the height of the open pages
        readonly float gutter, width, depth;
        readonly Vector2[,] points = new Vector2[Columns + 1, Rows + 1];  // (x, y) from the gutter
        readonly float[,] angles = new float[Columns + 1, Rows + 1];

        public HandbookSheet(Vector3 origin, float gutter, float width, float depth)
        {
            this.origin = origin;
            this.gutter = gutter;
            this.width = width;
            this.depth = depth;
        }

        /// <summary>Lies flat: on the right (angle 0) or on the left (angle π).</summary>
        public void Flat(bool left) => Shape((u, v) => left ? Mathf.PI : 0f);

        /// <summary>Turning, <paramref name="t"/> 0..1; <paramref name="back"/> turns from the left to the right.</summary>
        public void Turn(float t, bool back, float lag, float skew) =>
            Shape((u, v) =>
            {
                float a = PageCurl.Angle(u, v, t, lag, skew);
                return back ? Mathf.PI - a : a;
            });

        void Shape(System.Func<float, float, float> angle)
        {
            float step = width / Columns;
            for (int j = 0; j <= Rows; j++)
            {
                float v = j / (float)Rows;
                float a0 = angle(0f, v);
                Vector2 p = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * gutter;
                for (int i = 0; i <= Columns; i++)
                {
                    points[i, j] = p;
                    angles[i, j] = angle(i / (float)Columns, v);
                    // The paper keeps its length: walk along it one step at the angle of the step's middle.
                    float mid = angle((i + 0.5f) / Columns, v);
                    p += new Vector2(Mathf.Cos(mid), Mathf.Sin(mid)) * step;
                }
            }
        }

        /// <summary>A point of the sheet, moved <paramref name="off"/> metres out of the side that faces
        /// <paramref name="side"/> (+1 the right-hand page side, -1 the left-hand one) and raised by <paramref name="lift"/>.</summary>
        Vector3 Point(float u, float v, float side, float off, float lift)
        {
            float x = Mathf.Clamp01(u) * Columns, y = Mathf.Clamp01(v) * Rows;
            int i = Mathf.Min((int)x, Columns - 1), j = Mathf.Min((int)y, Rows - 1);
            float fx = x - i, fy = y - j;
            Vector2 p = Vector2.Lerp(Vector2.Lerp(points[i, j], points[i + 1, j], fx),
                                     Vector2.Lerp(points[i, j + 1], points[i + 1, j + 1], fx), fy);
            float a = Mathf.Lerp(Mathf.Lerp(angles[i, j], angles[i + 1, j], fx),
                                 Mathf.Lerp(angles[i, j + 1], angles[i + 1, j + 1], fx), fy);
            p += new Vector2(-Mathf.Sin(a), Mathf.Cos(a)) * (side * off);
            return origin + new Vector3(p.x, p.y + lift, Mathf.Clamp01(v) * depth);
        }

        /// <summary>
        /// Writes into <paramref name="mesh"/> the part <paramref name="area"/> (0..1 of the page picture, origin
        /// bottom-left) of one side of the sheet, with UVs 0..1 across that part.
        /// </summary>
        public void Write(Mesh mesh, Rect area, bool leftHand, float off, float lift)
        {
            // A left-hand page is read from the gutter's other side: its picture runs from the outer edge inward.
            float u0 = leftHand ? 1f - area.xMax : area.xMin, u1 = leftHand ? 1f - area.xMin : area.xMax;
            List<float> us = Cuts(u0, u1, Columns), vs = Cuts(area.yMin, area.yMax, Rows);
            int w = us.Count, h = vs.Count;
            var vertices = new Vector3[w * h];
            var uvs = new Vector2[w * h];
            var triangles = new int[(w - 1) * (h - 1) * 6];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    int k = j * w + i;
                    vertices[k] = Point(us[i], vs[j], leftHand ? -1f : 1f, off, lift);
                    float pictureU = leftHand ? 1f - us[i] : us[i];
                    uvs[k] = new Vector2((pictureU - area.xMin) / area.width, (vs[j] - area.yMin) / area.height);
                }
            int n = 0;
            for (int j = 0; j < h - 1; j++)
                for (int i = 0; i < w - 1; i++)
                {
                    int a = j * w + i, b = a + w, c = b + 1, d = a + 1;
                    int[] quad = leftHand ? new[] { a, c, b, a, d, c } : new[] { a, b, c, a, c, d };
                    foreach (int q in quad)
                        triangles[n++] = q;
                }
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        /// <summary>The ends of a range plus every grid line inside it, so a part lies exactly on the whole page.</summary>
        static List<float> Cuts(float from, float to, int count)
        {
            var list = new List<float> { from };
            for (int i = 0; i <= count; i++)
            {
                float x = i / (float)count;
                if (x > from + 1e-4f && x < to - 1e-4f)
                    list.Add(x);
            }
            list.Add(to);
            return list;
        }
    }

    /// <summary>One printed side of a sheet: the page picture and, over it, the playing GIF.</summary>
    public sealed class HandbookFace
    {
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
        const float GifGap = 0.0003f;   // the GIF sits this far above its page

        readonly bool leftHand;
        readonly float lift;
        readonly MeshRenderer picture, gif;
        readonly Mesh pictureMesh, gifMesh;
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        CrewHandbookConfig.Page page;
        bool hasPage, visible;
        int shownFrame = -1;

        public HandbookFace(string name, Transform parent, Material material, bool leftHand, float lift)
        {
            this.leftHand = leftHand;
            this.lift = lift;
            picture = Make(name, parent, material, out pictureMesh);
            gif = Make(name + "_Gif", picture.transform, material, out gifMesh);
            Refresh();
        }

        public Transform Transform => picture.transform;

        static MeshRenderer Make(string name, Transform parent, Material material, out Mesh mesh)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            mesh = new Mesh { name = name };
            mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return r;
        }

        /// <summary>Prints a page on this side; null leaves the side out.</summary>
        public void SetPage(CrewHandbookConfig.Page? next)
        {
            hasPage = next.HasValue && next.Value.image != null;
            page = hasPage ? next.Value : default;
            shownFrame = -1;
            if (hasPage)
            {
                Print(picture, page.image, new Vector4(1f, 1f, 0f, 0f));
                if (page.gifSheet != null)
                    Animate(0d);
            }
            Refresh();
        }

        public void SetVisible(bool on)
        {
            visible = on;
            Refresh();
        }

        void Refresh()
        {
            picture.enabled = visible && hasPage;
            gif.enabled = visible && hasPage && page.gifSheet != null;
        }

        public void Rebuild(HandbookSheet sheet)
        {
            sheet.Write(pictureMesh, new Rect(0f, 0f, 1f, 1f), leftHand, 0f, lift);
            if (hasPage && page.gifSheet != null)
                sheet.Write(gifMesh, page.gifRect, leftHand, GifGap, lift);
        }

        public void Animate(double seconds)
        {
            if (!hasPage || page.gifSheet == null)
                return;
            int frame = Flipbook.Frame(seconds, page.framesPerSecond, page.frames);
            if (frame == shownFrame)
                return;
            shownFrame = frame;
            Flipbook.Cell(frame, page.columns, page.rows, out float sx, out float sy, out float ox, out float oy);
            Print(gif, page.gifSheet, new Vector4(sx, sy, ox, oy));
        }

        void Print(Renderer r, Texture texture, Vector4 scaleOffset)
        {
            block.Clear();
            block.SetTexture(BaseMap, texture);
            block.SetTexture(EmissionMap, texture);
            block.SetVector(BaseMapSt, scaleOffset);
            r.SetPropertyBlock(block);
        }

        public void Dispose()
        {
            Object.Destroy(pictureMesh);
            Object.Destroy(gifMesh);
        }
    }
}
