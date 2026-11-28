using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Settings
{
    /// <summary>
    /// Shared part of the cabin's steel handwheels (the aft hatch's wheel and the three small volume wheels; MAIN_GDD:
    /// Ayarlar): finds the wheel model (a pivot with a rim child), measures its centre and turning axis from the rim
    /// mesh, fits an aim box, turns the model, and plays the turning sounds. The aim box and this component sit on the
    /// same object, as <see cref="UnderPressure.Radio.StationInteractor"/> expects. Local only.
    /// </summary>
    public abstract class CabinHandwheel : MonoBehaviour, IAimTarget
    {
        [Tooltip("The wheel model to turn: a scene object name, or empty for this object itself.")]
        public string wheelName = "";
        [Tooltip("Farthest the crosshair reaches it from, metres.")]
        public float reach = 2.4f;

        [Header("Sound")]
        public AudioClip turnLoop;
        public AudioClip tickClip;
        public AudioClip stopClip;
        [Range(0f, 1f)] public float volume = 0.7f;

        protected Transform wheel;
        protected Vector3 center;
        /// <summary>Turning axis pointing into the wall (positive angles turn clockwise as the player sees it).</summary>
        protected Vector3 axis;
        protected bool hovered;
        Quaternion rest;
        Vector3 restPos;
        AudioSource loopSource, oneShots;

        public bool Ready { get; private set; }

        protected virtual void Start()
        {
            wheel = string.IsNullOrEmpty(wheelName) ? transform : FindByName(wheelName);
            if (wheel == null)
            {
                Debug.LogWarning("[Handwheel] wheel not found: " + wheelName);
                return;
            }
            rest = wheel.rotation;
            restPos = wheel.position;
            Measure();
            AimTriggerBox.Fit(transform, wheel.GetComponentsInChildren<MeshFilter>(), 0.04f);

            loopSource = MakeSource("Turn");
            loopSource.clip = turnLoop;
            loopSource.loop = true;
            oneShots = MakeSource("OneShots");
            Ready = true;
        }

        static Transform FindByName(string n)
        {
            foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (t.name == n)
                    return t;
            return null;
        }

        void Measure()
        {
            MeshFilter rim = null;
            foreach (MeshFilter mf in wheel.GetComponentsInChildren<MeshFilter>())
                if (mf.name.EndsWith("Rim")) { rim = mf; break; }
            if (rim == null || rim.sharedMesh == null)
            {
                center = wheel.position;
                axis = -wheel.forward;
            }
            else
            {
                Bounds b = rim.sharedMesh.bounds;
                Vector3 s = b.size;
                Vector3 local = s.x <= s.y && s.x <= s.z ? Vector3.right : s.y <= s.z ? Vector3.up : Vector3.forward;
                center = rim.transform.TransformPoint(b.center);
                axis = rim.transform.TransformDirection(local).normalized;
            }
            // Into the wall: away from the middle of the cabin.
            Vector3 mid = new Vector3(0f, center.y, 0f);
            if (Vector3.Dot(axis, center - mid) < 0f)
                axis = -axis;
        }

        AudioSource MakeSource(string n)
        {
            var go = new GameObject("Handwheel_" + n);
            go.transform.SetParent(transform, false);
            go.transform.position = center;
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 1f;
            s.minDistance = 1f;
            s.maxDistance = 9f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.dopplerLevel = 0f;
            AudioLevels.Route(s, AudioChannel.Sfx);
            return s;
        }

        /// <summary>Shows the wheel turned <paramref name="degrees"/> clockwise from where it started.</summary>
        protected void SetAngle(float degrees)
        {
            if (wheel == null) return;
            // Turn about the measured centre (the pivot may not sit exactly on it).
            Quaternion turn = Quaternion.AngleAxis(degrees, axis);
            wheel.SetPositionAndRotation(center + turn * (restPos - center), turn * rest);
        }

        /// <summary>Turning sound: <paramref name="speed"/> 0 = silent, 1 = a normal turn.</summary>
        protected void TurnSound(float speed)
        {
            if (loopSource == null || turnLoop == null) return;
            float want = Mathf.Clamp01(speed);
            if (want > 0.02f)
            {
                if (!loopSource.isPlaying) loopSource.Play();
                loopSource.volume = Mathf.MoveTowards(loopSource.volume, volume * want, Time.deltaTime * 6f);
                loopSource.pitch = 0.85f + 0.3f * want;
            }
            else if (loopSource.isPlaying)
            {
                loopSource.volume = Mathf.MoveTowards(loopSource.volume, 0f, Time.deltaTime * 8f);
                if (loopSource.volume <= 0.001f) loopSource.Stop();
            }
        }

        protected void PlayOnce(AudioClip c, float vol = 1f, float pitch = 1f)
        {
            if (oneShots == null || c == null) return;
            oneShots.pitch = pitch;
            oneShots.PlayOneShot(c, volume * vol);
        }

        // ------------------------------------------------------------------ IAimTarget

        public virtual bool CanAim => Ready;
        public float Reach => reach;
        public abstract string Label { get; }
        public string Hint => null;
        public void SetHovered(bool on) => hovered = on;
        public virtual void Click() { }

        /// <summary>Gameplay input is off (unfocused window, overlay open, cursor free).</summary>
        protected static bool InputBlocked =>
            !Application.isFocused || UnderPressure.Multiplayer.InviteOverlay.IsOpen || Cursor.lockState != CursorLockMode.Locked;
    }
}
