using TMPro;
using UnderPressure.Power;
using UnderPressure.Wire;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// What every player sees and hears of the tutorial (MAIN_GDD › Başlangıç eğitimi): the cabin lights go down (the
    /// power-cut look of <see cref="ShipPower"/>, dark but not black) while it runs, a warm spotlight from the ceiling
    /// falls on the puzzle being taught (none during the opening), the radio speaks each line (with a
    /// Turkish subtitle at the bottom of the screen), and at the end the radio cuts out and the lights come back.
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
        readonly System.Collections.Generic.List<(Transform t, Vector3 aim, Vector3 lamp)> targets =
            new System.Collections.Generic.List<(Transform, Vector3, Vector3)>();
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
                subtitle.text = l.subtitle;
                subtitleUntil = Time.time + 0.12f + (l.clip != null ? l.clip.length : 3f) + 0.3f;
            }
        }

        void OnEnded()
        {
            ended = true;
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
                spotLevel = 0f;
            }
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
            }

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
                    if (t != null) targets.Add((t.transform, sp.aimOffset, sp.lampOffset));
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
            subtitle.fontSize = config.subtitleSize;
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
        }
    }
}
