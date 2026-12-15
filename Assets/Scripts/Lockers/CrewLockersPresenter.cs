using Mirror;
using UnderPressure.Audio;
using UnderPressure.Interaction;
using UnderPressure.Interaction.Logic;
using UnderPressure.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Lockers
{
    /// <summary>
    /// What the players see, hear and press at the crew lockers (MAIN_GDD › Dolaplar), on every peer: E or a click opens
    /// and closes the door under the crosshair. A light steel door: it gives a little under the hand, swings past its
    /// stop and settles, and knocks on its frame when it shuts. The parts are found by name (ST_Y_Locker1..4_Door_Pivot).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CrewLockers))]
    public sealed class CrewLockersPresenter : MonoBehaviour
    {
        [Tooltip("Metres the crosshair reaches.")]
        public float reachMeters = 2.2f;
        [Tooltip("Degrees an open door stands at (at 100 the upper aft one touches the cap on the bunk post).")]
        public float openDegrees = 92f;
        [Tooltip("Degrees a closed door gives under the hand.")]
        public float ajarDegrees = 2f;
        [Tooltip("Swing of the door: frequency (Hz) and damping (1 = no overshoot).")]
        public float swingFrequency = 1.5f, swingDamping = 0.72f;

        sealed class Door
        {
            public Transform pivot;
            public Quaternion rest;
            public float sign;          // which way round is out into the room
            public MechanicalSpring swing;
            public EndStop frame;       // knocks once when the leaf arrives at its frame
            public bool shown;
            public AudioSource audio;
            public GameObject opening;  // the crosshair box that stays in the doorway
        }

        // Runtime state only. [NonSerialized]: Enter Play Mode Options skip the scene reload here.
        [System.NonSerialized] CrewLockers lockers;
        [System.NonSerialized] Door[] doors;
        [System.NonSerialized] LockerDoorTarget hovered;
        [System.NonSerialized] int hoveredDoor;
        [System.NonSerialized] float nextBuildTry;
        [System.NonSerialized] int buildTries;
        [System.NonSerialized] AudioClip knock;

        void Start() => lockers = GetComponent<CrewLockers>();

        public string Label(int door) => lockers.IsOpen(door) ? "[E]  DOLABI KAPAT" : "[E]  DOLABI AÇ";

        // The leaf and its doorway are two boxes of one door, and the crosshair leaves the old one after it enters the new.
        public void SetHovered(LockerDoorTarget target, int door, bool on)
        {
            if (on)
            {
                hovered = target;
                hoveredDoor = door;
            }
            else if (hovered == target)
                hovered = null;
        }

        public void Toggle(int door) => lockers.RequestSet(door, !lockers.IsOpen(door));

        void Update()
        {
            if (doors == null || System.Array.Exists(doors, d => d.pivot == null))   // not built, or the room was reloaded
            {
                if (Time.unscaledTime < nextBuildTry)
                    return;
                nextBuildTry = Time.unscaledTime + 1f;
                if (!Build())
                    return;
            }

            NetworkIdentity me = NetworkClient.localPlayer;
            PlayerMotor local = me != null ? me.GetComponent<PlayerMotor>() : null;
            Keyboard kb = Keyboard.current;
            if (hovered != null && local != null && !local.InputIsBlocked && kb != null && kb.eKey.wasPressedThisFrame)
                Toggle(hoveredDoor);

            for (int i = 0; i < doors.Length; i++)
                Step(i, doors[i]);
        }

        void Step(int i, Door d)
        {
            bool open = lockers.IsOpen(i);
            if (open != d.shown)
            {
                d.shown = open;
                Creak(d, open);
            }
            float goal = open ? openDegrees : hovered != null && hoveredDoor == i ? ajarDegrees : 0f;
            float angle = d.swing.Step(goal, Time.deltaTime);
            float hit = d.frame.Step(angle, d.swing.Velocity, 0f, 360f, 8f, 250f);
            if (hit > 0f)
                d.audio.PlayOneShot(knock, 0.25f + 0.45f * hit);
            d.pivot.localRotation = Rotation(d, Mathf.Max(0f, angle));
        }

        static Quaternion Rotation(Door d, float degrees) => d.rest * Quaternion.AngleAxis(d.sign * degrees, Vector3.forward);

        // ------------------------------------------------------------ parts

        bool Build()
        {
            if (doors != null)
                foreach (Door d in doors)
                {
                    if (d.pivot != null) d.pivot.localRotation = d.rest;
                    if (d.opening != null) Destroy(d.opening);
                    if (d.audio != null) Destroy(d.audio.gameObject);
                }
            doors = null;
            hovered = null;

            Transform root = lockers.Root;
            var found = new Door[CrewLockers.Count];
            for (int i = 0; i < found.Length; i++)
            {
                Transform pivot = ModelPart.Find(root, CrewLockers.PivotName(i));
                if (pivot == null)
                {
                    if (++buildTries == 5)
                        Debug.LogError("[CrewLockers] no \"" + CrewLockers.PivotName(i) + "\" under " + CrewLockers.RootName + ".", this);
                    return false;
                }
                found[i] = MakeDoor(root, pivot, i);
            }
            if (knock == null) knock = MakeKnock();
            doors = found;
            return true;
        }

        Door MakeDoor(Transform root, Transform pivot, int i)
        {
            BoxCollider leaf = AimTriggerBox.Fit(pivot, pivot.GetComponentsInChildren<MeshFilter>(), 0.02f);
            Target(pivot.gameObject, i);

            // Same box, left in the doorway: the door also closes while the player looks at what is inside.
            var opening = new GameObject(pivot.name + "_Opening");
            opening.transform.SetParent(pivot.parent, false);
            opening.transform.SetLocalPositionAndRotation(pivot.localPosition, pivot.localRotation);
            opening.transform.localScale = pivot.localScale;
            var box = opening.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = leaf.center;
            box.size = leaf.size;
            Target(opening, i);

            Vector3 middle = pivot.TransformPoint(leaf.center);
            Vector3 toMiddle = middle - pivot.position, axis = pivot.forward;   // the model keeps Blender's axes: local Z is up
            Vector3 outward = -root.up;   // stations are modelled facing Blender -Y
            float start = lockers.IsOpen(i) ? openDegrees : 0f;

            var sound = new GameObject("LockerDoorAudio").AddComponent<AudioSource>();
            sound.transform.SetParent(transform, false);
            sound.transform.position = middle;
            sound.playOnAwake = false;
            sound.spatialBlend = 1f;
            sound.minDistance = 1f;
            sound.maxDistance = 12f;
            sound.dopplerLevel = 0f;

            var d = new Door
            {
                pivot = pivot,
                rest = pivot.localRotation,
                sign = Vector3.Dot(Vector3.Cross(axis, toMiddle), outward) >= 0f ? 1f : -1f,
                swing = new MechanicalSpring(swingFrequency, swingDamping, 0f, start),
                shown = lockers.IsOpen(i),
                audio = sound,
                opening = opening
            };
            d.frame.Reset(start, 0f, 360f);
            return d;
        }

        void Target(GameObject host, int door)
        {
            var t = host.GetComponent<LockerDoorTarget>();
            if (t == null) t = host.AddComponent<LockerDoorTarget>();
            t.Init(this, door);
        }

        // ------------------------------------------------------------ sound

        void Creak(Door d, bool open)
        {
            CabinSoundConfig rec = CabinSoundConfig.Load();
            if (open) d.audio.PlayOneShot(knock, 0.3f);   // the latch lets go
            AudioClip clip = rec == null ? null : open ? rec.doorOpenCreak : rec.doorCloseCreak;
            if (clip == null)
                return;
            Vector2 pitch = open ? rec.doorOpenPitch : rec.doorClosePitch;
            d.audio.pitch = Random.Range(pitch.x, pitch.y);
            d.audio.PlayOneShot(PackClips.Loud(clip, rec.doorLoudnessDb), open ? rec.doorOpenVolume : rec.doorCloseVolume);
        }

        /// <summary>Thin sheet steel on its frame with the latch falling in right after (no recording of one in the packs).</summary>
        static AudioClip MakeKnock()
        {
            const int rate = 44100;
            var data = new float[rate / 4];
            var rng = new System.Random(5);
            for (int n = 0; n < data.Length; n++)
            {
                float t = n / (float)rate, latch = t - 0.04f;
                float noise = (float)rng.NextDouble() * 2f - 1f;
                float v = (Tone(120f, t) + 0.35f * Tone(410f, t) + 0.15f * Tone(930f, t)) * Mathf.Exp(-t * 28f)
                          + noise * 0.4f * Mathf.Exp(-t * 90f);
                if (latch > 0f) v += (noise * 0.5f + Tone(2700f, latch) * 0.4f) * Mathf.Exp(-latch * 420f);
                data[n] = Mathf.Clamp(v * 0.7f, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create("LockerKnock", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float Tone(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);
    }
}
