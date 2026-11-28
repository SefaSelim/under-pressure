using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.UI
{
    /// <summary>
    /// Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the
    /// centre; while it is on something that can be grabbed the dot is replaced by a yellow fist icon, faded
    /// when someone else holds it; a short prompt line for other uses). Created at runtime by
    /// PlayerAvatar for the local player only; purely local.
    /// </summary>
    public sealed class CrosshairHUD : MonoBehaviour
    {
        const string CrosshairResource = "UI/T_Crosshair_Marker";
        const string HandResource = "UI/T_Icon_Hand";

        [Tooltip("Crosshair size at 1080p, pixels (scales with screen height).")]
        public float crosshairSize = 80f;
        public Color promptColor = new Color(0.95f, 0.93f, 0.86f, 0.92f);
        [Tooltip("Hand icon size at 1080p, pixels (it takes the crosshair dot's place).")]
        public float handSize = 40f;
        [Tooltip("Adjusting icon size at 1080p, pixels (double arrow shown while a knob is held and turned).")]
        public float dragIconSize = 42f;
        [Tooltip("Hand icon tint (the texture is already yellow with darker-yellow finger lines; white keeps it as drawn).")]
        public Color handColor = Color.white;
        [Tooltip("Hand icon opacity when the thing is held by someone else.")]
        public float handBusyAlpha = 0.35f;

        RawImage crosshair;
        RawImage hand;
        RawImage dragIcon;
        const string DragResource = "UI/T_Icon_DragArrows";
        Text prompt;
        bool crosshairWanted = true;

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

            var hg = new GameObject("HandIcon", typeof(RectTransform));
            hg.transform.SetParent(transform, false);
            hand = hg.AddComponent<RawImage>();
            hand.texture = Resources.Load<Texture2D>(HandResource);
            hand.raycastTarget = false;
            hand.color = handColor;
            var hrt = hand.rectTransform;
            hrt.anchorMin = hrt.anchorMax = hrt.pivot = new Vector2(0.5f, 0.5f);
            hrt.sizeDelta = new Vector2(handSize, handSize);
            hrt.anchoredPosition = Vector2.zero;   // in the dot's place
            hand.enabled = false;

            var dg = new GameObject("DragIcon", typeof(RectTransform));
            dg.transform.SetParent(transform, false);
            dragIcon = dg.AddComponent<RawImage>();
            dragIcon.texture = Resources.Load<Texture2D>(DragResource);
            dragIcon.raycastTarget = false;
            var drt = dragIcon.rectTransform;
            drt.anchorMin = drt.anchorMax = drt.pivot = new Vector2(0.5f, 0.5f);
            drt.sizeDelta = new Vector2(dragIconSize, dragIconSize);
            drt.anchoredPosition = Vector2.zero;
            dragIcon.enabled = false;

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
            crosshairWanted = visible;
            RefreshCrosshair();
        }

        void RefreshCrosshair()
        {
            bool show = crosshairWanted && (hand == null || !hand.enabled) && (dragIcon == null || !dragIcon.enabled);
            if (crosshair != null && crosshair.enabled != show)
                crosshair.enabled = show;
        }

        /// <summary>Shows the hand icon in place of the crosshair dot (something can be grabbed);
        /// <paramref name="available"/> false draws it faded (someone else holds it).</summary>
        public void SetHandIcon(bool visible, bool available = true)
        {
            helmHand = visible;
            helmAvailable = available;
            ApplyHand();
        }

        /// <summary>
        /// The ship's stations (radio and sonar, fuse panel, wire cabinet, oxygen pumps) ask for the same hand icon
        /// while a control of theirs is under the crosshair or held; their own labels and warnings stay theirs.
        /// </summary>
        public void SetStationHand(bool visible, bool adjusting = false)
        {
            stationHand = visible;
            stationAdjusting = adjusting;
            ApplyHand();
        }

        bool helmHand, helmAvailable = true, stationHand, stationAdjusting;

        void ApplyHand()
        {
            if (hand == null)
                return;
            // A radio knob held and turned shows the double arrow instead of the hand.
            bool adjusting = stationAdjusting && dragIcon != null;
            bool visible = (helmHand || stationHand) && !adjusting;
            if (hand.enabled != visible)
                hand.enabled = visible;
            if (dragIcon != null && dragIcon.enabled != adjusting)
                dragIcon.enabled = adjusting;
            RefreshCrosshair();
            float a = helmHand && !helmAvailable && !stationHand ? handBusyAlpha : 1f;
            var want = new Color(handColor.r, handColor.g, handColor.b, handColor.a * a);
            if (hand.color != want)
                hand.color = want;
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
