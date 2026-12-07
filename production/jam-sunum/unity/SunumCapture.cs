// Presentation recorder (production/jam-sunum). Run in PLAY MODE through the Unity CLI:
//   unity command script run --file production/jam-sunum/unity/SunumCapture.cs --entry SunumCapture.Screen --args '["name",8,12]'
//   unity command script run --file ... --entry SunumCapture.Cam --args '["name",8,12,px,py,pz,pitch,yaw,fov]'
// Frames go to Temp/sunum/<name>/f_0000.png in real time (fps samples per second); Temp/sunum/<name>/done.txt at the end.
// Screen = the Game view as shown (overlay UI included). Cam = a copy of the main camera at a fixed pose, rendered to a
// texture (no overlay UI, the local player hidden). Reads and renders only: nothing in the scene is changed or saved.
using System.IO;
using System.Linq;
using Mirror;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class SunumCapture
{
    const string Root = "Temp/sunum";

    static string Prepare(string name)
    {
        string dir = Root + "/" + name;
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(dir);
        return dir;
    }

    public static string Screen(string name, float seconds, float fps)
    {
        if (!EditorApplication.isPlaying) return "NOT PLAYING";
        string dir = Prepare(name);
        float start = Time.realtimeSinceStartup, next = start;
        int n = 0;
        void Tick()
        {
            if (!EditorApplication.isPlaying || Time.realtimeSinceStartup - start > seconds)
            {
                EditorApplication.update -= Tick;
                File.WriteAllText(dir + "/done.txt", n + " frames");
                return;
            }
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.realtimeSinceStartup < next) return;
            next += 1f / fps;
            ScreenCapture.CaptureScreenshot(Path.GetFullPath($"{dir}/f_{n++:0000}.png"));
        }
        EditorApplication.update += Tick;
        return "recording screen " + name;
    }

    public static string Cam(string name, float seconds, float fps, float px, float py, float pz, float pitch, float yaw, float fov)
    {
        if (!EditorApplication.isPlaying) return "NOT PLAYING";
        string dir = Prepare(name);
        const int W = 1280, H = 720;
        var go = new GameObject("SunumCaptureCamera") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>();
        cam.CopyFrom(Camera.main);
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing;
        cam.enabled = false;
        cam.nearClipPlane = 0.05f;
        cam.fieldOfView = fov;
        go.transform.SetPositionAndRotation(new Vector3(px, py, pz), Quaternion.Euler(pitch, yaw, 0f));
        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
        float start = Time.realtimeSinceStartup, next = start;
        int n = 0;
        void Tick()
        {
            if (!EditorApplication.isPlaying || Time.realtimeSinceStartup - start > seconds)
            {
                EditorApplication.update -= Tick;
                cam.targetTexture = null;
                Object.DestroyImmediate(go); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
                File.WriteAllText(dir + "/done.txt", n + " frames");
                return;
            }
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.realtimeSinceStartup < next) return;
            next += 1f / fps;
            var player = NetworkClient.localPlayer;
            var hidden = player != null ? player.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray() : new Renderer[0];
            foreach (var r in hidden) r.enabled = false;
            cam.Render();
            foreach (var r in hidden) r.enabled = true;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes($"{dir}/f_{n++:0000}.png", tex.EncodeToPNG());
        }
        EditorApplication.update += Tick;
        return "recording camera " + name;
    }
}

