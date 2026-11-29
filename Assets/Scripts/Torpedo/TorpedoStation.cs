using System;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.Radio.Logic;
using UnderPressure.Torpedo.Logic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.Torpedo
{
    /// <summary>What a peer should show or play for one moment of the battle (sent with <c>RpcFx</c>).</summary>
    public enum TorpedoFx : byte
    {
        Fired, DryFire, Detonated, Killed, EnemyLaunched, Missed, HullHit, Sunk, WaveStarted, WaveEnded
    }

    /// <summary>One contact as the clients see it: where it was at <see cref="stamp"/> and how fast it moves.</summary>
    [Serializable]
    public struct TorpedoContactNet
    {
        public ushort id;
        public byte kind;      // ContactKind
        public float x, z;     // sea plane, world x / z
        public float vx, vz;   // m/s (0 while the sonar is closed: frozen)
        public float tx, tz;   // our torpedo's aim point (sea plane); 0 for the others
        public double stamp;   // NetworkTime.time of x/z

        public ContactKind Kind => (ContactKind)kind;

        /// <summary>Where it is at <paramref name="now"/> (extrapolated from the last update, at most 0.5 s ahead).</summary>
        public Vector2 PositionAt(double now)
        {
            float t = Mathf.Clamp((float)(now - stamp), 0f, 0.5f);
            return new Vector2(x + vx * t, z + vz * t);
        }
    }

    /// <summary>
    /// The counter-torpedo station (MAIN_GDD › Karşı torpido): the American sonar shows American submarines and torpedoes
    /// around the boat with a large crosshair; the player at the helm moves the crosshair with the TORPEDA joystick and
    /// fires with its button; our torpedo blows up everything within the crosshair. Four hull hits sink the boat and the
    /// game restarts for both players.
    /// </summary>
    /// <remarks>
    /// Server-authoritative like <see cref="Periscope.PeriscopeStation"/> and the oxygen station:
    /// <list type="bullet">
    /// <item>The rules (<see cref="TorpedoBattle"/>) run only on the server, in the sonar's own frame (our boat fixed at the centre, bow up), so the
    /// boat's own movement never shifts contacts or the aim point on the scope.</item>
    /// <item>State a late joiner needs is synced: the joystick holder, the crosshair, the stick tilt, the reload end, the
    /// hull hits, the sinking, and the contacts (a SyncList with velocities, extrapolated on clients).</item>
    /// <item>Moments (a launch, a blast, a hit) are one <c>ClientRpc</c> each, for sounds and flashes only.</item>
    /// <item>Input: <c>[Command(requiresAuthority = false)]</c>; the server checks the range to the joystick, that the
    /// joystick is free or held by the sender, and the ship's power for firing. A holder who leaves or walks away is let go.</item>
    /// <item>Threat waves are mandatory events (id <see cref="MandatoryEventId"/>): a due wave waits for the one-minute gap
    /// and for the tutorial (the director is held while it plays). The threats move only while the sonar is unlocked and
    /// powered (user decision 2026-11-28).</item>
    /// </list>
    /// The scene object stands at the joystick, so the range check measures from it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TorpedoStation : NetworkBehaviour
    {
        public const string MandatoryEventId = "torpedo-wave";

        public TorpedoConfig config;
        public RadioSonarStation radio;
        public PowerFuseStation power;

        [SyncVar] uint holder;
        [SyncVar] Vector2 aim;
        [SyncVar] Vector2 stick;
        [SyncVar] double reloadEndsAt;
        [SyncVar(hook = nameof(OnHitsSync))] int hits;
        [SyncVar] bool sunk;
        [SyncVar] double sunkAt;
        [SyncVar] bool waveActive;

        readonly SyncList<TorpedoContactNet> contacts = new SyncList<TorpedoContactNet>();

        TorpedoBattle battle;
        float lastContactSend;
        bool contactsDirty;
        bool restartIssued;

        /// <summary>A moment of the battle on this peer (kind, sea-plane position, value). Clients and the host.</summary>
        public event Action<TorpedoFx, Vector2, int> Fx;
        /// <summary>Hull hits changed (old, new) on this peer.</summary>
        public event Action<int, int> HitsChanged;

        // ------------------------------------------------------------ read side (every peer)

        public TorpedoSettings Settings => config != null ? config.battle : DefaultSettings;
        static readonly TorpedoSettings DefaultSettings = new TorpedoSettings();

        public uint Holder => holder;
        public Vector2 Aim => aim;
        public Vector2 Stick => stick;
        public int Hits => hits;
        public bool Sunk => sunk;
        public double SunkAt => sunkAt;
        public bool WaveActive => waveActive;
        public SyncList<TorpedoContactNet> Contacts => contacts;
        public bool Powered => power == null || power.Powered;
        /// <summary>The sonar shows contacts (unlocked and powered).</summary>
        public bool SonarLive => radio != null && radio.State == RadioModuleState.Unlocked && Powered;

        /// <summary>0 = just fired … 1 = loaded.</summary>
        public float LoadProgress
        {
            get
            {
                float r = Settings.reloadSeconds;
                double left = reloadEndsAt - NetworkTime.time;
                return r <= 0f ? 1f : Mathf.Clamp01(1f - (float)(left / r));
            }
        }

        public bool TubeReady => NetworkTime.time >= reloadEndsAt;

        public bool AnyEnemyTorpedo
        {
            get { foreach (TorpedoContactNet c in contacts) if (c.Kind == ContactKind.EnemyTorpedo) return true; return false; }
        }

        void Awake()
        {
            syncInterval = 0.05f;   // the crosshair moves smoothly on the sonar
        }

        void Resolve()
        {
            if (radio == null) radio = FindAnyObjectByType<RadioSonarStation>();
            if (power == null) power = FindAnyObjectByType<PowerFuseStation>();
        }

        public override void OnStartClient() => Resolve();

        // ------------------------------------------------------------ server

        public override void OnStartServer()
        {
            Resolve();
            if (config == null)
                Debug.LogError("[Torpedo] TorpedoStation has no TorpedoConfig.", this);
            battle = new TorpedoBattle(Settings, Environment.TickCount);
            battle.ThreatsWhileSonarClosed = true;   // they can attack while the sonar is down (user, 2026-11-29)
            holder = 0;
            hits = 0;
            sunk = false;
            restartIssued = false;
            contacts.Clear();
        }

        // The battle runs in the sonar's own frame (user decision 2026-11-29): our boat sits at the centre with its bow
        // up, whatever it does in the canyon. American subs keep their place on the scope and the aim point stays where
        // the crosshair was, so the shot lands where it was aimed. (Turning no longer dodges a torpedo.)
        static Vec2 SubPos => Vec2.Zero;
        const float SubHeading = 0f;

        [ServerCallback]
        void Update()
        {
            if (battle == null)
                return;
            if (holder != 0 && !InRange(holder, 0.5f))
            {
                Debug.Log($"[Torpedo] holder {holder} left or walked away: joystick let go.");
                ServerReleaseHolder();
            }

            Vec2 sub = SubPos;
            float heading = SubHeading;
            bool live = SonarLive;
            battle.Tick(Time.deltaTime, sub, heading, live);
            // A wave counts as running until its last enemy is gone (no other mandatory event starts meanwhile).
            MandatoryEventDirector.SetActive(MandatoryEventId, battle.WaveActive);
            if (battle.WaveDue && MandatoryEventDirector.CanBegin(MandatoryEventId))   // also with the sonar down
            {
                MandatoryEventDirector.MarkBegun(MandatoryEventId);
                battle.BeginWave(sub, heading);
            }
            ServerHandleEvents();

            aim = new Vector2(battle.Aim.x, battle.Aim.y);
            waveActive = battle.WaveActive;
            if (contactsDirty || Time.unscaledTime - lastContactSend >= (config != null ? config.contactSendInterval : 0.1f))
                ServerPublishContacts(live);

            if (sunk && !restartIssued && NetworkTime.time - sunkAt >= (config != null ? config.restartSeconds : 6f))
                ServerRestart();
        }

        void ServerHandleEvents()
        {
            foreach (BattleEvent e in battle.Events)
            {
                var p = new Vector2(e.pos.x, e.pos.y);
                switch (e.kind)
                {
                    case BattleEventKind.Fired:
                        reloadEndsAt = NetworkTime.time + Settings.reloadSeconds;
                        RpcFx(TorpedoFx.Fired, p, 0);
                        break;
                    case BattleEventKind.DryFire: RpcFx(TorpedoFx.DryFire, p, 0); break;
                    case BattleEventKind.Detonated: RpcFx(TorpedoFx.Detonated, p, e.value); break;
                    case BattleEventKind.Killed:
                        Debug.Log($"[Torpedo] {e.contactKind} {e.id} destroyed at {e.pos}.");
                        RpcFx(TorpedoFx.Killed, p, (int)e.contactKind);
                        break;
                    case BattleEventKind.EnemyLaunched: RpcFx(TorpedoFx.EnemyLaunched, p, 0); break;
                    case BattleEventKind.TorpedoMissed:
                        Debug.Log($"[Torpedo] American torpedo {e.id} missed.");
                        RpcFx(TorpedoFx.Missed, p, 0);
                        break;
                    case BattleEventKind.HullHit:
                        hits = e.value;
                        Debug.Log($"[Torpedo] hull hit {e.value}/{Settings.hullMax}.");
                        RpcFx(TorpedoFx.HullHit, p, e.value);
                        break;
                    case BattleEventKind.Sunk:
                        sunk = true;
                        sunkAt = NetworkTime.time;
                        ServerReleaseHolder();
                        Debug.Log("[Torpedo] four hits: the submarine sinks. Game over, restarting.");
                        RpcFx(TorpedoFx.Sunk, p, e.value);
                        break;
                    case BattleEventKind.WaveStarted:
                        Debug.Log($"[Torpedo] wave {e.value} begins.");
                        RpcFx(TorpedoFx.WaveStarted, p, e.value);
                        break;
                    case BattleEventKind.WaveEnded:
                        Debug.Log($"[Torpedo] wave {e.value} cleared; next in {battle.WaveTimer:F0} s of open sonar.");
                        RpcFx(TorpedoFx.WaveEnded, p, e.value);
                        break;
                }
                if (e.kind != BattleEventKind.DryFire)
                    contactsDirty = true;
            }
            battle.ClearEvents();
        }

        void ServerPublishContacts(bool live)
        {
            contactsDirty = false;
            lastContactSend = Time.unscaledTime;
            double now = NetworkTime.time;
            int n = battle.Contacts.Count;
            for (int i = 0; i < n; i++)
            {
                Contact c = battle.Contacts[i];
                bool moving = live || c.kind == ContactKind.OwnTorpedo;
                Vec2 v = moving ? c.Velocity : Vec2.Zero;
                var net = new TorpedoContactNet
                {
                    id = c.id, kind = (byte)c.kind, x = c.pos.x, z = c.pos.y, vx = v.x, vz = v.y, tx = c.target.x, tz = c.target.y,
                    stamp = now
                };
                if (i < contacts.Count) contacts[i] = net;
                else contacts.Add(net);
            }
            while (contacts.Count > n)
                contacts.RemoveAt(contacts.Count - 1);
        }

        void ServerRestart()
        {
            restartIssued = true;
            NetworkManager nm = NetworkManager.singleton;
            if (nm == null)
            {
                Debug.LogError("[Torpedo] no NetworkManager: cannot restart.", this);
                return;
            }
            string scene = SceneManager.GetActiveScene().name;
            Debug.Log($"[Torpedo] restarting the game: reloading '{scene}' for everybody.");
            nm.ServerChangeScene(scene);
        }

        void ServerReleaseHolder()
        {
            holder = 0;
            stick = Vector2.zero;
            battle?.SetStick(Vec2.Zero);
        }

        bool InRange(uint netId, float extra)
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity id) || id == null)
                return false;
            float range = (config != null ? config.serverRangeMeters : 2.6f) + extra;
            Vector3 d = id.transform.position - transform.position;
            d.y = 0f;
            return d.sqrMagnitude <= range * range;
        }

        static uint SenderId(NetworkConnectionToClient sender)
        {
            // Host calls from its own objects can arrive with a null sender (Mirror #4058): the host's local player.
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            return sender != null && sender.identity != null ? sender.identity.netId : 0;
        }

        [Command(requiresAuthority = false)]
        void CmdGrab(NetworkConnectionToClient sender = null)
        {
            uint actor = SenderId(sender);
            if (actor == 0 || sunk || (holder != 0 && holder != actor) || !InRange(actor, 0f))
                return;
            holder = actor;
            Debug.Log($"[Torpedo] player {actor} holds the joystick.");
        }

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        void CmdStick(Vector2 tilt, NetworkConnectionToClient sender = null)
        {
            if (battle == null || holder == 0 || SenderId(sender) != holder)
                return;
            if (!float.IsFinite(tilt.x) || !float.IsFinite(tilt.y))
                return;
            tilt = Vector2.ClampMagnitude(tilt, 1f);
            stick = tilt;
            battle.SetStick(new Vec2(tilt.x, tilt.y));
        }

        [Command(requiresAuthority = false)]
        void CmdFire(NetworkConnectionToClient sender = null)
        {
            // the red fire button beside the joystick: anyone standing at it may press it (user decision 2026-11-28)
            uint actor = SenderId(sender);
            if (battle == null || actor == 0 || !InRange(actor, 0f))
                return;
            battle.TryFire(SubPos, SubHeading, Powered);
            ServerHandleEvents();
        }

        [Command(requiresAuthority = false)]
        void CmdRelease(NetworkConnectionToClient sender = null)
        {
            // No range check: letting go is always allowed.
            if (holder != 0 && SenderId(sender) == holder)
                ServerReleaseHolder();
        }

        /// <summary>
        /// Server: while true, American torpedoes hit without doing damage (the tutorial's torpedo lesson). Server-side
        /// state only; every peer still sees and hears the hit.
        /// </summary>
        public bool TutorialNoDamage
        {
            get => battle != null && battle.NoHullDamage;
            set { if (battle != null) battle.NoHullDamage = value; }
        }

        /// <summary>Dev/test hook (server only): start the next wave now (bypasses the gap, still recorded).</summary>
        [Server]
        public void ServerForceWave()
        {
            if (battle == null) return;
            MandatoryEventDirector.MarkBegun(MandatoryEventId);
            battle.BeginWave(SubPos, SubHeading);
            ServerHandleEvents();
        }

        /// <summary>Dev/test hook (server only): a hull hit from astern.</summary>
        [Server]
        public void ServerForceHullHit()
        {
            if (battle == null) return;
            Vec2 sub = SubPos;
            battle.ForceHullHit(sub - TorpedoMath.Dir(SubHeading) * 5f);
            ServerHandleEvents();
        }

        /// <summary>Dev/test hook (server only): act as a player at the joystick.</summary>
        [Server]
        public void ServerTestFire(Vector2 aimAt)
        {
            if (battle == null) return;
            battle.SetAim(new Vec2(aimAt.x, aimAt.y));
            battle.TryFire(SubPos, SubHeading, Powered);
            ServerHandleEvents();
        }

        /// <summary>Server only, for tests: the live rules.</summary>
        public TorpedoBattle ServerBattle => battle;

        // ------------------------------------------------------------ client

        [ClientRpc]
        void RpcFx(TorpedoFx kind, Vector2 pos, int value) => Fx?.Invoke(kind, pos, value);

        void OnHitsSync(int oldValue, int newValue) => HitsChanged?.Invoke(oldValue, newValue);

        public void RequestGrab() { if (NetworkClient.active) CmdGrab(); }
        public void SendStick(Vector2 tilt) { if (NetworkClient.active) CmdStick(tilt); }
        public void RequestFire() { if (NetworkClient.active) CmdFire(); }
        public void RequestRelease() { if (NetworkClient.active) CmdRelease(); }

        /// <summary>Battle plane (metres, our boat at the origin, bow = +y) → scope (unit disc).</summary>
        public Vector2 WorldToScope(Vector2 world)
        {
            float range = Mathf.Max(1f, Settings.screenRange);
            return world / range;
        }
    }
}
