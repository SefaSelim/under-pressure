using System;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Power;
using UnderPressure.Power.Logic;
using UnderPressure.Wire.Logic;
using UnityEngine;

namespace UnderPressure.Wire
{
    public enum WireEventKind : byte
    {
        FaultBegan = 1,
        Plugged = 2,
        Unplugged = 3,
        Wrong = 4,
        ShortCircuit = 5,
        Reset = 6,
        Solved = 7,
    }

    /// <summary>
    /// The helm wire fault (MAIN_GDD › Dümen elektriği): about two minutes into the game, and about six minutes after
    /// every repair, the steering power fails: the status lamp behind the wheel turns red and one of the cabinet's four
    /// LEDs lights at random. The players drag the four cables into the badge sockets as the maintenance card shows for
    /// that LED. A wrong cable lights its badge red; two seconds later every plug pops out and a new LED lights. A second
    /// wrong cable after that is a short circuit: sparks, and the ship's power cuts (the fuse panel's normal outage, so the
    /// four-minute power timer starts again from the repair). The fault goes on with a new LED once the power is back.
    /// </summary>
    /// <remarks>
    /// Server-authoritative, like <see cref="PowerFuseStation"/>:
    /// <list type="bullet">
    /// <item>Rules (<see cref="WirePuzzle"/>, two <see cref="OutageSchedule"/>s) live only on the server.</item>
    /// <item>SyncVars mirror the state for late joiners: fault, LED, plugs, wrong socket, pending reset, puzzle id;
    /// two SyncLists hold who holds each plug and where (cabinet local).</item>
    /// <item>Players grab, move and release plugs with <c>[Command(requiresAuthority = false)]</c>; the server checks the
    /// range, the power, the fault and who holds the plug. Hold positions go unreliable at a low rate.</item>
    /// <item>Each rule outcome is one ClientRpc so every peer plays it in the same order. Cable shapes are simulated
    /// locally on every peer from the synced pins (plugs in sockets, held plugs), so they look alike but are not synced.</item>
    /// <item>The fault is a mandatory event (<see cref="MandatoryEventDirector"/>); it never starts without power.</item>
    /// <item>A holder who disconnects drops the plug.</item>
    /// </list>
    /// The scene object stands at the cabinet, so the range check measures from it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class WireCabinetStation : NetworkBehaviour
    {
        public const string MandatoryEventId = "wire-fault";
        public const byte NoSocket = 255;

        public WireCabinetConfig config;

        [Tooltip("The ship's power (fuse panel). Without power the cabinet is dead and a short circuit cuts it.")]
        public PowerFuseStation power;

        [SyncVar(hook = nameof(OnBoolSync))] bool faultActive;
        [SyncVar(hook = nameof(OnByteSync))] byte led;
        [SyncVar(hook = nameof(OnIntSync))] int plugMask;
        [SyncVar(hook = nameof(OnIntSync))] int wrongSocket = -1;
        [SyncVar(hook = nameof(OnBoolSync))] bool pendingReset;
        [SyncVar(hook = nameof(OnIntSync))] int puzzleId;

        /// <summary>netId of the player holding each cable's plug, 0 = nobody.</summary>
        public readonly SyncList<uint> holders = new SyncList<uint>();

        /// <summary>Held plug position per cable, in the cabinet transform's local space.</summary>
        public readonly SyncList<Vector3> heldPositions = new SyncList<Vector3>();

        WirePuzzle puzzle;
        OutageSchedule firstSchedule;
        OutageSchedule repeatSchedule;
        OutageSchedule schedule;      // the one counting now (first, then repeat)
        double resetAt = double.PositiveInfinity;
        bool shortCircuitPending;
        bool waitingForGap;

        /// <summary>
        /// A server event arrived (kind, cable or 255, socket or 255, LED, netId of the player who did it or 0). Fires once
        /// per event on every peer.
        /// </summary>
        public event Action<WireEventKind, int, int, WireLed, uint> WireEvent;

        /// <summary>Any synced value changed (the presenter repairs a missed event from it).</summary>
        public event Action Changed;

        public bool FaultActive => faultActive;

        /// <summary>Server: while true a second wrong cable counts as a plain mistake instead of a short circuit
        /// (the start-of-game tutorial must not cut the power out of turn).</summary>
        [System.NonSerialized] public bool shortCircuitSuppressed;
        public WireLed Led => (WireLed)led;
        public int PlugMask => plugMask;
        public int WrongSocket => wrongSocket;
        public bool PendingReset => pendingReset;
        public int PuzzleId => puzzleId;

        /// <summary>The ship has power (always true without a fuse station).</summary>
        public bool Powered => power == null || power.Powered;

        /// <summary>The players can work the cables now.</summary>
        public bool Workable => faultActive && !pendingReset && Powered;

        /// <summary>Socket the cable is plugged into, or -1.</summary>
        public int SocketOf(int cable)
        {
            if (cable < 0 || cable >= WireSolution.Count)
                return -1;
            return ((plugMask >> (3 * cable)) & 7) - 1;
        }

        public uint HolderOf(int cable) => cable >= 0 && cable < holders.Count ? holders[cable] : 0;

        public Vector3 HeldLocalPosition(int cable) =>
            cable >= 0 && cable < heldPositions.Count ? heldPositions[cable] : Vector3.zero;

        /// <summary>Seconds until the next fault is due on the server (infinity during a fault); server only.</summary>
        public double ServerSecondsToNextFault => schedule == null ? double.PositiveInfinity : schedule.NextDue - NetworkTime.time;

        /// <summary>The cable each socket wants now, e.g. "W P O B"; server only (tests and debug).</summary>
        public string ServerSolution
        {
            get
            {
                if (puzzle == null || !puzzle.FaultActive)
                    return null;
                var s = new System.Text.StringBuilder();
                for (int i = 0; i < WireSolution.Count; i++)
                    s.Append(WireSolution.SocketName((WireSocket)i)).Append('=')
                     .Append(WireSolution.CableName(WireSolution.CableFor(puzzle.Led, (WireSocket)i))).Append(' ');
                return s.ToString().TrimEnd();
            }
        }

        // ---------------------------------------------------------------- server

        public override void OnStartServer()
        {
            if (config == null)
            {
                Debug.LogError("[Wire] WireCabinetStation has no WireCabinetConfig.", this);
                return;
            }
            var rng = new System.Random(Environment.TickCount ^ 0x2C1B3C6D);
            puzzle = new WirePuzzle(rng);
            firstSchedule = new OutageSchedule(config.firstFaultDelay, config.firstFaultJitter, rng);
            repeatSchedule = new OutageSchedule(config.faultInterval, config.faultJitter, rng);
            schedule = firstSchedule;
            schedule.ScheduleFrom(NetworkTime.time);
            holders.Clear();
            heldPositions.Clear();
            for (int i = 0; i < WireSolution.Count; i++)
            {
                holders.Add(0);
                heldPositions.Add(Vector3.zero);
            }
            ServerPublish();
            Debug.Log($"[Wire] first helm wire fault due in {ServerSecondsToNextFault:F0} s.");
        }

        [ServerCallback]
        void Update()
        {
            if (puzzle == null)
                return;
            double now = NetworkTime.time;
            ServerDropLostHolders();
            if (!ServerWorkable)
                ServerReleaseAll(); // e.g. a timed power cut while someone holds a plug: it drops for everyone

            if (puzzle.PendingReset && now >= resetAt)
                ServerReset();

            // The fault counts as running until the wires are fixed (no other mandatory event starts meanwhile).
            MandatoryEventDirector.SetActive(MandatoryEventId, puzzle.FaultActive);
            if (puzzle.FaultActive || !schedule.IsDue(now))
                return;
            if (!Powered)
                return; // a fault never starts in the dark; it waits for the power
            if (!MandatoryEventDirector.CanBegin(MandatoryEventId))
            {
                waitingForGap = true;
                return;
            }
            if (waitingForGap)
                Debug.Log("[Wire] the mandatory-event gap has passed; the helm wire fault starts now.");
            waitingForGap = false;
            ServerBeginFault();
        }

        void ServerBeginFault()
        {
            ServerReleaseAll();
            if (!puzzle.StartFault())
                return;
            schedule.Clear();
            MandatoryEventDirector.MarkBegun(MandatoryEventId);
            resetAt = double.PositiveInfinity;
            ServerPublish();
            Debug.Log($"[Wire] helm wire fault: LED {puzzle.Led}; {ServerSolution}.");
            RpcEvent(WireEventKind.FaultBegan, 255, 255, (byte)puzzle.Led, 0);
        }

        void ServerReset()
        {
            resetAt = double.PositiveInfinity;
            ServerReleaseAll();
            if (!puzzle.ResetAfterWrong())
                return;
            ServerPublish();
            Debug.Log($"[Wire] cables pulled out; new LED {puzzle.Led}; {ServerSolution}.");
            RpcEvent(WireEventKind.Reset, 255, 255, (byte)puzzle.Led, 0);
        }

        void ServerPublish()
        {
            faultActive = puzzle.FaultActive;
            led = (byte)puzzle.Led;
            plugMask = puzzle.PlugMask;
            wrongSocket = puzzle.WrongSocket;
            pendingReset = puzzle.PendingReset;
            puzzleId = puzzle.PuzzleId;
        }

        void ServerReleaseAll()
        {
            for (int i = 0; i < holders.Count; i++)
                if (holders[i] != 0)
                    holders[i] = 0;
        }

        void ServerDropLostHolders()
        {
            for (int i = 0; i < holders.Count; i++)
                if (holders[i] != 0 && !NetworkServer.spawned.ContainsKey(holders[i]))
                    holders[i] = 0;
        }

        bool ServerAccepts(NetworkConnectionToClient sender)
        {
            if (puzzle == null)
                return false;
            // Host calls from its own objects can arrive with a null sender (Mirror #4058). A remote connection without
            // a player object has no position to check: refuse it.
            if (sender == null)
                return true;
            if (sender.identity == null)
                return sender is LocalConnectionToClient;
            float range = config != null ? config.serverRangeMeters : 3.5f;
            return (sender.identity.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        static uint NetIdOf(NetworkConnectionToClient sender) =>
            sender != null && sender.identity != null ? sender.identity.netId
            : NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;

        bool ServerWorkable => puzzle != null && puzzle.FaultActive && !puzzle.PendingReset && Powered;

        [Command(requiresAuthority = false)]
        void CmdGrab(byte cable, Vector3 localPos, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            ServerGrab(cable, localPos, NetIdOf(sender));
        }

        // A held plug is always within reach of the cabinet: refuse garbage (NaN, far away) from a client.
        static bool SaneLocal(Vector3 p) =>
            !float.IsNaN(p.x) && !float.IsNaN(p.y) && !float.IsNaN(p.z) && p.sqrMagnitude <= 2.25f;

        void ServerGrab(byte cable, Vector3 localPos, uint actor)
        {
            if (!SaneLocal(localPos))
                return;
            if (!ServerWorkable || cable >= WireSolution.Count || holders.Count <= cable)
                return;
            if (holders[cable] != 0 && holders[cable] != actor)
                return; // someone else has it
            for (int i = 0; i < holders.Count; i++)
                if (i != cable && holders[i] == actor && actor != 0)
                    holders[i] = 0; // one plug per hand
            if (puzzle.SocketOf((WireCable)cable) >= 0)
            {
                int socket = puzzle.SocketOf((WireCable)cable);
                if (!puzzle.Unplug((WireCable)cable))
                    return;
                ServerPublish();
                RpcEvent(WireEventKind.Unplugged, cable, (byte)socket, (byte)puzzle.Led, actor);
            }
            heldPositions[cable] = localPos;
            holders[cable] = actor == 0 ? 1u : actor;
        }

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        void CmdHold(byte cable, Vector3 localPos, NetworkConnectionToClient sender = null)
        {
            if (cable >= WireSolution.Count || holders.Count <= cable || !SaneLocal(localPos))
                return;
            uint actor = NetIdOf(sender);
            if (holders[cable] == 0 || (holders[cable] != actor && actor != 0))
                return;
            heldPositions[cable] = localPos;
        }

        [Command(requiresAuthority = false)]
        void CmdRelease(byte cable, byte socket, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            ServerRelease(cable, socket, NetIdOf(sender));
        }

        void ServerRelease(byte cable, byte socket, uint actor)
        {
            if (puzzle == null || cable >= WireSolution.Count || holders.Count <= cable)
                return;
            if (holders[cable] == 0 || (holders[cable] != actor && actor != 0 && holders[cable] != 1u))
                return;
            holders[cable] = 0;
            if (socket >= WireSolution.Count || !ServerWorkable)
                return; // dropped: the cable falls to the cabinet floor
            InsertResult r = puzzle.TryInsert((WireCable)cable, (WireSocket)socket);
            switch (r)
            {
                case InsertResult.Ignored:
                    return;
                case InsertResult.Correct:
                    ServerPublish();
                    RpcEvent(WireEventKind.Plugged, cable, socket, (byte)puzzle.Led, actor);
                    return;
                case InsertResult.Solved:
                    ServerReleaseAll();
                    schedule = repeatSchedule;
                    schedule.ScheduleFrom(NetworkTime.time);
                    ServerPublish();
                    Debug.Log($"[Wire] helm wires repaired; next fault in {ServerSecondsToNextFault:F0} s.");
                    RpcEvent(WireEventKind.Solved, cable, socket, (byte)puzzle.Led, actor);
                    return;
                case InsertResult.ShortCircuit when shortCircuitSuppressed:
                case InsertResult.Wrong:
                    ServerReleaseAll();
                    resetAt = NetworkTime.time + (config != null ? config.wrongResetSeconds : 2f);
                    ServerPublish();
                    Debug.Log($"[Wire] wrong cable {(WireCable)cable} → {WireSolution.SocketName((WireSocket)socket)}; reset in 2 s.");
                    RpcEvent(WireEventKind.Wrong, cable, socket, (byte)puzzle.Led, actor);
                    return;
                case InsertResult.ShortCircuit:
                    ServerReleaseAll();
                    resetAt = NetworkTime.time + (config != null ? config.shortCircuitPopSeconds : 0.35f);
                    ServerPublish();
                    Debug.Log($"[Wire] second wrong cable {(WireCable)cable} → {WireSolution.SocketName((WireSocket)socket)}: short circuit, power cut.");
                    RpcEvent(WireEventKind.ShortCircuit, cable, socket, (byte)puzzle.Led, actor);
                    if (power != null)
                        power.ServerShortCircuit();
                    return;
            }
        }

        [ClientRpc]
        void RpcEvent(WireEventKind kind, byte cable, byte socket, byte ledValue, uint actor)
        {
            WireEvent?.Invoke(kind, cable == 255 ? -1 : cable, socket == 255 ? -1 : socket, (WireLed)ledValue, actor);
        }

        /// <summary>Dev/test hook (server only): start the fault now, ignoring the timer and the gap (still recorded).</summary>
        [Server]
        public void ServerForceFault()
        {
            if (puzzle != null && !puzzle.FaultActive)
                ServerBeginFault();
        }

        /// <summary>Dev/test hook (server only): make the fault due now; it still waits for power and the gap.</summary>
        [Server]
        public void ServerMakeFaultDue()
        {
            if (puzzle != null && !puzzle.FaultActive)
                schedule.MakeDueNow(NetworkTime.time);
        }

        /// <summary>Dev/test hook (server only): act as a player putting a cable into a socket.</summary>
        [Server]
        public void ServerInsert(int cable, int socket)
        {
            if (cable < 0 || cable >= WireSolution.Count)
                return;
            ServerGrab((byte)cable, Vector3.zero, 0);
            ServerRelease((byte)cable, (byte)Mathf.Clamp(socket, 0, 255), 0);
        }

        /// <summary>Dev/test hook (server only): the socket the given cable must go in now, or -1.</summary>
        [Server]
        public int ServerCorrectSocket(int cable) =>
            puzzle != null && puzzle.FaultActive && cable >= 0 && cable < WireSolution.Count
                ? (int)WireSolution.SocketFor(puzzle.Led, (WireCable)cable) : -1;

        // ---------------------------------------------------------------- client

        void OnBoolSync(bool oldValue, bool newValue) => Changed?.Invoke();
        void OnByteSync(byte oldValue, byte newValue) => Changed?.Invoke();
        void OnIntSync(int oldValue, int newValue) => Changed?.Invoke();

        /// <summary>Local player grabbed a plug.</summary>
        public void RequestGrab(int cable, Vector3 localPos)
        {
            if (NetworkClient.active && cable >= 0 && cable < WireSolution.Count)
                CmdGrab((byte)cable, localPos);
        }

        /// <summary>Local player moves the held plug (call at a low rate).</summary>
        public void RequestHold(int cable, Vector3 localPos)
        {
            if (NetworkClient.active && cable >= 0 && cable < WireSolution.Count)
                CmdHold((byte)cable, localPos);
        }

        /// <summary>Local player let go of the plug: into a socket (0–3) or dropped (-1).</summary>
        public void RequestRelease(int cable, int socket)
        {
            if (NetworkClient.active && cable >= 0 && cable < WireSolution.Count)
                CmdRelease((byte)cable, socket < 0 || socket >= WireSolution.Count ? NoSocket : (byte)socket);
        }
    }
}
