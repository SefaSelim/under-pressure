using System.Collections.Generic;
using Mirror;
using TMPro;
using UnderPressure.Torpedo.Logic;
using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// Draws the counter-torpedo battle on the American sonar's contact CRT (MAIN_GDD › Karşı torpido), on every peer:
    /// a bow-up 360° scope whose sweep makes the American submarines and torpedoes glow, the large crosshair the helm's
    /// joystick moves (its ring is the blast radius; corner brackets close and pulse over a target; the ring fills like a
    /// gauge while the tube reloads), the tube load bar, the four hull blocks, blasts and hits. Labels in VT323.
    /// </summary>
    /// <remarks>
    /// The picture is one quad with <c>UnderPressure/CRT_Sonar_Contacts</c>, placed over
    /// <c>Listening_Contact_CRT_Phosphor_Glass</c> and parented to <c>Listening_Contact_CRT_Display_Layers</c>, so the
    /// radio presenter's existing on/off (shown only while the sonar is unlocked and powered) shows and hides it. The old
    /// placeholder layers (contacts, sweep, arcs) are switched off. Screen axes (SYSTEM_MAP): the player's right is the
    /// layers' local −X, up is local +Z.
    /// </remarks>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-10)]   // builds the scope before TorpedoPresenter places its sound there
    public sealed class SonarScopePresenter : MonoBehaviour
    {
        public TorpedoStation station;
        public string layersName = "Listening_Contact_CRT_Display_Layers";
        public string glassName = "Listening_Contact_CRT_Phosphor_Glass";
        [Tooltip("Scope radius as a share of the screen height (the shader's _ScopeR).")]
        [Range(0.2f, 0.5f)] public float scopeRadius = 0.43f;

        const int MaxContacts = 16, MaxBlasts = 4;
        static readonly int IdTime = Shader.PropertyToID("_ScopeTime"), IdSweep = Shader.PropertyToID("_Sweep"),
            IdAim = Shader.PropertyToID("_AimState"), IdTube = Shader.PropertyToID("_TubeState"),
            IdHull = Shader.PropertyToID("_HullState"), IdCount = Shader.PropertyToID("_ContactCount"),
            IdC = Shader.PropertyToID("_C"), IdHitDir = Shader.PropertyToID("_HitDir"), IdCD = Shader.PropertyToID("_CD"), IdB = Shader.PropertyToID("_B");

        Transform layers;
        GameObject quad;
        Material mat;
        Mesh mesh;
        readonly Vector4[] c = new Vector4[MaxContacts], cd = new Vector4[MaxContacts], bl = new Vector4[MaxBlasts];
        readonly Dictionary<ushort, float> litAt = new Dictionary<ushort, float>();
        readonly Dictionary<ushort, float> firstSeen = new Dictionary<ushort, float>();
        readonly HashSet<ushort> seen = new HashSet<ushort>();
        readonly List<ushort> stale = new List<ushort>();
        struct Blast { public Vector2 world; public float at; public bool kill; }
        readonly Blast[] blasts = new Blast[MaxBlasts];
        int nextBlast;

        float sweep, prevSweep;
        Vector2 aimShown;
        float lockShown, hitFlash, dryFlash, sink, power;
        Vector2 hitWorld;
        float hitAt = -100f;
        bool wasVisible;
        TextMeshPro tubeLabel, tubeState, hullLabel, hullState, topLabel;
        TorpedoSound audioFx;
        int shownLoad = -1, shownLeft = -1, shownThreats = -1;
        bool shownReady, shownPowered = true;

        /// <summary>Lock-on 0…1 (a contact inside the crosshair), for the presenter's sounds.</summary>
        public float Lock => lockShown;
        public bool Visible => quad != null && quad.activeInHierarchy;
        public Transform ScopeTransform
        {
            get
            {
                if (quad == null && enabled) { if (station == null) station = GetComponent<TorpedoStation>(); Build(); }
                return quad != null ? quad.transform : transform;
            }
        }

        TorpedoConfig Cfg => station != null ? station.config : null;

        public void SetAudio(TorpedoSound a) => audioFx = a;

        void Start()
        {
            if (station == null)
                station = GetComponent<TorpedoStation>();
            if (quad == null) Build();
            if (station != null)
                station.Fx += OnFx;
            for (int i = 0; i < MaxBlasts; i++)
                blasts[i].at = -100f;
        }

        void OnDestroy()
        {
            if (station != null)
                station.Fx -= OnFx;
            if (mat != null)
                Destroy(mat);
            if (mesh != null)
                Destroy(mesh);
        }

        static Transform FindNamed(string n)
        {
            foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Include))
                if (t.name == n)
                    return t;
            return null;
        }

        void Build()
        {
            layers = FindNamed(layersName);
            Transform glass = FindNamed(glassName);
            TorpedoConfig cfg = Cfg;
            if (layers == null || glass == null || cfg == null || cfg.scopeShader == null)
            {
                Debug.LogError($"[Torpedo] sonar scope not built: layers {(layers != null)}, glass {(glass != null)}, " +
                               $"config {(cfg != null)}, shader {(cfg != null && cfg.scopeShader != null)}.", this);
                enabled = false;
                return;
            }

            // the old placeholder picture goes dark
            foreach (Renderer r in layers.GetComponentsInChildren<Renderer>(true))
                r.enabled = false;

            Vector3 right = layers.TransformDirection(Vector3.left);
            Vector3 up = layers.TransformDirection(Vector3.forward);
            Vector3 normal = Vector3.Cross(up, right).normalized;   // out of the screen, towards the viewer
            Renderer gr = glass.GetComponent<Renderer>();
            Bounds gb = gr != null ? gr.bounds : new Bounds(glass.position, new Vector3(0.02f, 0.34f, 0.6f));
            // the glass's world box measured along the screen axes
            Vector3 e = gb.extents;
            float w = 2f * (Mathf.Abs(right.x) * e.x + Mathf.Abs(right.y) * e.y + Mathf.Abs(right.z) * e.z);
            float h = 2f * (Mathf.Abs(up.x) * e.x + Mathf.Abs(up.y) * e.y + Mathf.Abs(up.z) * e.z);
            float depth = Mathf.Abs(normal.x) * e.x + Mathf.Abs(normal.y) * e.y + Mathf.Abs(normal.z) * e.z;
            // the viewer is on the cabin side: make the normal point at the middle of the boat
            Vector3 toCabin = new Vector3(-gb.center.x, 0f, 0f);
            if (Vector3.Dot(normal, toCabin) < 0f)
                normal = -normal;
            w *= 0.96f;
            h *= 0.95f;

            quad = new GameObject("Sonar_Scope_Picture");
            quad.transform.SetParent(layers, false);
            quad.transform.position = gb.center + normal * (depth + cfg.scopeLift);
            // +Z into the screen: a viewer looking along +Z sees local +X to the right and +Y up
            quad.transform.rotation = Quaternion.LookRotation(-normal, up);
            mesh = new Mesh { name = "SonarScopeQuad" };
            mesh.vertices = new[]
            {
                new Vector3(-w * 0.5f, -h * 0.5f, 0f), new Vector3(w * 0.5f, -h * 0.5f, 0f),
                new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(-w * 0.5f, h * 0.5f, 0f)
            };
            mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            mesh.triangles = new[] { 0, 3, 2, 0, 2, 1 };   // clockwise as the viewer sees it
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            quad.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = quad.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mat = new Material(cfg.scopeShader) { name = "SonarScope (runtime)" };
            mat.SetColor("_Phosphor", cfg.phosphor);
            mat.SetColor("_PhosphorDim", cfg.phosphorDim);
            mat.SetColor("_Back", cfg.backColor);
            mat.SetColor("_Warn", cfg.warnColor);
            mat.SetFloat("_Brightness", cfg.scopeBrightness);
            mat.SetFloat("_Aspect", w / Mathf.Max(0.01f, h));
            mat.SetFloat("_ScopeR", scopeRadius);
            Shader.SetGlobalVectorArray(IdC, c);   // fixes the array size (16) on first set
            Shader.SetGlobalVectorArray(IdCD, cd);
            Shader.SetGlobalVectorArray(IdB, bl);
            mr.sharedMaterial = mat;

            // labels (world-space TMP, in front of the picture)
            float side = (scopeRadius + 0.07f + 0.12f) * h;
            tubeLabel = Label("TÜP", new Vector2(-side, 0.36f * h), 0.055f * h * 10f, cfg);
            tubeState = Label("HAZIR", new Vector2(-side, -0.37f * h), 0.05f * h * 10f, cfg);
            hullLabel = Label("KORPUS", new Vector2(side, 0.36f * h), 0.055f * h * 10f, cfg);
            hullState = Label("4/4", new Vector2(side, -0.37f * h), 0.05f * h * 10f, cfg);
            topLabel = Label("", new Vector2(-0.5f * w + 0.025f, 0.42f * h), 0.045f * h * 10f, cfg, TextAlignmentOptions.Left);
            Debug.Log($"[Torpedo] sonar scope built on {layers.name}: {w:F3} × {h:F3} m.");
        }

        TextMeshPro Label(string text, Vector2 at, float size, TorpedoConfig cfg, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = new GameObject("ScopeLabel_" + text);
            go.transform.SetParent(quad.transform, false);
            go.transform.localPosition = new Vector3(at.x, at.y, -0.0006f);   // a hair in front of the picture
            go.transform.localRotation = Quaternion.identity;
            var t = go.AddComponent<TextMeshPro>();
            if (cfg.scopeFont != null) t.font = cfg.scopeFont;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = cfg.phosphor;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.rectTransform.sizeDelta = new Vector2(0.12f, 0.03f);
            t.rectTransform.pivot = align == TextAlignmentOptions.Left ? new Vector2(0f, 0.5f) : new Vector2(0.5f, 0.5f);
            return t;
        }

        void OnFx(TorpedoFx kind, Vector2 pos, int value)
        {
            float now = Time.unscaledTime;
            switch (kind)
            {
                case TorpedoFx.Detonated:
                    AddBlast(pos, value > 0);
                    break;
                case TorpedoFx.HullHit:
                    hitFlash = 1f;
                    hitWorld = pos;   // where the torpedo struck: the scope shows which side it came from
                    hitAt = Time.unscaledTime;
                    break;
                case TorpedoFx.DryFire:
                    dryFlash = 1f;
                    break;
                case TorpedoFx.Sunk:
                    hitFlash = 1f;
                    break;
            }
            _ = now;
        }

        void AddBlast(Vector2 world, bool kill)
        {
            blasts[nextBlast] = new Blast { world = world, at = Time.unscaledTime, kill = kill };
            nextBlast = (nextBlast + 1) % MaxBlasts;
        }

        void Update()
        {
            if (mat == null || station == null)
                return;
            TorpedoConfig cfg = Cfg;
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            bool visible = quad.activeInHierarchy;
            if (visible && !wasVisible)
                power = 0f;   // the tube warms up: a line opens into the picture
            wasVisible = visible;
            power = Mathf.MoveTowards(power, 1f, dt / 0.5f);

            prevSweep = sweep;
            float period = cfg != null ? cfg.sweepSeconds : 2.4f;
            sweep = Mathf.Repeat(sweep + dt * Mathf.PI * 2f / period, Mathf.PI * 2f);
            TorpedoSettings s = station.Settings;
            float afterglow = cfg != null ? cfg.afterglowSeconds : 2.2f;
            double netNow = NetworkTime.time;

            // contacts
            int n = 0;
            seen.Clear();
            float ringR = s.blastRadius / Mathf.Max(1f, s.screenRange);
            aimShown = Vector2.Lerp(aimShown, station.Aim, 1f - Mathf.Exp(-20f * dt));
            bool lockOn = false;
            foreach (TorpedoContactNet net in station.Contacts)
            {
                if (n >= MaxContacts)
                    break;
                Vector2 wp = net.PositionAt(netNow);
                Vector2 sp = station.WorldToScope(wp);
                Vector2 vel = new Vector2(net.vx, net.vz);
                Vector2 dir = vel.sqrMagnitude > 0.01f ? station.WorldToScope(wp + vel.normalized * 10f) - sp : -sp;
                dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector2.up;
                seen.Add(net.id);
                float glow;
                if (net.Kind == ContactKind.OwnTorpedo)
                    glow = 1f;
                else
                {
                    if (!litAt.TryGetValue(net.id, out float lit))
                        lit = -100f;
                    if (sp.magnitude <= 1.05f && SweptOver(sp))
                    {
                        lit = now;
                        if (audioFx != null && visible)
                            audioFx.Play(net.Kind == ContactKind.EnemyTorpedo ? TorpedoSound.Cue.BlipHot : TorpedoSound.Cue.Blip);
                    }
                    litAt[net.id] = lit;
                    float floor = net.Kind == ContactKind.EnemyTorpedo ? 0.8f : 0.55f;   // a threat never fades out between sweeps
                    glow = Mathf.Max(floor, Mathf.Exp(-(now - lit) / afterglow));
                    if ((sp - aimShown).magnitude <= ringR * 1.05f)
                        lockOn = true;
                }
                if (!firstSeen.TryGetValue(net.id, out float seenAt)) { seenAt = now; firstSeen[net.id] = now; }
                Vector2 tgt = net.Kind == ContactKind.OwnTorpedo ? station.WorldToScope(new Vector2(net.tx, net.tz))
                                                                 : new Vector2(now - seenAt, 0f);
                c[n] = new Vector4(sp.x, sp.y, net.kind, glow);
                cd[n] = new Vector4(dir.x, dir.y, tgt.x, tgt.y);
                n++;
            }
            stale.Clear();
            foreach (ushort id in firstSeen.Keys) if (!seen.Contains(id)) stale.Add(id);
            foreach (ushort id in stale) { litAt.Remove(id); firstSeen.Remove(id); }

            // blasts
            for (int i = 0; i < MaxBlasts; i++)
            {
                float age = now - blasts[i].at;
                if (age > 2.5f) { bl[i] = new Vector4(0, 0, -1, 0); continue; }
                Vector2 sp = station.WorldToScope(blasts[i].world);
                bl[i] = new Vector4(sp.x, sp.y, age, blasts[i].kill ? 1f : 0f);
            }

            lockShown = Mathf.Lerp(lockShown, lockOn ? 1f : 0f, 1f - Mathf.Exp(-(lockOn ? 14f : 8f) * dt));
            hitFlash *= Mathf.Exp(-2.2f * dt);
            dryFlash *= Mathf.Exp(-6f * dt);
            if (station.Sunk) sink = Mathf.MoveTowards(sink, 1f, dt / 2.5f);

            float load = station.LoadProgress;
            bool ready = station.TubeReady && station.Powered;
            Shader.SetGlobalFloat(IdTime, now);
            Shader.SetGlobalFloat(IdSweep, sweep);
            Shader.SetGlobalVector(IdAim, new Vector4(aimShown.x, aimShown.y, ringR, lockShown));
            Shader.SetGlobalVector(IdTube, new Vector4(load, ready ? 1f : 0f, dryFlash, power));
            Shader.SetGlobalVector(IdHull, new Vector4(station.Hits, s.hullMax, hitFlash, sink));
            Shader.SetGlobalFloat(IdCount, n);
            Shader.SetGlobalVectorArray(IdC, c);
            Shader.SetGlobalVectorArray(IdCD, cd);
            Shader.SetGlobalVectorArray(IdB, bl);
            Vector2 hd = station.WorldToScope(hitWorld);
            Shader.SetGlobalVector(IdHitDir, now - hitAt < 3f && hd.sqrMagnitude > 1e-8f
                ? new Vector4(hd.normalized.x, hd.normalized.y, now - hitAt, 0f) : new Vector4(0f, 1f, -1f, 0f));

            // labels
            float la = Mathf.Clamp01(power * 2f - 1f) * (1f - sink);
            Color ph = cfg != null ? cfg.phosphor : Color.green;
            Color warn = cfg != null ? cfg.warnColor : Color.red;
            if (tubeState != null)
            {
                int loadPct = Mathf.FloorToInt(load * 100f);
                if (loadPct != shownLoad || ready != shownReady || station.Powered != shownPowered)
                {
                    // texts are rebuilt only when their value changes (no per-frame strings)
                    shownLoad = loadPct; shownReady = ready; shownPowered = station.Powered;
                    tubeState.text = ready ? "HAZIR" : (station.Powered ? "%" + loadPct.ToString("00") : "---");
                }
                tubeState.color = Fade(ph, la * (ready ? 1f : 0.7f));
                tubeLabel.color = Fade(ph, la * 0.85f);
                int left = Mathf.Max(0, s.hullMax - station.Hits);
                if (left != shownLeft) { shownLeft = left; hullState.text = left + "/" + s.hullMax; }
                hullState.color = Fade(left <= 1 ? warn : ph, la);
                hullLabel.color = Fade(ph, la * 0.85f);
                int threats = 0;
                foreach (TorpedoContactNet net in station.Contacts) if (net.Kind != ContactKind.OwnTorpedo) threats++;
                if (threats != shownThreats) { shownThreats = threats; topLabel.text = threats > 0 ? "TEMAS " + threats : "TEMAS YOK"; }
                topLabel.color = Fade(threats > 0 && station.AnyEnemyTorpedo ? warn : ph,
                                      la * (threats > 0 ? 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(now * 4f)) : 0.45f));
            }
        }

        static Color Fade(Color c0, float a) => new Color(c0.r, c0.g, c0.b, Mathf.Clamp01(a));

        /// <summary>True when the sweep passed the contact's bearing this frame (clockwise from the bow).</summary>
        bool SweptOver(Vector2 sp)
        {
            float a = Mathf.Repeat(Mathf.Atan2(sp.x, sp.y), Mathf.PI * 2f);
            float from = prevSweep, to = sweep;
            if (to < from) return a > from || a <= to;   // wrapped past the bow
            return a > from && a <= to;
        }
    }
}
