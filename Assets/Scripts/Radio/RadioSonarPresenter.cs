using System.Collections.Generic;
using System.Text;
using TMPro;
using UnderPressure.Radio.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Radio
{
    /// <summary>
    /// Everything the players see and hear of the radio and sonar module (MAIN_GDD › Radyo ve sonar): the three
    /// phosphor screens, the scrolling Morse strip, the knobs turning, the buttons and keys moving, the lock lamp, the
    /// sonar contact display and the sounds. Reads <see cref="RadioSonarStation"/> and its events; never changes rules.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RadioSonarStation))]
    public sealed class RadioSonarPresenter : MonoBehaviour
    {
        [Tooltip("Font for the screens (needs Ğ, Ü, İ, Ş). Falls back to the TMP default font.")]
        public TMP_FontAsset font;

        [Tooltip("Multiplies every screen text size (VT323 draws smaller than LiberationSans at the same size).")]
        public float fontSizeScale = 1.35f;

        RadioSonarStation station;
        RadioSonarConfig cfg;
        RadioAudio audioOut;
        RadioStationParts parts;
        bool ready;

        readonly Dictionary<int, StationControl> partControls = new Dictionary<int, StationControl>();
        Quaternion knobLeftRest, knobRightRest;
        float shownLeft, shownRight;

        Material lampMaterial;
        Color lampBase;
        float lampLevel;

        // Screens.
        Screen codeScreen, inputScreen, radioScreen;
        TextMeshProUGUI codeHeader, codeMain, codeSub, codeFooter;
        RawImage codeBar, codeBarBack;
        RawImage lockIcon;
        static Texture2D padlockTex;
        TextMeshProUGUI inputLabel, inputText;
        TextMeshProUGUI radioFreq, radioStatus, radioCenter;
        RectTransform strip;
        RawImage readLine;
        readonly List<RawImage> barPool = new List<RawImage>();
        readonly List<RawImage> glowPool = new List<RawImage>();
        readonly List<RawImage> speckPool = new List<RawImage>();
        readonly List<RawImage> tickPool = new List<RawImage>();
        float speckTimer;

        // Feel timers (unscaled seconds).
        float rejectedAt = -10f, acceptedAt = -10f, rotatedAt = -10f, signalAt = -10f;
        float lastTickSound;
        Transform contactSweep;
        bool contactShown = true;

        // Ship power: the screens shut off like old CRTs (collapse to a bright line, then nothing) and warm up again,
        // each after its own small delay. MAIN_GDD › Sigorta kutusu.
        bool shownPowered = true;
        float powerChangedAt = -100f;
        readonly float[] warmDelay = new float[3];
        readonly Dictionary<Screen, Vector3> baseScales = new Dictionary<Screen, Vector3>(3);

        static Texture2D whiteTex, scanTex, vignetteTex;
        Material inkMaterial;
        readonly StringBuilder sb = new StringBuilder(64);

        sealed class Screen
        {
            public RectTransform root;
            public RawImage background;
            public RawImage flash;
            public CanvasGroup group;
            public Vector2 size;
        }

        void Awake()
        {
            station = GetComponent<RadioSonarStation>();
            audioOut = GetComponent<RadioAudio>();
        }

        void Start()
        {
            cfg = station.config;
            if (cfg == null)
            {
                Debug.LogError("[Radio] Presenter: the station has no config.", this);
                return;
            }
            parts = RadioStationParts.Find();
            if (!parts.IsComplete)
            {
                Debug.LogError("[Radio] Station parts missing: " + parts.MissingReport(), this);
                return;
            }
            if (font == null)
                font = TMP_Settings.defaultFontAsset;

            RefreshWorldTextFonts();
            BuildControls();
            BuildScreens();
            knobLeftRest = parts.KnobLeft.localRotation;
            knobRightRest = parts.KnobRight.localRotation;
            shownLeft = station.DisplayKnob(0);
            shownRight = station.DisplayKnob(1);
            if (parts.LockLamp != null)
            {
                lampMaterial = parts.LockLamp.material; // per-renderer instance: the lens shares UP_green with others
                lampBase = lampMaterial.HasProperty("_BaseColor") ? lampMaterial.GetColor("_BaseColor") : Color.white;
                lampMaterial.EnableKeyword("_EMISSION");
            }
            if (parts.ContactDisplay != null)
                foreach (Transform t in parts.ContactDisplay.GetComponentsInChildren<Transform>(true))
                    if (t.name.IndexOf("Sweep", System.StringComparison.OrdinalIgnoreCase) >= 0) { contactSweep = t; break; }

            if (audioOut != null)
                audioOut.Init(cfg);

            station.PartPressed += OnPartPressed;
            station.KnobStepped += OnKnobStepped;
            station.CodeJudged += OnCodeJudged;
            station.SystemRotated += OnRotated;
            station.StateChanged += OnStateChanged;
            shownPowered = station.Powered; // a late joiner during an outage starts dark, without the shut-off
            ready = true;
        }

        void OnDestroy()
        {
            if (station == null)
                return;
            station.PartPressed -= OnPartPressed;
            station.KnobStepped -= OnKnobStepped;
            station.CodeJudged -= OnCodeJudged;
            station.SystemRotated -= OnRotated;
            station.StateChanged -= OnStateChanged;
        }

        /// <summary>
        /// The dial labels and the chalk chart are scene TextMeshPro objects with dynamic font assets. Their atlas
        /// texture can come back empty after a reload while the glyph table still lists the glyphs, which draws nothing.
        /// Re-render those fonts once and rebuild the texts.
        /// </summary>
        void RefreshWorldTextFonts()
        {
            var texts = FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include);
            var done = new HashSet<TMP_FontAsset>();
            foreach (TextMeshPro t in texts)
            {
                TMP_FontAsset fa = t.font;
                if (fa == null || fa.atlasPopulationMode != AtlasPopulationMode.Dynamic || fa.sourceFontFile == null || !done.Add(fa))
                    continue;
                fa.ClearFontAssetData(true);
            }
            foreach (TextMeshPro t in texts)
                if (t.font != null && done.Contains(t.font))
                {
                    t.havePropertiesChanged = true;
                    t.ForceMeshUpdate(true, true);
                }
        }

        // ------------------------------------------------------------ controls

        void BuildControls()
        {
            AddControl(parts.KnobLeft, StationControlKind.KnobLeft, Vector3.zero, -1);
            AddControl(parts.KnobRight, StationControlKind.KnobRight, Vector3.zero, -1);
            foreach (KeyValuePair<RadioDirection, Transform> kv in parts.Directions)
            {
                StationControl c = AddControl(kv.Value, StationControlKind.Direction, Vector3.up, (int)kv.Key);
                c.direction = kv.Key;
            }
            foreach (KeyValuePair<char, Transform> kv in parts.Keys)
            {
                StationControl c = AddControl(kv.Value, StationControlKind.Key, Vector3.back, RadioSonarStation.PartKeyBase + (kv.Key - 'A'));
                c.letter = kv.Key;
            }
            if (parts.KeyBackspace != null)
                AddControl(parts.KeyBackspace, StationControlKind.Backspace, Vector3.back, RadioSonarStation.PartBackspace);
            if (parts.KeyEnter != null)
                AddControl(parts.KeyEnter, StationControlKind.Enter, Vector3.back, RadioSonarStation.PartEnter);
        }

        StationControl AddControl(Transform t, StationControlKind kind, Vector3 axis, int partCode)
        {
            StationControl c = t.GetComponent<StationControl>();
            if (c == null)
                c = t.gameObject.AddComponent<StationControl>();
            c.kind = kind;
            c.pressAxis = axis;
            c.Init(station, cfg.pressDepth, cfg.latchedDepth);
            if (partCode >= 0)
                partControls[partCode] = c;
            return c;
        }

        // ------------------------------------------------------------ events

        void OnPartPressed(int part)
        {
            if (!ready)
                return;
            if (partControls.TryGetValue(part, out StationControl c))
            {
                c.Press();
                RadioAudio.Cue cue = part >= 1 && part <= 4 ? RadioAudio.Cue.DirButton
                    : part >= RadioSonarStation.PartKeyBase ? RadioAudio.Cue.Key : RadioAudio.Cue.Button;
                audioOut?.Play(cue, c.transform.position);
            }
        }

        void OnKnobStepped(int side)
        {
            if (!ready || audioOut == null)
                return;
            // Rate-limit so a fast spin is a ratchet, not a buzz.
            if (Time.unscaledTime - lastTickSound < 0.028f)
                return;
            lastTickSound = Time.unscaledTime;
            Transform k = side == 0 ? parts.KnobLeft : parts.KnobRight;
            audioOut.Play(RadioAudio.Cue.KnobTick, k.position, 0.8f);
        }

        void OnCodeJudged(bool ok)
        {
            if (!ready)
                return;
            if (ok)
            {
                acceptedAt = Time.unscaledTime;
                audioOut?.Play(RadioAudio.Cue.Accepted, parts.ScreenSonarCode.position);
            }
            else
            {
                rejectedAt = Time.unscaledTime;
                audioOut?.Play(RadioAudio.Cue.Rejected, parts.ScreenSonarInput.position);
            }
        }

        void OnRotated()
        {
            if (!ready)
                return;
            rotatedAt = Time.unscaledTime;
            audioOut?.Play(RadioAudio.Cue.Rotated, parts.ScreenSonarCode.position);
        }

        void OnStateChanged(RadioModuleState from, RadioModuleState to)
        {
            if (!ready)
                return;
            if (to == RadioModuleState.Signal && from == RadioModuleState.Locked)
            {
                signalAt = Time.unscaledTime;
                audioOut?.Play(RadioAudio.Cue.SignalLock, parts.ScreenRadio.position, 0.9f);
            }
        }

        // ------------------------------------------------------------ per frame

        void Update()
        {
            if (!ready)
                return;
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            RadioModuleState state = station.State;
            UpdatePower(now);

            UpdateKnobs(dt);
            UpdateLamp(dt, state, now);
            UpdateContactDisplay(state, dt);

            bool hasMorse = station.TryGetMorse(out MorseTimeline loop, out double unitNow);
            if (audioOut != null)
                audioOut.UpdateSignal(state, hasMorse ? loop : null, station.SignalStart, Mirror.NetworkTime.time, shownPowered);

            DrawCodeScreen(state, now);
            DrawInputScreen(state, now);
            DrawRadioScreen(state, now, dt, hasMorse ? loop : null, unitNow);
            Flicker(now);
            ApplyScreenPower(codeScreen, 0, now);
            ApplyScreenPower(inputScreen, 1, now);
            ApplyScreenPower(radioScreen, 2, now);
        }

        void UpdatePower(float now)
        {
            bool on = station.Powered;
            if (on == shownPowered)
                return;
            shownPowered = on;
            powerChangedAt = now;
            for (int i = 0; i < warmDelay.Length; i++)
                warmDelay[i] = on ? 0.18f + 0.22f * i + Random.Range(0f, 0.12f) : Random.Range(0f, 0.05f);
            if (audioOut != null && parts.ScreenRadio != null)
                audioOut.Play(on ? RadioAudio.Cue.PowerOn : RadioAudio.Cue.PowerOff, parts.ScreenRadio.position);
        }

        /// <summary>CRT power: off = collapse to a bright horizontal line, then shrink and fade; on = line opens, flickers, settles.</summary>
        void ApplyScreenPower(Screen s, int index, float now)
        {
            if (s == null || s.group == null)
                return;
            float a = now - powerChangedAt - warmDelay[index];
            float alpha = 1f, sx = 1f, sy = 1f, flash = 0f;
            if (!shownPowered)
            {
                if (a < 0f) { }
                else if (a < 0.08f) { float u = a / 0.08f; sy = Mathf.Lerp(1f, 0.02f, u * u); flash = 0.9f * u; }
                else if (a < 0.26f) { float u = (a - 0.08f) / 0.18f; sy = 0.02f; sx = Mathf.Lerp(1f, 0.02f, u); flash = 0.9f; alpha = 1f - u * u; }
                else alpha = 0f;
            }
            else if (powerChangedAt > -50f)
            {
                if (a < 0f) alpha = 0f;
                else if (a < 0.07f) { float u = a / 0.07f; sy = Mathf.Lerp(0.02f, 1f, 1f - (1f - u) * (1f - u)); flash = 0.8f - 0.4f * u; }
                else if (a < 0.45f)
                {
                    float u = (a - 0.07f) / 0.38f;
                    float flick = Mathf.PerlinNoise(now * 31f, index * 3.7f) > 0.35f ? 1f : 0.45f;
                    alpha = Mathf.Lerp(flick, 1f, u * u);
                    flash = 0.4f * (1f - u);
                }
            }
            s.group.alpha *= alpha;
            s.group.transform.localScale = Vector3.Scale(BaseScale(s), new Vector3(sx, sy, 1f));
            if (flash > 0.003f)
                SetFlash(s, cfg.highlight, flash);
            else if (a >= 0f && a < 1f)
                SetFlash(s, cfg.highlight, 0f);
        }

        Vector3 BaseScale(Screen s)
        {
            if (!baseScales.TryGetValue(s, out Vector3 v))
            {
                v = s.group.transform.localScale;
                baseScales[s] = v;
            }
            return v;
        }

        void UpdateKnobs(float dt)
        {
            float k = 1f - Mathf.Exp(-dt / Mathf.Max(0.005f, cfg.knobSmoothTime));
            shownLeft += (station.DisplayKnob(0) - shownLeft) * k;
            shownRight += (station.DisplayKnob(1) - shownRight) * k;
            parts.KnobLeft.localRotation = knobLeftRest *
                Quaternion.AngleAxis(cfg.leftDegreesPerStep * (shownLeft - cfg.leftRestValue), Vector3.up);
            parts.KnobRight.localRotation = knobRightRest *
                Quaternion.AngleAxis(cfg.rightDegreesPerStep * (shownRight - cfg.rightRestValue), Vector3.up);
        }

        void UpdateLamp(float dt, RadioModuleState state, float now)
        {
            if (lampMaterial == null)
                return;
            float target;
            if (!shownPowered)
                target = 0f;
            else if (state == RadioModuleState.Signal || state == RadioModuleState.Unlocked)
                target = 1f;
            else if (station.FrequencyTuned)
                target = 0.25f + 0.25f * Mathf.Sin(now * 6f); // carrier found, direction missing: a slow pulse
            else
                target = 0f;
            float k = 1f - Mathf.Exp(-dt * 18f);
            lampLevel += (target - lampLevel) * k;
            // A flash on lock-on: fast in, slow out.
            float pop = shownPowered ? Mathf.Exp(-(now - signalAt) * 6f) * 1.5f : 0f;
            float e = Mathf.Max(0f, lampLevel + pop);
            lampMaterial.SetColor("_EmissionColor", cfg.lampColor * (e * 3f));
            if (lampMaterial.HasProperty("_BaseColor"))
                lampMaterial.SetColor("_BaseColor", Color.Lerp(lampBase * 0.35f, lampBase, Mathf.Clamp01(e)));
        }

        void UpdateContactDisplay(RadioModuleState state, float dt)
        {
            if (parts.ContactDisplay == null)
                return;
            bool show = state == RadioModuleState.Unlocked && shownPowered;
            if (show != contactShown)
            {
                parts.ContactDisplay.gameObject.SetActive(show);
                contactShown = show;
            }
            if (show && contactSweep != null)
                contactSweep.Rotate(0f, -90f * dt, 0f, Space.Self); // the CRT layers lie in local X–Z; Y is the screen normal
        }

        // ------------------------------------------------------------ screens

        void DrawCodeScreen(RadioModuleState state, float now)
        {
            Vector2 cs = codeScreen.size;
            codeSub.rectTransform.anchoredPosition = new Vector2(6, cs.y * 0.24f);
            float sinceRot = now - rotatedAt;
            bool glitch = sinceRot < 0.9f;
            bool notice = sinceRot < cfg.rotationNoticeSeconds;
            RadioTarget target = station.Target;

            codeBar.enabled = codeBarBack.enabled = false;
            lockIcon.enabled = false;
            if (glitch)
            {
                codeHeader.text = Scramble(10);
                codeMain.text = Scramble(6);
                codeSub.text = Scramble(5);
                codeFooter.text = Scramble(8);
                codeScreen.root.anchoredPosition = new Vector2(Random.Range(-4f, 4f), Random.Range(-2f, 2f));
                SetFlash(codeScreen, cfg.phosphor, 0.35f * Random.value);
                return;
            }
            codeScreen.root.anchoredPosition = Vector2.zero;

            if (notice)
            {
                codeHeader.text = "ABD SONAR";
                codeMain.text = "<size=60%>SİSTEM\nDEĞİŞTİ</size>";
                codeSub.text = "YENİ HEDEF";
                codeFooter.text = Blink(now, 2.5f) ? "■ ŞİFRELİ" : "";
                SetFlash(codeScreen, cfg.phosphor, 0.06f);
                return;
            }

            float acceptedFlash = Mathf.Exp(-(now - acceptedAt) * 3f);
            SetFlash(codeScreen, cfg.phosphor, 0.25f * acceptedFlash);

            if (state == RadioModuleState.Unlocked)
            {
                // Open padlock instead of a countdown (user decision): the change comes by itself.
                float since = now - acceptedAt;
                float pop = since < 0.6f ? 1f + 0.35f * Mathf.Exp(-since * 9f) * Mathf.Cos(since * 18f) : 1f;
                lockIcon.enabled = true;
                lockIcon.rectTransform.localScale = Vector3.one * pop;
                Color lc = cfg.phosphor;
                lc.a = 0.85f + 0.15f * Mathf.Sin(now * 2.2f);
                lockIcon.color = Color.Lerp(lc, cfg.highlight, 0.8f * Mathf.Exp(-since * 4f));
                codeHeader.text = "U.S. NAVY";
                codeMain.text = "";
                codeSub.text = "<size=48%>SILENT SONAR SYSTEM</size>";
                codeSub.rectTransform.anchoredPosition = new Vector2(6, cs.y * 0.24f);
                codeFooter.text = "» TEMASLAR İZLENİYOR";
                return;
            }

            codeHeader.text = "HEDEF FREKANS";
            codeMain.text = target.FormatFrequency();
            codeSub.text = RadioDirectionText.Word(target.Direction);
            codeFooter.text = Blink(now, 1.2f) ? "■ ŞİFRELİ" : "□ ŞİFRELİ";
        }

        void DrawInputScreen(RadioModuleState state, float now)
        {
            float sinceReject = now - rejectedAt;
            float sinceAccept = now - acceptedAt;
            float rejectEnv = Mathf.Exp(-sinceReject * 4f);
            float shake = sinceReject < 0.5f ? Mathf.Sin(sinceReject * 60f) * 6f * rejectEnv : 0f;
            inputScreen.root.anchoredPosition = new Vector2(shake, 0f);

            if (sinceReject < 1.3f)
            {
                SetFlash(inputScreen, cfg.errorTint, 0.45f * rejectEnv);
                inputLabel.text = "ŞİFRE";
                inputText.color = Color.Lerp(cfg.phosphor, cfg.errorTint, rejectEnv);
                inputText.text = "HATALI";
                return;
            }
            inputText.color = cfg.phosphor;

            if (state == RadioModuleState.Unlocked)
            {
                SetFlash(inputScreen, cfg.phosphor, 0.3f * Mathf.Exp(-sinceAccept * 3f));
                inputLabel.text = "";
                inputText.text = sinceAccept < 2.5f ? "<size=70%>ERİŞİM ONAYLANDI</size>" : "<size=70%>ERİŞİM AÇIK</size>";
                return;
            }

            SetFlash(inputScreen, cfg.phosphor, 0f);
            inputLabel.text = "ŞİFRE";
            sb.Clear();

            sb.Append("A>");
            sb.Append(station.Typed);
            if (Blink(now, 1.6f))
                sb.Append('_');
            else
                sb.Append(' '); // keeps the width under <mspace> so the text does not jump

            inputText.text = sb.ToString();
        }

        void DrawRadioScreen(RadioModuleState state, float now, float dt, MorseTimeline loop, double unitNow)
        {
            int l = station.DisplayKnob(0), r = station.DisplayKnob(1);
            RadioDirection dir = station.Pressed;
            radioFreq.text = RadioTarget.FormatFrequency(l, r) + "  <size=60%>MHz</size>";

            int bars = 0, glows = 0, ticks = 0, specks = 0;
            float w = strip.rect.width, h = strip.rect.height;
            float pxPerUnit = w / cfg.stripVisibleUnits;
            float readX = w * cfg.readLine;
            readLine.enabled = state == RadioModuleState.Signal;

            if (state == RadioModuleState.Signal && loop != null)
            {
                radioStatus.text = "YÖN " + RadioDirectionText.Letter(dir) + "   <color=#" + ColorUtility.ToHtmlStringRGB(cfg.phosphor) + ">● SİNYAL</color>";
                radioCenter.text = "";
                // Marks from loop k sit at k*L + start. Draw only those in view; nothing before the signal began.
                double viewStart = unitNow - readX / pxPerUnit;
                double viewEnd = unitNow + (w - readX) / pxPerUnit;
                int L = loop.LoopUnits;
                int kFirst = Mathf.Max(0, (int)System.Math.Floor(viewStart / L));
                int kLast = Mathf.Max(0, (int)System.Math.Floor(viewEnd / L));
                for (int k = kFirst; k <= kLast; k++)
                {
                    double baseUnit = (double)k * L;
                    IReadOnlyList<MorseMark> marks = loop.Marks;
                    for (int i = 0; i < marks.Count; i++)
                    {
                        MorseMark m = marks[i];
                        double s = baseUnit + m.StartUnit, e = baseUnit + m.EndUnit;
                        if (e < viewStart || s > viewEnd)
                            continue;
                        float x0 = readX + (float)((s - unitNow) * pxPerUnit);
                        float x1 = readX + (float)((e - unitNow) * pxPerUnit);
                        bool sounding = unitNow >= s && unitNow < e;
                        float barH = h * 0.2f;
                        // Upcoming marks fade in at the right edge; past ones fade toward the left edge.
                        float fadeRight = Mathf.Clamp01((w - x0) / (w * 0.12f));
                        float fadeLeft = Mathf.Clamp01(x1 / (w * 0.25f));
                        Color c = x1 < readX ? Color.Lerp(cfg.phosphorDim, cfg.phosphor, 0.35f) : cfg.phosphor;
                        if (sounding)
                            c = cfg.highlight;
                        c.a = sounding ? 1f : fadeRight * fadeLeft * (x1 < readX ? 0.7f : 0.95f);
                        PlaceRect(Pool(barPool, ref bars, strip), x0, h * 0.5f - barH * 0.5f, x1 - x0, barH, c);
                        if (sounding)
                        {
                            Color g = cfg.phosphor;
                            g.a = 0.28f;
                            float gh = h * 0.55f;
                            PlaceRect(Pool(glowPool, ref glows, strip), x0 - 3f, h * 0.5f - gh * 0.5f, x1 - x0 + 6f, gh, g);
                        }
                    }
                    // Word end: a dim divider in the middle of the word gap.
                    if (loop.Marks.Count > 0)
                    {
                        double endU = baseUnit + loop.Marks[loop.Marks.Count - 1].EndUnit;
                        double divU = (endU + baseUnit + L) * 0.5;
                        if (divU >= viewStart && divU <= viewEnd)
                        {
                            float x = readX + (float)((divU - unitNow) * pxPerUnit);
                            Color dc = cfg.phosphorDim;
                            dc.a = 0.8f * Mathf.Clamp01((w - x) / (w * 0.12f)) * Mathf.Clamp01(x / (w * 0.25f));
                            PlaceRect(Pool(tickPool, ref ticks, strip), x - 1f, h * 0.15f, 2f, h * 0.7f, dc);
                        }
                    }
                }
            }
            else
            {
                bool tuned = station.FrequencyTuned;
                if (state == RadioModuleState.Unlocked)
                {
                    radioStatus.text = "YÖN " + RadioDirectionText.Letter(dir) + "   BAĞLI";
                    radioCenter.text = "BAĞLANTI KURULDU";
                    radioCenter.color = cfg.phosphor;
                }
                else
                {
                    radioStatus.text = "YÖN " + RadioDirectionText.Letter(dir) + "   ○ SİNYAL YOK";
                    radioCenter.text = tuned ? (Blink(now, 2f) ? "TAŞIYICI  ·  YÖN SEÇ" : "") : "SİNYAL YOK";
                    radioCenter.color = tuned ? cfg.phosphor : cfg.phosphorDim;
                }

                // Static snow while there is nothing to hear.
                if (state != RadioModuleState.Unlocked)
                {
                    speckTimer -= dt;
                    int count = tuned ? 14 : 34;
                    for (int i = 0; i < count; i++)
                    {
                        RawImage sp = Pool(speckPool, ref specks, strip);
                        if (speckTimer <= 0f || !sp.enabled)
                        {
                            Color c = cfg.phosphorDim;
                            c.a = Random.Range(0.25f, 0.85f);
                            float sw = Random.Range(2f, 9f);
                            PlaceRect(sp, Random.Range(0f, w - sw), Random.Range(0f, h - 3f), sw, Random.Range(1.5f, 3f), c);
                        }
                    }
                    if (speckTimer <= 0f)
                        speckTimer = 0.055f;
                }
            }

            HideRest(barPool, bars);
            HideRest(glowPool, glows);
            HideRest(tickPool, ticks);
            HideRest(speckPool, specks);

            // A brief bright wash across the strip when the signal locks.
            SetFlash(radioScreen, cfg.phosphor, 0.25f * Mathf.Exp(-(now - signalAt) * 5f));
        }

        void Flicker(float now)
        {
            float f = 0.985f + 0.015f * Mathf.PerlinNoise(now * 7f, 0.3f);
            codeScreen.group.alpha = f;
            inputScreen.group.alpha = f;
            radioScreen.group.alpha = 0.99f + 0.01f * Mathf.PerlinNoise(now * 9f, 4.1f);
        }

        static bool Blink(float now, float hz) => Mathf.Repeat(now * hz, 1f) < 0.6f;

        static string Scramble(int n)
        {
            const string chars = "ABCDEFGHKLMNOPRSTUVYZ0123456789#%*+<>/";
            var s = new StringBuilder(n);
            for (int i = 0; i < n; i++)
                s.Append(chars[Random.Range(0, chars.Length)]);
            return s.ToString();
        }

        static void SetFlash(Screen s, Color c, float a)
        {
            c.a = Mathf.Clamp01(a);
            s.flash.color = c;
            s.flash.enabled = a > 0.003f;
        }

        RawImage Pool(List<RawImage> pool, ref int used, RectTransform parent)
        {
            if (used >= pool.Count)
            {
                var go = new GameObject("Bar", typeof(RectTransform));
                go.transform.SetParent(parent, false);
                var img = go.AddComponent<RawImage>();
                img.texture = whiteTex;
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = Vector2.zero;
                rt.pivot = Vector2.zero;
                pool.Add(img);
            }
            RawImage r = pool[used++];
            r.enabled = true;
            return r;
        }

        static void HideRest(List<RawImage> pool, int used)
        {
            for (int i = used; i < pool.Count; i++)
                if (pool[i].enabled)
                    pool[i].enabled = false;
        }

        static void PlaceRect(RawImage img, float x, float y, float w, float h, Color c)
        {
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(Mathf.Max(0.5f, w), Mathf.Max(0.5f, h));
            img.color = c;
        }

        // ------------------------------------------------------------ screen construction

        void BuildScreens()
        {
            EnsureTextures();
            codeScreen = BuildScreen(parts.ScreenSonarCode, "UI_Sonar_Code");
            inputScreen = BuildScreen(parts.ScreenSonarInput, "UI_Sonar_Input");
            radioScreen = BuildScreen(parts.ScreenRadio, "UI_Radio_Display");

            Vector2 cs = codeScreen.size;
            codeHeader = Text(codeScreen, "Header", new Rect(10, cs.y - 40, cs.x - 20, 30), 17, TextAlignmentOptions.Top, cfg.phosphorDim);
            codeMain = Text(codeScreen, "Main", new Rect(6, cs.y * 0.42f, cs.x - 12, cs.y * 0.4f), 52, TextAlignmentOptions.Center, cfg.phosphor);
            codeSub = Text(codeScreen, "Sub", new Rect(6, cs.y * 0.24f, cs.x - 12, 44), 32, TextAlignmentOptions.Center, cfg.phosphor);
            codeFooter = Text(codeScreen, "Footer", new Rect(10, 10, cs.x - 20, 26), 16, TextAlignmentOptions.Bottom, cfg.phosphorDim);
            Divider(codeScreen, cs.y - 50, cs.x);
            Divider(codeScreen, 38, cs.x);
            codeBarBack = Rect(codeScreen.root, "BarBack", new Rect(14, 42, cs.x - 28, 8), cfg.phosphorDim * new Color(1, 1, 1, 0.5f));
            codeBar = Rect(codeScreen.root, "Bar", new Rect(14, 42, cs.x - 28, 8), cfg.phosphor);
            float iconH = cs.y * 0.34f, iconW = iconH * PadlockCols / PadlockRows; // keep the pixels square
            lockIcon = Rect(codeScreen.root, "OpenPadlock", new Rect((cs.x - iconW) * 0.5f, cs.y * 0.38f, iconW, iconH), cfg.phosphor);
            lockIcon.texture = padlockTex;
            lockIcon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            // Icon above the caption; together centred between the two dashed dividers (y 38 … h−50).
            lockIcon.rectTransform.anchoredPosition = new Vector2(cs.x * 0.5f, cs.y * 0.585f);
            lockIcon.enabled = false;

            Vector2 isz = inputScreen.size;
            inputLabel = Text(inputScreen, "Label", new Rect(10, isz.y - 24, 80, 18), 13, TextAlignmentOptions.TopLeft, cfg.phosphorDim);
            inputText = Text(inputScreen, "Typed", new Rect(12, 4, isz.x - 24, isz.y - 20), 34, TextAlignmentOptions.Left, cfg.phosphor);

            Vector2 rs = radioScreen.size;
            radioFreq = Text(radioScreen, "Freq", new Rect(16, rs.y - 52, rs.x * 0.55f, 46), 38, TextAlignmentOptions.Left, cfg.phosphor);
            radioStatus = Text(radioScreen, "Status", new Rect(rs.x * 0.5f, rs.y - 46, rs.x * 0.5f - 16, 36), 20, TextAlignmentOptions.Right, cfg.phosphorDim);
            Divider(radioScreen, rs.y * 0.5f + 12, rs.x);
            var stripBack = Rect(radioScreen.root, "StripBack", new Rect(14, 12, rs.x - 28, rs.y * 0.5f), new Color(0f, 0f, 0f, 0.05f));
            strip = stripBack.rectTransform;
            stripBack.gameObject.AddComponent<RectMask2D>();
            radioCenter = Text(radioScreen, "Center", new Rect(14, 12, rs.x - 28, rs.y * 0.5f), 22, TextAlignmentOptions.Center, cfg.phosphorDim);
            float rx = (rs.x - 28) * cfg.readLine;
            readLine = Rect(strip, "ReadLine", new Rect(rx - 1f, 0, 2f, rs.y * 0.5f), cfg.phosphor * new Color(1, 1, 1, 0.55f));
            readLine.transform.SetAsLastSibling();
        }

        Screen BuildScreen(Transform quad, string name)
        {
            var mf = quad.GetComponent<MeshFilter>();
            Bounds b = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, new Vector3(0.2f, 0f, 0.1f));
            // SYSTEM_MAP: the player's right is local −X, up is local +Z, the surface normal is local −Y.
            Vector3 right = quad.TransformDirection(Vector3.left);
            Vector3 up = quad.TransformDirection(Vector3.forward);
            Vector3 normal = quad.TransformDirection(Vector3.down);
            float widthM = quad.TransformVector(new Vector3(b.size.x, 0f, 0f)).magnitude;
            float heightM = quad.TransformVector(new Vector3(0f, 0f, b.size.z)).magnitude;
            const float pxPerM = 1000f;

            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(widthM * pxPerM, heightM * pxPerM);
            rt.position = quad.TransformPoint(b.center) + normal * 0.0012f;
            rt.rotation = Quaternion.LookRotation(-normal, up);
            Vector3 parentScale = transform.lossyScale;
            rt.localScale = new Vector3(1f / (pxPerM * parentScale.x), 1f / (pxPerM * parentScale.y), 1f / (pxPerM * parentScale.z));
            _ = right;

            var s = new Screen { size = rt.sizeDelta };
            s.group = go.AddComponent<CanvasGroup>();
            s.group.interactable = false;
            s.group.blocksRaycasts = false;

            // Content root (moves for shakes and glitches).
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(go.transform, false);
            s.root = (RectTransform)content.transform;
            Stretch(s.root);

            s.background = Rect(s.root, "Background", new Rect(-4, -4, s.size.x + 8, s.size.y + 8), cfg.screenBackground);
            var scan = Rect(go.transform as RectTransform, "Scanlines", new Rect(0, 0, s.size.x, s.size.y), new Color(0, 0, 0, 0.10f));
            scan.texture = scanTex;
            scan.uvRect = new Rect(0, 0, 1, s.size.y / 3f);
            var vig = Rect(go.transform as RectTransform, "Vignette", new Rect(0, 0, s.size.x, s.size.y), new Color(0.05f, 0.08f, 0.07f, 0.65f));
            vig.texture = vignetteTex;
            s.flash = Rect(go.transform as RectTransform, "Flash", new Rect(0, 0, s.size.x, s.size.y), new Color(0, 0, 0, 0));
            s.flash.enabled = false;
            return s;
        }

        void Divider(Screen s, float y, float width)
        {
            // A row of short dashes that fits the screen, like an old terminal's ruler line.
            TextMeshProUGUI d = Text(s, "Divider", new Rect(8, y - 9, width - 16, 18), 14, TextAlignmentOptions.Center, cfg.phosphorDim);
            d.characterSpacing = 0f;
            int n = Mathf.Max(4, Mathf.FloorToInt((width - 16f) / (14f * fontSizeScale * 0.5f)));
            d.text = new string('-', n);
        }

        TextMeshProUGUI Text(Screen s, string name, Rect r, float size, TextAlignmentOptions align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(s.root, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
                t.font = font;
            if (inkMaterial == null && t.font != null && cfg.textBleed > 0f)
            {
                inkMaterial = new Material(t.font.material) { name = "Screen Ink (bleed)" };
                inkMaterial.EnableKeyword("UNDERLAY_ON");
                Color u = cfg.phosphor;
                u.a = 0.45f;
                inkMaterial.SetColor("_UnderlayColor", u);
                inkMaterial.SetFloat("_UnderlayDilate", 0.25f * cfg.textBleed);
                inkMaterial.SetFloat("_UnderlaySoftness", cfg.textBleed);
            }
            if (inkMaterial != null)
                t.fontSharedMaterial = inkMaterial;
            t.fontSize = size * fontSizeScale;
            t.alignment = align;
            t.color = color;
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            t.characterSpacing = 2f;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = r.position;
            rt.sizeDelta = r.size;
            return t;
        }

        static RawImage Rect(RectTransform parent, string name, Rect r, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<RawImage>();
            img.texture = whiteTex;
            img.color = c;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = r.position;
            rt.sizeDelta = r.size;
            return img;
        }

        // Open padlock as a pixel bitmap (user: "pikselize"): thin round shackle lifted with the left leg out,
        // rounded body, round keyhole with a slot. Drawn as LCD dots (each pixel 3×3 with a 1-texel gap).
        static readonly string[] PadlockPixels =
        {
            "......########......",
            ".....##########.....",
            "....###......###....",
            "....##........##....",
            "....##........##....",
            "....##........##....",
            "....##........##....",
            "..............##....",
            "..............##....",
            "..............##....",
            "..################..",
            ".##################.",
            ".##################.",
            ".########..########.",
            ".#######....#######.",
            ".#######....#######.",
            ".########..########.",
            ".########..########.",
            ".########..########.",
            ".##################.",
            ".##################.",
            ".##################.",
            "..################..",
        };

        public const int PadlockCols = 20, PadlockRows = 23;

        /// <summary>The open padlock bitmap as a point-filtered LCD-dot texture, white on transparent.</summary>
        static Texture2D MakeOpenPadlock()
        {
            const int cell = 4; // 3 lit texels + 1 gap
            int rows = PadlockPixels.Length, cols = PadlockPixels[0].Length;
            var t = new Texture2D(cols * cell, rows * cell, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point,
            };
            var clear = new Color(1f, 1f, 1f, 0f);
            for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
            {
                bool on = PadlockPixels[row][col] == '#';
                for (int dy = 0; dy < cell; dy++)
                for (int dx = 0; dx < cell; dx++)
                {
                    bool gap = dx == cell - 1 || dy == 0;
                    t.SetPixel(col * cell + dx, (rows - 1 - row) * cell + dy, on && !gap ? Color.white : clear);
                }
            }
            t.Apply();
            return t;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.pivot = Vector2.zero;
        }

        static void EnsureTextures()
        {
            if (whiteTex == null)
                whiteTex = Texture2D.whiteTexture;
            if (scanTex == null)
            {
                scanTex = new Texture2D(1, 3, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
                scanTex.SetPixel(0, 0, new Color(1, 1, 1, 0f));
                scanTex.SetPixel(0, 1, new Color(1, 1, 1, 0.15f));
                scanTex.SetPixel(0, 2, new Color(1, 1, 1, 1f));
                scanTex.Apply();
            }
            if (padlockTex == null)
                padlockTex = MakeOpenPadlock();
            if (vignetteTex == null)
            {
                const int n = 64;
                vignetteTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Pow(Mathf.Pow(Mathf.Abs(u), 4f) + Mathf.Pow(Mathf.Abs(v), 4f), 0.25f);
                    vignetteTex.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(0.55f, 1.05f, d)));
                }
                vignetteTex.Apply();
            }
        }
    }
}