public static class SunumSetup
{
    static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();
    static System.Reflection.FieldInfo F(object o, string n) => o.GetType().GetField(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

    // Hold the timed events and tune the radio to its target (the sonar unlocks once the word is typed: Unlock()).
    public static string Tune()
    {
        UnderPressure.Events.MandatoryEventDirector.Held = true;
        Find<UnderPressure.SubmarineSystems.SubmarineDrive>().engineHeld = true;
        Teleport(-0.2f, 0.9f, 270f);
        var radio = Find<UnderPressure.Radio.RadioSonarStation>();
        var t = radio.Target;
        int w = t.Whole, f = t.Frac;
        radio.TurnKnob(0, w - radio.DisplayKnob(0));
        radio.TurnKnob(1, f - radio.DisplayKnob(1));
        radio.PressDirection(t.Direction);
        return "state=" + radio.State + " tuned=" + radio.FrequencyTuned + " word=" + radio.ServerWord();
    }

    public static string Teleport(float x, float z, float yaw)
    {
        var p = Mirror.NetworkClient.localPlayer;
        var cc = p.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        p.transform.SetPositionAndRotation(new Vector3(x, p.transform.position.y, z), Quaternion.Euler(0f, yaw, 0f));
        Physics.SyncTransforms();
        if (cc != null) cc.enabled = true;
        return "at " + p.transform.position;
    }

    public static string Look(float pitch)
    {
        var m = Mirror.NetworkClient.localPlayer.GetComponent<UnderPressure.Player.PlayerMotor>();
        F(m, "localPitch").SetValue(m, pitch);
        return "pitch " + pitch;
    }

    public static string Unlock()
    {
        var radio = Find<UnderPressure.Radio.RadioSonarStation>();
        foreach (char c in radio.ServerWord() ?? "") radio.TypeLetter(c);
        radio.Submit();
        return "state=" + radio.State;
    }

    public static string State()
    {
        var radio = Find<UnderPressure.Radio.RadioSonarStation>();
        var tor = Find<UnderPressure.Torpedo.TorpedoStation>();
        var b = tor.ServerBattle;
        string cs = string.Join(" ", b.Contacts.Select(c => c.kind + "@" + c.pos.Length.ToString("F0")));
        return "radio=" + radio.State + " hits=" + b.Hits + " wave=" + b.WaveActive + " contacts: " + cs;
    }
}

public static class SunumTorpedo
{
    static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();

    // Camera pose in front of a named object, looking along its forward (the scope picture faces the player).
    public static string Pose(string objName, float back)
    {
        var q = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(t => t.name == objName);
        if (q == null) return "not found";
        Vector3 p = q.position - q.forward * back;
        Vector3 e = Quaternion.LookRotation(q.forward, q.up).eulerAngles;
        return $"{p.x:F3},{p.y:F3},{p.z:F3},{e.x:F2},{e.y:F2}";
    }

    // A wave with one American sub placed ahead at 'range' m that fires at once; our torpedo is fired by itself at
    // its torpedo when that torpedo comes within 'fireAt' m (aimed with lead).
    public static string Stage(float range, float bearing, float fireAt)
    {
        var tor = Find<UnderPressure.Torpedo.TorpedoStation>();
        var b = tor.ServerBattle;
        tor.ServerForceWave();
        var sub = b.Contacts.FirstOrDefault(c => c.kind == UnderPressure.Torpedo.Logic.ContactKind.EnemySub);
        if (sub == null) return "no sub";
        var subPos = UnderPressure.Torpedo.Logic.Vec2.Zero; float heading = 0f;
        sub.pos = subPos + UnderPressure.Torpedo.Logic.TorpedoMath.Dir(heading + bearing) * range;
        sub.nextFire = 0.5f;
        bool fired = false;
        float until = Time.realtimeSinceStartup + 60f;
        void Tick()
        {
            if (!EditorApplication.isPlaying || fired || Time.realtimeSinceStartup > until) { EditorApplication.update -= Tick; return; }
            var t = tor.Contacts.Where(c => c.Kind == UnderPressure.Torpedo.Logic.ContactKind.EnemyTorpedo)
                .Select(c => c.PositionAt(NetworkTime.time)).Where(v => v.magnitude < fireAt).ToList();
            if (t.Count == 0) return;
            Vector2 p = t[0];
            float lead = p.magnitude / b.s.ownSpeed;
            Vector2 aim = p * Mathf.Max(0f, 1f - b.s.enemyTorpedoSpeed * lead / p.magnitude);
            tor.ServerTestFire(aim);
            fired = true;
            EditorApplication.update -= Tick;
        }
        EditorApplication.update += Tick;
        return "staged; sub at " + range + " m";
    }

