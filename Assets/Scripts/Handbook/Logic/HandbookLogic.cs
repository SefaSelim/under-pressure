using System;

namespace UnderPressure.Handbook.Logic
{
    /// <summary>
    /// Which pages lie open (MAIN_GDD: Mürettebat el kitabı). Pages are listed in order, two per spread: page
    /// 2·s on the left and 2·s + 1 on the right. An odd page count leaves the last right side empty.
    /// </summary>
    public static class HandbookSpreads
    {
        public static int Count(int pages) => Math.Max(1, (pages + 1) / 2);

        /// <summary>Page index on the left of a spread, or -1.</summary>
        public static int Left(int spread, int pages) => Page(spread * 2, pages);

        /// <summary>Page index on the right of a spread, or -1.</summary>
        public static int Right(int spread, int pages) => Page(spread * 2 + 1, pages);

        /// <summary><paramref name="step"/> is -1 (back) or +1 (forward).</summary>
        public static bool CanTurn(int spread, int step, int pages) =>
            (step == 1 || step == -1) && spread + step >= 0 && spread + step < Count(pages);

        static int Page(int i, int pages) => i >= 0 && i < pages ? i : -1;
    }

    /// <summary>
    /// The bend of a turning page. The page leaves the gutter at 0 (flat on the right) and lands at π (flat on the
    /// left); its outer edge trails the gutter side, and the near corner leads the far one a little, so it curls like
    /// paper. A shape driven by time, not a physics simulation: it always lands flat and never goes under the book.
    /// </summary>
    public static class PageCurl
    {
        /// <param name="u">0 at the gutter, 1 at the outer edge.</param>
        /// <param name="v">0 at the near (bottom) edge, 1 at the far (top) edge.</param>
        /// <param name="t">Turn progress, 0..1.</param>
        /// <param name="lag">How far the outer edge trails the gutter (0 = a stiff board).</param>
        /// <param name="skew">Extra trail of the far corner over the near one.</param>
        /// <returns>Angle of the paper above the right-hand page, radians, 0..π.</returns>
        public static float Angle(float u, float v, float t, float lag, float skew)
        {
            float s = t * (1f + lag + skew) - u * (lag + skew * v);
            s = s < 0f ? 0f : s > 1f ? 1f : s;
            return (float)Math.PI * (s * s * (3f - 2f * s));
        }
    }

    /// <summary>The cell of a GIF sprite sheet (frames left to right, then top to bottom).</summary>
    public static class Flipbook
    {
        public static int Frame(double seconds, float framesPerSecond, int frames) =>
            frames <= 1 || framesPerSecond <= 0f || seconds < 0d ? 0 : (int)((long)(seconds * framesPerSecond) % frames);

        /// <summary>Texture scale and offset (UV origin bottom-left) that show one cell.</summary>
        public static void Cell(int frame, int columns, int rows, out float scaleX, out float scaleY, out float offsetX, out float offsetY)
        {
            columns = Math.Max(1, columns);
            rows = Math.Max(1, rows);
            scaleX = 1f / columns;
            scaleY = 1f / rows;
            offsetX = (frame % columns) * scaleX;
            offsetY = 1f - (frame / columns + 1) * scaleY;
        }
    }
}
