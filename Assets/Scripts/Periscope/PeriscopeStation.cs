using System;
using Mirror;
using UnderPressure.Periscope.Logic;
using UnityEngine;

namespace UnderPressure.Periscope
{
    /// <summary>
    /// The periscope (MAIN_GDD › Periskop): one player at a time looks through it and turns it 360° with the mouse;
    /// the other player is refused while it is in use ("dolu", user decision 2026-11-28). A power cut does not touch it
    /// (user decision 2026-11-28): it never asks the ship's power.
    /// </summary>
    /// <remarks>
    /// Server-authoritative, like <see cref="Power.PowerFuseStation"/> and the helm controls:
    /// <list type="bullet">
    /// <item>The rules (<see cref="PeriscopeSeat"/>) live only on the server.</item>
    /// <item>SyncVars mirror the state for late joiners: the user's netId and the yaw.</item>
    /// <item>Players ask with <c>[Command(requiresAuthority = false)]</c>; the server checks the range, that the
    /// periscope is free and that only the user turns it. Nobody enters before the server has named them as the user,
    /// so two simultaneous E presses cannot both get in.</item>
    /// <item>A user who disconnects or ends up out of range is released.</item>
    /// <item>Not a mandatory event and no ClientRpc: everything a peer draws follows from the two SyncVars.</item>
    /// </list>
    /// The scene object stands at the inner periscope, so the range check measures from it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PeriscopeStation : NetworkBehaviour
    {
        public PeriscopeConfig config;

        [SyncVar(hook = nameof(OnUserSync))] uint user;
        [SyncVar] float yaw;

        readonly PeriscopeSeat seat = new PeriscopeSeat();

        /// <summary>The user changed (old netId, new netId; 0 = nobody). Fires on clients, the host included.</summary>
        public event Action<uint, uint> UserChanged;

        /// <summary>netId of the player looking through it, 0 when free.</summary>
        public uint User => user;

        /// <summary>The synced direction, degrees 0…360 (0 = the bow).</summary>
        public float Yaw => yaw;

        public bool InUse => user != 0;

        // ---------------------------------------------------------------- server

        public override void OnStartServer()
        {
            if (config == null)
                Debug.LogError("[Periscope] PeriscopeStation has no PeriscopeConfig.", this);
            seat.Release();
            ServerPublish();
        }

        [ServerCallback]
        void Update()
        {
            if (seat.Free)
                return;
            if (!UserStillHere(seat.User))
            {
                Debug.Log($"[Periscope] user {seat.User} left or walked away: periscope freed.");
                seat.Release();
                ServerPublish();
            }
        }

        bool UserStillHere(uint netId)
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity id) || id == null)
                return false;
            float range = (config != null ? config.serverRangeMeters : 3f) + 0.5f;
            return FlatDistanceSqr(id.transform.position) <= range * range;
        }

        /// <summary>
        /// Distance along the floor: this object hangs at ceiling height and a player's position is their feet, so a 3D
        /// distance would refuse players the crosshair still reaches.
        /// </summary>
        float FlatDistanceSqr(Vector3 p)
        {
            Vector3 d = p - transform.position;
            d.y = 0f;
            return d.sqrMagnitude;
        }

        void ServerPublish()
        {
            user = seat.User;
            yaw = seat.Yaw;
        }

        bool ServerAccepts(NetworkConnectionToClient sender, out uint actor)
        {
            actor = 0;
            // Host calls from its own objects can arrive with a null sender (Mirror #4058): the host's local player.
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            if (sender == null || sender.identity == null)
                return false;
            actor = sender.identity.netId;
            float range = config != null ? config.serverRangeMeters : 3f;
            return FlatDistanceSqr(sender.identity.transform.position) <= range * range;
        }

        [Command(requiresAuthority = false)]
        void CmdUse(NetworkConnectionToClient sender = null)
        {
            if (!ServerAccepts(sender, out uint actor))
                return;
            PeriscopeUseResult r = seat.TryUse(actor);
            if (r == PeriscopeUseResult.Accepted)
                Debug.Log($"[Periscope] player {actor} looks through the periscope.");
            ServerPublish();
        }

        [Command(requiresAuthority = false)]
        void CmdLeave(float finalYaw, NetworkConnectionToClient sender = null)
        {
            // No range check: stepping away is always allowed.
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            if (sender == null || sender.identity == null)
                return;
            uint actor = sender.identity.netId;
            seat.SetYaw(actor, finalYaw);   // the last turn travels with the leave so it cannot be lost
            if (seat.Leave(actor))
                Debug.Log($"[Periscope] player {actor} stepped away at {seat.Yaw:F0}°.");
            ServerPublish();
        }

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        void CmdSetYaw(float value, NetworkConnectionToClient sender = null)
        {
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            if (sender == null || sender.identity == null)
                return;
            if (seat.SetYaw(sender.identity.netId, value))
                yaw = seat.Yaw;
        }

        /// <summary>Dev/test hook (server only): act as a player.</summary>
        [Server]
        public PeriscopeUseResult ServerTryUse(uint netId)
        {
            PeriscopeUseResult r = seat.TryUse(netId);
            ServerPublish();
            return r;
        }

        /// <summary>Dev/test hook (server only): free it.</summary>
        [Server]
        public void ServerRelease()
        {
            seat.Release();
            ServerPublish();
        }

        // ---------------------------------------------------------------- client

        void OnUserSync(uint oldValue, uint newValue) => UserChanged?.Invoke(oldValue, newValue);

        /// <summary>Local player pressed E on it.</summary>
        public void RequestUse()
        {
            if (NetworkClient.active)
                CmdUse();
        }

        /// <summary>Local user pressed E or Esc.</summary>
        public void RequestLeave(float finalYaw)
        {
            if (NetworkClient.active)
                CmdLeave(finalYaw);
        }

        /// <summary>Local user turned it.</summary>
        public void SendYaw(float value)
        {
            if (NetworkClient.active)
                CmdSetYaw(value);
        }
    }
}
