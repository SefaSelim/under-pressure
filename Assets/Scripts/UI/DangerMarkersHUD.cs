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
    /// A marker off screen sits on the screen edge in its direction; one the player is already working at (close and in
    /// the middle of the view) fades so it does not cover the work. Purely local: reads synced state on every peer.
    /// </summary>
    public sealed class DangerMarkersHUD : MonoBehaviour
    {
        [Tooltip("Marker size at 1080p, pixels.")]
        public float size = 34f;
        [Tooltip("Gap kept from the screen edge for a marker that is off screen, pixels at 1080p.")]
        public float edgeMargin = 70f;
        public Color yellow = new Color(1f, 0.81f, 0.19f, 1f);
        public Color red = new Color(1f, 0.25f, 0.18f, 1f);
        [Tooltip("An American torpedo closer than this share of the sonar range turns the torpedo marker red.")]
        [Range(0f, 1f)] public float torpedoRedShare = 0.45f;
        [Tooltip("A marker closer than this (metres) and near the middle of the view fades to the 'working here' opacity.")]
        public float workDistance = 2.2f;
        [Range(0f, 1f)] public float workAlpha = 0.25f;

        struct Want { public Vector3 pos; public bool red; }

        sealed class Marker
        {
            public RectTransform rt;
            public RawImage disc;
            public Text mark;
            public CanvasGroup group;
        }

        readonly List<Marker> pool = new List<Marker>();
        readonly List<Want> wants = new List<Want>();
        RectTransform root;
        Texture2D discTex;
        Font font;

        Torpedo.TorpedoStation torpedo;
        Wire.WireCabinetStation wires;
        Power.PowerFuseStation fuse;
        Radio.RadioSonarStation radio;
        Oxygen.OxygenStation oxygen;
        Tutorial.TutorialDirector tutorial;
        Transform torpedoAt, radioAt;
        float nextFind;
        int tutorialStepCached = -2;
        readonly List<Transform> lessonTargets = new List<Transform>();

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
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            discTex = MakeDisc(64);
        }

        void OnDestroy()
        {
            if (discTex != null) Destroy(discTex);
        }

        static Texture2D MakeDisc(int n)
        {
            // a filled disc with a dark rim (tinted by the marker colour); the "!" is drawn on top as text
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "DangerDisc" };
            var px = new Color32[n * n];
            float c = (n - 1) * 0.5f, r = n * 0.5f - 1f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.5f);
                    float rim = Mathf.Clamp01((d - (r - 5f)) / 1.5f);   // the outer 5 px are dark
                    byte v = (byte)Mathf.RoundToInt(255f * (1f - 0.8f * rim));
                    px[y * n + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(255f * a));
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
                m.disc = go.AddComponent<RawImage>();
                m.disc.texture = discTex;
                m.disc.raycastTarget = false;
                var tg = new GameObject("Mark", typeof(RectTransform));
                tg.transform.SetParent(go.transform, false);
                m.mark = tg.AddComponent<Text>();
                m.mark.font = font;
                m.mark.text = "!";
                m.mark.fontStyle = FontStyle.Bold;
                m.mark.alignment = TextAnchor.MiddleCenter;
                m.mark.color = new Color(0.08f, 0.05f, 0.03f, 1f);
                m.mark.raycastTarget = false;
                var trt = m.mark.rectTransform;
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = trt.offsetMax = Vector2.zero;
                pool.Add(m);
            }
            return pool[i];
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
                            if (g != null) lessonTargets.Add(g.transform);
                        }
                }
                foreach (Transform t in lessonTargets)
                    if (t != null) wants.Add(new Want { pos = t.position, red = false });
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
                    float alpha = 1f;
                    float dist = Vector3.Distance(cam.transform.position, w.pos);
                    if (onScreen && dist < workDistance && (p - centre).magnitude < canvas.y * 0.28f)
                        alpha = workAlpha;   // the player is working right here

                    Marker m = Get(used++);
                    m.rt.gameObject.SetActive(true);
                    m.rt.anchoredPosition = p;
                    float s = sz * (w.red ? pulse * 1.08f : 1f) * (onScreen ? 1f : 0.85f);
                    m.rt.sizeDelta = new Vector2(s, s);
                    m.mark.fontSize = Mathf.RoundToInt(s * 0.72f);
                    m.disc.color = w.red ? red : yellow;
                    m.group.alpha = alpha;
                }
            }
            for (int i = used; i < pool.Count; i++)
                if (pool[i].rt.gameObject.activeSelf) pool[i].rt.gameObject.SetActive(false);
        }
    }
}
