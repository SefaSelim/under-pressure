using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Intro
{
    /// <summary>
    /// Screen-space overlay of the victory finale (MAIN_GDD › Zafer finali): cinema bars, the Turkish subtitle just above
    /// the bottom bar (PT Mono), the lens with sea water on it in shot 1 (the shot drawn through the lens-water material),
    /// the black cut and the PROJECT SILENT card
    /// (the opening's white, widely spaced title), and the hold-Tab hint. Built in code on a 1920×1080 frame.
    /// </summary>
    public sealed class OutroScreens : MonoBehaviour
    {
        const float W = 1920f, H = 1080f;
        const float SkipBarWidth = 260f;

        OutroConfig cfg;
        Image barTop, barBottom, fade;
        RawImage lens;
        Material lensMat;
        static readonly int DropsId = Shader.PropertyToID("_Drops"), WashId = Shader.PropertyToID("_Wash"),
            LineId = Shader.PropertyToID("_WashLine"), TimeId = Shader.PropertyToID("_LensTime");
        CanvasGroup card;
        TextMeshProUGUI title, subtitle, skipHint;
        RawImage skipTrack, skipFill;

        public void Build(OutroConfig config)
        {
            cfg = config;
            var canvasGo = new GameObject("OutroCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30001;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            Transform c = canvasGo.transform;

            // The lens: shot 1 is rendered into a texture and shown here through the lens-water material, so the drops
            // and the wave's sheet refract the picture itself (under the bars and subtitles).
            lens = new GameObject("Lens", typeof(RectTransform)).AddComponent<RawImage>();
            lens.transform.SetParent(c, false);
            Stretch(lens.rectTransform);
            lens.raycastTarget = false;
            if (cfg.lensMaterial != null)
            {
                lensMat = new Material(cfg.lensMaterial);
                lens.material = lensMat;
            }
            lens.enabled = false;

            barTop = Full(c, "BarTop", Color.black);
            barBottom = Full(c, "BarBottom", Color.black);
            SetLetterbox(0f);

            subtitle = Text(Centered(c), cfg.subtitleFont != null ? cfg.subtitleFont : cfg.titleFont, "",
                new Rect(0, 32, W, 110), cfg.subtitleSize, TextAlignmentOptions.Bottom, cfg.subtitleColor);
            subtitle.lineSpacing = -8f;
            subtitle.outlineWidth = 0.18f;
            subtitle.outlineColor = new Color32(0, 0, 0, 220);
            subtitle.alpha = 0f;

            fade = Full(c, "Fade", new Color(0f, 0f, 0f, 0f));

            var cardGo = new GameObject("Card", typeof(RectTransform));
            cardGo.transform.SetParent(c, false);
            Stretch((RectTransform)cardGo.transform);
            card = cardGo.AddComponent<CanvasGroup>();
            card.blocksRaycasts = false;
            Full(cardGo.transform, "Black", Color.black);
            title = Text(Centered(cardGo.transform), cfg.titleFont, cfg.gameTitle, new Rect(0, 500, W, 120), 96,
                TextAlignmentOptions.Center, cfg.titleColor);
            title.characterSpacing = 40f;
            title.fontStyle = FontStyles.Bold;
            card.alpha = 0f;

            skipHint = Text(Centered(c), cfg.screenFont, cfg.skipHintText, new Rect(W - 560, H - 62, 520, 30), 26,
                TextAlignmentOptions.Right, cfg.hintColor);
            Transform hc = skipHint.transform.parent;
            skipTrack = Raw(hc, new Rect(W - 300, H - 74, SkipBarWidth, 5), cfg.hintColor);
            skipFill = Raw(hc, new Rect(W - 300, H - 74, 0, 5), cfg.hintFill);
            SetSkipHint(0f);
        }

        public void SetLetterbox(float k)
        {
            Bar(barTop.rectTransform, true, k);
            Bar(barBottom.rectTransform, false, k);
        }

        public void SetFade(float a) => fade.color = new Color(0f, 0f, 0f, Mathf.Clamp01(a));

        /// <summary>True when the lens-water material is there (otherwise the shot goes straight to the screen).</summary>
        public bool HasLens => lensMat != null;

        /// <summary>Shows the camera's picture through the lens (null hides it).</summary>
        public void ShowLens(Texture picture)
        {
            lens.texture = picture;
            lens.enabled = picture != null && lensMat != null;
        }

        /// <summary>Water on the lens: drops 0..1, the wave's sheet 0..1 below the screen height <paramref name="line"/>.</summary>
        public void SetLens(float drops, float wash, float line, float time)
        {
            if (lensMat == null) return;
            lensMat.SetFloat(DropsId, Mathf.Clamp01(drops));
            lensMat.SetFloat(WashId, Mathf.Clamp01(wash));
            lensMat.SetFloat(LineId, line);
            lensMat.SetFloat(TimeId, time);
        }

        void OnDestroy()
        {
            if (lensMat != null) Destroy(lensMat);
        }

        /// <summary>The black PROJECT SILENT card (0 off, 1 on); the title fades in over it with the opening's spacing.</summary>
        public void SetCard(float on, float t)
        {
            card.alpha = on;
            float a = Smooth(Mathf.InverseLerp(0.15f, 0.9f, t));
            title.alpha = a;
            title.characterSpacing = Mathf.Lerp(60f, 40f, Smooth(Mathf.InverseLerp(0.15f, 2.5f, t)));
        }

        public void SetSubtitle(string text, float alpha)
        {
            if (subtitle.text != text)
                subtitle.text = text ?? "";
            subtitle.alpha = Mathf.Clamp01(alpha);
        }

        public void SetSkipHint(float a)
        {
            a = Mathf.Clamp01(a);
            skipHint.alpha = a * 0.8f;
            skipTrack.color = new Color(skipTrack.color.r, skipTrack.color.g, skipTrack.color.b, a * 0.35f);
            skipFill.color = new Color(skipFill.color.r, skipFill.color.g, skipFill.color.b, a);
        }

        public void SetSkipProgress(float p) =>
            skipFill.rectTransform.sizeDelta = new Vector2(SkipBarWidth * Mathf.Clamp01(p), 5f);

        // ------------------------------------------------------------------ helpers

        static float Smooth(float x) => x * x * (3f - 2f * x);

        static Image Full(Transform parent, string name, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<Image>();
            img.color = col;
            img.raycastTarget = false;
            return img;
        }

        static RectTransform Centered(Transform parent)
        {
            var go = new GameObject("Content", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(W, H);
            return rt;
        }

        static RawImage Raw(Transform parent, Rect r, Color col)
        {
            var go = new GameObject("Bar", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<RawImage>();
            img.texture = Texture2D.whiteTexture;
            img.color = col;
            img.raycastTarget = false;
            Place(img.rectTransform, r);
            return img;
        }

        static TextMeshProUGUI Text(Transform parent, TMP_FontAsset font, string text, Rect r, float size,
            TextAlignmentOptions align, Color col)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
                t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = col;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            Place(t.rectTransform, r);
            return t;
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

        static void Bar(RectTransform rt, bool top, float k)
        {
            rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, H * 0.12f * Mathf.Clamp01(k));
        }
    }
}
