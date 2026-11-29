using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnderPressure.Menu.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>Layout and drawing helpers of the main menu (1920×1080 reference, origin top-left like the UX spec).</summary>
    public static class MenuUI
    {
        public static MainMenuConfig Cfg;
        static Texture2D star, gradient;

        public static RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            return rt;
        }

        /// <summary>Places by the spec's coordinates: (x, y) from the top-left, size w × h.</summary>
        public static RectTransform Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static TextMeshProUGUI Text(Transform parent, TMP_FontAsset font, string text, float size, Color c,
                                           TextAlignmentOptions align = TextAlignmentOptions.TopLeft, float spacing = 0f)
        {
            RectTransform rt = Node("Text", parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = text;
            t.fontSize = size;
            t.color = c;
            t.alignment = align;
            t.characterSpacing = spacing;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Image Box(Transform parent, Color c)
        {
            RectTransform rt = Node("Box", parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        public static RawImage Raw(Transform parent, Texture tex, Color c)
        {
            RectTransform rt = Node("Raw", parent);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.texture = tex;
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>A 1 px frame (four boxes) inside a rect.</summary>
        public static void Frame(RectTransform parent, Color c, float px = 1f)
        {
            foreach (var (min, max, off0, off1) in new[]
                     {
                         (new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -px), Vector2.zero),
                         (new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, px)),
                         (new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(px, 0)),
                         (new Vector2(1, 0), new Vector2(1, 1), new Vector2(-px, 0), Vector2.zero),
                     })
            {
                Image b = Box(parent, c);
                b.name = "Frame";
                RectTransform rt = b.rectTransform;
                rt.anchorMin = min;
                rt.anchorMax = max;
                rt.offsetMin = off0;
                rt.offsetMax = off1;
            }
        }

        /// <summary>A flat five-point star (the selection marker and the stamp's emblem).</summary>
        public static Texture2D Star
        {
            get
            {
                if (star != null) return star;
                const int n = 64;
                star = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "MenuStar", wrapMode = TextureWrapMode.Clamp };
                var pts = new Vector2[10];
                for (int i = 0; i < 10; i++)
                {
                    float a = Mathf.PI / 2f + i * Mathf.PI / 5f;
                    float r = i % 2 == 0 ? 0.48f : 0.19f;
                    pts[i] = new Vector2(0.5f + Mathf.Cos(a) * r, 0.5f + Mathf.Sin(a) * r - 0.03f);
                }
                var px = new Color32[n * n];
                const int ss = 4;   // supersampled edges
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        int hit = 0;
                        for (int sy = 0; sy < ss; sy++)
                            for (int sx = 0; sx < ss; sx++)
                                if (Inside(pts, new Vector2((x + (sx + 0.5f) / ss) / n, (y + (sy + 0.5f) / ss) / n))) hit++;
                        px[y * n + x] = new Color32(255, 255, 255, (byte)(255 * hit / (ss * ss)));
                    }
                star.SetPixels32(px);
                star.Apply();
                return star;
            }
        }

        /// <summary>Left-to-right fade (the panel's backing).</summary>
        public static Texture2D Gradient
        {
            get
            {
                if (gradient != null) return gradient;
                gradient = new Texture2D(256, 1, TextureFormat.RGBA32, false) { name = "MenuGradient", wrapMode = TextureWrapMode.Clamp };
                for (int x = 0; x < 256; x++)
                {
                    float a = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, x / 255f));
                    gradient.SetPixel(x, 0, new Color(1f, 1f, 1f, a));
                }
                gradient.Apply();
                return gradient;
            }
        }

        static bool Inside(Vector2[] poly, Vector2 p)
        {
            bool c = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
                if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                    p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    c = !c;
            return c;
        }

        public static T Link<T>(this T t, GameObject go) where T : Tween => t.SetUpdate(true).SetLink(go);
    }

    // ====================================================================== focusable things

    /// <summary>Anything the shared selection (mouse, keyboard, gamepad) can land on.</summary>
    public abstract class MenuFocusable
    {
        public RectTransform Root;
        public bool Enabled = true;
        public bool Selected { get; private set; }
        public MenuAudio Audio;

        public virtual bool Contains(Vector2 screenPoint, Camera cam) =>
            RectTransformUtility.RectangleContainsScreenPoint(Root, screenPoint, cam);

        public void SetSelected(bool on, bool instant = false)
        {
            if (Selected == on) return;
            Selected = on;
            OnSelected(on, instant);
        }

        protected abstract void OnSelected(bool on, bool instant);
        public virtual void Press() { }
        /// <summary>Left/right; returns false when it does nothing here (the edge).</summary>
        public virtual bool Adjust(int dir, bool repeat) => false;
        /// <summary>The mouse is dragging on it (sliders).</summary>
        public virtual void Drag(Vector2 screenPoint, Camera cam) { }
        public virtual bool Draggable => false;
    }

    /// <summary>A main menu item: index, label, Cyrillic sub-label; selected = red bar, star, shift (UX §4.1).</summary>
    public sealed class MainItem : MenuFocusable
    {
        readonly TextMeshProUGUI index, label, cyr;
        readonly RawImage star;
        readonly Image bar;
        readonly Action onPress;
        Tween breathe;
        const float LabelX = 56f;

        public MainItem(Transform parent, int number, string text, string cyrillic, Action onPress)
        {
            this.onPress = onPress;
            Root = MenuUI.Node("Item_" + text, parent);
            MenuUI.Place(Root, 0, 0, 640, 64);
            index = MenuUI.Text(Root, MenuUI.Cfg.monoFont, number.ToString("00"), 20, MenuColors.BoneDim);
            MenuUI.Place(index.rectTransform, 0, 22, 40, 24);
            label = MenuUI.Text(Root, MenuUI.Cfg.itemFont, text, 44, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(label.rectTransform, LabelX, 4, 460, 56);
            cyr = MenuUI.Text(Root, MenuUI.Cfg.monoFont, cyrillic, 20, MenuColors.BoneDim.A(0f), TextAlignmentOptions.TopLeft, 6);
            MenuUI.Place(cyr.rectTransform, LabelX + 2, 54, 400, 22);
            star = MenuUI.Raw(Root, MenuUI.Star, MenuColors.Red);
            MenuUI.Place(star.rectTransform, 6, 20, 22, 22);
            star.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            star.rectTransform.anchoredPosition = new Vector2(17, -31);
            star.rectTransform.localScale = Vector3.zero;
            bar = MenuUI.Box(Root, MenuColors.Red);
            MenuUI.Place(bar.rectTransform, -24, 12, 4, 40);
            bar.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            bar.rectTransform.anchoredPosition = new Vector2(-22, -32);
            bar.rectTransform.localScale = new Vector3(1f, 0f, 1f);
        }

        public TextMeshProUGUI Label => label;

        protected override void OnSelected(bool on, bool instant)
        {
            GameObject go = Root.gameObject;
            float k = instant ? 0f : 1f;
            DOTween.Kill(label); DOTween.Kill(label.rectTransform); DOTween.Kill(star.rectTransform); DOTween.Kill(bar.rectTransform);
            DOTween.Kill(index); DOTween.Kill(cyr);
            breathe?.Kill();
            if (on)
            {
                label.DOColor(MenuColors.Bone, 0.12f * k).SetEase(Ease.OutQuad).Link(go);
                label.rectTransform.DOAnchorPosX(LabelX + 14f, 0.18f * k).SetEase(Ease.OutCubic).Link(go);
                index.DOFade(0f, 0.1f * k).Link(go);
                cyr.DOFade(0.75f, 0.2f * k).Link(go);
                star.rectTransform.localEulerAngles = new Vector3(0, 0, -30f);
                star.rectTransform.DOScale(1f, 0.22f * k).SetEase(Ease.OutBack, 2f).Link(go);
                star.rectTransform.DOLocalRotate(Vector3.zero, 0.22f * k).SetEase(Ease.OutCubic).Link(go);
                bar.rectTransform.DOScaleY(1f, 0.16f * k).SetEase(Ease.OutCubic).Link(go);
                if (!GameSettings.ReducedMotion)
                    breathe = star.DOFade(0.75f, 0.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).Link(go);
                Audio?.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
            }
            else
            {
                label.DOColor(MenuColors.BoneDim, 0.12f * k).SetEase(Ease.InQuad).Link(go);
                label.rectTransform.DOAnchorPosX(LabelX, 0.12f * k).SetEase(Ease.InQuad).Link(go);
                index.DOFade(1f, 0.12f * k).Link(go);
                cyr.DOFade(0f, 0.12f * k).Link(go);
                star.DOFade(1f, 0f).Link(go);
                star.rectTransform.DOScale(0f, 0.12f * k).SetEase(Ease.InQuad).Link(go);
                bar.rectTransform.DOScaleY(0f, 0.12f * k).SetEase(Ease.InQuad).Link(go);
            }
        }

        public override void Press()
        {
            GameObject go = Root.gameObject;
            label.color = MenuColors.RedHot;
            label.DOColor(MenuColors.Bone, 0.2f).Link(go);
            label.rectTransform.localScale = Vector3.one * 0.96f;
            label.rectTransform.DOScale(1f, 0.14f).SetEase(Ease.OutBack, 3f).Link(go);
            bar.rectTransform.DOPunchScale(new Vector3(0f, 0.3f, 0f), 0.2f, 6, 0.5f).Link(go);
            onPress?.Invoke();
        }

        /// <summary>OYNA: the star spins, the letters scatter, the bar shrinks last.</summary>
        public void PlayOut(float delay)
        {
            GameObject go = Root.gameObject;
            star.rectTransform.DOLocalRotate(new Vector3(0, 0, 180f), 0.3f).SetEase(Ease.OutCubic).Link(go);
            label.DOFade(0f, 0.3f).SetDelay(delay).Link(go);
            label.rectTransform.DOAnchorPosY(label.rectTransform.anchoredPosition.y + 6f, 0.3f).SetDelay(delay).Link(go);
            bar.rectTransform.DOScaleY(0f, 0.2f).SetDelay(delay + 0.25f).Link(go);
            star.DOFade(0f, 0.2f).SetDelay(delay + 0.3f).Link(go);
            cyr.DOFade(0f, 0.2f).SetDelay(delay).Link(go);
        }
    }

    /// <summary>A text button in a thin frame (UYGULA, GERİ AL, dialog answers; UX §4.3).</summary>
    public sealed class MenuButton : MenuFocusable
    {
        readonly Image fill;
        readonly TextMeshProUGUI text;
        readonly Image[] frame;
        readonly Action onPress;

        public MenuButton(Transform parent, string caption, float x, float y, float w, Action onPress)
        {
            this.onPress = onPress;
            Root = MenuUI.Place(MenuUI.Node("Button_" + caption, parent), x, y, w, 56);
            fill = MenuUI.Box(Root, MenuColors.Red.A(0f));
            MenuUI.Stretch(fill.rectTransform);
            MenuUI.Frame(Root, MenuColors.Bone.A(0.3f));
            frame = Root.GetComponentsInChildren<Image>();
            text = MenuUI.Text(Root, MenuUI.Cfg.itemFont, caption, 30, MenuColors.Bone, TextAlignmentOptions.Center, 3);
            MenuUI.Stretch(text.rectTransform);
            Root.pivot = new Vector2(0.5f, 0.5f);
            Root.anchoredPosition += new Vector2(w * 0.5f, -28f);
        }

        public void SetEnabled(bool on)
        {
            Enabled = on;
            text.color = on ? (Selected ? MenuColors.Bone : MenuColors.Bone) : MenuColors.Disabled;
            foreach (Image f in frame)
                if (f != fill) f.color = (on ? MenuColors.Bone : MenuColors.Disabled).A(on ? (Selected ? 1f : 0.3f) : 0.4f);
            if (!on) fill.color = fill.color.A(0f);
        }

        protected override void OnSelected(bool on, bool instant)
        {
            GameObject go = Root.gameObject;
            float d = instant ? 0f : 0.12f;
            fill.DOFade(on && Enabled ? 0.85f : 0f, d).SetEase(Ease.OutQuad).Link(go);
            foreach (Image f in frame)
                if (f != fill) f.DOColor((Enabled ? MenuColors.Bone : MenuColors.Disabled).A(on ? 1f : 0.3f), d).Link(go);
            if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
        }

        public override void Press()
        {
            if (!Enabled) { Audio?.Play(MenuAudio.Cue.Denied, 0.4f); return; }
            Root.localScale = Vector3.one * 0.95f;
            Root.DOScale(1f, 0.14f).SetEase(Ease.OutBack).Link(Root.gameObject);
            Audio?.Play(MenuAudio.Cue.Select, 0.7f, 0.03f);
            onPress?.Invoke();
        }
    }

    /// <summary>A settings row: label on the left, a control on the right (UX §2.2, §4.2).</summary>
    public abstract class SettingRow : MenuFocusable
    {
        protected readonly TextMeshProUGUI label;
        protected readonly Image focusBar, backing;
        protected readonly RectTransform control;
        protected TextMeshProUGUI valueText;
        Image pendingDot;
        public Func<bool> IsDisabled;
        public string DisabledText = "";

        protected SettingRow(Transform parent, string caption)
        {
            Root = MenuUI.Node("Row_" + caption, parent);
            MenuUI.Place(Root, 0, 0, 880, 60);
            backing = MenuUI.Box(Root, MenuColors.Bone.A(0f));
            MenuUI.Stretch(backing.rectTransform);
            focusBar = MenuUI.Box(Root, MenuColors.Red);
            MenuUI.Place(focusBar.rectTransform, 0, 10, 3, 40);
            focusBar.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            focusBar.rectTransform.anchoredPosition = new Vector2(1.5f, -30f);
            focusBar.rectTransform.localScale = new Vector3(1f, 0f, 1f);
            label = MenuUI.Text(Root, MenuUI.Cfg.bodyFont, caption, 30, MenuColors.BoneDim, TextAlignmentOptions.Left, 2);
            MenuUI.Place(label.rectTransform, 24, 0, 420, 60);
            pendingDot = MenuUI.Box(Root, MenuColors.Brass.A(0f));
            MenuUI.Place(pendingDot.rectTransform, 8, 26, 8, 8);
            control = MenuUI.Place(MenuUI.Node("Control", Root), 440, 0, 420, 60);
        }

        protected bool Disabled => IsDisabled != null && IsDisabled();

        protected override void OnSelected(bool on, bool instant)
        {
            GameObject go = Root.gameObject;
            float d = instant ? 0f : 0.12f;
            label.DOColor(on ? MenuColors.Bone : MenuColors.BoneDim, d).SetEase(Ease.OutQuad).Link(go);
            focusBar.rectTransform.DOScaleY(on ? 1f : 0f, d).SetEase(Ease.OutQuad).Link(go);
            backing.DOFade(on ? 0.05f : 0f, d).Link(go);
            if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.4f, 0.06f);
        }

        public void SetPending(bool on) => pendingDot.DOFade(on ? 1f : 0f, 0.15f).Link(Root.gameObject);

        protected void PunchValue()
        {
            if (valueText == null) return;
            valueText.rectTransform.DOKill(true);
            valueText.rectTransform.DOPunchScale(Vector3.one * 0.08f, 0.15f, 4, 0.5f).Link(Root.gameObject);
        }

        protected void DeniedFlash(Graphic g)
        {
            Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
            if (g == null) return;
            Color c = g.color;
            g.color = MenuColors.RedHot;
            g.DOColor(c, 0.25f).Link(Root.gameObject);
        }

        public abstract void Refresh();
    }

    /// <summary>A slider row: red fill, bone handle, value readout (UX §2.2). Steps of 5 % by keys.</summary>
    public sealed class SliderRow : SettingRow
    {
        readonly Image track, fill, handle;
        readonly float min, max, steps;
        readonly Func<float> get;
        readonly Action<float> set;
        readonly Func<float, string> format;
        const float TrackX = 0f, TrackW = 300f;
        int lastStep = int.MinValue;

        public SliderRow(Transform parent, string caption, float min, float max, Func<float> get, Action<float> set,
                         Func<float, string> format, float steps = 20f) : base(parent, caption)
        {
            this.min = min; this.max = max; this.get = get; this.set = set; this.format = format; this.steps = steps;
            track = MenuUI.Box(control, MenuColors.BoneDim.A(0.4f));
            MenuUI.Place(track.rectTransform, TrackX, 28, TrackW, 4);
            fill = MenuUI.Box(control, MenuColors.Red);
            MenuUI.Place(fill.rectTransform, TrackX, 28, 0, 4);
            handle = MenuUI.Box(control, MenuColors.Bone);
            MenuUI.Place(handle.rectTransform, TrackX, 16, 16, 28);
            handle.rectTransform.pivot = new Vector2(0.5f, 1f);
            valueText = MenuUI.Text(control, MenuUI.Cfg.monoFont, "", 28, MenuColors.Bone, TextAlignmentOptions.Right);
            MenuUI.Place(valueText.rectTransform, 320, 8, 100, 44);
            valueText.rectTransform.pivot = new Vector2(1f, 0.5f);
            valueText.rectTransform.anchoredPosition = new Vector2(420, -30);
            Refresh();
        }

        float K => Mathf.InverseLerp(min, max, get());

        public override void Refresh()
        {
            float k = K;
            float x = TrackX + TrackW * k;
            handle.rectTransform.DOKill();
            handle.rectTransform.DOAnchorPosX(x, 0.08f).SetEase(Ease.OutQuad).Link(Root.gameObject);
            fill.rectTransform.sizeDelta = new Vector2(TrackW * k, 4);
            valueText.text = format(get());
        }

        protected override void OnSelected(bool on, bool instant)
        {
            base.OnSelected(on, instant);
            handle.DOColor(on ? MenuColors.Brass : MenuColors.Bone, instant ? 0f : 0.12f).Link(Root.gameObject);
        }

        public override bool Adjust(int dir, bool repeat)
        {
            float v = get();
            float n = SettingsMath.Nudge(v, dir, min, max, steps);
            if (Mathf.Approximately(n, v)) { DeniedFlash(fill); return false; }
            Apply(n);
            return true;
        }

        void Apply(float v)
        {
            set(v);
            Refresh();
            int step = Mathf.RoundToInt(Mathf.InverseLerp(min, max, v) * steps);
            if (step != lastStep)
            {
                lastStep = step;
                Audio?.Play(MenuAudio.Cue.Slider, 0.4f, 0f);
                PunchValue();
            }
        }

        public override bool Draggable => true;

        public override void Drag(Vector2 screenPoint, Camera cam)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(track.rectTransform, screenPoint, cam, out Vector2 local))
                return;
            float k = Mathf.Clamp01(local.x / TrackW);
            float v = Mathf.Lerp(min, max, k);
            float step = (max - min) / steps;
            v = min + Mathf.Round((v - min) / step) * step;
            if (!Mathf.Approximately(v, get())) Apply(v);
        }
    }

    /// <summary>A ‹ value › stepper (instead of dropdowns, so it works on a gamepad; UX §2.2).</summary>
    public sealed class StepperRow : SettingRow
    {
        readonly TextMeshProUGUI left, right;
        readonly Func<int> get;
        readonly Action<int> set;
        readonly Func<int> count;
        readonly Func<int, string> name;
        readonly bool wrap;

        public StepperRow(Transform parent, string caption, Func<int> count, Func<int, string> name, Func<int> get, Action<int> set,
                          bool wrap = false) : base(parent, caption)
        {
            this.count = count; this.name = name; this.get = get; this.set = set; this.wrap = wrap;
            left = MenuUI.Text(control, MenuUI.Cfg.boldFont, "‹", 40, MenuColors.Bone, TextAlignmentOptions.Center);
            MenuUI.Place(left.rectTransform, 0, 2, 40, 56);
            right = MenuUI.Text(control, MenuUI.Cfg.boldFont, "›", 40, MenuColors.Bone, TextAlignmentOptions.Center);
            MenuUI.Place(right.rectTransform, 380, 2, 40, 56);
            valueText = MenuUI.Text(control, MenuUI.Cfg.bodyFont, "", 30, MenuColors.Bone, TextAlignmentOptions.Center, 2);
            MenuUI.Place(valueText.rectTransform, 40, 0, 340, 60);
            valueText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            valueText.rectTransform.anchoredPosition = new Vector2(210, -30);
            Refresh();
        }

        public override void Refresh()
        {
            int n = count(), i = get();
            bool off = Disabled;
            valueText.text = off ? DisabledText : name(i);
            valueText.font = off ? MenuUI.Cfg.crtFont : MenuUI.Cfg.bodyFont;
            valueText.color = off ? MenuColors.Phosphor.A(0.85f) : MenuColors.Bone;
            left.color = (off || (!wrap && i <= 0)) ? MenuColors.Disabled : MenuColors.Bone;
            right.color = (off || (!wrap && i >= n - 1)) ? MenuColors.Disabled : MenuColors.Bone;
        }

        public override bool Adjust(int dir, bool repeat)
        {
            if (Disabled) { DeniedFlash(null); return false; }
            int n = count(), i = get();
            int j = SettingsMath.Step(i, dir, n, wrap);
            if (j == i) { DeniedFlash(dir < 0 ? left : right); return false; }
            set(j);
            Refresh();
            Audio?.Play(MenuAudio.Cue.Stepper, 0.5f, 0.04f);
            PunchValue();
            TextMeshProUGUI arrow = dir < 0 ? left : right;
            arrow.rectTransform.DOKill(true);
            arrow.rectTransform.DOPunchAnchorPos(new Vector2(dir * 6f, 0f), 0.15f, 4, 0.5f).Link(Root.gameObject);
            return true;
        }

        public override void Press()
        {
            // a click on a chevron steps that way; a click elsewhere (or Enter) steps forward
            Adjust(1, false);
        }

        public bool ClickArrow(Vector2 screenPoint, Camera cam)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(left.rectTransform, screenPoint, cam)) { Adjust(-1, false); return true; }
            if (RectTransformUtility.RectangleContainsScreenPoint(right.rectTransform, screenPoint, cam)) { Adjust(1, false); return true; }
            return false;
        }
    }

    /// <summary>A two-position switch with AÇIK / KAPALI written beside it (the text is the main cue; UX §2.2).</summary>
    public sealed class ToggleRow : SettingRow
    {
        readonly Image well, knob;
        readonly Func<bool> get;
        readonly Action<bool> set;

        public ToggleRow(Transform parent, string caption, Func<bool> get, Action<bool> set) : base(parent, caption)
        {
            this.get = get; this.set = set;
            well = MenuUI.Box(control, MenuColors.BoneDim.A(0.35f));
            MenuUI.Place(well.rectTransform, 0, 16, 56, 28);
            knob = MenuUI.Box(well.rectTransform, MenuColors.Bone);
            MenuUI.Place(knob.rectTransform, 3, 3, 22, 22);
            valueText = MenuUI.Text(control, MenuUI.Cfg.bodyFont, "", 30, MenuColors.Bone, TextAlignmentOptions.Left, 2);
            MenuUI.Place(valueText.rectTransform, 76, 0, 200, 60);
            Refresh();
        }

        public override void Refresh()
        {
            bool on = get();
            knob.rectTransform.DOKill();
            knob.rectTransform.DOAnchorPosX(on ? 31f : 3f, 0.12f).SetEase(Ease.OutCubic).Link(Root.gameObject);
            well.DOColor(on ? MenuColors.Red : MenuColors.BoneDim.A(0.35f), 0.12f).Link(Root.gameObject);
            valueText.text = on ? "AÇIK" : "KAPALI";
        }

        public override void Press() => Flip();

        public override bool Adjust(int dir, bool repeat)
        {
            bool want = dir > 0;
            if (want == get()) { Audio?.Play(MenuAudio.Cue.Denied, 0.3f); return false; }
            Flip();
            return true;
        }

        void Flip()
        {
            bool v = !get();
            set(v);
            Refresh();
            PunchValue();
            Audio?.Play(v ? MenuAudio.Cue.ToggleOn : MenuAudio.Cue.ToggleOff, 0.6f, 0f);
        }
    }

    /// <summary>A modal question (quit, keep display, reset): dims the screen, the safe answer is selected first (UX §5.3–5.5).</summary>
    public sealed class MenuDialog
    {
        public RectTransform Root;
        public readonly List<MenuFocusable> Buttons = new List<MenuFocusable>();
        public TextMeshProUGUI Title, Sub;
        public Action OnCancel;
        readonly Image dim;
        readonly CanvasGroup group;

        public MenuDialog(Transform canvas, string title, string sub, string a, Action onA, string b, Action onB, MenuAudio audio)
        {
            Root = MenuUI.Node("Dialog", canvas);
            MenuUI.Stretch(Root);
            group = Root.gameObject.AddComponent<CanvasGroup>();
            dim = MenuUI.Box(Root, new Color(0f, 0f, 0f, 0f));
            MenuUI.Stretch(dim.rectTransform);
            RectTransform card = MenuUI.Place(MenuUI.Node("Card", Root), 240, 410, 640, 260);
            Image bg = MenuUI.Box(card, MenuColors.Ink.A(0.96f));
            MenuUI.Stretch(bg.rectTransform);
            Image top = MenuUI.Box(card, MenuColors.Red);
            MenuUI.Place(top.rectTransform, 0, 0, 640, 3);
            Title = MenuUI.Text(card, MenuUI.Cfg.itemFont, title, 34, MenuColors.Bone, TextAlignmentOptions.Center, 2);
            MenuUI.Place(Title.rectTransform, 20, 40, 600, 44);
            Sub = MenuUI.Text(card, MenuUI.Cfg.crtFont, sub, 28, MenuColors.Phosphor.A(0.85f), TextAlignmentOptions.Center);
            MenuUI.Place(Sub.rectTransform, 20, 96, 600, 34);
            // the first given answer is the safe one and starts selected
            var safe = new MenuButton(card, a, 120, 170, 190, onA) { Audio = audio };
            var other = new MenuButton(card, b, 330, 170, 190, onB) { Audio = audio };
            Buttons.Add(safe);
            Buttons.Add(other);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition += new Vector2(320, -130);
            card.localScale = Vector3.one * 0.94f;
            group.alpha = 0f;
            dim.DOFade(0.4f, 0.15f).Link(Root.gameObject);
            group.DOFade(1f, 0.18f).Link(Root.gameObject);
            card.DOScale(1f, 0.18f).SetEase(Ease.OutBack, 1.2f).Link(Root.gameObject);
            audio?.Play(MenuAudio.Cue.Dialog, 0.55f, 0f);
            audio?.Duck(true);
        }

        public void Close(MenuAudio audio)
        {
            audio?.Duck(false);
            group.DOFade(0f, 0.12f).Link(Root.gameObject).OnComplete(() => UnityEngine.Object.Destroy(Root.gameObject));
        }
    }
}
