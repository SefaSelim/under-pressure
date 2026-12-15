using System.Collections.Generic;
using Mirror;
using UnderPressure.Fire.Logic;
using UnderPressure.Player;
using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>One extinguisher as every peer knows it. The charge is the one at <see cref="stamp"/>.</summary>
    public struct ExtinguisherState
    {
        public ExtinguisherPlace place;
        public sbyte station;     // on a station: its index
        public uint carrier;      // carried: the player's netId
        public Vector3 position;  // on the deck: where it stands
        public float yaw;         // on the deck: which way it faces
        public float charge;      // 0..1 at stamp
        public double stamp;      // NetworkTime
        public bool spraying;
    }

    /// <summary>The parts of one fire station in the scene.</summary>
    public sealed class FireStationParts
    {
        public Transform root;
        public Transform bottle;
        public Transform nozzle;
        public Transform lever;
        public Renderer hose;
        public Renderer lampLens;
        public Collider bottleCollider;
        /// <summary>The CHARGE LED bar right of the bottle, bottom (0 %) to top (empty on an old model).</summary>
        public Renderer[] gaugeSegments;
    }

    /// <summary>
    /// The boat's fire extinguishers (MAIN_GDD › Yangın söndürme): one hangs in every room. A player takes one with a
    /// click and carries it in both hands, sprays foam while the button is held (a full one lasts 8 s), sets it down
    /// anywhere or hangs it on any free station, where it fills (20 s from empty).
    /// </summary>
    /// <remarks>
    /// Server-authoritative, like <see cref="Oxygen.OxygenStation"/>. One networked object for the whole boat: the state
    /// of all bottles is a <see cref="SyncList{T}"/> (late joiners read it whole), and the stations are found in the
    /// scene by name, so the room prefabs carry no network component. Charge runs on every peer from its last known
    /// value and <see cref="NetworkTime"/>; only changes are sent. A carrier who leaves the game leaves the bottle
    /// standing where they were. <see cref="FireExtinguisherPresenter"/> draws it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class FireExtinguisherSystem : NetworkBehaviour
    {
        public const string StationName = "FireStation";
        const float StandClear = 0.18f;   // two bottles on the deck keep this far apart, metres

        public FireExtinguisherConfig config;

        readonly SyncList<ExtinguisherState> bottles = new SyncList<ExtinguisherState>();
        readonly List<FireStationParts> stations = new List<FireStationParts>();
        [System.NonSerialized] bool stationsFound;
        readonly List<Pose> lastCarried = new List<Pose>();   // server: where each carrier was last seen
        static readonly RaycastHit[] hits = new RaycastHit[24];
        static readonly float[] dropAngles = { 0f, 40f, -40f, 85f, -85f, 180f };

        public int Count => bottles.Count;
        public ExtinguisherState this[int i] => bottles[i];
        public IReadOnlyList<FireStationParts> Stations
        {
            get
            {
                FindStations();
                return stations;
            }
        }

        void Awake()
        {
            // The Editor enters Play Mode without reloading the scene: forget the last run.
            stationsFound = false;
            stations.Clear();
            if (config == null)
            {
                Debug.LogError("[Fire] FireExtinguisherSystem has no config; GDD defaults are used.", this);
                config = ScriptableObject.CreateInstance<FireExtinguisherConfig>();
            }
        }

        // ------------------------------------------------------------ the stations in the scene

        // Bow to stern, so every peer gives the same station the same number. Not in Awake: the scene may still be
        // loading then and its other roots missing.
        void FindStations()
        {
            if (stationsFound)
                return;
            stationsFound = true;
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                Collect(root.transform, stations);
            stations.Sort((a, b) =>
            {
                int c = b.root.position.z.CompareTo(a.root.position.z);
                return c != 0 ? c : a.root.position.x.CompareTo(b.root.position.x);
            });
            if (stations.Count == 0)
                Debug.LogError("[Fire] no \"" + StationName + "\" with an extinguisher found in the scene.", this);
        }

        /// <summary>Adds every complete fire station under <paramref name="t"/> (also used by the setup check).</summary>
        public static void Collect(Transform t, List<FireStationParts> into)
        {
            if (t.name == StationName)
            {
                FireStationParts p = Read(t);
                if (p != null)
                {
                    into.Add(p);
                    return;   // the model inside has the same name
                }
            }
            foreach (Transform c in t)
                Collect(c, into);
        }

        static FireStationParts Read(Transform root)
        {
            var p = new FireStationParts { root = root, bottle = Find(root, "FireStation_Extinguisher") };
            if (p.bottle == null)
                return null;
            p.nozzle = Find(p.bottle, "FireStation_Extinguisher_Nozzle");
            p.lever = Find(p.bottle, "FireStation_Extinguisher_Lever");
            Transform hose = Find(p.bottle, "FireStation_Extinguisher_Hose");
            p.hose = hose != null ? hose.GetComponent<Renderer>() : null;
            Transform lens = Find(root, "FireStation_Refill_Lamp_Lens");
            p.lampLens = lens != null ? lens.GetComponent<Renderer>() : null;
            Transform col = Find(root, "COL_Extinguisher");
            p.bottleCollider = col != null ? col.GetComponent<Collider>() : null;
            var segs = new System.Collections.Generic.List<Renderer>();
            for (int i = 0; ; i++)
            {
                Transform seg = Find(root, "FireStation_Gauge_Seg" + i);
                Renderer r = seg != null ? seg.GetComponent<Renderer>() : null;
                if (r == null)
                    break;
                segs.Add(r);
            }
            p.gaugeSegments = segs.ToArray();
            return p.nozzle != null && p.bottleCollider != null ? p : null;
        }

        static Transform Find(Transform t, string name)
        {
            foreach (Transform c in t)
            {
                if (c.name == name)
                    return c;
                Transform r = Find(c, name);
                if (r != null)
                    return r;
            }
            return null;
        }

        // ------------------------------------------------------------ reading (every peer)

        float RateOf(in ExtinguisherState s) =>
            ExtinguisherCharge.Rate(s.place, s.spraying, config.drainSeconds, config.fillSeconds);

        float ChargeOf(in ExtinguisherState s) =>
            ExtinguisherCharge.At(s.charge, RateOf(s), NetworkTime.time - s.stamp);

        /// <summary>How full bottle <paramref name="i"/> is now, 0..1.</summary>
        public float Charge(int i) => i >= 0 && i < bottles.Count ? ChargeOf(bottles[i]) : 0f;

        /// <summary>The bottle <paramref name="netId"/> carries, or -1.</summary>
        public int CarriedBy(uint netId)
        {
            if (netId == 0)
                return -1;
            for (int i = 0; i < bottles.Count; i++)
                if (bottles[i].place == ExtinguisherPlace.Carried && bottles[i].carrier == netId)
                    return i;
            return -1;
        }

        /// <summary>The bottle hanging on station <paramref name="station"/>, or -1 (the bracket is free).</summary>
        public int OnStation(int station)
        {
            for (int i = 0; i < bottles.Count; i++)
                if (bottles[i].place == ExtinguisherPlace.Station && bottles[i].station == station)
                    return i;
            return -1;
        }

        /// <summary>The player object of a netId on this peer, or null.</summary>
        public static PlayerMotor PlayerOf(uint netId)
        {
            if (netId == 0)
                return null;
            NetworkIdentity id = null;
            if (NetworkServer.active)
                NetworkServer.spawned.TryGetValue(netId, out id);
            else
                NetworkClient.spawned.TryGetValue(netId, out id);
            return id != null ? id.GetComponent<PlayerMotor>() : null;
        }

        /// <summary>
        /// Where the foam of bottle <paramref name="i"/> goes: from the carrier's eyes along their look. False when it
        /// is not spraying. The fire itself (EKIP_YAPILACAKLAR #9) asks this on the server.
        /// </summary>
        public bool TryGetSpray(int i, out Ray ray)
        {
            ray = default;
            if (i < 0 || i >= bottles.Count || !bottles[i].spraying || Charge(i) <= 0f)
                return false;
            PlayerMotor m = PlayerOf(bottles[i].carrier);
            if (m == null || m.cameraPivot == null)
                return false;
            ray = new Ray(m.cameraPivot.position, LookOf(m) * Vector3.forward);
            return true;
        }

        /// <summary>A player's look on any peer (the pivot itself only turns for its owner; the pitch is synced).</summary>
        public static Quaternion LookOf(PlayerMotor m) =>
            m.isLocalPlayer && m.cameraPivot != null ? m.cameraPivot.rotation
            : m.transform.rotation * Quaternion.Euler(m.pitch, 0f, 0f);

        // ------------------------------------------------------------ server

        public override void OnStartServer()
        {
            FindStations();
            bottles.Clear();
            lastCarried.Clear();
            for (int i = 0; i < stations.Count; i++)
            {
                bottles.Add(new ExtinguisherState
                {
                    place = ExtinguisherPlace.Station,
                    station = (sbyte)i,
                    charge = 1f,
                    stamp = NetworkTime.time,
                });
                lastCarried.Add(default);
            }
            Debug.Log($"[Fire] {bottles.Count} extinguishers ready.");
        }

        [ServerCallback]
        void Update()
        {
            for (int i = 0; i < bottles.Count; i++)
            {
                ExtinguisherState s = bottles[i];
                if (s.place != ExtinguisherPlace.Carried)
                    continue;
                PlayerMotor m = PlayerOf(s.carrier);
                if (m == null)
                {
                    // The carrier left the game: the bottle stays where they stood.
                    ServerStand(i, lastCarried[i].position, lastCarried[i].rotation.eulerAngles.y);
                    Debug.Log($"[Fire] the carrier of bottle {i} is gone: it stands on the deck.");
                    continue;
                }
                lastCarried[i] = new Pose(m.transform.position, m.transform.rotation);
                if (s.spraying && ChargeOf(s) <= 0f)
                    ServerSpray(i, false);
            }
        }

        // Every change goes through here: the charge is brought up to now, then the rest is changed.
        [Server]
        void ServerSet(int i, ExtinguisherState next)
        {
            next.charge = ChargeOf(bottles[i]);
            next.stamp = NetworkTime.time;
            bottles[i] = next;
        }

        [Server]
        void ServerSpray(int i, bool on)
        {
            ExtinguisherState s = bottles[i];
            if (s.spraying == on)
                return;
            s.spraying = on;
            ServerSet(i, s);
        }

        [Server]
        void ServerStand(int i, Vector3 position, float yaw) =>
            ServerSet(i, new ExtinguisherState { place = ExtinguisherPlace.Floor, station = -1, position = position, yaw = yaw });

        // The player behind a command. Host calls can arrive with a null sender (Mirror #4058).
        static PlayerMotor Sender(NetworkConnectionToClient sender)
        {
            NetworkIdentity id = sender != null ? sender.identity : NetworkClient.localPlayer;
            return id != null ? id.GetComponent<PlayerMotor>() : null;
        }

        bool InRange(PlayerMotor m, Vector3 point)
        {
            float r = config.serverRangeMeters;
            return (m.transform.position + Vector3.up - point).sqrMagnitude <= r * r;
        }

        [Command(requiresAuthority = false)]
        void CmdTake(int i, NetworkConnectionToClient sender = null)
        {
            PlayerMotor m = Sender(sender);
            if (m == null || i < 0 || i >= bottles.Count || CarriedBy(m.netId) >= 0)
                return;
            ExtinguisherState s = bottles[i];
            if (s.place == ExtinguisherPlace.Carried)
                return;   // someone was faster
            if (s.place == ExtinguisherPlace.Station && (s.station < 0 || s.station >= stations.Count))
                return;
            Vector3 at = s.place == ExtinguisherPlace.Station ? stations[s.station].root.position + Vector3.up : s.position;
            if (!InRange(m, at))
                return;
            lastCarried[i] = new Pose(m.transform.position, m.transform.rotation);
            ServerSet(i, new ExtinguisherState { place = ExtinguisherPlace.Carried, station = -1, carrier = m.netId });
        }

        [Command(requiresAuthority = false)]
        void CmdPutBack(int station, NetworkConnectionToClient sender = null)
        {
            PlayerMotor m = Sender(sender);
            if (m == null || station < 0 || station >= stations.Count || OnStation(station) >= 0)
                return;
            int i = CarriedBy(m.netId);
            if (i < 0 || !InRange(m, stations[station].root.position + Vector3.up))
                return;
            ServerSet(i, new ExtinguisherState { place = ExtinguisherPlace.Station, station = (sbyte)station });
        }

        [Command(requiresAuthority = false)]
        void CmdSetDown(NetworkConnectionToClient sender = null)
        {
            PlayerMotor m = Sender(sender);
            int i = m != null ? CarriedBy(m.netId) : -1;
            if (i < 0)
                return;
            ServerStand(i, ServerFreeSpot(m), m.transform.eulerAngles.y + 180f);
        }

        [Command(requiresAuthority = false)]
        void CmdSpray(bool on, NetworkConnectionToClient sender = null)
        {
            PlayerMotor m = Sender(sender);
            int i = m != null ? CarriedBy(m.netId) : -1;
            if (i < 0 || (on && Charge(i) <= 0f))
                return;
            ServerSpray(i, on);
        }

        // A clear spot on the deck: in front, else to the sides, else at the player's own feet.
        Vector3 ServerFreeSpot(PlayerMotor m)
        {
            Vector3 feet = m.transform.position;
            foreach (float a in dropAngles)
            {
                Vector3 dir = Quaternion.AngleAxis(a, Vector3.up) * m.transform.forward;
                if (Blocked(feet + Vector3.up * 0.6f, dir, config.dropDistance + 0.1f)
                    || Blocked(feet + Vector3.up * 0.2f, dir, config.dropDistance + 0.1f))
                    continue;
                Vector3 over = feet + dir * config.dropDistance;
                if (!Deck(over, feet.y, out Vector3 spot) || Crowded(spot))
                    continue;
                return spot;
            }
            return Deck(feet, feet.y, out Vector3 own) ? own : feet;
        }

        static bool Blocked(Vector3 from, Vector3 dir, float distance)
        {
            int n = Physics.SphereCastNonAlloc(from, 0.09f, dir, hits, distance, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
                if (!(hits[k].collider is CharacterController))
                    return true;
            return false;
        }

        // The highest walkable surface under the spot that is about level with the feet.
        static bool Deck(Vector3 over, float feetY, out Vector3 spot)
        {
            spot = default;
            float best = float.MinValue;
            int n = Physics.RaycastNonAlloc(new Vector3(over.x, feetY + 0.6f, over.z), Vector3.down, hits, 1.2f, ~0,
                                            QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
            {
                RaycastHit h = hits[k];
                if (h.collider is CharacterController || h.normal.y < 0.7f || Mathf.Abs(h.point.y - feetY) > 0.3f || h.point.y <= best)
                    continue;
                best = h.point.y;
                spot = h.point;
            }
            return best > float.MinValue;
        }

        bool Crowded(Vector3 spot)
        {
            foreach (ExtinguisherState s in bottles)
                if (s.place == ExtinguisherPlace.Floor && (s.position - spot).sqrMagnitude < StandClear * StandClear)
                    return true;
            return false;
        }

        // ------------------------------------------------------------ requests of the local player

        public void RequestTake(int i) { if (NetworkClient.ready) CmdTake(i); }
        public void RequestPutBack(int station) { if (NetworkClient.ready) CmdPutBack(station); }
        public void RequestSetDown() { if (NetworkClient.ready) CmdSetDown(); }
        public void RequestSpray(bool on) { if (NetworkClient.ready) CmdSpray(on); }
    }
}
