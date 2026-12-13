using Mirror;
using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The submarine's movement (MAIN_GDD: Sürüş): the notched speed lever sets the speed, the wheel turns the
    /// heading, the nose lever tilts the bow up or down so the submarine climbs or dives (between depth limits).
    /// While moving the hull sways gently and banks into turns (visual only).
    /// Server-authoritative: the server integrates speed, nose, heading, position and depth from the controls;
    /// clients predict with the controls they see and pull toward the server values.
    /// </summary>
    /// <remarks>
    /// The cabin never moves. The environment root (Env_UnderwaterWorld) is placed at the inverse of the
    /// submarine's virtual pose (position, heading, nose, roll) every frame on every peer, so players keep walking
    /// on a static floor and their NetworkTransforms are untouched. Sway and bank are computed on each peer from
    /// synced values and <see cref="NetworkTime.time"/>, so both peers see the same motion without extra traffic.
    /// World-space particles (marine snow, hull bubbles) are switched to the environment's simulation space so they
    /// stream past the glass, and die at the cabin volume. The skybox turns with the heading (<c>_UP_WorldYaw</c>).
    /// Each control (wheel, speed lever, nose lever) is held by one player at a time while they keep the left mouse
    /// button down on it (netId of their player object); commands need no authority because the drive is a scene
    /// object; the server checks the sender and range.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class SubmarineDrive : NetworkBehaviour
    {
        static readonly int WorldYawId = Shader.PropertyToID("_UP_WorldYaw");
        const int ControlCount = 3;

        public SubmarineDriveSettings settings;

        [Tooltip("Environment root that is moved instead of the submarine. Found by name when empty.")]
        public Transform worldRoot;
        public string worldRootName = "Env_UnderwaterWorld";

        [Tooltip("World-space particle systems to move into the environment's space (found by name when empty).")]
        public string[] streamingParticleRoots = { "Outside_Water", "Env_SubExterior" };

        [Header("Controls")]
        [Tooltip("The speed lever (Helm_Levers › SKOR) and the nose lever (Helm_Levers › DIFF).")]
        public HelmLever speedLever;
        public HelmLever noseLever;

        [Header("Cabin particle kill volume")]
        [Tooltip("Submarine root; its cabin collider group gives the volume outside particles may not enter.")]
        public string submarineName = "UnderPressure_Submarine";
        [Tooltip("Child of the submarine whose colliders (floor, walls, ceiling) enclose the cabin.")]
        public string cabinCollidersName = "Interior_Collision";
        [Tooltip("Extra margin around the cabin volume, metres.")]
        public float cabinKillMargin = 0.05f;
        [Tooltip("The volume itself, when the scene has one (SubmarineV2: a capsule around the pressure hull and the bow dome). Empty: a box is made from the cabin colliders.")]
        public Collider cabinKillVolume;

        [Header("Hull collision")]
        [Tooltip("Off where there is nothing to hit yet (SubmarineV2: open water until the first map is made).")]
        public bool hullCollision = true;
        [Tooltip("Groups under the environment root that get no collision (fish, volumes, seagrass, kelp and corals).")]
        public string[] collisionSkipGroups = { "Life", "Env_Underwater_Volume", "Flora" };
        [Tooltip("The canyon network (passages, clearings, station): the submarine may not leave it. Written by the world builder.")]
        public CanyonMapData canyonMap;
        [Tooltip("Groups that are the sea floor: they keep their real (concave) shape; every other rock collides as its convex hull.")]
        public string[] collisionFloorGroups = { "Seabed" };
        [Tooltip("Plays the hull impact sound and camera shake on every peer. Found on this object when empty.")]
        public HullImpactFeel impactFeel;

        // ---- server state
        /// <summary>Heading, degrees (0 = the start direction, +Z; positive = turned right).</summary>
        [SyncVar] public float heading;
        /// <summary>Position on the sea floor plane (x, z), metres.</summary>
        [SyncVar] public Vector2 position;
        /// <summary>Height relative to the start, metres (negative = deeper).</summary>
        [SyncVar] public float depth;
        /// <summary>Current forward speed, m/s.</summary>
        [SyncVar] public float speed;
        /// <summary>Current nose angle, degrees (positive = nose down).</summary>
        [SyncVar] public float nose;

        /// <summary>Wheel angle, degrees (positive = steer right).</summary>
        [SyncVar] public float wheel;
        /// <summary>Speed lever notch (0 = Stop … last = Full).</summary>
        [SyncVar] public int speedNotch = -1;
        /// <summary>Nose lever, -1 … 1 (positive = nose down).</summary>
        [SyncVar] public float noseTarget;

        /// <summary>netId of the player holding each control, 0 when free.</summary>
        [SyncVar] public uint helmOwner;
        [SyncVar] public uint speedOwner;
        [SyncVar] public uint noseOwner;

        /// <summary>How hard the hull is grinding along rock right now, 0–1 (drives the scraping bumps and shake).</summary>
        [SyncVar] public float scrape;
        /// <summary>Engine held (the start-of-game tutorial): the submarine stays still whatever the speed lever says;
        /// when released it speeds up to the lever's notch as usual. Set on the server.</summary>
        [SyncVar] public bool engineHeld;
        /// <summary>Server-set: the autopilot is turning the wheel (a mandatory event runs and nobody holds the wheel).</summary>
        [SyncVar] public bool eventAssist;
        /// <summary>Past the canyon's end, in the open ocean: the submarine rises to the surface by itself and the
        /// controls no longer steer it (MAIN_GDD: Kanyon ağı › Çıkış). Set on the server.</summary>
        [SyncVar] public bool surfacing;
        /// <summary>The hull has reached the sea surface: the game ends here and the cutscene starts. Set on the server.</summary>
        [SyncVar(hook = nameof(OnSurfacedChanged))] public bool surfaced;
        /// <summary>Raised on every peer when the submarine reaches the surface (hook for the ending cutscene).</summary>
        public event System.Action Surfaced;
        float surfaceRise;   // current extra climb while surfacing, m/s

        // ---- simulated (predicted on clients)
        float simHeading, simDepth, simSpeed, simNose;
        Vector2 simPosition;
        float bankRoll;
        readonly SubmarineCollision collision = new SubmarineCollision();
        readonly CanyonLane lane = new CanyonLane();
        Vector3 recoil;          // knock-back after a hard hit, simulation space, m/s
        float yawRecoil;         // the bow kicked away from the rock, degrees per second
        float nextRecoilTime;
        float contactMemory;
        float lastMoveSpeed;     // how fast the hull really moved last step, m/s
        public CanyonLane Lane => lane;
        /// <summary>Editor checks: deepest overlap of the hull with rock seen after any step, metres.</summary>
        public float DebugMaxPenetration { get; set; }
        float nextImpactTime;
        float lastTouchTime = -10f;
        float simClock;
        public SubmarineCollision Collision => collision;
        /// <summary>True while the hull rests against rock (this peer's simulation).</summary>
        public bool Touching { get; private set; }

        readonly bool[] hasPreview = new bool[ControlCount];
        readonly float[] previewValue = new float[ControlCount];
        IHelmControl[] controls;

        // ---- public read-outs (gauges, camera)
        public float SimHeading => simHeading;
        public float SimDepth => simDepth;

        UnderPressure.Wire.WireCabinetStation helmWires;

        /// <summary>
        /// The helm wiring is broken (MAIN_GDD: Dümen elektriği): the wheel is locked where it stands — it cannot be
        /// grabbed or turned and the autopilot does not run — until the cables are plugged back correctly.
        /// </summary>
        public bool HelmLocked
        {
            get
            {
                if (helmWires == null) helmWires = FindAnyObjectByType<UnderPressure.Wire.WireCabinetStation>();
                return helmWires != null && helmWires.FaultActive;
            }
        }

        readonly HelmAutopilot autopilot = new HelmAutopilot();
        bool autopilotCancelled;   // a player took the wheel during this event
        bool autopilotCentring;    // the event ended: bring the wheel back to the middle

        /// <summary>Server: the autopilot is steering now (for checks).</summary>
        public bool AutopilotActive => eventAssist;

        /// <summary>
        /// Server: while a mandatory event runs and nobody holds the wheel, the helm turns the wheel itself toward the
        /// nearest passage, slowly (MAIN_GDD: Sürüş). Taking the wheel switches it off until the event is over; when the
        /// event ends the wheel is brought back to the middle unless a player has it.
        /// </summary>
        void ServerAutopilot(float dt)
        {
            // A helm wiring fault locks the wheel: nobody steers, not even the autopilot (user, 2026-11-29).
            if (HelmLocked && helmOwner != 0)
                helmOwner = 0;   // whoever held it loses it
            bool eventOn = !HelmLocked && settings.autopilotDuringEvents && UnderPressure.Events.MandatoryEventDirector.AnyRunning
                           && !surfacing && !engineHeld;
            if (!eventOn)
            {
                if (eventAssist)
                {
                    eventAssist = false;
                    autopilotCentring = helmOwner == 0;
                }
                autopilotCancelled = false;
                if (autopilotCentring)
                {
                    if (helmOwner != 0 || Mathf.Abs(wheel) < 0.05f)
                    {
                        autopilotCentring = false;
                        if (helmOwner == 0) wheel = 0f;
                    }
                    else
                        wheel = Mathf.MoveTowards(wheel, 0f, settings.autopilotWheelRate * dt);
                }
                return;
            }
            if (helmOwner != 0 && eventAssist)
            {
                autopilotCancelled = true;   // the player has taken over: manual until the event ends
                Debug.Log("[Helm] a player took the wheel: autopilot off until the event ends.");
            }
            bool on = !autopilotCancelled && helmOwner == 0;
            if (on && !eventAssist)
            {
                autopilot.Reset();
                autopilotCentring = false;
                Debug.Log("[Helm] event running: autopilot steers along the nearest passage.");
            }
            if (eventAssist != on) eventAssist = on;
            if (!on)
                return;
            float goal = autopilot.WheelGoal(canyonMap, simPosition, simHeading, settings, (float)NetworkTime.time, dt);
            wheel = Mathf.MoveTowards(wheel, Mathf.Clamp(goal, -settings.wheelMax, settings.wheelMax),
                                      settings.autopilotWheelRate * dt);
        }
        public float SimSpeed => simSpeed;
        public float SimNose => simNose;
        /// <summary>The simulated position (x, depth, z), simulation space.</summary>
        public Vector3 SimPosition3 => new Vector3(simPosition.x, simDepth, simPosition.y);
        /// <summary>Visual hull roll, degrees (Unity Z: negative = right side down).</summary>
        public float Roll { get; private set; }
        /// <summary>Visual hull pitch, degrees (Unity X: positive = nose down).</summary>
        public float Pitch { get; private set; }

        /// <summary>Wheel angle to draw: the holder's own input on their machine, the synced value elsewhere.</summary>
        public float VisualWheel => VisualValue(HelmControlId.Wheel);
        public bool HelmFree => helmOwner == 0;

        public IHelmControl[] Controls
        {
            get
            {
                if (controls == null)
                {
                    var list = new System.Collections.Generic.List<IHelmControl>();
                    HelmWheel w = GetComponent<HelmWheel>();
                    if (w != null) list.Add(w);
                    if (speedLever != null) list.Add(speedLever);
                    if (noseLever != null) list.Add(noseLever);
                    controls = list.ToArray();
                }
                return controls;
            }
        }

        void Start()
        {
            if (worldRoot == null)
                worldRoot = SeaLifeUtil.FindRoot(worldRootName);
            MoveParticlesIntoWorldSpace();
            if (impactFeel == null)
                impactFeel = GetComponent<HullImpactFeel>();
            if (hullCollision && worldRoot != null && settings != null)
            {
                collision.Build(worldRoot, SeaLifeUtil.FindRoot(submarineName), collisionSkipGroups, collisionFloorGroups, settings.hullMargin,
                    settings.maxBank + settings.swayRoll * 1.5f, settings.swayPitch);
                if (collision.Ready)
                    lane.Build(canyonMap, collision.HullHalfWidth);
            }
            if (Authoritative && settings != null && speedNotch < 0)
            {
                speedNotch = Mathf.Clamp(settings.startNotch, 0, settings.NotchCount - 1);
                speed = settings.NotchSpeed(speedNotch);
            }
            simHeading = heading;
            simPosition = position;
            simDepth = depth;
            simSpeed = speed;
            simNose = nose;
        }

        // ------------------------------------------------------------------ particles

        void MoveParticlesIntoWorldSpace()
        {
            if (worldRoot == null)
                return;
            Collider cabinKill = cabinKillVolume != null ? cabinKillVolume : BuildCabinKillVolume();
            foreach (string rootName in streamingParticleRoots)
            {
                Transform t = FindAnywhere(rootName);
                if (t == null)
                    continue;
                foreach (ParticleSystem ps in t.GetComponentsInChildren<ParticleSystem>(true))
                {
                    ParticleSystem.MainModule main = ps.main;
                    if (main.simulationSpace != ParticleSystemSimulationSpace.World)
                        continue;
                    main.simulationSpace = ParticleSystemSimulationSpace.Custom;
                    main.customSimulationSpace = worldRoot;
                    ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
                    if (vel.enabled && vel.space == ParticleSystemSimulationSpace.World)
                        vel.space = ParticleSystemSimulationSpace.Local;   // keep "up" as up

                    // The water streams past the hull, so snow and bubbles would drift through the cabin:
                    // they die where they meet the cabin volume (behind the glass).
                    if (cabinKill != null)
                    {
                        ParticleSystem.TriggerModule trigger = ps.trigger;
                        trigger.enabled = true;
                        trigger.SetCollider(0, cabinKill);
                        trigger.enter = ParticleSystemOverlapAction.Kill;
                        trigger.inside = ParticleSystemOverlapAction.Kill;
                        trigger.exit = ParticleSystemOverlapAction.Ignore;
                        trigger.outside = ParticleSystemOverlapAction.Ignore;
                        trigger.radiusScale = 1f;
                    }
                }
            }
        }

        /// <summary>
        /// A trigger box around the cabin interior (the union of the cabin collider group's bounds plus a margin),
        /// made at runtime on the submarine root. Only the particle trigger modules use it; it is on the
        /// Ignore Raycast layer and blocks nothing (triggers do not stop CharacterControllers).
        /// </summary>
        BoxCollider BuildCabinKillVolume()
        {
            Transform sub = SeaLifeUtil.FindRoot(submarineName);
            Transform group = sub != null ? FindChild(sub, cabinCollidersName) : null;
            if (group == null)
            {
                Debug.LogWarning("[Drive] cabin colliders not found: " + submarineName + "/" + cabinCollidersName);
                return null;
            }
            bool any = false;
            Bounds b = default;
            foreach (Collider c in group.GetComponentsInChildren<Collider>(true))
            {
                if (c.isTrigger) continue;
                if (!any) { b = c.bounds; any = true; } else b.Encapsulate(c.bounds);
            }
            if (!any)
                return null;
            b.Expand(cabinKillMargin * 2f);

            var go = new GameObject("Cabin_ParticleKill");
            go.layer = 2;   // Ignore Raycast
            go.transform.SetParent(sub, false);
            go.transform.SetPositionAndRotation(b.center, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(b.size.x / sub.lossyScale.x, b.size.y / sub.lossyScale.y, b.size.z / sub.lossyScale.z);
            return box;
        }

        static Transform FindChild(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name)
                    return t;
            return null;
        }

        static Transform FindAnywhere(string name)
        {
            Transform root = SeaLifeUtil.FindRoot(name);
            if (root != null)
                return root;
            foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
                if (t.name == name && t.gameObject.scene.IsValid())
                    return t;
            return null;
        }

        // ------------------------------------------------------------------ simulation

        bool Authoritative => isServer || (!NetworkClient.active && !NetworkServer.active);

        void Update()
        {
            if (settings == null)
                return;
            Step(Time.deltaTime);
        }

        /// <summary>One simulation step (also called by the Editor checks with a fixed dt to replay 60 fps).</summary>
        void Step(float dt)
        {
            simClock += dt;
            if (Authoritative)
            {
                if (isServer)
                    FreeLeftControls();
                if (!surfacing && PastCanyonEnd())
                    surfacing = true;
                if (isServer)
                    ServerAutopilot(dt);
                SubmarineCollision.Result hit = Integrate(wheel, Mathf.Max(0, speedNotch), noseTarget, dt);
                if (surfacing && !surfaced && simDepth >= settings.surfaceHeight - 0.01f)
                {
                    surfaced = true;
                    if (!isServer) OnSurfacedChanged(false, true);   // offline: no hook from the network
                }
                // Only a new contact is a hit: pressing on along the rock makes no more sounds.
                // (Free of the rock for a moment before it; resting against it flickers in and out of contact.)
                bool newContact = hit.touching && simClock - lastTouchTime > settings.impactRearm;
                if (hit.touching)
                    lastTouchTime = simClock;
                if (newContact && hit.impactSpeed >= settings.impactMinSpeed && simClock >= nextImpactTime)
                {
                    nextImpactTime = simClock + settings.impactCooldown;
                    float strength = Mathf.Clamp01(hit.impactSpeed / Mathf.Max(0.1f, settings.MaxSpeed));
                    if (isServer) RpcHullImpact(strength);
                    else if (impactFeel != null) impactFeel.Play(strength);   // offline
                }
                // Grinding along rock: every peer bumps and shakes from this value (HullImpactFeel).
                float scrapeGoal = 0f;
                if (contactMemory > 0f)
                {
                    float push = settings.NotchSpeed(Mathf.Max(0, speedNotch));
                    scrapeGoal = Mathf.Clamp01((lastMoveSpeed + 0.5f * push) / Mathf.Max(0.1f, settings.MaxSpeed));
                    if (scrapeGoal < 0.08f) scrapeGoal = 0f;
                }
                float sc = Mathf.MoveTowards(scrape, scrapeGoal, 4f * dt);
                if (Mathf.Abs(sc - scrape) > 0.04f || (sc == 0f && scrape != 0f) || (sc == scrapeGoal && sc != scrape))
                    scrape = sc;
                heading = simHeading;
                position = simPosition;
                depth = simDepth;
                speed = simSpeed;
                nose = simNose;
            }
            else
            {
                // Predict with the controls we see (our own input while we hold one), then pull toward the server.
                Integrate(VisualWheel, Mathf.RoundToInt(VisualValue(HelmControlId.Speed)), VisualValue(HelmControlId.Nose), dt);
                float k = 1f - Mathf.Exp(-settings.correctionRate * dt);
                simHeading = Mathf.LerpAngle(simHeading, heading, k);
                simPosition = Vector2.Lerp(simPosition, position, k);
                simDepth = Mathf.Lerp(simDepth, depth, k);
                simSpeed = Mathf.Lerp(simSpeed, speed, k);
                simNose = Mathf.Lerp(simNose, nose, k);
            }

            if (impactFeel != null)
                impactFeel.SetScrape(scrape);
            UpdateAttitude(dt);
            ApplyWorldPose();
        }

        /// <summary>The bow is past the canyon's end, out in the open ocean (the map's exit node), by surfaceTriggerPastRim.</summary>
        bool PastCanyonEnd()
        {
            CanyonMapData.Node exit = canyonMap != null ? canyonMap.Station : null;
            return exit != null && simPosition.y > exit.pos.y - exit.radius + settings.surfaceTriggerPastRim;
        }

        /// <summary>
        /// Dev only (MandatoryEventDevKeys F4, host): puts the boat 1 m past the exit's surfacing point in the open ocean,
        /// so it surfaces in ~11 s and the victory finale plays without sailing the whole canyon.
        /// </summary>
        public void ServerDevJumpToExit()
        {
            CanyonMapData.Node exit = canyonMap != null ? canyonMap.Station : null;
            if (!Authoritative || exit == null || settings == null || surfacing)
                return;
            simPosition = new Vector2(exit.pos.x, exit.pos.y - exit.radius + settings.surfaceTriggerPastRim + 1f);
            position = simPosition;
        }

        void OnSurfacedChanged(bool _, bool now)
        {
            if (now)
                Surfaced?.Invoke();
        }

        float TopLimit => surfacing ? settings.surfaceHeight : settings.maxDepth;

        void FreeLeftControls()
        {
            if (helmOwner != 0 && !NetworkServer.spawned.ContainsKey(helmOwner)) helmOwner = 0;
            if (speedOwner != 0 && !NetworkServer.spawned.ContainsKey(speedOwner)) speedOwner = 0;
            if (noseOwner != 0 && !NetworkServer.spawned.ContainsKey(noseOwner)) noseOwner = 0;
        }

        float TurnRate(float wheelAngle, float atSpeed)
        {
            float steer = settings.wheelMax > 0f ? Mathf.Clamp(wheelAngle / settings.wheelMax, -1f, 1f) : 0f;
            float speedScale = settings.referenceSpeed > 0f ? atSpeed / settings.referenceSpeed : 1f;
            return steer * settings.maxTurnRate * speedScale;   // a stopped submarine does not turn
        }

        SubmarineCollision.Result Integrate(float wheelAngle, int notch, float noseLever, float dt)
        {
            float oldHeading = simHeading, oldNose = simNose;
            Vector3 oldPos = new Vector3(simPosition.x, simDepth, simPosition.y);
            if (engineHeld)
            {
                // Held still: no speed, so no travel, turning or depth change (the levers can still be set).
                notch = 0;
                simSpeed = 0f;
            }
            if (surfacing)
            {
                // Rising to the surface by itself: straight on, slow, nose up; the levers and the wheel do nothing.
                wheelAngle = 0f;
                noseLever = -1f;
                surfaceRise = Mathf.MoveTowards(surfaceRise, settings.surfaceRiseSpeed, settings.surfaceRiseSpeed / Mathf.Max(0.1f, settings.surfaceRampTime) * dt);
                simSpeed = Mathf.MoveTowards(simSpeed, settings.surfaceForwardSpeed, settings.speedChangeRate * dt);
            }
            else
                simSpeed = Mathf.MoveTowards(simSpeed, settings.NotchSpeed(notch), settings.speedChangeRate * dt);
            float noseGoal = Mathf.Clamp(noseLever, -1f, 1f) * settings.maxNoseAngle;
            simNose = Mathf.MoveTowards(simNose, noseGoal, settings.noseChangeRate * dt);

            // Against rock the hull barely moves, but the screw still pushes water over the rudder: it can turn
            // away at the lever's speed instead of being stuck.
            // (Resting on rock flickers in and out of contact, so "against rock" lasts a moment after the last touch.)
            contactMemory = Mathf.Max(0f, contactMemory - dt);
            float steerSpeed = contactMemory > 0f ? Mathf.Max(simSpeed, settings.NotchSpeed(notch)) : simSpeed;
            yawRecoil *= Mathf.Exp(-settings.recoilDamping * dt);
            simHeading += (TurnRate(wheelAngle, steerSpeed) + yawRecoil) * dt;

            // The submarine travels where its bow points: nose up climbs, nose down dives.
            Quaternion rot = HullRotation(simHeading, simNose);
            Vector3 forward = rot * Vector3.forward;
            Vector3 velocity = forward * simSpeed;
            recoil *= Mathf.Exp(-settings.recoilDamping * dt);
            Vector3 pos = oldPos + (velocity + recoil + (surfacing ? Vector3.up * surfaceRise : Vector3.zero)) * dt;
            pos.y = Mathf.Clamp(pos.y, settings.minDepth, TopLimit);
            lane.Clamp(ref pos);   // the canyon's sides and ends, also where the wall rocks leave gaps

            // Rocks and the sea floor stop the hull; it slides along them. The hull boxes are grown by the largest
            // visual roll and bob, so the drawn hull never reaches into rock while the collision pose stays steady.
            // A step is allowed when it leaves the hull no deeper in rock than before (or within the small solver
            // tolerance): moving or turning away from rock is always possible, moving or turning into it never.
            float allowed = Mathf.Max(SubmarineCollision.Tolerance,
                collision.Penetration(oldPos, HullRotation(oldHeading, oldNose)) + 0.002f);
            SubmarineCollision.Result hit = collision.Resolve(ref pos, rot, velocity);
            bool blocked = collision.Penetration(pos, rot) > allowed;
            if (blocked || pos.y < settings.minDepth - 0.01f || pos.y > TopLimit + 0.01f || lane.Clamp(ref pos))
            {
                // Could not be cleared (a tight corner, or a turn that swings the hull into rock): keep the last
                // position, and if even that overlaps more with the new heading, keep the old heading too.
                pos = oldPos;
                if (collision.Penetration(pos, rot) > allowed && !BackOff(ref pos, rot, forward, allowed))
                {
                    simHeading = oldHeading;
                    simNose = oldNose;
                    // Wedged across the canyon and the turn will not fit: the hull eases backwards off the rock
                    // (there is no reverse gear), so turning works again after a moment.
                    Vector3 back = -forward * settings.wedgeBackSpeed;
                    if (recoil.sqrMagnitude < back.sqrMagnitude)
                        recoil = back;
                    simSpeed = 0f;
                }
                hit.touching = true;
                if (hit.normal == Vector3.zero) hit.normal = -forward;
            }
            Touching = hit.touching;
            if (hit.touching)
                contactMemory = 1f;
            float approach = simSpeed;
            if (hit.impactSpeed >= settings.recoilMinSpeed && approach >= 1f && hit.normal != Vector3.zero && simClock >= nextRecoilTime)
            {
                // A hit throws the hull off the rock by how fast it was going (there is no reverse gear), straight
                // away from the rock: head-on it is thrown back, a side hit throws it across to the other side and
                // kicks the bow away. The screw's push stops for a moment: the speed builds again from zero.
                Vector3 n = hit.normal;
                if (Mathf.Abs(n.y) < 0.7f) { n.y = 0f; n.Normalize(); }   // a wall: push across, not up
                recoil = n * (settings.recoilBase + settings.recoilPerSpeed * (hit.impactSpeed + 0.35f * approach));
                Vector3 right = rot * Vector3.right;
                float side = Vector3.Dot(n, new Vector3(right.x, 0f, right.z).normalized);   // + = rock on our left
                yawRecoil = side * settings.recoilYaw * Mathf.Clamp01(approach / Mathf.Max(0.1f, settings.MaxSpeed));
                // Head-on the speed is lost; at an angle the hull keeps part of its speed along the rock, so running
                // along a wall bumps on and on instead of stopping at the first knock.
                float along = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Clamp01(hit.impactSpeed / approach), 2f)));
                simSpeed = approach * along * 0.7f;
                nextRecoilTime = simClock + 0.4f;
            }
            else if (hit.touching)
            {
                // Head-on the hull stops; at a glancing angle it keeps the part of its speed along the rock.
                float into = Mathf.Clamp01(Vector3.Dot(forward, -hit.normal));
                simSpeed = Mathf.Min(simSpeed, settings.NotchSpeed(notch) * Mathf.Sqrt(1f - into * into));
            }
            lastMoveSpeed = dt > 0f ? new Vector3(pos.x - oldPos.x, 0f, pos.z - oldPos.z).magnitude / dt : 0f;
            simPosition = new Vector2(pos.x, pos.z);
            simDepth = pos.y;
