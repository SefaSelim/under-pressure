using TMPro;
using UnderPressure.Power;
using UnderPressure.Wire;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// What every player sees and hears of the tutorial (MAIN_GDD › Başlangıç eğitimi): the cabin lights go down (the
    /// power-cut look of <see cref="ShipPower"/>, dark but not black) while it runs, a warm spotlight from the ceiling
    /// falls on the puzzle being taught (none during the opening), the radio speaks each line (with a
    /// Turkish subtitle at the bottom of the screen), and at the end the radio cuts out and the lights come back.
    /// The things the crew must use in the current lesson blink with a soft white outline (QuickOutline), and any
    /// player can hold Space to skip the tutorial for everyone.
    /// </summary>
    /// <remarks>
    /// Reads the director's SyncVars and events only; no gameplay. The fuse lesson's real power cut and repair also
    /// drive ShipPower, so while the tutorial runs the cabin is put back to dark whenever something lights it.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TutorialDirector))]
    public sealed class TutorialPresenter : MonoBehaviour
    {
        TutorialDirector director;
        TutorialConfig config;
        ShipPower shipPower;
        TutorialRadio radio;
        // One light per spot of the current lesson (pooled); none during the opening.
        readonly System.Collections.Generic.List<Light> spots = new System.Collections.Generic.List<Light>();
        readonly System.Collections.Generic.List<(Transform t, Vector3 aim, Vector3 lamp, float angle)> targets =
            new System.Collections.Generic.List<(Transform, Vector3, Vector3, float)>();
        float spotLevel;
        bool darkened, ended;
        int shownStep = -2;

        Canvas canvas;
        TextMeshProUGUI subtitle;
        float subtitleUntil;
        float subtitleAlpha;

        void Awake()
        {
            director = GetComponent<TutorialDirector>();
            config = director.config;
            director.LineStarted += OnLine;
            director.Ended += OnEnded;
        }

        void OnDestroy()
        {
            if (director != null)
            {
                director.LineStarted -= OnLine;
                director.Ended -= OnEnded;
            }
            if (canvas != null) Destroy(canvas.gameObject);
            ClearOutlines();
        }

        void Start()
        {
            shipPower = FindAnyObjectByType<ShipPower>();
            if (config != null)
            {
                GameObject r = GameObject.Find(config.radioName);
                if (r != null)
                {
                    radio = r.GetComponent<TutorialRadio>();
                    if (radio == null) radio = r.AddComponent<TutorialRadio>();
                }
            }
            wirePresenter = FindAnyObjectByType<WireCabinetPresenter>();
            if (config != null && config.darkLights != null)
                foreach (TutorialConfig.DarkLight d in config.darkLights)
                {
                    GameObject g = d != null ? GameObject.Find(d.name) : null;
                    Light l = g != null ? g.GetComponent<Light>() : null;
                    if (l != null) darkLights.Add((l, l.enabled, d.litIn));
                    else if (d != null) Debug.LogWarning("[Tutorial] light to darken not found: " + d.name);
                }
            BuildSubtitles();
        }

        // Lamps that stay lit in a power cut (the wire cabinet's lamp and the helm status LED, the fuse panel's lamps)
        // go dark while the tutorial runs, each back on during its own lesson (its light is part of that puzzle).
        // Restored when the tutorial ends.
        WireCabinetPresenter wirePresenter;
        readonly System.Collections.Generic.List<(Light light, bool wasOn, TutorialConfig.Puzzle litIn)> darkLights =
            new System.Collections.Generic.List<(Light, bool, TutorialConfig.Puzzle)>();

        void UpdateDarkExtras(bool on)
        {
            TutorialConfig.Step s = director.CurrentStep;
            bool Hidden(TutorialConfig.Puzzle p) => on && !(s != null && s.puzzle == p);
            if (wirePresenter != null) wirePresenter.forcedDark = Hidden(TutorialConfig.Puzzle.HelmWires);
            foreach (var d in darkLights)
            {
                bool want = d.wasOn && !Hidden(d.litIn);
                if (d.light != null && d.light.enabled != want)
                    d.light.enabled = want;
            }
        }

        // ------------------------------------------------------------------ lines

        void OnLine(int index)
        {
            if (config == null || index < 0 || index >= config.lines.Length)
                return;
            TutorialConfig.Line l = config.lines[index];
            if (radio != null && l.clip != null)
                radio.Say(l.clip, config.clickClip, config.staticClip, config.voiceVolume, config.staticVolume);
            if (config.subtitles && subtitle != null)
            {
                float length = l.clip != null ? l.clip.length : 3f;
                subtitleStart = Time.time + 0.12f;
                subtitleUntil = subtitleStart + length + 0.3f;
                // Long lines are shown a few sentences at a time, each page for a share of the line by its length.
                pages = TutorialConfig.SplitPages(l.subtitle);
                pageEnds = new float[pages.Count];
                if (l.pageTimes != null && l.pageTimes.Length == pages.Count - 1)
                {
                    // Page changes at the pauses found in the recording (setup menu), so the text keeps pace with the voice.
                    for (int i = 0; i < pages.Count - 1; i++)
                        pageEnds[i] = subtitleStart + l.pageTimes[i];
                    pageEnds[pages.Count - 1] = subtitleStart + length;
                }
                else
                {
                    int total = 0;
                    foreach (string pg in pages) total += pg.Length;
                    float acc = 0f;
                    for (int i = 0; i < pages.Count; i++)
                    {
                        acc += total > 0 ? length * pages[i].Length / total : length;
                        pageEnds[i] = subtitleStart + acc;
                    }
                }
                shownPage = -1;
                ShowPage();
            }
        }

        // Subtitle pages: about two lines each, broken at sentence ends (user's long recorded lines, 2026-11-29).
        System.Collections.Generic.List<string> pages = new System.Collections.Generic.List<string>();
        float[] pageEnds = new float[0];
        float subtitleStart;
        int shownPage = -1;

        void ShowPage()
        {
            if (subtitle == null || pages.Count == 0)
                return;
            int page = 0;
            while (page < pages.Count - 1 && Time.time >= pageEnds[page]) page++;
            if (page != shownPage)
            {
                shownPage = page;
                subtitle.text = pages[page];
            }
        }


        void OnEnded()
        {
            ended = true;
            ClearOutlines();
            if (radio != null && config != null) radio.Cut(config.cutoffClip);
            subtitleUntil = 0f;
            Invoke(nameof(LightsBack), 1.6f);
        }

        void LightsBack()
        {
            darkened = false;
            if (shipPower != null && !shipPower.IsPowered)
            {
                // Only if the ship really has power (the fuse lesson is solved by now).
                var fuse = FindAnyObjectByType<PowerFuseStation>();
                if (fuse == null || fuse.Powered)
                    shipPower.PlayRestore();
            }
        }

        // ------------------------------------------------------------------ per frame

        void Update()
        {
            if (director == null || config == null)
                return;
            bool on = director.active && !ended;

            UpdateDarkExtras(on);

            // Dark cabin: the power-cut look, re-applied if the fuse lesson's repair lights it up.
            if (on && shipPower != null && shipPower.IsPowered)
            {
                if (!darkened) shipPower.PlayCut();
                else shipPower.SetImmediate(false);
                darkened = true;
            }

            // Spotlights: none during the opening, then on what the lesson is about (fade in on a change).
            if (on && director.step != shownStep)
            {
                shownStep = director.step;
                PickTargets();
                PickOutlines();
                spotLevel = 0f;
            }
            UpdateOutlines(on);
            UpdateSkip();
            float want = on && targets.Count > 0 ? 1f : 0f;
            spotLevel = Mathf.MoveTowards(spotLevel, want, Time.deltaTime * (want > spotLevel ? 1.2f : 2f));
            for (int i = 0; i < spots.Count; i++)
            {
                Light l = spots[i];
                bool use = i < targets.Count && targets[i].t != null && spotLevel > 0.001f;
                l.enabled = use;
                if (!use) continue;
                l.intensity = config.spotIntensity * Mathf.SmoothStep(0f, 1f, spotLevel);
                Vector3 aim = targets[i].t.position + targets[i].aim;
                Vector3 from = aim + targets[i].lamp;
                l.transform.SetPositionAndRotation(from, Quaternion.LookRotation(aim - from));
                l.spotAngle = targets[i].angle;
                l.innerSpotAngle = targets[i].angle * 0.55f;
            }

            ShowPage();
            // Subtitle fade.
            float subWant = Time.time < subtitleUntil ? 1f : 0f;
            subtitleAlpha = Mathf.MoveTowards(subtitleAlpha, subWant, Time.deltaTime * 5f);
            if (subtitle != null) subtitle.alpha = subtitleAlpha;
        }

        void PickTargets()
        {
            targets.Clear();
            TutorialConfig.Step s = director.CurrentStep;
            // The opening is fully dark (no spotlight); lights come only with the lessons.
            if (director.step >= 0 && s != null && s.spots != null)
            {
                foreach (TutorialConfig.Spot sp in s.spots)
                {
                    GameObject t = sp != null ? GameObject.Find(sp.target) : null;
                    if (t != null) targets.Add((t.transform, sp.aimOffset, sp.lampOffset, sp.angle > 0f ? sp.angle : config.spotAngle));
                    else if (sp != null) Debug.LogWarning("[Tutorial] spotlight target not found: " + sp.target);
                }
            }
            while (spots.Count < targets.Count)
            {
                var go = new GameObject("Tutorial_Spotlight_" + spots.Count);
                go.transform.SetParent(transform, false);
                var l = go.AddComponent<Light>();
                l.type = LightType.Spot;
                l.shadows = spots.Count == 0 ? LightShadows.Soft : LightShadows.None;
                l.color = config.spotColor;
                l.spotAngle = config.spotAngle;
                l.innerSpotAngle = config.spotAngle * 0.55f;
                l.range = config.spotRange;
                l.enabled = false;
                spots.Add(l);
            }
        }

        // ------------------------------------------------------------------ outlines (what to use now)

        readonly System.Collections.Generic.List<Outline> outlines = new System.Collections.Generic.List<Outline>();

        void PickOutlines()
        {
            ClearOutlines();
            TutorialConfig.Step s = director.CurrentStep;
            if (director.step < 0 || s == null || s.outlines == null || s.outlines.Length == 0)
                return;
            var seen = new System.Collections.Generic.HashSet<GameObject>();
            Transform[] all = FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (string pattern in s.outlines)
            {
                if (string.IsNullOrEmpty(pattern)) continue;
                int found = 0;
                foreach (Transform t in all)
                {
                    if (t == null || !Matches(t.name, pattern) || !seen.Add(t.gameObject)) continue;
                    if (t.GetComponentInChildren<Renderer>() == null) continue;
                    Outline o = t.gameObject.AddComponent<Outline>();
                    o.OutlineMode = Outline.Mode.OutlineVisible;
                    o.OutlineWidth = config.outlineWidth;
                    o.OutlineColor = config.outlineColor;
                    outlines.Add(o);
                    found++;
                }
                if (found == 0) Debug.LogWarning("[Tutorial] outline target not found: " + pattern);
            }
        }

        void ClearOutlines()
        {
            foreach (Outline o in outlines)
                if (o != null) Destroy(o);
            outlines.Clear();
        }

        void UpdateOutlines(bool on)
        {
            if (outlines.Count == 0)
                return;
            if (!on) { ClearOutlines(); return; }
            // A soft pulse (bright, dim, bright) rather than a hard on/off, so it draws the eye without flicker.
            float period = Mathf.Max(0.2f, config.blinkPeriod);
            float k = 0.5f + 0.5f * Mathf.Cos(Time.time * Mathf.PI * 2f / period);
            Color c = config.outlineColor;
            c.a *= Mathf.Lerp(config.blinkMin, 1f, k * k * (3f - 2f * k));
            foreach (Outline o in outlines)
                if (o != null && o.OutlineColor != c)
                    o.OutlineColor = c;
        }

        /// <summary>Name match with '*' as any text.</summary>
        static bool Matches(string name, string pattern)
        {
            if (pattern.IndexOf('*') < 0) return name == pattern;
            string rx = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$";
            return System.Text.RegularExpressions.Regex.IsMatch(name, rx);
        }

        // ------------------------------------------------------------------ skip (hold Space)

        TextMeshProUGUI skipText;
        Image skipFill;
        float skipHeld;
        bool skipSent;
        float waitingShownUntil;

        void UpdateSkip()
        {
            bool can = !director.finished && !ended && !skipSent;
            bool focused = Application.isFocused && !UnderPressure.Multiplayer.InviteOverlay.IsOpen;
            Keyboard kb = Keyboard.current;
            bool held = can && focused && kb != null && kb.spaceKey.isPressed;   // was Tab (user, 2026-11-29)
            // Alone: no skipping; trying shows a red "second player awaited" for a moment (user, 2026-11-29).
            bool alone = director.WaitingForCrew;
            if (held && alone) waitingShownUntil = Time.unscaledTime + 2f;
            bool showWaiting = can && Time.unscaledTime < waitingShownUntil;
            skipHeld = held && !alone ? skipHeld + Time.unscaledDeltaTime : Mathf.MoveTowards(skipHeld, 0f, Time.unscaledDeltaTime * 3f);
            float need = Mathf.Max(0.1f, config.skipHoldSeconds);
            if (held && !alone && skipHeld >= need)
            {
                skipSent = true;
                if (Mirror.NetworkClient.active) director.CmdSkip();
            }
            if (skipText != null)
            {
                string want = showWaiting ? config.waitingForCrewText : config.skipHint;
                if (skipText.text != want)
                {
                    skipText.text = want;
                    skipText.color = showWaiting ? config.waitingForCrewColor : SkipGrey;
                    if (showWaiting) skipText.alpha = 1f;
                }
                float a = can ? (held || showWaiting ? 1f : 0.55f) : 0f;
                skipText.alpha = Mathf.MoveTowards(skipText.alpha, a, Time.unscaledDeltaTime * 4f);
                if (skipFill != null)
                {
                    skipFill.rectTransform.sizeDelta = new Vector2(SkipBarWidth * Mathf.Clamp01(skipHeld / need), 5f);
                    Color fc = skipFill.color;
                    fc.a = showWaiting ? 0f : skipText.alpha;
                    skipFill.color = fc;
                    Color tc = skipTrack.color;
                    tc.a = showWaiting ? 0f : skipText.alpha * 0.3f;
                    skipTrack.color = tc;
                }
            }
        }

        void BuildSkipHint()
        {
            var tgo = new GameObject("SkipHint", typeof(RectTransform));
            tgo.transform.SetParent(canvas.transform, false);
            skipText = tgo.AddComponent<TextMeshProUGUI>();
            if (config.subtitleFont != null) skipText.font = config.subtitleFont;
            skipText.fontSize = 22f;
            skipText.color = SkipGrey;
            skipText.alignment = TextAlignmentOptions.Center;
            skipText.textWrappingMode = TextWrappingModes.NoWrap;
            skipText.raycastTarget = false;
            skipText.outlineWidth = 0.18f;
            skipText.outlineColor = new Color32(0, 0, 0, 220);
            skipText.text = config.skipHint;
            skipText.alpha = 0f;
            var rt = skipText.rectTransform;
            // bottom right, centred over its bar, greyish white (user, 2026-11-29: was Tab at the top right)
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(-280f, 34f);
            rt.sizeDelta = new Vector2(480f, 30f);

            // Bar under the hint that fills while Tab is held: a dim track and a fill that grows from the left.
            // (A "Filled" Image does nothing without a sprite, so the fill's width is set instead.)
            skipTrack = MakeBar(tgo.transform, "SkipTrack", SkipBarWidth);
            skipFill = MakeBar(tgo.transform, "SkipFill", 0f);
        }

        const float SkipBarWidth = 260f;
        static readonly Color SkipGrey = new Color(0.80f, 0.82f, 0.84f, 1f);
        Image skipTrack;

        Image MakeBar(Transform parent, string name, float width)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            img.color = SkipGrey;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);   // centred under the hint
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(-SkipBarWidth * 0.5f, -6f);
            rt.sizeDelta = new Vector2(width, 5f);
            return img;
        }

        void BuildSubtitles()
        {
            if (config == null || !config.subtitles)
                return;
            var cgo = new GameObject("TutorialSubtitles");
            canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 60;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            var tgo = new GameObject("Subtitle", typeof(RectTransform));
            tgo.transform.SetParent(cgo.transform, false);
            subtitle = tgo.AddComponent<TextMeshProUGUI>();
            if (config.subtitleFont != null) subtitle.font = config.subtitleFont;
            subtitle.fontSize = config.subtitleSize * UnderPressure.Menu.GameSettings.SubtitleScale;   // main menu › Oynanış
            subtitle.color = config.subtitleColor;
            subtitle.alignment = TextAlignmentOptions.Bottom;
            subtitle.textWrappingMode = TextWrappingModes.Normal;
            subtitle.raycastTarget = false;
            subtitle.outlineWidth = 0.18f;
            subtitle.outlineColor = new Color32(0, 0, 0, 220);
            subtitle.alpha = 0f;
            var rt = subtitle.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 40f);
            rt.sizeDelta = new Vector2(1400f, 160f);
            BuildSkipHint();   // on the same canvas
        }
    }
}
