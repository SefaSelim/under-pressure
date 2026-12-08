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
    /// opens the crew lobby (<see cref="LobbyPanel"/>; MAIN_GDD › Steam sürümü › Lobi ve bağlantı,
    /// Docs/MainMenu/LOBBY_SPEC.md); when its countdown ends the menu dives into the submarine's lit windows while the
    /// network loads the game scene for the whole crew. A Steam invite opens the lobby in its joining state.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour, ILobbyHost
    {
        public MainMenuConfig config;

        enum ScreenId { Boot, Main, Settings, Credits, Lobby, Leaving }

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

        // lobby (Docs/MainMenu/LOBBY_SPEC.md)
        LobbyPanel lobby;
        RectTransform lobbyRoot;   // kept apart from subRoot: Settings opens over it and comes back to it
        bool settingsFromLobby;

        // top-left back arrow on every sub-page (Settings, Credits, Lobby): the mouse's twin of Esc / B
        RectTransform backArrow, backChevron;
        Image backFill;
        readonly List<Image> backFrame = new List<Image>();
        bool backShown, backHover;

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

            Multiplayer.SteamLobby.JoinStarted += OnJoinStarted;

            // Started by Steam from a friend's invite (or a join already under way): no boot, the lobby opens in its
            // joining state (LOBBY_SPEC §7); a game already running is joined from there with the dive.
            bool invite = Multiplayer.UPNetworkManager.Connecting || GameFlow.PendingInviteLobby != 0 ||
                          (Multiplayer.SteamBootstrap.Ready && Multiplayer.SteamLobby.LaunchedFromInvite && !GameFlow.CameFromMenu);
            if (invite)
            {
                GameFlow.TakeReturnReason();
                SkipToMain();
                OpenLobby(true);
                return;
            }
            RunBoot();
        }

        void OnDestroy()
        {
            Multiplayer.SteamLobby.JoinStarted -= OnJoinStarted;
            lobby?.Dispose();
            lobby = null;
        }

        // A friend's invite accepted while on the menu: the lobby shows BAĞLANILIYOR… (the join runs in SteamLobby).
        void OnJoinStarted()
        {
            if (lobby != null || screen == ScreenId.Leaving) return;   // an open lobby switches to its joining card itself
            if (screen == ScreenId.Boot) SkipToMain();
            OpenLobby(true);
        }

        // The boot's end state at once (the invite path skips the boot).
        void SkipToMain()
        {
            boot?.Kill();
            backdrop.CompleteBoot();
            audioFx.StartBed(1f);
            Letters(titleA, 999f, 0);
            Letters(titleB, 999f, 0);
            cyrTitle.maxVisibleCharacters = 99999;
            footer.alpha = 1f;
            hint.alpha = 1f;
            screen = ScreenId.Main;
            inputLocked = false;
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
            BuildBackArrow();
        }

        // A small framed "‹ GERİ" button at the top left, in MenuButton's look (bone frame, red fill when hovered). It
        // is not in the keyboard/gamepad selection: Esc / B already go back and the hint line says so.
        void BuildBackArrow()
        {
            backArrow = MenuUI.Place(MenuUI.Node("BackArrow", ui), 24, 18, 150, 48);
            backFill = MenuUI.Box(backArrow, MenuColors.Red.A(0f));
            MenuUI.Stretch(backFill.rectTransform);
            MenuUI.Frame(backArrow, MenuColors.Bone.A(0.3f));
            foreach (Image f in backArrow.GetComponentsInChildren<Image>())
                if (f != backFill) backFrame.Add(f);

            // the chevron is two bars from one tip (no glyph needed from the fonts)
            backChevron = MenuUI.Node("Chevron", backArrow);
            backChevron.anchorMin = backChevron.anchorMax = new Vector2(0f, 0.5f);
            backChevron.sizeDelta = Vector2.zero;
            backChevron.anchoredPosition = new Vector2(24f, 0f);
            foreach (float a in new[] { 42f, -42f })
            {
                RectTransform bar = MenuUI.Box(backChevron, MenuColors.Bone).rectTransform;
                bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0.5f);
                bar.pivot = new Vector2(0f, 0.5f);
                bar.sizeDelta = new Vector2(15f, 3f);
                bar.anchoredPosition = Vector2.zero;
                bar.localEulerAngles = new Vector3(0f, 0f, a);
            }

            TextMeshProUGUI t = MenuUI.Text(backArrow, config.itemFont, "GERİ", 28, MenuColors.Bone, TextAlignmentOptions.Left, 3);
            MenuUI.Stretch(t.rectTransform);
            t.rectTransform.offsetMin = new Vector2(50f, 0f);
            backArrow.pivot = new Vector2(0.5f, 0.5f);
            backArrow.anchoredPosition += new Vector2(75f, -24f);
            SetAlpha(backArrow, 0f);
        }

        bool BackArrowWanted()
        {
            if (dialog != null || backArrow == null) return false;
            return screen switch
            {
                ScreenId.Settings or ScreenId.Credits => true,
                ScreenId.Lobby => lobby != null && !lobby.ArrowHidden,
                _ => false,
            };
        }

        void UpdateBackArrow()
        {
            bool want = BackArrowWanted();
            if (want == backShown) return;
            backShown = want;
            if (want) backArrow.SetAsLastSibling();
            else SetBackHover(false);
            Group(backArrow).DOKill();
            Fade(backArrow, want ? 1f : 0f, want ? 0.22f : 0.12f);
        }

        void SetBackHover(bool on)
        {
            if (on == backHover) return;
            backHover = on;
            GameObject g = backArrow.gameObject;
            backFill.DOKill();
            backFill.DOFade(on ? 0.85f : 0f, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true).Link(g);
            foreach (Image f in backFrame) { f.DOKill(); f.DOColor(MenuColors.Bone.A(on ? 1f : 0.3f), 0.12f).SetUpdate(true).Link(g); }
            if (!GameSettings.ReducedMotion)
            {
                backChevron.DOKill();
                backChevron.DOAnchorPosX(on ? 18f : 24f, 0.14f).SetEase(Ease.OutCubic).SetUpdate(true).Link(g);
            }
            if (on) audioFx.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
        }

        void PressBackArrow()
        {
            backArrow.DOKill();
            backArrow.localScale = Vector3.one * 0.94f;
            backArrow.DOScale(1f, 0.14f).SetEase(Ease.OutBack).SetUpdate(true).Link(backArrow.gameObject);
            audioFx.Play(MenuAudio.Cue.Select, 0.7f, 0.03f);
            if (screen == ScreenId.Lobby && lobby != null) lobby.BackFromArrow();   // straight to "leave?", no AYRIL step
            else Back();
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
            ShowToast(msg);
        }

        /// <summary>The Main toast line with any text (the lobby's failures: room not made, join failed).</summary>
        void ShowToast(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            DOTween.Kill(toast);
            toast.DOKill();
            toast.text = msg;
            toast.maxVisibleCharacters = 0;
            int typed = 0;
            DOTween.Sequence().SetUpdate(true).SetLink(toast.gameObject).SetTarget(toast)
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

        // OYNA opens the crew lobby as its host (no scene load; LOBBY_SPEC: OYNA no longer dives).
        void OnPlay()
        {
            if (screen != ScreenId.Main) return;
            if (!GameFlow.OpenLobbyAsHost())
            {
                audioFx.Play(MenuAudio.Cue.Denied, 0.4f);
                string why = Multiplayer.SteamLobby.LastError;
                ShowToast("! ODA KURULAMADI" + (string.IsNullOrEmpty(why) ? "" : ": " + why.ToUpper(new System.Globalization.CultureInfo("tr-TR"))));
                return;
            }
            OpenLobby(false);
        }

        /// <summary>
        /// The dive (UX §6, LOBBY_SPEC §7), now played when the lobby countdown ends (or a late joiner's game runs): the
        /// card fades, the picture dives into the lit windows, the bed sinks. No scene is loaded here: the host's network
        /// scene change (Mirror ServerChangeScene) loads the game scene for everyone and replaces the menu, also if it
        /// arrives before the dive has ended.
        /// </summary>
        void PlayDive()
        {
            if (screen == ScreenId.Leaving) return;
            if (dialog != null) CloseDialog();
            if (screen == ScreenId.Settings && subRoot != null)
            {
                Destroy(subRoot.gameObject);
                subRoot = null;
                if (lobbyRoot != null) SetAlpha(lobbyRoot, 1f);
            }
            ClearSelection();
            screen = ScreenId.Leaving;
            inputLocked = true;
            audioFx.Play(MenuAudio.Cue.PlaySelect, 0.8f, 0f);
            float len = GameSettings.ReducedMotion ? 0.6f : 1.2f;
            GameObject go = gameObject;
            lobby?.PlayDive();
            hint.DOFade(0f, 0.25f).Link(go);
            toast.DOFade(0f, 0.2f).Link(go);
            panel.DOFade(0f, 0.6f).SetDelay(0.2f).Link(go);
            backdrop.Dive(len);
            audioFx.Dive(len * 0.92f);
            DOVirtual.DelayedCall(0.15f, () => audioFx.Play(MenuAudio.Cue.PlayPing, 0.8f, 0f)).Link(go);
        }

        // ------------------------------------------------------------------ lobby (LOBBY_SPEC)

        /// <summary>Opens the lobby page: from Main with the sub-page transition, or over an open sub-page (an invite).</summary>
        void OpenLobby(bool joining)
        {
            if (lobby != null) return;
            if (dialog != null) CloseDialog();
            if (screen == ScreenId.Main) LeaveMain();
            else if (subRoot != null)
            {
                RectTransform old = subRoot;
                subRoot = null;
                Fade(old, 0f, 0.14f).Link(gameObject).OnComplete(() => Destroy(old.gameObject));
                ClearSelection();
            }
            settingsFromLobby = false;
            screen = ScreenId.Lobby;
            inputLocked = false;
            lobbyRoot = NewSubRoot("Lobby");
            subRoot = null;
            if (GameSettings.ReducedMotion)
            {
                DOTween.Kill(lobbyRoot);
                lobbyRoot.anchoredPosition = Vector2.zero;
            }
            lobby = new LobbyPanel(lobbyRoot, config, audioFx, backdrop, this, joining, transform);
            focus = lobby.Focusables;
            sel = -1;
            DOVirtual.DelayedCall(0.2f, () =>
            {
                if (screen == ScreenId.Lobby && lobby != null && dialog == null && sel < 0 && lobby.Focusables.Count > 0)
                    Select(lobby.DefaultFocus, true);
            }).Link(gameObject);
            UpdateHint();
        }

        /// <summary>Leaves the lobby page for Main (AYRIL → EVET, a failed join, the room gone), with an optional toast.</summary>
        void CloseLobbyToMain(string toastText)
        {
            if (screen == ScreenId.Leaving) return;
            if (dialog != null) CloseDialog();
            BackToMain();
            if (!string.IsNullOrEmpty(toastText)) DOVirtual.DelayedCall(0.3f, () => ShowToast(toastText)).Link(gameObject);
        }

        void AskLeaveLobby()
        {
            bool isHost = Multiplayer.UPNetworkManager.IsHost;
            OpenDialog("LOBİDEN AYRILINSIN MI?", isHost ? "Ekip ana menüye döner." : "", "HAYIR", CloseDialog, "EVET", () =>
            {
                CloseDialog();
                if (lobby == null) return;
                lobby.Dispose();
                Multiplayer.UPNetworkManager.LeaveLobby();
                CloseLobbyToMain(null);
            });
        }

        // Settings opened from the lobby closes back to it (VAZGEÇ semantics) when the countdown starts (§6).
        void SettingsBackForCountdown()
        {
            if (dialog != null) dialog.OnCancel?.Invoke();
            if (screen != ScreenId.Settings) return;
            if (dialog != null) CloseDialog();
            RevertPending();
            GameSettings.Save();
            AudioLevels.Save();
            BackToLobby();
        }

        void BackToLobby()
        {
            settingsFromLobby = false;
            audioFx.Play(MenuAudio.Cue.Back, 0.6f, 0.03f);
            ClearSelection();
            GameObject go = gameObject;
            if (subRoot != null)
            {
                RectTransform old = subRoot;
                subRoot = null;
                Fade(old, 0f, 0.14f).Link(go).OnComplete(() => Destroy(old.gameObject));
            }
            if (lobby == null || lobbyRoot == null) { BackToMain(); return; }
            Fade(lobbyRoot, 1f, 0.2f).SetDelay(0.1f).Link(go);
            lobby.SetHidden(false);
            screen = ScreenId.Lobby;
            focus = lobby.Focusables;
            sel = -1;
            Select(LobbyPanel.SettingsIndex, true);
            UpdateHint();
        }

        // ILobbyHost: the lobby page's requests
        int ILobbyHost.LobbySelected => screen == ScreenId.Lobby ? sel : -1;
        bool ILobbyHost.LobbyPad => lastPad;

        void ILobbyHost.LobbySelect(int index, bool instant)
        {
            if (screen == ScreenId.Lobby && lobby != null && dialog == null && focus == lobby.Focusables) Select(index, instant);
        }

        void ILobbyHost.LobbyFocusChanged(int index)
        {
            if (lobby == null || screen != ScreenId.Lobby || dialog != null) return;
            ClearSelection();
            focus = lobby.Focusables;
            sel = -1;
            if (index >= 0 && focus.Count > 0) Select(index, true);
            UpdateHint();
        }

        void ILobbyHost.LobbyAskLeave() => AskLeaveLobby();

        // a lobby question (the operation replay): two-line sub, wider buttons for TEKRAR OYNA (LOBBY_SPEC §13.7)
        void ILobbyHost.LobbyConfirm(string title, string sub, string safe, Action onSafe, string other, Action onOther)
        {
            OpenDialog(title, sub, safe, () => { CloseDialog(); onSafe?.Invoke(); }, other, () => { CloseDialog(); onOther?.Invoke(); });
            if (dialog == null) return;
            dialog.Title.enableAutoSizing = true;
            dialog.Title.fontSizeMin = 30f;
            dialog.Title.fontSizeMax = 34f;
            if (sub.Contains("\n"))
            {
                RectTransform st = dialog.Sub.rectTransform;
                st.sizeDelta = new Vector2(600f, 68f);
                st.anchoredPosition = new Vector2(st.anchoredPosition.x, -92f);
                dialog.Sub.lineSpacing = -10f;
            }
            for (int i = 0; i < dialog.Buttons.Count && i < 2; i++)
            {
                RectTransform b = dialog.Buttons[i].Root;
                b.sizeDelta = new Vector2(230f, b.sizeDelta.y);
                b.anchoredPosition = new Vector2((i == 0 ? 80f : 330f) + 115f, b.anchoredPosition.y);
            }
        }

        void ILobbyHost.LobbyOpenSettings() => OpenSettings();

        void ILobbyHost.LobbyLeftRoom(string toastText) => CloseLobbyToMain(toastText);

        void ILobbyHost.LobbyDive() => PlayDive();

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
            if (lobby != null) { lobby.Dispose(); lobby = null; }
            if (lobbyRoot != null)
            {
                RectTransform old = lobbyRoot;
                lobbyRoot = null;
                Fade(old, 0f, 0.14f).Link(go).OnComplete(() => Destroy(old.gameObject));
            }
            settingsFromLobby = false;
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
            if (screen == ScreenId.Main) LeaveMain();
            else if (screen == ScreenId.Lobby && lobby != null && lobbyRoot != null)
            {
                // over the lobby: the card is the same size, only the content swaps; the lobby keeps running hidden
                settingsFromLobby = true;
                ClearSelection();
                lobby.SetHidden(true);
                Fade(lobbyRoot, 0f, 0.12f).Link(gameObject);
                audioFx.Play(MenuAudio.Cue.Page, 0.6f, 0f);
            }
            else return;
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
                    CloseSettingsPage();
                }, "UYGULA", () =>
                {
                    CloseDialog();
                    ApplyPending();
                });
                return;
            }
            GameSettings.Save();
            AudioLevels.Save();
            CloseSettingsPage();
        }

        // Settings goes back where it was opened from: the lobby or Main.
        void CloseSettingsPage()
        {
            if (settingsFromLobby && lobby != null) BackToLobby();
            else BackToMain();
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
                case ScreenId.Lobby:
                    if (lobby != null) { focus = lobby.Focusables; Select(LobbyPanel.LeaveIndex, true); }
                    break;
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

            // the lobby runs every frame, also under Settings and dialogs (its events keep coming)
            lobby?.Tick();
            if (lobby != null && screen == ScreenId.Settings && settingsFromLobby && Multiplayer.UPNetworkManager.CountdownActive)
                SettingsBackForCountdown();

            UpdateBackArrow();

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

            // the top-left back arrow (mouse only), before the lobby so a click on it is not taken as a page click
            if (backShown && mouse != null && !lastPad)
            {
                bool over = RectTransformUtility.RectangleContainsScreenPoint(backArrow, mp, null);
                SetBackHover(over);
                if (over && mouse.leftButton.wasPressedThisFrame) { PressBackArrow(); return; }
            }
            else if (backHover) SetBackHover(false);

            // lobby: while typing the chat field owns the keyboard; T and the pad's Y are the page's own keys
            if (screen == ScreenId.Lobby && lobby != null)
            {
                UpdateHint();
                if (dialog == null && lobby.HandleInput(kb, mouse, pad, mp)) return;
            }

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

            if (screen == ScreenId.Lobby && lobby != null && dialog == null)
            {
                // chat input ↔ button row, along the row without wrap; blocked buttons stay reachable (LOBBY_SPEC §4)
                int j = lobby.NavTarget(sel, dir, horizontal);
                if (j >= 0 && j < focus.Count) Select(j);
                return;
            }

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
                case ScreenId.Lobby: lobby?.Back(); break;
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
                ScreenId.Lobby => lobby != null ? lobby.Hint(lastPad, Link) : "",
                _ => lastPad ? "↑↓ SEÇ   A ONAYLA   B GERİ" : "↑↓ SEÇ   ENTER ONAYLA   ESC GERİ",
            };
            if (hint.text != s) hint.text = s;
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
