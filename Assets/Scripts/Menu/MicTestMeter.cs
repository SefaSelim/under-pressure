using UnderPressure.Voice;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The settings' microphone test (MAIN_GDD › Ses iletişimi — yakın ses): a level bar for the player's own mic,
    /// with a mark at the open-mic threshold; the bar turns green above it. Listens only while it is on screen and
    /// never sends anything.
    /// </summary>
    public sealed class MicTestMeter : MonoBehaviour
    {
        RectTransform fill, mark;
        Image fillImage;
        float width;

        void Awake()
        {
            var rt = (RectTransform)transform;
            width = rt.sizeDelta.x;
            Image back = MenuUI.Box(rt, MenuColors.Bone.A(0.12f));
            MenuUI.Stretch(back.rectTransform);
            fillImage = MenuUI.Box(rt, MenuColors.Red);
            fill = fillImage.rectTransform;
            fill.anchorMin = new Vector2(0f, 0f);
            fill.anchorMax = new Vector2(0f, 1f);
            fill.pivot = new Vector2(0f, 0.5f);
            fill.anchoredPosition = Vector2.zero;
            fill.sizeDelta = new Vector2(0f, 0f);
            mark = MenuUI.Box(rt, MenuColors.Bone).rectTransform;
            mark.anchorMin = new Vector2(0f, 0f);
            mark.anchorMax = new Vector2(0f, 1f);
            mark.pivot = new Vector2(0.5f, 0.5f);
            mark.sizeDelta = new Vector2(3f, 8f);
        }

        void OnEnable() => VoiceInput.AcquireMonitor();
        void OnDisable() => VoiceInput.ReleaseMonitor();

        void Update()
        {
            float level = VoiceInput.Level;
            float threshold = VoiceChatSettings.Threshold;
            fill.sizeDelta = new Vector2(width * level, 0f);
            fillImage.color = level >= threshold ? new Color(0.45f, 0.9f, 0.45f, 0.9f) : MenuColors.Red;
            mark.anchoredPosition = new Vector2(width * threshold, 0f);
        }
    }
}
