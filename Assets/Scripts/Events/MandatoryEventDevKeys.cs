using Mirror;
using UnderPressure.Power;
using UnderPressure.Player;
using UnderPressure.Radio;
using UnderPressure.Wire;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Events
{
    /// <summary>
    /// Developer keys for testing mandatory events (Editor and development builds, host only; does nothing in a release
    /// build): F9 cuts the power now (bypasses the gap, still recorded), F10 makes the power cut due (waits for the gap),
    /// F11 makes the American sonar's code change due while it is open (waits for the gap), F8 starts the helm wire fault
    /// now (bypasses the gap, still recorded), F7 makes it due (waits for the gap and the power). Holding C lowers the
    /// local camera 0.4 m so the wire cabinet under the wheel can be tested; a stand-in until the game has crouching,
    /// not a mechanic (user, 2026-11-28).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MandatoryEventDevKeys : MonoBehaviour
    {
        const float DevCrouchDrop = 0.4f;
        Transform crouchPivot;
        float crouchBaseY;
        float crouchAmount;

        void Update()
        {
            if (!Debug.isDebugBuild || !Application.isFocused)
                return;
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;
            UpdateDevCrouch(kb);
            if (!NetworkServer.active)
                return;
            if (kb.f8Key.wasPressedThisFrame)
            {
                var wire = FindAnyObjectByType<WireCabinetStation>();
                if (wire != null) { Debug.Log("[Dev] F8: helm wire fault forced."); wire.ServerForceFault(); }
            }
            if (kb.f7Key.wasPressedThisFrame)
            {
                var wire = FindAnyObjectByType<WireCabinetStation>();
                if (wire != null) { Debug.Log("[Dev] F7: helm wire fault made due."); wire.ServerMakeFaultDue(); }
            }
            if (kb.f9Key.wasPressedThisFrame)
            {
                var power = FindAnyObjectByType<PowerFuseStation>();
                if (power != null) { Debug.Log("[Dev] F9: power cut forced."); power.ServerForceOutage(); }
            }
            if (kb.f10Key.wasPressedThisFrame)
            {
                var power = FindAnyObjectByType<PowerFuseStation>();
                if (power != null) { Debug.Log("[Dev] F10: power cut made due."); power.ServerMakeOutageDue(); }
            }
            if (kb.f11Key.wasPressedThisFrame)
            {
                var radio = FindAnyObjectByType<RadioSonarStation>();
                if (radio != null) { Debug.Log("[Dev] F11: radio code change made due."); radio.ServerMakeRotationDue(); }
            }
        }

        // Test stand-in for crouching (debug builds only, local player only): hold C.
        void UpdateDevCrouch(Keyboard kb)
        {
            NetworkIdentity local = NetworkClient.localPlayer;
            Transform pivot = local != null && local.TryGetComponent(out PlayerMotor m) ? m.cameraPivot : null;
            if (pivot != crouchPivot)
            {
                crouchPivot = pivot;
                crouchAmount = 0f;
                if (pivot != null)
                    crouchBaseY = pivot.localPosition.y;
            }
            if (crouchPivot == null)
                return;
            float target = kb.cKey.isPressed ? 1f : 0f;
            crouchAmount = Mathf.MoveTowards(crouchAmount, target, Time.deltaTime * 4f);
            Vector3 p = crouchPivot.localPosition;
            p.y = crouchBaseY - DevCrouchDrop * Mathf.SmoothStep(0f, 1f, crouchAmount);
            crouchPivot.localPosition = p;
        }
    }
}