#if UNITY_EDITOR
            DebugMaxPenetration = Mathf.Max(DebugMaxPenetration, collision.Penetration(pos, HullRotation(simHeading, simNose)));
#endif
            return hit;
        }


        /// <summary>
        /// The bow is wedged (a turn presses it into rock on both sides): back the hull off a little along its length,
        /// or up/down, so it scrapes free and can turn. Returns false when no nearby pose is clear.
        /// </summary>
        bool BackOff(ref Vector3 pos, Quaternion rot, Vector3 forward, float allowed)
        {
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            Vector3[] dirs =
            {
                -forward, Vector3.up, Vector3.down, (-forward + Vector3.up).normalized, (-forward + Vector3.down).normalized,
                right, -right, (-forward + right).normalized, (-forward - right).normalized, forward,
            };
            foreach (float k in BackOffSteps)
                foreach (Vector3 dir in dirs)
                {
                    Vector3 c = pos + dir * k;
                    if (c.y < settings.minDepth || c.y > TopLimit)
                        continue;
                    Vector3 laned = c;
                    if (lane.Clamp(ref laned))
                        continue;
                    if (collision.Penetration(c, rot) <= allowed)
                    {
                        pos = c;
                        return true;
                    }
                }
            return false;
        }

        static readonly float[] BackOffSteps = { 0.04f, 0.1f, 0.2f, 0.35f, 0.6f, 1f };

        /// <summary>The hull's rotation in simulation space (heading, then nose; positive nose = bow down).</summary>
        public static Quaternion HullRotation(float headingDeg, float noseDeg) =>
            Quaternion.Euler(0f, headingDeg, 0f) * Quaternion.Euler(noseDeg, 0f, 0f);

        [ClientRpc]
        void RpcHullImpact(float strength)
        {
            if (impactFeel != null)
                impactFeel.Play(strength);
        }

        /// <summary>
        /// One random hull stress sound the server picked (MAIN_GDD › Ses ve ortam): every peer plays the same sound at
        /// the same spot (<see cref="Audio.CabinAmbience"/>). Sent on this always-present scene object so a peer whose
        /// ambience is not up yet simply ignores it.
        /// </summary>
        [ClientRpc]
        public void RpcHullSound(Audio.HullSoundMessage m) => Audio.CabinAmbience.OnHullSound(m);

        void OnDestroy() => collision.Dispose();

        void UpdateAttitude(float dt)
        {
            // Bank into the turn (right turn = right side down = negative Unity roll), eased.
            float turn = TurnRate(VisualWheel, simSpeed);
            float bankGoal = settings.maxTurnRate > 0f ? -turn / settings.maxTurnRate * settings.maxBank : 0f;
            bankGoal = Mathf.Clamp(bankGoal, -settings.maxBank, settings.maxBank);   // stays slight even at full speed
            bankRoll = Mathf.Lerp(bankRoll, bankGoal, 1f - Mathf.Exp(-settings.bankResponse * dt));

            // Gentle sway, the same on every peer (shared network clock), stronger while moving.
            float t = (float)(NetworkTime.time % 10000.0);
            float moving = settings.referenceSpeed > 0f ? Mathf.Clamp01(simSpeed / settings.referenceSpeed) : 1f;
            float sway = Mathf.Lerp(settings.swayAtRest, 1f, moving);
            float rollSway = settings.swayRoll * sway * (Mathf.Sin(t * 0.9f) + 0.5f * Mathf.Sin(t * 1.7f + 1f)) / 1.5f;
            float pitchSway = settings.swayPitch * sway * Mathf.Sin(t * 0.6f + 2f);

            Roll = bankRoll + rollSway;
            Pitch = simNose + pitchSway;
        }

        void ApplyWorldPose()
        {
            Shader.SetGlobalFloat(WorldYawId, simHeading);
            if (worldRoot == null)
                return;
            // The world is drawn as seen from the submarine: the inverse of the submarine's pose.
            Quaternion subRot = Quaternion.Euler(0f, simHeading, 0f) * Quaternion.Euler(Pitch, 0f, Roll);
            Quaternion rot = Quaternion.Inverse(subRot);
            Vector3 subPos = new Vector3(simPosition.x, simDepth, simPosition.y);
            worldRoot.SetPositionAndRotation(rot * -subPos, rot);
        }

        // ------------------------------------------------------------------ controls

        /// <summary>The value a control shows: the holder's own input on their machine, the synced value elsewhere.</summary>
        public float VisualValue(HelmControlId id)
        {
            int i = (int)id;
            if (hasPreview[i])
                return previewValue[i];
            switch (id)
            {
                case HelmControlId.Wheel: return wheel;
                case HelmControlId.Speed: return speedNotch < 0 && settings != null ? settings.startNotch : speedNotch;
                default: return noseTarget;
            }
        }

        public uint Owner(HelmControlId id) =>
            id == HelmControlId.Wheel ? helmOwner : id == HelmControlId.Speed ? speedOwner : noseOwner;

        void SetOwner(HelmControlId id, uint netId)
        {
            if (id == HelmControlId.Wheel) helmOwner = netId;
            else if (id == HelmControlId.Speed) speedOwner = netId;
            else noseOwner = netId;
        }

        /// <summary>The holder's machine shows its own input right away (it is sent to the server too).</summary>
        public void SetPreview(HelmControlId id, bool active, float value)
        {
            hasPreview[(int)id] = active;
            previewValue[(int)id] = value;
        }

        IHelmControl ControlFor(HelmControlId id)
        {
            foreach (IHelmControl c in Controls)
                if (c.ControlId == id)
                    return c;
            return null;
        }

        // The host's own calls can arrive with a null sender (Mirror #4058): that is the host's local player.
        static NetworkIdentity SenderPlayer(NetworkConnectionToClient sender)
        {
            if (sender != null)
                return sender.identity;
            return NetworkServer.active && NetworkClient.active ? NetworkClient.localPlayer : null;
        }

        /// <summary>A player grabs a control (left mouse button on it). One player per control at a time.</summary>
        [Command(requiresAuthority = false)]
        public void CmdGrab(HelmControlId id, NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || settings == null || (byte)id >= ControlCount || Owner(id) != 0)
                return;
            if (id == HelmControlId.Wheel && HelmLocked)
                return;   // the helm wiring is broken: the wheel is locked until the cables are fixed
            IHelmControl c = ControlFor(id);
            if (c != null && c.Ready && Vector3.Distance(player.transform.position, c.GrabCenter) > settings.releaseDistance + 1f)
                return;   // too far from it
            SetOwner(id, player.netId);
        }

        /// <summary>The player lets go; the control stays at <paramref name="finalValue"/>.</summary>
        [Command(requiresAuthority = false)]
        public void CmdRelease(HelmControlId id, float finalValue, NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || (byte)id >= ControlCount || Owner(id) != player.netId)
                return;
            ApplyControl(id, finalValue);
            SetOwner(id, 0);
        }

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        public void CmdSetControl(HelmControlId id, float value, NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || (byte)id >= ControlCount || Owner(id) != player.netId)
                return;
            ApplyControl(id, value);
        }

        void ApplyControl(HelmControlId id, float value)
        {
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value))
                return;
            if (id == HelmControlId.Wheel && HelmLocked)
                return;
            switch (id)
            {
                case HelmControlId.Wheel:
                    wheel = Mathf.Clamp(value, -settings.wheelMax, settings.wheelMax);
                    break;
                case HelmControlId.Speed:
                    speedNotch = Mathf.Clamp(Mathf.RoundToInt(value), 0, settings.NotchCount - 1);
                    break;
                case HelmControlId.Nose:
                    noseTarget = Mathf.Clamp(value, -1f, 1f);
                    break;
            }
        }
    }
}
