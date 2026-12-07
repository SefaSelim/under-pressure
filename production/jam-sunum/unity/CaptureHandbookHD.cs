// Presentation copy of Assets/Models/CrewManual/Source~/CaptureHandbook.cs: same shots at 1280x800 into Temp/handbook_hd (the game handbook GIFs are not touched).
// Records the handbook's in-game animations (MAIN_GDD: Mürettebat el kitabı), one shot per page: it drives the real
// stations and renders them from a standing player's side. The steering wheel keeps its own CaptureSteering.cs.
// Run in PLAY MODE on the host, after the intro and the tutorial are over (the cabin is lit):
//   unity command script run --project-path . --file "Assets/Models/CrewManual/Source~/CaptureHandbook.cs" --entry CaptureHandbook.Start
// To record only some shots, list their names in Temp/handbook_capture/only.txt (space separated). Shots run in the
// order below (the contact screen and the torpedo need the sonar that "mors" opens). Writes
// Temp/handbook_capture/<shot>/frame_NN.png and shot.tsv (frame, caption, marker x, marker y, bar), then done.txt;
// stop Play Mode afterwards and run make_handbook_gifs.py. It only reads and moves play-mode state: nothing is saved.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Oxygen;
using UnderPressure.Periscope;
using UnderPressure.Power;
using UnderPressure.Power.Logic;
using UnderPressure.Radio;
using UnderPressure.Radio.Logic;
using UnderPressure.Settings;
using UnderPressure.SubmarineSystems;
using UnderPressure.Torpedo;
using UnderPressure.Torpedo.Logic;
using UnderPressure.Tutorial;
using UnderPressure.Wire;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public static class CaptureHandbookHD
{
    const int Width = 1280, Height = 800;
    const string Root = "Temp/handbook_hd";

    sealed class Shot
    {
        public string name;
        public int frames = 36;
        public float interval = 0.15f;      // game seconds between frames
        public int playMs = 120;            // GIF time per frame
        public float settle = 0.6f;         // wait after Begin
        public float fov = 40f;
        public Action begin = () => { };
        public Action<int> step = _ => { };
        public Action end = () => { };
        public Func<(Vector3 position, Quaternion rotation)> view;
        public string caption = "";
        public Func<Vector3?> marker = () => null;
        public float bar = -1f;             // 0..1: a hold bar under the marker
    }

    // ------------------------------------------------------------------ helpers

    static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();
    static Transform Named(string n) => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(t => t.name == n);

    static Vector3 Centre(string n)
    {
        Transform t = Named(n);
        if (t == null) { Debug.LogWarning("[Capture] not found: " + n); return Vector3.zero; }
        var rs = t.GetComponentsInChildren<Renderer>().Where(r => !(r is ParticleSystemRenderer)).ToArray();
        if (rs.Length == 0) return t.position;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b.center;
    }

    static Func<(Vector3, Quaternion)> Look(Vector3 at, Vector3 offset) => () => (at + offset, Quaternion.LookRotation(-offset));

    static FieldInfo Field(object o, string n) => o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
    static T Get<T>(object o, string n) => (T)Field(o, n).GetValue(o);
    static void Set(object o, string n, object v) => Field(o, n).SetValue(o, v);
    static void Call(object o, string n, params object[] a) =>
        o.GetType().GetMethod(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Invoke(o, a);

    static void Teleport(float x, float z)
    {
        var p = NetworkClient.localPlayer;
        if (p == null) return;
        var cc = p.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        p.transform.position = new Vector3(x, p.transform.position.y, z);
        Physics.SyncTransforms();
        if (cc != null) cc.enabled = true;
    }

    static float Ease(float k) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k));

    // ------------------------------------------------------------------ shots

    static List<Shot> Shots()
    {
        var drive = Find<SubmarineDrive>();
        var radio = Find<RadioSonarStation>();
        var torpedo = Find<TorpedoStation>();
        var fuse = Find<PowerFuseStation>();
        var wire = Find<WireCabinetStation>();
        var oxygen = Find<OxygenStation>();
        var periscope = Find<PeriscopeStation>();
        var talker = Find<TutorialRadio>();
        var tutorial = Find<TutorialDirector>();
        var list = new List<Shot>();

        // --- the two helm levers
        Shot Lever(string name, HelmControlId id, string basePart, string armPart, float[] keys, string[] words)
        {
            var s = new Shot { name = name, frames = 36, fov = 30f };
            s.view = Look(Centre(basePart) + new Vector3(0f, 0.02f, 0f), new Vector3(-0.04f, 0.40f, -0.64f));
            s.begin = () => { Teleport(-0.5f, 2.2f); drive.engineHeld = false; };
            s.step = f =>
            {
                float p = f / 36f * (keys.Length - 1);
                int i = Mathf.Min((int)p, keys.Length - 2);
                float k = Ease((p - i - 0.15f) / 0.5f);
                float v = Mathf.Lerp(keys[i], keys[i + 1], k);
                drive.SetPreview(id, true, v);
                if (id == HelmControlId.Speed) drive.speedNotch = Mathf.RoundToInt(v); else drive.noseTarget = v;
                s.caption = words[i];
            };
            s.marker = () => Named(armPart) != null ? Centre(armPart) : (Vector3?)null;
            s.end = () =>
            {
                drive.SetPreview(id, false, 0f);
                if (id == HelmControlId.Speed) drive.speedNotch = 0; else drive.noseTarget = 0f;
            };
            return s;
        }
        list.Add(Lever("hiz", HelmControlId.Speed, "Lever_SKOR_Base", "Lever_SKOR_Arm", new[] { 2f, 3f, 1f, 0f, 2f },
            new[] { "İLERİ İT: HIZLAN", "GERİ ÇEK: YAVAŞLA", "EN GERİDE: DUR", "İLERİ İT: HIZLAN" }));
        list.Add(Lever("derinlik", HelmControlId.Nose, "Lever_DIFF_Base", "Lever_DIFF_Arm", new[] { 0f, 1f, 0f, -1f, 0f },
            new[] { "İLERİ: BURUN AŞAĞI", "ORTA: DÜZ", "GERİ: BURUN YUKARI", "ORTA: DÜZ" }));

        // --- helm sonar map and compass lamps
        {
            var s = new Shot { name = "pusula", frames = 40, interval = 0.22f, playMs = 200, fov = 34f, settle = 3f };
            s.view = Look(Centre("Helm_Sonar_Screen"), new Vector3(0f, 0.43f, -0.52f));
            float start = 0f;
            s.begin = () => { Teleport(-0.5f, 2.2f); drive.engineHeld = true; start = Get<float>(drive, "simHeading"); };
            s.step = f =>
            {
                float heading = f < 13 ? 0f : f < 27 ? -70f : 180f;
                Set(drive, "simHeading", heading);
                drive.heading = heading;
                s.caption = f < 13 ? "YEŞİL K: DOĞRU" : f < 27 ? "SARI D: SAĞA DÖN" : "KIRMIZI G: TERS";
            };
            s.end = () => { Set(drive, "simHeading", start); drive.heading = start; };
            list.Add(s);
        }

        // --- radio tuning
        {
            var s = new Shot { name = "frekans", frames = 40, interval = 0.16f, playMs = 140, fov = 46f, settle = 4f };
            s.view = Look(new Vector3(-1.40f, 1.08f, 1.98f), new Vector3(0.98f, 0.34f, 0f));
            string at = null;
            int whole = 0, frac = 0, dir = 1, fromWhole = 0, fromFrac = 0;
            s.begin = () =>
            {
                Teleport(-0.2f, 0.9f);
                radio.ServerForceRotate();   // the book must not give away the game's first code word
                whole = Get<int>(radio, "targetWhole"); frac = Get<int>(radio, "targetFrac"); dir = Get<byte>(radio, "targetDir");
                fromWhole = radio.DisplayKnob(0); fromFrac = radio.DisplayKnob(1);
            };
            s.step = f =>
            {
                if (f >= 2 && f <= 12)
                {
                    int want = Mathf.RoundToInt(Mathf.Lerp(fromWhole, whole, Ease((f - 2) / 10f)));
                    radio.TurnKnob(0, want - radio.DisplayKnob(0)); at = "Radio_Knob_Left_Pivot"; s.caption = "SOL DÜĞME: TAM SAYI";
                }
                else if (f >= 14 && f <= 24)
                {
                    int want = Mathf.RoundToInt(Mathf.Lerp(fromFrac, frac, Ease((f - 14) / 10f)));
                    radio.TurnKnob(1, want - radio.DisplayKnob(1)); at = "Radio_Knob_Right_Pivot"; s.caption = "SAĞ DÜĞME: KÜSURAT";
                }
                else if (f == 28)
                {
                    radio.PressDirection((RadioDirection)dir);
                    at = "Radio_Dir_" + (RadioDirection)dir + "_Pivot"; s.caption = "YÖN TUŞUNA BAS";
                }
                else if (f == 32) { at = null; s.caption = "MORS SİNYALİ GELDİ"; }
            };
            s.marker = () => at != null ? Centre(at) : (Vector3?)null;
            list.Add(s);
        }

        // --- Morse code typed into the sonar
        {
            var s = new Shot { name = "mors", frames = 40, interval = 0.2f, playMs = 170, fov = 50f };
            s.view = Look(new Vector3(-1.38f, 1.02f, 1.38f), new Vector3(0.98f, 0.4f, 0f));
            string at = null, word = "";
            s.begin = () => { Teleport(-0.2f, 0.2f); word = radio.ServerWord() ?? ""; };
            s.step = f =>
            {
                int letter = (f - 14) / 5;
                if (f < 14) s.caption = "SİNYALİ ÇÖZ";
                else if (letter < word.Length && (f - 14) % 5 == 0)
                {
                    radio.TypeLetter(word[letter]); at = "Keyboard_Key_" + word[letter] + "_Pivot"; s.caption = "KELİMEYİ YAZ";
                }
                else if (f == 14 + word.Length * 5 + 1) { radio.Submit(); at = "Keyboard_Key_Enter_Pivot"; s.caption = "GİR"; }
                else if (f == 14 + word.Length * 5 + 6) { at = null; s.caption = "SONAR AÇILDI"; }
            };
            s.marker = () => at != null ? Centre(at) : (Vector3?)null;
            list.Add(s);
        }

        // --- contact screen: a wave arrives, the crosshair moves onto it, fire
        {
            var s = new Shot { name = "temas", frames = 40, interval = 0.3f, playMs = 190, fov = 34f, settle = 2.5f };
            s.view = () =>
            {
                Transform q = Named("Sonar_Scope_Picture");
                return (q.position - q.forward * 0.78f, Quaternion.LookRotation(q.forward, q.up));
            };
            // The nearest American submarine, in the sonar's own plane (metres, our boat at the origin).
            Vector2 Target() => torpedo.Contacts.Where(c => c.Kind == ContactKind.EnemySub)
                .Select(c => c.PositionAt(NetworkTime.time)).OrderBy(v => v.sqrMagnitude).FirstOrDefault();
            Vector2 from = Vector2.zero;
            s.begin = () => { Teleport(1.0f, 2.9f); drive.engineHeld = true; torpedo.ServerForceWave(); torpedo.RequestGrab(); };
            s.step = f =>
            {
                if (f < 5) { from = torpedo.Aim; s.caption = "AMERİKAN DENİZALTISI"; }
                else if (f < 15)
                {
                    Vector2 want = Vector2.Lerp(from, Target(), Ease((f - 5) / 9f));
                    torpedo.SendStick((Target() - torpedo.Aim).normalized * 0.4f);
                    torpedo.ServerBattle.SetAim(new Vec2(want.x, want.y)); s.caption = "NİŞANGÂHI ÜSTÜNE GETİR";
                }
                else if (f == 15) { torpedo.SendStick(Vector2.zero); Vector2 t = Target(); torpedo.ServerBattle.SetAim(new Vec2(t.x, t.y)); }
                else if (f == 17) { torpedo.RequestFire(); s.interval = 0.42f; s.caption = "ATEŞ!"; }
                else if (f == 32) s.caption = "HALKANIN İÇİ YOK OLUR";
            };
            s.end = () => { torpedo.SendStick(Vector2.zero); torpedo.RequestRelease(); };
            list.Add(s);
        }

        // --- torpedo joystick, button and screen
        {
            var s = new Shot { name = "torpido", frames = 36, interval = 0.16f, playMs = 140, fov = 42f, settle = 4.5f };
            s.view = Look(new Vector3(1.14f, 1.11f, 4.08f), new Vector3(-0.1f, 0.46f, -0.66f));
            string at = "Helm_Torpedo_Joystick";
            s.begin = () => { Teleport(1.0f, 2.9f); torpedo.RequestGrab(); };
            s.step = f =>
            {
                if (f < 20)
                {
                    float a = f / 20f * Mathf.PI * 2f;
                    torpedo.SendStick(new Vector2(Mathf.Sin(a), Mathf.Sin(a * 2f) * 0.7f)); s.caption = "SOL TIK BASILI: NİŞAN";
                    at = null;
                }
                else if (f == 20) { torpedo.SendStick(Vector2.zero); torpedo.RequestRelease(); s.caption = "BIRAK"; }
                else if (f == 24) { torpedo.RequestFire(); s.caption = "PUSK: ATEŞ"; at = "button"; }
            };
            s.marker = () =>
            {
                var b = Find<TorpedoFireButton>();
                return at == "button" && b != null ? b.GetComponentInChildren<Collider>().bounds.center : (Vector3?)null;
            };
            s.end = () => torpedo.RequestRelease();
            list.Add(s);
        }

        // --- fuse box
        {
            var s = new Shot { name = "sigorta", frames = 40, interval = 0.2f, playMs = 170, fov = 46f };
            s.view = Look(new Vector3(1.33f, 1.55f, -4.28f), new Vector3(-0.12f, 0.02f, 1.3f));
            string at = null;
            s.begin = () => { Teleport(-0.4f, -3.0f); };
            s.step = f =>
            {
                if (f == 1) { fuse.ServerForceOutage(); s.caption = "ELEKTRİK KESİLDİ"; }
                else if (f == 11) { fuse.ServerSetDoor(true); s.caption = "KAPAĞI AÇ"; at = "Fuse_Door_Pivot"; }
                else if (f == 17) { s.caption = "RENK + SAYI = SİGORTA"; at = null; }
                else if (f == 27 && FuseCode.TryParse(fuse.ServerCode, out FuseCode code))
                {
                    at = "Fuse_Switch_" + fuse.ServerCode.Trim() + "_Lever";
                    fuse.ServerFlip(code.Index); s.caption = "ŞALTERİ İNDİR";
                }
                else if (f == 33) { s.caption = "IŞIKLAR GELDİ"; at = null; }
            };
            s.marker = () => at != null && Named(at) != null ? Centre(at) : (Vector3?)null;
            s.end = () => fuse.ServerSetDoor(false);
            list.Add(s);
        }

        // --- helm wire cabinet
        {
            var s = new Shot { name = "kablo", frames = 40, interval = 0.22f, playMs = 180, fov = 46f };
            s.view = Look(new Vector3(0.28f, 0.52f, 3.9f), new Vector3(0.02f, 0.62f, -0.96f));
            s.begin = () => { Teleport(-0.6f, 2.4f); };
            s.step = f =>
            {
                if (f == 1) { wire.ServerForceFault(); s.caption = "ARIZA: YANAN IŞIĞA BAK"; }
                else if (f >= 10 && f <= 31 && (f - 10) % 7 == 0)
                {
                    int cable = (f - 10) / 7;
                    wire.ServerInsert(cable, wire.ServerCorrectSocket(cable));
                    s.caption = "KARTTAKİ YUVAYA TAK";
                }
                else if (f == 35) s.caption = "LAMBA YEŞİL: TAMAM";
            };
            list.Add(s);
        }

        // --- oxygen: pressure climbs, both pumps vent it
        {
            var s = new Shot { name = "oksijen", frames = 40, interval = 0.22f, playMs = 170, fov = 52f };
            s.view = Look(new Vector3(1.74f, 1.12f, 1.62f), new Vector3(-1.55f, 0.28f, 0f));
            s.begin = () => { Teleport(0.4f, 0.6f); oxygen.ServerSetPressure(45f); };
            s.step = f =>
            {
                if (f < 18) { oxygen.ServerSetPressure(Mathf.Lerp(45f, 93f, f / 17f)); s.caption = "BASINÇ DOLUYOR"; }
                else if (f == 19)
                {
                    OxygenStation.DevPartner = true;
                    oxygen.RequestPress(0); oxygen.RequestPress(1); s.caption = "İKİ KOLU BİRLİKTE BASILI TUT";
                }
                else if (f == 37) s.caption = "BASINÇ DÜŞTÜ";
            };
            s.end = () => { oxygen.RequestRelease(0); oxygen.RequestRelease(1); OxygenStation.DevPartner = false; oxygen.ServerSetPressure(10f); };
            list.Add(s);
        }

        // --- periscope: it comes down, then the player's own view while turning
        {
            var s = new Shot { name = "periskop", frames = 40, interval = 0.18f, playMs = 150, fov = 50f };
            var presenter = Find<PeriscopePresenter>();
            s.view = () =>
            {
                Transform anchor = Named("Periscope_Camera_Anchor");
                var outside = new Vector3(0f, 1.78f, -2.0f);
                var from = new Vector3(1.2f, -0.12f, 1.05f);
                return _periscopeInside ? (anchor.position, anchor.rotation) : (outside + from, Quaternion.LookRotation(-from));
            };
            s.begin = () => { _periscopeInside = false; Teleport(0f, -1.0f); };
            s.step = f =>
            {
                if (f == 3) { periscope.ServerTryUse(NetworkClient.localPlayer.netId); s.caption = "E: İNDİR VE BAK"; }
                _periscopeInside = f >= 14;
                if (f >= 14) { Set(presenter, "localYaw", 180f + (f - 14) * 5.5f); s.caption = "FARE: ÇEVİR  ·  E: BIRAK"; }
            };
            s.end = () => { _periscopeInside = false; periscope.ServerRelease(); };
            list.Add(s);
        }

        // --- the talking radio
        {
            var s = new Shot { name = "telsiz", frames = 40, interval = 0.09f, playMs = 90, fov = 27f, settle = 1.6f };
            var focus = Centre("TwoWayRadio_Screen") + new Vector3(0f, -0.06f, 0.07f);
            s.view = Look(focus, new Vector3(0.95f, 0.25f, 0.08f));
            s.begin = () =>
            {
                Teleport(0.3f, -2.4f);
                var cfg = tutorial.config;
                talker.Say(cfg.lines[cfg.LineIndex("TUT_R0")].clip, cfg.clickClip, cfg.staticClip, cfg.voiceVolume, cfg.staticVolume);
            };
            s.step = f => s.caption = "TELSİZ KONUŞUYOR";
            s.end = () => talker.Silence();
            list.Add(s);
        }

        // --- moving around the cabin
        {
            var s = new Shot { name = "kamara", frames = 40, interval = 0.12f, playMs = 140, fov = 62f };
            Vector3 eye = new Vector3(0f, 1.6f, -3.0f);
            float zoom = 62f;
            s.view = () => (eye, Quaternion.Euler(8f, 0f, 0f));
            s.begin = () => { Teleport(1.0f, -3.4f); };
            s.step = f =>
            {
                if (f < 12) { eye.z = -3.0f + f * 0.12f; s.caption = "W A S D: YÜRÜ"; }
                else if (f < 20) { eye.z = -1.68f + (f - 12) * 0.28f; s.caption = "SHIFT: KOŞ"; }
                else if (f < 29) { eye.y = 1.6f - 0.7f * Ease(f < 25 ? (f - 20) / 4f : (29 - f) / 4f); s.caption = "CTRL: ÇÖMEL"; }
                else { eye.y = 1.6f; zoom = Mathf.Lerp(62f, 28f, Ease((f - 29) / 6f)); s.fov = zoom; s.caption = "SAĞ TIK: YAKINLAŞTIR"; }
            };
            list.Add(s);
        }

        // --- the volume wheels and the exit wheel on the aft hatch (posed without touching the saved volumes)
        var wheels = Object.FindObjectsByType<VolumeHandwheel>().OrderBy(w => (int)w.channel).ToArray();
        void Turn(CabinHandwheel w, float degrees) => Call(w, "SetAngle", degrees);
        {
            var s = new Shot { name = "ses", frames = 36, interval = 0.12f, playMs = 120, fov = 44f };
            s.view = Look(new Vector3(0f, 1.07f, -4.1f), new Vector3(0f, 0.26f, 1.45f));
            VolumeHandwheel now = null;
            s.begin = () => { Teleport(-1.0f, -3.0f); foreach (var w in wheels) w.enabled = false; };
            s.step = f =>
            {
                int i = Mathf.Min(f / 12, wheels.Length - 1);
                now = wheels[i];
                float k = Mathf.Sin((f % 12) / 12f * Mathf.PI);
                Turn(now, -AudioLevels.Get(now.channel) * now.fullTurn - 120f * k);
                s.caption = now.label;
            };
            s.marker = () => now != null ? Centre(now.wheelName.Length > 0 ? now.wheelName : now.name) : (Vector3?)null;
            s.end = () => { foreach (var w in wheels) { Turn(w, -AudioLevels.Get(w.channel) * w.fullTurn); w.enabled = true; } };
            list.Add(s);
        }
        {
            var s = new Shot { name = "cikis", frames = 36, interval = 0.1f, playMs = 100, fov = 42f };
            s.view = Look(new Vector3(0f, 1.08f, -4.05f), new Vector3(0.12f, 0.22f, 1.1f));
            var exit = Find<ExitHandwheel>();
            s.begin = () => { Teleport(-1.0f, -3.0f); exit.enabled = false; };
            s.step = f =>
            {
                float p = Mathf.Clamp01((f - 4) / 25f);
                Turn(exit, exit.turnDegrees * (p * p * (3f - 2f * p) * 0.35f + p * 0.65f));
                s.bar = f < 4 ? -1f : p;
                s.caption = f < 4 ? "ÇARKA BAK" : p < 1f ? "SOL TIK BASILI TUT" : "OYUN KAPANIR";
            };
            s.marker = () => Centre("Aft_Hatch_Handwheel_Pivot");
            s.end = () => { Turn(exit, 0f); exit.enabled = true; };
            list.Add(s);
        }
        return list;
    }

    static bool _periscopeInside;

    // ------------------------------------------------------------------ runner

    public static string Start()
    {
        if (!EditorApplication.isPlaying) return "NOT PLAYING";
        var tutorial = Find<TutorialDirector>();
        if (tutorial != null && !tutorial.finished) return "the tutorial is still running: wait or skip it";
        MandatoryEventDirector.Held = true;

        Directory.CreateDirectory(Root);
        string onlyFile = Root + "/only.txt";
        var only = File.Exists(onlyFile) ? File.ReadAllText(onlyFile).Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries) : null;
        if (File.Exists(Root + "/done.txt")) File.Delete(Root + "/done.txt");
        var queue = new Queue<Shot>(Shots().Where(s => only == null || only.Length == 0 || only.Contains(s.name)));
        int total = queue.Count;

        var go = new GameObject("HandbookCaptureCameraHD") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>();
        cam.CopyFrom(Camera.main);
        cam.GetUniversalAdditionalCameraData().renderPostProcessing =
            Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing;
        cam.enabled = false;
        cam.nearClipPlane = 0.05f;
        var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = target;
        var shot2d = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        var log = new List<string>();

        Shot shot = null;
        int frame = 0;
        float next = 0f;
        bool stepped = false;
        string dir = null;
        var rows = new List<string>();
        var inv = CultureInfo.InvariantCulture;

        void Finish()
        {
            EditorApplication.update -= Tick;
            cam.targetTexture = null;
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(shot2d);
            File.WriteAllText(Root + "/done.txt", string.Join("\n", log));
        }

        void Tick()
        {
            if (!EditorApplication.isPlaying) { log.Add("stopped"); Finish(); return; }
            EditorApplication.QueuePlayerLoopUpdate();
            try
            {
                if (shot == null)
                {
                    if (queue.Count == 0) { Finish(); return; }
                    shot = queue.Dequeue();
                    dir = Root + "/" + shot.name;
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                    Directory.CreateDirectory(dir);
                    rows.Clear();
                    frame = 0; stepped = false;
                    shot.begin();
                    next = Time.time + shot.settle;
                    return;
                }
                if (Time.time < next) return;
                if (!stepped)
                {
                    shot.step(frame);
                    stepped = true;
                    next = Time.time + shot.interval;
                    return;
                }
                var (position, rotation) = shot.view();
                cam.transform.SetPositionAndRotation(position, rotation);
                cam.fieldOfView = shot.fov;
                var player = NetworkClient.localPlayer;
                var hidden = player != null ? player.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray() : new Renderer[0];
                foreach (var r in hidden) r.enabled = false;
                cam.Render();
                foreach (var r in hidden) r.enabled = true;
                var previous = RenderTexture.active;
                RenderTexture.active = target;
                shot2d.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                shot2d.Apply();
                RenderTexture.active = previous;
                File.WriteAllBytes($"{dir}/frame_{frame:00}.png", shot2d.EncodeToPNG());
                float mx = -1f, my = -1f;
                Vector3? m = shot.marker();
                if (m.HasValue)
                {
                    Vector3 v = cam.WorldToViewportPoint(m.Value);
                    if (v.z > 0f) { mx = v.x; my = 1f - v.y; }
                }
                rows.Add(string.Join("\t", frame.ToString(), shot.caption, mx.ToString("F4", inv), my.ToString("F4", inv), shot.bar.ToString("F3", inv)));
                frame++;
                stepped = false;
                if (frame >= shot.frames)
                {
                    shot.end();
                    File.WriteAllText(dir + "/shot.tsv", shot.playMs + "\n" + string.Join("\n", rows));
                    log.Add(shot.name + " ok");
                    Debug.Log("[Capture] " + shot.name + " done");
                    shot = null;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                log.Add((shot != null ? shot.name : "?") + " FAILED at frame " + frame + ": " + e.GetBaseException().Message);
                try { shot?.end(); } catch { }
                shot = null;
            }
        }
        EditorApplication.update += Tick;
        return "recording " + total + " shots to " + Root;
    }
}
