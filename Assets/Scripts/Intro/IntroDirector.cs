using System;
using System.Collections.Generic;
using Mirror;
using UnderPressure.Intro.Logic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The opening intro (MAIN_GDD › Açılış introsu), played once per launch before the game hosts:
    /// 0 medal on black, 1 dossier screen, 2 map screen, 3 the submarine outside, 4 the two agents in the cabin,
    /// 5 the sonar booting, 6 the game title. Space / Enter / Esc skip it. Local only: nothing is networked;
    /// <see cref="UnderPressure.Multiplayer.UPNetworkManager"/> waits for it (<see cref="DeferHost"/>) so the oxygen,
    /// the events and the players start only after it. A join that brings the local player in ends it at once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IntroDirector : MonoBehaviour
    {
        public const string NoIntroArgument = "-nointro";
        enum ShotId { Medal, Dossier, Map, Dive, Cabin, Sonar, Title }

        public IntroConfig config;
        float skipHeld;   // seconds Tab has been held

        /// <summary>True once the intro played or was skipped in this launch (a restart does not replay it).</summary>
        public static bool HasPlayed { get; private set; }
        static IntroDirector instance;
        static readonly List<Action> waiting = new List<Action>();

        IntroTimeline timeline;
        bool running;
        Camera cam;
        Camera mainCam;
        int mainMask;
        IntroScreens screens;
        IntroAudio audioFx;
        readonly List<GameObject> built = new List<GameObject>();

        // Medal
        Transform medal;
        Light keyLight, rimLight;
        Vector3 medalPos = new Vector3(0f, 5000f, 0f);
        bool pinged;

        // Scene state restored at the end.
        bool fog;
        AmbientMode ambientMode;
        Color ambientLight;
        DefaultReflectionMode reflectionMode;
        Texture customReflection;
        CursorLockMode cursorLock;
        bool cursorVisible;

        // Dive and cabin
        Vector3 subCenter, bow, side;
        float subLength = 20f;
        Vector3 cabinMid, cabinAft, cabinFwd = Vector3.forward;
        readonly List<(Light light, float intensity)> cabinLamps = new List<(Light, float)>();
        float nextTick;

        /// <summary>
        /// Called by the network manager instead of hosting at once: when the intro is about to play (or playing),
        /// <paramref name="host"/> runs when it ends and this returns true. Otherwise false: host now.
        /// </summary>
        public static void AllowReplay(bool play) => HasPlayed = !play;

        /// <summary>True while the opening plays on this peer, or is set up to play this scene (the game music waits).</summary>
        public static bool Active => instance != null && (instance.running || instance.WillPlay);

        public static bool DeferHost(Action host)
        {
            if (instance == null || !instance.WillPlay)
                return false;
            waiting.Add(host);
            return true;
        }

        bool WillPlay => !HasPlayed && config != null && config.playIntro && (!Application.isEditor || config.playInEditor)
                         && !HasArgument(NoIntroArgument) && (running || !ended);
        bool ended;

        // Play Mode may start without a domain reload: clear the statics of the last session.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            HasPlayed = false;
            instance = null;
            waiting.Clear();
        }

        void Awake()
        {
            if (HasPlayed || !WillPlay)
            {
                enabled = false;
                return;
            }
            instance = this;
        }

        void Start()
        {
            if (!enabled || !WillPlay)
                return;
            Begin();
        }

        void OnDestroy()
        {
            // Leaving Play Mode or unloading the scene: tidy up, but do not start hosting on a dying scene.
            waiting.Clear();
            if (running)
                Finish();
            if (instance == this)
                instance = null;
        }

        // ------------------------------------------------------------------ start / end

        void Begin()
        {
            running = true;
            timeline = new IntroTimeline(new[]
            {
                config.medalSeconds, config.dossierSeconds, config.mapSeconds, config.diveSeconds,
                config.cabinSeconds, config.sonarSeconds, config.titleSeconds,
            }, config.skipFade);
            timeline.Ended += Finish;

            fog = RenderSettings.fog;
            ambientMode = RenderSettings.ambientMode;
            ambientLight = RenderSettings.ambientLight;
            reflectionMode = RenderSettings.defaultReflectionMode;
            customReflection = RenderSettings.customReflectionTexture;
            cursorLock = Cursor.lockState;
            cursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;

            mainCam = Camera.main;
            if (mainCam != null)
            {
                mainMask = mainCam.cullingMask;
                mainCam.cullingMask = 0;
            }

            var camGo = new GameObject("IntroCamera");
            camGo.transform.SetParent(transform, false);
            cam = camGo.AddComponent<Camera>();
            cam.depth = (mainCam != null ? mainCam.depth : 0f) + 50f;
            cam.fieldOfView = 30f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = mainCam != null ? mainCam.farClipPlane : 500f;
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;

            var screensGo = new GameObject("IntroScreens");
            screensGo.transform.SetParent(transform, false);
            screens = screensGo.AddComponent<IntroScreens>();
            screens.Build(config);
            screens.Typing += OnTyping;
            screens.SweepPassed += () => audioFx.SonarPing();

            audioFx = gameObject.AddComponent<IntroAudio>();
            audioFx.Init(config.volume);

            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 0f;
            voice.volume = config.voiceVolume;
            UnderPressure.Settings.AudioLevels.Route(voice, UnderPressure.Settings.AudioChannel.Voice);
            voicePlayed = new bool[config.voiceLines != null ? config.voiceLines.Length : 0];

            BuildMedal();
            FindSubmarine();
            StartShot(ShotId.Medal);
            // Editor tuning: jump straight to one shot.
            if (Application.isEditor && config.editorStartShot > 0 && config.editorStartShot < timeline.ShotCount)
            {
                int s = timeline.Advance(timeline.ShotStart(config.editorStartShot) + 0.001f);
                if (s >= 0) StartShot((ShotId)s);
                // Lines of the skipped shots stay silent.
                for (int i = 0; i < voicePlayed.Length; i++)
                    voicePlayed[i] = config.voiceLines[i] != null && config.voiceLines[i].shot < config.editorStartShot;
            }
            Debug.Log("[Intro] playing (Space / Enter / Esc skips)");
        }

        void Finish()
        {
            if (!running)
                return;
            running = false;
            ended = true;
            HasPlayed = true;
            RenderSettings.fog = fog;
            RenderSettings.ambientMode = ambientMode;
            RenderSettings.ambientLight = ambientLight;
            RenderSettings.defaultReflectionMode = reflectionMode;
            RenderSettings.customReflectionTexture = customReflection;
            Cursor.lockState = cursorLock;
            Cursor.visible = cursorVisible;
            if (mainCam != null)
                mainCam.cullingMask = mainMask;
            RestoreLamps(1f);
            foreach (var go in built)
                if (go != null)
                    Destroy(go);
            built.Clear();
            if (cam != null) Destroy(cam.gameObject);
            if (screens != null) Destroy(screens.gameObject);
            if (audioFx != null) Destroy(audioFx);
            if (voice != null) Destroy(voice);
            Debug.Log($"[Intro] finished at {timeline?.Time ?? 0f:F1} s{(timeline != null && timeline.Skipping ? " (skipped)" : "")}");
            var run = waiting.ToArray();
            waiting.Clear();
            foreach (var a in run)
                a?.Invoke();
        }

        // ------------------------------------------------------------------ per frame

        void Update()
        {
            if (!running)
                return;
            // A join brought this peer's player in: the cabin is live, get out of the way.
            if (NetworkClient.localPlayer != null)
            {
                Debug.Log("[Intro] local player is in (joined a room): ending the intro");
                timeline.ForceEnd();
                return;
            }
            var kb = Keyboard.current;
            // Hold Tab: a bar fills at the top right and the intro is skipped when it is full (user, 2026-11-29).
            // Space, Enter and Esc still skip at once.
            bool tab = kb != null && kb.tabKey.isPressed && !timeline.Skipping;
            float dtHold = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            skipHeld = tab ? skipHeld + dtHold : Mathf.MoveTowards(skipHeld, 0f, dtHold * 3f);
            float holdNeed = Mathf.Max(0.1f, config.skipHoldSeconds);
            screens.SetSkipProgress(skipHeld / holdNeed);
            bool instant = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame
                                          || kb.numpadEnterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame);
            if ((instant || skipHeld >= holdNeed) && !timeline.Skipping)
            {
                Debug.Log($"[Intro] skipped at {timeline.Time:F1} s ({(instant ? "key" : "Tab held")})");
                timeline.Skip();
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            int started = timeline.Advance(dt);
            if (!running)
                return; // finished during Advance
            if (started >= 0)
                StartShot((ShotId)started);
            UpdateShot((ShotId)timeline.Shot, timeline.ShotTime, timeline.ShotLength(timeline.Shot));
            UpdateVoice();

            // The hint shows from 1-2 s in; holding Tab earlier shows it at once.
            screens.SetSkipHint(Mathf.Max(Mathf.InverseLerp(1f, 2f, timeline.Time), skipHeld > 0f ? 1f : 0f) * (1f - timeline.SkipProgress));
            if (timeline.Skipping)
            {
                screens.SetFade(Mathf.Max(currentFade, timeline.SkipProgress));
                audioFx.FadeAll(timeline.SkipProgress);
                if (voice != null) voice.volume = config.voiceVolume * (1f - timeline.SkipProgress);
            }
        }

        float currentFade;

        // ------------------------------------------------------------------ voice-over
        // The Soviet handler's lines (MAIN_GDD › Açılış introsu — seslendirme): each starts at its shot's start plus an
        // offset, plays once on a 2D source, and shows its Turkish subtitle until the clip ends (short fades).
        AudioSource voice;
        bool[] voicePlayed = new bool[0];
        int voiceLine = -1;
        float voiceEnds;
        const float SubtitleFade = 0.2f, SubtitleHold = 0.25f;

        void UpdateVoice()
        {
            IntroConfig.VoiceLine[] lines = config.voiceLines;
            if (lines == null || voice == null)
                return;
            if (!timeline.Skipping)
                for (int i = 0; i < lines.Length; i++)
                {
                    IntroConfig.VoiceLine l = lines[i];
                    if (voicePlayed[i] || l == null || l.clip == null || l.shot >= timeline.ShotCount)
                        continue;
                    float start = timeline.ShotStart(l.shot) + l.offset;
                    if (timeline.Time < start)
                        continue;
                    voicePlayed[i] = true;
                    voice.Stop();
                    voice.clip = l.clip;
                    voice.Play();
                    voiceLine = i;
                    voiceEnds = start + l.clip.length;
                }
            float a = 0f;
            string text = "";
            if (voiceLine >= 0 && config.subtitles)
            {
                IntroConfig.VoiceLine l = lines[voiceLine];
                float begin = timeline.ShotStart(l.shot) + l.offset;
                float t = timeline.Time;
                a = Mathf.Min(Mathf.InverseLerp(begin, begin + SubtitleFade, t),
                              1f - Mathf.InverseLerp(voiceEnds + SubtitleHold, voiceEnds + SubtitleHold + SubtitleFade, t));
                text = l.subtitle;
            }
            screens.SetSubtitle(text, a * (1f - timeline.SkipProgress));
        }

        void StartShot(ShotId s)
        {
            bool medalShot = s == ShotId.Medal;
            if (medal != null) medal.gameObject.SetActive(medalShot);
            if (keyLight != null) keyLight.enabled = medalShot;
            if (rimLight != null) rimLight.enabled = medalShot;
            RenderSettings.fog = medalShot ? false : fog;
            if (medalShot)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
            }
            else if (mainCam != null)
            {
                cam.clearFlags = mainCam.clearFlags;
                cam.backgroundColor = mainCam.backgroundColor;
            }
            foreach (var go in built)
                if (go != null && go.name.StartsWith("IntroAgent", StringComparison.Ordinal))
                    go.SetActive(s == ShotId.Cabin);
            screens.SetLetterbox(s == ShotId.Dive || s == ShotId.Cabin ? 1f : 0f);
            switch (s)
            {
                case ShotId.Medal:
                    screens.ShowOnly(screens.Medal);
                    audioFx.Swell();
                    audioFx.SetDrone(0.35f);
                    pinged = false;
                    break;
                case ShotId.Dossier:
                    screens.ShowOnly(screens.Dossier);
                    audioFx.Glitch();
                    audioFx.SetDrone(0.3f);
                    break;
                case ShotId.Map:
                    screens.ShowOnly(screens.Map);
                    audioFx.Glitch();
                    break;
                case ShotId.Dive:
                    screens.ShowOnly(null);
                    audioFx.SetDrone(1f);
                    break;
                case ShotId.Cabin:
                    screens.ShowOnly(null);
                    SpawnAgents();
                    break;
                case ShotId.Sonar:
                    RestoreLamps(1f);
                    screens.ShowOnly(screens.Sonar);
                    audioFx.CrtOn();
                    audioFx.SetDrone(0.6f);
                    break;
                case ShotId.Title:
                    screens.ShowOnly(screens.Title);
                    audioFx.TitleHit();
                    audioFx.SetDrone(0f);
                    break;
            }
        }

        void UpdateShot(ShotId s, float t, float len)
        {
            float fade = 0f;
            float glitch = 0f;
            switch (s)
            {
                case ShotId.Medal:
                    UpdateMedal(t, len);
                    screens.UpdateMedal(t, len);
                    fade = Mathf.InverseLerp(len - 0.5f, len, t);
                    break;
                case ShotId.Dossier:
                    screens.UpdateDossier(t, len);
                    glitch = t < 0.22f ? 1f : RandomGlitch(t);
                    break;
                case ShotId.Map:
                    screens.UpdateMap(t, len);
                    glitch = t < 0.22f ? 1f : RandomGlitch(t);
                    fade = Mathf.InverseLerp(len - 0.4f, len, t);
                    break;
                case ShotId.Dive:
                    UpdateDive(t, len);
                    fade = Mathf.Max(1f - Mathf.InverseLerp(0f, 1.2f, t), Mathf.InverseLerp(len - 0.5f, len, t));
                    break;
                case ShotId.Cabin:
                    UpdateCabin(t, len);
                    fade = 1f - Mathf.InverseLerp(0f, 0.6f, t);
                    break;
                case ShotId.Sonar:
                    screens.UpdateSonar(t, len);
                    glitch = t > 0.6f ? RandomGlitch(t) : 0f;
                    fade = Mathf.InverseLerp(len - 0.4f, len, t);
                    break;
                case ShotId.Title:
                    screens.UpdateTitle(t, len);
                    break;
            }
            currentFade = fade;
            screens.SetFade(fade);
            screens.SetGlitch(glitch);
        }

        // Rare short tears in the picture, like an old tube catching interference.
        static float RandomGlitch(float t) => Mathf.Repeat(t * 0.73f, 1f) > 0.965f ? 0.5f : 0f;

        void OnTyping()
        {
            if (Time.unscaledTime < nextTick)
                return;
            nextTick = Time.unscaledTime + 0.05f;
            audioFx.Tick();
        }

        // ------------------------------------------------------------------ shot 0: medal

        void BuildMedal()
        {
            var go = new GameObject("IntroMedal");
            built.Add(go);
            go.transform.position = medalPos;
            medal = go.transform;
            if (config.medalModel != null)
            {
                var model = Instantiate(config.medalModel, medal, false);
                model.transform.localScale *= config.medalRadius;
            }
            else
            {
                var mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = MedalMesh(config.medalRadius, config.medalRadius * config.medalThickness, 128);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterials = new[] { config.medalFront, config.medalBack != null ? config.medalBack : config.medalFront };
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            // A metal coin on black reflects black: give it a dark room with one soft light strip to mirror.
            var cube = SoftboxCubemap(64);
            var probeGo = new GameObject("IntroMedalProbe");
            built.Add(probeGo);
            probeGo.transform.position = medalPos;
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Custom;
            probe.customBakedTexture = cube;
            probe.size = Vector3.one * 8f;
            probe.importance = 100;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = cube;

            Vector3 target = medalPos;
            keyLight = SpotAt("IntroKeyLight", medalPos + new Vector3(-3.2f, 3.0f, -5.2f), target, config.keyLight, config.keyIntensity);
            rimLight = SpotAt("IntroRimLight", medalPos + new Vector3(3.8f, 1.2f, 4.2f), target, config.rimLight, config.rimIntensity);
        }

        Light SpotAt(string name, Vector3 pos, Vector3 target, Color c, float strength)
        {
            var go = new GameObject(name);
            built.Add(go);
            go.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(target - pos));
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = c;
            l.range = 20f;
            l.spotAngle = 40f;
            l.innerSpotAngle = 20f;
            l.shadows = LightShadows.None;
            // The spec's numbers are for a light at the coin; scale for the inverse-square fall-off.
            l.intensity = strength * (pos - target).sqrMagnitude;
            go.AddComponent<UniversalAdditionalLightData>();
            return l;
        }

        void UpdateMedal(float t, float len)
        {
            // Lights rise out of the black; the coin turns once and settles face-on, where the glint and ping land.
            float lights = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 1.15f, t));
            keyLight.intensity = config.keyIntensity * (keyLight.transform.position - medalPos).sqrMagnitude * lights;
            rimLight.intensity = config.rimIntensity * (rimLight.transform.position - medalPos).sqrMagnitude * Mathf.Max(lights, 0.0f);
            float turn = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / 4.8f), 3f);
            medal.rotation = Quaternion.Euler(0f, -360f * (1f - turn), 0f);
            // A slow drift towards the camera through the whole shot.
            float dist = Mathf.Lerp(6.6f, 6.0f, t / len);
            Vector3 aim = medalPos - new Vector3(0f, 0.215f, 0f);
            cam.transform.SetPositionAndRotation(aim + new Vector3(0f, 0f, -dist), Quaternion.identity);
            cam.fieldOfView = 30f;
            if (!pinged && t >= 4.75f)
            {
                pinged = true;
                audioFx.MedalPing();
            }
        }

        static Mesh MedalMesh(float r, float thick, int seg)
        {
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var front = new List<int>();
            var rest = new List<int>();
            float hz = thick / 2f;
            // Front cap faces -Z (the camera); UVs map the emblem without mirroring.
            int c0 = v.Count;
            v.Add(new Vector3(0, 0, -hz)); n.Add(Vector3.back); uv.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i <= seg; i++)
            {
                float a = 2f * Mathf.PI * i / seg;
                float x = Mathf.Cos(a), y = Mathf.Sin(a);
                v.Add(new Vector3(x * r, y * r, -hz)); n.Add(Vector3.back); uv.Add(new Vector2(0.5f + x * 0.5f, 0.5f + y * 0.5f));
            }
            for (int i = 0; i < seg; i++)
            {
                front.Add(c0); front.Add(c0 + 2 + i); front.Add(c0 + 1 + i);
            }
            // Back cap (+Z), plain brushed pewter; mapped so a texture would not read backwards.
            int b0 = v.Count;
            v.Add(new Vector3(0, 0, hz)); n.Add(Vector3.forward); uv.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i <= seg; i++)
            {
                float a = 2f * Mathf.PI * i / seg;
                float x = Mathf.Cos(a), y = Mathf.Sin(a);
                v.Add(new Vector3(x * r, y * r, hz)); n.Add(Vector3.forward); uv.Add(new Vector2(0.5f - x * 0.5f, 0.5f + y * 0.5f));
            }
            for (int i = 0; i < seg; i++)
            {
                rest.Add(b0); rest.Add(b0 + 1 + i); rest.Add(b0 + 2 + i);
            }
            // Reeded edge: the normals wobble around the rim so the light catches ridges.
            int e0 = v.Count;
            for (int i = 0; i <= seg; i++)
            {
                float a = 2f * Mathf.PI * i / seg;
                Vector3 radial = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                Vector3 tangent = new Vector3(-radial.y, radial.x, 0f);
                Vector3 nn = (radial + tangent * 0.35f * Mathf.Sin(i * Mathf.PI)).normalized;
                v.Add(radial * r + new Vector3(0, 0, -hz)); n.Add(nn); uv.Add(new Vector2(i / (float)seg, 0f));
                v.Add(radial * r + new Vector3(0, 0, hz)); n.Add(nn); uv.Add(new Vector2(i / (float)seg, 1f));
            }
            for (int i = 0; i < seg; i++)
            {
                int a = e0 + i * 2;
                rest.Add(a); rest.Add(a + 1); rest.Add(a + 2);
                rest.Add(a + 1); rest.Add(a + 3); rest.Add(a + 2);
            }
            var m = new Mesh { name = "IntroMedal" };
            m.SetVertices(v);
            m.SetNormals(n);
            m.SetUVs(0, uv);
            m.subMeshCount = 2;
            m.SetTriangles(front, 0);
            m.SetTriangles(rest, 1);
            m.RecalculateTangents();
            m.RecalculateBounds();
            return m;
        }

        // A dark room with a soft bright strip above and to the upper left, for the coin to reflect.
        static Cubemap SoftboxCubemap(int size)
        {
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, false);
            var px = new Color[size * size];
            Vector3 stripDir = new Vector3(-0.45f, 0.75f, -0.5f).normalized;
            Vector3 stripWidth = Vector3.Cross(Vector3.up, stripDir).normalized;
            Vector3 rimDir = new Vector3(0.6f, 0.2f, 0.75f).normalized;
            foreach (CubemapFace face in Enum.GetValues(typeof(CubemapFace)))
            {
                if (face == CubemapFace.Unknown)
                    continue;
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        Vector3 d = FaceDir(face, (x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f).normalized;
                        // Strip centred up and to the upper left of the camera side.
                        float crossStrip = Vector3.Dot(d, stripWidth);
                        float k = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, stripDir)), 5f)
                            * Mathf.Exp(-40f * crossStrip * crossStrip) * 2.5f;
                        float rim = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, rimDir)), 10f) * 0.6f;
                        float v = 0.05f + k;
                        px[y * size + x] = new Color(v + rim * 0.55f, v + rim * 0.68f, v + rim, 1f);
                    }
                cube.SetPixels(px, face);
            }
            cube.Apply();
            return cube;
        }

        static Vector3 FaceDir(CubemapFace f, float u, float v)
        {
            switch (f)
            {
                case CubemapFace.PositiveX: return new Vector3(1, -v, -u);
                case CubemapFace.NegativeX: return new Vector3(-1, -v, u);
                case CubemapFace.PositiveY: return new Vector3(u, 1, v);
                case CubemapFace.NegativeY: return new Vector3(u, -1, -v);
                case CubemapFace.PositiveZ: return new Vector3(u, -v, 1);
                default: return new Vector3(-u, -v, -1);
            }
        }

        // ------------------------------------------------------------------ shots 3–4: submarine and cabin

        void FindSubmarine()
        {
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            if (sub == null)
            {
                subCenter = Vector3.zero;
                bow = Vector3.forward;
            }
            else
            {
                var rs = sub.GetComponentsInChildren<Renderer>();
                Bounds b = new Bounds(sub.transform.position, Vector3.zero);
                bool any = false;
                foreach (var r in rs)
                {
                    if (r is ParticleSystemRenderer) continue;
                    if (!any) { b = r.bounds; any = true; }
                    else b.Encapsulate(r.bounds);
                }
                subCenter = b.center;
                GameObject glass = GameObject.Find("Forward_Observation_Glass");
                bow = glass != null ? Vector3.ProjectOnPlane(glass.transform.position - subCenter, Vector3.up) : Vector3.forward;
                if (bow.sqrMagnitude < 1e-4f) bow = Vector3.forward;
                bow.Normalize();
                subLength = Mathf.Max(4f, Mathf.Abs(Vector3.Dot(b.extents, new Vector3(Mathf.Abs(bow.x), 0f, Mathf.Abs(bow.z)))) * 2f);
                foreach (var l in sub.GetComponentsInChildren<Light>(true))
                    if (l.name.StartsWith("Practical_Down", StringComparison.Ordinal))
                        cabinLamps.Add((l, l.intensity));
            }
            side = Vector3.Cross(Vector3.up, bow).normalized;

            GameObject s0 = GameObject.Find("Spawn_0_Sonar"), s1 = GameObject.Find("Spawn_1_Manual");
            Vector3 p0 = s0 != null ? s0.transform.position : new Vector3(-0.6f, 0f, -3.9f);
            Vector3 p1 = s1 != null ? s1.transform.position : new Vector3(0.7f, 0f, -2.4f);
            cabinMid = (p0 + p1) * 0.5f;
            // The aft-most standing spot, a little forward of the bulkhead behind the sonar spawn.
            cabinAft = (Vector3.Dot(p0, bow) < Vector3.Dot(p1, bow) ? p0 : p1);
            cabinAft = cabinAft - side * Vector3.Dot(cabinAft, side) - bow * 0.3f;
            cabinFwd = bow;
        }

        // Measured in the cabin scene (2026-11-28): hull about 16 m long, 7 m wide; the canyon walls stand about
        // 7 m to each side and the seabed about 4 m under the keel. The camera starts ahead of the bow, in the beams
        // of the two searchlights, and glides back along the starboard side to the sail, inside that corridor.
        void UpdateDive(float t, float len)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / len);
            float half = subLength * 0.5f;
            Vector3 from = subCenter + bow * (half + 10f) + side * 3.2f - Vector3.up * 1.9f;
            Vector3 to = subCenter + bow * 3.5f + side * 5.5f + Vector3.up * 1.2f;
            Vector3 lookFrom = subCenter + bow * (half - 2f);
            Vector3 lookTo = subCenter - bow * 3f + Vector3.up * 0.4f;
            Vector3 pos = Vector3.Lerp(from, to, k);
            Vector3 look = Vector3.Lerp(lookFrom, lookTo, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 1f, k)));
            cam.fieldOfView = 50f;
            // A slow roll and bob, as if the camera drifts in the current.
            Quaternion rot = Quaternion.LookRotation(look - pos) * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.6f) * 1.5f);
            cam.transform.SetPositionAndRotation(pos + Vector3.up * Mathf.Sin(t * 0.9f) * 0.06f, rot);
        }

        void SpawnAgents()
        {
            if (config.agentModel == null)
                return;
            foreach (var go in built)
                if (go != null && go.name.StartsWith("IntroAgent", StringComparison.Ordinal))
                    return; // already there
            var spots = new[] { (config.helmSpot, config.helmYaw), (config.sonarSpot, config.sonarYaw) };
            for (int i = 0; i < spots.Length; i++)
            {
                var a = Instantiate(config.agentModel, spots[i].Item1, Quaternion.Euler(0f, spots[i].Item2, 0f));
                a.name = "IntroAgent" + i;
                a.transform.localScale = Vector3.one * config.agentScale;
                foreach (var col in a.GetComponentsInChildren<Collider>())
                    Destroy(col);
                var anim = a.GetComponentInChildren<Animator>();
                if (anim == null)
                    anim = a.AddComponent<Animator>();
                if (config.agentController != null)
                    anim.runtimeAnimatorController = config.agentController;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                a.AddComponent<UnderPressure.Player.CharacterShadowLight>();   // one shadow, like the players
                built.Add(a);
            }
        }

        // From the aft starboard corner (the aft bulkhead is about 0.5 m behind the sonar spawn), over the agents'
        // shoulders towards the bow window.
        void UpdateCabin(float t, float len)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / len);
            Vector3 aft = cabinAft;
            Vector3 from = aft + side * 1.0f + Vector3.up * 1.75f + cabinFwd * 0.25f;
            Vector3 to = aft + side * 0.75f + Vector3.up * 1.66f + cabinFwd * 1.25f;
            Vector3 look = aft - side * 0.35f + cabinFwd * 8f + Vector3.up * 1.15f;
            Vector3 pos = Vector3.Lerp(from, to, k);
            cam.fieldOfView = 60f;
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
            // The lamps falter just before the sonar wakes.
            float flickerFrom = len - 1.3f;
            if (t > flickerFrom)
            {
                float f = Mathf.PerlinNoise(t * 22f, 0.3f);
                float level = f > 0.55f ? 1f : f > 0.35f ? 0.35f : 0.05f;
                RestoreLamps(level);
            }
        }

        void RestoreLamps(float level)
        {
            foreach (var (light, intensity) in cabinLamps)
                if (light != null)
                    light.intensity = intensity * level;
        }

        static bool HasArgument(string name)
        {
            foreach (string a in Environment.GetCommandLineArgs())
                if (string.Equals(a, name, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
