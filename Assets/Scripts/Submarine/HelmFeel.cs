using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Interaction.Logic;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The weight of the helm (MAIN_GDD › Sürüş): the wheel and the levers trail the hand a little, the speed lever
    /// falls into its notches, and every control knocks on its stop. <see cref="HelmWheel"/> and
    /// <see cref="HelmLever"/> draw <see cref="Shown"/> instead of the raw value.
    /// </summary>
    /// <remarks>
    /// Every peer works this out from the values it already has (its own hand at once, the synced value of others), so
    /// everybody sees and hears the same and nothing more is sent. Presentation only: the drive never reads it.
    /// </remarks>
    [DefaultExecutionOrder(-50)]   // before the wheel and the levers draw in their LateUpdate
    [DisallowMultipleComponent]
    public sealed class HelmFeel : MonoBehaviour
    {
        public SubmarineDrive drive;
        public HelmFeelConfig config;

        HelmAudio sound;
        HelmWheel wheel;
        MechanicalSpring wheelSpring, speedSpring, noseSpring;
        EndStop wheelStop, speedStop, noseStop;
        float speedGoal, noseGoal;
        int notch, tooth;
        bool level, ready;

        void Start()
        {
            if (drive == null) drive = GetComponent<SubmarineDrive>();
            wheel = GetComponent<HelmWheel>();
            if (drive == null || config == null)
            {
                Debug.LogWarning("[HelmFeel] drive or config missing: the controls move without weight.", this);
                return;
            }
            sound = gameObject.AddComponent<HelmAudio>();
            sound.Init(config, drive);
        }

        /// <summary>Where the control is drawn now.</summary>
        public float Shown(HelmControlId id)
        {
            if (!ready)
                return drive != null ? drive.VisualValue(id) : 0f;
            return id == HelmControlId.Wheel ? wheelSpring.Value : id == HelmControlId.Speed ? speedSpring.Value : noseSpring.Value;
        }

        // The first frame takes the values as they are: a player who joins late hears no clicks for old moves.
        void Begin()
        {
            SubmarineDriveSettings s = drive.settings;
            float angle = drive.VisualValue(HelmControlId.Wheel);
            speedGoal = drive.VisualValue(HelmControlId.Speed);
            noseGoal = drive.VisualValue(HelmControlId.Nose);
            wheelSpring = Spring(config.wheelSpring, angle);
            speedSpring = Spring(config.speedLeverSpring, speedGoal);
            noseSpring = Spring(config.noseLeverSpring, noseGoal);
            wheelStop.Reset(angle, -s.wheelMax, s.wheelMax);
            speedStop.Reset(speedGoal, 0f, s.NotchCount - 1);
            noseStop.Reset(noseGoal, -1f, 1f);
            notch = Detent.Notch(speedGoal);
            tooth = Tooth(angle);
            level = Mathf.Abs(noseGoal) < 0.06f;
            ready = true;
        }

        static MechanicalSpring Spring(Vector3 v, float at) => new MechanicalSpring(v.x, v.y, v.z, at);

        int Tooth(float angle) => Mathf.FloorToInt(angle / Mathf.Max(1f, config.gearStep));

        void LateUpdate()
        {
            if (sound == null || drive.settings == null)
                return;
            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;
            if (!ready)
            {
                // A client has the server's values only once the drive is spawned there.
                if (NetworkClient.active && !drive.isClient)
                    return;
                Begin();
            }
            StepWheel(dt);
            StepSpeed(dt);
            StepNose(dt);
            sound.Step(dt);
        }

        void StepWheel(float dt)
        {
            SubmarineDriveSettings s = drive.settings;
            float goal = drive.VisualValue(HelmControlId.Wheel);
            Vector3 v = config.wheelSpring;
            wheelSpring.Tune(v.x, v.y, v.z);
            float shown = wheelSpring.Step(goal, dt);
            float speed = wheelSpring.Velocity;
            Vector3 at = wheel != null && wheel.Ready ? wheel.Center : transform.position;

            float hit = wheelStop.Step(goal, speed, -s.wheelMax, s.wheelMax, 8f, config.wheelHardSpeed);
            if (hit > 0f)
            {
                wheelSpring.Kick(-Mathf.Sign(goal) * config.wheelRebound * hit);
                sound.Stop(at, hit, 0.8f);
                if (HeldHere(HelmControlId.Wheel) && drive.impactFeel != null)
                    drive.impactFeel.AddTrauma(config.stopTrauma * hit);
            }

            float loud = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(1f, config.gearLoudSpeed));
            int now = Tooth(shown);
            if (now != tooth)
            {
                tooth = now;
                sound.Gear(at, loud);
            }
            sound.Turning(at, loud);
        }

        void StepSpeed(float dt)
        {
            float goal = drive.VisualValue(HelmControlId.Speed);
            Vector3 v = config.speedLeverSpring;
            speedSpring.Tune(v.x, v.y, v.z);
            speedSpring.Step(Detent.Shape(goal, config.notchStrength), dt);
            Vector3 at = drive.speedLever != null ? drive.speedLever.Knob : transform.position;
            int top = drive.settings.NotchCount - 1;
            int now = Detent.Notch(goal);
            if (now != notch)
            {
                speedSpring.Kick(Mathf.Sign(now - notch) * config.notchKick);
                sound.Notch(at, now == 0 || now == top, top > 0 ? now / (float)top : 0f);
                notch = now;
            }
            float hit = speedStop.Step(goal, (goal - speedGoal) / dt, 0f, top, 0.3f, 6f);
            if (hit > 0f)
                sound.Stop(at, hit * 0.5f, 1.35f);
            speedGoal = goal;
        }

        void StepNose(float dt)
        {
            float goal = drive.VisualValue(HelmControlId.Nose);
            Vector3 v = config.noseLeverSpring;
            noseSpring.Tune(v.x, v.y, v.z);
            noseSpring.Step(goal, dt);
            Vector3 at = drive.noseLever != null ? drive.noseLever.Knob : transform.position;
            float hit = noseStop.Step(goal, (goal - noseGoal) / dt, -1f, 1f, 0.08f, 5f);
            if (hit > 0f)
                sound.Stop(at, hit * 0.6f, 1.25f);
            // The middle can be felt: one soft click as the lever comes level.
            bool now = Mathf.Abs(goal) < (level ? 0.12f : 0.06f);
            if (now && !level)
                sound.Level(at);
            level = now;
            sound.Sliding(at, Mathf.Clamp01(Mathf.Abs(noseSpring.Velocity) / 2.5f));
            noseGoal = goal;
        }

        bool HeldHere(HelmControlId id)
        {
            NetworkIdentity me = NetworkClient.active ? NetworkClient.localPlayer : null;
            return me != null && drive.Owner(id) == me.netId;
        }
    }
}
