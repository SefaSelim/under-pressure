using System;
using System.Collections.Generic;
using UnderPressure.Intro.Logic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The victory finale "Güvenli sular" (MAIN_GDD › Zafer finali), played on every peer the moment the submarine breaks
    /// the surface in safe Soviet waters (<c>SubmarineDrive.surfaced</c>): 0 the water line (sail awash, the water runs
    /// off), 1 the strap on the American sonar, 2 the two comrades while the opening's handler speaks on the radio,
    /// 3 the boat on an empty sea, 4 the black PROJECT SILENT card, which then stays on screen (user decision
    /// 2026-11-29: a main menu will come later). The run is over: the server stops the oxygen, the torpedoes and the
    /// forced events, and this peer's input, HUD, game sound and player bodies are put away. Local presentation only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OutroDirector : MonoBehaviour
    {
        enum ShotId { Waterline, Strap, Comrades, OpenSea, Card }

        public OutroConfig config;
        [Tooltip("Optional: the PS1 pack's strap creak for the webbing (shot 2).")]
        public AudioClip strapCreak;

        /// <summary>True from the first frame of the finale on this peer.</summary>
        public static bool Playing { get; private set; }
        static OutroDirector instance;

        IntroTimeline timeline;
        bool running, finished;
        float cardTime;
        float skipHeld;
        Camera cam, mainCam;
        OutroScreens screens;
        OutroAudio audioFx;
        OutroStage stage;
        AudioSource voice;
        Volume dofVolume;
        DepthOfField dof;
        UnderPressure.SubmarineSystems.SubmarineDrive drive;
        float nextFind;

        readonly List<GameObject> agents = new List<GameObject>();
        OutroLookAt sonarLook, helmLook;
        readonly EndingRun run = new EndingRun();

        // Voice
        bool[] voicePlayed = new bool[0];
        int voiceLine = -1;
        float voiceStart, voiceEnds;
        bool squelchOpened, squelchClosed;
        const float SubtitleFade = 0.2f, SubtitleHold = 0.25f;

        // One-shot cues per shot
        bool cueWash, cueDrip, cueBuckle, cueCreak, cueBreath, cueTail, cueSilent;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Playing = false;
            instance = null;
        }

        void Awake() => instance = this;

        void OnDestroy()
        {
            if (running || finished)
                Restore();
            if (instance == this)
                instance = null;
            Playing = false;
        }

        /// <summary>Plays the finale now (Editor checks and tuning); normally it starts by itself at surfacing.</summary>
        public static void PlayNow()
        {
            if (instance != null && !instance.running && !instance.finished)
                instance.Begin();
        }

        void Update()
        {
            if (!running)
            {
                if (finished || config == null || !config.playOutro)
                    return;
                if (drive == null && Time.unscaledTime >= nextFind)
                {
                    nextFind = Time.unscaledTime + 0.5f;
                    drive = FindAnyObjectByType<UnderPressure.SubmarineSystems.SubmarineDrive>();
                }
                // A boat already lost (the defeat ending runs) does not get the victory too.
                if (drive != null && drive.surfaced && !EndingRun.Any && !DefeatDirector.Pending)
                    Begin();
                return;
            }
            Tick();
        }

        // ------------------------------------------------------------------ start

        void Begin()
        {
            running = true;
            Playing = true;
            timeline = new IntroTimeline(new[]
            {
                config.waterlineSeconds, config.strapSeconds, config.comradesSeconds, config.openSeaSeconds, config.cardSeconds,
            }, config.skipFade);
            timeline.Ended += OnTimelineEnded;

            run.Begin(0f);   // the breach's hard cut: the game's own sounds stop at once
            mainCam = run.MainCamera;

            var camGo = new GameObject("OutroCamera");
            camGo.transform.SetParent(transform, false);
            cam = camGo.AddComponent<Camera>();
            float topDepth = 0f;
            foreach (Camera c in Camera.allCameras) topDepth = Mathf.Max(topDepth, c.depth);
            cam.depth = topDepth + 50f;
            cam.nearClipPlane = 0.03f;
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.renderShadows = true;

            var setGo = new GameObject("OutroStage");
            setGo.transform.SetParent(transform, false);
            stage = setGo.AddComponent<OutroStage>();
            stage.Build(config);

            var screensGo = new GameObject("OutroScreens");
            screensGo.transform.SetParent(transform, false);
            screens = screensGo.AddComponent<OutroScreens>();
            screens.Build(config);

            audioFx = gameObject.AddComponent<OutroAudio>();
            audioFx.Init(config.volume, strapCreak);
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 0f;
            voice.volume = config.voiceVolume;
            UnderPressure.Settings.AudioLevels.Route(voice, UnderPressure.Settings.AudioChannel.Voice);
            voicePlayed = new bool[config.voiceLines != null ? config.voiceLines.Length : 0];

            BuildDepthOfField();

            StartShot(ShotId.Waterline);
            if (Application.isEditor && config.editorStartShot > 0 && config.editorStartShot < timeline.ShotCount)
            {
                int s = timeline.Advance(timeline.ShotStart(config.editorStartShot) + 0.001f);
                if (s >= 0) StartShot((ShotId)s);
                for (int i = 0; i < voicePlayed.Length; i++)
                    voicePlayed[i] = config.voiceLines[i] != null && config.voiceLines[i].shot < config.editorStartShot;
            }
            Debug.Log("[Outro] the boat is in safe waters: finale playing");
        }

        void BuildDepthOfField()
        {
            var go = new GameObject("OutroFocus");
            go.transform.SetParent(transform, false);
            dofVolume = go.AddComponent<Volume>();
            dofVolume.isGlobal = true;
            dofVolume.priority = 100f;
            dofVolume.weight = 0f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            dof = profile.Add<DepthOfField>(true);
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focalLength.Override(75f);
            dof.aperture.Override(5.6f);
            dof.focusDistance.Override(0.6f);
            dofVolume.sharedProfile = profile;
        }

        // ------------------------------------------------------------------ per frame

        void Tick()
        {
            var kb = Keyboard.current;
            bool onCard = timeline.Finished || timeline.Shot == (int)ShotId.Card;
            if (!onCard)
            {
                bool tab = kb != null && kb.tabKey.isPressed && !timeline.Skipping;
                float dtHold = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                skipHeld = tab ? skipHeld + dtHold : Mathf.MoveTowards(skipHeld, 0f, dtHold * 3f);
                float need = Mathf.Max(0.1f, config.skipHoldSeconds);
                screens.SetSkipProgress(skipHeld / need);
                screens.SetSkipHint(Mathf.Max(Mathf.InverseLerp(1f, 2f, timeline.Time), skipHeld > 0f ? 1f : 0f) * (1f - timeline.SkipProgress));
                bool instant = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame
                                              || kb.numpadEnterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame);
                if ((instant || skipHeld >= need) && !timeline.Skipping)
                {
                    Debug.Log($"[Outro] skipped to the card at {timeline.Time:F1} s");
                    timeline.Skip();
                }
            }
            else
                screens.SetSkipHint(0f);

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            run.Tick(dt);
            if (finished)
            {
                // The card stays a few seconds (user decision 2026-11-29: until a main menu exists — it does now), then
                // both players go back to the main menu.
                cardTime += dt;
                screens.SetCard(1f, cardTime);
                UnderPressure.Menu.GameFlow.EndingCard(cardTime, UnderPressure.Menu.ReturnReason.Victory);
                return;
            }
            int started = timeline.Advance(dt);
            if (finished)
                return;
            if (started >= 0)
                StartShot((ShotId)started);
            UpdateShot((ShotId)timeline.Shot, timeline.ShotTime, timeline.ShotLength(timeline.Shot));
            UpdateVoice();
            if (timeline.Skipping)
            {
                screens.SetFade(timeline.SkipProgress);
                audioFx.SetMaster(1f - timeline.SkipProgress);
                if (voice != null) voice.volume = config.voiceVolume * (1f - timeline.SkipProgress);
            }
        }

        void OnTimelineEnded()
        {
            finished = true;
            if (timeline.Skipping || timeline.Shot != (int)ShotId.Card)
                cardTime = 0f;
            else
                cardTime = timeline.ShotTime;
            audioFx.Silence();
            if (voice != null) voice.Stop();
            screens.SetSubtitle("", 0f);
            screens.SetFade(0f);
            UseLens(false);
            screens.SetLetterbox(0f);
            screens.SetCard(1f, cardTime);
            // Same clean-up as the card shot (a skip lands here straight from any shot): nothing renders under the card.
            dofVolume.weight = 0f;
            stage.ShowStrap(false);
            SetAgents(false);
            stage.EnterCabin(cam, mainCam);
            stage.StopRunoff();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0;
            Debug.Log("[Outro] finale over: the PROJECT SILENT card stays on screen");
        }

        // ------------------------------------------------------------------ shots

        void StartShot(ShotId s)
        {
            dofVolume.weight = s == ShotId.Strap ? 1f : 0f;
            screens.SetLetterbox(s == ShotId.Card ? 0f : 1f);
            stage.ShowStrap(s == ShotId.Strap || s == ShotId.Comrades);
            SetAgents(s == ShotId.Comrades);
            switch (s)
            {
                case ShotId.Waterline:
                    UseLens(true);
                    stage.EnterSurface(cam);
                    cam.fieldOfView = 27f;   // 50 mm
                    audioFx.SetBeds(0.55f, 0.75f, 0f, true);
                    audioFx.Breach();
                    audioFx.PourOff();
                    stage.Breach(1f);
                    cueWash = cueDrip = false;
                    break;
                case ShotId.Strap:
                    UseLens(false);
                    stage.EnterCabin(cam, mainCam);
                    stage.StopRunoff();
                    // Whatever the cabin was going through, the lamps are lit for the last scenes.
                    var power = FindAnyObjectByType<UnderPressure.Power.ShipPower>();
                    if (power != null) power.SetImmediate(true);
                    cam.fieldOfView = 18.2f;   // 75 mm
                    audioFx.SetBeds(0f, 0.08f, 0.35f, true);
                    cueBuckle = cueCreak = cueBreath = false;
                    break;
                case ShotId.Comrades:
                    cam.fieldOfView = 37.8f;   // 35 mm
                    audioFx.SetBeds(0f, 0.05f, 0.38f);
                    squelchOpened = squelchClosed = false;
                    break;
                case ShotId.OpenSea:
                    UseLens(false);
                    stage.EnterSurface(cam);
                    cam.fieldOfView = 33.4f;   // 40 mm
                    audioFx.SetBeds(0.45f, 0.85f, 0.1f, true);
                    cueTail = false;
                    break;
                case ShotId.Card:
                    UseLens(false);
                    stage.EnterCabin(cam, mainCam);   // nothing shows behind the card; restore the world's look
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = Color.black;
                    cam.cullingMask = 0;
                    stage.StopRunoff();
                    audioFx.SetBeds(0f, 0f, 0f, true);
                    cueSilent = false;
                    if (!cueTail) { cueTail = true; audioFx.WaveTail(); }
                    break;
            }
        }

        void UpdateShot(ShotId s, float t, float len)
        {
            switch (s)
            {
                case ShotId.Waterline: Waterline(t, len); break;
                case ShotId.Strap: Strap(t, len); break;
                case ShotId.Comrades: Comrades(t, len); break;
                case ShotId.OpenSea: OpenSea(t, len); break;
                case ShotId.Card: Card(t, len); break;
            }
        }

        // Shot 1 (0–5 s, 50 mm at the water line): the first wave covers half the sail and falls away; the two masts and the
        // wet plating come out; one more wave licks across the lens; the camera rides the water. The bow is on the right.
        void Waterline(float t, float len)
        {
            Bounds sail = stage.Sail;
            // The sea falls from half the sail to the hull's line with a heavy, damped rebound (the boat bobbing up).
            float settle = Mathf.Exp(-t * 1.6f);
            float level = config.seaLevel + (config.breachSeaLevel - config.seaLevel) * settle * Mathf.Cos(t * 2.4f);
            stage.SetSea(level, 0f, Mathf.Lerp(0.45f, 1f, settle), 0f, 1.3f);
            stage.SetRunoff(Mathf.Lerp(30f, 700f, Mathf.Exp(-t * 0.6f)));

            // Camera: at the water line, just off the starboard side, the camera rides each passing swell.
            float swell = Mathf.Sin(t * 1.3f) * 0.09f + Mathf.Sin(t * 2.9f + 1f) * 0.04f;
            // The second wave: a crest lifts past the lens around 2.9–3.5 s.
            float wave2 = Mathf.Exp(-Mathf.Pow((t - 3.15f) / 0.3f, 2f));
            float camY = config.seaLevel + 0.32f + swell - 0.16f * wave2;   // the crest lifts past: the camera dips into it
            Vector3 aim = new Vector3(sail.center.x, sail.center.y + 0.25f, sail.center.z + 0.6f);
            Vector3 pos = new Vector3(sail.center.x + 17f, camY, sail.center.z - 0.8f);
            Quaternion rot = Quaternion.LookRotation(aim - pos) * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.1f) * 1.2f);
            cam.transform.SetPositionAndRotation(pos, rot);
            // Water on the lens (the shot is a hard cut to the breach, no fade): the breach's spray reaches the glass a
            // moment later and runs off; at ~3 s the second wave climbs over the lens as a sheet and drains back down,
            // leaving drops that run off. The last one goes with the high drip at the end of the shot.
            float spray = Smooth(Mathf.InverseLerp(0.2f, 0.4f, t)) * (1f - Smooth(Mathf.InverseLerp(1.3f, 2.7f, t)));
            float rise = Smooth(Mathf.InverseLerp(2.85f, 3.12f, t));
            float drain = Smooth(Mathf.InverseLerp(3.3f, 4.0f, t));
            float line = Mathf.Lerp(-0.15f, 1.2f, rise) - 1.35f * drain;
            float wash = rise * (1f - Smooth(Mathf.InverseLerp(3.9f, 4.15f, t)));
            float after = Smooth(Mathf.InverseLerp(3.35f, 3.7f, t)) * (1f - Smooth(Mathf.InverseLerp(3.9f, len - 0.3f, t)));
            screens.SetLens(Mathf.Max(spray * 0.38f, after * 0.42f), wash, line, t);
            if (screens.HasLens) EnsureLensTexture();
            if (!cueWash && t >= 2.85f) { cueWash = true; audioFx.Wash(); stage.Breach(0.35f); }
            if (!cueDrip && t >= len - 0.3f) { cueDrip = true; audioFx.Drip(); }
            screens.SetFade(0f);
        }

        // Shot 2 (5–10 s, 75 mm at the desk): the hull rolls, the webbing draws tight and the buckle seats with one tick; the
        // focus moves from the sonar's screen to the worn buckle. Then one masked breath from somewhere in the cabin.
        void Strap(float t, float len)
        {
            Vector3 b = stage.BucklePoint;
            Vector3 screen = stage.SonarScreenPoint;
            // From aft and to starboard of the device's aft corner: the strap and buckle near, the sonar's face beyond.
            Vector3 look = Vector3.Lerp(b + new Vector3(0f, 0.12f, 0.2f), b + new Vector3(0f, 0.08f, 0.15f), Mathf.SmoothStep(0f, 1f, t / len));
            Vector3 pos = b + new Vector3(0.95f, 0.32f, -0.55f);
            float roll = Mathf.Sin(t * 1.4f) * 0.8f;
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos) * Quaternion.Euler(0f, 0f, roll));
            // Focus: the screen first, then the buckle within the first second.
            float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 1.0f, t));
            dof.focusDistance.Override(Mathf.Lerp(Vector3.Distance(pos, screen), Vector3.Distance(pos, b), k));
            // The roll takes up the slack at ~1.3 s: the strap tightens, the buckle seats.
            float tension = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.9f, 1.4f, t));
            stage.SetStrapTension(tension);
            if (!cueBuckle && t >= 1.35f) { cueBuckle = true; audioFx.Buckle(); }
            if (!cueCreak && t >= 1.5f) { cueCreak = true; audioFx.StrapCreak(); }
            if (!cueBreath && t >= 3.6f) { cueBreath = true; audioFx.Breath(); }
            screens.SetFade(0f);
        }

        // Shot 3 (10–18 s, 35 mm from aft looking forward): the sonar man near on the left, the helmsman ahead. The handler
        // speaks twice on the radio; on the second line the sonar man lifts his head and the two look at each other.
        void Comrades(float t, float len)
        {
            Vector3 pos = new Vector3(0.38f, 1.58f, -1.25f);
            Vector3 look = new Vector3(-0.18f, 1.32f, 3.4f);
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));   // the camera holds still
            float glance = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4.3f, 5.0f, t)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(6.9f, 7.6f, t)));
            if (sonarLook != null && helmLook != null)
            {
                // Head IK alone cannot reach a comrade behind or beside: both turn their shoulders a little too.
                helmLook.transform.root.rotation = Quaternion.Euler(0f, config.helmYaw - 55f * glance, 0f);
                sonarLook.transform.root.rotation = Quaternion.Euler(0f, config.sonarYaw + 60f * glance, 0f);
                sonarLook.weight = Mathf.Lerp(0.35f, 1f, glance);
                sonarLook.target = Vector3.Lerp(stage.SonarScreenPoint + Vector3.up * 0.05f, helmLook.transform.position + Vector3.up * 1.6f, glance);
                helmLook.weight = glance * 0.9f;
                helmLook.target = sonarLook.transform.position + Vector3.up * 1.55f;
            }
            screens.SetFade(0f);
        }

        // Shot 4 (18–24 s, 40 mm, wide and still a few metres above the sea): the boat in the left third moves slowly right;
        // ahead of the bow an empty horizon. The camera does not follow: camera and sea slide past the fixed hull.
        void OpenSea(float t, float len)
        {
            float travelled = config.cruiseSpeed * t;
            stage.SetSea(config.seaLevel, travelled, 0.45f, Mathf.Lerp(0.55f, 0.18f, t / len), 1.1f);
            Bounds hull = stage.Hull;
            Vector3 pos = new Vector3(hull.center.x + 46f, config.seaLevel + 3.8f, hull.center.z + 13f - travelled);
            Vector3 aim = new Vector3(hull.center.x, config.seaLevel + 1.4f, hull.center.z + 13f - travelled);
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(aim - pos));
            screens.SetFade(0f);
        }

        // The card (24–26 s): cut to black, the title. The last wave's tail carries into its first moment, is drawn out
        // by 25.5 s, and the last half second is silent. The card then stays.
        void Card(float t, float len)
        {
            screens.SetCard(1f, t);
            audioFx.SetMaster(1f - Mathf.InverseLerp(len - 1.0f, len - 0.5f, t));
            if (!cueSilent && t >= len - 0.5f) { cueSilent = true; audioFx.Silence(); }
        }

        // ------------------------------------------------------------------ the lens (shot 1)

        RenderTexture lensTexture;

        static float Smooth(float x) => x * x * (3f - 2f * x);

        void UseLens(bool on)
        {
            if (on && screens.HasLens)
                EnsureLensTexture();
            else
            {
                if (cam != null) cam.targetTexture = null;
                screens.ShowLens(null);
            }
        }

        // One texture the size of the screen (made again when the window changes size).
        void EnsureLensTexture()
        {
            int w = Mathf.Max(16, Screen.width), h = Mathf.Max(16, Screen.height);
            if (lensTexture == null || lensTexture.width != w || lensTexture.height != h)
            {
                cam.targetTexture = null;
                if (lensTexture != null)
                {
                    lensTexture.Release();
                    Destroy(lensTexture);
                }
                lensTexture = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "OutroLens" };
                lensTexture.Create();
            }
            if (cam.targetTexture != lensTexture) cam.targetTexture = lensTexture;
            screens.ShowLens(lensTexture);
        }

        // ------------------------------------------------------------------ the radio

        void UpdateVoice()
        {
            IntroConfig.VoiceLine[] lines = config.voiceLines;
            if (lines == null || lines.Length == 0)
                return;
            float time = timeline.Time;
            if (!timeline.Skipping)
            {
                float first = float.MaxValue, last = 0f;
                for (int i = 0; i < lines.Length; i++)
                {
                    IntroConfig.VoiceLine l = lines[i];
                    if (l == null || l.shot >= timeline.ShotCount) continue;
                    float start = timeline.ShotStart(l.shot) + l.offset;
                    first = Mathf.Min(first, start);
                    last = Mathf.Max(last, start + LineLength(i));
                    if (voicePlayed[i] || time < start) continue;
                    voicePlayed[i] = true;
                    voice.Stop();
                    if (l.clip != null)
                    {
                        voice.clip = l.clip;
                        voice.Play();
                    }
                    else
                        Debug.Log($"[Outro] radio line {l.id} has no recording yet: subtitle only");
                    voiceLine = i;
                    voiceStart = start;
                    voiceEnds = start + LineLength(i);
                }
                if (!squelchOpened && time >= first - config.squelchLead) { squelchOpened = true; audioFx.SquelchOn(); }
                if (squelchOpened && !squelchClosed && time >= last + config.squelchLead + 0.6f) { squelchClosed = true; audioFx.SquelchOff(); }
            }
            float a = 0f;
            string text = "";
            if (voiceLine >= 0 && config.subtitles)
            {
                a = Mathf.Min(Mathf.InverseLerp(voiceStart, voiceStart + SubtitleFade, time),
                              1f - Mathf.InverseLerp(voiceEnds + SubtitleHold, voiceEnds + SubtitleHold + SubtitleFade, time));
                text = lines[voiceLine].subtitle;
            }
            screens.SetSubtitle(text, a * (1f - timeline.SkipProgress));
        }

        float LineLength(int i)
        {
            IntroConfig.VoiceLine l = config.voiceLines[i];
            if (l.clip != null) return l.clip.length;
            float[] d = config.missingClipSeconds;
            return d != null && i < d.Length ? d[i] : 2f;
        }

        // ------------------------------------------------------------------ the two comrades (stand-ins, like the opening's)

        void SetAgents(bool on)
        {
            if (on && agents.Count == 0)
            {
                agents.AddRange(EndingRun.SpawnStandIns(config, "OutroAgent", out helmLook, out sonarLook));
            }
            foreach (GameObject a in agents)
                if (a != null) a.SetActive(on);
        }

        // ------------------------------------------------------------------ end (scene unload or leaving Play Mode)

        void Restore()
        {
            running = false;
            run.Restore();
            foreach (GameObject a in agents) if (a != null) Destroy(a);
            agents.Clear();
            if (dofVolume != null && dofVolume.sharedProfile != null) Destroy(dofVolume.sharedProfile);
            if (stage != null) stage.Restore();
            if (cam != null) cam.targetTexture = null;
            if (lensTexture != null)
            {
                lensTexture.Release();
                Destroy(lensTexture);
            }
        }
    }
}
