using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Tuning for the submarine drive and the helm controls (MAIN_GDD: Sürüş — the wheel steers left/right, the
    /// notched speed lever sets the speed, the nose lever tilts the bow up/down to change depth; the hull sways and
    /// banks into turns; the helm gauges follow the values). Asset: Assets/Settings/Gameplay/SubmarineDriveSettings.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Submarine Drive Settings", fileName = "SubmarineDriveSettings")]
    public sealed class SubmarineDriveSettings : ScriptableObject
    {
        [Header("Speed (notched lever)")]
        [Tooltip("Speed of each lever notch, m/s: Stop, Slow, Half, Full.")]
        public float[] speedNotches = { 0f, 1.5f, 3f, 5f };

        [Tooltip("Notch the submarine starts in (index into speedNotches).")]
        public int startNotch = 2;

        [Tooltip("How fast the speed changes toward the notch, m/s per second.")]
        public float speedChangeRate = 0.6f;

        [Tooltip("Speed at which turning, swaying and banking are at their nominal strength, m/s.")]
        public float referenceSpeed = 3f;

        [Header("Turning")]
        [Tooltip("Heading change at full wheel lock and reference speed, degrees per second (scales with speed).")]
        public float maxTurnRate = 10f;

        [Header("Autopilot during events (turns the wheel; a player taking the wheel switches it off)")]
        [Tooltip("While a mandatory event runs, the helm steers along the nearest passage by itself.")]
        public bool autopilotDuringEvents = true;
        [Tooltip("Wheel angle per degree of heading error toward the aim point.")]
        public float autopilotGain = 2.5f;
        [Tooltip("Largest wheel angle the autopilot uses, degrees (full lock is wheelMax).")]
        public float autopilotMaxWheel = 70f;
        [Tooltip("How fast the autopilot turns the wheel, degrees per second (slow: no sudden swing).")]
        public float autopilotWheelRate = 30f;
        [Tooltip("It aims at the point this far ahead on the nearest passage's centre line, metres.")]
        public float autopilotLookAhead = 22f;

        [Header("Nose and depth")]
        [Tooltip("Nose angle at full nose lever, degrees.")]
        public float maxNoseAngle = 10f;

        [Tooltip("How fast the nose tilts toward the lever's angle, degrees per second.")]
        public float noseChangeRate = 4f;

        [Tooltip("Lowest the submarine can go, metres from the start height (negative = deeper); keeps the hull a little above the corridor floor.")]
        public float minDepth = -8f;

        [Tooltip("Highest the submarine can go, metres from the start height (keeps it well inside the canyon, below the overhangs).")]
        public float maxDepth = 5f;

        [Header("Hull collision")]
        [Tooltip("Extra thickness added around the measured hull shape, metres (more than the solver tolerance, 0.05).")]
        public float hullMargin = 0.15f;

        [Tooltip("Slower hits than this (m/s into the rock) make no sound or shake.")]
        public float impactMinSpeed = 0.35f;

        [Tooltip("Shortest time between two impact sounds, seconds.")]
        public float impactCooldown = 0.8f;

        [Tooltip("The hull must be clear of rock this long before touching again counts as a new hit, seconds.")]
        public float impactRearm = 1.5f;

        [Tooltip("A hit at least this fast into the rock (m/s, the part of the speed toward it) knocks the hull off; slower touches just slide.")]
        public float recoilMinSpeed = 1f;

        [Tooltip("Knock-back speed: this much plus recoilPerSpeed × (the speed into the rock + 0.35 × the hull's speed), m/s, straight off the rock (sideways for a side hit). Grazing touches below recoilMinSpeed slide and scrape instead.")]
        public float recoilBase = 0.8f;
        public float recoilPerSpeed = 0.6f;

        [Tooltip("A side hit turns the bow away from the rock at up to this rate (at full speed), degrees per second, fading with the knock-back.")]
        public float recoilYaw = 14f;

        [Tooltip("How fast the knock-back dies away, 1/s (distance ≈ knock-back speed / this).")]
        public float recoilDamping = 1.6f;

        [Tooltip("When a turn is blocked because the hull is wedged against rock, it eases backwards at this speed, m/s.")]
        public float wedgeBackSpeed = 0.8f;

        [Header("Sway and banking (visual)")]
        [Tooltip("Roll into a turn at full lock and reference speed, degrees (also the most it ever banks).")]
        public float maxBank = 6f;

        [Tooltip("How fast the bank follows the turn, 1/s.")]
        public float bankResponse = 1.5f;

        [Tooltip("Gentle side-to-side roll while moving, degrees.")]
        public float swayRoll = 0.8f;

        [Tooltip("Gentle nose bob while moving, degrees.")]
        public float swayPitch = 0.3f;

        [Tooltip("Sway left when stopped, as a fraction of the moving sway.")]
        public float swayAtRest = 0.25f;

        [Tooltip("How much of the hull's roll/pitch the player's head keeps level (0 = the view rolls with the cabin, 1 = the view stays level and the cabin appears to lean).")]
        [Range(0f, 1f)] public float cameraLean = 0.6f;

        [Tooltip("The same for the nose's pitch. 0 = the view tilts with the bow, so the player sees where the submarine climbs or dives.")]
        [Range(0f, 1f)] public float cameraPitchLean = 0f;

        [Header("Wheel")]
        [Tooltip("Wheel lock each way, degrees of wheel rotation.")]
        public float wheelMax = 135f;

        [Tooltip("How often a held control sends its value, seconds.")]
        public float steerSendInterval = 0.05f;

        [Header("Grabbing")]
        [Tooltip("How far a control can be grabbed from, metres (camera to the grabbed point).")]
        public float interactDistance = 2.2f;

        [Tooltip("The wheel can be grabbed up to this many rim radii from its centre (rim, spokes and hub).")]
        public float grabReach = 1.25f;

        [Tooltip("Points closer to the wheel centre than this (metres) give no direction: grabbing there and dragging the pointer through it does nothing.")]
        public float minGrabRadius = 0.03f;

        [Tooltip("A lever is grabbed when the crosshair passes this close to its arm or knob, metres.")]
        public float leverGrabRadius = 0.06f;

        [Tooltip("Lever swing per metre the crosshair moves up/down at the knob, as a multiple of the arm's own swing.")]
        public float leverDragGain = 1f;

        [Tooltip("Farther than this from a control (metres) the grab is let go (the player walked away).")]
        public float releaseDistance = 3f;

        [Header("Detection height (MAIN_GDD: Sürüş)")]
        [Tooltip("Above this depth (metres from the start height) the crew is warned that it is high enough to be detected.")]
        public float detectionDepth = 3.5f;
        [TextArea] public string detectionWarning = "TESPİT YÜKSEKLİĞİ! Yüzeydeki gemiler bizi duyabilir — DALIN (DIFF ileri)";
        [Tooltip("While the boat stays above the detection height, the next punishment comes after this many seconds.")]
        public float detectionEscalateEvery = 10f;
        [Tooltip("Torpedoes in the first volley (stage 3), min and max.")]
        public Vector2Int detectionFirstVolley = new Vector2Int(4, 5);
        [Tooltip("Torpedoes in every later volley (stage 4 on), min and max.")]
        public Vector2Int detectionLaterVolley = new Vector2Int(7, 8);
        [TextArea] public string detectionModuleWarning = "TESPİT EDİLDİK! Bir modül arızalandı — HEMEN DALIN (DIFF ileri)";
        [TextArea] public string detectionTorpedoWarning = "TORPİDO ATEŞLENDİ! — HEMEN DALIN";   // no volley count: shown once, not again every 10 s (user, 2026-11-29)

        [Header("Surfacing at the exit (MAIN_GDD: Kanyon ağı › Çıkış)")]
        [Tooltip("The submarine starts to surface by itself this far past the canyon's end (into the open ocean), metres.")]
        public float surfaceTriggerPastRim = 12f;
        [Tooltip("Rise speed while surfacing, m/s (reached after surfaceRampTime).")]
        public float surfaceRiseSpeed = 3.5f;
        [Tooltip("Seconds to reach the full rise speed.")]
        public float surfaceRampTime = 2f;
        [Tooltip("Forward speed while surfacing, m/s.")]
        public float surfaceForwardSpeed = 1.5f;
        [Tooltip("Height of the sea surface above the start height, metres; reaching it ends the game (the cutscene starts).")]
        public float surfaceHeight = 34f;

        [Header("Helm hints (shown under the crosshair while a helm control is aimed at or held)")]
        [TextArea] public string wheelHint = "DÜMEN · tut ve çevir: sağa / sola döner";
        [TextArea] public string speedLeverHint = "HIZ (SKOR) · ileri it: hızlan · geri çek: yavaşla (DUR, YAVAŞ, YARIM, TAM)";
        [TextArea] public string noseLeverHint = "DERİNLİK (DIFF) · ileri it: burun aşağı, dalar · geri çek: burun yukarı, yükselir";
        [Tooltip("Readout names of the speed notches, slowest first.")]
        public string[] notchNames = { "DUR", "YAVAŞ", "YARIM", "TAM" };

        [Header("Client smoothing")]
        [Tooltip("How fast a client pulls its predicted pose to the server's, 1/s.")]
        public float correctionRate = 3f;

        public int NotchCount => speedNotches != null ? speedNotches.Length : 0;

        public float NotchSpeed(int notch) =>
            NotchCount == 0 ? 0f : speedNotches[Mathf.Clamp(notch, 0, NotchCount - 1)];

        public float MaxSpeed
        {
            get
            {
                float m = 0f;
                if (speedNotches != null)
                    foreach (float s in speedNotches) m = Mathf.Max(m, s);
                return m;
            }
        }
    }
}
