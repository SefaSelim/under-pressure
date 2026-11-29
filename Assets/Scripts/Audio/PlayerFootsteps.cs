using UnderPressure.Player;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// Boots on the metal deck (MAIN_GDD › Ses ve ortam): a step every stride of distance walked, softer and slower
    /// when crouched, a little louder and brighter when running, alternating left/right pitch so the same recording
    /// never sounds like a loop. The local player hears their own steps flat (2D, <c>player_step_own</c>); the other
    /// player's steps come from their feet (3D, <c>player_step_remote</c>), measured from their synced movement, so no
    /// extra network message is needed.
    /// </summary>
    /// <remarks>Added by <see cref="PlayerAvatar"/> on every peer. Values: <see cref="CabinSoundConfig"/>.</remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerFootsteps : MonoBehaviour
    {
        public PlayerMotor motor;
        [Tooltip("True on the local player (2D own steps), false on the others (3D at the feet).")]
        public bool local;

        CabinSoundConfig cfg;
        AudioSource source;      // left foot
        AudioSource sourceRight; // right foot: own source so a step never re-pitches the last one's tail
        Vector3 lastPos;
        float distance;
        float lastStepAt = -9f;
        bool left;
        bool walking;

        /// <summary>Steps played on this peer (for checks).</summary>
        public int Steps { get; private set; }

        void Start()
        {
            cfg = CabinSoundConfig.Load();
            source = gameObject.AddComponent<AudioSource>();
            sourceRight = gameObject.AddComponent<AudioSource>();
            foreach (AudioSource s in new[] { source, sourceRight })
            {
                s.playOnAwake = false;
                s.dopplerLevel = 0f;
            }
            Configure();
            lastPos = transform.position;
        }

        /// <summary>Sets the source up for the local (2D) or remote (3D) player; call again when that changes.</summary>
        public void Configure()
        {
            if (source == null || cfg == null)
                return;
            foreach (AudioSource s in new[] { source, sourceRight })
            {
                s.spatialBlend = local ? 0f : 1f;
                s.rolloffMode = AudioRolloffMode.Linear;
                s.minDistance = cfg.remoteMinDistance;
                s.maxDistance = cfg.remoteMaxDistance;
                s.priority = local ? 90 : 110;
            }
        }

        void Update()
        {
            if (cfg == null || source == null)
                return;
            float dt = Time.deltaTime;
            Vector3 p = transform.position;
            Vector3 d = p - lastPos;
            lastPos = p;
            d.y = 0f;
            float speed;
            if (local && motor != null)
                speed = motor.PlanarSpeed;
            else
            {
                speed = dt > 0f ? d.magnitude / dt : 0f;
                if (speed > 12f) speed = 0f; // a teleport (spawn, restart) is not a step
            }

            bool crouch = motor != null && motor.crouching;
            float stride = crouch ? cfg.crouchStride : cfg.stride;
            if (speed < cfg.standSpeed || (motor != null && motor.stationLocked))
            {
                // Standing: the first step of the next walk comes almost at once.
                walking = false;
                distance = stride - cfg.firstStep;
                return;
            }
            walking = true;
            distance += speed * dt;
            if (distance < stride)
                return;
            distance -= stride;
            if (Time.time - lastStepAt < cfg.stepMinInterval)
                return;
            Step(crouch, !crouch && speed > (motor != null ? (motor.walkSpeed + motor.runSpeed) * 0.5f : 3f));
        }

        void Step(bool crouch, bool run)
        {
            AudioClip clip = PackClips.Loud(local ? cfg.stepOwn : cfg.stepRemote, cfg.stepLoudnessDb);
            if (clip == null)
                return;
            lastStepAt = Time.time;
            left = !left;
            float pitch = (left ? cfg.leftPitch : cfg.rightPitch) * (1f + Random.Range(-cfg.stepPitchJitter, cfg.stepPitchJitter));
            if (run) pitch *= cfg.runPitch;
            if (crouch) pitch *= cfg.crouchPitch;
            float vol = crouch ? cfg.crouchVolume : run ? cfg.runVolume : cfg.walkVolume;
            vol *= Random.Range(cfg.stepVolumeJitter.x, cfg.stepVolumeJitter.y);
            AudioSource s = left ? source : sourceRight;
            s.pitch = pitch;
            s.PlayOneShot(clip, Mathf.Clamp01(vol));
            Steps++;
        }

        public bool Walking => walking;
    }
}
