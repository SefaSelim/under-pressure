using System.Collections.Generic;
using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Multiplayer;
using UnderPressure.Periscope.Logic;
using UnderPressure.Player;
using UnderPressure.SubmarineSystems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Periscope
{
    /// <summary>
    /// Everything the players see and do at the periscope (MAIN_GDD › Periskop), on every peer:
    /// <list type="bullet">
    /// <item>Lift: at rest above head height; aimed at by the local player it slides down 10 cm and asks for E; in use it
    /// comes down to eye height (40 cm) and goes back up afterwards.</item>
    /// <item>Turn: the inner periscope and the outer head on the sail turn together by the synced yaw (the local user's own
    /// value on their machine, the other player's turn smoothed the short way round elsewhere).</item>
    /// <item>Use (local player): E on the periscope asks the server; only when the server names this player the user do
    /// walking stop, the body step to the eyepiece and the view come from the outer head; the mouse turns it 360° and
    /// the body turns around it; E or Esc steps away. Busy → the label says DOLU and E does nothing.</item>
    /// <item>Pose: the user's body puts its eyes to the eyepiece and its hands on the grips (<see cref="PlayerPeriscopePose"/>).</item>
    /// <item>Propeller: spins with the submarine's speed, so it is seen turning when looking aft.</item>
    /// </list>
    /// Model parts are found by name (SYSTEM_MAP › Periscope hookup); on every pivot local Z is world up and local Y the
    /// bow. The ship's power is never asked: a power cut does not affect the periscope (user decision 2026-11-28).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PeriscopeStation))]
    public sealed class PeriscopePresenter : MonoBehaviour
    {
        const string TrainName = "Periscope_Train_Pivot";
        const string LiftName = "Periscope_Lift_Pivot";
        const string HeadName = "Periscope_Head_Train_Pivot";
        const string ViewName = "Periscope_View_Point";
        const string EyeName = "Periscope_Eye_Point";
        const string GripLName = "Periscope_Grip_L_Point";
        const string GripRName = "Periscope_Grip_R_Point";
        const string StandName = "Periscope_Stand_Point";
        const string PropellerName = "Propeller_Pivot";

        PeriscopeStation station;
        Transform train, lift, head, view, eye, gripL, gripR, stand, propeller;
        Transform viewAnchor;
        Quaternion trainRest, headRest, propellerRest;
        Vector3 liftRest;
        bool ready;

        float drop, dropVelocity;
        float shownYaw;
        float propellerAngle;
        SubmarineDrive drive;

        // Local player.
        PlayerMotor localMotor;
        PlayerAvatar localAvatar;
        CharacterController localController;
        bool localInUse;
        bool requestPending;
        bool leavePending;   // stepped away; the server still names us until our leave arrives
        float requestTime;
        float localYaw;
        float lastSentYaw = float.NaN;
        float lastSendTime;
        int enteredFrame;
        float stepT;
        Vector3 stepFromPos;
        Quaternion stepFromRot;
        float blinkStart = -10f;

        // Pose of whoever uses it.
        PlayerPeriscopePose posed;
        uint posedUser;

        Texture2D black;
        GUIStyle hintStyle;

        public PeriscopeStation Station => station;
        public PeriscopeConfig Config => station != null ? station.config : null;

        /// <summary>Set by <see cref="PeriscopeControl"/> while the local crosshair is on the periscope.</summary>
        public bool LocalHovered { get; set; }

        /// <summary>True when someone else looks through it (the local player sees DOLU).</summary>
        public bool BusyForLocal
        {
            get
            {
                if (station == null || !station.InUse)
                    return false;
                NetworkIdentity me = NetworkClient.localPlayer;
                return me == null || station.User != me.netId;
            }
        }

        /// <summary>True while the local player looks through the periscope.</summary>
        public bool LocalInUse => localInUse;

        void Awake()
        {
            station = GetComponent<PeriscopeStation>();
        }

        void Start()
        {
            ResolveParts();
        }

        void ResolveParts()
        {
            train = FindInScene(TrainName);
            lift = FindInScene(LiftName);
            head = FindInScene(HeadName);
            view = FindInScene(ViewName);
            eye = FindInScene(EyeName);
            gripL = FindInScene(GripLName);
            gripR = FindInScene(GripRName);
            stand = FindInScene(StandName);
            propeller = FindInScene(PropellerName);
            if (train == null || lift == null || view == null || eye == null || stand == null)
            {
                Debug.LogError($"[Periscope] model parts missing (train {train != null}, lift {lift != null}, view {view != null}, " +
                               $"eye {eye != null}, stand {stand != null}); the periscope stays still.", this);
                return;
            }
            if (head == null)
                Debug.LogWarning("[Periscope] no outer head pivot: only the inner periscope turns.", this);
            if (propeller == null)
                Debug.LogWarning("[Periscope] no " + PropellerName + ": the propeller will not spin.", this);

            trainRest = train.localRotation;
            liftRest = lift.localPosition;
            if (head != null) headRest = head.localRotation;
            if (propeller != null) propellerRest = propeller.localRotation;

            // Camera anchor: looks along the view point's local Y (the view direction), its local Z up (SYSTEM_MAP).
            viewAnchor = new GameObject("Periscope_Camera_Anchor").transform;
            viewAnchor.SetParent(view, false);
            viewAnchor.rotation = Quaternion.LookRotation(view.up, view.forward);
            // Fixed downward tilt so the propeller (aft) and the bow deck are in the picture (MAIN_GDD › Periskop).
            viewAnchor.localRotation *= Quaternion.Euler(Config != null ? Config.viewTiltDown : 22f, 0f, 0f);

            // Aim box on a child of the turning pivot around the body and the handles, grown down by the hover drop so
            // the slide never takes the periscope off the crosshair.
            var aim = new GameObject("Periscope_AimBox").transform;
            aim.SetParent(train, false);
            var meshes = new List<MeshFilter>(lift.GetComponentsInChildren<MeshFilter>(true));
            meshes.RemoveAll(m => m == null || m.name.Contains("Tube"));   // the long tube up into the sleeve is not the target
            BoxCollider box = AimTriggerBox.Fit(aim, meshes, 0.05f);
            float grow = (Config != null ? Config.hoverDrop : 0.1f) / Mathf.Max(1e-4f, Mathf.Abs(aim.lossyScale.z));
            Vector3 size = box.size, center = box.center;
            size.z += grow;
            center.z -= grow * 0.5f;
            box.size = size;
            box.center = center;
            aim.gameObject.AddComponent<PeriscopeControl>().Init(this);

            shownYaw = station.Yaw;
            ready = true;
        }

        static Transform FindInScene(string name)
        {
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                Transform t = FindDeep(root.transform, name);
                if (t != null)
                    return t;
            }
            return null;
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name)
                return t;
            for (int i = 0; i < t.childCount; i++)
            {
                Transform r = FindDeep(t.GetChild(i), name);
                if (r != null)
                    return r;
            }
            return null;
        }

        // ---------------------------------------------------------------- every frame

        void Update()
        {
            if (!ready || station == null)
                return;
            PeriscopeConfig cfg = Config;
            float dt = Time.deltaTime;

            UpdateLocal(cfg);

            // Turn: the local user's own value at once, everyone else follows the synced yaw the short way round.
            float rate = cfg != null ? cfg.remoteFollowRate : 14f;
            shownYaw = localInUse ? localYaw : PeriscopeSeat.Follow(shownYaw, station.Yaw, rate, dt);
            float sign = cfg != null && cfg.yawSign < 0f ? -1f : 1f;
            Quaternion turn = Quaternion.Euler(0f, 0f, sign * shownYaw);
            train.localRotation = trainRest * turn;
            if (head != null)
                head.localRotation = headRest * turn;

            // Lift: rest, the hover drop for the local aimer, all the way down while someone looks through it.
            float hoverDrop = cfg != null ? cfg.hoverDrop : 0.1f;
            float useDrop = cfg != null ? cfg.useDrop : 0.4f;
            bool hover = LocalHovered && !BusyForLocal;
            float target = station.InUse || localInUse ? useDrop : hover ? hoverDrop : 0f;
            bool longTravel = target > hoverDrop + 1e-3f || drop > hoverDrop + 1e-3f;
            float seconds = cfg != null ? (longTravel ? cfg.useSeconds : cfg.hoverSeconds) : 0.3f;
            drop = Mathf.SmoothDamp(drop, target, ref dropVelocity, seconds * 0.3f, Mathf.Infinity, dt);
            float parentScale = lift.parent != null ? Mathf.Max(1e-4f, Mathf.Abs(lift.parent.lossyScale.z)) : 1f;
            lift.localPosition = liftRest + new Vector3(0f, 0f, -drop / parentScale);

            UpdatePose();
            SpinPropeller(cfg, dt);
        }

        void LateUpdate()
        {
            // The body follows the periscope after it has turned this frame (and after the motor's own Update).
            if (localInUse)
                PlaceLocalBody(Config);
        }

        void SpinPropeller(PeriscopeConfig cfg, float dt)
        {
            if (propeller == null)
                return;
            if (drive == null)
                drive = FindAnyObjectByType<SubmarineDrive>();
            float speed = drive != null ? drive.SimSpeed : 0f;
            float perMeter = cfg != null ? cfg.propellerDegreesPerMeter : 90f;
            Vector3 axis = cfg != null && cfg.propellerAxis.sqrMagnitude > 1e-6f ? cfg.propellerAxis.normalized : Vector3.up;
            propellerAngle = Mathf.Repeat(propellerAngle + speed * perMeter * dt, 360f);
            propeller.localRotation = propellerRest * Quaternion.AngleAxis(propellerAngle, axis);
        }

        // ---------------------------------------------------------------- pose (every peer)

        void UpdatePose()
        {
            uint u = station.User;
            if (localInUse && NetworkClient.localPlayer != null)
                u = NetworkClient.localPlayer.netId;
            if (u == posedUser && (u == 0 || posed != null))
                return;
            if (posed != null)
                posed.ClearTargets();
            posed = null;
            posedUser = u;
            if (u == 0 || !NetworkClient.spawned.TryGetValue(u, out NetworkIdentity id) || id == null)
            {
                posedUser = u == 0 ? 0 : uint.MaxValue;   // not spawned here yet: try again next frame
                return;
            }
            posed = id.GetComponentInChildren<PlayerPeriscopePose>();
            if (posed != null)
                posed.SetTargets(eye, gripL, gripR);
        }

        // ---------------------------------------------------------------- local player

        bool FindLocal()
        {
            NetworkIdentity me = NetworkClient.localPlayer;
            if (me == null)
            {
                localMotor = null;
                return false;
            }
            if (localMotor == null || localMotor.gameObject != me.gameObject)
            {
                localMotor = me.GetComponent<PlayerMotor>();
                localAvatar = me.GetComponent<PlayerAvatar>();
                localController = me.GetComponent<CharacterController>();
            }
            return localMotor != null;
        }

        static bool InputBlocked => !Application.isFocused || InviteOverlay.IsOpen || SteamBootstrap.OverlayOpen;

        void UpdateLocal(PeriscopeConfig cfg)
        {
            if (!FindLocal())
            {
                localInUse = false;
                return;
            }
            uint me = NetworkClient.localPlayer.netId;
            Keyboard kb = Keyboard.current;
            bool blocked = InputBlocked;

            if (!localInUse)
            {
                bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
                if (!blocked && cursorLocked && LocalHovered && !station.InUse && kb != null && kb.eKey.wasPressedThisFrame)
                {
                    station.RequestUse();
                    requestPending = true;
                    requestTime = Time.unscaledTime;
                }
                if (leavePending && station.User != me)
                    leavePending = false;
                // Enter only when the server has named this player the user (never on the press alone).
                if (station.User == me && !leavePending)
                    Enter(cfg);
                else if (requestPending && Time.unscaledTime - requestTime > 1.5f)
                    requestPending = false;   // refused (busy or out of range): nothing happens
                return;
            }

            // In use.
            if (station.User != me)
            {
                Exit(false);   // the server freed it (e.g. it thinks we walked away)
                return;
            }
            if (!blocked && Cursor.lockState == CursorLockMode.Locked)
            {
                Mouse mouse = Mouse.current;
                if (mouse != null)
                {
                    float perPixel = cfg != null ? cfg.yawPerPixel : 0.08f;
                    float zoomSlow = Mathf.Lerp(1f, localMotor.zoomLookFactor, localMotor.ZoomAmount);
                    localYaw = PeriscopeSeat.Wrap(localYaw + mouse.delta.ReadValue().x * perPixel * zoomSlow);
                }
            }
            float interval = cfg != null ? cfg.yawSendInterval : 0.05f;
            if (Time.unscaledTime - lastSendTime >= interval && (float.IsNaN(lastSentYaw) || Mathf.Abs(PeriscopeSeat.Delta(lastSentYaw, localYaw)) > 0.05f))
            {
                station.SendYaw(localYaw);
                lastSentYaw = localYaw;
                lastSendTime = Time.unscaledTime;
            }

            if (Time.frameCount != enteredFrame && kb != null && !blocked
                && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
                Exit(true);
        }

        void Enter(PeriscopeConfig cfg)
        {
            localInUse = true;
            requestPending = false;
            enteredFrame = Time.frameCount;
            localYaw = station.Yaw;
            shownYaw = localYaw;
            lastSentYaw = float.NaN;
            stepT = 0f;
            stepFromPos = localMotor.transform.position;
            stepFromRot = localMotor.transform.rotation;
            localMotor.stationLocked = true;
            if (localController != null)
                localController.enabled = false;   // the station places the body; the controller would fight it
            if (localAvatar != null)
            {
                localAvatar.viewOverride = viewAnchor;
                localAvatar.viewOverrideFov = cfg != null ? cfg.viewFov : 50f;
                localAvatar.viewOverrideNearClip = cfg != null ? cfg.viewNearClip : 0.05f;
                if (localAvatar.Hud != null)
                {
                    localAvatar.Hud.SetCrosshairVisible(false);
                    localAvatar.Hud.SetStationHand(false);
                }
            }
            LocalHovered = false;
            blinkStart = Time.unscaledTime;
            Debug.Log("[Periscope] looking through the periscope.");
        }

        void Exit(bool tellServer)
        {
            if (!localInUse)
                return;
            localInUse = false;
            requestPending = false;
            if (tellServer)
            {
                station.RequestLeave(localYaw);
                leavePending = true;
            }
            if (localMotor != null)
            {
                localMotor.stationLocked = false;
                localMotor.escapeConsumedFrame = Time.frameCount;   // Esc stepped away; it does not free the cursor too
            }
            if (localController != null)
                localController.enabled = true;
            if (localAvatar != null)
            {
                localAvatar.viewOverride = null;
                if (localAvatar.Hud != null)
                    localAvatar.Hud.SetCrosshairVisible(true);
            }
            shownYaw = localYaw;
            blinkStart = Time.unscaledTime;
            Debug.Log("[Periscope] stepped away.");
        }

        /// <summary>The body stands on the floor spot facing the eyepiece and turns around with the periscope.</summary>
        void PlaceLocalBody(PeriscopeConfig cfg)
        {
            if (localMotor == null || stand == null || eye == null)
                return;
            Transform body = localMotor.transform;
            Vector3 face = eye.position - stand.position;
            face = Vector3.ProjectOnPlane(face, Vector3.up);
            if (face.sqrMagnitude < 1e-6f)
                face = Vector3.ProjectOnPlane(-stand.up, Vector3.up);   // stand point looks back at the eyepiece
            Quaternion rot = face.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(face.normalized, Vector3.up) : body.rotation;
            Vector3 pos = new Vector3(stand.position.x, body.position.y, stand.position.z);
            if (face.sqrMagnitude > 1e-6f)
                pos += face.normalized * (cfg != null ? cfg.standCloser : 0.2f);
            float seconds = cfg != null ? cfg.stepInSeconds : 0.3f;
            stepT = Mathf.MoveTowards(stepT, 1f, Time.deltaTime / Mathf.Max(0.01f, seconds));
            float k = Mathf.SmoothStep(0f, 1f, stepT);
            body.SetPositionAndRotation(Vector3.Lerp(stepFromPos, pos, k), Quaternion.Slerp(stepFromRot, rot, k));
        }

        void OnDisable()
        {
            if (localInUse)
                Exit(true);
            if (posed != null)
                posed.ClearTargets();
            posed = null;
            posedUser = 0;
            LocalHovered = false;
        }

        // ---------------------------------------------------------------- screen

        void OnGUI()
        {
            PeriscopeConfig cfg = Config;
            float blink = cfg != null ? cfg.blinkSeconds : 0.35f;
            float t = Time.unscaledTime - blinkStart;
            if (blink > 0f && t >= 0f && t < blink)
            {
                if (black == null)
                {
                    black = new Texture2D(1, 1);
                    black.SetPixel(0, 0, Color.black);
                    black.Apply();
                }
                Color keep = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, 1f - Mathf.SmoothStep(0f, 1f, t / blink));
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), black);
                GUI.color = keep;
            }
            if (!localInUse || Cursor.lockState != CursorLockMode.Locked)
                return;
            float scale = Mathf.Max(1f, Screen.height / 1080f);
            if (hintStyle == null)
                hintStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter };
            hintStyle.fontSize = Mathf.RoundToInt(13 * scale);
            // Placed from the measured text width (the style's centring was not honoured in every view).
            const string hint = "fare: çevir  ·  E / Esc: bırak";
            Vector2 size = hintStyle.CalcSize(new GUIContent(hint));
            var r = new Rect((Screen.width - size.x) * 0.5f, Screen.height - 46f * scale, size.x, size.y);
            hintStyle.normal.textColor = new Color(0f, 0f, 0f, 0.6f);
            GUI.Label(new Rect(r.x + 1.5f * scale, r.y + 1.5f * scale, r.width, r.height), hint, hintStyle);
            hintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.7f);
            GUI.Label(r, hint, hintStyle);
        }
    }
}
