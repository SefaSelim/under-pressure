using System.Collections.Generic;
using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Player;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.Wire.Logic;
using UnityEngine;
using NVector3 = System.Numerics.Vector3;

namespace UnderPressure.Wire
{
    /// <summary>
    /// Everything the players see and hear of the helm wire cabinet (MAIN_GDD › Dümen elektriği): the status lamp behind
    /// the wheel (green = steering powered, red = fault, dark without ship power), the lit state LED, the badge of a wrong
    /// socket glowing red, the four cables hanging, being pulled and riding over each other (a local rope simulation on
    /// every peer, pinned where the synced state says the plugs are), and the short circuit's sparks, flash, jolt and
    /// "KISA DEVRE" message. Also the local player's plug drag (<see cref="WirePlugControl"/>). Listens to
    /// <see cref="WireCabinetStation"/>; never changes game state itself.
    /// </summary>
    /// <remarks>
    /// Parts are found by name (SYSTEM_MAP › Helm wire puzzle hookup). The rope simulation runs in world space (the
    /// submarine stands at the origin, so the config's cabinet box is in world units) at a fixed step, and sleeps when
    /// nothing has moved for a while, so an untouched cabinet costs nothing.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WireCabinetStation))]
    public sealed class WireCabinetPresenter : MonoBehaviour
    {
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        static readonly string[] CableNames = { "Orange", "White", "Black", "Purple" };
        static readonly string[] SocketNames = { "Triangle", "Square", "Star", "Pentagon" };
        static readonly string[] BadgeNames = { "DogTag", "Medal", "Star", "Boot" };
        static readonly string[] LedNames = { "Red", "Green", "Blue", "Yellow" };

        const int Segments = 28;
        const int Joints = Segments + 1;
        const float Spacing = 0.03429f;
        const float PlugDepth = 0.065f;
        // Joints next to a held/plugged plug that may leave the free-cable box (the socket panel and the plug's
        // back sit outside it): about 20 cm of cable.
        const int PinnedTailFree = 6;

        public string cabinetName = "Helm_Wire_Cabinet";
        public string statusLightName = "Helm_Status_Light";
        public PowerAudio powerAudio;

        WireCabinetStation station;
        public WireCabinetConfig Config => station != null ? station.config : null;
        public WireCabinetStation Station => station;

        Transform cabinet;
        Renderer statusLens;
        Material statusMat;
        Color statusOffColor;
        readonly Renderer[] leds = new Renderer[4];
        readonly Color[] ledBase = new Color[4];
        readonly Renderer[] badges = new Renderer[4];
        readonly Material[] badgeMats = new Material[4];
        readonly Transform[] sockets = new Transform[4];
        MaterialPropertyBlock block;

        class Cable
        {
            public Transform group;
            public readonly Transform[] segs = new Transform[Segments];
            public Transform plug;
            public Rope rope;
            public WirePlugControl control;
            public bool pinnedEnd;
            public Vector3 remoteShown;     // smoothed held position of another player's hand
            public bool remoteInit;
        }

        readonly Cable[] cables = new Cable[4];
        readonly List<Rope> ropes = new List<Rope>(4);
        RopeBox box;
        float simAccum;
        float awakeUntil;
        bool ready;

        // Local drag.
        int localHeld = -1;
        Vector3 localHeldPos;
        float grabAskedAt;
        float nextSendAt;
        int pendingCable = -1, pendingSocket = -1;
        float pendingUntil;

        // Last shown state (sounds on change, pop impulses).
        int shownPlugMask;
        int shownPuzzle = -1;

        // Short circuit effects.
        ParticleSystem sparks;
        Light flash;
        float flashAt = -10f;

        public bool LocalHolding => localHeld >= 0;

        void Awake()
        {
            station = GetComponent<WireCabinetStation>();
            block = new MaterialPropertyBlock();
            station.WireEvent += OnWireEvent;
        }

        void OnDestroy()
        {
            if (station != null)
                station.WireEvent -= OnWireEvent;
            if (statusMat != null) Destroy(statusMat);
            for (int i = 0; i < 4; i++)
                if (badgeMats[i] != null) Destroy(badgeMats[i]);
        }

