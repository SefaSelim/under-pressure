using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnderPressure.Menu.Logic;
using UnderPressure.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The main menu (MAIN_GDD › Ana menü): the living key art, the title, OYNA / AYARLAR / EMEĞİ GEÇENLER / ÇIKIŞ,
    /// the settings tabs, the credits dossier and the confirm dialogs, all built in code on a 1920×1080 frame and animated
    /// with DOTween (timings from the UX spec). One selection is shared by the mouse, the keyboard and a gamepad. OYNA
    /// dives into the submarine's lit windows while the cabin loads, then the intro starts there.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        public MainMenuConfig config;

        enum ScreenId { Boot, Main, Settings, Credits, Leaving }

        RectTransform canvasRt, ui, mainRoot, subRoot;
        MenuBackdrop backdrop;
        MenuAudio audioFx;
        RawImage panel;
        ScreenId screen = ScreenId.Boot;
        Sequence boot;

        // main screen
        TextMeshProUGUI titleA, titleB, cyrTitle, footer, hint, toast;
        RectTransform stamp, rule;
        readonly List<MainItem> items = new List<MainItem>();
        int mainReturnIndex;

        // focus
        List<MenuFocusable> focus = new List<MenuFocusable>();
        int sel = -1;
        MenuDialog dialog;
        bool inputLocked = true;
        bool lastPad;
        Vector2 lastMouse;
        MenuFocusable dragging;
        int heldDir;          // -1/+1 vertical or horizontal code
        bool heldHorizontal;
        float heldNext;
        float heldSince;

        // settings
        int tab;
        readonly List<SettingRow> rows = new List<SettingRow>();
        MenuButton resetButton, revertButton, applyButton;
        RectTransform tabUnderline;
        readonly List<TextMeshProUGUI> tabLabels = new List<TextMeshProUGUI>();
        TextMeshProUGUI qeHint;   // "[Q] SEKME [E]" beside the tabs (its keys can be clicked)
        int hoverTab = -1;        // tab under the mouse
        string hoverLink;         // clickable hint word under the mouse (prev / next / back)
        RectTransform rowsRoot;
        TextMeshProUGUI subtitlePreview;
        List<SettingsMath.Mode> modes;
        FullScreenMode stagedMode;
        int stagedRes;
        bool pending;
        static readonly FullScreenMode[] WindowModes = { FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen, FullScreenMode.Windowed };
        static readonly string[] WindowNames = { "TAM EKRAN", "ÖZEL TAM EKRAN", "PENCERE" };
        static readonly float[] SubtitleSizes = { 0.85f, 1f, 1.25f, 1.5f };
        static readonly string[] SubtitleNames = { "KÜÇÜK", "NORMAL", "BÜYÜK", "ÇOK BÜYÜK" };

        void Start()
        {
            if (config == null)
            {
                Debug.LogError("[Menu] no MainMenuConfig: run Under Pressure/Setup/Main Menu.", this);
                return;
            }
            MenuUI.Cfg = config;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            DOTween.Init();
            Build();
            AudioLevels.ApplyAll();

            // Started by Steam from a friend's invite: straight into the cabin (it joins there).
            if (Multiplayer.SteamBootstrap.Ready && Multiplayer.SteamLobby.LaunchedFromInvite && !GameFlow.CameFromMenu)
            {
                GameFlow.StartGame(joining: true);
                return;
            }
            RunBoot();
        }

        // ------------------------------------------------------------------ build

        void Build()
        {
            var canvasGo = new GameObject("MenuCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            canvasRt = (RectTransform)canvasGo.transform;

            backdrop = MenuBackdrop.Create(canvasRt, config);
            audioFx = MenuAudio.Create(transform, config);
            backdrop.Pinged += () => audioFx.Play(MenuAudio.Cue.Ping, 0.22f, 0f);

            ui = MenuUI.Node("UI", canvasRt);
            MenuUI.Stretch(ui);
            ui.SetSiblingIndex(1);   // over the painting, under the grain, vignette and fader? the fader must cover the UI: put UI before front layers
            // keep vignette/grain/fader on top of the UI
            backdrop.transform.SetAsFirstSibling();
            ui.SetSiblingIndex(1);
            MoveOverlaysOnTop();

            panel = MenuUI.Raw(ui, MenuUI.Gradient, MenuColors.Ink.A(0.55f));
            MenuUI.Place(panel.rectTransform, 0, 0, 900, 1080);
            panel.rectTransform.anchorMin = new Vector2(0f, 0f);
            panel.rectTransform.anchorMax = new Vector2(0f, 1f);
            panel.rectTransform.sizeDelta = new Vector2(900, 0);

            mainRoot = MenuUI.Node("Main", ui);
            MenuUI.Stretch(mainRoot);
            BuildMain();
        }

        void MoveOverlaysOnTop()
        {
            // the backdrop's vignette, grain and fader live in the backdrop; the UI sits between the painting and them by
            // moving those three over the UI node.
            foreach (string n in new[] { "Vignette", "Grain", "Fader" })
            {
                Transform t = backdrop.transform.Find(n);
                if (t != null) t.SetParent(canvasRt, true);
            }
            foreach (string n in new[] { "Vignette", "Grain", "Fader" })
            {
                Transform t = canvasRt.Find(n);
                if (t != null) t.SetAsLastSibling();
            }
        }

        void BuildMain()
        {
            rule = MenuUI.Box(mainRoot, MenuColors.Red).rectTransform;
            MenuUI.Place(rule, 120, 96, 64, 3);
            titleA = MenuUI.Text(mainRoot, config.titleFont, "PROJECT", 112, MenuColors.Bone, TextAlignmentOptions.TopLeft, 6);
            MenuUI.Place(titleA.rectTransform, 116, 130, 800, 120);
            titleB = MenuUI.Text(mainRoot, config.titleFont, "SILENT", 112, MenuColors.Bone, TextAlignmentOptions.TopLeft, 6);
            MenuUI.Place(titleB.rectTransform, 116, 242, 800, 120);
            cyrTitle = MenuUI.Text(mainRoot, config.monoFont, "ПРОЕКТ «ТИШИНА»", 26, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 18);
            MenuUI.Place(cyrTitle.rectTransform, 124, 380, 700, 34);

            stamp = MenuUI.Place(MenuUI.Node("Stamp", mainRoot), 124, 430, 330, 40);
            MenuUI.Frame(stamp, MenuColors.Red.A(0.85f), 2f);
            TextMeshProUGUI st = MenuUI.Text(stamp, config.monoFont, "СОВЕРШЕННО СЕКРЕТНО", 22, MenuColors.Red.A(0.9f), TextAlignmentOptions.Center, 6);
            MenuUI.Stretch(st.rectTransform);
            stamp.pivot = new Vector2(0.5f, 0.5f);
            stamp.anchoredPosition += new Vector2(165, -20);
            stamp.localEulerAngles = new Vector3(0, 0, -4f);

            string[] names = { "OYNA", "AYARLAR", "EMEĞİ GEÇENLER", "ÇIKIŞ" };
            string[] cyr = { "ОТПЛЫТЬ", "НАСТРОЙКИ", "ЛИЧНЫЙ СОСТАВ", "ВЫХОД" };
            Action[] acts = { OnPlay, OpenSettings, OpenCredits, AskQuit };
            items.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                var it = new MainItem(mainRoot, i + 1, names[i], cyr[i], acts[i]) { Audio = audioFx };
                MenuUI.Place(it.Root, 120, 560 + 80 * i, 640, 64);
                items.Add(it);
            }

            footer = MenuUI.Text(mainRoot, config.crtFont,
                $"SÜRÜM {Application.version}   ·   {(Multiplayer.SteamBootstrap.Ready ? "STEAM BAĞLI" : "STEAM KAPALI")}", 28, MenuColors.Phosphor.A(0.85f));
            MenuUI.Place(footer.rectTransform, 120, 1004, 900, 34);
            hint = MenuUI.Text(ui, config.crtFont, "", 28, MenuColors.Phosphor.A(0.85f), TextAlignmentOptions.TopRight);
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = new Vector2(1f, 1f);
            hint.rectTransform.pivot = new Vector2(1f, 1f);
            hint.rectTransform.anchoredPosition = new Vector2(-120f, -1004f);
            hint.rectTransform.sizeDelta = new Vector2(900, 34);

            toast = MenuUI.Text(mainRoot, config.crtFont, "", 30, MenuColors.Phosphor.A(0f));
            MenuUI.Place(toast.rectTransform, 124, 900, 900, 36);
            UpdateHint();
        }

        // ------------------------------------------------------------------ boot (UX §7)

        void RunBoot()
        {
            screen = ScreenId.Boot;
            inputLocked = true;
            bool calm = GameSettings.ReducedMotion;
            foreach (MainItem it in items) { it.Root.GetComponent<CanvasGroup>(); SetAlpha(it.Root, 0f); it.Root.anchoredPosition += new Vector2(-24f, 0f); }
            titleA.alpha = titleB.alpha = 0f;
            cyrTitle.maxVisibleCharacters = 0;
            stamp.localScale = Vector3.zero;
            rule.localScale = new Vector3(0f, 1f, 1f);
            footer.alpha = 0f;
            hint.alpha = 0f;

            backdrop.Boot(1.2f);
            audioFx.StartBed(2f);
            GameObject go = gameObject;
            boot = DOTween.Sequence().SetUpdate(true).SetLink(go);
            boot.InsertCallback(0.4f, () => audioFx.Play(MenuAudio.Cue.Relay, 0.5f));
            boot.InsertCallback(0.6f, () => audioFx.Play(MenuAudio.Cue.Ping, 0.45f, 0f));
            float letters = 0f;
            int total = titleA.text.Length + titleB.text.Length;
            boot.Insert(0.8f, DOTween.To(() => letters, v => { letters = v; Letters(titleA, v, 0); Letters(titleB, v, titleA.text.Length); },
                total * 0.035f + 0.12f, total * 0.035f + 0.12f).SetEase(Ease.Linear));
            boot.Insert(1.2f, rule.DOScaleX(1f, 0.3f).SetEase(Ease.OutCubic));
            int typed = 0;
            boot.Insert(1.4f, DOTween.To(() => typed, v =>
            {
                if (v != typed) audioFx.Play(MenuAudio.Cue.Type, 0.35f, 0.05f);
                typed = v;
                cyrTitle.maxVisibleCharacters = v;
            }, cyrTitle.text.Length, cyrTitle.text.Length * 0.04f).SetEase(Ease.Linear));
            boot.InsertCallback(2.0f, () => audioFx.Play(MenuAudio.Cue.Stamp, 0.7f));
            boot.Insert(2.0f, stamp.DOScale(1f, 0.16f).From(Vector3.one * 1.5f).SetEase(Ease.OutBack, 1.5f));
            boot.Insert(2.0f, stamp.DOLocalRotate(new Vector3(0, 0, -4f), 0.16f).From(new Vector3(0, 0, -12f)));
            if (!calm) boot.Insert(2.1f, mainRoot.DOShakeAnchorPos(0.12f, 3f, 20, 90f, false, true));
            for (int i = 0; i < items.Count; i++)
            {
                MainItem it = items[i];
                float at = 2.2f + 0.08f * i;
                boot.Insert(at, it.Root.DOAnchorPosX(it.Root.anchoredPosition.x + 24f, 0.22f).SetEase(Ease.OutCubic));
                boot.Insert(at, Fade(it.Root, 1f, 0.22f));
            }
            boot.Insert(2.8f, footer.DOFade(1f, 0.2f));
            boot.Insert(2.8f, hint.DOFade(1f, 0.2f));
            boot.OnComplete(EndBoot);
        }

        void SkipBoot()
        {
            backdrop.CompleteBoot();
            boot.Complete(true);
        }

        void EndBoot()
        {
            if (screen != ScreenId.Boot) return;
            backdrop.CompleteBoot();
            Letters(titleA, 999f, 0);
            Letters(titleB, 999f, 0);
            cyrTitle.maxVisibleCharacters = 99999;
            ShowMain(0);
            ShowToast();
        }

        // per-letter reveal: alpha 0→1 and y +8→0 over 0.12 s each, 0.035 s apart
        static void Letters(TextMeshProUGUI t, float time, int offset)
        {
            t.alpha = 1f;
            t.ForceMeshUpdate();
            TMP_TextInfo info = t.textInfo;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo c = info.characterInfo[i];
                if (!c.isVisible) continue;
                float k = Mathf.Clamp01((time - (offset + i) * 0.035f) / 0.12f);
                k = 1f - (1f - k) * (1f - k);
                int mi = c.materialReferenceIndex, vi = c.vertexIndex;
                Color32[] cols = info.meshInfo[mi].colors32;
                Vector3[] verts = info.meshInfo[mi].vertices;
                byte a = (byte)(k * 255);
                for (int j = 0; j < 4; j++)
                {
                    cols[vi + j].a = a;
                    verts[vi + j] += new Vector3(0f, -(1f - k) * 8f, 0f);
                }
            }
            t.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32 | TMP_VertexDataUpdateFlags.Vertices);
        }

        void ShowToast()
        {
            ReturnReason r = GameFlow.TakeReturnReason();
            string msg = r switch
            {
                ReturnReason.Left => "> KIÇ KAPAKTAN AYRILDIN.",
                ReturnReason.Sunk => "> DENİZALTI BATTI. MÜRETTEBAT KAYIP.",
                ReturnReason.OxygenBurst => "> OKSİJEN TÜPLERİ PATLADI.",
                ReturnReason.ConnectionLost => "> BAĞLANTI KOPTU: KAPTAN AYRILDI.",
                ReturnReason.Victory => "> GÖREV TAMAMLANDI. YOLDAŞLAR VATANDA.",
                _ => "",
            };
            if (msg.Length == 0) return;
            toast.text = msg;
            toast.maxVisibleCharacters = 0;
            int typed = 0;
            DOTween.Sequence().SetUpdate(true).SetLink(toast.gameObject)
                .Append(toast.DOFade(0.85f, 0.1f))
                .Append(DOTween.To(() => typed, v => { if (v != typed) audioFx.Play(MenuAudio.Cue.Type, 0.25f, 0.05f); typed = v; toast.maxVisibleCharacters = v; },
                    msg.Length, msg.Length * 0.03f).SetEase(Ease.Linear))
                .AppendInterval(7f)
                .Append(toast.DOFade(0f, 0.8f));
        }

        // ------------------------------------------------------------------ main

        void ShowMain(int select)
        {
            screen = ScreenId.Main;
            inputLocked = false;
            focus = new List<MenuFocusable>(items);
            Select(Mathf.Clamp(select, 0, items.Count - 1), true);
            UpdateHint();
        }

        void OnPlay()
        {
            if (screen != ScreenId.Main) return;
            screen = ScreenId.Leaving;
            inputLocked = true;
            audioFx.Play(MenuAudio.Cue.PlaySelect, 0.8f, 0f);
            float len = GameSettings.ReducedMotion ? 0.6f : 1.2f;
            GameObject go = gameObject;
            for (int i = 0; i < items.Count; i++)
                if (i != 0) Fade(items[i].Root, 0f, 0.25f).SetDelay(0.05f + 0.02f * i).Link(go);
            titleA.DOFade(0f, 0.25f).SetDelay(0.05f).Link(go);
            titleB.DOFade(0f, 0.25f).SetDelay(0.07f).Link(go);
            cyrTitle.DOFade(0f, 0.25f).SetDelay(0.09f).Link(go);
            stamp.GetComponentsInChildren<Graphic>().ToList().ForEach(g => g.DOFade(0f, 0.25f).SetDelay(0.1f).Link(go));
            rule.GetComponent<Image>().DOFade(0f, 0.25f).Link(go);
            footer.DOFade(0f, 0.25f).Link(go);
            hint.DOFade(0f, 0.25f).Link(go);
            toast.DOFade(0f, 0.2f).Link(go);
            panel.DOFade(0f, 0.6f).SetDelay(0.2f).Link(go);
            items[0].PlayOut(0.4f);
            backdrop.Dive(len);
            audioFx.Dive(len * 0.92f);
            DOVirtual.DelayedCall(0.15f, () => audioFx.Play(MenuAudio.Cue.PlayPing, 0.8f, 0f)).Link(go);
            // The cabin loads once the screen is black (the intro opens on black too). Not loaded in the background: the
            // Editor crashed natively (GPU Resident Drawer job) when a preloaded cabin was activated over the menu (2026-11-29).
            DOVirtual.DelayedCall(len, () => GameFlow.StartGame()).Link(go);
        }

        void AskQuit()
        {
            OpenDialog("OYUNDAN ÇIKILSIN MI?", "Gerçekten mi, yoldaş?", "HAYIR", CloseDialog, "EVET", () =>
            {
                CloseDialog();
                inputLocked = true;
                screen = ScreenId.Leaving;
                audioFx.Dive(0.4f);
                backdrop.FadeOut(0.4f).OnComplete(() =>
                {
                    GameSettings.Save();
                    AudioLevels.Save();
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                });
            });
        }

        // ------------------------------------------------------------------ screen changes (UX §5.1, 5.2)

        void LeaveMain()
        {
            mainReturnIndex = Mathf.Max(0, sel);
            ClearSelection();
            GameObject go = gameObject;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                RectTransform r = items[i].Root;
                r.DOKill();
                r.DOAnchorPosX(80f, 0.16f).SetEase(Ease.InCubic).SetDelay(0.03f * (items.Count - 1 - i)).Link(go);
                Fade(r, 0f, 0.16f).SetDelay(0.03f * (items.Count - 1 - i)).Link(go);
            }
            // the sub-screens' cards sit where the title is: it steps back completely
            foreach (Graphic g in new Graphic[] { titleA, titleB, cyrTitle, footer })
                g.DOFade(0f, 0.2f).Link(go);
            rule.GetComponent<Image>().DOFade(0f, 0.2f).Link(go);
            Fade(stamp, 0f, 0.2f).Link(go);
            toast.DOFade(0f, 0.15f).Link(go);
            panel.rectTransform.DOSizeDelta(new Vector2(1240, 0), 0.25f).SetEase(Ease.OutCubic).Link(go);
            panel.DOColor(MenuColors.Ink.A(0.88f), 0.25f).Link(go);
            backdrop.Push(1.03f, 40f, 0.6f);
            audioFx.Play(MenuAudio.Cue.Page, 0.6f, 0f);
        }

        void BackToMain()
        {
            audioFx.Play(MenuAudio.Cue.Back, 0.6f, 0.03f);
            ClearSelection();
            GameObject go = gameObject;
            if (subRoot != null)
            {
                RectTransform old = subRoot;
                subRoot = null;
                Fade(old, 0f, 0.14f).Link(go).OnComplete(() => Destroy(old.gameObject));
            }
            panel.rectTransform.DOSizeDelta(new Vector2(900, 0), 0.25f).SetEase(Ease.OutCubic).Link(go);
            panel.DOColor(MenuColors.Ink.A(0.55f), 0.25f).Link(go);
            backdrop.Push(1f, 0f, 0.5f);
            foreach (Graphic g in new Graphic[] { titleA, titleB, cyrTitle, footer })
                g.DOFade(1f, 0.25f).Link(go);
            rule.GetComponent<Image>().DOFade(1f, 0.25f).Link(go);
            Fade(stamp, 1f, 0.25f).Link(go);
            for (int i = 0; i < items.Count; i++)
            {
                RectTransform r = items[i].Root;
                r.DOKill();
                r.DOAnchorPosX(120f, 0.22f).SetEase(Ease.OutCubic).SetDelay(0.1f + 0.04f * i).Link(go);
                Fade(r, 1f, 0.22f).SetDelay(0.1f + 0.04f * i).Link(go);
            }
            screen = ScreenId.Main;
            DOVirtual.DelayedCall(0.18f, () => ShowMain(mainReturnIndex)).Link(go);
        }

        RectTransform NewSubRoot(string name)
        {
            subRoot = MenuUI.Node(name, ui);
            MenuUI.Stretch(subRoot);
            subRoot.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
            Fade(subRoot, 1f, 0.24f).SetDelay(0.18f).Link(gameObject);
            subRoot.anchoredPosition = new Vector2(-24f, 0f);
            subRoot.DOAnchorPosX(0f, 0.24f).SetEase(Ease.OutCubic).SetDelay(0.18f).Link(gameObject);
            return subRoot;
        }

        // ------------------------------------------------------------------ settings (UX §2.2, §8)

        void OpenSettings()
        {
            if (screen != ScreenId.Main) return;
            LeaveMain();
            screen = ScreenId.Settings;
            RectTransform root = NewSubRoot("Settings");
            RectTransform card = MenuUI.Place(MenuUI.Node("Card", root), 80, 80, 960, 920);
            MenuUI.Frame(card, MenuColors.Bone.A(0.18f));
            TextMeshProUGUI head = MenuUI.Text(card, config.boldFont, "AYARLAR", 52, MenuColors.Bone, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(head.rectTransform, 80, 30, 400, 64);
            TextMeshProUGUI file = MenuUI.Text(card, config.monoFont, "ДЕЛО № 0417-С / НАСТРОЙКИ", 22, MenuColors.BoneDim, TextAlignmentOptions.TopRight, 4);
            MenuUI.Place(file.rectTransform, 400, 52, 520, 30);

            string[] tabs = { "SES", "GÖRÜNTÜ", "OYNANIŞ" };
            float[] tabX = { 80, 220, 430 };
            tabLabels.Clear();
            for (int i = 0; i < tabs.Length; i++)
            {
                TextMeshProUGUI t = MenuUI.Text(card, config.boldFont, tabs[i], 32, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 6);
                MenuUI.Place(t.rectTransform, tabX[i], 112, 200, 40);
                tabLabels.Add(t);
            }
            qeHint = MenuUI.Text(card, config.crtFont, QeText(), 26, MenuColors.Phosphor.A(0.6f), TextAlignmentOptions.TopRight);
            MenuUI.Place(qeHint.rectTransform, 620, 118, 300, 30);
            hoverTab = -1;
            tabUnderline = MenuUI.Box(card, MenuColors.Red).rectTransform;
            MenuUI.Place(tabUnderline, tabX[0], 154, 60, 3);
            Image hair = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair.rectTransform, 80, 170, 800, 1);
            rowsRoot = MenuUI.Place(MenuUI.Node("Rows", card), 56, 196, 880, 660);
            Image hair2 = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair2.rectTransform, 80, 820, 800, 1);
            resetButton = new MenuButton(card, "SIFIRLA", 80, 842, 200, AskReset) { Audio = audioFx };
            revertButton = new MenuButton(card, "GERİ AL", 480, 842, 190, RevertPending) { Audio = audioFx };
            applyButton = new MenuButton(card, "UYGULA", 690, 842, 190, ApplyPending) { Audio = audioFx };

            modes = GameSettings.Modes();
            stagedMode = Screen.fullScreenMode;
            stagedRes = Mathf.Max(0, SettingsMath.ClosestMode(modes, Screen.width, Screen.height));
            pending = false;
            ShowTab(0, true);
        }

        // the open tab is bright, a tab under the mouse half-way, the others dim
        void PaintTabs()
        {
            for (int i = 0; i < tabLabels.Count; i++)
            {
                Color c = i == tab ? MenuColors.Bone : i == hoverTab ? Color.Lerp(MenuColors.BoneDim, MenuColors.Bone, 0.6f) : MenuColors.BoneDim;
                tabLabels[i].DOColor(c, 0.12f).Link(gameObject);
            }
        }

        /// <summary>The tab label under the mouse (its drawn word, not its whole slot), or -1.</summary>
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

        // a clickable word in a hint line: bright and underlined while the mouse is on it
        string Link(string id, string text) =>
            id == hoverLink ? $"<link={id}><color=#E6DCC3><u>{text}</u></color></link>" : $"<link={id}>{text}</link>";

        string QeText() => Link("prev", "[Q]") + "  SEKME  " + Link("next", "[E]");

        static string LinkAt(TextMeshProUGUI t, Vector2 mp)
        {
            if (t == null || !t.isActiveAndEnabled) return null;
            int i = TMP_TextUtilities.FindIntersectingLink(t, mp, null);
            return i >= 0 && i < t.textInfo.linkCount ? t.textInfo.linkInfo[i].GetLinkID() : null;
        }

        void PrevTab() { if (tab > 0) { ClearSelection(); ShowTab(tab - 1); } }
        void NextTab() { if (tab < 2) { ClearSelection(); ShowTab(tab + 1); } }

        /// <summary>
        /// Mouse on the settings tabs and on the clickable hint words ([Q]/[E], Q/E SEKME, ESC GERİ): hover lights them,
        /// a left click acts like the key. True when the click was used here.
        /// </summary>
        bool PointerOnTabsAndHints(Vector2 mp, bool click)
        {
            bool settings = screen == ScreenId.Settings && dialog == null;
            int ht = settings ? TabAt(mp) : -1;
            if (ht != hoverTab)
            {
                hoverTab = ht;
                if (settings) PaintTabs();
                if (ht >= 0 && ht != tab) audioFx.Play(MenuAudio.Cue.Hover, 0.35f, 0.06f);
            }
            string hl = dialog != null ? null : (settings ? LinkAt(qeHint, mp) : null) ?? LinkAt(hint, mp);
            if (hl != hoverLink)
            {
                hoverLink = hl;
                if (qeHint != null) qeHint.text = QeText();
                UpdateHint();
                if (hl != null) audioFx.Play(MenuAudio.Cue.Hover, 0.35f, 0.06f);
            }
            if (!click) return false;
            if (ht >= 0)
            {
                if (ht != tab) { ClearSelection(); ShowTab(ht); }
                return true;
            }
            switch (hl)
            {
                case "prev": if (settings) PrevTab(); return true;
                case "next": if (settings) NextTab(); return true;
                case "back":
                    hoverLink = null;
                    Back();
                    UpdateHint();
                    return true;
            }
            return false;
        }

        void ShowTab(int t, bool first = false)
        {
            if (!first && t == tab) return;
            tab = t;
            PaintTabs();
            TextMeshProUGUI lab = tabLabels[t];
            lab.ForceMeshUpdate();
            float w = Mathf.Max(40f, lab.preferredWidth);
            tabUnderline.DOAnchorPosX(lab.rectTransform.anchoredPosition.x, first ? 0f : 0.22f).SetEase(Ease.OutCubic).Link(gameObject);
            tabUnderline.DOSizeDelta(new Vector2(w, 3f), first ? 0f : 0.22f).SetEase(Ease.OutCubic).Link(gameObject);
            if (!first) audioFx.Play(MenuAudio.Cue.Tab, 0.5f, 0.05f);

            foreach (Transform c in rowsRoot) Destroy(c.gameObject);
            rows.Clear();
            subtitlePreview = null;
            switch (t)
            {
                case 0: BuildSoundRows(); break;
                case 1: BuildDisplayRows(); break;
                default: BuildPlayRows(); break;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                SettingRow r = rows[i];
                r.Audio = audioFx;
                MenuUI.Place(r.Root, 0, i * 68, 880, 60);
                CanvasGroup g = r.Root.gameObject.AddComponent<CanvasGroup>();
                g.alpha = 0f;
                g.DOFade(1f, 0.15f).SetDelay(0.08f + 0.025f * i).Link(r.Root.gameObject);
                r.Root.anchoredPosition += new Vector2(12f, 0f);
                r.Root.DOAnchorPosX(0f, 0.15f).SetDelay(0.08f + 0.025f * i).SetEase(Ease.OutQuad).Link(r.Root.gameObject);
            }
            focus = new List<MenuFocusable>(rows) { resetButton, revertButton, applyButton };
            UpdatePendingButtons();
            sel = -1;
            Select(0, true);
            UpdateHint();
        }

        static string Pct(float v) => "%" + SettingsMath.Percent(v);

        void BuildSoundRows()
        {
            rows.Add(new SliderRow(rowsRoot, "ANA SES", 0f, 1f, () => GameSettings.MasterVolume, v => GameSettings.MasterVolume = v, Pct));
            rows.Add(new SliderRow(rowsRoot, "EFEKT SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Sfx), v => AudioLevels.Set(AudioChannel.Sfx, v), Pct));
            rows.Add(new SliderRow(rowsRoot, "MÜZİK SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Music), v => AudioLevels.Set(AudioChannel.Music, v), Pct));
            rows.Add(new SliderRow(rowsRoot, "KONUŞMA SESİ", 0f, 1f, () => AudioLevels.Get(AudioChannel.Voice), v => AudioLevels.Set(AudioChannel.Voice, v), Pct));
            TextMeshProUGUI note = MenuUI.Text(rowsRoot, config.crtFont, "> KABİNDEKİ SES VANALARI DA AYNI DÜZEYLERİ ÇEVİRİR.", 26, MenuColors.Phosphor.A(0.6f));
            MenuUI.Place(note.rectTransform, 24, 4 * 68 + 20, 860, 30);
        }

        void BuildDisplayRows()
        {
            var win = new StepperRow(rowsRoot, "PENCERE MODU", () => WindowModes.Length, i => WindowNames[i],
                () => Mathf.Max(0, Array.IndexOf(WindowModes, stagedMode)), i => { stagedMode = WindowModes[i]; MarkPending(); });
            var res = new StepperRow(rowsRoot, "ÇÖZÜNÜRLÜK", () => modes.Count, i => modes[i].ToString(),
                () => stagedRes, i => { stagedRes = i; MarkPending(); });
            var vsync = new ToggleRow(rowsRoot, "DİKEY SENKRON", () => GameSettings.VSync, v => { GameSettings.VSync = v; RefreshRows(); });
            var cap = new StepperRow(rowsRoot, "KARE SINIRI", () => SettingsMath.FrameCaps.Length,
                i => SettingsMath.FrameCaps[i] == 0 ? "SINIRSIZ" : SettingsMath.FrameCaps[i] + " FPS",
                () => SettingsMath.FrameCapIndex(GameSettings.FrameCap), i => GameSettings.FrameCap = SettingsMath.FrameCaps[i])
            { IsDisabled = () => GameSettings.VSync, DisabledText = "DİKEY SENKRON AÇIK" };
            var quality = new StepperRow(rowsRoot, "GRAFİK KALİTESİ", () => QualitySettings.names.Length, QualityName,
                () => GameSettings.Quality, i => GameSettings.Quality = i);
            var bright = new SliderRow(rowsRoot, "PARLAKLIK", SettingsMath.MinBrightness, SettingsMath.MaxBrightness,
                () => GameSettings.Brightness, v => GameSettings.Brightness = v, v => "%" + Mathf.RoundToInt((v + 1f) * 50f));
            rows.AddRange(new SettingRow[] { win, res, vsync, cap, quality, bright });
            // calibration strip: three swatches, the darkest should be barely visible
            RectTransform strip = MenuUI.Place(MenuUI.Node("Calibration", rowsRoot), 24, 6 * 68 + 18, 860, 40);
            string[] words = { "zor görünür", "görünür", "net" };
            float[] greys = { 0.035f, 0.08f, 0.16f };
            for (int i = 0; i < 3; i++)
            {
                Image sw = MenuUI.Box(strip, new Color(greys[i], greys[i], greys[i], 1f));
                MenuUI.Place(sw.rectTransform, 420 + i * 150, 4, 34, 28);
                TextMeshProUGUI w = MenuUI.Text(strip, config.crtFont, words[i], 24, MenuColors.Phosphor.A(0.6f));
                MenuUI.Place(w.rectTransform, 462 + i * 150, 4, 110, 28);
            }
        }

        static string QualityName(int i)
        {
            string n = QualitySettings.names[i];
            if (n.IndexOf("mobile", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("low", StringComparison.OrdinalIgnoreCase) >= 0) return "DÜŞÜK";
            if (n.IndexOf("pc", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("high", StringComparison.OrdinalIgnoreCase) >= 0) return "YÜKSEK";
            return n.ToUpperInvariant();
        }

        void BuildPlayRows()
        {
            rows.Add(new SliderRow(rowsRoot, "FARE HASSASİYETİ", SettingsMath.MinSensitivity, SettingsMath.MaxSensitivity,
                () => GameSettings.MouseSensitivity, v => GameSettings.MouseSensitivity = v, v => v.ToString("0.0") + "×", 28f));
            rows.Add(new ToggleRow(rowsRoot, "Y EKSENİNİ TERS ÇEVİR", () => GameSettings.InvertY, v => GameSettings.InvertY = v));
            rows.Add(new SliderRow(rowsRoot, "GÖRÜŞ ALANI", SettingsMath.MinFov, SettingsMath.MaxFov,
                () => GameSettings.FieldOfView, v => GameSettings.FieldOfView = v, v => Mathf.RoundToInt(v) + "°", 40f));
            rows.Add(new SliderRow(rowsRoot, "KAMERA SARSINTISI", 0f, 1f, () => GameSettings.CameraShake, v => GameSettings.CameraShake = v, Pct));
            rows.Add(new StepperRow(rowsRoot, "ALTYAZI BOYUTU", () => SubtitleSizes.Length, i => SubtitleNames[i],
                () => NearestSubtitle(), i => { GameSettings.SubtitleScale = SubtitleSizes[i]; UpdateSubtitlePreview(); }));
            rows.Add(new ToggleRow(rowsRoot, "TEHLİKE İŞARETLERİ", () => GameSettings.DangerMarkers, v => GameSettings.DangerMarkers = v));
            rows.Add(new ToggleRow(rowsRoot, "HAREKETİ AZALT", () => GameSettings.ReducedMotion, v => GameSettings.ReducedMotion = v));
            subtitlePreview = MenuUI.Text(rowsRoot, config.bodyFont, "Derinde ve sessiz kalın, yoldaşlar.", 30, MenuColors.Bone, TextAlignmentOptions.Center);
            MenuUI.Place(subtitlePreview.rectTransform, 0, 7 * 68 + 14, 880, 60);
            subtitlePreview.outlineWidth = 0.18f;
            subtitlePreview.outlineColor = new Color32(0, 0, 0, 220);
            UpdateSubtitlePreview();
        }

        static int NearestSubtitle()
        {
            float s = GameSettings.SubtitleScale;
            int best = 1;
            for (int i = 0; i < SubtitleSizes.Length; i++)
                if (Mathf.Abs(SubtitleSizes[i] - s) < Mathf.Abs(SubtitleSizes[best] - s)) best = i;
            return best;
        }

        void UpdateSubtitlePreview()
        {
            if (subtitlePreview == null) return;
            subtitlePreview.DOKill();
            DOTween.To(() => subtitlePreview.fontSize, v => subtitlePreview.fontSize = v, 30f * GameSettings.SubtitleScale, 0.15f)
                .SetEase(Ease.OutQuad).Link(subtitlePreview.gameObject);
        }

        void RefreshRows()
        {
            foreach (SettingRow r in rows) r.Refresh();
        }

        void MarkPending()
        {
            SettingsMath.Mode m = modes[Mathf.Clamp(stagedRes, 0, modes.Count - 1)];
            pending = stagedMode != Screen.fullScreenMode || m.w != Screen.width || m.h != Screen.height;
            UpdatePendingButtons();
        }

        void UpdatePendingButtons()
        {
            if (revertButton == null) return;
            revertButton.SetEnabled(pending);
            applyButton.SetEnabled(pending);
            if (tab == 1 && rows.Count >= 2)
            {
                rows[0].SetPending(pending && stagedMode != Screen.fullScreenMode);
                SettingsMath.Mode m = modes[Mathf.Clamp(stagedRes, 0, modes.Count - 1)];
                rows[1].SetPending(pending && (m.w != Screen.width || m.h != Screen.height));
            }
        }

        void RevertPending()
        {
            stagedMode = Screen.fullScreenMode;
            stagedRes = Mathf.Max(0, SettingsMath.ClosestMode(modes, Screen.width, Screen.height));
            pending = false;
            RefreshRows();
            UpdatePendingButtons();
        }

        void ApplyPending()
        {
            if (!pending) return;
            FullScreenMode oldMode = Screen.fullScreenMode;
            int oldW = Screen.width, oldH = Screen.height;
            SettingsMath.Mode m = modes[Mathf.Clamp(stagedRes, 0, modes.Count - 1)];
            GameSettings.ApplyDisplay(stagedMode, m.w, m.h);
            pending = false;
            UpdatePendingButtons();
            float left = 15f;
            int lastSecond = 15;
            Tween countdown = null;
            OpenDialog("GÖRÜNTÜ AYARLARI KORUNSUN MU?", "15 sn içinde geri alınacak", "GERİ AL", () =>
            {
                countdown?.Kill();
                Revert();
            }, "KORU", () =>
            {
                countdown?.Kill();
                CloseDialog();
                GameSettings.Save();
            });
            MenuDialog d = dialog;
            countdown = DOTween.To(() => left, v =>
            {
                left = v;
                int s = Mathf.CeilToInt(v);
                if (s != lastSecond)
                {
                    lastSecond = s;
                    audioFx.Play(MenuAudio.Cue.Countdown, s <= 3 ? 0.6f : 0.4f, 0f);
                    d.Sub.text = s + " sn içinde geri alınacak";
                    d.Sub.color = s <= 3 ? MenuColors.RedHot : MenuColors.Phosphor.A(0.85f);
                }
            }, 0f, 15f).SetEase(Ease.Linear).Link(gameObject).OnComplete(Revert);

            void Revert()
            {
                GameSettings.ApplyDisplay(oldMode, oldW, oldH);
                CloseDialog();
                stagedMode = oldMode;
                stagedRes = Mathf.Max(0, SettingsMath.ClosestMode(modes, oldW, oldH));
                RefreshRows();
                UpdatePendingButtons();
            }
        }

        void AskReset()
        {
            string[] names = { "SES", "GÖRÜNTÜ", "OYNANIŞ" };
            OpenDialog(names[tab] + " AYARLARI SIFIRLANSIN MI?", "Varsayılan değerlere dönülür", "HAYIR", CloseDialog, "EVET", () =>
            {
                CloseDialog();
                GameSettings.ResetGroup(tab);
                if (tab == 1) RevertPending();
                RefreshRows();
                UpdateSubtitlePreview();
            });
        }

        void LeaveSettings()
        {
            if (pending)
            {
                OpenDialog("UYGULANMAMIŞ GÖRÜNTÜ AYARLARI VAR", "Uygulansın mı?", "VAZGEÇ", () =>
                {
                    CloseDialog();
                    RevertPending();
                    GameSettings.Save();
                    BackToMain();
                }, "UYGULA", () =>
                {
                    CloseDialog();
                    ApplyPending();
                });
                return;
            }
            GameSettings.Save();
            AudioLevels.Save();
            BackToMain();
        }

        // ------------------------------------------------------------------ credits (UX §2.3)

        void OpenCredits()
        {
            if (screen != ScreenId.Main) return;
            LeaveMain();
            screen = ScreenId.Credits;
            RectTransform root = NewSubRoot("Credits");
            RectTransform card = MenuUI.Place(MenuUI.Node("Dossier", root), 120, 110, 860, 860);
            Image bg = MenuUI.Box(card, MenuColors.Paper.A(0.92f));
            MenuUI.Stretch(bg.rectTransform);
            MenuUI.Frame(card, MenuColors.Bone.A(0.18f));
            GameObject go = gameObject;

            TextMeshProUGUI h1 = MenuUI.Text(card, config.monoFont, "ДЕЛО № 0417-С · ЛИЧНЫЙ СОСТАВ", 24, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(h1.rectTransform, 40, 40, 700, 30);
            TextMeshProUGUI h2 = MenuUI.Text(card, config.bodyFont, "DOSYA 0417-S · PERSONEL", 22, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(h2.rectTransform, 40, 74, 700, 28);

            RectTransform cstamp = MenuUI.Place(MenuUI.Node("Stamp", card), 520, 26, 300, 52);
            MenuUI.Frame(cstamp, MenuColors.Red.A(0.85f), 2f);
            TextMeshProUGUI cst = MenuUI.Text(cstamp, config.monoFont, "СОВЕРШЕННО\nСЕКРЕТНО", 22, MenuColors.Red.A(0.9f), TextAlignmentOptions.Center, 6);
            MenuUI.Stretch(cst.rectTransform);
            cst.lineSpacing = -20f;
            cstamp.pivot = new Vector2(0.5f, 0.5f);
            cstamp.anchoredPosition += new Vector2(150, -26);
            cstamp.localEulerAngles = new Vector3(0, 0, -7f);
            cstamp.localScale = Vector3.zero;
            DOTween.Sequence().Link(go).AppendInterval(0.45f)
                .AppendCallback(() => audioFx.Play(MenuAudio.Cue.Stamp, 0.7f))
                .Append(cstamp.DOScale(1f, 0.16f).From(Vector3.one * 1.5f).SetEase(Ease.OutBack, 1.5f));

            TextMeshProUGUI teamHead = MenuUI.Text(card, config.boldFont, "GELİŞTİRME EKİBİ", 30, MenuColors.Red, TextAlignmentOptions.TopLeft, 8);
            MenuUI.Place(teamHead.rectTransform, 40, 140, 600, 40);
            for (int i = 0; i < config.team.Length; i++)
            {
                TextMeshProUGUI n = MenuUI.Text(card, config.itemFont, config.team[i], 44, MenuColors.Bone, TextAlignmentOptions.TopLeft, 2);
                MenuUI.Place(n.rectTransform, 40, 190 + 60 * i, 700, 56);
                n.ForceMeshUpdate();
                // the names start blacked out, like the intro's dossier, and are uncovered one by one
                Image bar = MenuUI.Box(card, Color.black);
                MenuUI.Place(bar.rectTransform, 36, 196 + 60 * i, n.preferredWidth + 12, 44);
                bar.rectTransform.pivot = new Vector2(1f, 0.5f);
                bar.rectTransform.anchoredPosition += new Vector2(n.preferredWidth + 12, -22);
                bar.rectTransform.DOScaleX(0f, 0.35f).SetEase(Ease.InOutCubic).SetDelay(0.6f + 0.22f * i).Link(go)
                    .OnStart(() => audioFx.Play(MenuAudio.Cue.Page, 0.35f, 0.05f));
            }
            float y = 190 + 60 * config.team.Length + 30;
            Image hair = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair.rectTransform, 40, y, 780, 1);
            y += 30;
            // Special thanks (user, 2026-11-29: in place of the third-party list)
            TextMeshProUGUI tp = MenuUI.Text(card, config.boldFont, "ÖZEL TEŞEKKÜRLER", 30, MenuColors.Red, TextAlignmentOptions.TopLeft, 8);
            MenuUI.Place(tp.rectTransform, 40, y, 600, 40);
            y += 48;
            for (int i = 0; i < config.specialThanks.Length; i++)
            {
                TextMeshProUGUI p = MenuUI.Text(card, config.itemFont, config.specialThanks[i], 34, MenuColors.Bone, TextAlignmentOptions.TopLeft, 2);
                MenuUI.Place(p.rectTransform, 40, y + 44 * i, 700, 42);
            }
            y += 44 * config.specialThanks.Length + 26;
            TextMeshProUGUI fh = MenuUI.Text(card, config.boldFont, "YAZI TİPLERİ (SIL Open Font License 1.1)", 26, MenuColors.Bone, TextAlignmentOptions.TopLeft, 2);
            MenuUI.Place(fh.rectTransform, 40, y, 780, 34);
            y += 40;
            TextMeshProUGUI fl = MenuUI.Text(card, config.monoFont, string.Join(" · ", config.fonts), 22, MenuColors.BoneDim);
            fl.textWrappingMode = TextWrappingModes.Normal;
            MenuUI.Place(fl.rectTransform, 40, y, 780, 60);
            TextMeshProUGUI note = MenuUI.Text(card, config.handFont, "Oynadığın için teşekkürler, yoldaş.", 40, MenuColors.Red.A(0.9f));
            MenuUI.Place(note.rectTransform, 300, 780, 560, 50);
            note.rectTransform.localEulerAngles = new Vector3(0, 0, -3f);
            note.alpha = 0f;
            note.DOFade(0.9f, 0.6f).SetDelay(1.4f).Link(go);

            var back = new MenuButton(root, "GERİ", 120, 990, 180, BackToMain) { Audio = audioFx };
            focus = new List<MenuFocusable> { back };
            sel = -1;
            DOVirtual.DelayedCall(0.2f, () => { if (screen == ScreenId.Credits) Select(0, true); }).Link(go);
            UpdateHint();
        }

        // ------------------------------------------------------------------ dialogs

        void OpenDialog(string title, string sub, string safe, Action onSafe, string other, Action onOther)
        {
            if (dialog != null) CloseDialog();
            ClearSelection();
            dialog = new MenuDialog(canvasRt, title, sub, safe, onSafe, other, onOther, audioFx) { OnCancel = onSafe };
            MoveOverlaysOnTop();
            focus = dialog.Buttons;
            sel = -1;
            Select(0, true);
        }

        void CloseDialog()
        {
            if (dialog == null) return;
            dialog.Close(audioFx);
            dialog = null;
            ClearSelection();
            switch (screen)
            {
                case ScreenId.Main: focus = new List<MenuFocusable>(items); Select(3, true); break;
                case ScreenId.Settings: focus = new List<MenuFocusable>(rows) { resetButton, revertButton, applyButton }; Select(0, true); break;
                case ScreenId.Credits: break;
            }
        }

        // ------------------------------------------------------------------ selection and input (UX §3)

        void Select(int i, bool instant = false)
        {
            if (focus.Count == 0) return;
            i = Mathf.Clamp(i, 0, focus.Count - 1);
            if (i == sel && focus[i].Selected) return;
            if (sel >= 0 && sel < focus.Count) focus[sel].SetSelected(false, instant);
            sel = i;
            focus[sel].SetSelected(true, instant);
        }

        void ClearSelection()
        {
            if (sel >= 0 && sel < focus.Count) focus[sel].SetSelected(false);
            sel = -1;
        }

        void Move(int dir)
        {
            if (focus.Count == 0) return;
            int start = sel < 0 ? (dir > 0 ? -1 : focus.Count) : sel;
            for (int n = 1; n <= focus.Count; n++)
            {
                int j = start + dir * n;
                if (j < 0 || j >= focus.Count) break;   // no wrap: the end of a list stops
                if (focus[j].Enabled) { Select(j); return; }
            }
        }

        void Update()
        {
            if (config == null) return;
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad pad = Gamepad.current;

            if (screen == ScreenId.Boot)
            {
                bool any = (kb != null && kb.anyKey.wasPressedThisFrame) ||
                           (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)) ||
                           (pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame));
                if (any) SkipBoot();
                return;
            }
            if (inputLocked) return;

            // devices: the last one used decides the hints and the cursor
            bool padUsed = pad != null && (pad.wasUpdatedThisFrame && (pad.leftStick.ReadValue().sqrMagnitude > 0.25f || pad.dpad.ReadValue().sqrMagnitude > 0.25f ||
                           pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame));
            Vector2 mp = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            bool mouseMoved = mouse != null && (mp - lastMouse).sqrMagnitude > 4f;
            lastMouse = mp;
            if (padUsed && !lastPad) { lastPad = true; Cursor.visible = false; backdrop.ParallaxEnabled = false; UpdateHint(); }
            if ((mouseMoved || (mouse != null && mouse.leftButton.wasPressedThisFrame)) && lastPad) { lastPad = false; Cursor.visible = true; backdrop.ParallaxEnabled = true; UpdateHint(); }

            // mouse: hover moves the shared selection, click presses, drag moves sliders
            if (mouse != null && !lastPad)
            {
                if (mouseMoved && dragging == null)
                    for (int i = 0; i < focus.Count; i++)
                        if (focus[i].Enabled && focus[i].Contains(mp, null)) { if (i != sel) Select(i); break; }
                bool usedClick = dragging == null && PointerOnTabsAndHints(mp, mouse.leftButton.wasPressedThisFrame);
                if (mouse.leftButton.wasPressedThisFrame && !usedClick)
                {
                    for (int i = 0; i < focus.Count; i++)
                    {
                        if (!focus[i].Contains(mp, null)) continue;
                        Select(i);
                        if (focus[i] is StepperRow st && st.ClickArrow(mp, null)) break;
                        if (focus[i].Draggable) { dragging = focus[i]; dragging.Drag(mp, null); }
                        else focus[i].Press();
                        break;
                    }
                }
                if (dragging != null)
                {
                    if (mouse.leftButton.isPressed) dragging.Drag(mp, null);
                    else dragging = null;
                }
                if (mouse.rightButton.wasPressedThisFrame) Back();
            }

            // keyboard and gamepad
            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) ||
                           (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool back = (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (confirm && sel >= 0 && sel < focus.Count) focus[sel].Press();
            if (back) Back();
            if (screen == ScreenId.Settings && dialog == null)
            {
                bool prevTab = (kb != null && kb.qKey.wasPressedThisFrame) || (pad != null && pad.leftShoulder.wasPressedThisFrame);
                bool nextTab = (kb != null && kb.eKey.wasPressedThisFrame) || (pad != null && pad.rightShoulder.wasPressedThisFrame);
                if (prevTab) PrevTab();
                if (nextTab) NextTab();
                if (pad != null && pad.buttonNorth.wasPressedThisFrame && pending) ApplyPending();
            }

            Vector2 stick = pad != null ? pad.leftStick.ReadValue() + pad.dpad.ReadValue() : Vector2.zero;
            int v = 0, h = 0;
            if (kb != null)
            {
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) v = -1;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) v = 1;
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) h = -1;
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) h = 1;
            }
            if (v == 0 && Mathf.Abs(stick.y) > 0.5f) v = stick.y > 0 ? -1 : 1;
            if (h == 0 && Mathf.Abs(stick.x) > 0.5f) h = stick.x > 0 ? 1 : -1;
            HandleDirections(v, h);
        }

        void HandleDirections(int v, int h)
        {
            int dir = v != 0 ? v : h;
            bool horizontal = v == 0 && h != 0;
            float now = Time.unscaledTime;
            if (dir == 0) { heldDir = 0; return; }
            bool fresh = dir != heldDir || horizontal != heldHorizontal;
            if (fresh)
            {
                heldDir = dir;
                heldHorizontal = horizontal;
                heldSince = now;
                heldNext = now + 0.35f;
            }
            else if (now < heldNext) return;
            else heldNext = now + (horizontal && now - heldSince > 0.4f ? 0.06f : 0.12f);

            if (!horizontal) { Move(dir); return; }
            if (sel < 0 || sel >= focus.Count) return;
            MenuFocusable f = focus[sel];
            if (f is MenuButton)
            {
                // buttons side by side: left/right moves between them
                int j = sel + dir;
                while (j >= 0 && j < focus.Count && focus[j] is MenuButton && !focus[j].Enabled) j += dir;
                if (j >= 0 && j < focus.Count && focus[j] is MenuButton) Select(j);
                return;
            }
            f.Adjust(dir, !fresh);
        }

        void Back()
        {
            if (dialog != null) { dialog.OnCancel?.Invoke(); return; }
            switch (screen)
            {
                case ScreenId.Main:
                    if (sel != 3) Select(3);   // Esc moves to ÇIKIŞ, it does not quit (UX §3)
                    else AskQuit();
                    break;
                case ScreenId.Settings: LeaveSettings(); break;
                case ScreenId.Credits: BackToMain(); break;
            }
        }

        void UpdateHint()
        {
            if (hint == null) return;
            string s = screen switch
            {
                ScreenId.Settings => lastPad ? "←→ DEĞİŞTİR   LB/RB SEKME   B GERİ"
                    : "←→ DEĞİŞTİR   " + Link("prev", "Q") + "/" + Link("next", "E") + " SEKME   " + Link("back", "ESC GERİ"),
                ScreenId.Credits => lastPad ? "B GERİ" : Link("back", "ESC GERİ"),
                _ => lastPad ? "↑↓ SEÇ   A ONAYLA   B GERİ" : "↑↓ SEÇ   ENTER ONAYLA   ESC GERİ",
            };
            hint.text = s;
        }

        // ------------------------------------------------------------------ small helpers

        static CanvasGroup Group(RectTransform rt)
        {
            CanvasGroup g = rt.GetComponent<CanvasGroup>();
            if (g == null) g = rt.gameObject.AddComponent<CanvasGroup>();
            g.blocksRaycasts = false;
            return g;
        }

        static void SetAlpha(RectTransform rt, float a) => Group(rt).alpha = a;
        static Tween Fade(RectTransform rt, float a, float d) => Group(rt).DOFade(a, d).SetUpdate(true).SetLink(rt.gameObject);
    }

    static class ListExt
    {
        public static List<T> ToList<T>(this T[] a) => new List<T>(a);
    }
}
