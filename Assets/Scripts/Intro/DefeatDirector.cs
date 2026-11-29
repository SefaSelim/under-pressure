using System.Collections.Generic;
using UnderPressure.Intro.Logic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The defeat ending "Sessizlik" (MAIN_GDD › Kötü son), played on every peer when the run is lost: the oxygen
    /// cylinders burst (<c>OxygenStation.Exploded</c>) or the boat is torpedoed and sinks (<c>TorpedoStation.Sunk</c>).
    /// The game's own blast or hit plays for <see cref="DefeatConfig.handover"/> s, then: 0 the last moment in the cabin
    /// (lamps die, the red alarm turns, steam and sparks from the torn oxygen cylinders: the same for both losses),
    /// 1 the boat sinking into the dark,
    /// 2 the Americans' tracking screen losing the contact, 3 the radio in the dead cabin, the opening's handler calling
    /// and nobody answering, 4 the black PROJECT SILENT card, which stays (user decision 2026-11-29). The run ends like
    /// the victory's (<see cref="EndingRun"/>): no restart, no red end screen. Local presentation only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DefeatDirector : MonoBehaviour
    {
        enum ShotId { LastMoment, Sinking, ContactLost, NoAnswer, Card }

        public DefeatConfig config;
        [Tooltip("The victory's config: fonts, stand-ins, spray material, card and skip hint.")]
        public OutroConfig shared;

        /// <summary>True from the moment a loss is seen on this peer (before the film cuts in).</summary>
        public static bool Pending { get; private set; }
        static DefeatDirector instance;

        IntroTimeline timeline;
        bool running, finished;
        float lossSeenAt = -1f, cardTime, skipHeld, nextFind, nextTick;
        DefeatStage.Cause cause;
        Camera cam, mainCam;
        OutroScreens screens;
        DefeatTrackScreen track;
        DefeatAudio audioFx;
        DefeatStage stage;
        AudioSource voice;
        UnderPressure.Oxygen.OxygenStation oxygen;
        UnderPressure.Torpedo.TorpedoStation torpedo;
        readonly EndingRun run = new EndingRun();
        readonly List<GameObject> agents = new List<GameObject>();
        OutroLookAt helmLook, sonarLook;

        bool[] voicePlayed = new bool[0];
        int voiceLine = -1;
        float voiceStart, voiceEnds;
        bool squelchOpened, squelchClosed;
        const float SubtitleFade = 0.2f, SubtitleHold = 0.25f;
        // Cue times per shot (seconds into the shot) and whether each has played.
        readonly HashSet<string> cued = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Pending = false;
            instance = null;
        }

        void Awake() => instance = this;

        void OnDestroy()
        {
            if (running || finished)
                Restore();
            if (instance == this)
                instance = null;
            Pending = false;
        }

        /// <summary>Plays the defeat now (Editor checks): torpedo when <paramref name="torpedoed"/>, else oxygen.</summary>
        public static void PlayNow(bool torpedoed)
        {
            if (instance != null && !instance.running && !instance.finished)
                instance.Begin(torpedoed ? DefeatStage.Cause.Torpedo : DefeatStage.Cause.Oxygen);
        }

        void Update()
        {
            if (running)
            {
                Tick();
                return;
            }
            if (finished || config == null || !config.playDefeat || shared == null)
                return;
            if ((oxygen == null || torpedo == null) && Time.unscaledTime >= nextFind)
            {
                nextFind = Time.unscaledTime + 0.5f;
                if (oxygen == null) oxygen = FindAnyObjectByType<UnderPressure.Oxygen.OxygenStation>();
                if (torpedo == null) torpedo = FindAnyObjectByType<UnderPressure.Torpedo.TorpedoStation>();
            }
            bool burst = oxygen != null && oxygen.Exploded;
            bool sunk = torpedo != null && torpedo.Sunk;
            if (lossSeenAt < 0f)
            {
                // The victory already ended the run: a loss after it means nothing.
                if ((burst || sunk) && !EndingRun.Any && !OutroDirector.Playing)
                {
                    lossSeenAt = Time.unscaledTime;
                    cause = sunk ? DefeatStage.Cause.Torpedo : DefeatStage.Cause.Oxygen;
                    Pending = true;
                    Debug.Log($"[Defeat] run lost ({cause}): the film cuts in after the game's own {config.handover:F1} s");
                }
                return;
            }
            // The game's own blast or hit plays first (flash, sound, shake); the film cuts in as the flash dies.
            if (Time.unscaledTime - lossSeenAt >= config.handover)
                Begin(cause);
        }

        // ------------------------------------------------------------------ start

        void Begin(DefeatStage.Cause why)
        {
            cause = why;
            running = true;
            Pending = true;
            timeline = new IntroTimeline(new[]
            {
                config.lastMomentSeconds, config.sinkingSeconds, config.contactLostSeconds, config.noAnswerSeconds, config.cardSeconds,
            }, shared.skipFade);
            timeline.Ended += OnTimelineEnded;

            run.Begin(0.6f);   // the blast's tail fades under the film
            mainCam = run.MainCamera;

            var camGo = new GameObject("DefeatCamera");
            camGo.transform.SetParent(transform, false);
            cam = camGo.AddComponent<Camera>();
            float top = 0f;
            foreach (Camera c in Camera.allCameras) top = Mathf.Max(top, c.depth);
            cam.depth = top + 50f;
            cam.nearClipPlane = 0.03f;
            if (mainCam != null)
            {
                cam.clearFlags = mainCam.clearFlags;
                cam.backgroundColor = mainCam.backgroundColor;
                cam.farClipPlane = mainCam.farClipPlane;
            }
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.renderShadows = true;

            var stageGo = new GameObject("DefeatStage");
            stageGo.transform.SetParent(transform, false);
            stage = stageGo.AddComponent<DefeatStage>();
            // One film for both losses (user decision 2026-11-29): the torpedo's hits tear the oxygen cylinders too, so the
            // cabin's last moment is always the burst cylinders' steam and sparks.
            stage.Build(config, shared.dropletMaterial, DefeatStage.Cause.Oxygen);

            var screensGo = new GameObject("DefeatScreens");
            screensGo.transform.SetParent(transform, false);
            screens = screensGo.AddComponent<OutroScreens>();
            screens.Build(shared);
            track = screensGo.AddComponent<DefeatTrackScreen>();
            track.Build(config, shared.screenFont);

            audioFx = gameObject.AddComponent<DefeatAudio>();
            audioFx.Init(config);
            track.Typing += () =>
            {
                if (Time.unscaledTime < nextTick) return;
                nextTick = Time.unscaledTime + 0.05f;
                audioFx.Tick();
            };
            track.SweepPassed += () => audioFx.Ping();

            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 0f;
            voice.volume = config.voiceVolume;
            UnderPressure.Settings.AudioLevels.Route(voice, UnderPressure.Settings.AudioChannel.Voice);
            voicePlayed = new bool[config.voiceLines != null ? config.voiceLines.Length : 0];

            agents.AddRange(EndingRun.SpawnStandIns(shared, "DefeatAgent", out helmLook, out sonarLook));

            StartShot(ShotId.LastMoment);
            if (Application.isEditor && config.editorStartShot > 0 && config.editorStartShot < timeline.ShotCount)
            {
                int s = timeline.Advance(timeline.ShotStart(config.editorStartShot) + 0.001f);
                if (s >= 0) StartShot((ShotId)s);
                for (int i = 0; i < voicePlayed.Length; i++)
                    voicePlayed[i] = config.voiceLines[i] != null && config.voiceLines[i].shot < config.editorStartShot;
            }
            Debug.Log($"[Defeat] the boat is lost ({cause}): defeat ending playing");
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
                float need = Mathf.Max(0.1f, shared.skipHoldSeconds);
                screens.SetSkipProgress(skipHeld / need);
                screens.SetSkipHint(Mathf.Max(Mathf.InverseLerp(1f, 2f, timeline.Time), skipHeld > 0f ? 1f : 0f) * (1f - timeline.SkipProgress));
                bool instant = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame
                                              || kb.numpadEnterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame);
                if ((instant || skipHeld >= need) && !timeline.Skipping)
                {
                    Debug.Log($"[Defeat] skipped to the card at {timeline.Time:F1} s");
                    timeline.Skip();
                }
            }
            else
                screens.SetSkipHint(0f);

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            run.Tick(dt);
            if (finished)
            {
                cardTime += dt;   // the card stays a few seconds, then both players go to the main menu (it exists now)
                screens.SetCard(1f, cardTime);
                UnderPressure.Menu.GameFlow.EndingCard(cardTime, cause == DefeatStage.Cause.Torpedo
                    ? UnderPressure.Menu.ReturnReason.Sunk : UnderPressure.Menu.ReturnReason.OxygenBurst);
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
            cardTime = timeline.Skipping || timeline.Shot != (int)ShotId.Card ? 0f : timeline.ShotTime;
            audioFx.Silence();
            if (voice != null) voice.Stop();
            screens.SetSubtitle("", 0f);
            screens.SetFade(0f);
            screens.SetLetterbox(0f);
            screens.SetCard(1f, cardTime);
            // Same clean-up as the card shot (a skip lands here from any shot): nothing renders under the card.
            CardCleanUp();
            Debug.Log("[Defeat] defeat over: the PROJECT SILENT card stays on screen");
        }

        void CardCleanUp()
        {
            stage.EndLastMoment();
            stage.EndSinking();
            stage.ShowRadioLamp(false);
            stage.HideNearRadio(false);
            track.Show(false);
            SetAgents(false);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0;
        }

        // ------------------------------------------------------------------ shots

        void StartShot(ShotId s)
        {
            screens.SetLetterbox(s == ShotId.Card || s == ShotId.ContactLost ? 0f : 1f);
            SetAgents(s == ShotId.LastMoment);
            cam.cullingMask = s == ShotId.ContactLost || s == ShotId.Card ? 0 : ~0;
            switch (s)
            {
                case ShotId.LastMoment:
                    cam.fieldOfView = 37.8f;   // 35 mm
                    // The lamps die (the power-cut sequence, here only), the red alarm takes over.
                    var power = FindAnyObjectByType<UnderPressure.Power.ShipPower>();
                    if (power != null) power.PlayCut();
                    stage.StartLastMoment();
                    audioFx.SetBeds(0.6f, 0.55f, 0f, true);
                    audioFx.SetAlarmPitch(1f);
                    break;
                case ShotId.Sinking:
                    stage.EndLastMoment();
                    stage.StartSinking();
                    cam.fieldOfView = 37.8f;
                    audioFx.SetBeds(0.85f, 0.22f, 0f);
                    audioFx.SetAlarmPitch(0.72f);   // heard from outside, through the water
                    break;
                case ShotId.ContactLost:
                    stage.EndSinking();
                    track.Show(true);
                    audioFx.SetBeds(0.12f, 0f, 0f, true);
                    break;
                case ShotId.NoAnswer:
                    track.Show(false);
                    stage.ShowRadioLamp(true);
                    stage.HideNearRadio(true);
                    cam.fieldOfView = 27f;     // 50 mm
                    audioFx.SetBeds(0.18f, 0f, 0.32f, true);
                    squelchOpened = squelchClosed = false;
                    break;
                case ShotId.Card:
                    CardCleanUp();
                    audioFx.SetBeds(0f, 0f, 0.12f);   // the static's tail carries into the card, then silence
                    break;
            }
        }

        void UpdateShot(ShotId s, float t, float len)
        {
            switch (s)
            {
                case ShotId.LastMoment: LastMoment(t); break;
                case ShotId.Sinking: Sinking(t); break;
                case ShotId.ContactLost: track.UpdateScreen(t); break;
                case ShotId.NoAnswer: NoAnswer(t, len); break;
                case ShotId.Card: Card(t, len); break;
            }
            screens.SetFade(0f);
        }

        bool Cue(string key, float t, float at)
        {
            if (t < at || cued.Contains(key)) return false;
            cued.Add(key);
            return true;
        }

        // Shot 1 (0–5 s, 35 mm from aft, the victory's comrades framing): the blast's shake settles, the lamps die,
        // the alarm turns; both men turn toward the burst cylinders or the leaking hull.
        void LastMoment(float t)
        {
            float shake = 0.045f * Mathf.Exp(-t * 1.1f);
            Vector3 jitter = new Vector3(Mathf.PerlinNoise(t * 9f, 1f) - 0.5f, Mathf.PerlinNoise(1f, t * 9f) - 0.5f, 0f) * 2f * shake;
            Vector3 pos = new Vector3(0.38f, 1.58f, -1.25f) + jitter;
            Vector3 look = new Vector3(-0.18f, 1.32f, 3.4f);
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos) * Quaternion.Euler(0f, 0f, jitter.x * 40f));
            stage.UpdateLastMoment(t);
            Vector3 focus = new Vector3(1.6f, 1.4f, 1.6f);   // the burst cylinders
            float turn = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 1.4f, t));
            if (helmLook != null) { helmLook.target = focus; helmLook.weight = 0.8f * turn; }
            if (sonarLook != null) { sonarLook.target = focus; sonarLook.weight = 0.9f * turn; }
            if (Cue("lm0", t, 0.05f)) audioFx.Groan();
            if (Cue("lm1", t, 0.15f)) audioFx.Hiss();
            if (Cue("lm2", t, 0.6f)) audioFx.Strain();
            if (Cue("lm3", t, 1.5f)) audioFx.Rivet();
            if (Cue("lm4", t, 2.6f)) audioFx.Strain();
            if (Cue("lm5", t, 3.4f)) audioFx.Rivet();
            if (Cue("lm6", t, 4.1f)) audioFx.Groan();
        }

        // Shot 2 (5–12 s, 35 mm outside in the dark water): the camera holds its place and the boat sinks past it
        // (the camera rises at the sink speed and tilts after the hull); the floodlights die, the air leaves.
        void Sinking(float t)
        {
            Bounds h = stage.Hull;
            float rise = config.sinkSpeed * t;
            // Ahead of the bow and a little to starboard, inside the canyon's corridor (its walls stand ~7 m off the
            // hull), so the dying floodlights shine past the lens.
            Vector3 pos = new Vector3(h.center.x + 3.2f, h.center.y - 0.8f + rise, h.max.z + 7f);
            Vector3 look = new Vector3(h.center.x, h.center.y - 0.3f, h.center.z);
            Quaternion rot = Quaternion.LookRotation(look - pos) * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.5f) * 1.2f);
            cam.transform.SetPositionAndRotation(pos + Vector3.up * Mathf.Sin(t * 0.8f) * 0.05f, rot);
            stage.UpdateSinking(t);
            if (Cue("s0", t, 0.3f)) audioFx.Boom();
            if (Cue("s1", t, 1.6f)) audioFx.Groan();
            if (Cue("s2", t, 3.0f)) audioFx.Strain();
            if (Cue("s3", t, 4.4f)) audioFx.Screech();
            if (Cue("s4", t, 5.9f)) audioFx.Groan();
        }

        // Shot 4 (19–26.5 s, 50 mm on the radio in the dark cabin): the call lamp, the handler's three calls, static.
        void NoAnswer(float t, float len)
        {
            Vector3 p = stage.RadioPoint;
            Vector3 pos = p + new Vector3(0.72f, 0.12f, 0.42f);
            Vector3 look = p + new Vector3(-0.05f, -0.05f, -0.12f);
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
            // The lamp is lit while he speaks, blinks slowly between calls, and goes out after the last one.
            bool speaking = voiceLine >= 0 && timeline.Time >= voiceStart && timeline.Time <= voiceEnds;
            float blink = Mathf.Repeat(t, 1.2f) < 0.55f ? 1f : 0.08f;
            float last = LastLineEnd();
            float after = last > 0f ? Mathf.InverseLerp(last + 0.3f, last + 0.9f, timeline.Time) : 0f;
            stage.SetRadioLamp((speaking ? 0.85f + 0.15f * Mathf.PerlinNoise(t * 20f, 0f) : blink) * (1f - after));
            if (after >= 1f) audioFx.SetBeds(0.12f, 0f, 0.18f);
        }

        void Card(float t, float len)
        {
            screens.SetCard(1f, t);
            audioFx.SetMaster(1f - Mathf.InverseLerp(len - 1.2f, len - 0.5f, t));
            if (Cue("card", t, len - 0.5f)) audioFx.Silence();
        }

        float LastLineEnd()
        {
            var lines = config.voiceLines;
            if (lines == null || lines.Length == 0) return -1f;
            float end = 0f;
            for (int i = 0; i < lines.Length; i++)
                if (lines[i] != null && lines[i].shot < timeline.ShotCount)
                    end = Mathf.Max(end, timeline.ShotStart(lines[i].shot) + lines[i].offset + LineLength(i));
            return end;
        }

        // ------------------------------------------------------------------ the radio (as the victory's)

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
                        Debug.Log($"[Defeat] radio line {l.id} has no recording yet: subtitle only");
                    voiceLine = i;
                    voiceStart = start;
                    voiceEnds = start + LineLength(i);
                }
                if (!squelchOpened && time >= first - 0.4f) { squelchOpened = true; audioFx.SquelchOn(); }
                if (squelchOpened && !squelchClosed && time >= last + 0.8f) { squelchClosed = true; audioFx.SquelchOff(); }
            }
            float a = 0f;
            string text = "";
            if (voiceLine >= 0 && shared.subtitles)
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

        void SetAgents(bool on)
        {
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
            if (stage != null) stage.Restore();
        }
    }
}
