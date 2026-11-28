using Mirror;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Events
{
    /// <summary>
    /// Developer keys for testing mandatory events (Editor and development builds, host only; does nothing in a release
    /// build): F9 cuts the power now (bypasses the gap, still recorded), F10 makes the power cut due (waits for the gap),
    /// F11 makes the American sonar's code change due while it is open (waits for the gap).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MandatoryEventDevKeys : MonoBehaviour
    {
        void Update()
        {
            if (!Debug.isDebugBuild || !NetworkServer.active || !Application.isFocused)
                return;
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;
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
    }
}
