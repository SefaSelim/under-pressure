using Mirror;
using UnderPressure.Player;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.SubmarineSystems;
using UnderPressure.Torpedo.Logic;
using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// Everything the counter-torpedo battle shows and plays outside the sonar scope (MAIN_GDD › Karşı torpido), on every
    /// peer: the helm's torpedo screen (READY / LOADING, dark without power), the red torpedo alarm lamps while an American
    /// torpedo is out, the sounds (<see cref="TorpedoSound"/>: launch, blips, homing pings that quicken as a torpedo
    /// closes, far booms, hull hits), the hull shake and lamp stutter of a hit, a warning under the crosshair, and the
    /// "BATTIK" end screen before the restart.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TorpedoPresenter : MonoBehaviour
    {
        public TorpedoStation station;
        public string screenName = "Screen_Torpedo";
        public string alarmRootName = "TorpedoAlarmLamps";
        public string joystickName = "Helm_Torpedo_Joystick";

        static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        static readonly int AlarmId = Animator.StringToHash("Alarm");

        Renderer screen;
        MaterialPropertyBlock block;
        Color emissionBase = Color.white;
        float screenPower = 1f;
        bool shownPowered = true;
        float warmAt = -10f;
        Animator alarm;
        bool alarmOn;
        TorpedoSound audioFx;
        SonarScopePresenter scope;
        HullImpactFeel feel;
        ShipPower shipPower;
        float nextPing;
        float sunkAt = -1f;
        Texture2D white;
        GUIStyle bigStyle, smallStyle;
        System.Collections.Generic.List<(float at, TorpedoSound.Cue cue, float vol)> delayed =
            new System.Collections.Generic.List<(float, TorpedoSound.Cue, float)>();
        readonly System.Collections.Generic.List<(float at, float dist01)> delayedBlasts =
            new System.Collections.Generic.List<(float, float)>();

        TorpedoConfig Cfg => station != null ? station.config : null;

        static Transform FindNamed(string n)
        {
            foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Include))
                if (t.name == n)
                    return t;
            return null;
        }

        void Start()
        {
            if (station == null)
                station = GetComponent<TorpedoStation>();
            scope = GetComponent<SonarScopePresenter>();
            TorpedoConfig cfg = Cfg;

            Transform st = FindNamed(screenName);
            screen = st != null ? st.GetComponent<Renderer>() : null;
            if (screen != null && screen.sharedMaterial != null && screen.sharedMaterial.HasProperty(EmissionColor))
                emissionBase = screen.sharedMaterial.GetColor(EmissionColor);
            block = new MaterialPropertyBlock();

            Transform ar = FindNamed(alarmRootName);
            alarm = ar != null ? ar.GetComponent<Animator>() : null;

            var drive = FindAnyObjectByType<SubmarineDrive>();
            feel = drive != null ? (drive.impactFeel != null ? drive.impactFeel : drive.GetComponent<HullImpactFeel>()) : null;
            shipPower = FindAnyObjectByType<ShipPower>();

            audioFx = gameObject.AddComponent<TorpedoSound>();
            Transform helm = FindNamed(joystickName);
            Transform scopeAt = scope != null ? scope.ScopeTransform : transform;
            audioFx.Init(scopeAt, helm != null ? helm : transform, cfg != null ? cfg.audioMinDistance : 1.5f,
                         cfg != null ? cfg.audioMaxDistance : 18f);
            if (scope != null)
                scope.SetAudio(audioFx);

            if (station != null)
                station.Fx += OnFx;
            if (screen == null) Debug.LogWarning($"[Torpedo] '{screenName}' not found: the helm torpedo screen stays as it is.", this);
            if (alarm == null) Debug.LogWarning($"[Torpedo] '{alarmRootName}' not found: no torpedo alarm lamps.", this);
        }

        void OnDestroy()
        {
            if (station != null)
                station.Fx -= OnFx;
            if (white != null)
                Destroy(white);
        }

        bool LocalHolds => station != null && NetworkClient.localPlayer != null && station.Holder == NetworkClient.localPlayer.netId;

        float DistanceToSub(Vector2 world)
        {
            Vector2 sp = station.WorldToScope(world);
            return sp.magnitude * station.Settings.screenRange;
        }

        void OnFx(TorpedoFx kind, Vector2 pos, int value)
        {
            float now = Time.unscaledTime;
            switch (kind)
            {
                case TorpedoFx.Fired:
                    audioFx.Play(TorpedoSound.Cue.Button);
                    audioFx.Play(TorpedoSound.Cue.Launch);
                    if (feel != null) feel.AddTrauma(0.22f);
                    break;
                case TorpedoFx.DryFire:
                    audioFx.Play(TorpedoSound.Cue.Button);
                    audioFx.Play(TorpedoSound.Cue.DryClick);
                    if (LocalHolds)
                        StationInteractor.Flash(station.Powered ? "TÜP DOLUYOR" : "ELEKTRİK YOK",
                            station.Powered ? $"%{Mathf.FloorToInt(station.LoadProgress * 100f)}" : "torpido ateşlenemez", 1.1f);
                    break;
                case TorpedoFx.Detonated:
                {
                    // by distance: near is loud and sharp, far is quiet, muffled, deep and comes a moment later
                    float d = DistanceToSub(pos);
                    float d01 = Mathf.Clamp01(d / Mathf.Max(1f, station.Settings.screenRange));
                    float delay = 0.05f + 0.35f * d01;
                    delayedBlasts.Add((now + delay, d01));
                    if (value > 0)
                        delayed.Add((now + delay + 0.25f, TorpedoSound.Cue.KillChirp, 1f));
                    if (feel != null) feel.AddTrauma(Mathf.Lerp(0.25f, 0.06f, Mathf.Clamp01(d / 100f)));
                    break;
                }
                case TorpedoFx.EnemyLaunched:
                    audioFx.Play(TorpedoSound.Cue.EnemyLaunch);
                    break;
                case TorpedoFx.HullHit:
                {
                    audioFx.Play(TorpedoSound.Cue.HullHit);
                    if (Audio.HullFeelAudio.Instance != null) Audio.HullFeelAudio.Instance.TorpedoHit(); // recorded hull
                    if (feel != null) feel.AddTrauma(1f);
                    if (shipPower != null) shipPower.PlayJolt(0.5f + 0.15f * value);
                    ViewKick.Add(-11f, Random.Range(-7f, 7f));
                    // no text on screen (user decision 2026-11-28): the shake, the blast and the lamps tell it
                    break;
                }
                case TorpedoFx.Sunk:
                    audioFx.Play(TorpedoSound.Cue.Sink);
                    if (Audio.HullFeelAudio.Instance != null) Audio.HullFeelAudio.Instance.Sink();
                    if (feel != null) feel.AddTrauma(1f);
                    ViewKick.Add(-14f, Random.Range(-9f, 9f));
                    sunkAt = now;
                    break;
                case TorpedoFx.WaveStarted:
                    audioFx.Play(TorpedoSound.Cue.WaveAlert);
                    break;
            }
        }

        bool shownTubeReady, seenTube;

        void Update()
        {
            if (station == null)
                return;
            float now = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;

            for (int i = delayed.Count - 1; i >= 0; i--)
                if (now >= delayed[i].at)
                {
                    audioFx.Play(delayed[i].cue, delayed[i].vol);
                    delayed.RemoveAt(i);
                }

            for (int i = delayedBlasts.Count - 1; i >= 0; i--)
                if (now >= delayedBlasts[i].at)
                {
                    audioFx.PlayBlast(delayedBlasts[i].dist01);
                    delayedBlasts.RemoveAt(i);
                }

            UpdateScreen(now, dt);
            // the tube has just loaded again: a small clack and beep at the helm (not at start, not while sunk)
            bool tubeReady = station.TubeReady && !station.Sunk;
            if (tubeReady && !shownTubeReady && seenTube) audioFx.Play(TorpedoSound.Cue.Loaded);
            shownTubeReady = tubeReady;
            seenTube = true;
            UpdateAlarm();
            UpdateHoming(now);
            if (station.Sunk && sunkAt < 0f)
                sunkAt = now;   // a late joiner during the sinking
        }

        void UpdateScreen(float now, float dt)
        {
            if (screen == null)
                return;
            TorpedoConfig cfg = Cfg;
            bool powered = station.Powered;
            if (powered != shownPowered)
            {
                shownPowered = powered;
                if (powered) warmAt = now;
            }
            // off: collapses in 0.12 s; on: warms with a stutter over 0.6 s
            if (!powered)
                screenPower = Mathf.MoveTowards(screenPower, 0f, dt / 0.12f);
            else
            {
                float w = Mathf.Clamp01((now - warmAt) / 0.6f);
                screenPower = w >= 1f ? 1f : w * (Mathf.PerlinNoise(now * 30f, 0.3f) > 0.45f ? 1f : 0.3f);
            }

            Texture2D tex = null;
            float k = 1f;
            if (cfg != null)
            {
                if (station.Sunk) tex = cfg.screenEmpty;
                else if (station.TubeReady) tex = cfg.screenReady;
                else
                {
                    tex = cfg.screenLoading;
                    Texture2D[] frames = cfg.screenLoadingFrames;
                    if (frames != null && frames.Length > 0)
                    {
                        int f = Mathf.Clamp(Mathf.FloorToInt(station.LoadProgress * (frames.Length - 1)), 0, frames.Length - 1);
                        if (frames[f] != null) tex = frames[f];
                    }
                    k = 0.78f + 0.22f * (Mathf.Sin(now * Mathf.PI * 4f) > 0f ? 1f : 0f);   // amber blink while loading
                }
            }
            screen.GetPropertyBlock(block);
            if (tex != null) block.SetTexture(EmissionMap, tex);
            float e = (cfg != null ? cfg.screenEmission : 1f) * screenPower * k;
            block.SetColor(EmissionColor, emissionBase * e);
            screen.SetPropertyBlock(block);
        }

        void UpdateAlarm()
        {
            bool on = station.AnyEnemyTorpedo && !station.Sunk;
            if (alarm == null || on == alarmOn)
                return;
            alarmOn = on;
            alarm.SetBool(AlarmId, on);
        }

        void UpdateHoming(float now)
        {
            // the nearest incoming torpedo's ping, faster as it closes (heard everywhere, louder at the sonar)
            float best = float.MaxValue;
            double t = NetworkTime.time;
            foreach (TorpedoContactNet c in station.Contacts)
            {
                if (c.Kind != ContactKind.EnemyTorpedo) continue;
                best = Mathf.Min(best, DistanceToSub(c.PositionAt(t)));
            }
            // frozen threats (sonar closed or no power) do not ping: nothing is coming closer
            if (best == float.MaxValue || station.Sunk || !station.SonarLive)
            {
                nextPing = 0f;
                return;
            }
            float close = 1f - Mathf.Clamp01(best / 110f);
            float interval = Mathf.Lerp(1.5f, 0.16f, close * close);
            if (nextPing <= 0f) nextPing = now + 0.3f;
            if (now >= nextPing)
            {
                audioFx.Play(TorpedoSound.Cue.HomingPing, 0.5f + 0.5f * close);
                nextPing = now + interval;
            }
        }

        // ------------------------------------------------------------ the end screen

        void OnGUI()
        {
            if (station == null || !station.Sunk || sunkAt < 0f)
                return;
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            TorpedoConfig cfg = Cfg;
            float t = Time.unscaledTime - sunkAt;
            var full = new Rect(0f, 0f, Screen.width, Screen.height);
            GUI.depth = -1000;

            // frame 0: a hard white-red flash; then the dark closes in, blue-black like deep water
            float flashA = Mathf.Clamp01(1f - t / 0.3f) * 0.85f;
            float darkA = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 2.2f, t));
            GUI.color = new Color(0f, 0.01f, 0.03f, darkA);
            GUI.DrawTexture(full, white);
            if (flashA > 0f)
            {
                GUI.color = new Color(1f, 0.85f, 0.75f, flashA);
                GUI.DrawTexture(full, white);
            }

            float textA = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.4f, 2.2f, t));
            if (textA > 0f)
            {
                GUI.color = Color.white;
                EnsureStyles(cfg);
                float scale = Mathf.Max(1f, Screen.height / 1080f);
                bigStyle.fontSize = Mathf.RoundToInt(104 * scale);
                smallStyle.fontSize = Mathf.RoundToInt(30 * scale);
                float cy = Screen.height * 0.42f;
                // the title arrives a little large and sinks into place
                float settle = 1f + 0.08f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.4f, 2.4f, t)));
                float drop = 14f * scale * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.4f, 3.5f, t));
                Matrix4x4 keep = GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(settle, settle), new Vector2(Screen.width * 0.5f, cy));
                Label(new Rect(0f, cy - 60f * scale + drop, Screen.width, 120f * scale), "BATTIK", bigStyle,
                      new Color(1f, 0.2f, 0.12f, textA), scale);
                GUI.matrix = keep;
                Label(new Rect(0f, cy + 66f * scale, Screen.width, 40f * scale), "denizaltı torpidolandı", smallStyle,
                      new Color(1f, 0.85f, 0.8f, 0.85f * textA), scale);
                float total = cfg != null ? cfg.restartSeconds : 6f;
                int left = Mathf.Max(0, Mathf.CeilToInt(total - (float)(NetworkTime.time - station.SunkAt)));
                Label(new Rect(0f, cy + 112f * scale, Screen.width, 40f * scale),
                      left > 0 ? $"oyun yeniden başlıyor…  {left}" : "oyun yeniden başlıyor…", smallStyle,
                      new Color(1f, 1f, 1f, 0.6f * textA), scale);
            }
            GUI.color = Color.white;
        }

        void Label(Rect r, string text, GUIStyle style, Color c, float scale)
        {
            // centred from the measured width (a centred style was drawn left-aligned in some captures, like the
            // periscope hint)
            style.alignment = TextAnchor.MiddleLeft;
            float wText = style.CalcSize(new GUIContent(text)).x;
            r = new Rect(r.x + (r.width - wText) * 0.5f, r.y, wText + 4f, r.height);
            style.normal.textColor = new Color(0f, 0f, 0f, 0.75f * c.a);
            GUI.Label(new Rect(r.x + 3f * scale, r.y + 3f * scale, r.width, r.height), text, style);
            style.normal.textColor = c;
            GUI.Label(r, text, style);
        }

        void EnsureStyles(TorpedoConfig cfg)
        {
            if (bigStyle != null)
                return;
            bigStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            if (cfg != null && cfg.endFont != null)
                bigStyle.font = cfg.endFont;
            smallStyle = new GUIStyle(bigStyle) { fontStyle = FontStyle.Normal };
        }
    }
}