    // Our torpedo at every American contact left (clears the scope after a shot).
    public static string Clear()
    {
        var tor = Find<UnderPressure.Torpedo.TorpedoStation>();
        var b = tor.ServerBattle;
        b.GetType();
        foreach (var c in tor.Contacts.Where(c => c.Kind != UnderPressure.Torpedo.Logic.ContactKind.OwnTorpedo).ToList())
        {
            var typeField = typeof(UnderPressure.Torpedo.Logic.TorpedoBattle).GetField("reloadLeft", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var prop = typeof(UnderPressure.Torpedo.Logic.TorpedoBattle).GetProperty("ReloadLeft");
            prop.SetValue(b, 0f);
            tor.ServerTestFire(c.PositionAt(NetworkTime.time));
        }
        return "cleared";
    }
}

public static class SunumCoop
{
    static System.Collections.Generic.List<GameObject> made = new System.Collections.Generic.List<GameObject>();

    // The finale's two stand-ins (the game's own submariner) placed for a co-op still: x,z,yaw for each, and an
    // optional head look target for the second one. Clear() removes them. Play Mode objects only, nothing saved.
    public static string Place(float ax, float az, float ayaw, float bx, float bz, float byaw, float lookX, float lookY, float lookZ, float lookW)
    {
        Clear();
        var outro = Object.FindAnyObjectByType<UnderPressure.Intro.OutroDirector>();
        var list = UnderPressure.Intro.EndingRun.SpawnStandIns(outro.config, "SunumStandIn", out var helm, out var sonar);
        list[0].transform.SetPositionAndRotation(new Vector3(ax, 0f, az), Quaternion.Euler(0f, ayaw, 0f));
        list[1].transform.SetPositionAndRotation(new Vector3(bx, 0f, bz), Quaternion.Euler(0f, byaw, 0f));
        if (lookW > 0f) { sonar.target = new Vector3(lookX, lookY, lookZ); sonar.weight = lookW; }
        made.AddRange(list);
        return "placed " + list.Count + " at y=" + list[0].transform.position.y;
    }

    public static string Clear()
    {
        foreach (var g in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name.StartsWith("SunumStandIn")).Select(t => t.gameObject).ToList())
            Object.Destroy(g);
        made.Clear();
        return "cleared";
    }

    public static string Where(string contains)
    {
        return string.Join(" | ", Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude).Where(t => t.name.Contains(contains)).Take(12)
            .Select(t => t.name + " " + t.position.ToString("F2")));
    }
}

public static class SunumAlarm
{
    // The sub left on the scope fires again now; hull hits do no damage (tutorial switch), so a hit only shows and sounds.
    public static string Fire(bool harmless)
    {
        var tor = Object.FindAnyObjectByType<UnderPressure.Torpedo.TorpedoStation>();
        tor.TutorialNoDamage = harmless;
        var sub = tor.ServerBattle.Contacts.FirstOrDefault(c => c.kind == UnderPressure.Torpedo.Logic.ContactKind.EnemySub);
        if (sub == null) { tor.ServerForceWave(); sub = tor.ServerBattle.Contacts.FirstOrDefault(c => c.kind == UnderPressure.Torpedo.Logic.ContactKind.EnemySub); }
        sub.pos = UnderPressure.Torpedo.Logic.TorpedoMath.Dir(150f) * 30f;
        sub.nextFire = 0.2f;
        return "fired, harmless=" + harmless;
    }
}

public static class SunumPalette
{
    // Materials of everything inside the cabin box, weighted by renderer bounds area: name, base colour (sRGB 0-255), texture.
    public static string List()
    {
        var box = new Bounds(new Vector3(0f, 1.2f, 0f), new Vector3(4.6f, 3f, 10f));
        var acc = new System.Collections.Generic.Dictionary<Material, float>();
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
        {
            if (!box.Contains(r.bounds.center)) continue;
            var s = r.bounds.size; float area = s.x * s.y + s.y * s.z + s.x * s.z;
            foreach (var m in r.sharedMaterials) if (m != null) { acc.TryGetValue(m, out float a); acc[m] = a + area / r.sharedMaterials.Length; }
        }
        return string.Join("\n", acc.OrderByDescending(kv => kv.Value).Take(30).Select(kv =>
        {
            var m = kv.Key; Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color") ? m.color : Color.white);
            var tex = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null;
            Color32 c32 = c;
            return kv.Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "\t" + m.name + "\t" + c32.r + "," + c32.g + "," + c32.b + "\t" + (tex != null ? tex.name : "-");
        }));
    }
}

