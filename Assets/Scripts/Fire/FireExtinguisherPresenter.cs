using System.Collections.Generic;
using Mirror;
using UnderPressure.Fire.Logic;
using UnderPressure.Intro;
using UnderPressure.Menu;
using UnderPressure.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The picture, sound and input of the fire extinguishers (MAIN_GDD › Yangın söndürme): puts every bottle where the
    /// state says (bracket, deck, in front of the carrier's eyes, in another player's hands), moves it there smoothly,
    /// drives the lever, hose, foam, lamps and the bar under the crosshair, and reads the local carrier's keys
    /// (left button held = spray, G = set down).
    /// </summary>
    /// <remarks>
    /// Runs on every peer from <see cref="FireExtinguisherSystem"/>; decides nothing. Runs after PlayerAvatar (camera)
    /// and the body poses, so nothing lags a frame behind. The bottles are the model's own parts, moved; their parts
    /// must not be merged into the station (Under Pressure/Setup/Fire Extinguishers).
    /// </remarks>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(FireExtinguisherSystem))]
    [DisallowMultipleComponent]
    public sealed class FireExtinguisherPresenter : MonoBehaviour
    {
        // The model's bottle lies in a Z-up space with its label toward -Y; here: upright, label forward.
        static readonly Quaternion ModelTurn = Quaternion.Inverse(Quaternion.LookRotation(Vector3.down, Vector3.forward));
        // The model's nozzle blows out of its narrow -Z end.
        static readonly Quaternion NozzleTurn = Quaternion.Inverse(Quaternion.LookRotation(Vector3.back, Vector3.up));
        static readonly Vector3 HandlePoint = new Vector3(0f, 0.535f, 0.035f);   // carry handle, from the bottle's foot
        static readonly Vector3 HeadPoint = new Vector3(0f, 0.53f, 0f);          // where the hose leaves
        const float NozzleHalf = 0.035f;
        const float FarJet = 9f;   // metres: another room
        const float BaseTan = 0.608f;   // tan of half the default 62.6° field of view: the hold is tuned for it

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        static readonly RaycastHit[] hits = new RaycastHit[16];

        sealed class Bottle
        {
            public Transform body, nozzle, lever;
            public Renderer modelHose;
            public Vector3 nozzleRestAt;
            public Quaternion nozzleRestTurn, leverRest;
            public CapsuleCollider floorTrigger;
            public ExtinguisherHose hose;
            public FireExtinguisherFx fx;
            public readonly HeldItemMotion motion = new HeldItemMotion();

            public bool seen;
            public ExtinguisherState state;
            public PlayerMotor carrier;
            public PlayerCarryPose pose;

            // the way from the last place to this one
            public Vector3 fromAt, fromNozzleAt;
            public Quaternion fromTurn, fromNozzleTurn;
            public float moved = 1f, moveSeconds = 0.3f;

            public bool spraying;
            public float squeeze, dryUntil, landedAt = -9f, lastCharge = 1f;
            public Vector2 pull;         // eased wall push-back (x = sideways, y = depth)
        }

        sealed class Lamp
        {
            public Material material;
            public int bottle = -1;
            public float since = -9f;
            public Material[] segments;             // CHARGE LED bar, bottom to top (own copies), empty on an old model
            public Color[] segmentColors;           // each segment's lit colour (from its model material)
            public int litShown = -1;
        }

        FireExtinguisherSystem system;
        FireExtinguisherAudio sound;
        FoamBlobs foam;
        Bottle[] bottles;
        Lamp[] lamps;
        FireExtinguisherTarget[] brackets;
        Pose[] homes, nozzleHomes;
        FireExtinguisherTarget hovered;
        int hoveredBracket = -1;

        PlayerMotor local;
        PlayerAvatar localAvatar;
        Vector3 eye;   // the camera of this peer
        bool armed, wantSpray, sentSpray, barShown;

        public FireExtinguisherConfig Config => system != null ? system.config : null;

        void Start()
        {
            system = GetComponent<FireExtinguisherSystem>();
            FireExtinguisherConfig cfg = system.config;
            IReadOnlyList<FireStationParts> stations = system.Stations;
            int n = stations.Count;
            foam = new FoamBlobs(cfg, TryGetComponent(out FoamSurface seen) ? seen : gameObject.AddComponent<FoamSurface>());
            sound = gameObject.AddComponent<FireExtinguisherAudio>();
            sound.Init(cfg, n);
            foam.Landed += OnLanded;

            bottles = new Bottle[n];
            lamps = new Lamp[n];
            brackets = new FireExtinguisherTarget[n];
            homes = new Pose[n];
            for (int i = 0; i < n; i++)
            {
                FireStationParts s = stations[i];
                // The click box stays at the bracket when the bottle leaves.
                s.bottleCollider.transform.SetParent(s.root, true);
                brackets[i] = s.bottleCollider.gameObject.AddComponent<FireExtinguisherTarget>();
                brackets[i].Init(this, i, false);
                homes[i] = new Pose(s.bottle.position, s.bottle.rotation);

                var b = new Bottle
                {
                    body = s.bottle, nozzle = s.nozzle, lever = s.lever, modelHose = s.hose,
                    nozzleRestAt = s.bottle.InverseTransformPoint(s.nozzle.position),
                    nozzleRestTurn = Quaternion.Inverse(s.bottle.rotation) * s.nozzle.rotation,
                    leverRest = s.lever != null ? s.lever.localRotation : Quaternion.identity,
                    hose = new ExtinguisherHose(transform, cfg.hoseMaterial),
                };
                var go = new GameObject("Extinguisher_FloorTrigger_" + i);
                go.transform.SetParent(transform, false);
                b.floorTrigger = go.AddComponent<CapsuleCollider>();
                b.floorTrigger.isTrigger = true;   // never blocks a hatch or a foot
                b.floorTrigger.radius = 0.13f;
                b.floorTrigger.height = 0.64f;
                b.floorTrigger.center = new Vector3(0f, 0.3f, 0f);
                b.floorTrigger.enabled = false;
                go.AddComponent<FireExtinguisherTarget>().Init(this, i, false);
                bottles[i] = b;

                lamps[i] = new Lamp();
                int segCount = s.gaugeSegments != null ? s.gaugeSegments.Length : 0;
                lamps[i].segments = new Material[segCount];
                lamps[i].segmentColors = new Color[segCount];
                for (int g = 0; g < segCount; g++)
                {
                    Material m = lamps[i].segments[g] = new Material(s.gaugeSegments[g].sharedMaterial);
                    s.gaugeSegments[g].sharedMaterial = m;
                    // red, yellow, green by height (the model's materials are the unlit glass)
                    lamps[i].segmentColors[g] = g < segCount * 0.2f ? new Color(1f, 0.12f, 0.08f) : g < segCount * 0.5f ? new Color(1f, 0.75f, 0.1f) : new Color(0.25f, 1f, 0.3f);
                }
                if (s.lampLens != null && cfg.lampMaterial != null)
                {
                    lamps[i].material = new Material(cfg.lampMaterial);
                    s.lampLens.sharedMaterial = lamps[i].material;
                }
            }
        }

        void OnDisable() => LetLocalGo();

        void OnDestroy()
        {
            foam?.Destroy();
            if (bottles != null)
                foreach (Bottle b in bottles)
                {
                    b?.hose?.Destroy();
                    b?.fx?.Destroy();
                }
            if (lamps != null)
                foreach (Lamp l in lamps)
                    if (l != null && l.material != null) Destroy(l.material);
        }

        // ------------------------------------------------------------ what the crosshair asks

        bool LocalCarries => local != null && system.CarriedBy(local.netId) >= 0;

        public bool CanTake(int bottle) =>
            bottle >= 0 && bottle < system.Count && system[bottle].place != ExtinguisherPlace.Carried && !LocalCarries;

        public bool CanPutBack(int station) => LocalCarries && system.OnStation(station) < 0;

        // The charge shows on the station's sight gauge, not in the label (user decision 2026-12-15).
        public string BottleLabel(int i) => bottles != null && i >= 0 && i < bottles.Length ? "YANGIN TÜPÜ" : null;

        public void SetHovered(FireExtinguisherTarget t, bool on)
        {
            if (on) hovered = t;
            else if (hovered == t) hovered = null;
        }

        public void ClickBottle(int i) => system.RequestTake(i);

        public void ClickBracket(int station)
        {
            armed = false;   // this press hangs the bottle up; it does not spray
            system.RequestPutBack(station);
        }

        // ------------------------------------------------------------ input of the local carrier

        void Update()
        {
            if (bottles == null)
                return;
            NetworkIdentity me = NetworkClient.localPlayer;
            if (me == null)
            {
                local = null;
                return;
            }
            if (local == null || local.netIdentity != me)
            {
                local = me.GetComponent<PlayerMotor>();
                localAvatar = me.GetComponent<PlayerAvatar>();
            }
            int i = local != null ? system.CarriedBy(local.netId) : -1;
            if (i < 0 || i >= bottles.Length)
            {
                LetLocalGo();
                return;
            }
            local.handsFull = true;

            Mouse mouse = Mouse.current;
            Keyboard kb = Keyboard.current;
            bool blocked = local.InputIsBlocked || Ending;
            bool down = !blocked && mouse != null && mouse.leftButton.isPressed;
            // The click that took the bottle (or freed the mouse again) must be let go before it sprays.
            if (blocked)
                armed = false;
            else if (!down)
                armed = true;

            bool press = down && armed && !(hoveredBracket >= 0 && !wantSpray);
            float charge = system.Charge(i);
            if (press && charge <= 0f)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    bottles[i].dryUntil = Time.time + 0.12f;
                    sound.Play(FireExtinguisherAudio.Cue.Dry, bottles[i].body.position);
                }
                press = false;
            }
            wantSpray = press;
            if (wantSpray != sentSpray)
            {
                sentSpray = wantSpray;
                system.RequestSpray(wantSpray);
            }
            if (!blocked && kb != null && kb.gKey.wasPressedThisFrame)
            {
                armed = false;
                system.RequestSetDown();
            }
        }

        void LetLocalGo()
        {
            armed = wantSpray = sentSpray = false;
            if (local != null)
                local.handsFull = false;
        }

        // The ending films move the camera: nothing hangs in front of it then.
        static bool Ending => EndingRun.Any || OutroDirector.Playing;

        // ------------------------------------------------------------ picture

        void LateUpdate()
        {
            if (bottles == null)
                return;
            float dt = Time.deltaTime;
            hoveredBracket = -1;
            Camera cam = localAvatar != null ? Camera.main : null;
            if (cam != null)
                eye = cam.transform.position;
            int count = Mathf.Min(system.Count, bottles.Length);
            for (int i = 0; i < count; i++)
                StepBottle(i, dt);
            if (count > 0)
                StepStations();
            foam.StepAndDraw(eye);
            ShowBar();
        }

        void StepBottle(int i, float dt)
        {
            Bottle b = bottles[i];
            FireExtinguisherConfig cfg = system.config;
            ExtinguisherState s = system[i];
            if (!b.seen || s.place != b.state.place || s.station != b.state.station || s.carrier != b.state.carrier)
                Moved(i, b, s);
            b.state = s;
            float charge = system.Charge(i);

            bool carried = s.place == ExtinguisherPlace.Carried;
            if (carried && b.carrier == null)
            {
                b.carrier = FireExtinguisherSystem.PlayerOf(s.carrier);
                b.pose = b.carrier != null ? b.carrier.GetComponentInChildren<PlayerCarryPose>() : null;
            }
            if (carried && b.carrier == null)
                return;   // the carrier has not arrived on this peer yet
            bool mine = carried && b.carrier.isLocalPlayer;

            // Foam on or off. The carrier's own picture does not wait for the server.
            bool on = carried && charge > 0f && (mine ? wantSpray : s.spraying);
            float flow = on ? ExtinguisherCharge.Flow(charge, NetworkTime.time) : 0f;
            float shake = GameSettings.ReducedMotion ? 0f : GameSettings.CameraShake;
            float swing = GameSettings.ReducedMotion ? 0.3f : 1f;

            // Where it belongs now.
            Vector3 at, nozzleAt, aim;
            Quaternion turn, nozzleTurn;
            if (mine && !Ending && Camera.main != null)
                HoldInView(b, cfg, Camera.main, charge, flow, swing, shake, dt, out at, out turn, out nozzleAt, out nozzleTurn, out aim);
            else if (carried)
                HoldInHands(b, cfg, flow, out at, out turn, out nozzleAt, out nozzleTurn, out aim);
            else
            {
                if (s.place == ExtinguisherPlace.Station && s.station >= 0 && s.station < homes.Length)
                {
                    at = homes[s.station].position;
                    turn = homes[s.station].rotation;
                }
                else
                {
                    at = s.position;
                    turn = Quaternion.Euler(0f, s.yaw, 0f) * ModelTurn;
                    // Set down: it rocks on its rim and stands still.
                    float k = Time.time - b.landedAt;
                    if (k >= 0f && k < 0.6f)
                        turn = Quaternion.AngleAxis(6f * Mathf.Exp(-8f * k) * Mathf.Cos(26f * k), Vector3.right) * turn;
                }
                nozzleAt = at + turn * b.nozzleRestAt;
                nozzleTurn = turn * b.nozzleRestTurn;
                aim = Vector3.down;
            }
            if (b.pose != null && carried)
                b.pose.Hold(cfg.bodyHandle, cfg.bodyNozzle);

            // On the way there.
            if (b.moved < 1f)
            {
                b.moved = Mathf.Min(1f, b.moved + dt / Mathf.Max(0.05f, b.moveSeconds));
                float e = 1f - (1f - b.moved) * (1f - b.moved);          // fast out of the bracket, soft into the hand
                if (!carried)
                    e = b.moved * b.moved * (3f - 2f * b.moved);
                Vector3 arc = Vector3.up * (Mathf.Sin(b.moved * Mathf.PI) * cfg.moveArc);
                at = Vector3.Lerp(b.fromAt, at, e) + arc;
                turn = Quaternion.Slerp(b.fromTurn, turn, e);
                nozzleAt = Vector3.Lerp(b.fromNozzleAt, nozzleAt, e) + arc;
                nozzleTurn = Quaternion.Slerp(b.fromNozzleTurn, nozzleTurn, e);
                if (b.moved >= 1f)
                    Arrived(b, s, mine);
            }
            b.body.SetPositionAndRotation(at, turn);
            b.nozzle.SetPositionAndRotation(nozzleAt, nozzleTurn);

            // Lever.
            float squeezeGoal = on || Time.time < b.dryUntil ? 1f : 0f;
            b.squeeze = Mathf.MoveTowards(b.squeeze, squeezeGoal, dt / (squeezeGoal > 0f ? 0.035f : 0.09f));
            if (b.lever != null)
                b.lever.localRotation = b.leverRest * Quaternion.AngleAxis(cfg.leverDegrees * b.squeeze, Vector3.right);

            // Hose: the model's own one fits only at rest.
            bool loose = carried || b.moved < 1f;
            if (b.modelHose != null && b.modelHose.enabled == loose)
                b.modelHose.enabled = !loose;
            b.hose.SetVisible(loose);
            Quaternion upright = turn * Quaternion.Inverse(ModelTurn);
            Vector3 nozzleDir = nozzleTurn * Vector3.back;
            if (loose)
            {
                Vector3 head = at + upright * HeadPoint;
                Vector3 nozzleBack = nozzleAt - nozzleDir * NozzleHalf;
                Vector3 side = Vector3.ProjectOnPlane(nozzleBack - head, upright * Vector3.up);
                side = side.sqrMagnitude > 1e-5f ? side.normalized : upright * Vector3.left;
                Vector3 outDir = (side + upright * Vector3.up * 0.25f).normalized;
                b.hose.Draw(head + side * 0.025f, outDir, nozzleBack, nozzleDir, cfg.hoseRadius, 0.004f * flow * shake);
            }

            Spray(i, b, cfg, on, flow, charge, mine, shake, nozzleAt + nozzleDir * NozzleHalf, aim, dt);

            bool filling = s.place == ExtinguisherPlace.Station && charge < 1f;
            if (s.place == ExtinguisherPlace.Station && b.lastCharge < 1f && charge >= 1f)
                sound.Play(FireExtinguisherAudio.Cue.Full, at);
            b.lastCharge = charge;
            sound.Step(i, on ? nozzleAt : at, flow, charge, filling, dt);

            b.floorTrigger.enabled = s.place == ExtinguisherPlace.Floor;
            if (b.floorTrigger.enabled)
                b.floorTrigger.transform.position = s.position;
        }

        // The state says it is somewhere else now: start the way there (a first look, or a late join, just puts it there).
        void Moved(int i, Bottle b, in ExtinguisherState s)
        {
            if (b.pose != null)
                b.pose.Release();
            bool wasCarried = b.seen && b.state.place == ExtinguisherPlace.Carried;
            bool first = !b.seen;
            b.seen = true;
            b.carrier = FireExtinguisherSystem.PlayerOf(s.carrier);
            b.pose = b.carrier != null ? b.carrier.GetComponentInChildren<PlayerCarryPose>() : null;
            b.motion.Reset();
            b.pull = Vector2.zero;
            b.lastCharge = system.Charge(i);
            b.landedAt = -9f;
            if (first)
            {
                b.moved = 1f;
                return;
            }
            FireExtinguisherConfig cfg = system.config;
            b.fromAt = b.body.position;
            b.fromTurn = b.body.rotation;
            b.fromNozzleAt = b.nozzle.position;
            b.fromNozzleTurn = b.nozzle.rotation;
            b.moved = 0f;
            b.moveSeconds = s.place == ExtinguisherPlace.Carried ? cfg.takeSeconds
                            : s.place == ExtinguisherPlace.Station ? cfg.putBackSeconds : cfg.dropSeconds;
            if (s.place == ExtinguisherPlace.Carried && !wasCarried)
                sound.Play(FireExtinguisherAudio.Cue.Grab, b.fromAt);
        }

        void Arrived(Bottle b, in ExtinguisherState s, bool mine)
        {
            switch (s.place)
            {
                case ExtinguisherPlace.Carried:
                    if (mine)
                        b.motion.Push(new Vector3(0f, -0.32f, 0f));   // the weight lands in the hands
                    break;
                case ExtinguisherPlace.Station:
                    sound.Play(FireExtinguisherAudio.Cue.Hang, b.body.position);
                    break;
                default:
                    b.landedAt = Time.time;
                    sound.Play(FireExtinguisherAudio.Cue.SetDown, b.body.position);
                    break;
            }
        }

        void Spray(int i, Bottle b, FireExtinguisherConfig cfg, bool on, float flow, float charge, bool mine, float shake,
                   Vector3 tip, Vector3 aim, float dt)
        {
            if (on && !b.spraying)
            {
                b.fx ??= new FireExtinguisherFx(transform, cfg);
                b.fx.Blast(tip, aim);
                sound.Play(FireExtinguisherAudio.Cue.Squeeze, tip);
                sound.Play(FireExtinguisherAudio.Cue.Blast, tip, Mathf.Lerp(0.4f, 1f, charge));
                if (mine)
                {
                    b.motion.Push(new Vector3(Random.Range(-0.04f, 0.04f), 0.07f, -cfg.recoilKick));
                    ViewKick.Add(cfg.viewKick * shake, Random.Range(-3f, 3f) * shake);
                }
            }
            else if (!on && b.spraying && b.fx != null)
            {
                bool empty = charge <= 0.01f;
                b.fx.Dribble(empty);
                sound.Play(empty ? FireExtinguisherAudio.Cue.Sputter : FireExtinguisherAudio.Cue.LetGo, tip);
            }
            b.spraying = on;
            if (b.fx != null && b.fx.Step(on, flow, charge, tip, aim, b.carrier != null ? b.carrier.transform : null, foam, dt,
                                            (tip - eye).sqrMagnitude > FarJet * FarJet))
                sound.Play(FireExtinguisherAudio.Cue.Drip, tip);
        }

        void OnLanded(Vector3 at) => sound.Play(FireExtinguisherAudio.Cue.Splat, at);

        // ------------------------------------------------------------ the two ways to hold it

        // In front of the carrier's own eyes: low on the right, the nozzle beside the crosshair.
        void HoldInView(Bottle b, FireExtinguisherConfig cfg, Camera cam, float charge, float flow, float swing, float shake, float dt,
                        out Vector3 at, out Quaternion turn, out Vector3 nozzleAt, out Quaternion nozzleTurn, out Vector3 aim)
        {
            Transform eye = cam.transform;
            b.motion.Step(cfg, eye.rotation, b.carrier.PlanarSpeed, charge, flow, swing, shake, dt);

            // Another field of view (the setting, or the zoom) must not push it off the screen.
            float f = Mathf.Clamp(Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / BaseTan, 0.55f, 1.5f);
            Vector3 handle = Vector3.Scale(cfg.viewHandle, new Vector3(f, f, 1f));
            Vector3 nozzle = Vector3.Scale(cfg.viewNozzle, new Vector3(f, f, 1f));

            // Close to a wall it is pulled in, not pushed through.
            float sideRoom = Room(eye.position, eye.right, handle.x + 0.1f);
            float frontRoom = Room(eye.position, eye.forward, handle.z + 0.12f);
            var goal = new Vector2(Mathf.Clamp(sideRoom, -0.16f, 0f), Mathf.Clamp(frontRoom, -0.44f, 0f));
            b.pull = Vector2.Lerp(b.pull, goal, 1f - Mathf.Exp(-16f * dt));
            var pull = new Vector3(b.pull.x, b.pull.y * 0.28f, b.pull.y);
            handle += pull + b.motion.Offset;
            nozzle += new Vector3(b.pull.x * 0.5f, b.pull.y * 0.12f, b.pull.y * 0.8f) + b.motion.Offset * 0.8f;

            Quaternion upright = eye.rotation * b.motion.Tilt * Quaternion.Euler(cfg.viewEuler.x, 0f, cfg.viewEuler.z)
                                 * Quaternion.AngleAxis(cfg.viewEuler.y, Vector3.up);
            at = eye.TransformPoint(handle) - upright * HandlePoint;
            turn = upright * ModelTurn;

            // The nozzle looks at the point under the crosshair.
            float far = cfg.aimDistance + Room(eye.position, eye.forward, cfg.aimDistance);
            Vector3 back = eye.TransformPoint(nozzle);
            aim = (eye.position + eye.forward * Mathf.Max(0.9f, far) - back).normalized;
            nozzleAt = back + aim * NozzleHalf;
            nozzleTurn = Quaternion.LookRotation(aim, eye.up) * NozzleTurn;
        }

        // In a player's hands, as the others see it (and in the ending films).
        static void HoldInHands(Bottle b, FireExtinguisherConfig cfg, float flow,
                                out Vector3 at, out Quaternion turn, out Vector3 nozzleAt, out Quaternion nozzleTurn, out Vector3 aim)
        {
            Transform root = b.carrier.transform;
            Vector3 right = Vector3.zero, left = Vector3.zero;
            if (b.pose != null)
            {
                right = b.pose.HandOffset(true);
                left = b.pose.HandOffset(false);
            }
            Vector3 shiver = flow > 0f ? Random.insideUnitSphere * (cfg.shiver * flow) : Vector3.zero;
            Quaternion upright = root.rotation * Quaternion.Euler(cfg.bodyEuler);
            at = root.TransformPoint(cfg.bodyHandle) + right + shiver - upright * HandlePoint;
            at.y = Mathf.Max(at.y, root.position.y + 0.02f);   // crouching: not through the deck
            turn = upright * ModelTurn;

            Quaternion look = FireExtinguisherSystem.LookOf(b.carrier);
            Vector3 eye = b.carrier.cameraPivot != null ? b.carrier.cameraPivot.position : root.position + Vector3.up * 1.6f;
            Vector3 back = root.TransformPoint(cfg.bodyNozzle) + left + shiver;
            aim = (eye + look * Vector3.forward * cfg.aimDistance - back).normalized;
            nozzleAt = back + aim * NozzleHalf;
            nozzleTurn = Quaternion.LookRotation(aim, Vector3.up) * NozzleTurn;
        }

        // 0 when the way is free for length metres, else how much is missing (negative).
        static float Room(Vector3 from, Vector3 dir, float length)
        {
            int n = Physics.RaycastNonAlloc(from, dir, hits, length, ~0, QueryTriggerInteraction.Ignore);
            float best = length;
            for (int k = 0; k < n; k++)
                if (hits[k].distance < best && !(hits[k].collider is CharacterController))
                    best = hits[k].distance;
            return best - length;
        }

        // ------------------------------------------------------------ brackets, lamps, bar

        void StepStations()
        {
            IReadOnlyList<FireStationParts> stations = system.Stations;
            FireExtinguisherConfig cfg = system.config;
            for (int st = 0; st < lamps.Length; st++)
            {
                int bottle = system.OnStation(st);
                Collider box = stations[st].bottleCollider;
                // An empty bracket is only something to click on; it does not stop anybody.
                if (box.isTrigger != bottle < 0)
                    box.isTrigger = bottle < 0;
                brackets[st].Init(this, bottle < 0 ? st : bottle, bottle < 0);
                if (bottle < 0 && hovered == brackets[st] && CanPutBack(st))
                    hoveredBracket = st;

                Lamp l = lamps[st];
                if (bottle != l.bottle)
                {
                    l.bottle = bottle;
                    l.since = Time.time;
                }
                StepGauge(l, bottle);
                if (l.material == null)
                    continue;
                float light = 0f;
                Color c = cfg.lampFilling;
                if (bottle >= 0)
                {
                    float charge = system.Charge(bottle), t = Time.time - l.since - cfg.putBackSeconds;
                    if (charge >= 1f)
                    {
                        c = cfg.lampFull;
                        light = t >= 0f ? 1f : 0f;
                    }
                    else if (t < 0f)
                        light = 0f;
                    else if (t < 0.5f && !GameSettings.ReducedMotion)
                        light = (t > 0.06f && t < 0.12f) || (t > 0.26f && t < 0.38f) ? 0.9f : 0.05f;   // an old bulb catches twice
                    else
                        light = GameSettings.ReducedMotion ? 0.8f : 0.55f + 0.45f * Mathf.Sin((t - 0.5f) * Mathf.PI * 2f * 0.9f);
                }
                l.material.SetColor(BaseColorId, Color.Lerp(c * 0.16f, c * 0.6f, light));
                l.material.SetColor(EmissionId, c * (cfg.lampEmission * light));
            }
        }

        // CHARGE LED bar: one segment per 10 %, the top lit one blinks while the bottle fills; dark with no bottle.
        void StepGauge(Lamp l, int bottle)
        {
            int n = l.segments.Length;
            if (n == 0)
                return;
            float charge = bottle >= 0 ? system.Charge(bottle) : 0f;
            int lit = bottle >= 0 ? Mathf.Clamp(Mathf.CeilToInt(charge * n - 0.001f), charge > 0f ? 1 : 0, n) : 0;
            bool filling = bottle >= 0 && charge < 1f && !GameSettings.ReducedMotion;
            bool blinkOff = filling && Mathf.Repeat(Time.time, 0.8f) > 0.5f;
            int state = lit * 2 + (blinkOff ? 1 : 0);
            if (state == l.litShown)
                return;
            l.litShown = state;
            float glow = system.config.lampEmission;
            for (int g = 0; g < n; g++)
            {
                bool on = g < lit && !(blinkOff && g == lit - 1);
                Color c = l.segmentColors[g];
                l.segments[g].SetColor(BaseColorId, on ? c : c * 0.12f);
                l.segments[g].SetColor(EmissionId, on ? c * glow : Color.black);
            }
        }

        // Written after the exit wheel's own Update, which clears the same bar every frame (a carrier cannot use it).
        void ShowBar()
        {
            int i = local != null ? system.CarriedBy(local.netId) : -1;
            bool show = i >= 0 && !Ending;
            if (!show && !barShown)
                return;
            barShown = show;
            if (localAvatar != null && localAvatar.Hud != null)
                localAvatar.Hud.SetProgress(show ? Mathf.Max(0.005f, system.Charge(i)) : 0f);
        }
    }
}
