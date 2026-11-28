using System;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Power.Logic;
using UnityEngine;

namespace UnderPressure.Power
{
    public enum PowerEventKind : byte
    {
        OutageBegan = 1,
        WrongFuse = 2,
        CorrectFuse = 3,
    }

    /// <summary>
    /// The power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu): about every four minutes the ship's power
    /// cuts; the panel's five lamps light in one colour at random positions; colour → letter (note on the door), lit
    /// count → digit. The player opens the door and pulls that fuse down: the power returns and the lever stays down.
    /// A wrong fuse makes the power sputter back for a moment, springs back up and the lamps show a new puzzle.
    /// </summary>
    /// <remarks>
    /// Server-authoritative. Authority map:
    /// <list type="bullet">
    /// <item>Rules (<see cref="FusePuzzle"/>, <see cref="OutageSchedule"/>) live only on the server.</item>
    /// <item>SyncVars mirror the state for late joiners: power, letter, lamp mask, door, latched levers, puzzle id.</item>
    /// <item>Players send door toggles and fuse flips with <c>[Command(requiresAuthority = false)]</c>; the server checks
    /// range, the door, the lever index and the wrong-fuse lockout.</item>
    /// <item>Outage start, wrong and correct fuses are one ClientRpc each carrying the new puzzle, so every peer plays the
    /// flicker, the lever and the new lamps in the same order (the lamps never change before the crackle ends).</item>
    /// <item>The power cut is a mandatory event: it starts only when <see cref="MandatoryEventDirector"/> allows it.</item>
    /// <item>No player holds the panel, so a disconnect releases nothing.</item>
    /// </list>
    /// The scene object stands at the panel, so the range check measures from the panel.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PowerFuseStation : NetworkBehaviour
    {
        public const string MandatoryEventId = "power-cut";

        public PowerFuseConfig config;

        [SyncVar(hook = nameof(OnPoweredSync))] bool powered = true;
        [SyncVar(hook = nameof(OnByteSync))] byte letter;
        [SyncVar(hook = nameof(OnByteSync))] byte lampMask;
        [SyncVar(hook = nameof(OnDoorSync))] bool doorOpen;
        [SyncVar(hook = nameof(OnIntSync))] int latchedMask;
        [SyncVar(hook = nameof(OnIntSync))] int puzzleId;

        FusePuzzle puzzle;
        OutageSchedule schedule;
        double lockedUntil;
        bool waitingForGap;

        /// <summary>
        /// A server event arrived (kind, puzzle id, fuse index or 255, letter, lamp mask, netId of the player who did it
        /// or 0). Fires once per event on every peer.
        /// </summary>
        public event Action<PowerEventKind, int, int, FuseLetter, byte, uint> PowerEvent;

        /// <summary>The door state changed (open), from the server.</summary>
        public event Action<bool> DoorChanged;

        /// <summary>Any synced value changed (used by the presenter to repair a missed event).</summary>
        public event Action Changed;

        public bool Powered => powered;
        public bool DoorOpen => doorOpen;
        public FuseLetter Letter => (FuseLetter)letter;
        public byte LampMask => lampMask;
        public int LatchedMask => latchedMask;
        public int PuzzleId => puzzleId;

        /// <summary>Seconds until the next cut is due on the server (infinity during an outage); server only.</summary>
        public double ServerSecondsToNextOutage => schedule == null ? double.PositiveInfinity : schedule.NextDue - NetworkTime.time;

        /// <summary>The code to pull right now; server only (tests and debug).</summary>
        public string ServerCode => puzzle != null && !puzzle.Powered ? puzzle.Code.ToString() : null;

        // ---------------------------------------------------------------- server

        public override void OnStartServer()
        {
            if (config == null)
            {
                Debug.LogError("[Power] PowerFuseStation has no PowerFuseConfig.", this);
                return;
            }
            var rng = new System.Random(Environment.TickCount ^ 0x5F3759DF);
            puzzle = new FusePuzzle(rng);
            schedule = new OutageSchedule(config.outageInterval, config.outageJitter, rng);
            schedule.ScheduleFrom(NetworkTime.time);
            ServerPublish();
            Debug.Log($"[Power] first power cut due in {ServerSecondsToNextOutage:F0} s.");
        }

        [ServerCallback]
        void Update()
        {
            // The outage counts as running until the power is back (no other mandatory event starts meanwhile).
            if (puzzle != null)
                MandatoryEventDirector.SetActive(MandatoryEventId, !puzzle.Powered);
            if (puzzle == null || !puzzle.Powered)
                return;
            double now = NetworkTime.time;
            if (!schedule.IsDue(now))
                return;
            if (!MandatoryEventDirector.CanBegin(MandatoryEventId))
            {
                waitingForGap = true;
                return;
            }
            if (waitingForGap)
                Debug.Log("[Power] the mandatory-event gap has passed; the power cut starts now.");
            waitingForGap = false;
            ServerBeginOutage();
        }

        void ServerBeginOutage()
        {
            if (!puzzle.StartOutage())
                return;
            schedule.Clear();
            MandatoryEventDirector.MarkBegun(MandatoryEventId);
            lockedUntil = 0;
            ServerPublish();
            Debug.Log($"[Power] power cut: code {puzzle.Code} (lamps {Convert.ToString(puzzle.LampMask, 2).PadLeft(5, '0')}).");
            RpcEvent(PowerEventKind.OutageBegan, puzzle.PuzzleId, 255, (byte)puzzle.Code.Letter, puzzle.LampMask, 0);
        }

        void ServerPublish()
        {
            powered = puzzle.Powered;
            letter = (byte)puzzle.Code.Letter;
            lampMask = puzzle.LampMask;
            latchedMask = puzzle.LatchedMask;
            puzzleId = puzzle.PuzzleId;
        }

        bool ServerAccepts(NetworkConnectionToClient sender)
        {
            if (puzzle == null)
                return false;
            // Host calls from its own objects can arrive with a null sender (Mirror #4058). A remote connection without
            // a player object yet (or any more) has no position to check: refuse it.
            if (sender == null)
                return true;
            if (sender.identity == null)
                return sender is LocalConnectionToClient;
            float range = config != null ? config.serverRangeMeters : 3.5f;
            return (sender.identity.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        static uint NetIdOf(NetworkConnectionToClient sender) =>
            sender != null && sender.identity != null ? sender.identity.netId : 0;

        [Command(requiresAuthority = false)]
        void CmdToggleDoor(NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            doorOpen = !doorOpen;
        }

        [Command(requiresAuthority = false)]
        void CmdFlip(byte index, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            ServerHandleFlip(index, NetIdOf(sender));
        }

        void ServerHandleFlip(byte index, uint actor)
        {
            if (puzzle == null || !doorOpen || index >= FuseCode.Count)
                return;
            if (NetworkTime.time < lockedUntil)
                return;
            FlipResult r = puzzle.Flip(index);
            if (r == FlipResult.Ignored)
                return;
            if (r == FlipResult.Wrong)
            {
                lockedUntil = NetworkTime.time + (config != null ? config.wrongLockoutSeconds : 0.65f);
                ServerPublish();
                Debug.Log($"[Power] wrong fuse {FuseCode.FromIndex(index)}; new code {puzzle.Code}.");
                RpcEvent(PowerEventKind.WrongFuse, puzzle.PuzzleId, index, (byte)puzzle.Code.Letter, puzzle.LampMask, actor);
            }
            else
            {
                schedule.ScheduleFrom(NetworkTime.time);
                ServerPublish();
                Debug.Log($"[Power] correct fuse {FuseCode.FromIndex(index)}: power restored; next cut in {ServerSecondsToNextOutage:F0} s.");
                RpcEvent(PowerEventKind.CorrectFuse, puzzle.PuzzleId, index, (byte)puzzle.Code.Letter, 0, actor);
            }
        }

        [ClientRpc]
        void RpcEvent(PowerEventKind kind, int id, byte fuse, byte letterValue, byte mask, uint actor)
        {
            PowerEvent?.Invoke(kind, id, fuse, (FuseLetter)letterValue, mask, actor);
        }

        /// <summary>Dev/test hook (server only): cut the power now, ignoring the timer and the gap (still recorded).</summary>
        [Server]
        public void ServerForceOutage()
        {
            if (puzzle == null || !puzzle.Powered)
                return;
            ServerBeginOutage();
        }

        /// <summary>
        /// A short circuit elsewhere (the helm wire cabinet, MAIN_GDD › Dümen elektriği) trips the power now: the same
        /// outage as the timed one, so it skips the gap (still recorded) and the next timed cut counts from the repair.
        /// </summary>
        [Server]
        public void ServerShortCircuit()
        {
            if (puzzle == null || !puzzle.Powered)
                return;
            Debug.Log("[Power] short circuit: the power trips.");
            ServerBeginOutage();
        }

        /// <summary>Dev/test hook (server only): make the cut due now; it still waits for the mandatory-event gap.</summary>
        [Server]
        public void ServerMakeOutageDue()
        {
            if (puzzle != null && puzzle.Powered)
                schedule.MakeDueNow(NetworkTime.time);
        }

        /// <summary>Dev/test hook (server only): act as a player at the panel.</summary>
        [Server]
        public void ServerFlip(int index) => ServerHandleFlip((byte)Mathf.Clamp(index, 0, 255), 0);

        [Server]
        public void ServerSetDoor(bool open) => doorOpen = open;

        // ---------------------------------------------------------------- client

        void OnPoweredSync(bool oldValue, bool newValue) => Changed?.Invoke();
        void OnByteSync(byte oldValue, byte newValue) => Changed?.Invoke();
        void OnIntSync(int oldValue, int newValue) => Changed?.Invoke();

        void OnDoorSync(bool oldValue, bool newValue)
        {
            DoorChanged?.Invoke(newValue);
            Changed?.Invoke();
        }

        /// <summary>Local player clicked the door.</summary>
        public void RequestToggleDoor()
        {
            if (NetworkClient.active)
                CmdToggleDoor();
        }

        /// <summary>Local player clicked a fuse (code index 0–19).</summary>
        public void RequestFlip(int index)
        {
            if (NetworkClient.active && index >= 0 && index < FuseCode.Count)
                CmdFlip((byte)index);
        }
    }
}
