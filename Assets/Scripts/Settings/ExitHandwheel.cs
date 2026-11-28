using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Settings
{
    /// <summary>
    /// The aft hatch's handwheel is the way out of the game (MAIN_GDD: Ayarlar — çıkış çarkı; there is no menu UI):
    /// with the crosshair on it the player holds E, the wheel turns with a grinding creak, and when it has turned far
    /// enough the game closes. Letting go before that spins it back. Only this player leaves; nothing is networked.
    /// </summary>
    public sealed class ExitHandwheel : CabinHandwheel
    {
        [Header("Exit")]
        [Tooltip("Seconds E must be held to leave.")]
        public float holdSeconds = 2.5f;
        [Tooltip("How far the wheel has turned when the game closes, degrees.")]
        public float turnDegrees = 450f;
        [Tooltip("How fast the wheel spins back after letting go, degrees per second.")]
        public float returnSpeed = 540f;
        public string label = "ÇIKIŞ";

        float progress;     // 0..1 of the hold
        float angle;
        bool leaving;

        public override string Label => label;

        void Update()
        {
            if (!Ready || leaving)
                return;
            Keyboard kb = Keyboard.current;
            bool holding = hovered && !InputBlocked && kb != null && kb.eKey.isPressed;
            float before = angle;
            if (holding)
            {
                progress = Mathf.Min(1f, progress + Time.deltaTime / Mathf.Max(0.1f, holdSeconds));
                // Heavy start, then it runs: ease-in on the turn.
                angle = turnDegrees * progress * progress * (3f - 2f * progress) * 0.35f + turnDegrees * progress * 0.65f;
            }
            else
            {
                angle = Mathf.MoveTowards(angle, 0f, returnSpeed * Time.deltaTime);
                progress = turnDegrees > 0f ? Mathf.Clamp01(angle / turnDegrees) : 0f;
            }
            SetAngle(angle);
            float speed = Time.deltaTime > 0f ? Mathf.Abs(angle - before) / Time.deltaTime : 0f;
            TurnSound(speed / Mathf.Max(1f, turnDegrees / Mathf.Max(0.1f, holdSeconds)));

            if (holding && progress >= 1f)
                Leave();
        }

        void Leave()
        {
            leaving = true;
            TurnSound(0f);
            PlayOnce(stopClip, 1f, 1f);
            Debug.Log("[Exit] aft hatch wheel turned: leaving the game.");
            AudioLevels.Save();
            Invoke(nameof(Quit), 0.45f);
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
