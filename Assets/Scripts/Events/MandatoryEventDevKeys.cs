using Mirror;
using UnderPressure.Oxygen;
using UnderPressure.Power;
using UnderPressure.Player;
using UnderPressure.Radio;
using UnderPressure.Torpedo;
using UnderPressure.Wire;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Events
{
    /// <summary>
    /// Developer keys for testing mandatory events (Editor and development builds, host only; does nothing in a release
    /// build): F9 cuts the power now (bypasses the gap, still recorded), F10 makes the power cut due (waits for the gap),
    /// F11 makes the American sonar's code change due while it is open (waits for the gap), F8 starts the helm wire fault
    /// now (bypasses the gap, still recorded), F7 makes it due (waits for the gap and the power). F6 jumps the oxygen pressure to 74 / 89 / 98 %; F5 toggles a
    /// stand-in oxygen partner (the pressure fills with one player and one held pump counts as both). F12 starts a
    /// torpedo wave now (bypasses the gap, still recorded); Shift+F12 is a hull hit from astern (four sink the boat). F4 puts the boat at the exit: it surfaces in ~11 s and the victory finale plays. F3 loses the run (four hull hits):
    /// the defeat ending plays. The C-key crouch stand-in
    /// is retired (2026-11-28): the game crouches with Ctrl (PlayerMotor).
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
            // (The C-key crouch stand-in is retired: the game crouches with Ctrl now, PlayerMotor.)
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
            if (kb.f6Key.wasPressedThisFrame)
            {
                var o2 = FindAnyObjectByType<OxygenStation>();
                if (o2 != null)
                {
                    float p = o2.Pressure < 74f ? 74f : o2.Pressure < 89f ? 89f : 98f;
                    Debug.Log($"[Dev] F6: oxygen pressure → {p} %.");
                    o2.ServerSetPressure(p);
                }
            }
            if (kb.f5Key.wasPressedThisFrame)
            {
                OxygenStation.DevPartner = !OxygenStation.DevPartner;
                Debug.Log($"[Dev] F5: oxygen stand-in partner {(OxygenStation.DevPartner ? "ON (fills alone, one pump counts as two)" : "OFF")}.");
            }
            if (kb.f12Key.wasPressedThisFrame)
            {
                var torpedo = FindAnyObjectByType<TorpedoStation>();
                bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                if (torpedo != null && shift) { Debug.Log("[Dev] Shift+F12: hull hit."); torpedo.ServerForceHullHit(); }
                else if (torpedo != null) { Debug.Log("[Dev] F12: torpedo wave forced."); torpedo.ServerForceWave(); }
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
            if (kb.f3Key.wasPressedThisFrame)
            {
                // Lose the run now: four hull hits sink the boat and the defeat ending plays (it is the same film for
                // both losses, so one key covers both).
                var torpedo = FindAnyObjectByType<TorpedoStation>();
                if (torpedo != null)
                {
                    Debug.Log("[Dev] F3: four hull hits (the boat is lost, defeat ending).");
                    for (int i = 0; i < 4 && !torpedo.Sunk; i++) torpedo.ServerForceHullHit();
                }
            }
            if (kb.f4Key.wasPressedThisFrame)
            {
                var drive = FindAnyObjectByType<UnderPressure.SubmarineSystems.SubmarineDrive>();
                if (drive != null) { Debug.Log("[Dev] F4: boat placed at the exit (surfacing, then the victory finale)."); drive.ServerDevJumpToExit(); }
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