public static class SunumFast
{
    // Faster screen recorder: the Game view into a render texture, read back asynchronously, saved as JPG.
    // Frames may come out upside down on D3D (make_clip.py flips them with "flip").
    public static string Screen(string name, float seconds, float fps)
    {
        if (!EditorApplication.isPlaying) return "NOT PLAYING";
        string dir = Root(name);
        RenderTexture rt = null;
        float start = Time.realtimeSinceStartup, next = start;
        int n = 0, pending = 0;
        bool stop = false;
        void Tick()
        {
            if (!stop && (!EditorApplication.isPlaying || Time.realtimeSinceStartup - start > seconds)) stop = true;
            if (stop)
            {
                if (pending > 0 && EditorApplication.isPlaying) return;
                EditorApplication.update -= Tick;
                if (rt != null) Object.DestroyImmediate(rt);
                File.WriteAllText(dir + "/done.txt", n + " frames");
                return;
            }
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.realtimeSinceStartup < next) return;
            next += 1f / fps;
            int w = UnityEngine.Screen.width, h = UnityEngine.Screen.height;
            if (rt == null || rt.width != w || rt.height != h) { if (rt != null) Object.DestroyImmediate(rt); rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32); }
            ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
            int index = n++;
            pending++;
            UnityEngine.Rendering.AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32, req =>
            {
                pending--;
                if (req.hasError) return;
                var bytes = ImageConversion.EncodeNativeArrayToJPG(req.GetData<byte>(), UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, (uint)w, (uint)h, 0, 88);
                File.WriteAllBytes($"{dir}/f_{index:0000}.jpg", bytes.ToArray());
                bytes.Dispose();
            });
        }
        EditorApplication.update += Tick;
        return "recording fast " + name;
    }

    static string Root(string name)
    {
        string dir = "Temp/sunum/" + name;
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(dir);
        return dir;
    }

    public static string Outro() { UnderPressure.Intro.OutroDirector.PlayNow(); return "outro"; }
    public static string Defeat() { UnderPressure.Intro.DefeatDirector.PlayNow(true); return "defeat"; }
}

public static class SunumMenu
{
    public static string Call(string method, int arg)
    {
        var c = Object.FindAnyObjectByType<UnderPressure.Menu.MainMenuController>();
        var m = c.GetType().GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        var ps = m.GetParameters();
        object[] a = ps.Length == 0 ? null : ps.Length == 1 ? new object[] { arg } : new object[] { arg, false };
        m.Invoke(c, a);
        return method + " ok";
    }
}

public static class SunumPower
{
    // Power cut now; after 'fixAt' seconds the right fuse is flipped (door opened first), so the lights come back.
    public static string Run(float fixAt)
    {
        var fuse = Object.FindAnyObjectByType<UnderPressure.Power.PowerFuseStation>();
        fuse.ServerForceOutage();
        float t0 = Time.realtimeSinceStartup;
        bool opened = false, done = false;
        void Tick()
        {
            if (!EditorApplication.isPlaying || done) { EditorApplication.update -= Tick; return; }
            float t = Time.realtimeSinceStartup - t0;
            if (!opened && t > fixAt - 1.5f) { fuse.ServerSetDoor(true); opened = true; }
            if (t > fixAt && UnderPressure.Power.Logic.FuseCode.TryParse(fuse.ServerCode, out var code))
            {
                fuse.ServerFlip(code.Index); done = true;
                EditorApplication.update -= Tick;
            }
        }
        EditorApplication.update += Tick;
        return "outage, fix at " + fixAt + " s, code " + fuse.ServerCode;
    }

    public static string Close() { Object.FindAnyObjectByType<UnderPressure.Power.PowerFuseStation>().ServerSetDoor(false); return "closed"; }
}
