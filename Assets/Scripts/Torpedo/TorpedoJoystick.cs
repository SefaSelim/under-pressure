using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// The TORPEDA joystick on the helm console (MAIN_GDD › Karşı torpido), drawn on every peer: the stick tilts with the
    /// holder's hand (the local holder sees their own tilt at once, the others the synced tilt), springs back to the
    /// centre when let go and jolts on a launch. Firing is the red button beside it (<see cref="TorpedoFireButton"/>).
    /// </summary>
    /// <remarks>
    /// Parts (Helm_Joystick.fbx, SYSTEM_MAP › Torpedo joystick): <c>Torpedo_Joystick_Stick</c> is the gimbal (local +Y the
    /// panel normal, +Z up the slope away from the player, the player stands towards −Z). Builds its own trigger box around the grip at start (no saved collider), on a child that
    /// carries the <see cref="TorpedoJoystickControl"/> aim target.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TorpedoJoystick : MonoBehaviour
    {
        public TorpedoStation station;
        public string stickName = "Torpedo_Joystick_Stick";
        public string gripName = "Torpedo_Joystick_Grip";
        public string buttonName = "Torpedo_Joystick_Button";

        Transform stick, button;
        Quaternion stickRest;
        Vector2 shown;          // tilt drawn now
        Vector2 kick;           // launch jolt, decays
        TorpedoJoystickControl control;

        TorpedoConfig Cfg => station != null ? station.config : null;

        void Start()
        {
            if (station == null)
                station = FindAnyObjectByType<TorpedoStation>();
            stick = Find(stickName);
            button = Find(buttonName);
            Transform grip = Find(gripName);
            if (stick == null)
            {
                Debug.LogError($"[Torpedo] joystick part '{stickName}' not found under {name}.", this);
                enabled = false;
                return;
            }
            stickRest = stick.localRotation;

            var box = new GameObject("Torpedo_Joystick_AimBox");
            box.transform.SetParent(stick, false);
            var meshes = new System.Collections.Generic.List<MeshFilter>();
            foreach (Transform t in new[] { grip, button, stick })
                if (t != null && t.TryGetComponent(out MeshFilter mf))
                    meshes.Add(mf);
            AimTriggerBox.Fit(box.transform, meshes, 0.03f);
            control = box.AddComponent<TorpedoJoystickControl>();
            control.Init(this, station);

            if (station != null)
                station.Fx += OnFx;
        }

        void OnDestroy()
        {
            if (station != null)
                station.Fx -= OnFx;
        }

        /// <summary>The stick's upright direction at rest, in world space (the joystick's base plane normal).</summary>
        public Vector3 BaseUp => stick != null
            ? (stick.parent != null ? stick.parent.rotation : Quaternion.identity) * stickRest * Vector3.up
            : Vector3.up;

        Transform Find(string n)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
                if (t.name == n)
                    return t;
            return null;
        }

        void OnFx(TorpedoFx kind, Vector2 pos, int value)
        {
            // the launch shudders up the stick: back towards the player, a little to a random side
            if (kind == TorpedoFx.Fired)
                kick += new Vector2(Random.Range(-0.12f, 0.12f), -0.35f);
        }

        void Update()
        {
            if (stick == null)
                return;
            TorpedoConfig cfg = Cfg;
            float dt = Time.unscaledDeltaTime;
            float rate = cfg != null ? cfg.stickFollowRate : 22f;
            float maxAngle = cfg != null ? cfg.stickMaxAngle : 20f;

            Vector2 target = Vector2.zero;
            if (control != null && control.Holding)
                target = control.Tilt;
            else if (station != null && station.Holder != 0)
                target = station.Stick;
            shown = Vector2.Lerp(shown, target, 1f - Mathf.Exp(-rate * dt));
            kick *= Mathf.Exp(-9f * dt);
            Vector2 t = shown + kick;
            // forward (+y) leans the top up the slope (+Z): about +X; right (+x) leans it to +X: about −Z
            stick.localRotation = stickRest * Quaternion.Euler(t.y * maxAngle, 0f, -t.x * maxAngle);

        }
    }
}
