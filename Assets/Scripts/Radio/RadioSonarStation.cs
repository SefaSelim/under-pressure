using System;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Power;
using UnderPressure.Radio.Logic;
using UnityEngine;

namespace UnderPressure.Radio
{
    /// <summary>
    /// The radio and sonar module (MAIN_GDD › Radyo ve sonar): the sonar screen asks for a frequency and direction,
    /// the player tunes the two knobs, presses the direction, decodes the Morse word on the radio and types it on the
    /// sonar keyboard; the sonar opens for <see cref="RadioSonarConfig.openSeconds"/>, then the American system
    /// changes and the sonar locks again with a new target and word.
    /// </summary>
    /// <remarks>
    /// Server-authoritative. Authority map:
    /// <list type="bullet">
    /// <item>Rules (<see cref="RadioModule"/>) live only on the server; every SyncVar below mirrors it, so a late joiner
    /// draws the current state from its SyncVars in <see cref="OnStartClient"/>.</item>
    /// <item>Players send input with <c>[Command(requiresAuthority = false)]</c>; the server checks range and values.</item>
    /// <item>Knobs are predicted locally while turning (sent every <see cref="RadioSonarConfig.knobSendInterval"/>).</item>
    /// <item>Morse playback is derived from <see cref="signalStart"/> (NetworkTime) on every peer, so both players see
    /// and hear the same mark at the same time.</item>
    /// <item>Code results and button presses are events (ClientRpc); nothing a late joiner needs travels by Rpc.</item>
    /// <item>No player holds the station, so a disconnect releases nothing.</item>
    /// </list>
    /// Presentation listens to the C# events here and never the other way round.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class RadioSonarStation : NetworkBehaviour
    {
        public const int PartBackspace = 40;
        public const int PartEnter = 41;
        public const int PartKeyBase = 10;
        public const string MandatoryEventId = "radio-code-change";

        public RadioSonarConfig config;

        [Tooltip("The ship's power (fuse panel). Without power the radio and sonar are dead (MAIN_GDD › Sigorta kutusu).")]
        public PowerFuseStation power;

        [SyncVar(hook = nameof(OnStateSync))] byte state;
        [SyncVar(hook = nameof(OnLeftSync))] int left;
        [SyncVar(hook = nameof(OnRightSync))] int right;
        [SyncVar(hook = nameof(OnByteSync))] byte pressed;
        [SyncVar(hook = nameof(OnIntSync))] int targetWhole;
        [SyncVar(hook = nameof(OnIntSync))] int targetFrac;
        [SyncVar(hook = nameof(OnByteSync))] byte targetDir;
        [SyncVar(hook = nameof(OnWordSync))] string word = "";
        [SyncVar(hook = nameof(OnTypedSync))] string typed = "";
        [SyncVar] double signalStart;
        [SyncVar] double unlockedAt;
        [SyncVar(hook = nameof(OnSystemSync))] int systemIndex;

        RadioModule module;
        bool serverWasPowered = true;
        double powerLostAt;

        /// <summary>
        /// True while the ship has power. Read from the fuse panel's synced state, so it is the same on every peer.
        /// Without a power station in the scene the radio always has power.
        /// </summary>
        public bool Powered => power == null || power.Powered;

        // Local knob prediction.
        readonly int[] localKnob = new int[2];
        readonly float[] localKnobUntil = new float[2];
        readonly int[] sentKnob = { int.MinValue, int.MinValue };
        readonly bool[] knobPending = new bool[2];
        float nextKnobSend;

        MorseTimeline timeline;

        /// <summary>Something any screen shows changed (state, knob, direction, target, typed text).</summary>
        public event Action Changed;

        /// <summary>The state changed (old, new).</summary>
        public event Action<RadioModuleState, RadioModuleState> StateChanged;

        /// <summary>A knob moved by one or more steps (0 = left, 1 = right); fires for local and remote turns.</summary>
        public event Action<int> KnobStepped;

        /// <summary>A button or key was pressed (part code); fires once per press on every peer.</summary>
        public event Action<int> PartPressed;

        /// <summary>The server judged a typed code: true = accepted.</summary>
        public event Action<bool> CodeJudged;

        /// <summary>The American system changed (new target and word, sonar locked).</summary>
        public event Action SystemRotated;

        public RadioModuleState State => (RadioModuleState)state;
        public RadioTarget Target => new RadioTarget(targetWhole, targetFrac, (RadioDirection)targetDir);
        public RadioDirection Pressed => (RadioDirection)pressed;
        public string Typed => typed ?? "";
        public int SystemIndex => systemIndex;
        public bool HasConfig => config != null;

        /// <summary>Knob value to draw: the local prediction while this player turns it, else the server's.</summary>
        public int DisplayKnob(int side)
        {
            side = Mathf.Clamp(side, 0, 1);
            if (Time.unscaledTime < localKnobUntil[side])
                return localKnob[side];
            return side == 0 ? left : right;
        }

        public bool FrequencyTuned => Target.FrequencyMatches(DisplayKnob(0), DisplayKnob(1));

        /// <summary>Seconds left before the system changes (full while the sonar is closed).</summary>
        public float OpenSecondsLeft
        {
            get
            {
                if (config == null)
                    return 0f;
                if (State != RadioModuleState.Unlocked)
                    return config.openSeconds;
                return Mathf.Max(0f, config.openSeconds - (float)(NetworkTime.time - unlockedAt));
            }
        }

        /// <summary>
        /// The word's Morse loop and the current position on it in units (negative during the lead-in).
        /// False unless the radio is receiving.
        /// </summary>
        public bool TryGetMorse(out MorseTimeline loop, out double unitNow)
        {
            loop = null;
            unitNow = 0;
            if (config == null || !Powered || State != RadioModuleState.Signal || string.IsNullOrEmpty(word))
                return false;
            if (timeline == null || timeline.Word != word)
                timeline = MorseCode.BuildTimeline(word, config.morseTiming);
            loop = timeline;
            unitNow = MorseUnitAt(NetworkTime.time);
            return true;
        }

        /// <summary>Morse unit position at a given NetworkTime (used by the audio thread through a snapshot).</summary>
        public double MorseUnitAt(double networkTime) =>
            config == null ? 0 : (networkTime - signalStart - config.morseLeadInSeconds) / config.morseUnitSeconds;

        public double SignalStart => signalStart;

        // ---------------------------------------------------------------- server

        public override void OnStartServer()
        {
            if (config == null)
            {
                Debug.LogError("[Radio] RadioSonarStation has no RadioSonarConfig.", this);
                return;
            }
            module = new RadioModule(config.ModuleSettings, new System.Random(Environment.TickCount));
            ServerPublish(force: true);
        }

        [ServerCallback]
        void Update()
        {
            if (module == null)
                return;
            if (!ServerTrackPower())
                return; // no power: the open timer pauses and nothing changes until it returns
            // The code change is a mandatory event (MAIN_GDD › Zorunlu eventler): when it is due but another mandatory
            // event started less than the minimum gap ago, the open timer holds at zero until the director allows it.
            bool mayRotate = module.State != RadioModuleState.Unlocked || module.OpenSecondsLeft > Time.deltaTime
                             || MandatoryEventDirector.CanBegin(MandatoryEventId);
            if (module.Tick(Time.deltaTime, mayRotate))
            {
                MandatoryEventDirector.MarkBegun(MandatoryEventId);
                ServerPublish(force: false);
                Debug.Log($"[Radio] American system changed: {module.Target} word {module.Word}");
            }
        }

        /// <summary>
        /// Server: follows the ship's power. When it returns, the sonar's open time resumes where it stopped (the outage
        /// is not counted) and a Morse signal starts again from the beginning of the word. Returns true while powered.
        /// </summary>
        bool ServerTrackPower()
        {
            bool on = Powered;
            if (on == serverWasPowered)
                return on;
            serverWasPowered = on;
            if (!on)
            {
                powerLostAt = NetworkTime.time;
                Debug.Log("[Radio] power lost: radio and sonar are off.");
                return false;
            }
            double off = NetworkTime.time - powerLostAt;
            if (module.State == RadioModuleState.Unlocked)
                unlockedAt += off;
            if (module.State == RadioModuleState.Signal)
                signalStart = NetworkTime.time;
            Debug.Log($"[Radio] power back after {off:F1} s: radio and sonar resume.");
            return true;
        }

        void ServerPublish(bool force)
        {
            var oldState = (RadioModuleState)state;
            RadioModuleState newState = module.State;
            if (newState == RadioModuleState.Signal && (oldState != RadioModuleState.Signal || force))
                signalStart = NetworkTime.time;
            if (newState == RadioModuleState.Unlocked && oldState != RadioModuleState.Unlocked)
                unlockedAt = NetworkTime.time;

            left = module.Left;
            right = module.Right;
            pressed = (byte)module.Pressed;
            targetWhole = module.Target.Whole;
            targetFrac = module.Target.Frac;
            targetDir = (byte)module.Target.Direction;
            word = module.Word;
            typed = module.Typed;
            systemIndex = module.SystemIndex;
            state = (byte)newState;
        }

        bool ServerAccepts(NetworkConnectionToClient sender)
        {
            if (module == null || !Powered)
                return false;
            // Host calls from its own objects can arrive with a null sender (Mirror #4058).
            if (sender == null || sender.identity == null)
                return true;
            float range = config != null ? config.serverRangeMeters : 4.5f;
            return (sender.identity.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        [Command(requiresAuthority = false)]
        void CmdSetKnob(byte side, int value, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            bool changed = side == 0 ? module.SetLeft(value) : module.SetRight(value);
            if (changed)
                ServerPublish(force: false);
        }

        [Command(requiresAuthority = false)]
        void CmdPressDirection(byte dir, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender) || dir < 1 || dir > 4)
                return;
            module.PressDirection((RadioDirection)dir);
            ServerPublish(force: false);
            RpcPartPressed(dir);
        }

        [Command(requiresAuthority = false)]
        void CmdTypeLetter(char c, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            char u = char.ToUpperInvariant(c);
            if (module.TypeLetter(u))
                ServerPublish(force: false);
            if (u >= 'A' && u <= 'Z')
                RpcPartPressed(PartKeyBase + (u - 'A'));
        }

        [Command(requiresAuthority = false)]
        void CmdBackspace(NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            if (module.Backspace())
                ServerPublish(force: false);
            RpcPartPressed(PartBackspace);
        }

        [Command(requiresAuthority = false)]
        void CmdSubmit(NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender))
                return;
            SubmitResult r = module.Submit();
            ServerPublish(force: false);
            RpcPartPressed(PartEnter);
            if (r != SubmitResult.Ignored)
                RpcCodeJudged(r == SubmitResult.Accepted);
            if (r == SubmitResult.Accepted)
                Debug.Log($"[Radio] Code accepted ({module.Word}); sonar open for {config.openSeconds:0} s");
        }

        /// <summary>Test/debug hook (server only): run the open timer out now.</summary>
        [Server]
        public void ServerForceRotate()
        {
            if (module == null)
                return;
            module.Rotate();
            MandatoryEventDirector.MarkBegun(MandatoryEventId);
            ServerPublish(force: false);
        }

        /// <summary>
        /// Test/debug hook (server only): run the open timer out now, but still through the mandatory-event gap, so
        /// the change waits when another mandatory event started less than the gap ago. Only while the sonar is open.
        /// </summary>
        [Server]
        public void ServerMakeRotationDue() => module?.MakeRotationDue();

        /// <summary>Test/debug hook (server only): the word the radio is sending.</summary>
        [Server]
        public string ServerWord() => module?.Word;

        // ---------------------------------------------------------------- client events

        [ClientRpc]
        void RpcPartPressed(int part)
        {
            // The presser already saw and heard it locally; skip the echo of the same part.
            if (Time.unscaledTime - lastLocalPressTime > 1f)
                pendingEchoes.Clear();
            if (pendingEchoes.TryGetValue(part, out int n) && n > 0)
            {
                pendingEchoes[part] = n - 1;
                return;
            }
            PartPressed?.Invoke(part);
        }

        readonly System.Collections.Generic.Dictionary<int, int> pendingEchoes = new System.Collections.Generic.Dictionary<int, int>();
        float lastLocalPressTime;

        /// <summary>Instant local feedback for a press this player made (animation and sound before the server echo).</summary>
        public void LocalPress(int part)
        {
            pendingEchoes.TryGetValue(part, out int n);
            pendingEchoes[part] = n + 1;
            lastLocalPressTime = Time.unscaledTime;
            PartPressed?.Invoke(part);
        }

        [ClientRpc]
        void RpcCodeJudged(bool accepted) => CodeJudged?.Invoke(accepted);

        public override void OnStartClient()
        {
            Changed?.Invoke();
        }

        void OnStateSync(byte oldValue, byte newValue)
        {
            StateChanged?.Invoke((RadioModuleState)oldValue, (RadioModuleState)newValue);
            Changed?.Invoke();
        }

        void OnLeftSync(int oldValue, int newValue)
        {
            if (Time.unscaledTime >= localKnobUntil[0])
                KnobStepped?.Invoke(0);
            Changed?.Invoke();
        }

        void OnRightSync(int oldValue, int newValue)
        {
            if (Time.unscaledTime >= localKnobUntil[1])
                KnobStepped?.Invoke(1);
            Changed?.Invoke();
        }

        void OnWordSync(string oldValue, string newValue)
        {
            timeline = null;
            Changed?.Invoke();
        }

        void OnTypedSync(string oldValue, string newValue) => Changed?.Invoke();

        void OnByteSync(byte oldValue, byte newValue) => Changed?.Invoke();

        void OnIntSync(int oldValue, int newValue) => Changed?.Invoke();

        void OnSystemSync(int oldValue, int newValue)
        {
            if (newValue > oldValue)
                SystemRotated?.Invoke();
            Changed?.Invoke();
        }

        // ---------------------------------------------------------------- local input (called by StationInteractor)

        /// <summary>Turns a knob by steps with instant local feedback; the server gets the value shortly after.</summary>
        public void TurnKnob(int side, int steps)
        {
            if (config == null || steps == 0 || !Powered)
                return;
            side = Mathf.Clamp(side, 0, 1);
            int current = DisplayKnob(side);
            int next = side == 0 ? config.ranges.ClampWhole(current + steps) : config.ranges.ClampFrac(current + steps);
            if (next == current)
                return;
            localKnob[side] = next;
            localKnobUntil[side] = Time.unscaledTime + 0.6f;
            knobPending[side] = true; // sent even if a frame hitch outlasts the prediction window
            KnobStepped?.Invoke(side);
            Changed?.Invoke();
        }

        public void PressDirection(RadioDirection d)
        {
            if (NetworkClient.active && d != RadioDirection.None)
                CmdPressDirection((byte)d);
        }

        public void TypeLetter(char c)
        {
            c = NormalizeLetter(c);
            if (NetworkClient.active && c >= 'A' && c <= 'Z')
                CmdTypeLetter(c);
        }

        public void Backspace()
        {
            if (NetworkClient.active)
                CmdBackspace();
        }

        public void Submit()
        {
            if (NetworkClient.active)
                CmdSubmit();
        }

        /// <summary>Maps keyboard letters (also the Turkish ı/i and accented ones) to A–Z; anything else to '\0'.</summary>
        public static char NormalizeLetter(char c)
        {
            switch (c)
            {
                case 'ı': case 'İ': case 'i': return 'I';
                case 'ş': case 'Ş': return 'S';
                case 'ğ': case 'Ğ': return 'G';
                case 'ü': case 'Ü': return 'U';
                case 'ö': case 'Ö': return 'O';
                case 'ç': case 'Ç': return 'C';
            }
            char u = char.ToUpperInvariant(c);
            return u >= 'A' && u <= 'Z' ? u : '\0';
        }

        void LateUpdate()
        {
            if (!NetworkClient.active || config == null)
                return;
            // Send predicted knob values at a steady rate while turning, and the final value once.
            if (Time.unscaledTime < nextKnobSend)
                return;
            for (int side = 0; side < 2; side++)
            {
                int v = localKnob[side];
                if (knobPending[side] && v != sentKnob[side])
                {
                    sentKnob[side] = v;
                    CmdSetKnob((byte)side, v);
                    nextKnobSend = Time.unscaledTime + config.knobSendInterval;
                }
                if (v == sentKnob[side])
                    knobPending[side] = false;
                if (Time.unscaledTime >= localKnobUntil[side] && !knobPending[side])
                {
                    // Prediction over and nothing left to send: forget what was sent, so the same value is sent again
                    // next time even if the server rejected it (e.g. out of range) and the knob snapped back.
                    sentKnob[side] = int.MinValue;
                }
            }
        }
    }
}
