using System.Collections.Generic;
using Mirror;
using UnderPressure.Hydrophone.Logic;
using UnderPressure.Power;
using UnderPressure.Torpedo;
using UnderPressure.Torpedo.Logic;
using UnityEngine;

namespace UnderPressure.Hydrophone
{
    /// <summary>
    /// The radar room's hydrophone (MAIN_GDD › Hidrofon): one player puts the headset on, picks a range ring with the
    /// mouse wheel and listens; each listen lasts <see cref="HydrophoneRings.ListenSeconds"/> and then starts again on
    /// the same ring, so the ring stays watched. A ring holds a contact when an American submarine of the counter-torpedo
    /// battle (<see cref="TorpedoStation"/>) is inside it. A power cut silences it until the power is back.
    /// </summary>
    /// <remarks>
    /// Server-authoritative, like <see cref="TorpedoStation"/>'s joystick holder: one wearer (netId SyncVar), taken by a
    /// Command with a range check, let go when the wearer walks farther than the cord or leaves the game. The ring, the
    /// start of the current listen and its result are SyncVars, so a late joiner sees the same screen. The torpedo station
    /// and the fuse panel are optional (the new boat's test scene has neither yet): no torpedo station = no contacts, no
    /// fuse panel = always powered. <see cref="HydrophonePresenter"/> draws and plays it on every peer.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HydrophoneStation : NetworkBehaviour
    {
        public const string ObjectName = "Hydrophone";
        public const string HookName = "Hydro_Headset_Hook";

        [Tooltip("Metres from the hook (flat) the wearer may walk before the cord pulls the headset off.")]
        public float cordMeters = 1.6f;
        [Tooltip("Metres from the hook (flat) a player may stand to put the headset on (server check).")]
        public float serverReachMeters = 2.4f;

        // [NonSerialized]: Enter Play Mode Options skip the domain and scene reload here; the Editor's play-mode backup would
        // otherwise carry the last Play's wearer and ring into the next one.
        [SyncVar, System.NonSerialized] uint wearer;
        [SyncVar, System.NonSerialized] byte ring;
        [SyncVar, System.NonSerialized] double listenStart;
        [SyncVar, System.NonSerialized] bool contact;      // the current listen hears a submarine
        [SyncVar, System.NonSerialized] sbyte heard = -1;  // last finished listen on this ring: -1 none yet, 0 nothing, 1 contact
        [SyncVar, System.NonSerialized] bool powered = true;

        public uint Wearer => wearer;
        public int Ring => ring;
        public double ListenStart => listenStart;
        public bool Contact => contact;
        public int Heard => heard;
        public bool Powered => powered;
        public Transform Hook => hook;
        [System.NonSerialized] Transform hook;

        [System.NonSerialized] TorpedoStation torpedo;
        [System.NonSerialized] PowerFuseStation power;
        readonly List<float> distances = new List<float>();
        [System.NonSerialized] float nextResolve;
        [System.NonSerialized] bool missingLogged;

        void Resolve()
        {
            if (Hook == null)   // Unity null: also a destroyed one
                foreach (GameObject r in gameObject.scene.GetRootGameObjects())
                {
                    hook = Find(r.transform, HookName);
                    if (Hook != null)
                        break;
                }
            if (Hook == null && !missingLogged && (missingLogged = true))
                Debug.LogError("[Hydrophone] no \"" + HookName + "\" in the scene.", this);
            if (torpedo == null) torpedo = FindFirstObjectByType<TorpedoStation>();
            if (power == null) power = FindFirstObjectByType<PowerFuseStation>();
        }

        static Transform Find(Transform t, string name)
        {
            if (t.name == name)
                return t;
            foreach (Transform c in t)
            {
                Transform r = Find(c, name);
                if (r != null)
                    return r;
            }
            return null;
        }

        public override void OnStartServer() => Resolve();
        public override void OnStartClient() => Resolve();

        // ------------------------------------------------------------ server

        [ServerCallback]
        void Update()
        {
            if (Hook == null && Time.unscaledTime >= nextResolve)   // hook not found yet (or reloaded in the Editor): look again
            {
                nextResolve = Time.unscaledTime + 1f;
                hook = null;
                Resolve();
            }
            bool p = power == null || power.Powered;
            if (p != powered)
            {
                powered = p;
                if (p && wearer != 0)
                    ServerListen(true);   // back on: the ring is listened to from the start
            }
            if (wearer == 0)
                return;
            if (!Near(wearer, cordMeters))
            {
                Debug.Log($"[Hydrophone] wearer {wearer} walked away or left: headset off.");
                wearer = 0;
                return;
            }
            if (powered && NetworkTime.time - listenStart >= HydrophoneRings.ListenSeconds)
            {
                heard = (sbyte)(contact ? 1 : 0);
                ServerListen(false);
            }
        }

        void ServerListen(bool fresh)
        {
            listenStart = NetworkTime.time;
            if (fresh)
                heard = -1;
            distances.Clear();
            if (torpedo != null)
                foreach (TorpedoContactNet c in torpedo.Contacts)
                    if (c.Kind == ContactKind.EnemySub)
                        distances.Add(c.PositionAt(NetworkTime.time).magnitude);   // our boat is the battle's origin
            contact = HydrophoneRings.AnyIn(ring, distances);
        }

        bool Near(uint netId, float meters)
        {
            if (Hook == null || !NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity id) || id == null)
                return false;
            Vector3 d = id.transform.position - Hook.position;
            d.y = 0f;
            return d.sqrMagnitude <= meters * meters;
        }

        static uint SenderId(NetworkConnectionToClient sender)
        {
            // Host calls from its own objects can arrive with a null sender (Mirror #4058): the host's local player.
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            return sender != null && sender.identity != null ? sender.identity.netId : 0;
        }

        // ------------------------------------------------------------ requests (any peer)

        public void RequestWear() => CmdWear();
        public void RequestRemove() => CmdRemove();
        public void RequestRing(int notches) => CmdRing((sbyte)Mathf.Clamp(notches, -1, 1));

        [Command(requiresAuthority = false)]
        void CmdWear(NetworkConnectionToClient sender = null)
        {
            uint actor = SenderId(sender);
            if (actor == 0 || wearer != 0 || !Near(actor, serverReachMeters))
                return;
            wearer = actor;
            ServerListen(true);
            Debug.Log($"[Hydrophone] player {actor} put the headset on.");
        }

        [Command(requiresAuthority = false)]
        void CmdRemove(NetworkConnectionToClient sender = null)
        {
            if (wearer != 0 && SenderId(sender) == wearer)
                wearer = 0;
        }

        [Command(requiresAuthority = false)]
        void CmdRing(sbyte notches, NetworkConnectionToClient sender = null)
        {
            if (wearer == 0 || SenderId(sender) != wearer)
                return;
            int r = HydrophoneRings.Step(ring, notches);
            if (r == ring)
                return;
            ring = (byte)r;
            ServerListen(true);
        }
    }
}
