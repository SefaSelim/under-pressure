using System.Text;
using Mirror;
using TMPro;
using UnderPressure.Audio;
using UnderPressure.Hydrophone.Logic;
using UnderPressure.Menu;
using UnderPressure.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Hydrophone
{
    /// <summary>
    /// Everything the players see and hear of the hydrophone (MAIN_GDD › Hidrofon), on every peer: the headset leaves its
    /// hook while worn; the receiver's CRT shows the five rings as a vertical bar (the picked one lit), the sound trace
    /// (a moving wave when the ring holds a submarine, a flat line otherwise) and the result ("TEMAS YOK" / "TEMAS VAR")
    /// once a listen ends. The local wearer hears the headset (<see cref="HydrophoneAudio"/>) and the rest of the game
    /// muffled (<see cref="AudioMuffle"/>); E or a click on the headset puts it on, E takes it off, the wheel picks a ring.
    /// The screen and the headset sound are dark in a power cut.
    /// 2026-12-15 (user): the receiver's own front panel (Hydro_*): big CRT, RANGE knob turning one detent per ring, five
    /// ring lamps, SIGNAL needle, PWR lamp. With power the panel is never still, worn or not (a mechanic must look alive
    /// so it reads apart from the props): the CRT shows a dim idle line, the needle trembles, the chosen ring's lamp glows.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(HydrophoneStation))]
    public sealed class HydrophonePresenter : MonoBehaviour
    {
        const string HeadsetName = "Hydro_Headset", GlassName = "Hydro_CRT_Glass", CaseName = "Sonar_Olive_Cast_Case";
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"), EmissionId = Shader.PropertyToID("_EmissionColor");
        static readonly Color LampAmber = new Color(1f, 0.72f, 0.15f), LampGreen = new Color(0.3f, 1f, 0.35f);
        const int TracePoints = 72;

        [Tooltip("Font of the CRT text (phosphor green is set in code).")]
        public TMP_FontAsset font;
        [Tooltip("Material of the sound trace line (unlit; tinted phosphor green by the line colour).")]
        public Material traceMaterial;
        public Color phosphor = new Color(0.45f, 1f, 0.55f);
        [Tooltip("Metres the click reaches.")]
        public float reachMeters = 2.2f;

        // Runtime state only. [NonSerialized]: Enter Play Mode Options skip the domain and scene reload here, and the
        // Editor's play-mode backup would otherwise carry these (and dead object references) into the next Play.
        [System.NonSerialized] HydrophoneStation station;
        [System.NonSerialized] HydrophoneAudio sound;
        [System.NonSerialized] Transform headset;
        [System.NonSerialized] Renderer[] headsetRenderers;
        [System.NonSerialized] Transform screen;
        [System.NonSerialized] GameObject clickBox;
        [System.NonSerialized] TextMeshPro barText, statusText;
        [System.NonSerialized] LineRenderer trace;
        readonly Vector3[] points = new Vector3[TracePoints];
        [System.NonSerialized] float screenW, screenH;
        [System.NonSerialized] PlayerMotor local;
        [System.NonSerialized] bool hovered, wasWearing, built;
        [System.NonSerialized] int shownRing = -1, shownHeard = -2;
        [System.NonSerialized] bool shownOn;
        [System.NonSerialized] float wheelAccum, nextBuildTry;
        [System.NonSerialized] int buildTries;
        [System.NonSerialized] Transform knob, needle;
        [System.NonSerialized] Quaternion knobRest, needleRest;
        [System.NonSerialized] Vector3 panelNormal;
        [System.NonSerialized] float knobSign = 1f, needleSign = 1f, knobAngle = -100f, needleAngle = -60f, needleVel;
        [System.NonSerialized] Material[] ringLamps;
        [System.NonSerialized] Material powerLamp;
        [System.NonSerialized] int lampsShown = -2;
        readonly StringBuilder sb = new StringBuilder();

        public HydrophoneStation Station => station;
        public float Reach => reachMeters;

        void Start()
        {
            station = GetComponent<HydrophoneStation>();
            var go = new GameObject("HydrophoneHeadsetAudio");
            go.transform.SetParent(transform, false);
            sound = go.AddComponent<HydrophoneAudio>();
            Build();
            if (!built) Debug.Log("[Hydrophone] parts not found on the first frame; trying again each second.", this);
        }

        void Build()
        {
            Transform glass = null, caseT = null;
            headset = null;
            if (clickBox != null) Destroy(clickBox);
            foreach (GameObject r in gameObject.scene.GetRootGameObjects())
            {
                if (headset == null) headset = Find(r.transform, HeadsetName);
                if (glass == null) glass = Find(r.transform, GlassName);
                if (caseT == null) caseT = Find(r.transform, CaseName);
            }
            if (headset == null || glass == null || caseT == null)
            {
                if (++buildTries == 5)   // tried for 5 s: the room is really missing them
                    Debug.LogError($"[Hydrophone] parts missing: headset {headset != null}, CRT glass {glass != null}, case {caseT != null}.", this);
                return;
            }
            headsetRenderers = headset.GetComponentsInChildren<Renderer>(true);

            // click box round the hanging headset (a trigger: it never stops a foot)
            Bounds hb = headsetRenderers[0].bounds;
            foreach (Renderer r in headsetRenderers) hb.Encapsulate(r.bounds);
            var boxGo = clickBox = new GameObject("Hydro_Headset_Click");
            boxGo.transform.SetParent(transform, false);
            boxGo.transform.position = hb.center;
            var box = boxGo.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = hb.size + Vector3.one * 0.04f;
            boxGo.AddComponent<HydrophoneTarget>().Init(this);

            // the CRT: a flat frame just in front of the phosphor glass, facing out of the receiver's front panel
            Bounds gb = glass.GetComponent<Renderer>().bounds, cb = caseT.GetComponent<Renderer>().bounds;
            // the glass is a thin slab: its thin horizontal axis is the panel normal, pointing away from the case
            Vector3 normal = gb.size.x < gb.size.z ? Vector3.right : Vector3.forward;
            if (Vector3.Dot(normal, gb.center - cb.center) < 0f) normal = -normal;
            panelNormal = normal;
            Vector3 right = Vector3.Cross(normal, Vector3.up);
            screenW = Mathf.Abs(Vector3.Dot(gb.size, right)) * 0.9f;
            screenH = gb.size.y * 0.86f;
            screen = new GameObject("Hydro_Screen").transform;
            screen.SetParent(glass.parent, true);
            screen.SetPositionAndRotation(gb.center + normal * (Vector3.Dot(gb.extents, new Vector3(Mathf.Abs(normal.x), 0f, Mathf.Abs(normal.z))) + 0.002f),
                Quaternion.LookRotation(-normal, Vector3.up));

            barText = Text("Hydro_RingBar", new Vector2(-screenW / 2f + screenW * 0.2f, 0f), new Vector2(screenW * 0.36f, screenH), TextAlignmentOptions.Left, screenH * 0.075f);
            statusText = Text("Hydro_Status", new Vector2(screenW * 0.21f, -screenH * 0.34f), new Vector2(screenW * 0.54f, screenH * 0.22f), TextAlignmentOptions.Center, screenH * 0.1f);

            var lineGo = new GameObject("Hydro_Trace");
            lineGo.transform.SetParent(screen, false);
            trace = lineGo.AddComponent<LineRenderer>();
            trace.useWorldSpace = false;
            trace.positionCount = TracePoints;
            trace.widthMultiplier = screenH * 0.025f;
            trace.alignment = LineAlignment.TransformZ;
            trace.sharedMaterial = traceMaterial;
            trace.startColor = trace.endColor = phosphor;
            trace.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trace.receiveShadows = false;
            screen.gameObject.SetActive(false);
            BuildPanel(normal, right);
            built = true;
        }

        // the knob, the needle and the lamps of the front panel (each optional: an old model simply has none)
        void BuildPanel(Vector3 normal, Vector3 right)
        {
            Transform root = headset.root;
            knob = Find(root, "Hydro_Range_Knob_Pivot");
            needle = Find(root, "Hydro_Signal_Needle_Pivot");
            Vector3 viewRight = Vector3.Cross(Vector3.up, -normal);   // the right hand of a player facing the panel
            if (knob != null)
            {
                knobRest = knob.rotation;
                knobSign = SpinSign(knob, Find(knob, "Hydro_Range_Knob_Pointer"), normal, viewRight);
            }
            if (needle != null)
            {
                needleRest = needle.rotation;
                needleSign = SpinSign(needle, Find(needle, "Hydro_Signal_Needle"), normal, viewRight);
            }
            ringLamps = new Material[HydrophoneRings.Count];
            for (int i = 0; i < ringLamps.Length; i++) ringLamps[i] = OwnMaterial(Find(root, $"Hydro_RingLamp_{i}_Lens"));
            powerLamp = OwnMaterial(Find(root, "Hydro_Power_Lens"));
            lampsShown = -2;
        }

        // +1 when turning about the panel normal moves the part's tip clockwise as the player sees it
        static float SpinSign(Transform pivot, Transform tip, Vector3 normal, Vector3 viewRight)
        {
            if (tip == null) return 1f;
            Renderer r = tip.GetComponent<Renderer>();
            Vector3 a = r != null ? r.bounds.center : tip.position;
            Quaternion keep = pivot.rotation;
            pivot.rotation = Quaternion.AngleAxis(10f, normal) * keep;
            Vector3 b = r != null ? r.bounds.center : tip.position;
            pivot.rotation = keep;
            Vector3 arm = a - pivot.position, move = b - a;
            // clockwise seen from the front: the tip moves toward the viewer's right when it is above the pivot
            return Vector3.Dot(Vector3.Cross(arm, move), normal) < 0f ? -1f : 1f;   // Unity's Cross is left-handed (checked in a picture)
        }

        static Material OwnMaterial(Transform t)
        {
            Renderer r = t != null ? t.GetComponent<Renderer>() : null;
            if (r == null) return null;
            var m = new Material(r.sharedMaterial);
            m.EnableKeyword("_EMISSION");
            r.sharedMaterial = m;
            return m;
        }

        static void SetLamp(Material m, Color c, float light)
        {
            if (m == null) return;
            m.SetColor(BaseColorId, Color.Lerp(c * 0.15f, c, light));
            m.SetColor(EmissionId, c * (2.2f * light));
        }

        TextMeshPro Text(string name, Vector2 at, Vector2 size, TextAlignmentOptions align, float height)
        {
            var go = new GameObject(name);
            go.transform.SetParent(screen, false);
            go.transform.localPosition = new Vector3(at.x, at.y, 0f);
            var t = go.AddComponent<TextMeshPro>();
            if (font != null) t.font = font;
            t.rectTransform.sizeDelta = size;
            t.enableAutoSizing = false;
            t.fontSize = height * 10f;   // TMP world text: font size 10 ≈ 1 m line
            t.alignment = align;
            t.color = phosphor;
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        static Transform Find(Transform t, string name)
        {
            if (t.name == name)
                return t;
            foreach (Transform c in t)
            {
                Transform r = Find(c, name);
                if (r != null)
                    return r;
            }
            return null;
        }

        // ------------------------------------------------------------ crosshair

        uint LocalId => local != null ? local.netId : 0;
        public bool CanWear => built && station != null && station.Wearer == 0 && local != null;
        public void SetHovered(bool on) => hovered = on;
        public void ClickHeadset()
        {
            if (CanWear) station.RequestWear();
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!built && station != null && Time.unscaledTime >= nextBuildTry)
            {
                nextBuildTry = Time.unscaledTime + 1f;
                Build();
            }
            if (!built || station == null)
                return;
            if (headset == null || screen == null)
            {
                // a part went away (room prefab reloaded in the Editor): find them again
                built = false;
                nextBuildTry = 0f;
                return;
            }
            NetworkIdentity me = NetworkClient.localPlayer;
            local = me != null ? me.GetComponent<PlayerMotor>() : null;

            uint wearer = station.Wearer;
            bool wearing = wearer != 0 && wearer == LocalId;
            bool on = station.Powered;   // the panel lives whenever it has power; worn or not changes only how bright

            // headset on its hook only while nobody wears it
            bool hang = wearer == 0;
            if (headsetRenderers[0].enabled != hang)
                foreach (Renderer r in headsetRenderers) r.enabled = hang;

            // input of the local player
            Keyboard kb = Keyboard.current;
            bool blocked = local == null || local.InputIsBlocked;
            if (!blocked && kb != null && kb.eKey.wasPressedThisFrame)
            {
                if (wearing) station.RequestRemove();
                else if (hovered && CanWear) station.RequestWear();
            }
            if (wearing && !blocked && Mouse.current != null)
            {
                // like the radio knobs: Windows reports 120 per notch, other platforms 1; anything is at least one notch
                float y = Mouse.current.scroll.ReadValue().y;
                if (Mathf.Abs(y) > 0.01f)
                {
                    wheelAccum += Mathf.Abs(y) >= 60f ? y / 120f : Mathf.Sign(y);
                    int whole = (int)wheelAccum;
                    if (whole != 0)
                    {
                        wheelAccum -= whole;
                        station.RequestRing(whole);
                    }
                }
            }
            else
                wheelAccum = 0f;

            // what the wearer hears, and the rest of the game through the headset
            bool near = station.Contact && station.Ring <= 1;
            sound.Set(wearing && station.Powered, station.Contact ? (near ? 1f : 0.55f) : 0f, near ? 1f : 0f);
            if (wearing != wasWearing)
            {
                wasWearing = wearing;
                AudioMuffle.Set(wearing, sound.Source);
            }

            DrawScreen(on, wearer != 0);
            StepPanel(on, wearer != 0);
        }

        void StepPanel(bool on, bool worn)
        {
            float dt = Time.deltaTime;
            bool still = GameSettings.ReducedMotion;
            if (knob != null)
            {
                float want = on ? -100f + 50f * station.Ring : knobAngle;   // one detent per ring (model ticks -100..100)
                knobAngle = Mathf.MoveTowards(knobAngle, want, 600f * dt);
                knob.rotation = Quaternion.AngleAxis(knobSign * knobAngle, panelNormal) * knobRest;
            }
            if (needle != null)
            {
                float t = Time.time, want = -60f;   // model scale -60..60; rest at -60 without power
                if (on)
                {
                    float jitter = still ? 0f : 4f * (Mathf.PerlinNoise(t * 1.7f, 3.1f) - 0.5f) + 2f * Mathf.Sin(t * 13f);
                    want = (worn && station.Contact ? 25f + 18f * Mathf.Sin(t * 5.5f) : worn ? -38f : -50f) + jitter;
                }
                // a damped meter movement: overshoots a little, then settles
                needleVel += ((want - needleAngle) * 90f - needleVel * 12f) * dt;
                needleAngle = Mathf.Clamp(needleAngle + needleVel * dt, -62f, 62f);
                needle.rotation = Quaternion.AngleAxis(needleSign * (needleAngle + 60f), panelNormal) * needleRest;
            }
            int state = on ? station.Ring : -1;
            if (state != lampsShown)
            {
                lampsShown = state;
                for (int i = 0; i < ringLamps.Length; i++) SetLamp(ringLamps[i], LampAmber, i == state ? 1f : 0f);
                SetLamp(powerLamp, LampGreen, on ? 1f : 0f);
            }
        }

        void DrawScreen(bool on, bool worn)
        {
            if (screen.gameObject.activeSelf != on)
                screen.gameObject.SetActive(on);
            if (!on)
            {
                shownOn = false;
                return;
            }
            int ring = station.Ring, heard = station.Heard;
            float dim = worn ? 1f : 0.45f;   // nobody listening: a dim idle picture, still moving
            Color tint = phosphor * dim;
            tint.a = 1f;
            barText.color = statusText.color = tint;
            trace.startColor = trace.endColor = tint;
            if (!shownOn || ring != shownRing || heard != shownHeard)
            {
                shownOn = true;
                shownRing = ring;
                shownHeard = heard;
                sb.Clear();
                for (int i = HydrophoneRings.Count - 1; i >= 0; i--)   // farthest ring at the top
                {
                    string label = HydrophoneRings.Label(i);
                    if (i == ring) sb.Append("<mark=#73FF8C40>> ").Append(label).Append("</mark>");
                    else sb.Append("<alpha=#55>  ").Append(label).Append("<alpha=#FF>");
                    if (i > 0) sb.Append('\n');
                }
                barText.text = sb.ToString();
            }
            double since = NetworkTime.time - station.ListenStart;
            // a submarine in the ring shows at once (with the wave); "TEMAS YOK" only after a whole quiet listen
            statusText.text = !worn ? (Mathf.Repeat(Time.time, 2f) < 1.4f ? "KULAKLIK" : "")
                : station.Contact ? "TEMAS VAR"
                : heard == 0 ? "TEMAS YOK"
                : Mathf.Repeat((float)since, 1f) < 0.6f ? "DİNLENİYOR" : "";

            // the trace: right of the bar, scrolls; a beating wave when a submarine is in the ring
            float x0 = -screenW / 2f + screenW * 0.44f, x1 = screenW / 2f - screenW * 0.04f, y0 = screenH * 0.1f;
            float amp = worn && station.Contact ? screenH * 0.24f : 0f;
            float time = Time.time;
            for (int i = 0; i < TracePoints; i++)
            {
                float u = i / (TracePoints - 1f), x = Mathf.Lerp(x0, x1, u);
                float ph = u * 22f - time * 9f;
                float beat = 0.55f + 0.45f * Mathf.Sin(u * 5f - time * 3.1f);
                float y = amp * beat * (0.7f * Mathf.Sin(ph) + 0.3f * Mathf.Sin(ph * 2.7f + 1.3f))
                        + screenH * 0.012f * (Mathf.PerlinNoise(u * 40f, time * 6f) - 0.5f);   // the line is never quite still
                points[i] = new Vector3(x, y0 + y, 0f);
            }
            trace.SetPositions(points);
        }

        void OnDisable()
        {
            if (wasWearing)
            {
                wasWearing = false;
                AudioMuffle.Set(false);
            }
        }
    }
}
