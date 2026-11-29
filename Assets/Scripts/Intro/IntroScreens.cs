using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The intro's screen-space overlay (MAIN_GDD › Açılış introsu): the medal title and loading line, the green
    /// phosphor dossier and map screens, the sonar boot, the game title, letterbox bars, the black fade and the skip
    /// hint. Everything is built in code on a 1920×1080 reference frame; the director feeds it shot times.
    /// </summary>
    public sealed class IntroScreens : MonoBehaviour
    {
        const float W = 1920f, H = 1080f;

        IntroConfig cfg;
        RectTransform frame;
        Texture2D white, scanTex, vignetteTex, noiseTex, ringTex, sweepTex, glintTex, dotTex;

        CanvasGroup medalGroup, dossierGroup, mapGroup, sonarGroup, titleGroup;
        RectTransform dossierRoot, mapRoot, sonarRoot;
        Image fade, barTop, barBottom;
        TextMeshProUGUI skipHint;
        TextMeshProUGUI subtitle;
        readonly List<RawImage> glitchStrips = new List<RawImage>();
        readonly List<(TextMeshProUGUI text, RawImage back)> tags = new List<(TextMeshProUGUI, RawImage)>();

        // Medal
        TextMeshProUGUI medalTitle;
        RectTransform medalLineFill;
        RawImage glint;

        // Typed text: text, reveal start, chars per second.
        sealed class Typed { public TextMeshProUGUI t; public float start; public float cps; public int shown = -1; }
        readonly List<Typed> dossierTyped = new List<Typed>();
        readonly List<Typed> mapTyped = new List<Typed>();
        readonly List<Typed> sonarTyped = new List<Typed>();

        // Dossier
        TextMeshProUGUI hexColumn, statusTag, dossierCursor;
        RawImage[] photos;
        CanvasGroup[] cards;
        float hexTimer;
        readonly System.Random rng = new System.Random(417);

        // Map
        readonly List<RectTransform> confirmedTrack = new List<RectTransform>();
        readonly List<RectTransform> forecastTrack = new List<RectTransform>();
        RectTransform traceTip;
        RectTransform contactRing, crosshair;
        CanvasGroup callout;
        Vector2 contactPos, crossStart;

        // Sonar
        RectTransform sonarContent, sweep, crtLine;
        RawImage[] blips;
        CanvasGroup scopeGroup;
        TextMeshProUGUI contactsTag;
        float lastSweepAngle;

        // Title
        TextMeshProUGUI gameTitle;

        /// <summary>Raised when a typed character appears (for the tick sound), throttled by the director.</summary>
        public event Action Typing;
        /// <summary>Raised when the sonar sweep passes the top of the scope.</summary>
        public event Action SweepPassed;

        public void Build(IntroConfig config)
        {
            cfg = config;
            MakeTextures();

            var canvasGo = new GameObject("IntroCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            // A fixed 1920×1080 frame in the middle; wider screens get black sides from the screens' own backgrounds.
            var frameGo = new GameObject("Frame", typeof(RectTransform));
            frameGo.transform.SetParent(canvasGo.transform, false);
            frame = (RectTransform)frameGo.transform;
            frame.anchorMin = frame.anchorMax = new Vector2(0.5f, 0.5f);
            frame.pivot = new Vector2(0.5f, 0.5f);
            frame.sizeDelta = new Vector2(W, H);

            BuildMedalUi(canvasGo.transform);
            dossierGroup = ScreenGroup(canvasGo.transform, "Dossier", out dossierRoot);
            BuildDossier();
            mapGroup = ScreenGroup(canvasGo.transform, "Map", out mapRoot);
            BuildMap();
            sonarGroup = ScreenGroup(canvasGo.transform, "Sonar", out sonarRoot);
            BuildSonar();
            titleGroup = Group(canvasGo.transform, "Title");
            FullImage(titleGroup.transform, "Background", Color.black);
            gameTitle = Text(Child(titleGroup.transform), cfg.titleFont, cfg.gameTitle, new Rect(0, 500, W, 120), 96,
                TextAlignmentOptions.Center, cfg.titleColor);
            gameTitle.characterSpacing = 40f;
            gameTitle.fontStyle = FontStyles.Bold;

            // Letterbox bars for the 3D shots, then the glitch strips, then the fade on top of everything.
            barTop = FullImage(canvasGo.transform, "BarTop", Color.black);
            barBottom = FullImage(canvasGo.transform, "BarBottom", Color.black);
            SetBar(barTop.rectTransform, true, 0f);
            SetBar(barBottom.rectTransform, false, 0f);
            for (int i = 0; i < 4; i++)
            {
                var s = Raw(frame, "GlitchStrip", new Rect(0, 0, W, 10), cfg.phosphor * new Color(1, 1, 1, 0.35f));
                s.enabled = false;
                glitchStrips.Add(s);
            }
            // Subtitles sit above the bottom letterbox bar, under the fade (a skip fades them out with everything).
            subtitle = Text(Child(canvasGo.transform), cfg.subtitleFont != null ? cfg.subtitleFont : cfg.titleFont, "",
                new Rect(0, 32, W, 110 * UnderPressure.Menu.GameSettings.SubtitleScale), cfg.subtitleSize * UnderPressure.Menu.GameSettings.SubtitleScale, TextAlignmentOptions.Bottom, cfg.subtitleColor);   // 32 px above the bottom (was 60)
            subtitle.characterSpacing = 0f;
            subtitle.lineSpacing = -8f;
            subtitle.outlineWidth = 0.18f;
            subtitle.outlineColor = new Color32(0, 0, 0, 220);
            subtitle.alpha = 0f;
            fade = FullImage(canvasGo.transform, "Fade", Color.black);
            // Bottom right, under the subtitles: "hold Space" centred over a bar that fills while Space is held, in a
            // greyish white (user, 2026-11-29: was Tab at the top right, in phosphor green).
            var skipGrey = new Color(0.80f, 0.82f, 0.84f, 1f);
            skipHint = Text(canvasGo.transform, cfg.screenFont, cfg.skipHintText, new Rect(0, 0, 360, 30), 24,
                TextAlignmentOptions.Center, skipGrey);
            skipHint.alpha = 0f;
            skipTrack = Raw(canvasGo.transform, "SkipTrack", new Rect(0, 0, SkipBarWidth, 4), new Color(0.55f, 0.57f, 0.6f, 1f));
            skipFill = Raw(canvasGo.transform, "SkipFill", new Rect(0, 0, 0, 4), skipGrey);
            // the corner, not the 1920-wide frame: text and bar share one centre on any screen shape
            Corner(skipHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(-240f, 34f));
            Corner(skipTrack.rectTransform, new Vector2(0f, 0.5f), new Vector2(-240f - SkipBarWidth * 0.5f, 26f));
            Corner(skipFill.rectTransform, new Vector2(0f, 0.5f), new Vector2(-240f - SkipBarWidth * 0.5f, 26f));
            SetSkipHint(0f);

            ShowOnly(null);
        }

        // ------------------------------------------------------------------ public controls

        public void ShowOnly(CanvasGroup g)
        {
            foreach (var x in new[] { medalGroup, dossierGroup, mapGroup, sonarGroup, titleGroup })
                if (x != null)
                {
                    x.alpha = x == g ? 1f : 0f;
                    x.gameObject.SetActive(x == g);
                }
        }

        public CanvasGroup Medal => medalGroup;
        public CanvasGroup Dossier => dossierGroup;
        public CanvasGroup Map => mapGroup;
        public CanvasGroup Sonar => sonarGroup;
        public CanvasGroup Title => titleGroup;

        public void SetFade(float a) => fade.color = new Color(0f, 0f, 0f, Mathf.Clamp01(a));

        public void SetLetterbox(float k)
        {
            SetBar(barTop.rectTransform, true, k);
            SetBar(barBottom.rectTransform, false, k);
        }

        public void SetSkipHint(float a)
        {
            a = Mathf.Clamp01(a);
            skipHint.alpha = a * 0.8f;
            skipTrack.color = new Color(skipTrack.color.r, skipTrack.color.g, skipTrack.color.b, a * 0.35f);
            skipFill.color = new Color(skipFill.color.r, skipFill.color.g, skipFill.color.b, a);
        }

        /// <summary>How full the hold-Tab bar is (0..1).</summary>
        public void SetSkipProgress(float p) =>
            skipFill.rectTransform.sizeDelta = new Vector2(SkipBarWidth * Mathf.Clamp01(p), skipFill.rectTransform.sizeDelta.y);

        const float SkipBarWidth = 260f;
        RawImage skipTrack, skipFill;

        /// <summary>The voice-over's Turkish subtitle (empty or alpha 0 hides it).</summary>
        public void SetSubtitle(string text, float alpha)
        {
            if (subtitle == null)
                return;
            if (subtitle.text != text)
                subtitle.text = text ?? "";
            subtitle.alpha = Mathf.Clamp01(alpha);
        }

        /// <summary>0 = off; above 0 the active screen jumps sideways and bright strips flash.</summary>
        public void SetGlitch(float k)
        {
            float off = k > 0f ? (float)(rng.NextDouble() * 2 - 1) * 40f * k : 0f;
            foreach (var r in new[] { dossierRoot, mapRoot, sonarRoot })
                if (r != null)
                    r.anchoredPosition = new Vector2(off, 0f);
            foreach (var s in glitchStrips)
            {
                bool on = k > 0f && rng.NextDouble() < 0.6;
                s.enabled = on;
                if (on)
                {
                    var rt = s.rectTransform;
                    rt.anchoredPosition = new Vector2((float)(rng.NextDouble() * 200 - 100), (float)(rng.NextDouble() * H));
                    rt.sizeDelta = new Vector2(W, 4f + (float)rng.NextDouble() * 22f);
                }
            }
        }

        public void UpdateMedal(float t, float len)
        {
            float titleIn = Smooth(Mathf.InverseLerp(4.6f, 5.6f, t));
            medalTitle.alpha = titleIn;
            medalTitle.characterSpacing = Mathf.Lerp(70f, 40f, titleIn);
            float line = Smooth(Mathf.InverseLerp(5.2f, len - 0.6f, t));
            medalLineFill.sizeDelta = new Vector2(620f * line, 2f);
            // The glint flares on the rim at 2 o'clock as the coin comes face-on.
            float g = Mathf.Exp(-Mathf.Pow((t - 4.75f) / 0.22f, 2f));
            glint.color = new Color(1f, 1f, 1f, g);
            glint.rectTransform.localScale = Vector3.one * (0.6f + 0.8f * g);
            glint.rectTransform.localRotation = Quaternion.Euler(0, 0, t * 25f);
        }

        public void UpdateDossier(float t, float len)
        {
            Reveal(dossierTyped, t);
            for (int i = 0; i < cards.Length; i++)
            {
                float a = Smooth(Mathf.InverseLerp(2.4f + i * 0.7f, 2.8f + i * 0.7f, t));
                cards[i].alpha = a * (a < 1f && rng.NextDouble() < 0.3 ? 0.4f : 1f); // flicker in
            }
            foreach (var p in photos)
                p.uvRect = new Rect((float)rng.NextDouble(), (float)rng.NextDouble(), 0.6f, 0.6f);
            hexTimer -= Time.unscaledDeltaTime;
            if (hexTimer <= 0f)
            {
                hexTimer = 0.07f;
                hexColumn.text = HexRows(22);
            }
            bool blink = Mathf.Repeat(t, 0.6f) < 0.36f;
            statusTag.alpha = t > 3.2f ? (blink ? 1f : 0.25f) : 0f;
            dossierCursor.alpha = t > 6f && blink ? 1f : 0f;
        }

        public void UpdateMap(float t, float len)
        {
            Reveal(mapTyped, t);
            float route = Mathf.InverseLerp(0.8f, 4.2f, t);
            Vector2 tip = RevealTrack(confirmedTrack, route);
            traceTip.anchoredPosition = tip;
            traceTip.gameObject.SetActive(t >= 0.8f && t < 4.2f);
            RevealTrack(forecastTrack, Mathf.InverseLerp(4.6f, 5.8f, t));
            bool atContact = t > 4.2f;
            contactRing.gameObject.SetActive(atContact);
            if (atContact)
            {
                float k = Mathf.Repeat((t - 4.2f) / 1.1f, 1f);
                contactRing.localScale = Vector3.one * Mathf.Lerp(0.3f, 1.6f, k);
                contactRing.GetComponent<RawImage>().color = cfg.phosphor * new Color(1, 1, 1, 1f - k);
            }
            float cross = Smooth(Mathf.InverseLerp(2.6f, 4.3f, t));
            crosshair.anchoredPosition = Vector2.Lerp(crossStart, contactPos, cross);
            callout.alpha = t > 4.6f ? 1f : 0f;
        }

        public void UpdateSonar(float t, float len)
        {
            // Tube warm-up: a bright line that opens into the picture.
            float open = Smooth(Mathf.InverseLerp(0.15f, 0.55f, t));
            sonarContent.localScale = new Vector3(1f, Mathf.Max(0.004f, open), 1f);
            crtLine.gameObject.SetActive(t > 0.05f && open < 0.98f);
            crtLine.sizeDelta = new Vector2(W * Mathf.Lerp(0.2f, 1f, Smooth(Mathf.InverseLerp(0.05f, 0.2f, t))), 6f);
            Reveal(sonarTyped, t);
            scopeGroup.alpha = Smooth(Mathf.InverseLerp(1.6f, 2.2f, t));
            float angle = Mathf.Max(0f, t - 1.6f) * 200f;          // degrees, clockwise from the top
            sweep.localRotation = Quaternion.Euler(0, 0, -angle);
            if (Mathf.Floor(angle / 360f) > Mathf.Floor(lastSweepAngle / 360f) || (lastSweepAngle == 0f && angle > 0f))
                SweepPassed?.Invoke();
            lastSweepAngle = angle;
            // Three contacts astern (bottom of the scope), closing in; lit when the sweep passes over them.
            for (int i = 0; i < blips.Length; i++)
            {
                float bearing = 180f + (i - 1) * 16f;
                float range = Mathf.Lerp(0.92f, 0.52f, Mathf.InverseLerp(1.8f, len, t)) + i * 0.04f;
                float a = bearing * Mathf.Deg2Rad;
                blips[i].rectTransform.anchoredPosition = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 330f * range;
                float since = Mathf.Repeat(angle - bearing, 360f) / 200f; // seconds since the sweep crossed
                blips[i].color = cfg.phosphor * new Color(1, 1, 1, t > 2f ? Mathf.Exp(-since * 1.6f) : 0f);
            }
            contactsTag.alpha = t > 3.2f && Mathf.Repeat(t, 0.5f) < 0.32f ? 1f : 0f;
        }

        public void UpdateTitle(float t, float len)
        {
            float a = Smooth(Mathf.InverseLerp(0.2f, 1.1f, t)) * (1f - Smooth(Mathf.InverseLerp(len - 0.9f, len, t)));
            gameTitle.alpha = a;
            gameTitle.characterSpacing = Mathf.Lerp(60f, 40f, Smooth(Mathf.InverseLerp(0.2f, len, t)));
        }

        // ------------------------------------------------------------------ medal UI

        void BuildMedalUi(Transform canvas)
        {
            medalGroup = Group(canvas, "MedalUi");
            Transform p = Child(medalGroup.transform);
            medalTitle = Text(p, cfg.titleFont, cfg.medalTitle, new Rect(0, 150, W, 80), 64, TextAlignmentOptions.Center, cfg.titleColor);
            medalTitle.fontStyle = FontStyles.Bold;
            var track = Raw(p, "LineTrack", new Rect(W / 2 - 310, 130, 620, 2), new Color(0.2f, 0.22f, 0.24f));
            var fill = Raw(p, "LineFill", new Rect(W / 2 - 310, 130, 0, 2), cfg.phosphor);
            medalLineFill = fill.rectTransform;
            _ = track;
            glint = Raw(p, "Glint", new Rect(0, 0, 220, 220), Color.clear);
            glint.texture = glintTex;
            var gr = glint.rectTransform;
            gr.pivot = new Vector2(0.5f, 0.5f);
            // On the rim at about 2 o'clock of a coin centred 70 px above the middle, radius about 330 px.
            gr.anchoredPosition = new Vector2(W / 2 + 330f * 0.866f, H / 2 + 70f + 330f * 0.5f);
        }

        // ------------------------------------------------------------------ dossier

        void BuildDossier()
        {
            var p = dossierRoot;
            AddTyped(dossierTyped, Text(p, cfg.screenFont, "U.S. NAVY  //  OFFICE OF NAVAL INTELLIGENCE  //  IMAGING DATABASE NETWORK",
                new Rect(60, 1000, 1400, 50), 36, TextAlignmentOptions.Left, cfg.phosphor), 0.1f, 90f);
            Tag(p, "TOP SECRET", new Rect(1640, 1004, 220, 44), 34);
            Line(p, new Vector2(60, 990), new Vector2(1860, 990), 2f, cfg.phosphorDim);

            string tree = "> ARCHIVE\n  1979_GROTON\n  1981_HOLY_LOCH\n  1982_KINGS_BAY\n  1983_NORFOLK\n    <mark=#9EEE9E>PROJECT_SILENT</mark>\n    PERSONNEL\n    INCIDENT_0340\n  1984_ROTA\n  MISC\n  SIGINT\n  PHOTO_RECON";
            var treeText = Text(p, cfg.screenFont, tree, new Rect(60, 560, 320, 410), 28, TextAlignmentOptions.TopLeft, cfg.phosphorDim);
            AddTyped(dossierTyped, treeText, 0.3f, 160f);

            AddTyped(dossierTyped, Text(p, cfg.screenFont, "FILE 0417-S  //  PROJECT SILENT",
                new Rect(420, 900, 1200, 70), 64, TextAlignmentOptions.Left, cfg.phosphor), 0.8f, 40f);
            AddTyped(dossierTyped, Text(p, cfg.screenFont, "SILENT SONAR SYSTEM  -  PROTOTYPE UNIT 01  -  CARRIER: ATTACK SUBMARINE",
                new Rect(420, 860, 1200, 40), 30, TextAlignmentOptions.Left, cfg.phosphorDim), 1.4f, 80f);
            AddTyped(dossierTyped, Text(p, cfg.screenFont, "STATUS:", new Rect(420, 790, 160, 50), 40, TextAlignmentOptions.Left, cfg.phosphor), 2.0f, 30f);
            statusTag = Tag(p, "STOLEN", new Rect(580, 790, 170, 50), 40);
            statusTag.alpha = 0f;
            AddTyped(dossierTyped, Text(p, cfg.screenFont, "LAST SEEN: NAVAL STATION NORFOLK, VA  -  0340 HRS  -  TWO PERSONS",
                new Rect(420, 745, 1200, 40), 30, TextAlignmentOptions.Left, cfg.phosphorDim), 2.6f, 70f);

            photos = new RawImage[2];
            cards = new CanvasGroup[2];
            for (int i = 0; i < 2; i++)
            {
                float x = 420 + i * 590;
                var cardGo = new GameObject("Card" + i, typeof(RectTransform));
                cardGo.transform.SetParent(p, false);
                var cr = (RectTransform)cardGo.transform;
                Stretch(cr);
                cards[i] = cardGo.AddComponent<CanvasGroup>();
                cards[i].alpha = 0f;
                Frame(cr, new Rect(x, 190, 560, 320), cfg.phosphorDim);
                photos[i] = Raw(cr, "Photo", new Rect(x + 16, 206, 210, 288), cfg.phosphorDim * new Color(1, 1, 1, 0.55f));
                photos[i].texture = noiseTex;
                // A head-and-shoulders silhouette, then the black bar over the face.
                var head = Raw(cr, "Head", new Rect(x + 76, 360, 90, 110), new Color(0.02f, 0.05f, 0.03f, 0.9f));
                head.texture = dotTex;
                Raw(cr, "Shoulders", new Rect(x + 36, 206, 170, 150), new Color(0.02f, 0.05f, 0.03f, 0.9f)).texture = dotTex;
                Raw(cr, "Redact", new Rect(x + 50, 392, 140, 40), Color.black);
                Text(cr, cfg.screenFont, "[ REDACTED ]", new Rect(x + 16, 214, 210, 30), 22, TextAlignmentOptions.Center, cfg.phosphor);
                string[] labels = { "FULL NAME:", "AGE:", "ORIGIN:", "AFFILIATION:" };
                string[] values = { "████████", "UNKNOWN", "U.S.S.R.", i == 0 ? "SOVIET NAVY (SUSP.)" : "SOVIET NAVY (SUSP.)" };
                for (int k = 0; k < labels.Length; k++)
                {
                    float y = 450 - k * 62;
                    Text(cr, cfg.screenFont, labels[k], new Rect(x + 244, y, 300, 30), 26, TextAlignmentOptions.Left, cfg.phosphorDim);
                    if (k == 0)
                        Tag(cr, "REDACTED", new Rect(x + 244, y - 34, 200, 34), 28);
                    else
                        Text(cr, cfg.screenFont, values[k], new Rect(x + 244, y - 34, 310, 34), 30, TextAlignmentOptions.Left, cfg.phosphor);
                }
                Text(cr, cfg.screenFont, i == 0 ? "SUBJECT A" : "SUBJECT B", new Rect(x, 516, 300, 30), 26, TextAlignmentOptions.Left, cfg.phosphor);
            }

            hexColumn = Text(p, cfg.screenFont, HexRows(22), new Rect(1640, 190, 240, 760), 24, TextAlignmentOptions.TopLeft, cfg.phosphorDim);
            Line(p, new Vector2(60, 150), new Vector2(1860, 150), 2f, cfg.phosphorDim);
            AddTyped(dossierTyped, Text(p, cfg.screenFont, "A> TRACE LAST CONTACT", new Rect(60, 90, 900, 50), 40, TextAlignmentOptions.Left, cfg.phosphor), 6.0f, 18f);
            dossierCursor = Text(p, cfg.screenFont, "█", new Rect(60 + 22 * 19.2f, 90, 40, 50), 40, TextAlignmentOptions.Left, cfg.phosphor);
            dossierCursor.alpha = 0f;
        }

        string HexRows(int n)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++)
                sb.Append("X_").Append(rng.Next(0x100000, 0xFFFFFF).ToString("X6")).Append("  ")
                  .Append((rng.NextDouble()).ToString("0.00")).Append('\n');
            return sb.ToString();
        }

        // ------------------------------------------------------------------ map

        // Map frame and projection (plain longitude/latitude, enough for a 1980s tracking plot).
        static readonly Rect MapRect = new Rect(160, 140, 1600, 800);
        const float Lon0 = -82f, Lon1 = 52f, Lat0 = 28f, Lat1 = 82f;

        static Vector2 Geo(float lon, float lat) => new Vector2(
            MapRect.x + (lon - Lon0) / (Lon1 - Lon0) * MapRect.width,
            MapRect.y + (lat - Lat0) / (Lat1 - Lat0) * MapRect.height);

        // Simplified coastlines (lon, lat), drawn by hand for the plot.
        static readonly double[][] Coasts =
        {
            new double[] { -81,30, -80,32, -77.5,34.5, -75.5,35.5, -76,37, -75,38.5, -74,40, -72,41, -70,41.6, -70.5,43, -67,44.6, -66,45, -64,45.5, -61,45.5, -60,47, -59,48, -56,49.5, -55.5,51.5, -57,52.5, -60,55, -62,57.5, -64.5,60, -70,61, -77,62.5, -82,63 },
            new double[] { -59,47.6, -56,47.5, -53,47, -52.8,48.5, -55.5,49.8, -57.5,51.4 },
            new double[] { -73,78, -66,80.5, -60,82, -45,82, -30,82, -20,81, -18,77, -22,73, -22,70, -26,68.5, -32,68, -38,65.6, -42,63, -44,60, -48,61, -51,63.5, -53,66, -54,69, -56,72, -58,75.5, -66,76.5, -73,78 },
            new double[] { -24,65.5, -22,66.4, -16.5,66.5, -14.5,65.8, -13.5,65, -15,64.2, -19,63.4, -22.5,63.8, -24,64.8, -24,65.5 },
            new double[] { -5.7,50, -3,50.6, 0,50.8, 1.4,51.2, 1.7,52.7, 0.3,53.5, -0.5,54.5, -1.6,55.6, -2,56, -1.8,57.5, -3.5,58.6, -5,58.6, -6.2,57.5, -5.6,56.3, -5,55, -3,54.5, -3,53.4, -4.6,53, -4.3,52, -5.2,51.7, -3.4,51.4, -5.7,50 },
            new double[] { -6,52, -6,53.4, -6.2,54, -5.6,54.6, -7,55.3, -8.4,55.2, -10,54.2, -10,52.2, -9.7,51.5, -8,51.6, -6,52 },
            new double[] { -9,43.2, -8,43.7, -4,43.4, -1.5,43.4, -1.2,46, -2.2,47.2, -4.6,48, -1.6,48.7, -1,49.4, 1.6,50.2, 2.5,51.1, 4,51.6, 4.8,52.9, 6.5,53.5, 8.5,53.8, 8.7,55.5, 8.2,56.8, 10.5,57.7, 10.4,56.4, 12.5,56, 12.8,55.5 },
            new double[] { 10.5,59, 8,58.1, 5.6,58.9, 5,60.5, 5,62, 7,62.8, 9,63.6, 11,64.6, 12.5,66, 14,67.5, 15.5,68.5, 17,69.2, 19,69.8, 22,70.3, 25.5,71, 28,71, 31,70.3, 33,69.4, 36,69, 40,67.8, 41,66.6, 38,66, 34.5,66.5, 33,66.4, 35,64.4, 37.5,64.5, 40,64.7, 44,66.2, 44,68.4, 46,68.2, 50,67.8, 53,68.3 },
        };

        static readonly float[] Route = { -76.3f,36.9f, -70f,38.5f, -60f,41.5f, -48f,46f, -36f,52f, -24f,58f, -14f,62.2f, -8f,63f };
        static readonly float[] Projected = { -8f,63f, 0f,65.5f, 8f,68.5f, 16f,71.2f, 25f,72.4f, 33.4f,69.1f };

        void BuildMap()
        {
            var p = mapRoot;
            AddTyped(mapTyped, Text(p, cfg.screenFont, "NORTH ATLANTIC  //  TRACK 0417-S  //  GEO. COMMS.",
                new Rect(60, 1000, 1300, 50), 36, TextAlignmentOptions.Left, cfg.phosphor), 0.1f, 90f);
            Tag(p, "LIVE", new Rect(1760, 1004, 100, 44), 34);
            Line(p, new Vector2(60, 990), new Vector2(1860, 990), 2f, cfg.phosphorDim);

            if (cfg.atlanticChart != null)
                Raw(p, "Atlantic chart", MapRect, Color.white).texture = cfg.atlanticChart;
            else
            {
                Color grid = cfg.phosphorDim * new Color(1, 1, 1, 0.28f);
                for (float lon = -80f; lon <= 50f; lon += 10f)
                    Line(p, Geo(lon, Lat0), Geo(lon, Lat1), 1f, grid);
                for (float lat = 30f; lat <= 80f; lat += 10f)
                    Line(p, Geo(Lon0, lat), Geo(Lon1, lat), 1f, grid);
                foreach (var c in Coasts)
                    for (int i = 0; i + 3 < c.Length; i += 2)
                        Line(p, Geo((float)c[i], (float)c[i + 1]), Geo((float)c[i + 2], (float)c[i + 3]), 2f, cfg.phosphorDim);
            }
            Frame(p, MapRect, cfg.phosphorDim);
            BuildTrack(p, Route, false, confirmedTrack);
            BuildTrack(p, Projected, true, forecastTrack);
            traceTip = Raw(p, "Trace head", new Rect(0, 0, 8, 8), cfg.phosphor).rectTransform;
            traceTip.pivot = Vector2.one * 0.5f;

            Vector2 norfolk = Geo(-76.3f, 36.9f);
            Vector2 murmansk = Geo(33.4f, 69.1f);
            contactPos = Geo(-8f, 63f);
            Raw(p, "Norfolk", new Rect(norfolk.x - 6, norfolk.y - 6, 12, 12), cfg.phosphor);
            Text(p, cfg.screenFont, "NORFOLK, VA", new Rect(norfolk.x + 14, norfolk.y - 36, 260, 32), 28, TextAlignmentOptions.Left, cfg.phosphor);
            Raw(p, "Murmansk", new Rect(murmansk.x - 6, murmansk.y - 6, 12, 12), cfg.phosphorDim);
            Text(p, cfg.screenFont, "SEVEROMORSK", new Rect(murmansk.x - 120, murmansk.y + 14, 240, 32), 28, TextAlignmentOptions.Center, cfg.phosphorDim);
            Text(p, cfg.screenFont, "GIUK GAP", new Rect(contactPos.x - 60, contactPos.y - 60, 200, 30), 26, TextAlignmentOptions.Left, cfg.phosphorDim);

            var ring = Raw(p, "ContactRing", new Rect(contactPos.x - 60, contactPos.y - 60, 120, 120), cfg.phosphor);
            ring.texture = ringTex;
            contactRing = ring.rectTransform;
            contactRing.pivot = new Vector2(0.5f, 0.5f);
            contactRing.anchoredPosition = contactPos;

            // The crosshair that hunts for the contact (four ticks round a box).
            var crossGo = new GameObject("Crosshair", typeof(RectTransform));
            crossGo.transform.SetParent(p, false);
            crosshair = (RectTransform)crossGo.transform;
            crosshair.anchorMin = crosshair.anchorMax = Vector2.zero;
            crosshair.sizeDelta = Vector2.zero;
            Frame(crosshair, new Rect(-22, -22, 44, 44), cfg.phosphor);
            Line(crosshair, new Vector2(-60, 0), new Vector2(-32, 0), 2f, cfg.phosphor);
            Line(crosshair, new Vector2(32, 0), new Vector2(60, 0), 2f, cfg.phosphor);
            Line(crosshair, new Vector2(0, -60), new Vector2(0, -32), 2f, cfg.phosphor);
            Line(crosshair, new Vector2(0, 32), new Vector2(0, 60), 2f, cfg.phosphor);
            crossStart = Geo(-40f, 70f);
            crosshair.anchoredPosition = crossStart;

            var calloutGo = new GameObject("Callout", typeof(RectTransform));
            calloutGo.transform.SetParent(p, false);
            Stretch((RectTransform)calloutGo.transform);
            callout = calloutGo.AddComponent<CanvasGroup>();
            callout.alpha = 0f;
            var cp = (RectTransform)calloutGo.transform;
            float cx = contactPos.x - 520, cy = contactPos.y + 64;
            Raw(cp, "Back", new Rect(cx, cy, 460, 200), cfg.screenBackground * new Color(1, 1, 1, 0.92f));
            Frame(cp, new Rect(cx, cy, 460, 200), cfg.phosphor);
            Tag(cp, "LAST CONTACT", new Rect(cx + 16, cy + 140, 260, 44), 36);
            Text(cp, cfg.screenFont, "HEADING  045  /  12 KTS\nDEPTH    UNKNOWN\nDEST.    SOVIET WATERS", new Rect(cx + 18, cy + 18, 430, 112), 30,
                TextAlignmentOptions.TopLeft, cfg.phosphor);
            Line(cp, new Vector2(cx + 460, cy + 100), contactPos + new Vector2(-40, 20), 2f, cfg.phosphor);

            AddTyped(mapTyped, Text(p, cfg.screenFont, "A> TRACE LAST CONTACT  ...  MATCH FOUND", new Rect(60, 60, 1200, 50), 40,
                TextAlignmentOptions.Left, cfg.phosphor), 0.2f, 30f);
        }

        void BuildTrack(RectTransform parent, float[] coordinates, bool dashed, List<RectTransform> segments)
        {
            for (int i = 0; i + 3 < coordinates.Length; i += 2)
            {
                Vector2 a = Geo(coordinates[i], coordinates[i + 1]);
                Vector2 b = Geo(coordinates[i + 2], coordinates[i + 3]);
                float distance = Vector2.Distance(a, b);
                int count = Mathf.Max(1, Mathf.RoundToInt(distance / (dashed ? 26f : 8f)));
                for (int j = 0; j < count; j++)
                {
                    Vector2 start = Vector2.Lerp(a, b, j / (float)count);
                    Vector2 end = Vector2.Lerp(a, b, (j + (dashed ? 0.58f : 1f)) / count);
                    var segment = Line(parent, start, end, dashed ? 2f : 3f, dashed ? cfg.phosphorDim : cfg.phosphor);
                    segment.localScale = new Vector3(0f, 1f, 1f);
                    segments.Add(segment);
                }
            }
        }

        static Vector2 RevealTrack(List<RectTransform> segments, float progress)
        {
            float cursor = progress * segments.Count;
            Vector2 tip = segments[0].anchoredPosition;
            for (int i = 0; i < segments.Count; i++)
            {
                RectTransform segment = segments[i];
                float visible = Mathf.Clamp01(cursor - i);
                segment.localScale = new Vector3(visible, 1f, 1f);
                if (visible > 0f)
                    tip = segment.anchoredPosition + (Vector2)(segment.localRotation * Vector3.right) * (segment.sizeDelta.x * visible);
            }
            return tip;
        }

        // ------------------------------------------------------------------ sonar

        void BuildSonar()
        {
            var contentGo = new GameObject("Tube", typeof(RectTransform));
            contentGo.transform.SetParent(sonarRoot, false);
            sonarContent = (RectTransform)contentGo.transform;
            Stretch(sonarContent);
            sonarContent.pivot = new Vector2(0.5f, 0.5f);
            var p = sonarContent;

            string boot = "BIOS 2.1  (C) 1983  U.S. NAVY\nMEMORY TEST ....... 640K OK\nTRANSDUCER ARRAY ... ONLINE\nPASSIVE MODE ....... SILENT\nA> SONAR.EXE";
            AddTyped(sonarTyped, Text(p, cfg.screenFont, boot, new Rect(60, 760, 760, 260), 34, TextAlignmentOptions.TopLeft, cfg.phosphorDim), 0.5f, 120f);
            AddTyped(sonarTyped, Text(p, cfg.screenFont, "U.S. NAVY · SILENT SONAR SYSTEM", new Rect(0, 980, W, 70), 56,
                TextAlignmentOptions.Center, cfg.phosphor), 1.4f, 50f);

            var scopeGo = new GameObject("Scope", typeof(RectTransform));
            scopeGo.transform.SetParent(p, false);
            var sc = (RectTransform)scopeGo.transform;
            Stretch(sc);
            scopeGroup = scopeGo.AddComponent<CanvasGroup>();
            Vector2 c = new Vector2(W / 2, 480);
            foreach (float r in new[] { 330f, 220f, 110f })
            {
                var ring = Raw(sc, "Ring", new Rect(c.x - r, c.y - r, r * 2, r * 2), cfg.phosphorDim * new Color(1, 1, 1, 0.8f));
                ring.texture = ringTex;
            }
            Line(sc, c + new Vector2(-340, 0), c + new Vector2(340, 0), 1f, cfg.phosphorDim * new Color(1, 1, 1, 0.5f));
            Line(sc, c + new Vector2(0, -340), c + new Vector2(0, 340), 1f, cfg.phosphorDim * new Color(1, 1, 1, 0.5f));
            Text(sc, cfg.screenFont, "000", new Rect(c.x - 40, c.y + 340, 80, 30), 26, TextAlignmentOptions.Center, cfg.phosphorDim);
            Text(sc, cfg.screenFont, "180", new Rect(c.x - 40, c.y - 372, 80, 30), 26, TextAlignmentOptions.Center, cfg.phosphorDim);
            Text(sc, cfg.screenFont, "BOW", new Rect(c.x + 50, c.y + 300, 120, 30), 24, TextAlignmentOptions.Left, cfg.phosphorDim);
            Text(sc, cfg.screenFont, "STERN", new Rect(c.x + 50, c.y - 330, 120, 30), 24, TextAlignmentOptions.Left, cfg.phosphorDim);
            var sw = Raw(sc, "Sweep", new Rect(c.x - 330, c.y - 330, 660, 660), cfg.phosphor);
            sw.texture = sweepTex;
            sweep = sw.rectTransform;
            sweep.pivot = new Vector2(0.5f, 0.5f);
            sweep.anchoredPosition = c;
            blips = new RawImage[3];
            for (int i = 0; i < 3; i++)
            {
                var g = new GameObject("BlipPivot", typeof(RectTransform));
                g.transform.SetParent(sc, false);
                var gp = (RectTransform)g.transform;
                gp.anchorMin = gp.anchorMax = Vector2.zero;
                gp.anchoredPosition = c;
                gp.sizeDelta = Vector2.zero;
                blips[i] = Raw(gp, "Blip", new Rect(-14, -14, 28, 28), cfg.phosphor);
                blips[i].texture = dotTex;
                blips[i].rectTransform.pivot = new Vector2(0.5f, 0.5f);
            }
            Raw(sc, "Own", new Rect(c.x - 5, c.y - 5, 10, 10), cfg.phosphor);
            contactsTag = Tag(sc, "CONTACTS ASTERN: 3", new Rect(1300, 300, 470, 48), 38);
            Text(sc, cfg.screenFont, "BEARING  170-190\nRANGE    CLOSING\nMODE     PASSIVE", new Rect(1300, 160, 470, 120), 32,
                TextAlignmentOptions.TopLeft, cfg.phosphor);

            var line = Raw(sonarRoot, "CrtLine", new Rect(0, H / 2 - 3, W, 6), new Color(0.85f, 1f, 0.85f, 1f));
            crtLine = line.rectTransform;
            crtLine.pivot = new Vector2(0.5f, 0.5f);
            crtLine.anchoredPosition = new Vector2(W / 2, H / 2);
        }

        // ------------------------------------------------------------------ building helpers

        CanvasGroup Group(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var g = go.AddComponent<CanvasGroup>();
            g.interactable = false;
            g.blocksRaycasts = false;
            return g;
        }

        // A content frame matching the 1920×1080 reference, centred in its group.
        RectTransform Child(Transform group)
        {
            var go = new GameObject("Content", typeof(RectTransform));
            go.transform.SetParent(group, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(W, H);
            return rt;
        }

        // A phosphor screen: full-screen background, content, scanlines and vignette on top.
        CanvasGroup ScreenGroup(Transform canvas, string name, out RectTransform content)
        {
            var g = Group(canvas, name);
            FullImage(g.transform, "Background", cfg.screenBackground);
            content = Child(g.transform);
            var scan = FullRaw(g.transform, "Scanlines", new Color(0, 0, 0, 0.15f));
            scan.texture = scanTex;
            scan.uvRect = new Rect(0, 0, 1, H / 3f);
            var vig = FullRaw(g.transform, "Vignette", new Color(0.0f, 0.02f, 0.01f, 0.85f));
            vig.texture = vignetteTex;
            return g;
        }

        Image FullImage(Transform parent, string name, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        RawImage FullRaw(Transform parent, string name, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<RawImage>();
            img.color = c;
            img.texture = white;
            img.raycastTarget = false;
            return img;
        }

        RawImage Raw(Transform parent, string name, Rect r, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<RawImage>();
            img.texture = white;
            img.color = c;
            img.raycastTarget = false;
            Place(img.rectTransform, r);
            return img;
        }

        TextMeshProUGUI Text(Transform parent, TMP_FontAsset font, string text, Rect r, float size, TextAlignmentOptions align, Color c)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
                t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = c;
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            t.characterSpacing = 2f;
            Place(t.rectTransform, r);
            return t;
        }

        // Reverse video: a phosphor block with dark text.
        TextMeshProUGUI Tag(Transform parent, string text, Rect r, float size)
        {
            var go = new GameObject("Tag", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            Place(rt, r);
            var back = go.AddComponent<RawImage>();
            back.texture = white;
            back.color = cfg.phosphor;
            back.raycastTarget = false;
            var t = Text(go.transform, cfg.screenFont, text, new Rect(0, 0, r.width, r.height), size, TextAlignmentOptions.Center, cfg.screenBackground);
            // The tag's block follows the text's alpha (see LateUpdate).
            tags.Add((t, back));
            return t;
        }

        void Frame(RectTransform p, Rect r, Color c)
        {
            Line(p, new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), 2f, c);
            Line(p, new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), 2f, c);
            Line(p, new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax), 2f, c);
            Line(p, new Vector2(r.xMin, r.yMax), new Vector2(r.xMin, r.yMin), 2f, c);
        }

        RectTransform Line(RectTransform p, Vector2 a, Vector2 b, float width, Color c)
        {
            var img = Raw(p, "Line", new Rect(0, 0, 1, 1), c);
            var rt = img.rectTransform;
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = a;
            Vector2 d = b - a;
            rt.sizeDelta = new Vector2(d.magnitude + width * 0.5f, width);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            return rt;
        }

        static void Corner(RectTransform rt, Vector2 pivot, Vector2 fromBottomRight)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = pivot;
            rt.anchoredPosition = fromBottomRight;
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

        static void SetBar(RectTransform rt, bool top, float k)
        {
            rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, H * 0.12f * Mathf.Clamp01(k));
        }

        void AddTyped(List<Typed> list, TextMeshProUGUI t, float start, float cps)
        {
            t.maxVisibleCharacters = 0;
            list.Add(new Typed { t = t, start = start, cps = cps });
        }

        void Reveal(List<Typed> list, float time)
        {
            bool typed = false;
            foreach (var x in list)
            {
                int n = time < x.start ? 0 : Mathf.FloorToInt((time - x.start) * x.cps);
                n = Mathf.Min(n, 9999);
                if (n != x.shown)
                {
                    if (n > x.shown && x.shown >= 0 && n <= x.t.textInfo.characterCount)
                        typed = true;
                    x.shown = n;
                    x.t.maxVisibleCharacters = n;
                }
            }
            if (typed)
                Typing?.Invoke();
        }

        static float Smooth(float x) => x * x * (3f - 2f * x);

        // ------------------------------------------------------------------ textures

        void MakeTextures()
        {
            white = Texture2D.whiteTexture;

            scanTex = new Texture2D(1, 3, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            scanTex.SetPixels(new[] { Color.white, Color.clear, Color.clear });
            scanTex.Apply();

            vignetteTex = Radial(128, (r) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.05f, r)));
            dotTex = Radial(64, (r) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 1f, r)));
            ringTex = Radial(512, (r) => Mathf.Clamp01(1f - Mathf.Abs(r - 0.985f) / 0.012f));
            glintTex = Make(128, (x, y) =>
            {
                float ax = Mathf.Abs(x), ay = Mathf.Abs(y);
                float star = Mathf.Exp(-ay * 40f) * (1f - ax) + Mathf.Exp(-ax * 40f) * (1f - ay);
                float core = Mathf.Exp(-(x * x + y * y) * 30f);
                return Mathf.Clamp01(star * 0.9f + core);
            });
            // The sweep: a bright leading edge on the clockwise side fading back over about 60 degrees.
            sweepTex = Make(256, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y);
                if (r > 1f) return 0f;
                float ang = Mathf.Atan2(x, y) * Mathf.Rad2Deg;      // 0 at the top, clockwise positive
                float behind = Mathf.Repeat(-ang, 360f);            // degrees behind the edge
                return behind < 60f ? Mathf.Pow(1f - behind / 60f, 2f) * 0.55f : 0f;
            });

            noiseTex = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var px = new Color[128 * 128];
            for (int i = 0; i < px.Length; i++)
            {
                float v = (float)rng.NextDouble();
                px[i] = new Color(v, v, v, 1f);
            }
            noiseTex.SetPixels(px);
            noiseTex.Apply();
        }

        static Texture2D Radial(int size, Func<float, float> alpha) =>
            Make(size, (x, y) => alpha(Mathf.Sqrt(x * x + y * y)));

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

        // Reverse-video blocks are as visible as their text.
        void LateUpdate()
        {
            foreach (var (text, back) in tags)
            {
                Color c = back.color;
                c.a = text.alpha;
                back.color = c;
            }
        }
    }
}
