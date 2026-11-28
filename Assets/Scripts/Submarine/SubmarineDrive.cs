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

        [Header("Hull collision")]
        [Tooltip("Groups under the environment root that get no collision (fish, volumes).")]
        public string[] collisionSkipGroups = { "Life", "Env_Underwater_Volume" };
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

        // ---- simulated (predicted on clients)
        float simHeading, simDepth, simSpeed, simNose;
        Vector2 simPosition;
        float bankRoll;
        readonly SubmarineCollision collision = new SubmarineCollision();
        float nextImpactTime;
        float lastTouchTime = -10f;
        public SubmarineCollision Collision => collision;
        /// <summary>True while the hull rests against rock (this peer's simulation).</summary>
        public bool Touching { get; private set; }

        readonly bool[] hasPreview = new bool[ControlCount];
        readonly float[] previewValue = new float[ControlCount];
        IHelmControl[] controls;

        // ---- public read-outs (gauges, camera)
        public float SimHeading => simHeading;
        public float SimDepth => simDepth;
        public float SimSpeed => simSpeed;
        public float SimNose => simNose;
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
            if (worldRoot != null && settings != null)
                collision.Build(worldRoot, SeaLifeUtil.FindRoot(submarineName), collisionSkipGroups, settings.hullMargin);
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
            BoxCollider cabinKill = BuildCabinKillVolume();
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
            float dt = Time.deltaTime;

            if (Authoritative)
            {
                if (isServer)
                    FreeLeftControls();
                SubmarineCollision.Result hit = Integrate(wheel, Mathf.Max(0, speedNotch), noseTarget, dt);
                // Only a new contact is a hit: pressing on along the rock makes no more sounds.
                // (Free of the rock for a moment before it; resting against it flickers in and out of contact.)
                bool newContact = hit.touching && Time.time - lastTouchTime > settings.impactRearm;
                if (hit.touching)
                    lastTouchTime = Time.time;
                if (newContact && hit.impactSpeed >= settings.impactMinSpeed && Time.time >= nextImpactTime)
                {
                    nextImpactTime = Time.time + settings.impactCooldown;
                    float strength = Mathf.Clamp01(hit.impactSpeed / Mathf.Max(0.1f, settings.MaxSpeed));
                    if (isServer) RpcHullImpact(strength);
                    else if (impactFeel != null) impactFeel.Play(strength);   // offline
                }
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

            UpdateAttitude(dt);
            ApplyWorldPose();
        }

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
            simSpeed = Mathf.MoveTowards(simSpeed, settings.NotchSpeed(notch), settings.speedChangeRate * dt);
            float noseGoal = Mathf.Clamp(noseLever, -1f, 1f) * settings.maxNoseAngle;
            simNose = Mathf.MoveTowards(simNose, noseGoal, settings.noseChangeRate * dt);

            // Against rock the hull barely moves, but the screw still pushes water over the rudder: it can turn
            // away at the lever's speed instead of being stuck.
            float steerSpeed = Touching ? Mathf.Max(simSpeed, settings.NotchSpeed(notch)) : simSpeed;
            simHeading += TurnRate(wheelAngle, steerSpeed) * dt;

            // The submarine travels where its bow points: nose up climbs, nose down dives.
            Quaternion rot = HullRotation(simHeading, simNose);
            Vector3 forward = rot * Vector3.forward;
            Vector3 velocity = forward * simSpeed;
            Vector3 pos = new Vector3(simPosition.x, simDepth, simPosition.y) + velocity * dt;
            pos.y = Mathf.Clamp(pos.y, settings.minDepth, settings.maxDepth);

            // Rocks and the sea floor stop the hull; it slides along them.
            SubmarineCollision.Result hit = collision.Resolve(ref pos, rot, velocity);
            Touching = hit.touching;
            if (hit.touching)
            {
                // Head-on the hull stops; at a glancing angle it keeps the part of its speed along the rock.
                float into = Mathf.Clamp01(Vector3.Dot(forward, -hit.normal));
                simSpeed = Mathf.Min(simSpeed, settings.NotchSpeed(notch) * Mathf.Sqrt(1f - into * into));
            }
            simPosition = new Vector2(pos.x, pos.z);
            simDepth = Mathf.Clamp(pos.y, settings.minDepth, settings.maxDepth);
            return hit;
        }

        /// <summary>The hull's rotation in simulation space (heading, then nose; positive nose = bow down).</summary>
        public static Quaternion HullRotation(float headingDeg, float noseDeg) =>
            Quaternion.Euler(0f, headingDeg, 0f) * Quaternion.Euler(noseDeg, 0f, 0f);

        [ClientRpc]
        void RpcHullImpact(float strength)
        {
            if (impactFeel != null)
                impactFeel.Play(strength);
        }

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