        void OnDisable()
        {
            localHeld = -1;
            pendingCable = -1;
        }

        void Start()
        {
            if (powerAudio == null)
                powerAudio = FindAnyObjectByType<PowerAudio>();
            FindParts();
            BuildEffects();
        }

        // ------------------------------------------------------------ parts

        void FindParts()
        {
            GameObject c = GameObject.Find(cabinetName);
            if (c == null)
            {
                Debug.LogError($"[Wire] cabinet '{cabinetName}' not found.", this);
                return;
            }
            cabinet = c.transform;
            var byName = new Dictionary<string, Transform>();
            foreach (Transform t in cabinet.GetComponentsInChildren<Transform>(true))
                byName[t.name] = t;
            Transform helm = cabinet.parent;
            if (helm != null)
                foreach (Transform t in helm.GetComponentsInChildren<Transform>(true))
                    if (!byName.ContainsKey(t.name))
                        byName[t.name] = t;

            if (byName.TryGetValue("Helm_Status_Lens", out Transform lens) && lens.TryGetComponent(out statusLens))
            {
                statusMat = statusLens.material; // own instance: UP_white is shared, never edit the asset
                statusMat.EnableKeyword("_EMISSION");
                statusOffColor = statusMat.HasProperty(BaseColorId) ? statusMat.GetColor(BaseColorId) * 0.35f : Color.gray;
            }
            else
                Debug.LogError("[Wire] Helm_Status_Lens not found.", this);

            for (int i = 0; i < 4; i++)
            {
                if (byName.TryGetValue("Wire_Led_" + LedNames[i], out Transform led) && led.TryGetComponent(out leds[i]))
                    ledBase[i] = leds[i].sharedMaterial != null && leds[i].sharedMaterial.HasProperty(BaseColorId)
                        ? leds[i].sharedMaterial.GetColor(BaseColorId) : Color.white;
                else
                    Debug.LogError($"[Wire] Wire_Led_{LedNames[i]} not found.", this);

                if (!byName.TryGetValue($"Wire_Socket_{SocketNames[i]}_Pivot", out sockets[i]))
                    Debug.LogError($"[Wire] Wire_Socket_{SocketNames[i]}_Pivot not found.", this);

                if (byName.TryGetValue("WireIcon_Socket_" + BadgeNames[i], out Transform badge) && badge.TryGetComponent(out badges[i]))
                {
                    badgeMats[i] = badges[i].material;
                    badgeMats[i].EnableKeyword("_EMISSION");
                    badgeMats[i].SetColor(EmissionId, Color.black);
                }
            }

            ropes.Clear();
            for (int ci = 0; ci < 4; ci++)
            {
                var cable = new Cable();
                string n = CableNames[ci];
                if (!byName.TryGetValue("Wire_Cable_" + n, out cable.group) ||
                    !byName.TryGetValue($"Wire_Plug_{n}_Pivot", out cable.plug))
                {
                    Debug.LogError($"[Wire] cable {n} parts not found.", this);
                    return;
                }
                var joints = new NVector3[Joints];
                for (int s = 0; s < Segments; s++)
                {
                    if (!byName.TryGetValue($"Wire_{n}_Seg_{s:00}", out cable.segs[s]))
                    {
                        Debug.LogError($"[Wire] Wire_{n}_Seg_{s:00} not found.", this);
                        return;
                    }
                    joints[s] = N(cable.segs[s].position);
                }
                joints[Segments] = N(cable.plug.position);
                cable.rope = new Rope(joints, Spacing);
                cable.rope.Pin(0, joints[0]);
                cable.rope.Pin(1, joints[1]);
                ropes.Add(cable.rope);

                cable.control = cable.plug.GetComponent<WirePlugControl>();
                if (cable.control == null)
                    cable.control = cable.plug.gameObject.AddComponent<WirePlugControl>();
                cable.control.Init(this, ci);
                var meshes = new List<MeshFilter>(cable.plug.GetComponentsInChildren<MeshFilter>(true));
                BoxCollider bc = AimTriggerBox.Fit(cable.plug, meshes, 0.035f);
                if (bc != null)
                    bc.size = Vector3.Max(bc.size * 1.4f, Vector3.one * 0.035f); // a plug is small: be generous
                cables[ci] = cable;
            }

            WireCabinetConfig cfg = Config;
            box = new RopeBox
            {
                Min = N(cfg != null ? cfg.boxMin : new Vector3(-0.43f, 0.171f, 3.955f)),
                Max = N(cfg != null ? cfg.boxMax : new Vector3(0.30f, 0.64f, 4.15f)),
            };
            ready = true;
        }

