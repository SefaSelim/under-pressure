using Mirror;
using UnderPressure.Events.Logic;
using UnityEngine;

namespace UnderPressure.Events
{
    /// <summary>
    /// Keeps mandatory events apart (MAIN_GDD › Zorunlu eventler): after one mandatory event starts (the power cut, the
    /// American sonar's code change, and every later event of that kind), no other one may start for at least
    /// <see cref="minGapSeconds"/>. A due event asks <see cref="CanBegin"/> every frame and waits until it may start.
    /// </summary>
    /// <remarks>
    /// Server only: events are decided on the server, so only the server consults it; clients never read it.
    /// Time is <see cref="NetworkTime.time"/>. With no director in the scene every event may start (nothing breaks).
    /// One scene object, found through <see cref="Instance"/> (the stations that start events do not hold a
    /// reference, so a missing director cannot stop them).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class MandatoryEventDirector : MonoBehaviour
    {
        [Tooltip("Seconds that must pass after one mandatory event starts before another may start.")]
        [Min(0f)] public float minGapSeconds = 60f;

        public static MandatoryEventDirector Instance { get; private set; }

        /// <summary>While true no mandatory event may start on its own (the start-of-game tutorial runs its own
        /// events; forced starts still work). Server only.</summary>
        public static bool Held { get; set; }

        MandatoryEventGate gate;
        string waitingLogged;

        void Awake()
        {
            // The newest one wins: when the game restarts (scene reload) the new scene's director can wake before the
            // old one is destroyed, and the old one's OnDestroy must not leave the slot empty.
            if (Instance != null && Instance != this)
                Debug.Log("[Events] a newer MandatoryEventDirector takes over.", this);
            Instance = this;
            gate = new MandatoryEventGate(minGapSeconds);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        static double Now => NetworkTime.time;

        /// <summary>True when a mandatory event may start now (always true without a director).</summary>
        public static bool CanBegin(string id)
        {
            if (Held)
                return false;
            MandatoryEventDirector d = Instance;
            if (d == null || d.gate == null)
                return true;
            bool ok = d.gate.CanBegin(Now);
            if (!ok && d.waitingLogged != id)
            {
                d.waitingLogged = id;
                Debug.Log($"[Events] '{id}' is due but waits {d.gate.SecondsUntilAllowed(Now):F1} s " +
                          $"('{d.gate.LastEventId}' started {Now - d.gate.LastBeginTime:F1} s ago).");
            }
            return ok;
        }

        /// <summary>Records that a mandatory event started now (forced starts record too).</summary>
        public static void MarkBegun(string id)
        {
            MandatoryEventDirector d = Instance;
            if (d == null || d.gate == null)
                return;
            d.gate.MarkBegun(id, Now);
            if (d.waitingLogged == id)
                d.waitingLogged = null;
            Debug.Log($"[Events] mandatory event '{id}' started at {Now:F1}.");
        }
    }
}
