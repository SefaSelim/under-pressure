using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The settings window in the game (MAIN_GDD › Ayarlar: Esc in the dive). The same rows as the main menu's
    /// AYARLAR (<see cref="SettingsRows"/>), on a dossier card over a dimmed view; the game does not pause (the crew
    /// keeps diving). Window mode and resolution stay in the main menu. While it is open the player's movement, look
    /// and stations are blocked (through <see cref="Multiplayer.InviteOverlay.IsOpen"/>) and the cursor is free.
    /// Motion: the card drops in with a little settle and the rows type in one by one; it folds away on close.
    /// Reduced motion: plain fades.
    /// </summary>
    public sealed class InGameSettings : MonoBehaviour
    {
        /// <summary>The menu's look (fonts, sounds); set by the main menu. Null (a scene started on its own): Esc only frees the cursor.</summary>
        public static MainMenuConfig Config;
        static InGameSettings open;

        public static bool IsOpen => open != null;
        public static bool CanOpen => Config != null;

        const float CardW = 960f, CardH = 860f;
        const float CardX = (1920f - CardW) * 0.5f, CardY = (1080f - CardH) * 0.5f;

        MenuAudio audioFx;
        CanvasGroup group;
        Image dim;
        RectTransform card, rowsRoot, tabUnderline;
        readonly List<TextMeshProUGUI> tabLabels = new List<TextMeshProUGUI>();
        readonly List<SettingRow> rows = new List<SettingRow>();
        readonly List<MenuFocusable> focus = new List<MenuFocusable>();
        MenuButton resumeButton;
        TextMeshProUGUI subtitlePreview;
        int tab, sel = -1, openedFrame;
        MenuFocusable dragging;
        CursorLockMode lockBefore;
        bool cursorBefore, closing;
        int heldDir;
        bool heldHorizontal;
        float heldNext, heldSince;
        Vector2 lastMouse;

        bool Calm => GameSettings.ReducedMotion;

        /// <summary>Opens the window (Esc in the game). False when the menu's look is missing.</summary>
        public static bool Open()
        {
            if (Config == null)
                return false;
            if (open != null)
                return true;
            var go = new GameObject("InGameSettings");
            open = go.AddComponent<InGameSettings>();
            open.Build();
            return true;
        }

        public static void CloseAny() => open?.Close();

        // ------------------------------------------------------------------ build

        void Build()
        {
            MenuUI.Cfg = Config;
            openedFrame = Time.frameCount;
            lockBefore = Cursor.lockState;
            cursorBefore = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 72;   // over the HUD, the voice marker and the danger markers
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();
            audioFx = MenuAudio.Create(transform, Config, uiOnly: true);

            var rootRt = (RectTransform)MenuUI.Node("Root", transform);
            MenuUI.Stretch(rootRt);
            group = rootRt.gameObject.AddComponent<CanvasGroup>();
            dim = MenuUI.Box(rootRt, new Color(0.02f, 0.03f, 0.03f, 0f));
            MenuUI.Stretch(dim.rectTransform);

            // the card: a dossier page, same frame and header as the main menu's AYARLAR
            card = MenuUI.Place(MenuUI.Node("Card", rootRt), CardX, CardY, CardW, CardH);
            Image paper = MenuUI.Box(card, new Color(0.055f, 0.06f, 0.055f, 0.97f));
            MenuUI.Stretch(paper.rectTransform);
            MenuUI.Frame(card, MenuColors.Bone.A(0.18f));
            TextMeshProUGUI head = MenuUI.Text(card, Config.boldFont, "AYARLAR", 52, MenuColors.Bone, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(head.rectTransform, 40, 24, 400, 64);
            TextMeshProUGUI file = MenuUI.Text(card, Config.monoFont, "ДЕЛО № 0417-С / НАСТРОЙКИ", 22, MenuColors.BoneDim, TextAlignmentOptions.TopRight, 4);
            MenuUI.Place(file.rectTransform, 400, 46, 520, 30);
            TextMeshProUGUI live = MenuUI.Text(card, Config.crtFont, "> OYUN DURMAZ: EKİP DALIŞTA", 24, MenuColors.Brass.A(0.8f), TextAlignmentOptions.TopRight);
            MenuUI.Place(live.rectTransform, 400, 76, 520, 28);

            string[] tabs = { "SES", "GÖRÜNTÜ", "OYNANIŞ" };
            float[] tabX = { 40, 180, 390 };
            for (int i = 0; i < tabs.Length; i++)
            {
                TextMeshProUGUI t = MenuUI.Text(card, Config.boldFont, tabs[i], 32, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 6);
                MenuUI.Place(t.rectTransform, tabX[i], 104, 200, 40);
                tabLabels.Add(t);
            }
            TextMeshProUGUI qe = MenuUI.Text(card, Config.crtFont, "[Q]  SEKME  [E]", 26, MenuColors.Phosphor.A(0.6f), TextAlignmentOptions.TopRight);
            MenuUI.Place(qe.rectTransform, 620, 110, 300, 30);
            tabUnderline = MenuUI.Box(card, MenuColors.Red).rectTransform;
            MenuUI.Place(tabUnderline, tabX[0], 146, 60, 3);
            Image hair = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair.rectTransform, 40, 162, 880, 1);
            rowsRoot = MenuUI.Place(MenuUI.Node("Rows", card), 16, 180, 880, 590);
            Image hair2 = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair2.rectTransform, 40, 774, 880, 1);
            resumeButton = new MenuButton(card, "OYUNA DÖN", 40, 790, 260, Close) { Audio = audioFx };
            TextMeshProUGUI hint = MenuUI.Text(card, Config.crtFont, "↑↓ SEÇ   ←→ DEĞİŞTİR   ESC KAPAT", 24, MenuColors.Phosphor.A(0.6f), TextAlignmentOptions.TopRight);
            MenuUI.Place(hint.rectTransform, 400, 806, 520, 30);

            ShowTab(0, true);
            audioFx.Play(MenuAudio.Cue.Page, 0.6f, 0.03f);
            PlayOpen();
        }

        // fast in, slow settle: the view dims (0.15 s), the card drops 18 px with a slight overshoot (0.24 s)
        void PlayOpen()
        {
            GameObject g = gameObject;
            dim.DOFade(0.62f, Calm ? 0.1f : 0.15f).Link(g);
            group.alpha = 0f;
            group.DOFade(1f, Calm ? 0.1f : 0.12f).Link(g);
            if (Calm)
                return;
            card.anchoredPosition += new Vector2(0f, 18f);
            card.DOAnchorPosY(card.anchoredPosition.y - 18f, 0.24f).SetEase(Ease.OutBack, 1.2f).Link(g);
            card.localScale = Vector3.one * 0.985f;
            card.DOScale(1f, 0.24f).SetEase(Ease.OutCubic).Link(g);
        }

        void ShowTab(int t, bool first = false)
        {
            if (!first && t == tab)
                return;
            tab = t;
            for (int i = 0; i < tabLabels.Count; i++)
                tabLabels[i].DOColor(i == tab ? MenuColors.Bone : MenuColors.BoneDim, 0.12f).Link(gameObject);
            TextMeshProUGUI lab = tabLabels[t];
            lab.ForceMeshUpdate();
            float w = Mathf.Max(40f, lab.preferredWidth);
            float d = first ? 0f : 0.22f;
            tabUnderline.DOAnchorPosX(lab.rectTransform.anchoredPosition.x, d).SetEase(Ease.OutCubic).Link(gameObject);
            tabUnderline.DOSizeDelta(new Vector2(w, 3f), d).SetEase(Ease.OutCubic).Link(gameObject);
            if (!first)
                audioFx.Play(MenuAudio.Cue.Tab, 0.5f, 0.05f);

            dragging = null;
            foreach (Transform c in rowsRoot)
                Destroy(c.gameObject);
            rows.Clear();
            subtitlePreview = null;
            float pitch = SettingsRows.Pitch;
            switch (t)
            {
                case 0:
                    SettingsRows.Sound(rowsRoot, rows, Config);
                    pitch = SettingsRows.SoundPitch;
                    break;
                case 1:
                    SettingsRows.DisplayLive(rowsRoot, rows, RefreshRows);
                    SettingsRows.Calibration(rowsRoot, Config, 4 * SettingsRows.Pitch + 18);
                    TextMeshProUGUI note = MenuUI.Text(rowsRoot, Config.crtFont, "> PENCERE MODU VE ÇÖZÜNÜRLÜK ANA MENÜDE.", 24, MenuColors.Phosphor.A(0.55f));
                    MenuUI.Place(note.rectTransform, 24, 5 * SettingsRows.Pitch + 18, 860, 30);
                    break;
                default:
                    SettingsRows.Play(rowsRoot, rows, UpdateSubtitlePreview);
                    subtitlePreview = MenuUI.Text(rowsRoot, Config.bodyFont, "Derinde ve sessiz kalın, yoldaşlar.", 30, MenuColors.Bone, TextAlignmentOptions.Center);
                    MenuUI.Place(subtitlePreview.rectTransform, 0, 7 * SettingsRows.Pitch + 8, 880, 60);
                    subtitlePreview.outlineWidth = 0.18f;
                    subtitlePreview.outlineColor = new Color32(0, 0, 0, 220);
                    UpdateSubtitlePreview();
                    break;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                SettingRow r = rows[i];
                r.Audio = audioFx;
                MenuUI.Place(r.Root, 0, i * pitch, 880, SettingsRows.RowHeight);
                CanvasGroup cg = r.Root.gameObject.AddComponent<CanvasGroup>();
                if (Calm)
                    continue;
                // rows come in one after another (25 ms apart), sliding 12 px from the left
                float delay = (first ? 0.1f : 0.04f) + 0.025f * i;
                cg.alpha = 0f;
                cg.DOFade(1f, 0.15f).SetDelay(delay).Link(r.Root.gameObject);
                r.Root.anchoredPosition += new Vector2(-12f, 0f);
                r.Root.DOAnchorPosX(0f, 0.15f).SetDelay(delay).SetEase(Ease.OutQuad).Link(r.Root.gameObject);
            }
            focus.Clear();
            focus.AddRange(rows);
            focus.Add(resumeButton);
            sel = -1;
            Select(0, true);
        }

        void UpdateSubtitlePreview()
        {
            if (subtitlePreview == null)
                return;
            subtitlePreview.DOKill();
            DOTween.To(() => subtitlePreview.fontSize, v => subtitlePreview.fontSize = v, 30f * GameSettings.SubtitleScale, 0.15f)
                .SetEase(Ease.OutQuad).Link(subtitlePreview.gameObject);
        }

        void RefreshRows()
        {
            foreach (SettingRow r in rows)
                r.Refresh();
        }

        void Select(int i, bool instant = false)
        {
            if (i == sel || i < 0 || i >= focus.Count)
                return;
            if (sel >= 0 && sel < focus.Count)
                focus[sel].SetSelected(false, instant);
            sel = i;
            focus[sel].SetSelected(true, instant);
        }

        // ------------------------------------------------------------------ input

        void Update()
        {
            if (closing)
                return;
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad pad = Gamepad.current;
            bool fresh = Time.frameCount == openedFrame;   // the Esc that opened the window is not its close

            if (mouse != null)
            {
                Vector2 mp = mouse.position.ReadValue();
                bool moved = (mp - lastMouse).sqrMagnitude > 4f;
                lastMouse = mp;
                if (moved && dragging == null)
                    for (int i = 0; i < focus.Count; i++)
                        if (focus[i].Enabled && focus[i].Contains(mp, null)) { Select(i); break; }
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    int t = TabAt(mp);
                    if (t >= 0) ShowTab(t);
                    else
                    {
                        bool hit = false;
                        for (int i = 0; i < focus.Count; i++)
                        {
                            if (!focus[i].Contains(mp, null)) continue;
                            hit = true;
                            Select(i);
                            if (focus[i] is StepperRow st && st.ClickArrow(mp, null)) break;
                            if (focus[i].Draggable) { dragging = focus[i]; dragging.Drag(mp, null); }
                            else focus[i].Press();
                            break;
                        }
                        if (!hit && !RectTransformUtility.RectangleContainsScreenPoint(card, mp, null))
                        {
                            Close();   // a click on the dimmed view goes back to the game
                            return;
                        }
                    }
                }
                if (dragging != null)
                {
                    if (mouse.leftButton.isPressed) dragging.Drag(mp, null);
                    else dragging = null;
                }
            }

            bool back = !fresh && ((kb != null && kb.escapeKey.wasPressedThisFrame) || (pad != null && (pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame)));
            if (back) { Close(); return; }
            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                           || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            if (confirm && sel >= 0 && sel < focus.Count) focus[sel].Press();
            bool prevTab = (kb != null && kb.qKey.wasPressedThisFrame) || (pad != null && pad.leftShoulder.wasPressedThisFrame);
            bool nextTab = (kb != null && kb.eKey.wasPressedThisFrame) || (pad != null && pad.rightShoulder.wasPressedThisFrame);
            if (prevTab && tab > 0) ShowTab(tab - 1);
            if (nextTab && tab < 2) ShowTab(tab + 1);

            int v = 0, h = 0;
            if (kb != null)
            {
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) v = -1;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) v = 1;
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) h = -1;
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) h = 1;
            }
            if (pad != null)
            {
                Vector2 st = pad.leftStick.ReadValue() + pad.dpad.ReadValue();
                if (v == 0 && Mathf.Abs(st.y) > 0.5f) v = st.y > 0 ? -1 : 1;
                if (h == 0 && Mathf.Abs(st.x) > 0.5f) h = st.x > 0 ? 1 : -1;
            }
            Directions(v, h);
        }

        // held keys repeat: first after 0.35 s, then every 0.12 s (0.06 s for a slider held a while), as in the menu
        void Directions(int v, int h)
        {
            int dir = v != 0 ? v : h;
            bool horizontal = v == 0 && h != 0;
            float now = Time.unscaledTime;
            if (dir == 0) { heldDir = 0; return; }
            bool first = dir != heldDir || horizontal != heldHorizontal;
            if (first)
            {
                heldDir = dir;
                heldHorizontal = horizontal;
                heldSince = now;
                heldNext = now + 0.35f;
            }
            else if (now < heldNext) return;
            else heldNext = now + (horizontal && now - heldSince > 0.4f ? 0.06f : 0.12f);

            if (!horizontal)
            {
                int j = sel + dir;
                while (j >= 0 && j < focus.Count && !focus[j].Enabled) j += dir;
                if (j >= 0 && j < focus.Count) Select(j);
                return;
            }
            if (sel >= 0 && sel < focus.Count)
                focus[sel].Adjust(dir, !first);
        }

        int TabAt(Vector2 mp)
        {
            for (int i = 0; i < tabLabels.Count; i++)
            {
                RectTransform rt = tabLabels[i].rectTransform;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, mp, null, out Vector2 lp)) continue;
                float w = tabLabels[i].preferredWidth;
                if (lp.x >= -12f && lp.x <= w + 12f && lp.y <= 8f && lp.y >= -rt.rect.height - 8f) return i;
            }
            return -1;
        }

        // ------------------------------------------------------------------ close

        void Close()
        {
            if (closing)
                return;
            closing = true;
            audioFx.Play(MenuAudio.Cue.Back, 0.6f, 0.03f);
            if (Calm)
            {
                group.DOFade(0f, 0.1f).Link(gameObject).OnComplete(CloseNow);
                return;
            }
            // folds away quicker than it came: the card lifts 12 px and fades, the dim clears
            DOTween.Sequence().Link(gameObject)
                .Append(card.DOAnchorPosY(card.anchoredPosition.y + 12f, 0.12f).SetEase(Ease.InCubic))
                .Join(group.DOFade(0f, 0.12f).SetEase(Ease.InQuad))
                .OnComplete(CloseNow);
        }

        void CloseNow()
        {
            if (open == this)
                open = null;
            Cursor.lockState = lockBefore;
            Cursor.visible = cursorBefore;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (open != this)
                return;
            open = null;
            Cursor.lockState = lockBefore;
            Cursor.visible = cursorBefore;
        }
    }
}
