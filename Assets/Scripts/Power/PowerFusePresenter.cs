using System.Collections.Generic;
using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Player;
using UnderPressure.Power.Logic;
using UnityEngine;

namespace UnderPressure.Power
{
    /// <summary>
    /// Everything the players see and hear of the fuse panel and the power cut (MAIN_GDD › Sigorta kutusu): the door
    /// swinging on a spring, levers snapping down and flung back up, the five lamps lighting one after another, the ship
    /// lights (<see cref="ShipPower"/>) and the sounds (<see cref="PowerAudio"/>), and a small camera kick for the player
    /// who pulled the lever. Listens to <see cref="PowerFuseStation"/>; never changes game state itself.
    /// </summary>
    /// <remarks>
    /// The local player's own clicks are predicted (the lever goes down and the door starts moving on the click), and the
    /// server's answer finishes the move. Every other peer plays the same moves from the server's event. If an event was
    /// missed, the presenter snaps to the synced state once nothing is animating.
    /// Parts are found by name (SYSTEM_MAP › Fuse panel hookup); the lamps swap between their own off material and the
    /// lit lamp materials from the config (assets with emission on, so builds keep the variant).
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PowerFuseStation))]
    public sealed class PowerFusePresenter : MonoBehaviour
    {
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public string panelName = "Station_Fuse_Box";
        public ShipPower shipPower;
        public PowerAudio powerAudio;

        PowerFuseStation station;
        public PowerFuseConfig Config => station != null ? station.config : null;

        Transform panel;
        Transform doorPivot;
        Quaternion doorRest;
        float doorAmount, doorVelocity;
        bool doorShown;              // where the door is heading
        float doorPredictUntil;
        bool doorPredicted;

        readonly Transform[] leverPivots = new Transform[FuseCode.Count];
        readonly Quaternion[] leverRest = new Quaternion[FuseCode.Count];
        readonly float[] leverAmount = new float[FuseCode.Count];
        readonly float[] leverVelocity = new float[FuseCode.Count];
        readonly float[] leverHoldUntil = new float[FuseCode.Count];   // forced down until (prediction / wrong hold)
        readonly float[] leverReleaseAt = new float[FuseCode.Count];   // latched lever springs up at this time
        readonly bool[] leverLatched = new bool[FuseCode.Count];
        readonly bool[] leverWasDown = new bool[FuseCode.Count];
        readonly float[] localPressAt = new float[FuseCode.Count];

        readonly Renderer[] lamps = new Renderer[5];
        readonly Material[] lampOff = new Material[5];
        readonly bool[] lampLit = new bool[5];
        readonly float[] lampLitAt = new float[5];
        readonly bool[] lampGlowDone = { true, true, true, true, true };
        MaterialPropertyBlock block;

        // Lamp schedule: the pattern shown at a time (so the new pattern after a wrong fuse waits for the crackle).
        struct LampPlan { public float at; public byte mask; public FuseLetter letter; public bool stagger; }
        readonly List<LampPlan> lampPlans = new List<LampPlan>();
        byte shownMask;
        FuseLetter shownLetter;

        // What the presenter is showing, to repair a missed event.
        bool shownPowered = true;
        int shownPuzzle = -1;
        float busyUntil;
        float diffSince = -1f;
        bool snapped;

        FuseControl hovered;
        readonly List<FuseControl> controls = new List<FuseControl>();

        public bool DoorShownOpen => doorShown;

        /// <summary>The fuses can be clicked once the door is far enough open.</summary>
        public bool FusesReachable => doorAmount > 0.55f && doorShown;

        public bool IsLatched(int index) => index >= 0 && index < FuseCode.Count && leverLatched[index];

        Vector3 PanelPosition => panel != null ? panel.position : transform.position;

        void Awake()
        {
            station = GetComponent<PowerFuseStation>();
            block = new MaterialPropertyBlock();
            station.PowerEvent += OnPowerEvent;
            station.DoorChanged += OnDoorChanged;
        }

        void OnDestroy()
        {
            if (station != null)
            {
                station.PowerEvent -= OnPowerEvent;
                station.DoorChanged -= OnDoorChanged;
            }
            ResetLamps();
        }

        // Mirror deactivates scene objects when a session stops; forget what was shown so the next session snaps to
        // its own state instead of showing the old outage.
        void OnDisable()
        {
            snapped = false;
            lampPlans.Clear();
            hovered = null;
            ResetLamps();
        }

        void ResetLamps()
        {
            for (int i = 0; i < 5; i++)
            {
                lampLit[i] = false;
                lampGlowDone[i] = true;
                if (lamps[i] != null && lampOff[i] != null)
                {
                    lamps[i].sharedMaterial = lampOff[i];
                    lamps[i].SetPropertyBlock(null);
                }
            }
        }

        void Start()
        {
            FindParts();
            if (powerAudio != null)
                powerAudio.Init(Config, shipPower);
            if (shipPower != null && shipPower.config == null)
                shipPower.config = Config;
        }

        void FindParts()
        {
            GameObject p = GameObject.Find(panelName);
            if (p == null)
            {
                Debug.LogError($"[Power] fuse panel '{panelName}' not found.", this);
                return;
            }
            panel = p.transform;
            var byName = new Dictionary<string, Transform>();
            foreach (Transform t in panel.GetComponentsInChildren<Transform>(true))
                byName[t.name] = t;

            if (byName.TryGetValue("Fuse_Door_Pivot", out doorPivot))
            {
                doorRest = doorPivot.localRotation;
                var meshes = new List<MeshFilter>(doorPivot.GetComponentsInChildren<MeshFilter>(true));
                AddControl(doorPivot, meshes, true, -1);
            }
            else
                Debug.LogError("[Power] Fuse_Door_Pivot not found.", this);

            for (int i = 0; i < FuseCode.Count; i++)
            {
                string code = FuseCode.FromIndex(i).ToString();
                if (!byName.TryGetValue($"Fuse_Switch_{code}_Pivot", out Transform pivot) ||
                    !byName.TryGetValue($"Fuse_Switch_{code}_Body", out Transform body))
                {
                    Debug.LogError($"[Power] fuse {code} parts not found.", this);
                    continue;
                }
                leverPivots[i] = pivot;
                leverRest[i] = pivot.localRotation;
                var meshes = new List<MeshFilter>();
                meshes.AddRange(body.GetComponents<MeshFilter>());
                if (byName.TryGetValue($"Fuse_Switch_{code}_Guard", out Transform guard))
                    meshes.AddRange(guard.GetComponents<MeshFilter>());
                meshes.AddRange(pivot.GetComponentsInChildren<MeshFilter>(true));
                AddControl(body, meshes, false, i);
            }

            for (int i = 0; i < 5; i++)
            {
                if (byName.TryGetValue($"Fuse_Lamp_{i + 1}", out Transform lamp))
                {
                    lamps[i] = lamp.GetComponent<Renderer>();
                    if (lamps[i] != null)
                        lampOff[i] = lamps[i].sharedMaterial;
                }
                if (lamps[i] == null)
                    Debug.LogError($"[Power] Fuse_Lamp_{i + 1} not found.", this);
            }
        }

        void AddControl(Transform host, List<MeshFilter> meshes, bool door, int index)
        {
            var c = host.GetComponent<FuseControl>();
            if (c == null)
                c = host.gameObject.AddComponent<FuseControl>();
            c.Init(this, door, index);
            AimTriggerBox.Fit(host, meshes, 0.012f);
            controls.Add(c);
        }

        // ------------------------------------------------------------ local input (from FuseControl)

        public void SetHover(FuseControl c, bool on)
        {
            if (on)
                hovered = c;
            else if (hovered == c)
                hovered = null;
        }

        public void LocalToggleDoor()
        {
            doorShown = !doorShown;
            doorPredicted = true;
            doorPredictUntil = Time.time + 0.8f;
            Play(doorShown ? PowerAudio.Cue.DoorOpen : PowerAudio.Cue.DoorClose);
            doorVelocity += doorShown ? 1.5f : -1.0f; // the hand's push: starts moving on the click frame
            station.RequestToggleDoor();
        }

        public void LocalFlip(int index)
        {
            if (index < 0 || index >= FuseCode.Count || leverLatched[index] || Time.time < leverHoldUntil[index])
                return;
            leverHoldUntil[index] = Time.time + 0.35f; // if the server says nothing, the spring brings it back
            localPressAt[index] = Time.time;
            leverVelocity[index] += 6f;
            Play(PowerAudio.Cue.LeverDown, LeverPosition(index));
            ViewKick.Add(Config != null ? Config.kickPitchVelocity * 0.35f : 8f, 0f);
            station.RequestFlip(index);
        }

        bool LocallyPressed(int index) => Time.time - localPressAt[index] < 0.6f;

        static uint LocalNetId => NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;

        Vector3 LeverPosition(int i) => leverPivots[i] != null ? leverPivots[i].position : PanelPosition;

        void Play(PowerAudio.Cue cue) => Play(cue, PanelPosition);

        void Play(PowerAudio.Cue cue, Vector3 at)
        {
            if (powerAudio != null)
                powerAudio.Play(cue, at);
        }

        // ------------------------------------------------------------ server events

        void OnDoorChanged(bool open)
        {
            if (!snapped)
                return; // the first snap takes the door as it is, silently
            if (doorPredicted && Time.time < doorPredictUntil && open == doorShown)
            {
                doorPredicted = false;
                return; // our own click, already moving and heard
            }
            doorPredicted = false;
            if (open == doorShown)
                return;
            doorShown = open;
            Play(open ? PowerAudio.Cue.DoorOpen : PowerAudio.Cue.DoorClose);
        }

        void OnPowerEvent(PowerEventKind kind, int id, int fuse, FuseLetter letter, byte mask, uint actor)
        {
            if (!snapped)
                SnapToStation();
            PowerFuseConfig cfg = Config;
            float now = Time.time;
            bool mine = actor != 0 && actor == LocalNetId;
            shownPuzzle = id;
            switch (kind)
            {
                case PowerEventKind.OutageBegan:
                {
                    shownPowered = false;
                    if (shipPower != null) shipPower.PlayCut();
                    Play(PowerAudio.Cue.PowerDown);
                    // Latched levers are flung back up a beat after the breaker trips.
                    for (int i = 0; i < FuseCode.Count; i++)
                        if (leverLatched[i])
                        {
                            leverLatched[i] = false;
                            leverReleaseAt[i] = now + 0.22f + 0.04f * (i % 3);
                        }
                    ClearLamps(now, false);
                    PlanLamps(now + (cfg != null ? cfg.lampFirstDelay : 0.55f), mask, letter, true);
                    busyUntil = now + 2.5f;
                    break;
                }
                case PowerEventKind.WrongFuse:
                {
                    shownPowered = false;
                    if (fuse >= 0 && fuse < FuseCode.Count)
                    {
                        if (!(mine && LocallyPressed(fuse)))
                        {
                            leverVelocity[fuse] += 6f;
                            Play(PowerAudio.Cue.LeverDown, LeverPosition(fuse));
                        }
                        leverHoldUntil[fuse] = now + (cfg != null ? cfg.wrongLeverHoldSeconds : 0.45f);
                    }
                    if (shipPower != null) shipPower.PlaySputter();
                    Play(PowerAudio.Cue.WrongArc, fuse >= 0 && fuse < FuseCode.Count ? LeverPosition(fuse) : PanelPosition);
                    if (mine)
                    {
                        float roll = cfg != null ? cfg.kickWrongRollVelocity : 14f;
                        ViewKick.Add(roll * 0.4f, Random.value < 0.5f ? -roll : roll);
                    }
                    // Lamps blink out with the sputter; the new pattern comes up after it.
                    ClearLamps(now, true);
                    float sputter = shipPower != null && cfg != null ? cfg.sputterSeconds : 0.55f;
                    PlanLamps(now + sputter + 0.25f, mask, letter, true);
                    busyUntil = now + sputter + 1.5f;
                    break;
                }
                case PowerEventKind.CorrectFuse:
                {
                    shownPowered = true;
                    if (fuse >= 0 && fuse < FuseCode.Count)
                    {
                        if (!(mine && LocallyPressed(fuse)))
                        {
                            leverVelocity[fuse] += 6f;
                            Play(PowerAudio.Cue.LeverDown, LeverPosition(fuse));
                        }
                        leverLatched[fuse] = true;
                        leverReleaseAt[fuse] = 0f;
                    }
                    if (shipPower != null) shipPower.PlayRestore();
                    Play(PowerAudio.Cue.PowerUp);
                    if (mine)
                        ViewKick.Add(cfg != null ? cfg.kickPitchVelocity : 22f, 0f);
                    ClearLamps(now + 0.12f, false);
                    busyUntil = now + 1.5f;
                    break;
                }
            }
        }

        void ClearLamps(float at, bool blink)
        {
            lampPlans.Clear();
            lampPlans.Add(new LampPlan { at = at, mask = 0, letter = shownLetter, stagger = false });
            if (blink && shownMask != 0)
            {
                // A last hopeful flash of the old pattern while the power sputters, then dark.
                lampPlans.Add(new LampPlan { at = at + 0.12f, mask = shownMask, letter = shownLetter, stagger = false });
                lampPlans.Add(new LampPlan { at = at + 0.2f, mask = 0, letter = shownLetter, stagger = false });
            }
        }

        void PlanLamps(float at, byte mask, FuseLetter letter, bool stagger) =>
            lampPlans.Add(new LampPlan { at = at, mask = mask, letter = letter, stagger = stagger });

        // ------------------------------------------------------------ state snap (start, late join, missed event)

        void SnapToStation()
        {
            snapped = true;
            shownPowered = station.Powered;
            shownPuzzle = station.PuzzleId;
            doorShown = station.DoorOpen;
            doorAmount = doorShown ? 1f : 0f;
            doorVelocity = 0f;
            for (int i = 0; i < FuseCode.Count; i++)
            {
                leverLatched[i] = (station.LatchedMask & (1 << i)) != 0;
                leverAmount[i] = leverLatched[i] ? 1f : 0f;
                leverVelocity[i] = 0f;
                leverWasDown[i] = leverLatched[i];
                leverReleaseAt[i] = 0f;
            }
            lampPlans.Clear();
            ShowLamps(station.Powered ? (byte)0 : station.LampMask, station.Letter, false, Time.time);
            if (shipPower != null)
                shipPower.SetImmediate(station.Powered);
        }

        bool StationDiffers()
        {
            if (station.Powered != shownPowered || station.PuzzleId != shownPuzzle)
                return true;
            for (int i = 0; i < FuseCode.Count; i++)
                if (leverLatched[i] != ((station.LatchedMask & (1 << i)) != 0))
                    return true;
            return false;
        }

        // ------------------------------------------------------------ per frame

        void Update()
        {
            if (panel == null || station == null)
                return;
            if (!snapped)
            {
                if (!station.isClient)
                    return;
                SnapToStation();
            }
            float now = Time.time;
            float dt = Time.deltaTime;

            // A missed event: once nothing animates and the difference outlives the Rpc/SyncVar ordering, take the
            // synced state (SyncVars may land a frame before or after the event that explains them).
            if (now > busyUntil && lampPlans.Count == 0 && StationDiffers())
            {
                if (diffSince < 0f)
                    diffSince = now;
                else if (now - diffSince > 0.75f)
                {
                    Debug.Log("[Power] presenter re-synced to the server state.");
                    SnapToStation();
                    diffSince = -1f;
                }
            }
            else
                diffSince = -1f;
            if (doorPredicted && now > doorPredictUntil)
            {
                doorPredicted = false;
                doorShown = station.DoorOpen; // the server did not take the click (out of range)
            }

            UpdateDoor(dt);
            UpdateLevers(now, dt);
            UpdateLamps(now);
        }

        void UpdateDoor(float dt)
        {
            if (doorPivot == null)
                return;
            PowerFuseConfig cfg = Config;
            float k = cfg != null ? cfg.doorStiffness : 70f;
            float c = cfg != null ? cfg.doorDamping : 11f;
            float target = doorShown ? 1f : 0f;
            if (hovered != null && hovered.isDoor && !doorShown)
                target = 0.025f; // the door rattles ajar under the hand
            Spring(ref doorAmount, ref doorVelocity, target, k, c, dt);
            // The closed door stops hard on its frame; open it may swing a little past and settle.
            if (doorAmount < 0f)
            {
                doorAmount = 0f;
                if (doorVelocity < -0.6f)
                    doorVelocity = -doorVelocity * 0.18f; // a small bounce off the frame
                else
                    doorVelocity = 0f;
            }
            doorAmount = Mathf.Min(doorAmount, 1.035f);
            Vector3 euler = cfg != null ? cfg.doorOpenEuler : new Vector3(0f, 0f, -135f);
            doorPivot.localRotation = doorRest * Quaternion.Euler(euler * doorAmount);
        }

        void UpdateLevers(float now, float dt)
        {
            PowerFuseConfig cfg = Config;
            float k = cfg != null ? cfg.leverStiffness : 900f;
            float c = cfg != null ? cfg.leverDamping : 26f;
            Vector3 euler = cfg != null ? cfg.leverDownEuler : new Vector3(-64f, 0f, 0f);
            for (int i = 0; i < FuseCode.Count; i++)
            {
                Transform pivot = leverPivots[i];
                if (pivot == null)
                    continue;
                bool releasing = leverReleaseAt[i] > 0f && now < leverReleaseAt[i];
                if (leverReleaseAt[i] > 0f && now >= leverReleaseAt[i])
                {
                    leverReleaseAt[i] = 0f;
                    leverVelocity[i] -= 5f; // the spring flings it up
                }
                bool down = leverLatched[i] || releasing || now < leverHoldUntil[i];
                float target = down ? 1f : 0f;
                if (!down && hovered != null && !hovered.isDoor && hovered.fuseIndex == i && FusesReachable)
                    target = 0.07f; // a finger resting on it
                // Down is a fast snap over centre; up is the spring flinging it back.
                Spring(ref leverAmount[i], ref leverVelocity[i], target, down ? k : k * 0.7f, down ? c : c * 0.75f, dt);
                if (leverAmount[i] > 1f)
                {
                    leverAmount[i] = 1f;
                    leverVelocity[i] = -Mathf.Abs(leverVelocity[i]) * 0.25f; // hits the stop and rebounds a hair
                }
                if (leverAmount[i] < 0f && leverVelocity[i] < 0f)
                {
                    leverAmount[i] = 0f;
                    leverVelocity[i] = -leverVelocity[i] * 0.3f;
                }
                // Sound of a lever coming back up, once it crosses the middle on its way up.
                bool isDown = leverAmount[i] > 0.5f;
                if (leverWasDown[i] && !isDown)
                    Play(PowerAudio.Cue.LeverUp, pivot.position);
                leverWasDown[i] = isDown;
                pivot.localRotation = leverRest[i] * Quaternion.Euler(euler * leverAmount[i]);
            }
        }

        void UpdateLamps(float now)
        {
            while (lampPlans.Count > 0 && now >= lampPlans[0].at)
            {
                LampPlan plan = lampPlans[0];
                lampPlans.RemoveAt(0);
                ShowLamps(plan.mask, plan.letter, plan.stagger, now);
            }
            // Filament warm-up and settle on each lit lamp: a bright pop that settles, with a faint early flicker.
            for (int i = 0; i < 5; i++)
            {
                if (lamps[i] == null)
                    continue;
                bool wantLit = lampLit[i] && now >= lampLitAt[i];
                Material lit = LitMaterial(shownLetter);
                Material desired = wantLit && lit != null ? lit : lampOff[i];
                if (lamps[i].sharedMaterial != desired)
                {
                    lamps[i].sharedMaterial = desired;
                    lampGlowDone[i] = !wantLit;
                    if (wantLit)
                        Play(PowerAudio.Cue.LampTick, lamps[i].transform.position);
                }
                float age = now - lampLitAt[i];
                if (wantLit && !lampGlowDone[i] && age > 0.8f)
                {
                    lampGlowDone[i] = true; // settled: drop the block, the material's own emission is the steady glow
                    lamps[i].SetPropertyBlock(null);
                }
                else if (wantLit && !lampGlowDone[i] && lit != null && lit.HasProperty(EmissionId))
                {
                    float glow = age < 0.05f ? 0.35f : age < 0.09f ? 1.7f : age < 0.12f ? 0.6f
                               : 1f + 0.5f * Mathf.Exp(-(age - 0.12f) * 9f);
                    lamps[i].GetPropertyBlock(block);
                    block.SetColor(EmissionId, lit.GetColor(EmissionId) * glow);
                    lamps[i].SetPropertyBlock(block);
                }
                else if (!wantLit && lamps[i].HasPropertyBlock())
                {
                    lamps[i].SetPropertyBlock(null);
                }
            }
        }

        void ShowLamps(byte mask, FuseLetter letter, bool stagger, float now)
        {
            shownMask = mask;
            shownLetter = letter;
            float stepDelay = Config != null ? Config.lampStagger : 0.09f;
            int order = 0;
            for (int i = 0; i < 5; i++)
            {
                bool on = (mask & (1 << i)) != 0;
                lampLit[i] = on;
                if (on)
                {
                    // Lit in a shuffled-looking order (not top to bottom), so the reveal does not hint a position rule.
                    lampLitAt[i] = now + (stagger ? stepDelay * ((order * 3 + i) % 5) : 0f);
                    order++;
                }
            }
        }

        Material LitMaterial(FuseLetter letter)
        {
            PowerFuseConfig cfg = Config;
            if (cfg == null || cfg.lampMaterials == null)
                return null;
            int i = (int)letter;
            return i >= 0 && i < cfg.lampMaterials.Length ? cfg.lampMaterials[i] : null;
        }

        /// <summary>Damped spring step (semi-implicit Euler in sub-steps; frame-rate independent enough for 30–240 fps).</summary>
        static void Spring(ref float x, ref float v, float target, float k, float c, float dt)
        {
            dt = Mathf.Min(dt, 0.1f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(dt / 0.005f));
            float h = dt / steps;
            for (int s = 0; s < steps; s++)
            {
                v += (k * (target - x) - c * v) * h;
                x += v * h;
            }
        }
    }
}
