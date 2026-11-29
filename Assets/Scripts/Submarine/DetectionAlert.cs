using Mirror;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.Wire;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Detection height (MAIN_GDD: Sürüş › Tespit yüksekliği, user decision 2026-11-28): above
    /// <see cref="SubmarineDriveSettings.detectionDepth"/> the boat can be heard from the surface, and staying there is
    /// punished harder and harder to force the crew back down:
    /// stage 1 (at once, or as soon as the mandatory-event gap allows): a module breaks; stage 2 (+10 s still high): another module breaks; stage 3 (+10 s): a volley of
    /// 4–5 torpedoes is fired; stage 4 and on (every further 10 s): 7–8 torpedoes. Going below the height resets it.
    /// Modules broken, in order of what is not already broken: the helm wiring, the power (short circuit), the sonar
    /// (its code changes and it locks). Torpedoes do not exist in the game yet: <see cref="TorpedoVolley"/> is raised
    /// on the server for the torpedo system to spawn them. Server-authoritative; the stage is synced for the HUD.
    /// Not while the engine is held (tutorial) or while surfacing at the exit.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SubmarineDrive))]
    public sealed class DetectionAlert : NetworkBehaviour
    {
        /// <summary>0 = not detected; 1–2 = modules broken; 3+ = torpedoes fired.</summary>
        [SyncVar] public int stage;
        /// <summary>Size of the last torpedo volley (for the HUD).</summary>
        [SyncVar] public int lastVolley;

        /// <summary>Server: a torpedo volley is fired at the submarine (count). Hook for the torpedo system.</summary>
        public event System.Action<int> TorpedoVolley;

        SubmarineDrive drive;
        float highFor;
        float nextStepAt;
        System.Random rng;

        public SubmarineDrive Drive => drive != null ? drive : drive = GetComponent<SubmarineDrive>();

        public override void OnStartServer() => rng = new System.Random();

        [ServerCallback]
        void Update()
        {
            SubmarineDrive d = Drive;
            if (d == null || d.settings == null)
                return;
            SubmarineDriveSettings s = d.settings;
            bool high = d.SimDepth > s.detectionDepth && !d.surfacing && !d.engineHeld;
            if (!high)
            {
                highFor = 0f;
                if (stage != 0) stage = 0;
                return;
            }
            highFor += Time.deltaTime;
            if ((stage == 0 || highFor >= nextStepAt) && Step(s))
                nextStepAt = highFor + s.detectionEscalateEvery;
        }

        const string DetectionEventId = "detection";

        /// <summary>Advances one stage; returns false when the module break must wait for the mandatory-event gap.</summary>
        bool Step(SubmarineDriveSettings s)
        {
            int next = stage + 1;
            if (next <= 2)
            {
                // A broken module is a ship problem like any other (user, 2026-11-29: no new problem within a minute
                // of the last one, and none while one is running): it waits for the mandatory-event gap; the stage
                // does not advance until it may, so the punishment comes in turn instead of on top of other events.
                if (!Events.MandatoryEventDirector.CanBegin(DetectionEventId))
                    return false;
                string broke = BreakModule();
                Debug.Log($"[Detection] stage {next}: {broke}");
            }
            else
            {
                Vector2Int range = next == 3 ? s.detectionFirstVolley : s.detectionLaterVolley;
                int count = rng != null ? rng.Next(range.x, range.y + 1) : range.x;
                lastVolley = count;
                Debug.Log($"[Detection] stage {next}: {count} torpedoes fired");
                TorpedoVolley?.Invoke(count);
            }
            stage = next;
            return true;
        }

        /// <summary>Breaks the first module that is not already broken; returns what broke.</summary>
        static string BreakModule()
        {
            var wire = FindAnyObjectByType<WireCabinetStation>();
            if (wire != null && !wire.FaultActive)
            {
                wire.ServerForceFault();
                return "helm wiring fault";
            }
            var power = FindAnyObjectByType<PowerFuseStation>();
            if (power != null && power.Powered)
            {
                power.ServerShortCircuit();
                return "power cut (short circuit)";
            }
            var sonar = FindAnyObjectByType<RadioSonarStation>();
            if (sonar != null)
            {
                sonar.ServerForceRotate();
                return "sonar code changed (locked)";
            }
            return "nothing left to break";
        }
    }
}
