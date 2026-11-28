using TMPro;
using UnderPressure.Power;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// What every player sees and hears of the tutorial (MAIN_GDD › Başlangıç eğitimi): the cabin lights go down (the
    /// power-cut look of <see cref="ShipPower"/>, dark but not black) while it runs, a warm spotlight from the ceiling
    /// falls on the radio during the opening and then on the puzzle being taught, the radio speaks each line (with a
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
        Light spot;
        Transform spotTarget;
        Vector3 spotAim, spotLamp;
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
            var go = new GameObject("Tutorial_Spotlight");
            go.transform.SetParent(transform, false);
            spot = go.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.shadows = LightShadows.Soft;
            spot.intensity = 0f;
            spot.enabled = false;
            if (config != null)
            {
                spot.color = config.spotColor;
                spot.spotAngle = config.spotAngle;
                spot.innerSpotAngle = config.spotAngle * 0.55f;
                spot.range = config.spotRange;
            }
            BuildSubtitles();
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

            // Dark cabin: the power-cut look, re-applied if the fuse lesson's repair lights it up.
            if (on && shipPower != null && shipPower.IsPowered)
            {
                if (!darkened) shipPower.PlayCut();
                else shipPower.SetImmediate(false);
                darkened = true;
            }

            // Spotlight: on the radio during the opening, then on the puzzle being taught.
            if (on && director.step != shownStep)
            {
                shownStep = director.step;
                PickTarget();
            }
            float want = on && spotTarget != null ? 1f : 0f;
            spotLevel = Mathf.MoveTowards(spotLevel, want, Time.deltaTime * (want > spotLevel ? 1.2f : 2f));
            spot.enabled = spotLevel > 0.001f;
            spot.intensity = config.spotIntensity * Mathf.SmoothStep(0f, 1f, spotLevel);
            if (spotTarget != null)
            {
                Vector3 aim = spotTarget.position + spotAim;
                Vector3 from = aim + spotLamp;
                spot.transform.SetPositionAndRotation(from, Quaternion.LookRotation(aim - from));
            }

            // Subtitle fade.
            float subWant = Time.time < subtitleUntil ? 1f : 0f;
            subtitleAlpha = Mathf.MoveTowards(subtitleAlpha, subWant, Time.deltaTime * 5f);
            if (subtitle != null) subtitle.alpha = subtitleAlpha;
        }

        void PickTarget()
        {
            spotTarget = null;
            spotAim = Vector3.zero;
            spotLamp = config.radioLampOffset;
            TutorialConfig.Step s = director.CurrentStep;
            if (director.step < 0)
            {
                if (radio != null) spotTarget = radio.transform;
                return;
            }
            if (s == null)
                return;   // the ending: no spotlight
            GameObject t = GameObject.Find(s.target);
            if (t != null)
            {
                spotTarget = t.transform;
                spotAim = s.aimOffset;
                spotLamp = s.lampOffset;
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