        void BuildEffects()
        {
            if (cabinet == null)
                return;
            var go = new GameObject("Wire_ShortCircuit_Sparks");
            go.transform.SetParent(cabinet, false);
            sparks = go.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = sparks.main;
            main.duration = 0.4f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.004f, 0.011f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.8f), new Color(1f, 0.7f, 0.3f));
            main.gravityModifier = 0.9f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 120;
            main.stopAction = ParticleSystemStopAction.None;

            ParticleSystem.EmissionModule em = sparks.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, 38, 52),
                new ParticleSystem.Burst(0.07f, 10, 16),   // the crackle after the bang
                new ParticleSystem.Burst(0.16f, 4, 8),
            });

            ParticleSystem.ShapeModule shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.012f;
            shape.rotation = new Vector3(180f, 0f, 0f); // hemisphere opens toward the pilot (-Z of the cabinet)

            ParticleSystem.LimitVelocityOverLifetimeModule lv = sparks.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.limit = 6f;
            lv.dampen = 0.22f; // fast out, then the air takes it

            ParticleSystem.ColorOverLifetimeModule col = sparks.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.97f, 0.85f), 0f), new GradientColorKey(new Color(1f, 0.6f, 0.15f), 0.35f),
                        new GradientColorKey(new Color(0.6f, 0.12f, 0.02f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            ParticleSystem.SizeOverLifetimeModule sol = sparks.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.3f));

            ParticleSystem.CollisionModule colm = sparks.collision;
            colm.enabled = true;
            colm.type = ParticleSystemCollisionType.Planes; // bounce off the cabinet floor only (cheap)
            var floor = new GameObject("Wire_Sparks_Floor").transform;
            floor.SetParent(cabinet, false);
            floor.position = new Vector3(cabinet.position.x, (Config != null ? Config.boxMin.y : 0.171f) - 0.01f, cabinet.position.z);
            colm.SetPlane(0, floor);
            colm.bounce = 0.35f;
            colm.dampen = 0.4f;
            colm.lifetimeLoss = 0.3f;

            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Stretch;
            psr.velocityScale = 0.035f;
            psr.lengthScale = 1.5f;
            psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            psr.receiveShadows = false;
            if (Config != null && Config.sparkMaterial != null)
                psr.sharedMaterial = Config.sparkMaterial;

            var lg = new GameObject("Wire_ShortCircuit_Flash");
            lg.transform.SetParent(cabinet, false);
            flash = lg.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.range = 1.6f;
            flash.color = new Color(1f, 0.85f, 0.6f);
            flash.intensity = 0f;
            flash.shadows = LightShadows.None;
            flash.enabled = false;
        }

        // ------------------------------------------------------------ queries for the plug controls

        public bool Powered => station != null && station.Powered;

        /// <summary>Set by the tutorial while the cabin is dark: the helm status light and the LEDs show unpowered.</summary>
        [System.NonSerialized] public bool forcedDark;

        static uint LocalNetId => NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;

        public bool HeldByOther(int cable)
        {
            uint h = station.HolderOf(cable);
            return h != 0 && h != LocalNetId && localHeld != cable;
        }

        public bool IsPlugged(int cable) => station.SocketOf(cable) >= 0;

        public int NearestFreeSocket(Vector3 at, int forCable)
        {
            float snap = Config != null ? Config.snapDistance : 0.05f;
            int best = -1;
            float bestD = snap;
            for (int s = 0; s < 4; s++)
            {
                if (sockets[s] == null || SocketTaken(s, forCable))
                    continue;
                float d = Vector3.Distance(at, PluggedPosition(s));
                if (d <= bestD)
                {
                    bestD = d;
                    best = s;
                }
            }
            return best;
        }

        bool SocketTaken(int s, int exceptCable)
        {
            for (int c = 0; c < 4; c++)
                if (c != exceptCable && (station.SocketOf(c) == s || (pendingCable == c && pendingSocket == s)))
                    return true;
            return false;
        }

        public static string SocketLabel(int s) => s >= 0 && s < 4 ? WireSolution.SocketName((WireSocket)s) : "";

        Vector3 PluggedPosition(int s) => sockets[s].position - sockets[s].up * PlugDepth;

        Vector3 InsertDirection
        {
            get
            {
                Vector3 d = Vector3.zero;
                for (int s = 0; s < 4; s++)
                    if (sockets[s] != null) d += sockets[s].up;
                return d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.forward;
            }
        }

        // ------------------------------------------------------------ local drag (from WirePlugControl)

        public bool LocalBeginDrag(int cable, Ray ray)
        {
            if (!ready || station == null || !station.Workable || HeldByOther(cable) || localHeld >= 0)
                return false;
            localHeld = cable;
            grabAskedAt = Time.time;
            localHeldPos = cables[cable].plug.position;
            if (IsPlugged(cable))
                localHeldPos -= InsertDirection * 0.04f; // pulled straight out of the socket
            Play(IsPlugged(cable) ? PowerAudio.Cue.LeverUp : PowerAudio.Cue.LampTick, localHeldPos, 0.6f);
            station.RequestGrab(cable, cabinet.InverseTransformPoint(localHeldPos));
            DragTo(ray);
            Wake();
            return true;
        }

        public void DragTo(Ray ray)
        {
            if (localHeld < 0)
                return;
            // The plug rides on the plane of the socket mouths, so the crosshair aims it straight at a socket.
            Vector3 n = InsertDirection;
            Vector3 p0 = Vector3.zero;
            int count = 0;
            for (int s = 0; s < 4; s++)
                if (sockets[s] != null) { p0 += PluggedPosition(s); count++; }
            if (count == 0)
                return;
            p0 /= count;
            p0 -= n * (Config != null ? Config.dragPlaneOffset : 0f);
            var plane = new Plane(n, p0);
            if (!plane.Raycast(ray, out float t) || t <= 0f)
                return;
            Vector3 target = ray.GetPoint(t);
            WireCabinetConfig cfg = Config;
            Vector3 min = cfg != null ? cfg.boxMin : new Vector3(-0.43f, 0.171f, 3.955f);
            Vector3 max = cfg != null ? cfg.boxMax : new Vector3(0.30f, 0.64f, 4.15f);
            // The free cable box stops short of the socket panel; the hand may go up to the sockets.
            for (int s = 0; s < 4; s++)
                if (sockets[s] != null)
                {
                    Vector3 sp = PluggedPosition(s);
                    min = Vector3.Min(min, sp);
                    max = Vector3.Max(max, sp);
                }
            target.x = Mathf.Clamp(target.x, min.x - 0.03f, max.x + 0.03f);
            target.y = Mathf.Clamp(target.y, min.y + 0.02f, max.y + 0.03f);
            // Never further than the cable reaches from the gland.
            Vector3 anchor = V(cables[localHeld].rope.Pos[1]);
            float reach = (Segments - 1) * Spacing * 0.95f;
            Vector3 off = target - anchor;
            if (off.magnitude > reach)
                target = anchor + off.normalized * reach;
            localHeldPos = target;

            if (Time.time >= nextSendAt)
            {
                nextSendAt = Time.time + 1f / Mathf.Max(2f, cfg != null ? cfg.holdSendRate : 15f);
                station.RequestHold(localHeld, cabinet.InverseTransformPoint(localHeldPos));
            }
            Wake();
        }

        public void LocalEndDrag()
        {
            if (localHeld < 0)
                return;
            int cable = localHeld;
            localHeld = -1;
            int socket = station.Workable ? NearestFreeSocket(localHeldPos, cable) : -1;
            if (socket >= 0)
            {
                pendingCable = cable;
                pendingSocket = socket;
                pendingUntil = Time.time + 0.6f; // hold it in the socket until the server answers
            }
            station.RequestRelease(cable, socket);
            Wake();
        }

        public string DragLabelFor(int cable)
        {
            if (localHeld != cable)
                return null;
            int s = NearestFreeSocket(localHeldPos, cable);
            return s >= 0 ? "bırak: " + SocketLabel(s) + " yuvasına tak" : "bırak: düşür";
        }

        // ------------------------------------------------------------ server events

        void OnWireEvent(WireEventKind kind, int cable, int socket, WireLed led, uint actor)
        {
            bool mine = actor != 0 && actor == LocalNetId;
            Vector3 at = socket >= 0 && socket < 4 && sockets[socket] != null ? sockets[socket].position
                       : cabinet != null ? cabinet.position : transform.position;
            Wake();
            switch (kind)
            {
                case WireEventKind.FaultBegan:
                    Play(PowerAudio.Cue.WrongArc, at, 0.35f);
                    PopAll();
                    break;
                case WireEventKind.Plugged:
                    Play(PowerAudio.Cue.LeverDown, at, 0.8f);
                    if (mine) ViewKick.Add(6f, 0f);
                    break;
                case WireEventKind.Unplugged:
                    if (!mine) Play(PowerAudio.Cue.LeverUp, at, 0.6f);
                    break;
                case WireEventKind.Wrong:
                    Play(PowerAudio.Cue.LeverDown, at, 0.8f);
                    Play(PowerAudio.Cue.WrongArc, at, 0.7f);
                    if (mine) ViewKick.Add(4f, Random.value < 0.5f ? -6f : 6f);
                    break;
                case WireEventKind.ShortCircuit:
                    ShortCircuitFx(at);
                    break;
                case WireEventKind.Reset:
                    Play(PowerAudio.Cue.LampTick, at, 0.9f);
                    PopAll();
                    break;
                case WireEventKind.Solved:
                    Play(PowerAudio.Cue.LeverDown, at, 0.8f);
                    Play(PowerAudio.Cue.PowerUp, statusLens != null ? statusLens.transform.position : at, 0.45f);
                    if (mine) ViewKick.Add(10f, 0f);
                    break;
            }
        }

        void ShortCircuitFx(Vector3 at)
        {
            WireCabinetConfig cfg = Config;
            if (sparks != null)
            {
                sparks.transform.position = at - InsertDirection * 0.04f;
                sparks.transform.rotation = Quaternion.LookRotation(-InsertDirection) * Quaternion.Euler(-90f, 0f, 0f);
                sparks.Clear(true);
                sparks.Play(true);
            }
            if (flash != null)
            {
                flash.transform.position = at - InsertDirection * 0.08f;
                flash.enabled = true;
                flashAt = Time.time;
            }
            Play(PowerAudio.Cue.WrongArc, at, 1f);
            Play(PowerAudio.Cue.LeverDown, at, 1f);

            float radius = cfg != null ? cfg.kickRadius : 4f;
            Camera cam = Camera.main;
            if (cam != null && Vector3.Distance(cam.transform.position, at) <= radius)
            {
                float pitch = cfg != null ? cfg.kickPitchVelocity : 30f;
                float roll = cfg != null ? cfg.kickRollVelocity : 26f;
                ViewKick.Add(pitch, Random.value < 0.5f ? -roll : roll);
            }
            StationInteractor.Flash("KISA DEVRE", "elektrik kesildi", cfg != null ? cfg.messageSeconds : 2.5f);
        }

        void PopAll()
        {
            // Plugs that leave their sockets jump out toward the pilot a little.
            if (!ready)
                return;
            Vector3 kick = -InsertDirection * 0.02f + Vector3.up * 0.006f;
            for (int c = 0; c < 4; c++)
            {
                Rope r = cables[c].rope;
                int last = Joints - 1;
                if (r.Pinned[last] && localHeld != c)
                {
                    r.MovePinned(last, r.Pos[last] + N(kick));
                    r.Unpin(last);
                    cables[c].pinnedEnd = false;
                }
            }
        }

        void Play(PowerAudio.Cue cue, Vector3 at, float volume)
        {
            if (powerAudio != null)
                powerAudio.Play(cue, at, volume);
        }

        void Wake() => awakeUntil = Time.time + 3f;

        // ------------------------------------------------------------ per frame

        void Update()
        {
            if (!ready || station == null || !station.isClient)
                return;
            float now = Time.time;

            // The server did not give us the plug (someone else took it, or the fault ended): let go.
            if (localHeld >= 0)
            {
                uint h = station.HolderOf(localHeld);
                bool refused = now - grabAskedAt > 0.6f && h != LocalNetId;
                if (refused || !station.Workable)
                    localHeld = -1;
            }
            if (pendingCable >= 0 && (now > pendingUntil || station.SocketOf(pendingCable) == pendingSocket))
                pendingCable = -1;

            if (station.PlugMask != shownPlugMask || station.PuzzleId != shownPuzzle)
            {
                shownPlugMask = station.PlugMask;
                shownPuzzle = station.PuzzleId;
                Wake();
            }

            UpdatePins(now);
            Simulate(now);
            PoseCables();
            UpdateLamps(now);
        }

        void UpdatePins(float now)
        {
            int last = Joints - 1;
            for (int c = 0; c < 4; c++)
            {
                Cable cable = cables[c];
                Rope r = cable.rope;
                bool pin = false;
                Vector3 at = default;
                int socket = station.SocketOf(c);
                if (localHeld == c)
                {
                    pin = true;
                    at = localHeldPos;
                }
                else if (pendingCable == c && pendingSocket >= 0)
                {
                    pin = true;
                    at = PluggedPosition(pendingSocket);
                }
                else if (socket >= 0 && sockets[socket] != null)
                {
                    pin = true;
                    at = PluggedPosition(socket);
                }
                else if (station.HolderOf(c) != 0 && station.HolderOf(c) != LocalNetId)
                {
                    Vector3 target = cabinet.TransformPoint(station.HeldLocalPosition(c));
                    if (!cable.remoteInit)
                    {
                        cable.remoteShown = target;
                        cable.remoteInit = true;
                    }
                    cable.remoteShown = Vector3.Lerp(cable.remoteShown, target, 1f - Mathf.Exp(-18f * Time.deltaTime));
                    pin = true;
                    at = cable.remoteShown;
                }
                if (!(station.HolderOf(c) != 0 && station.HolderOf(c) != LocalNetId))
                    cable.remoteInit = false;

                if (pin)
                {
                    // The cable leaves the back of the plug straight (the plug always faces into the cabinet while
                    // held or plugged), like it leaves the gland: pin the joint behind the plug too.
                    Vector3 behind = at - InsertDirection * Spacing;
                    if (!r.Pinned[last])
                    {
                        r.Pin(last, r.Pos[last]); // start from where it is, then move: no teleport
                        r.Pin(last - 1, r.Pos[last - 1]);
                    }
                    if ((V(r.Pos[last]) - at).sqrMagnitude > 1e-8f || (V(r.Pos[last - 1]) - behind).sqrMagnitude > 1e-8f)
                    {
                        r.MovePinned(last, N(at));
                        r.MovePinned(last - 1, N(behind));
                        Wake();
                    }
                    cable.pinnedEnd = true;
                    r.BoxFreeTail = PinnedTailFree;
                }
                else if (r.Pinned[last])
                {
                    r.BoxFreeTail = 0;
                    r.Unpin(last);
                    r.Unpin(last - 1);
                    cable.pinnedEnd = false;
                    Wake();
                }
            }
        }

        void Simulate(float now)
        {
            if (now > awakeUntil)
            {
                simAccum = 0f;
                return; // asleep: the cables lie still
            }
            WireCabinetConfig cfg = Config;
            float step = cfg != null ? cfg.simStep : 1f / 60f;
            simAccum += Mathf.Min(Time.deltaTime, 0.1f);
            int n = 0;
            NVector3 gravity = N(cfg != null ? cfg.gravity : new Vector3(0f, -9.81f, 0f));
            while (simAccum >= step && n < 4)
            {
                RopeSim.Step(ropes, step, gravity, box, cfg != null ? cfg.iterations : 12,
                             cfg != null ? cfg.contactDistance : 0.024f, cfg != null ? cfg.damping : 0.985f);
                simAccum -= step;
                n++;
            }
            if (n == 4)
                simAccum = 0f;
        }

        void PoseCables()
        {
            Vector3 insert = InsertDirection;
            int last = Joints - 1;
            for (int c = 0; c < 4; c++)
            {
                Cable cable = cables[c];
                NVector3[] j = cable.rope.Pos;
                for (int i = 0; i < Segments; i++)
                {
                    Vector3 a = V(j[i]);
                    Vector3 d = V(j[i + 1]) - a;
                    cable.segs[i].localPosition = cable.group.InverseTransformPoint(a);
                    if (d.sqrMagnitude > 1e-10f)
                        cable.segs[i].localRotation = Quaternion.FromToRotation(Vector3.left, cable.group.InverseTransformDirection(d));
                }
                Vector3 plugDir = cable.pinnedEnd ? insert : V(j[last]) - V(j[last - 1]);
                cable.plug.position = V(j[last]);
                Transform parent = cable.plug.parent;
                if (plugDir.sqrMagnitude > 1e-10f)
                    cable.plug.localRotation = Quaternion.FromToRotation(Vector3.left,
                        parent != null ? parent.InverseTransformDirection(plugDir.normalized) : plugDir.normalized);
            }
        }

        void UpdateLamps(float now)
        {
            WireCabinetConfig cfg = Config;
            bool powered = station.Powered && !forcedDark;

            if (statusMat != null)
            {
                Color c = !powered ? Color.black : station.FaultActive ? (cfg != null ? cfg.statusRed : Color.red)
                                                                       : (cfg != null ? cfg.statusGreen : Color.green);
                float e = cfg != null ? cfg.statusEmission : 8f;
                statusMat.SetColor(BaseColorId, powered ? c : statusOffColor);
                statusMat.SetColor(EmissionId, c * e);
            }

            for (int i = 0; i < 4; i++)
            {
                if (leds[i] == null)
                    continue;
                bool lit = powered && station.FaultActive && (int)station.Led == i;
                leds[i].GetPropertyBlock(block);
                block.SetColor(EmissionId, lit ? ledBase[i] * (cfg != null ? cfg.ledEmission : 4f) : Color.black);
                leds[i].SetPropertyBlock(block);
            }

            for (int s = 0; s < 4; s++)
            {
                if (badgeMats[s] == null)
                    continue;
                bool red = station.PendingReset && station.WrongSocket == s;
                Color c = cfg != null ? cfg.badgeRed : Color.red;
                badgeMats[s].SetColor(EmissionId, red ? c * (cfg != null ? cfg.badgeEmission : 2.5f) : Color.black);
            }

            if (flash != null && flash.enabled)
            {
                float t = now - flashAt;
                // Bang, a dip, a second crackle, then out.
                float k = t < 0.03f ? 1f : t < 0.06f ? 0.25f : t < 0.1f ? 0.7f : Mathf.Exp(-(t - 0.1f) * 22f) * 0.7f;
                flash.intensity = 3.5f * k;
                if (t > 0.5f)
                {
                    flash.enabled = false;
                    flash.intensity = 0f;
                }
            }
        }

        static NVector3 N(Vector3 v) => new NVector3(v.x, v.y, v.z);
        static Vector3 V(NVector3 v) => new Vector3(v.X, v.Y, v.Z);
    }
}
