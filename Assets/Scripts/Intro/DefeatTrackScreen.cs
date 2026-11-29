using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Shot 3 of the defeat ending (MAIN_GDD › Kötü son): the U.S. Navy's green phosphor tracking screen, in the opening's
    /// dossier and sonar style. The sweep turns over an empty scope, the last contact's ring fades, SIGNAL LOST blinks,
    /// the file's status STOLEN is struck through and LOST AT SEA - UNRECOVERED is typed under it. Built in code on a
    /// 1920×1080 frame, under the finale overlay (bars, subtitles, card).
    /// </summary>
    public sealed class DefeatTrackScreen : MonoBehaviour
    {
        const float W = 1920f, H = 1080f;

        DefeatConfig cfg;
        TMP_FontAsset font;
        CanvasGroup group;
        RectTransform root, sweep, strike, lastRing;
        TextMeshProUGUI lostTag, cursor;
        Image lostBack;
        sealed class Typed { public TextMeshProUGUI t; public float start, cps; public int shown = -1; }
        readonly List<Typed> typed = new List<Typed>();
        Texture2D ringTex, sweepTex, scanTex, vignetteTex, dotTex;
        float lastAngle;

        /// <summary>A typed character appeared (tick sound); the sweep passed the top (ping).</summary>
        public event Action Typing, SweepPassed;

        public void Build(DefeatConfig config, TMP_FontAsset screenFont)
        {
            cfg = config;
            font = screenFont;
            MakeTextures();
            var canvasGo = new GameObject("DefeatTrackCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;   // under the finale overlay (30001)
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            group = canvasGo.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            Full(canvasGo.transform, cfg.screenBackground);
            var rootGo = new GameObject("Content", typeof(RectTransform));
            rootGo.transform.SetParent(canvasGo.transform, false);
            root = (RectTransform)rootGo.transform;
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(W, H);
            var scan = FullRaw(canvasGo.transform, new Color(0, 0, 0, 0.15f), scanTex);
            scan.uvRect = new Rect(0, 0, 1, H / 3f);
            FullRaw(canvasGo.transform, new Color(0f, 0.02f, 0.01f, 0.85f), vignetteTex);

            // Header
            AddTyped(Text("U.S. NAVY  //  SOSUS  //  TRACK 0417-S  //  PROJECT SILENT", new Rect(60, 1000, 1500, 50), 36, cfg.phosphor), 0.1f, 90f);
            Line(new Vector2(60, 990), new Vector2(1860, 990), 2f, cfg.phosphorDim);

            // Scope on the left: rings, cross, an empty sweep, the last contact's fading ring.
            Vector2 c = new Vector2(560, 500);
            foreach (float r in new[] { 380f, 255f, 130f })
                Raw(new Rect(c.x - r, c.y - r, r * 2, r * 2), cfg.phosphorDim * new Color(1, 1, 1, 0.8f), ringTex);
            Line(c + new Vector2(-390, 0), c + new Vector2(390, 0), 1f, cfg.phosphorDim * new Color(1, 1, 1, 0.5f));
            Line(c + new Vector2(0, -390), c + new Vector2(0, 390), 1f, cfg.phosphorDim * new Color(1, 1, 1, 0.5f));
            var sw = Raw(new Rect(c.x - 380, c.y - 380, 760, 760), cfg.phosphor, sweepTex);
            sweep = sw.rectTransform;
            sweep.pivot = new Vector2(0.5f, 0.5f);
            sweep.anchoredPosition = c;
            Vector2 last = c + new Vector2(150f, 210f);
            var ring = Raw(new Rect(last.x - 50, last.y - 50, 100, 100), cfg.phosphor, ringTex);
            lastRing = ring.rectTransform;
            lastRing.pivot = new Vector2(0.5f, 0.5f);
            lastRing.anchoredPosition = last;
            Text("LAST CONTACT", new Rect(last.x + 50, last.y + 30, 300, 30), 26, cfg.phosphorDim);

            // Readout on the right.
            AddTyped(Text("BEARING   ---\nRANGE     ---\nDEPTH     ---\nSPEED     ---", new Rect(1080, 640, 700, 200), 38, cfg.phosphor), 0.6f, 60f);
            lostTag = Tag("SIGNAL  LOST", new Rect(1080, 560, 420, 56), 44);
            lostBack = lostTag.transform.parent.GetComponent<Image>();
            AddTyped(Text("STATUS:", new Rect(1080, 420, 200, 50), 40, cfg.phosphor), 2.2f, 30f);
            var stolen = Text("STOLEN", new Rect(1290, 420, 220, 50), 40, cfg.phosphor);
            AddTyped(stolen, 2.6f, 20f);
            var strikeImg = Raw(new Rect(1286, 443, 0, 4), cfg.phosphor, null);
            strike = strikeImg.rectTransform;
            AddTyped(Text("LOST AT SEA  -  UNRECOVERED", new Rect(1080, 360, 800, 50), 40, cfg.phosphor), 4.1f, 26f);
            Line(new Vector2(60, 150), new Vector2(1860, 150), 2f, cfg.phosphorDim);
            AddTyped(Text("A> CLOSE FILE 0417-S", new Rect(60, 90, 900, 50), 40, cfg.phosphor), 5.4f, 18f);
            cursor = Text("█", new Rect(60 + 20 * 19.2f, 90, 40, 50), 40, cfg.phosphor);
            cursor.alpha = 0f;
            Show(false);
        }

        public void Show(bool on)
        {
            group.alpha = on ? 1f : 0f;
            group.gameObject.SetActive(on);
        }

        public void UpdateScreen(float t)
        {
            Reveal(t);
            float angle = Mathf.Max(0f, t - 0.3f) * 200f;
            sweep.localRotation = Quaternion.Euler(0, 0, -angle);
            if (Mathf.Floor(angle / 360f) > Mathf.Floor(lastAngle / 360f) || (lastAngle == 0f && angle > 0f))
                SweepPassed?.Invoke();
            lastAngle = angle;
            // The last contact's ring pulses ever fainter and is gone by ~3 s.
            float k = Mathf.Repeat(t / 1.1f, 1f);
            lastRing.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.6f, k);
            lastRing.GetComponent<RawImage>().color = cfg.phosphor * new Color(1, 1, 1, (1f - k) * Mathf.Clamp01(1f - t / 3f));
            bool blink = Mathf.Repeat(t, 0.6f) < 0.36f;
            lostTag.alpha = t > 1.2f ? (blink ? 1f : 0.2f) : 0f;
            strike.sizeDelta = new Vector2(225f * Smooth(Mathf.InverseLerp(3.4f, 3.9f, t)), 4f);
            cursor.alpha = t > 6.3f && blink ? 1f : 0f;
        }

        void LateUpdate()
        {
            if (lostBack != null) lostBack.color = new Color(cfg.phosphor.r, cfg.phosphor.g, cfg.phosphor.b, lostTag.alpha);
        }

        static float Smooth(float x) => x * x * (3f - 2f * x);

        void Reveal(float time)
        {
            bool any = false;
            foreach (var x in typed)
            {
                int n = time < x.start ? 0 : Mathf.Min(9999, Mathf.FloorToInt((time - x.start) * x.cps));
                if (n == x.shown) continue;
                if (n > x.shown && x.shown >= 0 && n <= x.t.textInfo.characterCount) any = true;
                x.shown = n;
                x.t.maxVisibleCharacters = n;
            }
            if (any) Typing?.Invoke();
        }

        void AddTyped(TextMeshProUGUI t, float start, float cps)
        {
            t.maxVisibleCharacters = 0;
            typed.Add(new Typed { t = t, start = start, cps = cps });
        }

        // ------------------------------------------------------------------ building helpers

        TextMeshProUGUI Text(string s, Rect r, float size, Color c)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(root, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = s;
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.TopLeft;
            t.color = c;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            t.characterSpacing = 2f;
            Place(t.rectTransform, r);
            return t;
        }

        // Reverse video: a phosphor block with dark text.
        TextMeshProUGUI Tag(string s, Rect r, float size)
        {
            var go = new GameObject("Tag", typeof(RectTransform));
            go.transform.SetParent(root, false);
            Place((RectTransform)go.transform, r);
            var back = go.AddComponent<Image>();
            back.color = cfg.phosphor;
            back.raycastTarget = false;
            var tgo = new GameObject("Text", typeof(RectTransform));
            tgo.transform.SetParent(go.transform, false);
            var t = tgo.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = s;
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.Center;
            t.color = cfg.screenBackground;
            t.raycastTarget = false;
            Place(t.rectTransform, new Rect(0, 0, r.width, r.height));
            return t;
        }

        RawImage Raw(Rect r, Color c, Texture tex)
        {
            var go = new GameObject("Raw", typeof(RectTransform));
            go.transform.SetParent(root, false);
            var img = go.AddComponent<RawImage>();
            img.texture = tex != null ? tex : Texture2D.whiteTexture;
            img.color = c;
            img.raycastTarget = false;
            Place(img.rectTransform, r);
            return img;
        }

        void Line(Vector2 a, Vector2 b, float width, Color c)
        {
            var rt = Raw(new Rect(0, 0, 1, 1), c, null).rectTransform;
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = a;
            Vector2 d = b - a;
            rt.sizeDelta = new Vector2(d.magnitude + width * 0.5f, width);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        static void Full(Transform parent, Color c)
        {
            var go = new GameObject("Background", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
        }

        static RawImage FullRaw(Transform parent, Color c, Texture tex)
        {
            var go = new GameObject("Overlay", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<RawImage>();
            img.texture = tex;
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        static void Place(RectTransform rt, Rect r)
        {
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = r.position;
            rt.sizeDelta = r.size;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        void MakeTextures()
        {
            scanTex = new Texture2D(1, 3, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            scanTex.SetPixels(new[] { Color.white, Color.clear, Color.clear });
            scanTex.Apply();
            vignetteTex = Make(128, (x, y) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.05f, Mathf.Sqrt(x * x + y * y))));
            ringTex = Make(512, (x, y) => Mathf.Clamp01(1f - Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.985f) / 0.012f));
            dotTex = Make(64, (x, y) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 1f, Mathf.Sqrt(x * x + y * y))));
            // A bright leading edge on the clockwise side fading back over ~60 degrees.
            sweepTex = Make(256, (x, y) =>
            {
                if (x * x + y * y > 1f) return 0f;
                float behind = Mathf.Repeat(-Mathf.Atan2(x, y) * Mathf.Rad2Deg, 360f);
                return behind < 60f ? Mathf.Pow(1f - behind / 60f, 2f) * 0.55f : 0f;
            });
        }

        static Texture2D Make(int size, Func<float, float, float> alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float x = (i + 0.5f) / size * 2f - 1f, y = (j + 0.5f) / size * 2f - 1f;
                    px[j * size + i] = new Color(1f, 1f, 1f, alpha(x, y));
                }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }
    }
}
