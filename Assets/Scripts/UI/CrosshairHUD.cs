using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.UI
{
    /// <summary>
    /// Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the
    /// centre, which follows the drag pointer while the helm wheel is held, and a short marker-style prompt under it
    /// when something can be used). Created at runtime by
    /// PlayerAvatar for the local player only; purely local.
    /// </summary>
    public sealed class CrosshairHUD : MonoBehaviour
    {
        const string CrosshairResource = "UI/T_Crosshair_Marker";

        [Tooltip("Crosshair size at 1080p, pixels (scales with screen height).")]
        public float crosshairSize = 80f;
        public Color promptColor = new Color(0.95f, 0.93f, 0.86f, 0.92f);

        RawImage crosshair;
        Text prompt;

        public static CrosshairHUD Create()
        {
            var go = new GameObject("CrosshairHUD");
            var hud = go.AddComponent<CrosshairHUD>();
            hud.Build();
            return hud;
        }

        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            var ch = new GameObject("Crosshair", typeof(RectTransform));
            ch.transform.SetParent(transform, false);
            crosshair = ch.AddComponent<RawImage>();
            crosshair.texture = Resources.Load<Texture2D>(CrosshairResource);
            crosshair.raycastTarget = false;
            var rt = crosshair.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(crosshairSize, crosshairSize);
            rt.anchoredPosition = Vector2.zero;

            var pr = new GameObject("Prompt", typeof(RectTransform));
            pr.transform.SetParent(transform, false);
            prompt = pr.AddComponent<Text>();
            prompt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            prompt.fontSize = 26;
            prompt.fontStyle = FontStyle.Bold;
            prompt.alignment = TextAnchor.UpperCenter;
            prompt.color = promptColor;
            prompt.raycastTarget = false;
            var shadow = pr.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(2f, -2f);
            var prt = prompt.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 1f);
            prt.sizeDelta = new Vector2(600f, 40f);
            prt.anchoredPosition = new Vector2(0f, -crosshairSize * 0.75f);
            prompt.text = string.Empty;
        }

        public void SetCrosshairVisible(bool visible)
        {
            if (crosshair != null && crosshair.enabled != visible)
                crosshair.enabled = visible;
        }

        /// <summary>
        /// Moves the crosshair away from the screen centre by <paramref name="screenPixels"/> (the drag pointer while
        /// the wheel is held); zero puts it back. The prompt stays centred.
        /// </summary>
        public void SetCrosshairOffset(Vector2 screenPixels)
        {
            if (crosshair == null)
                return;
            float toCanvas = Screen.height > 0 ? 1080f / Screen.height : 1f;
            crosshair.rectTransform.anchoredPosition = screenPixels * toCanvas;
        }

        /// <summary>Shows a short prompt under the crosshair; null or empty hides it.</summary>
        public void SetPrompt(string text)
        {
            if (prompt == null)
                return;
            string t = text ?? string.Empty;
            if (prompt.text != t)
                prompt.text = t;
        }
    }
}
