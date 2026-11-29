using Mirror;
using UnderPressure.Events;
using UnderPressure.Oxygen;
using UnderPressure.Power;
using UnderPressure.Power.Logic;
using UnderPressure.Radio;
using UnderPressure.Radio.Logic;
using UnderPressure.SubmarineSystems;
using UnderPressure.Wire;
using UnderPressure.Wire.Logic;
using UnityEngine;

namespace UnderPressure.Tutorial
{
    /// <summary>
    /// The start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi), server side. When both players are in, the cabin goes
    /// dark and the radio voice teaches each puzzle once, in order (radio tuning, Morse code on the sonar, helm wires,
    /// fuse box, oxygen): it starts
    /// the puzzle, speaks its opening line, and if the crew take longer than <see cref="TutorialConfig.hintDelay"/> or
    /// make a wrong move, gives the next of three hints (harsher and more explicit each time). When all are solved the
    /// voice says the signal is being jammed, the radio cuts out and the lights come back.
    /// </summary>
    /// <remarks>
    /// Scene object (NetworkIdentity). The server owns the flow: <see cref="active"/>, <see cref="step"/> and
    /// <see cref="hint"/> are SyncVars (the presenter darkens the cabin and points the spotlight from them, so a late
    /// joiner sees the right state); each spoken line goes to every peer through <see cref="RpcSay"/> and the ending
    /// through <see cref="RpcEnd"/>. While it runs, the mandatory events' own timers are held
    /// (<see cref="MandatoryEventDirector.Held"/>), a second wrong helm wire does not short the power, and the oxygen
    /// pressure is kept out of the danger zone. Wrong moves come from the stations' events (raised on the host too).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TutorialDirector : NetworkBehaviour
    {
        public TutorialConfig config;

        /// <summary>True from the dark opening to the moment the lights come back.</summary>
        [SyncVar] public bool active;
        /// <summary>-1 opening, 0..steps-1 the puzzle being taught, steps = the ending.</summary>
        [SyncVar] public int step = -1;
        /// <summary>Hints given for the current puzzle (0..3).</summary>
        [SyncVar] public int hint;
        /// <summary>Set once it has run (or was skipped) this session.</summary>
        [SyncVar] public bool finished;
        /// <summary>Players in the cabin now (server count, synced so every peer's skip hint knows).</summary>
        [SyncVar] public int crewAboard;

        /// <summary>
        /// True until the whole crew (<see cref="TutorialConfig.playersToStart"/>) is aboard: the tutorial waits in the
        /// invite lesson and cannot be skipped meanwhile (user, 2026-11-29).
        /// </summary>
        public bool WaitingForCrew => config != null && crewAboard < config.playersToStart;

        /// <summary>
        /// Set when the tutorial ends or is skipped; a restart (the scene reloads after the oxygen burst) does not
        /// play it again until the game is launched again (MAIN_GDD › Başlangıç eğitimi). Server side.
        /// </summary>
        public static bool PlayedThisLaunch;

        // Domain reload is off: a new Play session is a new launch.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => PlayedThisLaunch = false;

        /// <summary>Raised on every peer when a line starts: index into <see cref="TutorialConfig.lines"/>.</summary>
        public event System.Action<int> LineStarted;
        /// <summary>Raised on every peer when the signal is cut (the end).</summary>
        public event System.Action Ended;

        enum Phase { Waiting, Speaking, Working, Solved, Ending, Done }
        Phase phase = Phase.Waiting;
        double phaseUntil;          // a line or a pause ends at this network time
        double idleSince;           // since when the crew have been working without a hint
        double waitStart = -1;
        bool wrongMove;
        bool oxygenVented;

        RadioSonarStation radio;
        PowerFuseStation fuse;
        WireCabinetStation wire;
        OxygenStation oxygen;
        UnderPressure.Torpedo.TorpedoStation torpedo;
        bool torpedoWaveSeen;

        public int StepCount => config != null ? config.steps.Length : 0;
        public TutorialConfig.Step CurrentStep => config != null && step >= 0 && step < config.steps.Length ? config.steps[step] : null;

        public override void OnStartServer()
        {
            radio = FindAnyObjectByType<RadioSonarStation>();
            fuse = FindAnyObjectByType<PowerFuseStation>();
            wire = FindAnyObjectByType<WireCabinetStation>();
            oxygen = FindAnyObjectByType<OxygenStation>();
            torpedo = FindAnyObjectByType<UnderPressure.Torpedo.TorpedoStation>();
            if (config == null || !config.playTutorial || finished || PlayedThisLaunch)
            {
                finished = true;
                phase = Phase.Done;
                return;
            }
            // Hold the stations' own timers from the start, so nothing breaks before the lesson does it on purpose.
            MandatoryEventDirector.Held = true;
            // The submarine does not move until the tutorial is over (MAIN_GDD: Başlangıç eğitimi).
            drive = FindAnyObjectByType<SubmarineDrive>();
            if (drive != null) drive.engineHeld = true;
            if (radio != null) radio.CodeJudged += OnRadioJudged;
            if (fuse != null) fuse.PowerEvent += OnPowerEvent;
            if (wire != null) wire.WireEvent += OnWireEvent;
            if (oxygen != null) oxygen.OxygenEvent += OnOxygenEvent;
        }

        public override void OnStopServer()
        {
            if (!finished)
                ReleaseHolds();
            if (radio != null) radio.CodeJudged -= OnRadioJudged;
            if (fuse != null) fuse.PowerEvent -= OnPowerEvent;
            if (wire != null) wire.WireEvent -= OnWireEvent;
            if (oxygen != null) oxygen.OxygenEvent -= OnOxygenEvent;
        }

        // ------------------------------------------------------------------ wrong moves (server)

        void OnRadioJudged(bool accepted) { if (!accepted && Is(TutorialConfig.Puzzle.SonarCode)) wrongMove = true; }

        void OnPowerEvent(PowerEventKind kind, int id, int fuseIndex, FuseLetter letter, byte mask, uint actor)
        {
            if (kind == PowerEventKind.WrongFuse && Is(TutorialConfig.Puzzle.FuseBox)) wrongMove = true;
        }

        void OnWireEvent(WireEventKind kind, int cable, int socket, WireLed led, uint actor)
        {
            if ((kind == WireEventKind.Wrong || kind == WireEventKind.ShortCircuit) && Is(TutorialConfig.Puzzle.HelmWires)) wrongMove = true;
        }

        void OnOxygenEvent(OxygenEventKind kind, int pump, uint actor)
        {
            if (!Is(TutorialConfig.Puzzle.Oxygen)) return;
            if (kind == OxygenEventKind.VentStopped) wrongMove = true;
            if (kind == OxygenEventKind.VentFinished) oxygenVented = true;
        }

        bool Is(TutorialConfig.Puzzle p) => isServer && active && CurrentStep != null && CurrentStep.puzzle == p
                                            && (phase == Phase.Working || phase == Phase.Speaking);

        // ------------------------------------------------------------------ flow (server)

        void Update()
        {
            if (!isServer || config == null || phase == Phase.Done)
                return;
            int aboard = CountPlayers();
            if (crewAboard != aboard) crewAboard = aboard;
            double now = NetworkTime.time;
            KeepOxygenSafe();

            switch (phase)
            {
                case Phase.Waiting:
                    if (ReadyToStart(now))
                        Begin();
                    break;

                case Phase.Speaking:
                    if (now >= phaseUntil)
                    {
                        if (step < 0) StartStep(0);
                        else if (step >= StepCount) { phase = Phase.Ending; phaseUntil = now + 0.1; }
                        else { phase = Phase.Working; idleSince = now; wrongMove = false; }
                    }
                    break;

                case Phase.Working:
                    if (StepSolved())
                    {
                        phase = Phase.Solved;
                        phaseUntil = now + config.stepGap;
                        Debug.Log($"[Tutorial] {CurrentStep.puzzle} solved after {hint} hint(s).");
                        break;
                    }
                    bool timedOut = now - idleSince >= config.hintDelay;
                    int hintCount = CurrentStep.hints != null ? CurrentStep.hints.Length : 0;
                    if ((timedOut || wrongMove) && hint < hintCount)
                    {
                        Debug.Log($"[Tutorial] {CurrentStep.puzzle}: hint {hint + 1} ({(wrongMove ? "wrong move" : "time")}).");
                        hint++;
                        wrongMove = false;
                        Say(CurrentStep.hints[hint - 1]);
                    }
                    else if (hint >= hintCount)
                        wrongMove = false;
                    break;

                case Phase.Solved:
                    if (now >= phaseUntil)
                    {
                        if (step + 1 < StepCount) StartStep(step + 1);
                        else { step = StepCount; Say(config.endingLine); }
                    }
                    break;

                case Phase.Ending:
                    End();
                    break;
            }
        }

        static int CountPlayers()
        {
            int players = 0;
            foreach (NetworkConnectionToClient c in NetworkServer.connections.Values)
                if (c != null && c.identity != null) players++;
            return players;
        }

        // Starts with the first player alone (user, 2026-11-29: it used to wait for two, so a lone host in a build never
        // saw it); the first lesson, the invite, then holds the rest until the second player is aboard.
        bool ReadyToStart(double now)
        {
            if (crewAboard == 0)
                return false;
            if (waitStart < 0) waitStart = now;
            return now - waitStart >= config.startDelay;
        }

        void Begin()
        {
            active = true;
            step = -1;
            hint = 0;
            if (wire != null) wire.shortCircuitSuppressed = true;
            Debug.Log("[Tutorial] started.");
            Say(config.openingLine);
        }

        void StartStep(int index)
        {
            step = index;
            hint = 0;
            wrongMove = false;
            oxygenVented = false;
            TutorialConfig.Step s = config.steps[index];
            // The helm lesson leaves the wheel turned; straighten it for the rest (the boat is held still meanwhile).
            if (drive != null && drive.helmOwner == 0 && Mathf.Abs(drive.wheel) > 0.01f)
                drive.wheel = 0f;
            switch (s.puzzle)
            {
                case TutorialConfig.Puzzle.Torpedo:
                    // One American submarine comes; its torpedoes hit without damage in the tutorial (user, 2026-11-29).
                    torpedoWaveSeen = false;
                    if (torpedo != null)
                    {
                        torpedo.TutorialNoDamage = true;
                        torpedo.ServerForceWave();
                    }
                    break;
                case TutorialConfig.Puzzle.HelmWires:
                    if (wire != null && !wire.FaultActive) wire.ServerForceFault();
                    break;
                case TutorialConfig.Puzzle.FuseBox:
                    if (fuse != null && fuse.Powered) fuse.ServerForceOutage();
                    break;
                case TutorialConfig.Puzzle.Oxygen:
                    if (oxygen != null) oxygen.ServerSetPressure(config.oxygenStartPressure);
                    break;
            }
            Debug.Log($"[Tutorial] lesson {index + 1}/{StepCount}: {s.puzzle}.");
            Say(s.intro);
        }

        bool StepSolved()
        {
            switch (CurrentStep.puzzle)
            {
                case TutorialConfig.Puzzle.RadioTuning: return radio == null || radio.State != RadioModuleState.Locked;
                case TutorialConfig.Puzzle.SonarCode: return radio == null || radio.State == RadioModuleState.Unlocked;
                case TutorialConfig.Puzzle.HelmWires: return wire == null || !wire.FaultActive;
                case TutorialConfig.Puzzle.FuseBox: return fuse == null || fuse.Powered;
                case TutorialConfig.Puzzle.Oxygen: return oxygen == null || oxygenVented;
                case TutorialConfig.Puzzle.Torpedo:
                    // Done when the forced wave is over: the submarine destroyed and its torpedoes gone.
                    if (torpedo == null) return true;
                    if (torpedo.WaveActive) { torpedoWaveSeen = true; return false; }
                    return torpedoWaveSeen;
                case TutorialConfig.Puzzle.Helm:
                    // Done when someone turns the wheel past the configured angle either way.
                    return drive == null || Mathf.Abs(drive.wheel) >= config.helmLessonWheel;
                case TutorialConfig.Puzzle.ExitValves:
                    return true;   // information only: moves on when the line has been said
                case TutorialConfig.Puzzle.Invite:
                    return !WaitingForCrew;   // the first lesson: nothing goes on until the second player is aboard
            }
            return true;
        }

        void KeepOxygenSafe()
        {
            if (oxygen == null || !active || oxygen.Venting)
                return;
            bool lesson = CurrentStep != null && CurrentStep.puzzle == TutorialConfig.Puzzle.Oxygen;
            float cap = lesson ? config.oxygenCap : config.oxygenHoldPressure;
            if (step >= StepCount) cap = config.oxygenHoldPressure;
            if (oxygen.Pressure > cap)
                oxygen.ServerSetPressure(lesson ? config.oxygenStartPressure : config.oxygenHoldPressure);
        }

        void Say(string id)
        {
            int i = config.LineIndex(id);
            phase = Phase.Speaking;
            phaseUntil = NetworkTime.time + config.LineLength(i) + 0.5;
            if (i >= 0)
                RpcSay(i);
            else
                Debug.LogWarning("[Tutorial] missing line " + id);
        }

        void End()
        {
            phase = Phase.Done;
            finished = true;
            active = false;
            PlayedThisLaunch = true;
            ReleaseHolds();
            RpcEnd();
            Debug.Log("[Tutorial] finished: the crew is on its own.");
        }

        void ReleaseHolds()
        {
            if (torpedo != null) torpedo.TutorialNoDamage = false;
            if (drive != null && drive.helmOwner == 0) drive.wheel = 0f;
            MandatoryEventDirector.Held = false;
            MandatoryEventDirector.MarkBegun("tutorial");   // the first real event waits the usual gap
            if (wire != null) wire.shortCircuitSuppressed = false;
            if (drive != null) drive.engineHeld = false;
        }

        SubmarineDrive drive;

        /// <summary>
        /// Skip the tutorial now (lights back, events on their timers, the submarine moves). A fault the lesson forced
        /// is put right first, so the crew is not left with a dead cabin it did not cause.
        /// </summary>
        [Server]
        public void ServerSkip()
        {
            if (phase == Phase.Done) return;
            Debug.Log("[Tutorial] skipped.");
            if (active) RepairForcedFaults();
            step = StepCount;
            End();
        }

        /// <summary>
        /// Any player held the skip key (MAIN_GDD: herkes atlayabilir). Scene object, so no authority; the sender
        /// must be a connected player (null is the host's own call).
        /// </summary>
        [Command(requiresAuthority = false)]
        public void CmdSkip(NetworkConnectionToClient sender = null)
        {
            if (sender != null && sender.identity == null) return;
            if (WaitingForCrew) return;   // not alone: the presenter shows "second player awaited" instead
            ServerSkip();
        }

        void RepairForcedFaults()
        {
            // While the tutorial runs the stations' own timers are held, so any fault now is one a lesson forced.
            if (wire != null && wire.FaultActive)
                for (int c = 0; c < WireSolution.Count && wire.FaultActive; c++)
                {
                    int socket = wire.ServerCorrectSocket(c);
                    if (socket >= 0) wire.ServerInsert(c, socket);
                }
            if (fuse != null && !fuse.Powered && FuseCode.TryParse(fuse.ServerCode, out FuseCode code))
            {
                fuse.ServerSetDoor(true);
                fuse.ServerFlip(code.Index);
                fuse.ServerSetDoor(false);
            }
            if (oxygen != null && !oxygen.Venting && oxygen.Pressure > config.oxygenHoldPressure)
                oxygen.ServerSetPressure(config.oxygenHoldPressure);
        }

        [ClientRpc]
        void RpcSay(int line) => LineStarted?.Invoke(line);

        [ClientRpc]
        void RpcEnd() => Ended?.Invoke();
    }
}
