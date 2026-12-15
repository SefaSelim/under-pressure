using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Interaction.Logic;
using UnityEngine;

namespace UnderPressure.Lockers
{
    /// <summary>
    /// The berthing room's four personal lockers (MAIN_GDD › Dolaplar): any player opens or closes any door. There is
    /// nothing to take; it is the crew's own corner of the boat.
    /// </summary>
    /// <remarks>
    /// Server-authoritative: one byte SyncVar holds the open doors, so a late joiner finds them as they stand. A request
    /// names the state it wants (not "toggle"), so two players pressing together do not undo each other. Nobody holds a
    /// door, so nothing has to be released when a player leaves. <see cref="CrewLockersPresenter"/> moves the leaves.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CrewLockers : NetworkBehaviour
    {
        public const string ObjectName = "CrewLockers";
        public const string RootName = "ST_Y_Lockers";
        public const int Count = 4;

        public static string PivotName(int door) => "ST_Y_Locker" + (door + 1) + "_Door_Pivot";

        [Tooltip("Metres from the lockers (flat, to their middle) a player may stand to move a door (server check).")]
        public float serverReachMeters = 3.2f;

        // [NonSerialized]: Enter Play Mode Options skip the scene reload here (see HydrophoneStation).
        [SyncVar, System.NonSerialized] byte open;
        [System.NonSerialized] Transform root;

        public bool IsOpen(int door) => DoorMask.IsOpen(open, door);

        /// <summary>The lockers' model in this scene, or null. Looked up again when the room was reloaded.</summary>
        public Transform Root
        {
            get
            {
                if (root == null)
                    foreach (GameObject r in gameObject.scene.GetRootGameObjects())
                        if ((root = ModelPart.Find(r.transform, RootName)) != null)
                            break;
                return root;
            }
        }

        public void RequestSet(int door, bool opened) => CmdSet((byte)door, opened);

        [Command(requiresAuthority = false)]
        void CmdSet(byte door, bool opened, NetworkConnectionToClient sender = null)
        {
            // Host calls from its own objects can arrive with a null sender (Mirror #4058): the host's local player.
            if (sender == null)
                sender = NetworkServer.localConnection as NetworkConnectionToClient;
            if (sender == null || sender.identity == null || Root == null)
                return;
            Vector3 d = sender.identity.transform.position - Root.position;
            d.y = 0f;
            if (d.sqrMagnitude <= serverReachMeters * serverReachMeters)
                open = DoorMask.Set(open, door, opened, Count);
        }
    }
}
