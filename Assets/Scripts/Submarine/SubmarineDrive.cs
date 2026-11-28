using Mirror;
using UnderPressure.Sea;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The submarine's movement (MAIN_GDD: Sürüş): constant forward speed, heading changed by the helm wheel.
    /// Server-authoritative: the server integrates heading and position from the wheel; clients predict with the
    /// synced wheel and pull toward the server pose.
    /// </summary>
    /// <remarks>
    /// The cabin never moves. The environment root (Env_UnderwaterWorld) is placed at the inverse of the
    /// submarine's virtual pose every frame on every peer, so players keep walking on a static floor and their
    /// NetworkTransforms are untouched. World-space particles (marine snow, hull bubbles) are switched to the
    /// environment's simulation space so they stream past the glass. The skybox turns with the heading through
    /// the global shader float <c>_UP_WorldYaw</c>.
    /// The wheel is held by one player at a time while they keep the left mouse button down on it (netId of their
    /// player object); commands need no authority because the drive is a scene object; the server checks the sender.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class SubmarineDrive : NetworkBehaviour
    {
        static readonly int WorldYawId = Shader.PropertyToID("_UP_WorldYaw");

        public SubmarineDriveSettings settings;

        [Tooltip("Environment root that is moved instead of the submarine. Found by name when empty.")]
        public Transform worldRoot;
        public string worldRootName = "Env_UnderwaterWorld";

        [Tooltip("World-space particle systems to move into the environment's space (found by name when empty).")]
        public string[] streamingParticleRoots = { "Outside_Water", "Env_SubExterior" };

        /// <summary>Server heading, degrees (0 = the start direction, +Z).</summary>
        [SyncVar] public float heading;
        /// <summary>Server position on the sea floor plane (x, z), metres.</summary>
        [SyncVar] public Vector2 position;
        /// <summary>Wheel angle, degrees (positive = steer right).</summary>
        [SyncVar] public float wheel;
        /// <summary>netId of the player holding the wheel, 0 when nobody holds it.</summary>
        [SyncVar] public uint helmOwner;

        float simHeading;
        Vector2 simPosition;
        bool hasOwnerPreview;
        float ownerPreviewWheel;

        /// <summary>Wheel angle to draw: the holder's own input on their machine, the synced value elsewhere.</summary>
        public float VisualWheel => hasOwnerPreview ? ownerPreviewWheel : wheel;

        public bool HelmFree => helmOwner == 0;

        void Start()
        {
            if (worldRoot == null)
                worldRoot = SeaLifeUtil.FindRoot(worldRootName);
            MoveParticlesIntoWorldSpace();
            simHeading = heading;
            simPosition = position;
        }

        void MoveParticlesIntoWorldSpace()
        {
            if (worldRoot == null)
                return;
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
                        vel.space = ParticleSystemSimulationSpace.Local;   // keep "up" as up; the root only yaws
                }
            }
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

        bool Authoritative => isServer || (!NetworkClient.active && !NetworkServer.active);

        void Update()
        {
            if (settings == null)
                return;
            float dt = Time.deltaTime;

            if (Authoritative)
            {
                if (isServer && helmOwner != 0 && !NetworkServer.spawned.ContainsKey(helmOwner))
                    helmOwner = 0;   // the pilot left the game
                Integrate(ref simHeading, ref simPosition, wheel, dt);
                heading = simHeading;
                position = simPosition;
            }
            else
            {
                // Predict with the wheel we see (the pilot's own input on their machine), then pull toward the server.
                Integrate(ref simHeading, ref simPosition, VisualWheel, dt);
                float k = 1f - Mathf.Exp(-settings.correctionRate * dt);
                simHeading = Mathf.LerpAngle(simHeading, heading, k);
                simPosition = Vector2.Lerp(simPosition, position, k);
            }

            ApplyWorldPose();
        }

        void Integrate(ref float h, ref Vector2 p, float wheelAngle, float dt)
        {
            float steer = settings.wheelMax > 0f ? Mathf.Clamp(wheelAngle / settings.wheelMax, -1f, 1f) : 0f;
            h += steer * settings.maxTurnRate * dt;
            float rad = h * Mathf.Deg2Rad;
            p += new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)) * (settings.forwardSpeed * dt);
        }

        void ApplyWorldPose()
        {
            Shader.SetGlobalFloat(WorldYawId, simHeading);
            if (worldRoot == null)
                return;
            // The world is drawn as seen from the submarine: rotate by -heading around the sub, then offset.
            Quaternion rot = Quaternion.Euler(0f, -simHeading, 0f);
            Vector3 offset = rot * new Vector3(-simPosition.x, 0f, -simPosition.y);
            worldRoot.SetPositionAndRotation(offset, rot);
        }

        // ------------------------------------------------------------------ helm

        /// <summary>The pilot's machine shows its own wheel input right away (it is sent to the server too).</summary>
        public void SetOwnerPreview(bool active, float wheelAngle)
        {
            hasOwnerPreview = active;
            ownerPreviewWheel = wheelAngle;
        }

        // The host's own calls can arrive with a null sender (Mirror #4058): that is the host's local player.
        static NetworkIdentity SenderPlayer(NetworkConnectionToClient sender)
        {
            if (sender != null)
                return sender.identity;
            return NetworkServer.active && NetworkClient.active ? NetworkClient.localPlayer : null;
        }

        /// <summary>A player grabs the wheel (left mouse button on it). Only one hand on the wheel at a time.</summary>
        [Command(requiresAuthority = false)]
        public void CmdTakeHelm(NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || helmOwner != 0 || settings == null)
                return;
            HelmWheel helm = GetComponent<HelmWheel>();
            if (helm != null && helm.Ready && Vector3.Distance(player.transform.position, helm.Center) > settings.releaseDistance + 1f)
                return;   // too far from the wheel
            helmOwner = player.netId;
        }

        /// <summary>The player lets go; the wheel stays at <paramref name="finalWheel"/> (no auto-centre).</summary>
        [Command(requiresAuthority = false)]
        public void CmdLeaveHelm(float finalWheel, NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || helmOwner != player.netId)
                return;
            SetWheel(finalWheel);
            helmOwner = 0;
        }

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        public void CmdSteer(float wheelAngle, NetworkConnectionToClient sender = null)
        {
            NetworkIdentity player = SenderPlayer(sender);
            if (player == null || helmOwner != player.netId)
                return;
            SetWheel(wheelAngle);
        }

        void SetWheel(float wheelAngle)
        {
            if (settings == null || float.IsNaN(wheelAngle) || float.IsInfinity(wheelAngle))
                return;
            wheel = Mathf.Clamp(wheelAngle, -settings.wheelMax, settings.wheelMax);
        }
    }
}
