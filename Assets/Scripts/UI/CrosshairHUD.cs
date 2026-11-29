using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.UI
{
    /// <summary>
    /// Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the
    /// centre that turns yellow while it is on something that can be used, faded yellow when someone else holds
    /// it; a double arrow while a knob is turned; the thing's name grows up out of the crosshair and sits above it).
    /// Created at runtime by PlayerAvatar for the local player only; purely local.
    /// </summary>
    public sealed class CrosshairHUD : MonoBehaviour
    {
        const string CrosshairResource = "UI/T_Crosshair_Marker";
        const string DragResource = "UI/T_Icon_DragArrows";

        [Tooltip("Crosshair size at 1080p, pixels (scales with screen height).")]
        public float crosshairSize = 80f;
        [Tooltip("Adjusting icon size at 1080p, pixels (double arrow shown while a knob is held and turned).")]
        public float dragIconSize = 42f;
        [Tooltip("Crosshair colour when nothing usable is under it.")]
        public Color idleColor = Color.white;
        [Tooltip("Crosshair colour while it is on something usable (the old hand icon's yellow).")]
        public Color interactColor = new Color(1f, 206f / 255f, 48f / 255f, 1f);
        [Tooltip("Crosshair opacity when the thing is held by someone else.")]
        public float busyAlpha = 0.35f;
        [Tooltip("Crosshair scale punch when it turns yellow.")]
        public float interactPunch = 0.15f;

        [Header("Label above the crosshair")]
        public Color labelColor = new Color(0.75f, 1f, 0.8f, 1f);
        public int labelFontSize = 22;
        [Tooltip("Label rest height above the crosshair centre at 1080p, pixels.")]
        public float labelHeight = 58f;
        [Tooltip("Seconds the label takes to grow up out of the crosshair.")]
        public float labelInTime = 0.24f;
        [Tooltip("Seconds the label takes to shrink back into the crosshair (the grow-in played backwards).")]
        public float labelOutTime = 0.24f;
        [Tooltip("The helm's label (wheel, levers) shows for at most this long while the crosshair stays on the same " +
                 "control or holds it, seconds; it comes back after looking away.")]
        public float helmLabelSeconds = 2f;

        RawImage crosshair;
        RawImage dragIcon;
        Text label;
        CanvasGroup labelGroup;
        Sequence labelTween;
        string labelText = string.Empty;
        bool crosshairWanted = true;
        bool wasInteractive;
        Text warning;
        AudioSource warningAudio;
        AudioClip warningBeep;
        [Tooltip("Warning line colour (top of the screen, blinking).")]
        public Color warningColor = new Color(1f, 0.32f, 0.22f, 1f);

        public static CrosshairHUD Create()
        {
            var go = new GameObject("CrosshairHUD");
            var hud = go.AddComponent<CrosshairHUD>();
            hud.Build();
            return hud;
        }

        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            DangerMarkersHUD.Create(transform);   // "!" over the part that needs the crew (drawn under everything else)

            var ch = new GameObject("Crosshair", typeof(RectTransform));
            ch.transform.SetParent(transform, false);
            crosshair = ch.AddComponent<RawImage>();
            crosshair.texture = Resources.Load<Texture2D>(CrosshairResource);
            crosshair.raycastTarget = false;
            crosshair.color = idleColor;
            var rt = crosshair.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(crosshairSize, crosshairSize);
            rt.anchoredPosition = Vector2.zero;

            var dg = new GameObject("DragIcon", typeof(RectTransform));
            dg.transform.SetParent(transform, false);
            dragIcon = dg.AddComponent<RawImage>();
            dragIcon.texture = Resources.Load<Texture2D>(DragResource);
            dragIcon.raycastTarget = false;
            dragIcon.color = interactColor;
            var drt = dragIcon.rectTransform;
            drt.anchorMin = drt.anchorMax = drt.pivot = new Vector2(0.5f, 0.5f);
            drt.sizeDelta = new Vector2(dragIconSize, dragIconSize);
            drt.anchoredPosition = Vector2.zero;
            dragIcon.enabled = false;

            var lg = new GameObject("Label", typeof(RectTransform));
            lg.transform.SetParent(transform, false);
            labelGroup = lg.AddComponent<CanvasGroup>();
            labelGroup.alpha = 0f;
            labelGroup.blocksRaycasts = false;
            labelGroup.interactable = false;
            label = lg.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = labelFontSize;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.color = labelColor;
            label.raycastTarget = false;
            var shadow = lg.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            var lrt = label.rectTransform;
            lrt.anchorMin = lrt.anchorMax = new Vector2(0.5f, 0.5f);
            lrt.pivot = new Vector2(0.5f, 0f);   // grows upward from its bottom edge
            lrt.sizeDelta = new Vector2(900f, 34f);
            lrt.anchoredPosition = new Vector2(0f, labelHeight);
            label.text = string.Empty;

            // A blinking warning line at the top of the screen with a short beep (e.g. the detection height).
            var wg = new GameObject("Warning", typeof(RectTransform));
            wg.transform.SetParent(transform, false);
            warning = wg.AddComponent<Text>();
            warning.font = label.font;
            warning.fontSize = 34;
            warning.fontStyle = FontStyle.Bold;
            warning.alignment = TextAnchor.UpperCenter;
            warning.color = warningColor;
            warning.raycastTarget = false;
            var wsh = wg.AddComponent<Shadow>();
            wsh.effectColor = new Color(0f, 0f, 0f, 0.7f);
            wsh.effectDistance = new Vector2(2f, -2f);
            var wrt = warning.rectTransform;
            wrt.anchorMin = wrt.anchorMax = new Vector2(0.5f, 1f);
            wrt.pivot = new Vector2(0.5f, 1f);
            wrt.sizeDelta = new Vector2(1500f, 60f);
            wrt.anchoredPosition = new Vector2(0f, -90f);
            warning.text = string.Empty;
            warningAudio = gameObject.AddComponent<AudioSource>();
            warningAudio.playOnAwake = false;
            warningAudio.spatialBlend = 0f;
            warningAudio.volume = 0.16f;
            warningBeep = MakeBeep();

            // Small hold bar just under the crosshair (the exit wheel; hidden at 0).
            progressTrack = MakeBar("ProgressTrack", new Color(0f, 0f, 0f, 0.55f), progressWidth + 4f, progressHeight + 4f);
            progressFill = MakeBar("ProgressFill", interactColor, 0f, progressHeight);
            progressFill.rectTransform.anchoredPosition += new Vector2(2f, 0f);
            SetProgress(0f);
        }

        /// <summary>Two short square-ish beeps (an old submarine alarm), synthesised.</summary>
        static AudioClip MakeBeep()
        {
            const int rate = 22050;
            int n = (int)(rate * 0.42f);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                bool on = t < 0.14f || (t > 0.22f && t < 0.36f);
                float env = on ? 1f : 0f;
                data[i] = env * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 880f * t)) * 0.25f;
            }
            var clip = AudioClip.Create("WarningBeep", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// A red warning at the top of the screen (e.g. the detection height). Callers may send it every frame; it is
        /// shown only when it first appears (or changes): it blinks for <see cref="warningShowSeconds"/> with one short
        /// beep, then goes away even if the condition lasts (user, 2026-11-29: it stayed up and beeped over the Morse
        /// signal). It shows again only after the text has gone (null) or changed. <paramref name="beepEvery"/> is
        /// kept for older callers and no longer repeats the beep.
        /// </summary>
        public void SetWarning(string text, float beepEvery = 2f)
        {
            if (warning == null)
                return;
            string t = text ?? string.Empty;
            if (t == warningWanted)
                return;
            warningWanted = t;
            if (t.Length == 0)
                return;   // the shown one runs out on its own
            warning.text = t;
            warningUntil = Time.unscaledTime + warningShowSeconds;
            if (warningAudio != null && warningBeep != null)
            {
                warningAudio.volume = warningVolume;
                warningAudio.PlayOneShot(warningBeep);
            }
        }

        [Tooltip("How long a red warning stays on screen when it appears, seconds.")]
        public float warningShowSeconds = 2f;
        [Tooltip("Warning beep volume (one beep per warning).")]
        [Range(0f, 1f)] public float warningVolume = 0.112f;   // sirens 30 % quieter (user 2026-11-29; was 0.16)
        string warningWanted = string.Empty;
        float warningUntil;

        void Update()
        {
            if (warning == null)
                return;
            bool on = Time.unscaledTime < warningUntil;
            bool visible = on && Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.36f;   // a quick blink while it is up
            if (warning.enabled != visible)
                warning.enabled = visible;
        }

        [Header("Hold bar under the crosshair")]
        public float progressWidth = 76f;
        public float progressHeight = 5f;
        [Tooltip("Bar centre below the crosshair centre at 1080p, pixels.")]
        public float progressBelow = 40f;
        Image progressTrack, progressFill;

        Image MakeBar(string name, Color c, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var img = go.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);   // grows to the right from the left end
            rt.anchoredPosition = new Vector2(-(progressWidth + 4f) * 0.5f, -progressBelow);
            rt.sizeDelta = new Vector2(w, h);
            return img;
        }

        /// <summary>
        /// Fills the small bar under the crosshair (0..1) so a hold shows when it will finish (the exit wheel);
        /// 0 hides it.
        /// </summary>
        public void SetProgress(float p)
        {
            if (progressFill == null)
                return;
            p = Mathf.Clamp01(p);
            bool show = p > 0.001f;
            if (progressTrack.enabled != show) progressTrack.enabled = show;
            if (progressFill.enabled != show) progressFill.enabled = show;
            progressFill.rectTransform.sizeDelta = new Vector2(progressWidth * p, progressHeight);
        }

        void OnDestroy()
        {
            labelTween?.Kill();
            if (crosshair != null) crosshair.rectTransform.DOKill();
        }

        public void SetCrosshairVisible(bool visible)
        {
            crosshairWanted = visible;
            RefreshCrosshair();
        }

        void RefreshCrosshair()
        {
            bool show = crosshairWanted && (dragIcon == null || !dragIcon.enabled);
            if (crosshair != null && crosshair.enabled != show)
                crosshair.enabled = show;
        }

        /// <summary>The helm: the crosshair turns yellow on the wheel or a lever;
        /// <paramref name="available"/> false draws it faded (someone else holds it).</summary>
        public void SetHandIcon(bool visible, bool available = true)
        {
            helmHand = visible;
            helmAvailable = available;
            ApplyInteract();
        }

        /// <summary>
        /// The ship's stations (radio and sonar, fuse panel, wire cabinet, oxygen pumps, periscope) turn the crosshair
        /// yellow while a control of theirs is under it or held; <paramref name="adjusting"/> shows the double arrow.
        /// </summary>
        public void SetStationHand(bool visible, bool adjusting = false)
        {
            stationHand = visible;
            stationAdjusting = adjusting;
            ApplyInteract();
        }

        bool helmHand, helmAvailable = true, stationHand, stationAdjusting;

        void ApplyInteract()
        {
            if (crosshair == null)
                return;
            bool adjusting = stationAdjusting && dragIcon != null;
            if (dragIcon != null && dragIcon.enabled != adjusting)
                dragIcon.enabled = adjusting;
            RefreshCrosshair();

            bool interactive = helmHand || stationHand;
            Color want = idleColor;
            if (interactive)
            {
                float a = helmHand && !helmAvailable && !stationHand ? busyAlpha : 1f;
                want = new Color(interactColor.r, interactColor.g, interactColor.b, interactColor.a * a);
            }
            if (crosshair.color != want)
                crosshair.color = want;

            if (interactive && !wasInteractive && interactPunch > 0f)
            {
                RectTransform rt = crosshair.rectTransform;
                rt.DOKill(true);
                rt.localScale = Vector3.one;
                rt.DOPunchScale(Vector3.one * interactPunch, 0.18f, 1, 0f).SetUpdate(true);
            }
            wasInteractive = interactive;
        }

        /// <summary>
        /// The name of what is under the crosshair, shown above it. A new text grows up out of the crosshair
        /// (small to full size); null or empty fades it out. Every crosshair label goes through here.
        /// </summary>
        public void SetLabel(string text, Color? color = null)
        {
            stationLabel = text ?? string.Empty;
            stationColor = color ?? labelColor;
            ShowLabel();
        }

        /// <summary>
        /// The helm's label (wheel and levers, set by PlayerInteractor). Shown when the stations have nothing to say,
        /// so the two callers do not clear each other every frame.
        /// </summary>
        public void SetHelmLabel(string text)
        {
            string t = text ?? string.Empty;
            if (t != helmWanted)
            {
                helmWanted = t;
                helmSince = Time.unscaledTime;   // a new control (or none): its label may show again
            }
            // Only a reminder: after helmLabelSeconds on the same control it fades out (user, 2026-11-28).
            bool expired = t.Length > 0 && helmLabelSeconds > 0f && Time.unscaledTime - helmSince > helmLabelSeconds;
            helmLabel = expired ? string.Empty : t;
            ShowLabel();
        }

        string helmWanted = string.Empty;
        float helmSince;
        string stationLabel = string.Empty, helmLabel = string.Empty;
        Color stationColor = Color.white;

        void ShowLabel()
        {
            if (stationLabel.Length > 0) ApplyLabel(stationLabel, stationColor);
            else ApplyLabel(helmLabel, labelColor);
        }

        void ApplyLabel(string t, Color c)
        {
            if (label == null)
                return;
            if (label.color != c)
                label.color = c;
            if (t == labelText)
                return;

            bool wasEmpty = labelText.Length == 0;
            bool sameThing = !wasEmpty && t.Length > 0 && Head(t) == Head(labelText);
            labelText = t;
            if (sameThing && labelGroup.alpha > 0.5f)
            {
                // Same control, new value (a knob's number while it turns): just the text, no animation.
                label.text = t;
                return;
            }
            labelTween?.Kill();
            RectTransform rt = label.rectTransform;

            if (t.Length == 0)
            {
                // Leaves the way it came (user, 2026-11-28): shrinks back down into the crosshair and fades.
                labelTween = DOTween.Sequence().SetUpdate(true)
                    .Join(rt.DOAnchorPosY(crosshairSize * 0.15f, labelOutTime).SetEase(Ease.InCubic))
                    .Join(rt.DOScale(0.2f, labelOutTime).SetEase(Ease.InBack))
                    .Join(labelGroup.DOFade(0f, labelOutTime).SetEase(Ease.InQuad))
                    .OnComplete(() => label.text = string.Empty);
                return;
            }

            label.text = t;
            if (!wasEmpty && labelGroup.alpha > 0.5f)
            {
                // Switching straight from one thing to another: a short pop in place.
                rt.anchoredPosition = new Vector2(0f, labelHeight);
                labelGroup.alpha = 1f;
                rt.localScale = Vector3.one * 0.8f;
                labelTween = DOTween.Sequence().SetUpdate(true)
                    .Join(rt.DOScale(1f, labelInTime * 0.6f).SetEase(Ease.OutBack));
                return;
            }

            rt.anchoredPosition = new Vector2(0f, crosshairSize * 0.15f);
            rt.localScale = Vector3.one * 0.2f;
            labelGroup.alpha = 0f;
            labelTween = DOTween.Sequence().SetUpdate(true)
                .Join(rt.DOAnchorPosY(labelHeight, labelInTime).SetEase(Ease.OutCubic))
                .Join(rt.DOScale(1f, labelInTime).SetEase(Ease.OutBack))
                .Join(labelGroup.DOFade(1f, labelInTime * 0.6f));
        }

        /// <summary>The part before the first "·" (the control's name without its value).</summary>
        static string Head(string t)
        {
            int i = t.IndexOf('·');
            return (i < 0 ? t : t.Substring(0, i)).Trim();
        }

        /// <summary>Old name for <see cref="SetLabel"/>.</summary>
        public void SetPrompt(string text) => SetLabel(text);
    }
}
