using System;
using Mirror;
using UnderPressure.Oxygen.Logic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.Oxygen
{
    public enum OxygenEventKind : byte
    {
        VentStarted = 1,
        VentStopped = 2,
        VentFinished = 3,
        Exploded = 4,
        PumpDown = 5,   // a player took hold of a pump
        PumpUp = 6,     // a player let go of a pump
    }

    /// <summary>
    /// The oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): one shared pressure for both cylinders rises
    /// on its own while two players are connected (fast, then slower in the danger zone: 50 % at 40 s, the alarm at
    /// 75 % at 70 s, 100 % at 110 s). From 50 % the two players vent it by holding the two pumps at the same time: the
    /// pressure drops to zero over 7 s × pressure / 100 (at least 3 s); letting go stops the vent where it is. One player
    /// alone cannot vent. At 100 % the cylinders burst, the game is over and it starts again.
    /// </summary>
    /// <remarks>
    /// Server-authoritative, like <see cref="Power.PowerFuseStation"/> and <see cref="Wire.WireCabinetStation"/>:
    /// <list type="bullet">
    /// <item>The rules (<see cref="OxygenPressure"/>) live only on the server.</item>
    /// <item>SyncVars mirror the state for late joiners: pressure, filling, venting (with its start time, so every peer
    /// animates the drop exactly), the holder of each pump and the explosion.</item>
    /// <item>Pumps are pressed and released with <c>[Command(requiresAuthority = false)]</c>; the server checks the range
    /// and that one player holds at most one pump. A holder who disconnects lets go.</item>
    /// <item>Rule outcomes go out as one ClientRpc each so every peer plays the same sound and effect.</item>
    /// <item>Not a mandatory event: it never asks <see cref="Events.MandatoryEventDirector"/> and is never held back.</item>
    /// <item>It ignores the ship's power: gauge and pumps are mechanical, bar and alarm run on a battery (user, 2026-11-28).</item>
    /// <item>After the burst the server reloads the scene for everybody (the whole game starts over).</item>
    /// </list>
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class OxygenStation : NetworkBehaviour
    {
        public const int PumpA = 0;
        public const int PumpB = 1;

        public OxygenConfig config;

        [SyncVar(hook = nameof(OnPressureSync))] float pressure;
        [SyncVar(hook = nameof(OnBoolSync))] bool filling;
        [SyncVar(hook = nameof(OnBoolSync))] bool venting;
        [SyncVar] float ventStartPressure;
        [SyncVar] float ventDuration;
        [SyncVar] double ventStartTime;
        [SyncVar(hook = nameof(OnUIntSync))] uint holderA;
        [SyncVar(hook = nameof(OnUIntSync))] uint holderB;
        [SyncVar(hook = nameof(OnBoolSync))] bool exploded;
        [SyncVar] double explodedAt;

        OxygenPressure model;
        bool restartIssued;

        /// <summary>Dev/test switch (server, debug builds): fill with one player, and a lone pump counts as both.</summary>
        public static bool DevPartner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => DevPartner = false;

        /// <summary>A server event arrived (kind, pump 0/1 or -1, netId of the player or 0). Once per event per peer.</summary>
        public event Action<OxygenEventKind, int, uint> OxygenEvent;

        /// <summary>The synced pressure changed (the presenter re-bases its prediction on it).</summary>
        public event Action PressureSynced;

        public float Pressure => pressure;
        public bool Filling => filling;
        public bool Venting => venting;
        public bool Exploded => exploded;
        public double ExplodedAt => explodedAt;
        public float VentStartPressure => ventStartPressure;
        public float VentDuration => ventDuration;
        public double VentStartTime => ventStartTime;
        public float Max => 100f;
        public bool HasConfig => config != null;
        /// <summary>Pressure % at which the gauge turns yellow / red (the danger marker uses the same levels).</summary>
        public float AlarmYellow => config != null ? config.alarmYellow : 75f;
        public float AlarmRed => config != null ? config.alarmRed : 90f;

        public uint HolderOf(int pump) => pump == PumpA ? holderA : pump == PumpB ? holderB : 0;

        /// <summary>Pressure % per second at <paramref name="p"/> (same curve as the server).</summary>
        public float FillRate(float p)
        {
            if (model == null)
                model = new OxygenPressure(config != null ? config.ToRules() : null);
            return model.FillRate(p);
        }

        // ---------------------------------------------------------------- server

        public override void OnStartServer()
        {
            model = new OxygenPressure(config != null ? config.ToRules() : null);
            if (config == null)
                Debug.LogError("[O2] OxygenStation has no OxygenConfig; GDD defaults are used.", this);
            restartIssued = false;
            ServerPublish();
        }

        [ServerCallback]
        void Update()
        {
            if (model == null)
                return;
            ServerDropLostHolders();

            bool twoPlayers = ServerPlayerCount() >= 2 || (DevPartner && Debug.isDebugBuild);
            bool a = holderA != 0, b = holderB != 0;
            if (DevPartner && Debug.isDebugBuild && (a || b))
                a = b = true;

            OxygenStep step = model.Step(Time.deltaTime, twoPlayers, a, b);
            if ((step & OxygenStep.VentStarted) != 0)
            {
                ventStartTime = NetworkTime.time;
                Debug.Log($"[O2] vent started at {model.Pressure:F1} % ({model.VentDuration:F1} s).");
            }
            filling = twoPlayers && !model.Venting && !model.Exploded;
            ServerPublish();

            if ((step & OxygenStep.VentStarted) != 0) RpcEvent(OxygenEventKind.VentStarted, -1, 0);
            if ((step & OxygenStep.VentStopped) != 0)
            {
                Debug.Log($"[O2] vent stopped at {model.Pressure:F1} %.");
                RpcEvent(OxygenEventKind.VentStopped, -1, 0);
            }
            if ((step & OxygenStep.VentFinished) != 0)
            {
                Debug.Log("[O2] vent finished: pressure 0 %.");
                RpcEvent(OxygenEventKind.VentFinished, -1, 0);
            }
            if ((step & OxygenStep.Exploded) != 0)
            {
                explodedAt = NetworkTime.time;
                holderA = 0;
                holderB = 0;
                Debug.Log("[O2] 100 %: the cylinders burst. Game over, restarting.");
                RpcEvent(OxygenEventKind.Exploded, -1, 0);
            }

            if (exploded && !restartIssued)
            {
                float wait = config != null ? config.restartSeconds : 6f;
                if (NetworkTime.time - explodedAt >= wait)
                    ServerRestart();
            }
        }

        void ServerPublish()
        {
            pressure = model.Pressure;
            venting = model.Venting;
            exploded = model.Exploded;
            ventStartPressure = model.VentStartPressure;
            ventDuration = model.VentDuration;
        }

        void ServerRestart()
        {
            restartIssued = true;
            NetworkManager nm = NetworkManager.singleton;
            string scene = SceneManager.GetActiveScene().name;
            if (nm == null)
            {
                Debug.LogError("[O2] no NetworkManager: cannot restart.", this);
                return;
            }
            Debug.Log($"[O2] restarting the game: reloading '{scene}' for everybody.");
            nm.ServerChangeScene(scene);
        }

        static int ServerPlayerCount()
        {
            int n = 0;
            foreach (NetworkConnectionToClient c in NetworkServer.connections.Values)
                if (c != null && c.identity != null)
                    n++;
            return n;
        }

        // A holder who left the game, or walked away from the station with the button still down, lets go.
        void ServerDropLostHolders()
        {
            if (holderA != 0 && !HolderInRange(holderA)) { holderA = 0; RpcEvent(OxygenEventKind.PumpUp, PumpA, 0); }
            if (holderB != 0 && !HolderInRange(holderB)) { holderB = 0; RpcEvent(OxygenEventKind.PumpUp, PumpB, 0); }
        }

        bool HolderInRange(uint netId)
        {
            if (netId == 1u && NetworkClient.localPlayer == null)
                return NetworkServer.localConnection != null; // a host without a body (tests): kept while the host runs
            if (!NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity id) || id == null)
                return false;
            float range = (config != null ? config.serverRangeMeters : 3.5f) + 0.5f;
            return (id.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        bool ServerAccepts(NetworkConnectionToClient sender)
        {
            if (model == null || model.Exploded)
                return false;
            // Host calls can arrive with a null sender (Mirror #4058); a remote connection without a body is refused.
            if (sender == null)
                return true;
            if (sender.identity == null)
                return sender is LocalConnectionToClient;
            float range = config != null ? config.serverRangeMeters : 3.5f;
            return (sender.identity.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        static uint NetIdOf(NetworkConnectionToClient sender) =>
            sender != null && sender.identity != null ? sender.identity.netId
            : NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 1u;

        [Command(requiresAuthority = false)]
        void CmdPress(byte pump, NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender) || pump > PumpB)
                return;
            uint actor = NetIdOf(sender);
            if (actor == 0)
                actor = 1u;
            uint other = pump == PumpA ? holderB : holderA;
            uint mine = pump == PumpA ? holderA : holderB;
            if (other == actor)
                return; // one player, one pump
            if (mine != 0 && mine != actor)
                return; // the other player has it
            if (mine == actor)
                return;
            if (pump == PumpA) holderA = actor; else holderB = actor;
            RpcEvent(OxygenEventKind.PumpDown, pump, actor);
        }

        [Command(requiresAuthority = false)]
        void CmdRelease(byte pump, NetworkConnectionToClient sender = null)
        {
            if (pump > PumpB)
                return;
            uint actor = NetIdOf(sender);
            if (actor == 0)
                actor = 1u;
            uint mine = pump == PumpA ? holderA : holderB;
            if (mine == 0 || mine != actor)
                return;
            if (pump == PumpA) holderA = 0; else holderB = 0;
            RpcEvent(OxygenEventKind.PumpUp, pump, actor);
        }

        [ClientRpc]
        void RpcEvent(OxygenEventKind kind, int pump, uint actor) => OxygenEvent?.Invoke(kind, pump, actor);

        /// <summary>Dev/test hook (server only): set the pressure (cancels a vent; ignored after the burst).</summary>
        [Server]
        public void ServerSetPressure(float p)
        {
            if (model == null || model.Exploded)
                return;
            bool wasVenting = model.Venting;
            model.SetPressure(p);
            ServerPublish();
            if (wasVenting)
                RpcEvent(OxygenEventKind.VentStopped, -1, 0);
            Debug.Log($"[O2] dev: pressure set to {model.Pressure:F1} %.");
        }

        // ---------------------------------------------------------------- client

        void OnPressureSync(float oldValue, float newValue) => PressureSynced?.Invoke();
        void OnBoolSync(bool oldValue, bool newValue) => PressureSynced?.Invoke();
        void OnUIntSync(uint oldValue, uint newValue) { }

        /// <summary>Local player took hold of a pump.</summary>
        public void RequestPress(int pump)
        {
            if (NetworkClient.active && (pump == PumpA || pump == PumpB))
                CmdPress((byte)pump);
        }

        /// <summary>Local player let go of a pump.</summary>
        public void RequestRelease(int pump)
        {
            if (NetworkClient.active && (pump == PumpA || pump == PumpB))
                CmdRelease((byte)pump);
        }
    }
}
