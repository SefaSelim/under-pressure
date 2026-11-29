using UnderPressure.Interaction;
using UnderPressure.UI;
using UnityEngine;

namespace UnderPressure.Settings
{
    /// <summary>
    /// The aft hatch's handwheel is the way out of the game (MAIN_GDD: Ayarlar — çıkış çarkı; there is no menu UI):
    /// with the crosshair on it the player holds the left mouse button, the wheel turns with a grinding creak and a
    /// small bar under the crosshair fills; when it is full the game closes. Letting go before that spins the wheel
    /// back and empties the bar. Only this player leaves; nothing is networked.
    /// </summary>
    /// <remarks>
    /// Held through <see cref="IAimDragTarget"/>: <see cref="UnderPressure.Radio.StationInteractor"/> calls
    /// BeginDrag on the press and EndDrag on the release (or when input is blocked).
    /// </remarks>
    public sealed class ExitHandwheel : CabinHandwheel, IAimDragTarget
    {
        [Header("Exit")]
        [Tooltip("Seconds the left mouse button must be held to leave.")]
        public float holdSeconds = 2.5f;
        [Tooltip("How far the wheel has turned when the game closes, degrees.")]
        public float turnDegrees = 450f;
        [Tooltip("How fast the wheel spins back after letting go, degrees per second.")]
        public float returnSpeed = 540f;
        public string label = "ÇIKIŞ";

        float progress;     // 0..1 of the hold
        float angle;
        bool holding, leaving;
        CrosshairHUD hud;

        public override string Label => label;
        public string DragLabel => label;

        public bool BeginDrag(Ray ray)
        {
            if (!Ready || leaving)
                return false;
            holding = true;
            return true;
        }

        public void DragTo(Ray ray) { }

        public void EndDrag() => holding = false;

        void Update()
        {
            if (!Ready || leaving)
                return;
            if (InputBlocked)
                holding = false;
            float before = angle;
            if (holding)
            {
                progress = Mathf.Min(1f, progress + Time.deltaTime / Mathf.Max(0.1f, holdSeconds));
                // Heavy start, then it runs: part eased, part linear.
                angle = turnDegrees * (progress * progress * (3f - 2f * progress) * 0.35f + progress * 0.65f);
            }
            else
            {
                angle = Mathf.MoveTowards(angle, 0f, returnSpeed * Time.deltaTime);
                progress = turnDegrees > 0f ? Mathf.Clamp01(angle / turnDegrees) : 0f;
            }
            SetAngle(angle);
            float speed = Time.deltaTime > 0f ? Mathf.Abs(angle - before) / Time.deltaTime : 0f;
            TurnSound(speed / Mathf.Max(1f, turnDegrees / Mathf.Max(0.1f, holdSeconds)));
            ShowProgress(holding || progress > 0f ? progress : 0f);

            if (holding && progress >= 1f)
                Leave();
        }

        void ShowProgress(float p)
        {
            if (hud == null)
                hud = FindAnyObjectByType<CrosshairHUD>();
            if (hud != null)
                hud.SetProgress(p);
        }

        void OnDisable() => ShowProgress(0f);

        void Leave()
        {
            leaving = true;
            TurnSound(0f);
            PlayOnce(stopClip, 1f, 1f);
            Debug.Log("[Exit] aft hatch wheel turned: back to the main menu.");
            AudioLevels.Save();
            Invoke(nameof(Quit), 0.45f);
        }

        // The way out of the boat leads to the main menu (user, 2026-11-29; was: quit the game).
        void Quit() => UnderPressure.Menu.GameFlow.ReturnToMenu(UnderPressure.Menu.ReturnReason.Left);
    }
}
