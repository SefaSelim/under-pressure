using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.UI
{
    /// <summary>
    /// Small "!" markers on the local player's screen over the part that needs the crew right now (MAIN_GDD › Arayüz ›
    /// Tehlike işaretleri, user 2026-11-29): the torpedo controls during a torpedo attack (yellow while the American
    /// torpedoes are far, red when one is close), the helm wire cabinet while its wires are faulted, the fuse box while
    /// the power is cut, the radio while the sonar is locked, the oxygen pumps when the pressure is high (yellow / red at
    /// the alarm levels). During the tutorial only the current lesson's places are marked (yellow).
    /// The mark is a dot matrix of small LED dots. Off screen it sits on the screen edge in its direction; looking toward it
    /// while coming closer makes it fade smoothly (near x looked-at), so it never covers the work. Purely local: reads synced state on every peer.
    /// </summary>
    public sealed class DangerMarkersHUD : MonoBehaviour
    {
        [Tooltip("Height of the dotted exclamation mark at 1080p, pixels.")]
        public float size = 66f;
        [Tooltip("Gap kept from the screen edge for a marker that is off screen, pixels at 1080p.")]
        public float edgeMargin = 70f;
        public Color yellow = new Color(1f, 0.81f, 0.19f, 1f);
        public Color red = new Color(1f, 0.25f, 0.18f, 1f);
        [Tooltip("An American torpedo closer than this share of the sonar range turns the torpedo marker red.")]
        [Range(0f, 1f)] public float torpedoRedShare = 0.45f;
        [Tooltip("Looking toward the marker, it starts to fade at this distance (metres)...")]
        public float fadeStart = 6f;
        [Tooltip("...and is faintest at this distance (the player is at the part).")]
        public float fadeEnd = 1.5f;
        [Range(0f, 1f)] public float nearAlpha = 0.04f;
        [Tooltip("Opacity when far away or not looked at (user, 2026-11-29: the mark hid what was behind it).")]
        [Range(0f, 1f)] public float farAlpha = 0.75f;
        [Tooltip("How far from the middle of the view still counts as looking at it (share of the screen height).")]
        [Range(0.05f, 0.6f)] public float lookRadius = 0.4f;

        struct Want { public Vector3 pos; public bool red; }

        sealed class Marker
        {
            public RectTransform rt;
            public RawImage shade, glow, bang;
            public CanvasGroup group;
            public float alpha = 1f;
            public float seed;
        }

        readonly List<Marker> pool = new List<Marker>();
        readonly List<Want> wants = new List<Want>();
        RectTransform root;
        Texture2D bangTex, glowTex;

        Torpedo.TorpedoStation torpedo;
        Wire.WireCabinetStation wires;
        Power.PowerFuseStation fuse;
        Radio.RadioSonarStation radio;
        Oxygen.OxygenStation oxygen;
        Tutorial.TutorialDirector tutorial;
        Transform torpedoAt, radioAt;
        float nextFind;
        int tutorialStepCached = -2;
        // The lesson's spotlight targets with their aim offsets (world, as the spotlight uses them): a pivot can sit far from
        // what it names (the Morse chart's pivot is on the floor), so the mark goes where the light aims.
        readonly List<(Transform t, Vector3 aim)> lessonTargets = new List<(Transform, Vector3)>();

        public static DangerMarkersHUD Create(Transform canvasRoot)
        {
            var go = new GameObject("DangerMarkers", typeof(RectTransform));
            go.transform.SetParent(canvasRoot, false);
            var hud = go.AddComponent<DangerMarkersHUD>();
            hud.Build();
            return hud;
        }

        void Build()
        {
            root = (RectTransform)transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            root.SetAsFirstSibling();   // under the crosshair, label and warning line
            bangTex = MakeDotBang();
            glowTex = MakeGlow(64);
        }

        void OnDestroy()
        {
            if (bangTex != null) Destroy(bangTex);
            if (glowTex != null) Destroy(glowTex);
        }

        // The exclamation mark as a dot matrix of soft round LED dots (user, 2026-11-29: "nokta nokta").
        static readonly string[] BangRows = { ".###.", ".###.", ".###.", ".###.", "..#..", "..#..", ".....", ".###.", ".###." };
        const int Cell = 14;

        static Texture2D MakeDotBang()
        {
            int cols = BangRows[0].Length, rows = BangRows.Length;
            int w = cols * Cell, h = rows * Cell;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "DangerDotBang" };
            var px = new Color32[w * h];
            const float radius = Cell * 0.43f;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int col = x / Cell, row = rows - 1 - y / Cell;   // texture rows run bottom-up
                    if (BangRows[row][col] != '#') continue;
                    float cx = col * Cell + Cell * 0.5f - 0.5f, cy = (y / Cell) * Cell + Cell * 0.5f - 0.5f;
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float core = Mathf.Clamp01(radius - d + 0.5f);
                    float halo = Mathf.Exp(-Mathf.Pow(d / (radius * 1.25f), 2f)) * 0.45f;
                    float a = Mathf.Max(core, halo);
                    byte v = (byte)Mathf.RoundToInt(255f * Mathf.Lerp(0.82f, 1f, core));   // bright centres
                    px[y * w + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(255f * a));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D MakeGlow(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "DangerGlow" };
            var px = new Color32[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Clamp01(Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Pow(1f - d, 2f)));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        Marker Get(int i)
        {
            while (pool.Count <= i)
            {
                var go = new GameObject("Danger_" + pool.Count, typeof(RectTransform));
                go.transform.SetParent(root, false);
                var m = new Marker { rt = (RectTransform)go.transform };
                m.group = go.AddComponent<CanvasGroup>();
                m.group.blocksRaycasts = false;
                m.group.interactable = false;
                m.rt.anchorMin = m.rt.anchorMax = Vector2.zero;
                m.rt.pivot = new Vector2(0.5f, 0.5f);
                // dark halo (readable on bright walls), coloured glow, then the dotted mark
                m.shade = Layer(go.transform, "Shade", glowTex, new Color(0f, 0f, 0f, 0.25f), 2.1f);
                m.glow = Layer(go.transform, "Glow", glowTex, Color.white, 1.7f);
                m.bang = Layer(go.transform, "Bang", bangTex, Color.white, 1f);
                m.seed = pool.Count * 1.7f;
                pool.Add(m);
            }
            return pool[i];
        }

        static RawImage Layer(Transform parent, string name, Texture tex, Color c, float scale)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<RawImage>();
            img.texture = tex;
            img.color = c;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localScale = Vector3.one * scale;
            return img;
        }

        void Find()
        {
            if (torpedo == null) torpedo = FindAnyObjectByType<Torpedo.TorpedoStation>();
            if (wires == null) wires = FindAnyObjectByType<Wire.WireCabinetStation>();
            if (fuse == null) fuse = FindAnyObjectByType<Power.PowerFuseStation>();
            if (radio == null) radio = FindAnyObjectByType<Radio.RadioSonarStation>();
            if (oxygen == null) oxygen = FindAnyObjectByType<Oxygen.OxygenStation>();
            if (tutorial == null) tutorial = FindAnyObjectByType<Tutorial.TutorialDirector>();
            if (torpedoAt == null) { GameObject g = GameObject.Find("Helm_Torpedo_Joystick"); if (g != null) torpedoAt = g.transform; }
            if (radioAt == null && radio != null) radioAt = radio.transform;
        }

        void Collect()
        {
            wants.Clear();
            if (!Menu.GameSettings.DangerMarkers)
                return;   // switched off in the main menu › Oynanış
            if (Time.unscaledTime >= nextFind)
            {
                nextFind = Time.unscaledTime + 2f;
                Find();
            }

            // The tutorial marks only its current lesson's places (the lesson forces its own faults; no double marks).
            if (tutorial != null && tutorial.active && !tutorial.finished)
            {
                if (tutorial.step != tutorialStepCached)
                {
                    tutorialStepCached = tutorial.step;
                    lessonTargets.Clear();
                    Tutorial.TutorialConfig.Step st = tutorial.CurrentStep;
                    if (st != null && st.spots != null)
                        foreach (Tutorial.TutorialConfig.Spot s in st.spots)
                        {
                            GameObject g = s != null && !string.IsNullOrEmpty(s.target) ? GameObject.Find(s.target) : null;
                            if (g != null) lessonTargets.Add((g.transform, s.aimOffset));
                        }
                }
                foreach ((Transform t, Vector3 aim) in lessonTargets)
                    if (t != null) wants.Add(new Want { pos = t.position + aim, red = false });
                return;
            }
            tutorialStepCached = -2;

            if (torpedo != null && !torpedo.Sunk && (torpedo.WaveActive || torpedo.AnyEnemyTorpedo))
            {
                float nearest = float.MaxValue;
                double now = Mirror.NetworkTime.time;
                foreach (Torpedo.TorpedoContactNet c in torpedo.Contacts)
                    if (c.Kind == Torpedo.Logic.ContactKind.EnemyTorpedo)
                        nearest = Mathf.Min(nearest, c.PositionAt(now).magnitude);   // our boat is the battle's origin
                bool close = nearest < torpedo.Settings.screenRange * torpedoRedShare;
                Transform at = torpedoAt != null ? torpedoAt : torpedo.transform;
                wants.Add(new Want { pos = at.position, red = close });
            }
            if (wires != null && wires.FaultActive)
                wants.Add(new Want { pos = wires.transform.position, red = true });   // the helm is locked until it is fixed
            if (fuse != null && !fuse.Powered)
                wants.Add(new Want { pos = fuse.transform.position, red = true });
            if (radio != null && radio.State != Radio.Logic.RadioModuleState.Unlocked)
                wants.Add(new Want { pos = radioAt.position, red = torpedo != null && torpedo.WaveActive });   // blind in an attack
            if (oxygen != null && !oxygen.Exploded && oxygen.HasConfig && oxygen.Pressure >= oxygen.AlarmYellow)
                wants.Add(new Want { pos = oxygen.transform.position, red = oxygen.Pressure >= oxygen.AlarmRed });
        }

        void LateUpdate()
        {
            Collect();
            Camera cam = Camera.main;
            int used = 0;
            if (cam != null)
            {
                float scale = root.rect.height / Mathf.Max(1f, Screen.height);   // screen pixels → canvas units
                Vector2 canvas = root.rect.size;
                float sz = size, margin = edgeMargin;
                float pulse = 1f + 0.08f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2.2f);
                foreach (Want w in wants)
                {
                    Vector3 sp = cam.WorldToScreenPoint(w.pos);
                    bool behind = sp.z < 0f;
                    Vector2 p = new Vector2(sp.x, sp.y) * scale;
                    if (behind) p = canvas - p;   // mirrored: it is behind the player
                    Vector2 centre = canvas * 0.5f;
                    bool onScreen = !behind && p.x >= margin && p.x <= canvas.x - margin && p.y >= margin && p.y <= canvas.y - margin;
                    if (!onScreen)
                    {
                        // push it out along its direction from the centre onto the edge rectangle
                        Vector2 d = p - centre;
                        if (behind && d.sqrMagnitude < 1f) d = Vector2.down;
                        float kx = d.x != 0f ? (centre.x - margin) / Mathf.Abs(d.x) : float.MaxValue;
                        float ky = d.y != 0f ? (centre.y - margin) / Mathf.Abs(d.y) : float.MaxValue;
                        p = centre + d * Mathf.Min(kx, ky);
                    }
                    // Closer and looked at = more see-through, so the mark never covers the work (user, 2026-11-29):
                    // how near x how directly the view points at it, eased each frame.
                    float dist = Vector3.Distance(cam.transform.position, w.pos);
                    float near = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fadeStart, fadeEnd, dist));
                    float look = onScreen ? Mathf.SmoothStep(0f, 1f, 1f - Mathf.Clamp01((p - centre).magnitude / (canvas.y * lookRadius))) : 0f;
                    float target = Mathf.Lerp(farAlpha, nearAlpha, near * look);

                    bool fresh = used >= pool.Count || !pool[used].rt.gameObject.activeSelf;
                    Marker m = Get(used++);
                    m.rt.gameObject.SetActive(true);
                    m.rt.anchoredPosition = p;
                    m.alpha = fresh ? target : Mathf.Lerp(m.alpha, target, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
                    float h = sz * (w.red ? pulse * 1.06f : 1f) * (onScreen ? 1f : 0.85f);
                    m.bang.rectTransform.sizeDelta = new Vector2(h * 5f / 9f, h);
                    m.glow.rectTransform.sizeDelta = new Vector2(h, h);
                    m.shade.rectTransform.sizeDelta = new Vector2(h, h);
                    Color c = w.red ? red : yellow;
                    // the LED dots shimmer a little, like a phosphor matrix
                    float shimmer = 0.9f + 0.1f * Mathf.PerlinNoise(m.seed, Time.unscaledTime * 6f);
                    m.bang.color = new Color(c.r, c.g, c.b, shimmer);
                    m.glow.color = new Color(c.r, c.g, c.b, w.red ? 0.26f * pulse : 0.17f);
                    m.group.alpha = m.alpha;
                }
            }
            for (int i = used; i < pool.Count; i++)
                if (pool[i].rt.gameObject.activeSelf) pool[i].rt.gameObject.SetActive(false);
        }
    }
}
