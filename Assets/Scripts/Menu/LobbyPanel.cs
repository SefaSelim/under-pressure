using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Mirror;
using TMPro;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>What the lobby page asks of the menu that owns it (the shared selection, dialogs, the other pages, the dive).</summary>
    public interface ILobbyHost
    {
        /// <summary>The index of the selected focusable in the shared selection, -1 when none.</summary>
        int LobbySelected { get; }
        /// <summary>True while the last device used was a gamepad.</summary>
        bool LobbyPad { get; }
        void LobbySelect(int index, bool instant);
        /// <summary>The page's focus list changed (joining card ↔ full lobby): read it again and select <paramref name="index"/>.</summary>
        void LobbyFocusChanged(int index);
        void LobbyAskLeave();
        /// <summary>A confirm dialog in the menu's style; <paramref name="safe"/> (the default) only closes it.</summary>
        void LobbyConfirm(string title, string sub, string safe, Action onSafe, string other, Action onOther);
        void LobbyOpenSettings();
        /// <summary>The room is gone (left, failed, cancelled): back to Main, with a toast when <paramref name="toast"/> is not empty.</summary>
        void LobbyLeftRoom(string toast);
        /// <summary>The countdown ended (or a late joiner's game is running): play the dive. The network loads the scene.</summary>
        void LobbyDive();
    }

    /// <summary>
    /// The main menu's lobby page (MAIN_GDD › Steam sürümü › Lobi ve bağlantı; layout, states, motion and sound from
    /// Docs/MainMenu/LOBBY_SPEC.md): the MÜRETTEBAT card with a live count line, four roster rows (vacant, waiting,
    /// ready, host, joining) with ping bars, a teletype chat (log + a keyboard-only input), a status line, the button row
    /// AYRIL / AYARLAR / DAVET ET / HAZIR or DALIŞ BAŞLAT, the server-timed 3 s countdown with the ПОГРУЖЕНИЕ stamp and the
    /// BAĞLANILIYOR… card for a join. Built in code inside the menu's sub-page root and driven by
    /// <see cref="MainMenuController"/>: it shares the controller's selection (<see cref="Focusables"/>), Back and hint
    /// line, and only reads <see cref="UPNetworkManager"/>'s lobby state and sends its requests (ready, chat, countdown).
    /// </summary>
    public sealed class LobbyPanel : LobbyOperationFolder.IOwner
    {
        public const int ChatIndex = 0, LeaveIndex = 1, SettingsIndex = 2, InviteIndex = 3, PrimaryIndex = 4, FolderIndex = 5;
        const int Slots = UPNetworkManager.MaxPlayers;
        const float CountdownSeconds = 3f;   // the UI's count length (the server only stamps the start)
        const float RowTop = 280f, RowHeight = 72f;
        const int ChatLimit = UPNetworkManager.MaxChatLength;
        const string Ellipsis = "…";
        static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        /// <summary>The page's stops for the shared selection: chat input, then AYRIL, AYARLAR, DAVET ET, primary. Empty on the joining card.</summary>
        public readonly List<MenuFocusable> Focusables = new List<MenuFocusable>();

        readonly ILobbyHost host;
        readonly MainMenuConfig cfg;
        readonly MenuAudio audio;
        readonly MenuBackdrop backdrop;
        readonly RectTransform root, content;
        readonly GameObject go;

        // header
        readonly TextMeshProUGUI countLine;
        // groups that fade as blocks
        readonly RectTransform bodyRt, chatRt, statusRt, buttonsRt, countdownRt, joiningRt;
        // roster
        readonly List<Row> rows = new List<Row>();
        bool haveBaseline;
        bool everInRoom;
        // chat
        readonly RectTransform logArea;
        readonly List<ChatEntry> entries = new List<ChatEntry>();
        readonly ChatField chatField;
        float lastChatSound = -1f;
        float bucketTokens = 3f, bucketAt;
        // status line
        readonly TextMeshProUGUI status;
        string statusShown = "";
        string message = "";
        Color messageColor;
        float messageUntil = -1f;
        bool messageTyped;
        Tween statusType;
        // buttons
        readonly LobbyButton leaveButton, settingsButton, inviteButton, primaryButton;
        readonly List<MenuFocusable> buttons = new List<MenuFocusable>();
        int lastButton = PrimaryIndex;
        bool wantReady;
        float wantReadyAt = -99f;
        // countdown and dive
        readonly RectTransform stamp;
        readonly TextMeshProUGUI stampText, number, numberGhost, countSub;
        readonly Image stampStrike;
        bool countdownShown;
        int shownNumber = -1;
        int cancelSeenFrame = -1;
        bool startRequested;
        bool diving;
        float cancelReasonUntil = -1f;
        // joining
        readonly TextMeshProUGUI joiningText;
        bool joining;
        float joinFailFor;
        bool closed;
        bool hidden;
        bool built;
        string rosterSig = "";
        float rosterChangedAt = -99f, selfCancelAt = -99f;

        static Texture2D dashTex;
        static bool fallbacksDone;

        bool Calm => GameSettings.ReducedMotion;
        Row volumeDrag;   // the row whose voice level the mouse is dragging

        LobbyOperationFolder folder;
        float noticeUntil = -1f, denyUntil = -1f;

        bool LobbyOperationFolder.IOwner.Calm => Calm;
        bool LobbyOperationFolder.IOwner.Counting => countdownShown;
        void LobbyOperationFolder.IOwner.Deny(string text) { denyUntil = Now + 3f; Error(text); }
        void LobbyOperationFolder.IOwner.Notice(string text) { noticeUntil = Now + 4f; Info(text); }
        void LobbyOperationFolder.IOwner.Confirm(string title, string sub, string safe, Action onSafe, string other, Action onOther) =>
            host.LobbyConfirm(title, sub, safe, onSafe, other, onOther);
        static float Now => Time.unscaledTime;

        public LobbyPanel(RectTransform root, MainMenuConfig cfg, MenuAudio audio, MenuBackdrop backdrop, ILobbyHost host, bool joining, Transform owner)
        {
            this.root = root;
            this.cfg = cfg;
            this.audio = audio;
            this.backdrop = backdrop;
            this.host = host;
            go = root.gameObject;
            EnsureFallbacks(cfg);

            // the card (UX Settings card: same frame, same place)
            RectTransform card = MenuUI.Place(MenuUI.Node("Card", root), 80, 80, 960, 920);
            MenuUI.Frame(card, MenuColors.Bone.A(0.18f));
            content = MenuUI.Place(MenuUI.Node("Content", root), 0, 0, 1920, 1080);

            // header (always shown, also on the joining card)
            TextMeshProUGUI head = MenuUI.Text(content, cfg.boldFont, "MÜRETTEBAT", 52, MenuColors.Bone, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(head.rectTransform, 160, 110, 500, 64);
            TextMeshProUGUI file = MenuUI.Text(content, cfg.monoFont, "ДЕЛО № 0417-С / ЭКИПАЖ", 22, MenuColors.BoneDim, TextAlignmentOptions.TopRight, 4);
            MenuUI.Place(file.rectTransform, 500, 132, 500, 30);
            countLine = MenuUI.Text(content, cfg.crtFont, "", 26, MenuColors.Phosphor.A(0.85f));
            MenuUI.Place(countLine.rectTransform, 160, 186, 840, 32);
            Hair(content, 230);

            // roster
            bodyRt = Group("Body");
            TextMeshProUGUI hName = MenuUI.Text(bodyRt, cfg.bodyFont, "İSİM", 22, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 2);
            MenuUI.Place(hName.rectTransform, 210, 244, 200, 28);
            TextMeshProUGUI hPing = MenuUI.Text(bodyRt, cfg.bodyFont, "GECİKME", 22, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 2);
            MenuUI.Place(hPing.rectTransform, 620, 244, 170, 28);
            TextMeshProUGUI hState = MenuUI.Text(bodyRt, cfg.bodyFont, "DURUM", 22, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 2);
            MenuUI.Place(hState.rectTransform, 800, 244, 200, 28);
            for (int i = 0; i < Slots; i++)
            {
                var r = new Row(this, bodyRt);
                rows.Add(r);
                r.SetVacant();
            }
            LayoutRows(false);
            Hair(bodyRt, 584);

            // chat: log (newest at the bottom, 6 lines visible) and the input
            chatRt = Group("Chat");
            logArea = MenuUI.Place(MenuUI.Node("ChatLog", chatRt), 160, 600, 840, 192);
            logArea.gameObject.AddComponent<RectMask2D>();
            chatField = new ChatField(this, chatRt) { Audio = audio };

            // status line, hairline, buttons
            statusRt = Group("Status");
            status = MenuUI.Text(statusRt, cfg.crtFont, "", 26, MenuColors.Phosphor.A(0.85f));
            MenuUI.Place(status.rectTransform, 160, 860, 840, 32);
            status.richText = false;
            Hair(statusRt, 900);
            buttonsRt = Group("Buttons");
            leaveButton = new LobbyButton(this, buttonsRt, "AYRIL", 160, 930, 160, () => host.LobbyAskLeave()) { Audio = audio };
            settingsButton = new LobbyButton(this, buttonsRt, "AYARLAR", 336, 930, 180, () => host.LobbyOpenSettings())
            { Audio = audio, Blocked = () => countdownShown ? "> DALIŞ SAYIMI SÜRÜYOR" : null };
            inviteButton = new LobbyButton(this, buttonsRt, "DAVET ET", 540, 930, 180, Invite) { Audio = audio, Blocked = InviteBlocker };
            primaryButton = new LobbyButton(this, buttonsRt, PrimaryLabel(), 740, 930, 260, PressPrimary) { Audio = audio, Blocked = PrimaryBlocker };
            buttons.AddRange(new MenuFocusable[] { chatField, leaveButton, settingsButton, inviteButton, primaryButton });

            // the operation folder, a second document at the bottom right (LOBBY_SPEC §13)
            folder = new LobbyOperationFolder(root, cfg, audio, this);   // on the full-screen root: pinned to its bottom-right corner
            folder.RemotePickChanged += () => { noticeUntil = Now + 4f; Info("> OPERASYON DEĞİŞTİ: YENİDEN HAZIR OL"); };
            buttons.Add(folder);

            // the countdown block over the chat (hidden until the host starts it)
            countdownRt = Group("Countdown");
            stamp = MenuUI.Place(MenuUI.Node("Stamp", countdownRt), 176, 612, 340, 52);
            MenuUI.Frame(stamp, MenuColors.Red.A(0.85f), 2f);
            stampText = MenuUI.Text(stamp, cfg.monoFont, "ПОГРУЖЕНИЕ", 34, MenuColors.Red.A(0.85f), TextAlignmentOptions.Center, 10);
            MenuUI.Stretch(stampText.rectTransform);
            stampStrike = MenuUI.Box(stamp, MenuColors.Bone);
            MenuUI.Place(stampStrike.rectTransform, 8, 25, 324, 2);
            stampStrike.rectTransform.localScale = new Vector3(0f, 1f, 1f);
            stamp.pivot = new Vector2(0.5f, 0.5f);
            stamp.anchoredPosition += new Vector2(170, -26);
            stamp.localEulerAngles = new Vector3(0, 0, -4f);
            numberGhost = MenuUI.Text(countdownRt, cfg.crtFont, "", 120, MenuColors.Phosphor.A(0f), TextAlignmentOptions.Center);
            number = MenuUI.Text(countdownRt, cfg.crtFont, "", 120, MenuColors.Phosphor, TextAlignmentOptions.Center);
            foreach (TextMeshProUGUI t in new[] { numberGhost, number })
            {
                MenuUI.Place(t.rectTransform, 580, 630, 200, 140);
                t.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                t.rectTransform.anchoredPosition = new Vector2(680, -700);
            }
            countSub = MenuUI.Text(countdownRt, cfg.bodyFont, "", 26, MenuColors.BoneDim, TextAlignmentOptions.Top, 2);
            MenuUI.Place(countSub.rectTransform, 380, 770, 600, 32);
            SetAlpha(countdownRt, 0f);

            // the joining card's line
            joiningRt = Group("Joining");
            joiningText = MenuUI.Text(joiningRt, cfg.crtFont, "BAĞLANILIYOR", 28, MenuColors.Phosphor, TextAlignmentOptions.TopLeft);
            MenuUI.Place(joiningText.rectTransform, 160, 300, 600, 36);
            SetAlpha(joiningRt, 0f);

            // the history so far, silently (members already present arrive with the page, no sound)
            foreach (ChatLineMessage line in UPNetworkManager.ChatLog) AddChat(line, false);

            UPNetworkManager.LobbyUpdated += OnLobbyUpdated;
            UPNetworkManager.ChatReceived += OnChat;
            UnderPressure.Voice.VoiceInput.PushToTalkBlocked = () => chatField.Typing;   // typing "v" in the chat is not talking
            SteamLobby.JoinStarted += EnterJoining;
            bucketAt = Now;

            if (joining) EnterJoining();
            else
            {
                Focusables.AddRange(buttons);
                Reveal(0.18f);
                TryBaseline();
            }
            RefreshHeader();
            if (UPNetworkManager.Members.Count > 0 && !joining) folder.OnState();
            if (UPNetworkManager.CountdownActive && !joining) ShowCountdown(true);
            built = true;
        }

        /// <summary>Where the selection lands when the page opens: client → HAZIR; host → DAVET ET with Steam, else DALIŞ BAŞLAT.</summary>
        public int DefaultFocus => UPNetworkManager.IsHost && SteamBootstrap.Ready ? InviteIndex : PrimaryIndex;

        public bool Typing => chatField.Typing;
        public bool Joining => joining;

        // ------------------------------------------------------------------ per frame

        /// <summary>Every frame while the page exists (also under Settings and dialogs): countdown, roster timers, status, room loss.</summary>
        public void Tick()
        {
            if (closed || diving) return;
            float now = Now;

            if (joining)
            {
                joiningText.text = "BAĞLANILIYOR" + new string('.', 1 + (int)(now / 0.4f) % 3);
                if (UPNetworkManager.InRoom && UPNetworkManager.TryGetLocalMember(out _))
                {
                    if (UPNetworkManager.GameStarted) { Dive(); return; }
                    EnterFull();
                }
                else if (!UPNetworkManager.Connecting && !UPNetworkManager.InRoom)
                {
                    joinFailFor += Time.unscaledDeltaTime;
                    if (joinFailFor > 1.5f)
                    {
                        string why = SteamLobby.LastError;
                        Close("> " + (string.IsNullOrEmpty(why) ? "ODAYA BAĞLANILAMADI" : why.ToUpper(Tr)));
                    }
                }
                else joinFailFor = 0f;
                return;
            }

            // the room is gone (our own leave is handled by the controller first)
            if (everInRoom && !UPNetworkManager.InRoom && !UPNetworkManager.Connecting && UPNetworkManager.Members.Count == 0)
            {
                Close(string.Empty);
                return;
            }
            if (!haveBaseline) TryBaseline();
            if (UPNetworkManager.Connecting && !UPNetworkManager.InRoom) { EnterJoining(); return; }

            foreach (Row r in rows) r.Tick(now);
            TickCountdown();
            if (closed || diving) return;
            if (haveBaseline && UPNetworkManager.GameStarted && UPNetworkManager.InRoom) { Dive(); return; }

            // optimistic HAZIR label until the roster confirms it (or a second passes)
            if (!UPNetworkManager.IsHost && UPNetworkManager.TryGetLocalMember(out LobbyMember me) && now - wantReadyAt > 1f)
                wantReady = me.isReady;
            primaryButton.SetLabel(PrimaryLabel(), !Calm);
            foreach (MenuFocusable f in buttons) (f as LobbyButton)?.Refresh();
            chatField.Tick(host.LobbyPad, countdownShown);
            Mouse mouseNow = Mouse.current;
            folder.Tick(mouseNow != null ? mouseNow.position.ReadValue() : Vector2.zero, mouseNow != null && !host.LobbyPad && !hidden);
            int s = host.LobbySelected;
            if (s >= LeaveIndex && s <= PrimaryIndex && Focusables.Count > 0) lastButton = s;
            UpdateStatus();
        }

        /// <summary>
        /// Keyboard and gamepad on the lobby page before the menu's own handling (no dialog open). True when the input was
        /// used here: while typing every key belongs to the chat field, T starts typing, Y (pad) presses the primary button.
        /// </summary>
        public bool HandleInput(Keyboard kb, Mouse mouse, Gamepad pad, Vector2 mp)
        {
            if (closed || diving || joining) return false;
            if (chatField.Typing)
            {
                bool enter = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
                bool esc = kb != null && kb.escapeKey.wasPressedThisFrame;
                if (enter && !chatField.JustOpened) { SendChat(); return true; }
                if (esc) { chatField.StopTyping(true); return true; }
                if (mouse != null && mouse.leftButton.wasPressedThisFrame && !chatField.Contains(mp, null))
                {
                    // a click outside closes typing (the draft is kept); the menu then presses what is under the click
                    chatField.StopTyping(false);
                    return false;
                }
                chatField.KeepFocus();
                return true;
            }
            if (chatField.JustClosed) return true;   // the Enter / Esc that closed typing is not the menu's
            if (VolumeMouse(mouse, mp)) return true;
            if (kb != null && kb.tKey.wasPressedThisFrame && CanType)
            {
                host.LobbySelect(ChatIndex, false);
                chatField.StartTyping();
                return true;
            }
            int step = 0;
            if (kb != null && kb.qKey.wasPressedThisFrame) step = -1;
            if (kb != null && kb.eKey.wasPressedThisFrame) step = 1;
            if (pad != null && pad.leftShoulder.wasPressedThisFrame) step = -1;
            if (pad != null && pad.rightShoulder.wasPressedThisFrame) step = 1;
            if (step != 0 && folder.Visible && !hidden)
            {
                folder.StepPick(step);
                return true;
            }
            if (pad != null && pad.buttonNorth.wasPressedThisFrame)
            {
                host.LobbySelect(PrimaryIndex, false);
                primaryButton.Press();
                return true;
            }
            return false;
        }

        // Each other member's voice level, by mouse only (the pad and keys keep the page's fixed stops).
        bool VolumeMouse(Mouse mouse, Vector2 mp)
        {
            if (mouse == null || hidden || host.LobbyPad)
            {
                volumeDrag = null;
                return false;
            }
            if (volumeDrag != null)
            {
                if (mouse.leftButton.isPressed && volumeDrag.HasVolume) { volumeDrag.VolumeDrag(mp); return true; }
                volumeDrag = null;
                return true;
            }
            if (mouse.leftButton.wasPressedThisFrame)
                foreach (Row r in rows)
                    if (r.VolumeHit(mp)) { volumeDrag = r; r.VolumeDrag(mp); return true; }
            float wheel = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(wheel) > 0.1f)
                foreach (Row r in rows)
                    if (r.RowHit(mp)) { r.VolumeStep(wheel > 0f ? 1 : -1); return true; }
            return false;
        }

        bool CanType => !countdownShown && !diving && !joining && haveBaseline;

        /// <summary>Esc / Backspace / B on the page: cancel typing → host cancels the countdown → select AYRIL → ask to leave.</summary>
        public void Back()
        {
            if (closed || diving) return;
            if (joining)
            {
                UPNetworkManager.LeaveLobby();
                Close(string.Empty);
                return;
            }
            if (chatField.Typing) { chatField.StopTyping(true); return; }
            if (countdownShown && UPNetworkManager.IsHost) { CancelCountdownRequest(); return; }
            if (host.LobbySelected == FolderIndex && folder.SnapLook()) return;
            if (host.LobbySelected != LeaveIndex) host.LobbySelect(LeaveIndex, false);
            else host.LobbyAskLeave();
        }

        /// <summary>The menu's top-left back arrow is hidden while the page closes or dives.</summary>
        public bool ArrowHidden => closed || diving;

        /// <summary>The top-left back arrow: like <see cref="Back"/> but a click asks to leave at once (no "select AYRIL" step).</summary>
        public void BackFromArrow()
        {
            if (closed || diving) return;
            if (joining)
            {
                UPNetworkManager.LeaveLobby();
                Close(string.Empty);
                return;
            }
            if (chatField.Typing) chatField.StopTyping(false);
            if (countdownShown && UPNetworkManager.IsHost) { CancelCountdownRequest(); return; }
            host.LobbyAskLeave();
        }

        /// <summary>Where up/down/left/right go from <paramref name="sel"/> (-1 = stay). Up/down: chat input ↔ the button row (last button); left/right: along the row, no wrap.</summary>
        public int NavTarget(int sel, int dir, bool horizontal)
        {
            if (Focusables.Count == 0 || chatField.Typing) return -1;
            if (sel < 0) return DefaultFocus;
            if (sel == FolderIndex)
            {
                // inside the folder ←→ move the look; ← on the first tab and ↓ go back to the primary button, ↑ to the chat
                if (horizontal)
                {
                    if (dir < 0 && folder.AtFirstTab) return PrimaryIndex;
                    folder.Adjust(dir, false);
                    return -1;
                }
                return dir > 0 ? PrimaryIndex : ChatIndex;
            }
            if (horizontal && dir > 0 && sel == PrimaryIndex && folder.Visible && Focusables.Count > FolderIndex) return FolderIndex;
            if (!horizontal)
            {
                if (dir < 0) return sel == ChatIndex ? -1 : ChatIndex;
                return sel == ChatIndex ? lastButton : -1;
            }
            if (sel < LeaveIndex) return -1;
            int j = sel + dir;
            return j < LeaveIndex || j > PrimaryIndex ? -1 : j;
        }

        /// <summary>The hint line (UX: bottom right); <paramref name="link"/> makes a clickable word.</summary>
        public string Hint(bool pad, Func<string, string, string> link)
        {
            if (joining) return pad ? "B VAZGEÇ" : link("back", "ESC VAZGEÇ");
            if (diving) return "";
            if (chatField.Typing) return "ENTER GÖNDER   ESC VAZGEÇ";
            if (countdownShown && UPNetworkManager.IsHost) return pad ? "B İPTAL" : link("back", "ESC İPTAL");
            if (host.LobbySelected == FolderIndex && folder.Visible) return folder.Hint(pad);
            if (pad && UPNetworkManager.IsHost) return "↑↓←→ SEÇ   A ONAYLA   LB/RB OPERASYON   Y DALIŞ   B GERİ";
            if (!pad && UPNetworkManager.IsHost) return "↑↓←→ SEÇ   ENTER ONAYLA   Q/E OPERASYON   T SOHBET   " + link("back", "ESC GERİ");
            if (pad) return "↑↓←→ SEÇ   A ONAYLA   Y " + (UPNetworkManager.IsHost ? "DALIŞ" : "HAZIR") + "   B GERİ";
            return "↑↓←→ SEÇ   ENTER ONAYLA   T SOHBET   " + link("back", "ESC GERİ");
        }

        /// <summary>The page goes under Settings (still alive: events keep running, chat lines queue) or comes back.</summary>
        public void SetHidden(bool on)
        {
            hidden = on;
            if (on) chatField.StopTyping(false);
        }

        /// <summary>Stops listening; the controller destroys the root.</summary>
        public void Dispose()
        {
            if (closed) return;
            closed = true;
            UnderPressure.Voice.VoiceInput.PushToTalkBlocked = null;
            CrewPanel.CloseAny();   // the invite terminal belongs to this page
            UPNetworkManager.LobbyUpdated -= OnLobbyUpdated;
            UPNetworkManager.ChatReceived -= OnChat;
            SteamLobby.JoinStarted -= EnterJoining;
            if (chatField != null) { chatField.StopTyping(false); chatField.Dispose(); }
            backdrop.GlowTo(1f, Calm ? 0f : 0.3f);
        }

        void Close(string toast)
        {
            if (closed) return;
            Dispose();
            host.LobbyLeftRoom(toast);
        }

        // ------------------------------------------------------------------ joining card ↔ full lobby (§7)

        /// <summary>A join started (invite, friends list): the header and BAĞLANILIYOR… only, until the roster arrives.</summary>
        public void EnterJoining()
        {
            if (closed || diving) return;
            bool was = joining;
            joining = true;
            joinFailFor = 0f;
            haveBaseline = false;
            everInRoom = false;
            if (countdownShown) HideCountdown(true);
            chatField.StopTyping(false);
            foreach (RectTransform g in new[] { bodyRt, chatRt, statusRt, buttonsRt }) { Grp(g).DOKill(); SetAlpha(g, 0f); }
            SetAlpha(joiningRt, 1f);
            foreach (Row r in rows) r.SetVacant();
            folder.Show(false, true);
            Focusables.Clear();
            if (!was && built) host.LobbyFocusChanged(-1);
            RefreshHeader();
        }

        void EnterFull()
        {
            joining = false;
            Fade(joiningRt, 0f, 0.15f);
            Focusables.Clear();
            Focusables.AddRange(buttons);
            TryBaseline();
            Reveal(0.05f);
            host.LobbyFocusChanged(DefaultFocus);
            RefreshHeader();
        }

        // rows, chat, status and buttons stagger in (0.24 s OutCubic, 0.03 s apart); reduced motion: a 0.15 s fade
        void Reveal(float delay)
        {
            var parts = new List<RectTransform>();
            foreach (Row r in rows) parts.Add(r.Rt);
            parts.Add(chatRt);
            parts.Add(statusRt);
            parts.Add(buttonsRt);
            SetAlpha(bodyRt, 1f);
            folder.Show(true, false);
            for (int i = 0; i < parts.Count; i++)
            {
                RectTransform p = parts[i];
                SetAlpha(p, 0f);
                if (Calm) { Fade(p, 1f, 0.15f).SetDelay(delay); continue; }
                Fade(p, 1f, 0.24f).SetDelay(delay + 0.03f * i).SetEase(Ease.OutCubic);
                Vector2 at = p.anchoredPosition;
                p.anchoredPosition = at + new Vector2(-12f, 0f);
                p.DOAnchorPos(at, 0.24f).SetDelay(delay + 0.03f * i).SetEase(Ease.OutCubic).Link(go);
            }
        }

        // ------------------------------------------------------------------ roster (§1.1, §2, §5)

        void OnLobbyUpdated()
        {
            if (closed || joining) return;
            // a join from an invite closes our own room first (the roster empties): that is the joining card, not Main
            if (UPNetworkManager.Connecting) { EnterJoining(); return; }
            if (UPNetworkManager.Members.Count > 0) folder.OnState();
            if (!haveBaseline) { TryBaseline(); return; }
            SyncRoster(true);
            RefreshHeader();
            string sig = RosterSignature();
            if (sig == rosterSig) return;   // a ping-only update
            rosterSig = sig;
            rosterChangedAt = Now;
            if (cancelReasonUntil > Now) { cancelReasonUntil = -1f; Info("> DALIŞ İPTAL: EKİP DEĞİŞTİ"); }
        }

        // The first roster with our own entry is the baseline: those members are drawn silently.
        void TryBaseline()
        {
            if (haveBaseline || joining || !UPNetworkManager.TryGetLocalMember(out _)) return;
            haveBaseline = true;
            everInRoom = true;
            rosterSig = RosterSignature();
            SyncRoster(false);
            RefreshHeader();
        }

        void SyncRoster(bool animate)
        {
            IReadOnlyList<LobbyMember> list = UPNetworkManager.Members;
            bool calm = Calm;
            // gone: strike through, hold, fade, then the rows below slide up
            foreach (Row r in rows.ToArray())
            {
                if (r.Vacant || r.Leaving) continue;
                bool still = false;
                foreach (LobbyMember m in list) if (m.connectionId == r.Id) { still = true; break; }
                if (still) continue;
                if (!animate) { rows.Remove(r); r.Destroy(); continue; }
                audio.Play(MenuAudio.Cue.Strike, 0.4f);
                r.PlayLeave(calm, () =>
                {
                    rows.Remove(r);
                    r.Destroy();
                    FillVacant();
                    LayoutRows(!Calm);
                });
            }
            // present: update, or take the first free row (the host always comes first in the server's order)
            foreach (LobbyMember m in list)
            {
                bool local = m.connectionId == UPNetworkManager.LocalConnectionId;
                Row row = null;
                foreach (Row r in rows) if (!r.Vacant && r.Id == m.connectionId) { row = r; break; }
                if (row != null) { row.Bind(m, local, animate && !calm, animate); continue; }
                row = rows.Find(r => r.Vacant);
                if (row == null) { row = new Row(this, bodyRt); rows.Add(row); }
                row.Bind(m, local, false, false);
                if (animate)
                {
                    audio.Play(MenuAudio.Cue.Radio, 0.45f);
                    row.PlayJoin(calm);
                }
            }
            FillVacant();
            LayoutRows(animate && !calm);
        }

        void FillVacant()
        {
            int live = 0;
            foreach (Row r in rows) if (!r.Leaving) live++;
            while (rows.Count < Slots)
            {
                var r = new Row(this, bodyRt);
                r.SetVacant();
                rows.Add(r);
                live++;
                SetAlpha(r.Rt, 0f);
                Fade(r.Rt, 1f, 0.2f);
            }
        }

        void LayoutRows(bool animate)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                Row r = rows[i];
                r.SetSlot(i);
                float y = -(RowTop + RowHeight * i);
                r.Rt.DOKill();
                if (animate) r.Rt.DOAnchorPosY(y, 0.2f).SetEase(Ease.OutCubic).Link(r.Rt.gameObject);
                else r.Rt.anchoredPosition = new Vector2(0f, y);
            }
        }

        void RefreshHeader()
        {
            string steam = SteamBootstrap.Ready ? "STEAM BAĞLI" : "STEAM KAPALI · YEREL";
            if (joining || !haveBaseline) { countLine.text = "> " + steam; return; }
            IReadOnlyList<LobbyMember> list = UPNetworkManager.Members;
            int ready = 0;
            foreach (LobbyMember m in list) if (!m.isHost && m.isReady) ready++;
            countLine.text = $"> {list.Count}/{Slots} KİŞİ · {ready} HAZIR · {steam}";
        }

        static string RosterSignature()
        {
            var sb = new System.Text.StringBuilder();
            foreach (LobbyMember m in UPNetworkManager.Members) sb.Append(m.connectionId).Append(m.isReady ? '+' : '-').Append(',');
            return sb.ToString();
        }

        static int Waiting()
        {
            int n = 0;
            foreach (LobbyMember m in UPNetworkManager.Members) if (!m.isHost && !m.isReady) n++;
            return n;
        }

        // ------------------------------------------------------------------ buttons

        string PrimaryLabel()
        {
            if (UPNetworkManager.IsHost) return countdownShown ? "İPTAL" : "DALIŞ BAŞLAT";
            return wantReady ? "HAZIR DEĞİL" : "HAZIR";
        }

        string PrimaryBlocker()
        {
            if (!haveBaseline) return "> ODA KURULUYOR…";
            if (!UPNetworkManager.IsHost || countdownShown) return null;
            int w = Waiting();
            return w > 0 ? $"> {w} KİŞİ HAZIR DEĞİL" : null;
        }

        string InviteBlocker()
        {
            if (!SteamBootstrap.Ready) return "> STEAM KAPALI: DAVET GÖNDERİLEMEZ";
            if (UPNetworkManager.Members.Count >= Slots) return $"> EKİP DOLU ({Slots}/{Slots})";
            if (countdownShown) return "> DALIŞ SAYIMI SÜRÜYOR";
            if (!SteamLobby.InLobby) return "> ODA KURULUYOR…";
            return null;
        }

        void Invite()
        {
            // The jam's own invite terminal: lists online Steam friends and invites them directly, so it also works
            // when the Steam overlay is not hooked into the game (started from the exe); it offers the overlay too.
            if (CrewPanel.IsOpen) return;
            CrewPanel.Config = cfg;
            CrewPanel.Open(CrewPanel.Mode.Invite);
        }

        void PressPrimary()
        {
            if (UPNetworkManager.IsHost)
            {
                if (countdownShown) { CancelCountdownRequest(); return; }
                if (!UPNetworkManager.ServerSetCountdown(true)) Error("! DALIŞ BAŞLATILAMADI");
                return;
            }
            if (!TakeToken()) { Error("! ÇOK HIZLI, BEKLE"); return; }
            bool want = !wantReady;
            if (!UPNetworkManager.SetReady(want)) { Error("! BAĞLANTI YOK"); return; }
            wantReady = want;
            wantReadyAt = Now;
            primaryButton.SetLabel(PrimaryLabel(), !Calm);
        }

        // The server drops chat lines and ready toggles over its bucket (3 at once, one more a second) without telling
        // us: the same bucket here shows "ÇOK HIZLI" instead of losing the line silently.
        bool TakeToken()
        {
            float now = Now;
            bucketTokens = Mathf.Min(3f, bucketTokens + (now - bucketAt) * 1f);
            bucketAt = now;
            if (bucketTokens < 1f) return false;
            bucketTokens -= 1f;
            return true;
        }

        // ------------------------------------------------------------------ status line (§2 priority)

        void Error(string text)
        {
            audio.Play(MenuAudio.Cue.Denied, 0.4f);
            SetMessage(text, MenuColors.Brass);
        }

        void Info(string text) => SetMessage(text, MenuColors.Phosphor.A(0.85f));

        void SetMessage(string text, Color c)
        {
            message = text;
            messageColor = c;
            messageUntil = Now + 4f;
            messageTyped = false;
            statusShown = null;
            UpdateStatus();
        }

        void UpdateStatus()
        {
            string s;
            Color c = MenuColors.Phosphor.A(0.85f);
            bool typed = false;
            if (Now < messageUntil) { s = message; c = messageColor; typed = !messageTyped; messageTyped = true; }
            else
            {
                s = "";
                int sel = host.LobbySelected;
                if (sel >= 0 && sel < Focusables.Count && Focusables[sel] is LobbyButton b) s = b.Reason ?? "";
                if (s.Length == 0 && sel == FolderIndex && !UPNetworkManager.IsHost) s = "> OPERASYONU KOMUTAN SEÇER";
                if (s.Length == 0 && !haveBaseline) s = "> ODA KURULUYOR…";
                if (s.Length == 0 && UPNetworkManager.IsHost && !countdownShown && haveBaseline)
                {
                    int w = Waiting();
                    if (w > 0) s = $"> {w} KİŞİ HAZIR DEĞİL";
                }
            }
            if (s == statusShown) return;
            statusShown = s;
            status.text = s;
            status.color = c;
            statusType?.Kill();
            status.maxVisibleCharacters = 99999;
            if (typed && !Calm && s.Length > 0)
            {
                status.maxVisibleCharacters = 0;
                statusType = DOTween.To(() => status.maxVisibleCharacters, v => status.maxVisibleCharacters = v, s.Length, s.Length * 0.015f)
                    .SetEase(Ease.Linear).Link(go);
            }
        }

        // ------------------------------------------------------------------ chat (§3)

        void OnChat(ChatLineMessage line)
        {
            if (closed) return;
            bool loud = haveBaseline && !joining;
            AddChat(line, loud);
            if (loud && Now - lastChatSound >= 0.12f)
            {
                lastChatSound = Now;
                audio.Play(MenuAudio.Cue.Chat, 0.3f, 0.04f);
            }
        }

        void AddChat(ChatLineMessage line, bool animate)
        {
            var e = new ChatEntry(this, logArea, line);
            bool calm = Calm || !animate;
            float h = e.Height;
            foreach (ChatEntry old in entries)
            {
                old.Bottom += h;
                old.Rt.DOKill();
                if (calm) old.Rt.anchoredPosition = new Vector2(0f, old.Bottom);
                else old.Rt.DOAnchorPosY(old.Bottom, 0.12f).SetEase(Ease.OutQuad).Link(old.Rt.gameObject);
            }
            entries.Add(e);
            e.Show(calm);
            // drop the lines that have left the 6-line window
            for (int i = entries.Count - 1; i >= 0; i--)
                if (entries[i].Bottom > logArea.rect.height + 64f)
                {
                    UnityEngine.Object.Destroy(entries[i].Rt.gameObject);
                    entries.RemoveAt(i);
                }
        }

        void SendChat()
        {
            string text = chatField.Text.Trim();
            if (text.Length == 0) { chatField.StopTyping(true); return; }
            if (!TakeToken()) { Error("! ÇOK HIZLI, BEKLE"); return; }   // the draft stays, typing stays open
            if (!UPNetworkManager.SendChat(text)) { Error("! MESAJ GÖNDERİLEMEDİ"); return; }
            chatField.StopTyping(true);
            host.LobbySelect(ChatIndex, true);
        }

        static string Trunc(string s, int max) => string.IsNullOrEmpty(s) ? "?" : s.Length <= max ? s : s.Substring(0, max) + Ellipsis;

        // ------------------------------------------------------------------ countdown (§6) and dive (§7)

        void TickCountdown()
        {
            if (diving) return;
            bool active = UPNetworkManager.CountdownActive;
            if (active && !countdownShown) { cancelSeenFrame = -1; ShowCountdown(false); }
            else if (!active && countdownShown)
            {
                // A successful start also switches the countdown off first, then sends "started": wait a frame before
                // calling it a cancel.
                if (cancelSeenFrame < 0) cancelSeenFrame = Time.frameCount;
                else if (Time.frameCount > cancelSeenFrame + 1)
                {
                    cancelSeenFrame = -1;
                    if (UPNetworkManager.GameStarted) { Dive(); return; }
                    HideCountdown(false);
                    // not the host's own İPTAL: the crew changed (a leave, an unready, a joiner); the roster may come just after
                    if (Now - selfCancelAt > 1f)
                    {
                        if (Now - rosterChangedAt < 0.6f) Info("> DALIŞ İPTAL: EKİP DEĞİŞTİ");
                        else cancelReasonUntil = Now + 0.6f;
                    }
                }
                return;
            }
            if (!countdownShown || !active) return;

            double elapsed = NetworkTime.time - UPNetworkManager.CountdownStartTime;
            int n = Mathf.Clamp((int)Math.Ceiling(CountdownSeconds - elapsed), 1, 3);
            if (n != shownNumber) ShowNumber(n);
            if (elapsed < CountdownSeconds || startRequested) return;
            startRequested = true;
            // At 0 the host starts the dive (the server loads the game scene for everyone); clients hold the "1" until
            // the server says the game started (a frame or a ping later), then dive.
            if (UPNetworkManager.IsHost)
            {
                if (UPNetworkManager.ServerStartGame()) Dive();
                else { UPNetworkManager.ServerSetCountdown(false); Info("> DALIŞ İPTAL: EKİP DEĞİŞTİ"); }
            }
        }

        void ShowCountdown(bool instant)
        {
            countdownShown = true;
            CrewPanel.CloseAny();   // no inviting during the dive count
            folder.SetCountdown(true);
            shownNumber = -1;
            startRequested = false;
            bool calm = Calm || instant;
            chatField.StopTyping(false);
            Fade(chatRt, 0.25f, calm ? 0f : 0.2f);
            Grp(countdownRt).DOKill();
            SetAlpha(countdownRt, 1f);
            stampStrike.rectTransform.localScale = new Vector3(0f, 1f, 1f);
            stamp.DOKill();
            Grp(stamp).alpha = 1f;
            stampText.ForceMeshUpdate();
            countSub.text = UPNetworkManager.IsHost ? "DALIŞ BAŞLIYOR · ESC İPTAL" : "DALIŞ BAŞLIYOR";
            if (calm)
            {
                stamp.localScale = Vector3.one;
                stamp.localEulerAngles = new Vector3(0, 0, -4f);
                backdrop.GlowTo(1.15f, 0f);
            }
            else
            {
                stamp.localScale = Vector3.one * 1.5f;
                stamp.localEulerAngles = new Vector3(0, 0, -12f);
                Grp(stamp).alpha = 0f;
                stamp.DOScale(1f, 0.16f).SetEase(Ease.OutBack, 1.5f).Link(go);
                stamp.DOLocalRotate(new Vector3(0, 0, -4f), 0.16f).Link(go);
                Grp(stamp).DOFade(1f, 0.16f).Link(go);
                content.DOShakeAnchorPos(0.12f, 3f, 20, 90f, false, true).SetDelay(0.1f).Link(go);
                backdrop.GlowTo(1.15f, 0.3f);
            }
            if (!instant)
            {
                audio.Play(MenuAudio.Cue.Stamp, 0.7f);
                audio.Play(MenuAudio.Cue.Dialog, 0.5f, 0f);
            }
            primaryButton.SetLabel(PrimaryLabel(), !calm);
            if (UPNetworkManager.IsHost && !hidden) host.LobbySelect(PrimaryIndex, false);
        }

        void ShowNumber(int n)
        {
            if (shownNumber > 0 && !Calm)
            {
                numberGhost.text = number.text;
                numberGhost.color = number.color;
                numberGhost.DOKill();
                numberGhost.DOFade(0f, 0.1f).Link(go);
            }
            shownNumber = n;
            number.text = n.ToString();
            number.color = n == 1 ? MenuColors.RedHot : MenuColors.Phosphor;
            number.rectTransform.DOKill();
            number.rectTransform.localScale = Vector3.one;
            if (!Calm) number.rectTransform.DOScale(1f, 0.18f).From(Vector3.one * 1.25f).SetEase(Ease.OutCubic).Link(go);
            audio.Play(MenuAudio.Cue.Countdown, 0.5f, 0f, n == 1 ? 1.35f : 1f);
        }

        void CancelCountdownRequest()
        {
            selfCancelAt = Now;
            if (!UPNetworkManager.ServerSetCountdown(false)) Error("! İPTAL EDİLEMEDİ");
        }

        // cancel: the stamp is struck through, then fades; the number shrinks away; chat and glows come back
        void HideCountdown(bool instant)
        {
            countdownShown = false;
            folder.SetCountdown(false);
            shownNumber = -1;
            bool calm = Calm || instant;
            if (!instant) audio.Play(MenuAudio.Cue.Relay, 0.5f);
            Fade(chatRt, 1f, calm ? 0f : 0.2f);
            backdrop.GlowTo(1f, calm ? 0f : 0.3f);
            primaryButton.SetLabel(PrimaryLabel(), !calm);
            if (instant) { Grp(countdownRt).DOKill(); SetAlpha(countdownRt, 0f); return; }
            stampStrike.rectTransform.DOKill();
            Sequence s = DOTween.Sequence().Link(go);
            if (calm) stampStrike.rectTransform.localScale = Vector3.one;
            else s.Append(stampStrike.rectTransform.DOScaleX(1f, 0.12f).SetEase(Ease.OutCubic));
            s.Append(Grp(stamp).DOFade(0f, 0.15f));
            if (!calm) number.rectTransform.DOScale(0.8f, 0.12f).Link(go);
            number.DOFade(0f, 0.12f).Link(go);
            s.OnComplete(() => { if (!countdownShown) SetAlpha(countdownRt, 0f); number.alpha = 1f; });
        }

        void Dive()
        {
            if (diving || closed) return;
            diving = true;
            chatField.StopTyping(false);
            host.LobbyDive();
        }

        /// <summary>
        /// The card's part of the dive (§7): everything but the stamp and the number fades (0.05–0.30 s), the stamp's
        /// letters scatter one by one (0.40–0.70 s), the number goes last. The menu plays the backdrop and sound part.
        /// </summary>
        public void PlayDive()
        {
            diving = true;
            folder.Show(false, false);
            Focusables.Clear();
            bool calm = Calm;
            foreach (RectTransform g in new[] { bodyRt, chatRt, statusRt, buttonsRt, joiningRt })
                Fade(g, 0f, 0.25f).SetDelay(0.05f);
            foreach (Graphic gr in content.GetComponentsInChildren<Graphic>())
                if (!gr.transform.IsChildOf(countdownRt) && !gr.transform.IsChildOf(bodyRt) && !gr.transform.IsChildOf(chatRt) &&
                    !gr.transform.IsChildOf(statusRt) && !gr.transform.IsChildOf(buttonsRt))
                    gr.DOFade(0f, 0.25f).SetDelay(0.05f).Link(go);
            foreach (Graphic gr in root.GetComponentsInChildren<Graphic>())
                if (!gr.transform.IsChildOf(content)) gr.DOFade(0f, 0.25f).SetDelay(0.05f).Link(go);   // the card frame
            countSub.DOFade(0f, 0.25f).SetDelay(0.05f).Link(go);
            if (!countdownShown) return;
            foreach (Image fr in stamp.GetComponentsInChildren<Image>()) fr.DOFade(0f, 0.2f).SetDelay(0.5f).Link(go);
            if (calm) stampText.DOFade(0f, 0.3f).SetDelay(0.4f).Link(go);
            else
            {
                float k = 0f;
                int count = stampText.text.Length;
                DOTween.To(() => k, v => { k = v; Scatter(stampText, v); }, count * 0.03f + 0.12f, count * 0.03f + 0.12f)
                    .SetDelay(0.4f).SetEase(Ease.Linear).Link(go);
            }
            number.DOFade(0f, 0.2f).SetDelay(0.6f).Link(go);
        }

        // the stamp's letters leave one by one: alpha 1→0 and up 6 px over 0.12 s each, 0.03 s apart
        static void Scatter(TMP_Text t, float time)
        {
            t.ForceMeshUpdate();
            TMP_TextInfo info = t.textInfo;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo c = info.characterInfo[i];
                if (!c.isVisible) continue;
                float k = Mathf.Clamp01((time - i * 0.03f) / 0.12f);
                int mi = c.materialReferenceIndex, vi = c.vertexIndex;
                Color32[] cols = info.meshInfo[mi].colors32;
                Vector3[] verts = info.meshInfo[mi].vertices;
                for (int j = 0; j < 4; j++)
                {
                    cols[vi + j].a = (byte)(cols[vi + j].a * (1f - k));
                    verts[vi + j] += new Vector3(0f, 6f * k, 0f);
                }
            }
            t.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32 | TMP_VertexDataUpdateFlags.Vertices);
        }

        // ------------------------------------------------------------------ helpers

        RectTransform Group(string name)
        {
            RectTransform rt = MenuUI.Place(MenuUI.Node(name, content), 0, 0, 1920, 1080);
            Grp(rt);
            return rt;
        }

        void Hair(RectTransform parent, float y)
        {
            Image h = MenuUI.Box(parent, MenuColors.Bone.A(0.18f));
            MenuUI.Place(h.rectTransform, 160, y, 840, 1);
        }

        static CanvasGroup Grp(RectTransform rt)
        {
            CanvasGroup g = rt.GetComponent<CanvasGroup>();
            if (g == null) g = rt.gameObject.AddComponent<CanvasGroup>();
            g.blocksRaycasts = false;
            g.interactable = false;
            return g;
        }

        static void SetAlpha(RectTransform rt, float a) => Grp(rt).alpha = a;

        static Tween Fade(RectTransform rt, float a, float d)
        {
            CanvasGroup g = Grp(rt);
            g.DOKill();
            if (d <= 0f) { g.alpha = a; return DOVirtual.DelayedCall(0f, () => { }).Link(rt.gameObject); }
            return g.DOFade(a, d).Link(rt.gameObject);
        }

        static Texture2D Dash
        {
            get
            {
                if (dashTex != null) return dashTex;
                dashTex = new Texture2D(12, 1, TextureFormat.RGBA32, false) { name = "LobbyDash", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                for (int x = 0; x < 12; x++) dashTex.SetPixel(x, 0, new Color(1f, 1f, 1f, x < 6 ? 1f : 0f));
                dashTex.Apply();
                return dashTex;
            }
        }

        // Player-written text (chat, Steam names) falls back VT323 / Barlow → PT Mono (Cyrillic) → LiberationSans (§3).
        // Changes the shared font assets in memory (in the Editor this can be saved into the .asset files).
        static void EnsureFallbacks(MainMenuConfig cfg)
        {
            if (fallbacksDone) return;
            fallbacksDone = true;
            TMP_FontAsset liberation = null;
            try { liberation = TMP_Settings.defaultFontAsset; } catch (Exception) { }
            foreach (TMP_FontAsset f in new[] { cfg.crtFont, cfg.itemFont, cfg.bodyFont, cfg.boldFont })
            {
                if (f == null) continue;
                if (f.fallbackFontAssetTable == null) f.fallbackFontAssetTable = new List<TMP_FontAsset>();
                List<TMP_FontAsset> list = f.fallbackFontAssetTable;
                if (cfg.monoFont != null && cfg.monoFont != f && !list.Contains(cfg.monoFont)) list.Insert(0, cfg.monoFont);
                if (liberation != null && liberation != f && !list.Contains(liberation)) list.Add(liberation);
            }
        }

        // ====================================================================== parts

        /// <summary>One roster row (72 px): index, name (+ · SEN), signal bars + ms, status cell (§1.1, §2).</summary>
        sealed class Row
        {
            public const int VacantId = int.MinValue;
            public readonly RectTransform Rt;
            public int Id = VacantId;
            public bool Leaving;
            public bool Vacant => Id == VacantId;

            readonly LobbyPanel p;
            readonly Image backing, strike, readyFill;
            readonly RawImage dash;
            readonly TextMeshProUGUI index, name, you, vacantText, joinText, ping, waitText, readyText, caret;
            readonly Image[] bars = new Image[3];
            readonly RectTransform nameRt, waitRt, readyRt, hostRt, pingRt, readySquare;
            bool ready, isHost, local;
            string shownName = "";
            int pingMs, shownPing = int.MinValue;
            float pingAt = -99f;
            float caretUntil = -1f;
            // voice: this player's level for that member (mouse: drag the line, or the wheel over the row) and a talk mark
            readonly RectTransform volRt;
            readonly Image volTrack, volFill, volHandle, talkMark;
            readonly TextMeshProUGUI volText;
            string volName;
            int volStep = int.MinValue;
            bool talking;
            const float VolX = 210f, VolW = 200f;

            public Row(LobbyPanel p, Transform parent)
            {
                this.p = p;
                MainMenuConfig cfg = p.cfg;
                Rt = MenuUI.Place(MenuUI.Node("Row", parent), 0, RowTop, 1920, RowHeight);
                Grp(Rt);
                backing = MenuUI.Box(Rt, MenuColors.Bone.A(0f));
                MenuUI.Place(backing.rectTransform, 160, 0, 840, RowHeight);
                index = MenuUI.Text(Rt, cfg.monoFont, "01", 22, MenuColors.BoneDim);
                MenuUI.Place(index.rectTransform, 160, 26, 44, 28);

                nameRt = MenuUI.Place(MenuUI.Node("Name", Rt), 0, 0, 1920, RowHeight);
                name = MenuUI.Text(nameRt, cfg.itemFont, "", 34, MenuColors.Bone);
                MenuUI.Place(name.rectTransform, 210, 14, 380, 44);
                name.richText = false;
                name.overflowMode = TextOverflowModes.Ellipsis;
                you = MenuUI.Text(nameRt, cfg.bodyFont, "· SEN", 22, MenuColors.BoneDim);
                MenuUI.Place(you.rectTransform, 540, 26, 70, 28);
                caret = MenuUI.Text(nameRt, cfg.crtFont, "_", 30, MenuColors.Phosphor.A(0f));
                MenuUI.Place(caret.rectTransform, 210, 18, 20, 36);
                strike = MenuUI.Box(nameRt, MenuColors.Bone);
                MenuUI.Place(strike.rectTransform, 210, 35, 100, 2);
                strike.rectTransform.localScale = new Vector3(0f, 1f, 1f);
                joinText = MenuUI.Text(Rt, cfg.crtFont, "", 26, MenuColors.Phosphor.A(0.6f));
                MenuUI.Place(joinText.rectTransform, 210, 22, 380, 32);

                vacantText = MenuUI.Text(Rt, cfg.bodyFont, "BOŞ YER", 30, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 2);
                MenuUI.Place(vacantText.rectTransform, 210, 12, 380, 40);
                dash = MenuUI.Raw(Rt, Dash, MenuColors.Bone.A(0.18f));
                MenuUI.Place(dash.rectTransform, 210, 48, 790, 1);
                dash.uvRect = new Rect(0f, 0f, 790f / 12f, 1f);

                pingRt = MenuUI.Place(MenuUI.Node("Ping", Rt), 0, 0, 1920, RowHeight);
                int[] hs = { 10, 16, 22 };
                for (int i = 0; i < 3; i++)
                {
                    bars[i] = MenuUI.Box(pingRt, MenuColors.BoneDim.A(0.25f));
                    MenuUI.Place(bars[i].rectTransform, 620 + 9 * i, 48 - hs[i], 6, hs[i]);
                }
                ping = MenuUI.Text(pingRt, cfg.monoFont, "", 26, MenuColors.Phosphor, TextAlignmentOptions.TopRight);
                MenuUI.Place(ping.rectTransform, 650, 22, 120, 32);

                waitRt = MenuUI.Place(MenuUI.Node("Wait", Rt), 0, 0, 1920, RowHeight);
                RectTransform hollow = MenuUI.Place(MenuUI.Node("Hollow", waitRt), 800, 29, 14, 14);
                MenuUI.Frame(hollow, MenuColors.BoneDim);
                waitText = MenuUI.Text(waitRt, cfg.bodyFont, "BEKLİYOR", 26, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 2);
                MenuUI.Place(waitText.rectTransform, 824, 20, 180, 34);

                readyRt = MenuUI.Place(MenuUI.Node("Ready", Rt), 0, 0, 1920, RowHeight);
                readyFill = MenuUI.Box(readyRt, MenuColors.Bone);
                readySquare = readyFill.rectTransform;
                MenuUI.Place(readySquare, 800, 29, 14, 14);
                readySquare.pivot = new Vector2(0.5f, 0.5f);
                readySquare.anchoredPosition += new Vector2(7f, -7f);
                readyText = MenuUI.Text(readyRt, cfg.boldFont, "HAZIR", 26, MenuColors.Bone, TextAlignmentOptions.TopLeft, 4);
                MenuUI.Place(readyText.rectTransform, 824, 20, 180, 34);
                readyText.rectTransform.pivot = new Vector2(0f, 0.5f);
                readyText.rectTransform.anchoredPosition += new Vector2(0f, -17f);

                hostRt = MenuUI.Place(MenuUI.Node("Host", Rt), 800, 21, 140, 30);
                TextMeshProUGUI hostText = MenuUI.Text(hostRt, cfg.boldFont, "ODA SAHİBİ", 22, MenuColors.Brass, TextAlignmentOptions.TopLeft, 2);
                MenuUI.Place(hostText.rectTransform, 6, 2, 160, 28);
                hostText.ForceMeshUpdate();
                hostRt.sizeDelta = new Vector2(hostText.preferredWidth + 12f, 30f);
                MenuUI.Frame(hostRt, MenuColors.Brass.A(0.6f));

                talkMark = MenuUI.Box(Rt, MenuColors.Phosphor);
                MenuUI.Place(talkMark.rectTransform, 194, 32, 8, 8);
                talkMark.enabled = false;
                volRt = MenuUI.Place(MenuUI.Node("Volume", Rt), 0, 0, 1920, RowHeight);
                volTrack = MenuUI.Box(volRt, MenuColors.BoneDim.A(0.35f));
                MenuUI.Place(volTrack.rectTransform, VolX, 61, VolW, 3);
                volFill = MenuUI.Box(volRt, MenuColors.Red.A(0.85f));
                MenuUI.Place(volFill.rectTransform, VolX, 61, 0, 3);
                volHandle = MenuUI.Box(volRt, MenuColors.Bone);
                MenuUI.Place(volHandle.rectTransform, VolX, 56, 6, 13);
                volHandle.rectTransform.pivot = new Vector2(0.5f, 1f);
                volText = MenuUI.Text(volRt, cfg.monoFont, "", 18, MenuColors.BoneDim, TextAlignmentOptions.TopLeft);
                MenuUI.Place(volText.rectTransform, VolX + VolW + 10f, 52, 120, 20);
                volText.richText = false;
                SetAlpha(volRt, 0f);
            }

            /// <summary>Has a volume line (another member, named).</summary>
            public bool HasVolume => !Vacant && !Leaving && !local && !string.IsNullOrEmpty(volName);

            /// <summary>The mouse is on this row's volume line (a generous band around it).</summary>
            public bool VolumeHit(Vector2 mp)
            {
                if (!HasVolume || !RectTransformUtility.ScreenPointToLocalPointInRectangle(volTrack.rectTransform, mp, null, out Vector2 lp))
                    return false;
                return lp.x >= -10f && lp.x <= VolW + 60f && lp.y <= 10f && lp.y >= -16f;
            }

            /// <summary>The mouse is anywhere on this member's row.</summary>
            public bool RowHit(Vector2 mp) =>
                HasVolume && RectTransformUtility.ScreenPointToLocalPointInRectangle(backing.rectTransform, mp, null, out Vector2 lp)
                && backing.rectTransform.rect.Contains(lp);

            public void VolumeDrag(Vector2 mp)
            {
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(volTrack.rectTransform, mp, null, out Vector2 lp))
                    return;
                SetVolume(Mathf.Round(Mathf.Clamp01(lp.x / VolW) * 20f) / 20f);
            }

            public void VolumeStep(int dir) => SetVolume(Mathf.Clamp01(Mathf.Round(UnderPressure.Voice.VoiceChatSettings.PlayerVolume(volName) * 20f + dir) / 20f));

            void SetVolume(float v)
            {
                UnderPressure.Voice.VoiceChatSettings.SetPlayerVolume(volName, v);
                RefreshVolume(true);
            }

            // 50 % = normal (×1), 100 % = ×3; the readout says both
            void RefreshVolume(bool feedback)
            {
                float v = UnderPressure.Voice.VoiceChatSettings.PlayerVolume(volName);
                volFill.rectTransform.sizeDelta = new Vector2(VolW * v, 3f);
                volHandle.rectTransform.anchoredPosition = new Vector2(VolX + VolW * v, volHandle.rectTransform.anchoredPosition.y);
                volText.text = "SES %" + Mathf.RoundToInt(v * 100f) + (v <= 0.001f ? " KAPALI" : "");
                volText.color = Mathf.Abs(v - 0.5f) < 0.001f ? MenuColors.BoneDim : MenuColors.Brass;
                int step = Mathf.RoundToInt(v * 20f);
                if (feedback && step != volStep)
                {
                    p.audio.Play(MenuAudio.Cue.Slider, 0.4f, 0f);
                    volHandle.rectTransform.DOKill(true);
                    volHandle.rectTransform.DOPunchScale(new Vector3(0.4f, 0.25f, 0f), 0.15f, 4, 0.5f).Link(Rt.gameObject);
                }
                volStep = step;
            }

            public void SetSlot(int i) => index.text = (i + 1).ToString("00");

            public void SetVacant()
            {
                Id = VacantId;
                Leaving = false;
                shownName = "";
                Show(vacantText, true); Show(dash, true);
                SetAlpha(nameRt, 0f); SetAlpha(pingRt, 0f); SetAlpha(waitRt, 0f); SetAlpha(readyRt, 0f); SetAlpha(hostRt, 0f);
                joinText.text = "";
                strike.rectTransform.localScale = new Vector3(0f, 1f, 1f);
                backing.color = MenuColors.Bone.A(0f);
                caretUntil = -1f;
                caret.alpha = 0f;
                volName = null;
                SetAlpha(volRt, 0f);
                talkMark.enabled = false;
                talking = false;
                isHost = false;
                ready = false;
            }

            static void Show(Graphic g, bool on) => g.enabled = on;

            /// <summary>Draws a member; <paramref name="animate"/> plays the ready / unready motion when that flag changed.</summary>
            public void Bind(LobbyMember m, bool isLocal, bool animate, bool sound)
            {
                bool wasVacant = Vacant;
                Id = m.connectionId;
                local = isLocal;
                Show(vacantText, false); Show(dash, false);
                if (wasVacant) SetAlpha(nameRt, 1f);
                bool named = !string.IsNullOrEmpty(m.playerName);
                if (m.playerName != shownName)
                {
                    shownName = m.playerName ?? "";
                    name.text = shownName;
                }
                joinText.text = named ? "" : "BAĞLANIYOR";
                name.enabled = named;
                name.rectTransform.sizeDelta = new Vector2(local ? 320f : 380f, 44f);
                name.ForceMeshUpdate();
                float w = Mathf.Min(name.preferredWidth, local ? 320f : 380f);
                you.enabled = local && named;
                you.rectTransform.anchoredPosition = new Vector2(210f + w + 8f, you.rectTransform.anchoredPosition.y);
                strike.rectTransform.sizeDelta = new Vector2(Mathf.Max(20f, w), 2f);

                string vn = !local && named ? m.playerName : null;
                if (vn != volName || wasVacant)
                {
                    volName = vn;
                    SetAlpha(volRt, vn != null ? 1f : 0f);
                    if (vn != null) RefreshVolume(false);
                }

                pingMs = m.pingMs;
                if (wasVacant) { SetAlpha(pingRt, 1f); RefreshPing(true); }

                bool hostChanged = m.isHost != isHost || wasVacant;
                isHost = m.isHost;
                if (isHost)
                {
                    SetAlpha(hostRt, 1f); SetAlpha(waitRt, 0f); SetAlpha(readyRt, 0f);
                    ready = false;
                    return;
                }
                SetAlpha(hostRt, 0f);
                if (!hostChanged && m.isReady == ready) return;
                ready = m.isReady;
                if (!animate)
                {
                    SetAlpha(readyRt, ready ? 1f : 0f);
                    SetAlpha(waitRt, ready ? 0f : 1f);
                    readySquare.localScale = Vector3.one;
                    readyText.rectTransform.localScale = Vector3.one;
                    if (sound && !hostChanged) p.audio.Play(ready ? MenuAudio.Cue.Stamp : MenuAudio.Cue.Back, ready ? 0.35f : 0.4f);
                    return;
                }
                if (ready)
                {
                    p.audio.Play(MenuAudio.Cue.Stamp, 0.35f);
                    Fade(waitRt, 0f, 0.08f);
                    Fade(readyRt, 1f, 0.16f);
                    readySquare.DOKill();
                    readySquare.DOScale(1f, 0.16f).From(Vector3.one * 1.4f).SetEase(Ease.OutBack, 1.5f).Link(Rt.gameObject);
                    readyText.rectTransform.DOKill();
                    readyText.rectTransform.DOScale(1f, 0.16f).From(Vector3.one * 1.15f).SetEase(Ease.OutBack, 1.5f).Link(Rt.gameObject);
                }
                else
                {
                    p.audio.Play(MenuAudio.Cue.Back, 0.4f);
                    Fade(readyRt, 0f, 0.1f);
                    Fade(waitRt, 1f, 0.12f).SetDelay(0.1f);
                }
            }

            /// <summary>A player joined after the page was shown: the name types in with a riding caret, the backing flashes.</summary>
            public void PlayJoin(bool calm)
            {
                GameObject g = Rt.gameObject;
                backing.DOKill();
                backing.color = MenuColors.Bone.A(0.08f);
                backing.DOFade(0f, 0.4f).Link(g);
                if (calm) return;
                SetAlpha(pingRt, 0f);
                Fade(pingRt, 1f, 0.2f).SetDelay(0.2f);
                foreach (RectTransform s in new[] { waitRt, readyRt, hostRt })
                {
                    CanvasGroup cg = Grp(s);
                    float a = cg.alpha;
                    cg.alpha = 0f;
                    cg.DOFade(a, 0.2f).SetDelay(0.2f).Link(g);
                }
                int len = Mathf.Max(1, name.text.Length);
                float dur = Mathf.Min(0.45f, len * 0.03f);
                name.maxVisibleCharacters = 0;
                caret.color = MenuColors.Phosphor;
                int typed = 0;
                DOTween.To(() => typed, v => { typed = v; name.maxVisibleCharacters = v; PlaceCaret(v); }, len, dur)
                    .SetEase(Ease.Linear).Link(g)
                    .OnComplete(() =>
                    {
                        name.maxVisibleCharacters = 99999;
                        caretUntil = Now + 0.6f;   // blinks twice (0.15 s on/off), then goes
                    });
            }

            void PlaceCaret(int visible)
            {
                name.ForceMeshUpdate();
                float x = 0f;
                TMP_TextInfo info = name.textInfo;
                int last = Mathf.Min(visible, info.characterCount) - 1;
                if (last >= 0) x = info.characterInfo[last].xAdvance;
                caret.rectTransform.anchoredPosition = new Vector2(210f + Mathf.Min(x, 380f) + 2f, caret.rectTransform.anchoredPosition.y);
            }

            /// <summary>A player left: a strike draws across the name, holds, the row fades, then <paramref name="done"/>.</summary>
            public void PlayLeave(bool calm, Action done)
            {
                Leaving = true;
                GameObject g = Rt.gameObject;
                Sequence s = DOTween.Sequence().Link(g);
                if (calm) strike.rectTransform.localScale = Vector3.one;
                else s.Append(strike.rectTransform.DOScaleX(1f, 0.2f).SetEase(Ease.OutCubic));
                s.AppendInterval(0.5f);
                if (!calm) s.Append(Grp(Rt).DOFade(0f, 0.2f));
                s.OnComplete(() => done());
            }

            public void Tick(float now)
            {
                if (Vacant || Leaving) return;
                if (joinText.text.Length > 0) joinText.text = "BAĞLANIYOR" + new string('.', 1 + (int)(now / 0.4f) % 3);
                if (caretUntil > 0f)
                {
                    float left = caretUntil - now;
                    caret.alpha = left <= 0f ? 0f : ((int)(left / 0.15f) % 2 == 0 ? 0f : 1f);
                    if (left <= 0f) caretUntil = -1f;
                }
                if (now - pingAt >= 2f) RefreshPing(false);
                bool talk = UnderPressure.Voice.VoiceChatRuntime.IsSpeaking(Id);
                if (talk != talking)
                {
                    talking = talk;
                    name.DOColor(talk ? MenuColors.Phosphor : MenuColors.Bone, 0.08f).Link(Rt.gameObject);
                }
                talkMark.enabled = talking && (int)(now / 0.18f) % 2 == 0;   // blinks while the voice comes in
            }

            // ping tiers: good < 80 ms (3 bars, phosphor), mid 80-149 (2, brass), bad ≥ 150 (1, red-hot); host "—"
            void RefreshPing(bool force)
            {
                foreach (LobbyMember m in UPNetworkManager.Members) if (m.connectionId == Id) { pingMs = m.pingMs; break; }
                pingAt = Now;
                if (isHost)
                {
                    ping.text = "—";
                    ping.color = MenuColors.BoneDim;
                    foreach (Image b in bars) b.enabled = false;
                    shownPing = 0;
                    return;
                }
                if (!force && pingMs == shownPing) return;
                shownPing = pingMs;
                int tier = pingMs < 80 ? 3 : pingMs < 150 ? 2 : 1;
                Color c = tier == 3 ? MenuColors.Phosphor : tier == 2 ? MenuColors.Brass : MenuColors.RedHot;
                ping.text = pingMs + " ms";
                ping.color = c;
                for (int i = 0; i < 3; i++)
                {
                    bars[i].enabled = true;
                    bars[i].color = i < tier ? c : MenuColors.BoneDim.A(0.25f);
                }
            }

            public void Destroy() => UnityEngine.Object.Destroy(Rt.gameObject);
        }

        /// <summary>One chat log line: a name and a message (two texts, rich text off) or a system line (§3).</summary>
        sealed class ChatEntry
        {
            public readonly RectTransform Rt;
            public readonly float Height;
            public float Bottom;
            readonly TextMeshProUGUI msg;
            readonly bool system;

            public ChatEntry(LobbyPanel p, RectTransform parent, ChatLineMessage line)
            {
                MainMenuConfig cfg = p.cfg;
                system = line.isSystem;
                Rt = MenuUI.Node("Line", parent);
                Rt.anchorMin = Rt.anchorMax = Vector2.zero;
                Rt.pivot = Vector2.zero;
                float nameW = 0f;
                if (!system)
                {
                    TextMeshProUGUI who = MenuUI.Text(Rt, cfg.crtFont, Trunc(line.playerName, 16) + ">", 28, MenuColors.Bone);
                    who.richText = false;
                    nameW = who.GetPreferredValues().x;
                    PlaceIn(who.rectTransform, 0f, nameW + 2f);
                }
                float x = system ? 0f : nameW + 8f;
                float w = Mathf.Max(80f, 840f - x);
                msg = MenuUI.Text(Rt, cfg.crtFont, system ? "> " + line.text : line.text, 28,
                    system ? MenuColors.Phosphor.A(0.55f) : MenuColors.Phosphor.A(0.85f));
                msg.richText = false;
                msg.textWrappingMode = TextWrappingModes.Normal;
                float h = Mathf.Max(32f, msg.GetPreferredValues(msg.text, w, 0f).y + 2f);
                PlaceIn(msg.rectTransform, x, w);
                Height = Mathf.Ceil(h / 32f) * 32f;
                Rt.sizeDelta = new Vector2(840f, Height);
                Rt.anchoredPosition = new Vector2(0f, 0f);
            }

            void PlaceIn(RectTransform rt, float x, float w)
            {
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(x, 0f);
                rt.sizeDelta = new Vector2(w, 400f);
            }

            public void Show(bool calm)
            {
                if (calm) return;
                GameObject g = Rt.gameObject;
                CanvasGroup cg = Grp(Rt);
                cg.alpha = 0f;
                cg.DOFade(1f, 0.12f).SetEase(Ease.OutQuad).Link(g);
                Rt.anchoredPosition = new Vector2(0f, -8f);
                Rt.DOAnchorPosY(0f, 0.12f).SetEase(Ease.OutQuad).Link(g);
                if (system) return;
                int len = msg.text.Length;
                msg.maxVisibleCharacters = 0;
                DOTween.To(() => msg.maxVisibleCharacters, v => msg.maxVisibleCharacters = v, len, Mathf.Min(0.25f, len * 0.008f))
                    .SetEase(Ease.Linear).Link(g);
            }
        }

        /// <summary>A lobby button (UX §4.3 look) that stays focusable while blocked, so the status line can say why (§2).</summary>
        sealed class LobbyButton : MenuFocusable
        {
            readonly LobbyPanel p;
            readonly Image fill, bar;
            readonly List<Image> frame = new List<Image>();
            TextMeshProUGUI text, spare;
            readonly Action onPress;
            public Func<string> Blocked;
            bool painted, paintedUsable, paintedSel;

            public LobbyButton(LobbyPanel p, Transform parent, string caption, float x, float y, float w, Action onPress)
            {
                this.p = p;
                this.onPress = onPress;
                Root = MenuUI.Place(MenuUI.Node("Button_" + caption, parent), x, y, w, 56);
                fill = MenuUI.Box(Root, MenuColors.Red.A(0f));
                MenuUI.Stretch(fill.rectTransform);
                MenuUI.Frame(Root, MenuColors.Bone.A(0.3f));
                foreach (Image i in Root.GetComponentsInChildren<Image>()) if (i != fill) frame.Add(i);
                bar = MenuUI.Box(Root, MenuColors.Red);
                MenuUI.Place(bar.rectTransform, -11, 8, 3, 40);
                bar.enabled = false;
                text = MenuUI.Text(Root, p.cfg.itemFont, caption, 30, MenuColors.Bone, TextAlignmentOptions.Center, 3);
                MenuUI.Stretch(text.rectTransform);
                spare = MenuUI.Text(Root, p.cfg.itemFont, "", 30, MenuColors.Bone.A(0f), TextAlignmentOptions.Center, 3);
                MenuUI.Stretch(spare.rectTransform);
                Root.pivot = new Vector2(0.5f, 0.5f);
                Root.anchoredPosition += new Vector2(w * 0.5f, -28f);
                Enabled = true;   // always reachable by the shared selection; Blocked decides what a press does
            }

            /// <summary>Why it cannot be pressed now (shown on the status line while focused), or null.</summary>
            public string Reason => Blocked?.Invoke();
            bool Usable => string.IsNullOrEmpty(Reason);

            public void SetLabel(string caption, bool animate)
            {
                if (text.text == caption) return;
                GameObject g = Root.gameObject;
                (text, spare) = (spare, text);
                text.text = caption;
                text.DOKill(); spare.DOKill();
                if (!animate) { text.alpha = 1f; spare.alpha = 0f; return; }
                text.alpha = 0f;
                text.DOFade(1f, 0.1f).Link(g);
                spare.DOFade(0f, 0.1f).Link(g);
            }

            public void Refresh() => Paint(false);

            void Paint(bool animate)
            {
                bool usable = Usable;
                if (painted && usable == paintedUsable && Selected == paintedSel) return;
                painted = true; paintedUsable = usable; paintedSel = Selected;
                GameObject g = Root.gameObject;
                float d = animate ? 0.12f : 0f;
                Color tc = usable ? MenuColors.Bone : MenuColors.Disabled;
                text.color = tc.A(text.color.a);
                spare.color = tc.A(spare.color.a);
                Color fc = usable ? MenuColors.Bone.A(Selected ? 1f : 0.3f) : Selected ? MenuColors.Bone : MenuColors.Disabled.A(0.4f);
                foreach (Image f in frame) { f.DOKill(); if (d > 0f) f.DOColor(fc, d).Link(g); else f.color = fc; }
                fill.DOKill();
                float fa = Selected && usable ? 0.85f : 0f;
                if (d > 0f) fill.DOFade(fa, d).SetEase(Ease.OutQuad).Link(g); else fill.color = fill.color.A(fa);
                bar.enabled = Selected && !usable;   // focused + blocked: the frame and this bar carry the focus
            }

            protected override void OnSelected(bool on, bool instant)
            {
                Paint(!instant);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
            }

            public override void Press()
            {
                if (!Usable) { Audio?.Play(MenuAudio.Cue.Denied, 0.4f); return; }
                Root.localScale = Vector3.one * 0.95f;
                Root.DOScale(1f, 0.14f).SetEase(Ease.OutBack).Link(Root.gameObject);
                Audio?.Play(MenuAudio.Cue.Select, 0.7f, 0.03f);
                onPress?.Invoke();
            }
        }

        /// <summary>
        /// The chat input (§2, §4): one line of up to 120 characters, read straight from the Input System's text events
        /// (<see cref="Keyboard.onTextInput"/>), so it needs no EventSystem and no TMP_InputField (which got no keys on
        /// this code-built menu). Focused: a bone frame and the red bar; typing: a blinking phosphor caret, Backspace
        /// (held: repeats), Ctrl+V pastes, a counter shows the length. Rich text never applies. Writing needs a keyboard;
        /// A on a gamepad says so.
        /// </summary>
        sealed class ChatField : MenuFocusable
        {
            readonly LobbyPanel p;
            readonly TextMeshProUGUI text, placeholder, counter;
            readonly Image bar;
            readonly List<Image> frame = new List<Image>();
            readonly System.Text.StringBuilder buffer = new System.Text.StringBuilder();
            int openFrame = -10, closeFrame = -10;
            float backspaceNext;
            bool lastPad, hooked;
            Keyboard hookedKeyboard;
            public bool Typing { get; private set; }

            public ChatField(LobbyPanel p, Transform parent)
            {
                this.p = p;
                MainMenuConfig cfg = p.cfg;
                Root = MenuUI.Place(MenuUI.Node("ChatInput", parent), 160, 800, 840, 48);
                MenuUI.Frame(Root, MenuColors.Bone.A(0.3f));
                foreach (Image i in Root.GetComponentsInChildren<Image>()) frame.Add(i);
                bar = MenuUI.Box(Root, MenuColors.Red);
                MenuUI.Place(bar.rectTransform, -24, 4, 3, 40);
                bar.enabled = false;
                counter = MenuUI.Text(Root, cfg.monoFont, "", 22, MenuColors.BoneDim, TextAlignmentOptions.Right);
                MenuUI.Place(counter.rectTransform, 680, 0, 150, 48);

                RectTransform viewport = MenuUI.Node("Viewport", Root);
                MenuUI.Place(viewport, 16, 0, 650, 48);
                viewport.gameObject.AddComponent<RectMask2D>();
                text = MenuUI.Text(viewport, cfg.crtFont, "", 28, MenuColors.Phosphor, TextAlignmentOptions.Left);
                MenuUI.Stretch(text.rectTransform);
                text.richText = false;
                placeholder = MenuUI.Text(viewport, cfg.crtFont, "", 28, MenuColors.Phosphor.A(0.45f), TextAlignmentOptions.Left);
                MenuUI.Stretch(placeholder.rectTransform);
                SetPlaceholder(false);
            }

            public string Text => buffer.ToString();
            public bool JustOpened => Time.frameCount <= openFrame;
            public bool JustClosed => Time.frameCount <= closeFrame + 1;

            void SetPlaceholder(bool pad) =>
                placeholder.text = Typing || buffer.Length > 0 ? "" : pad ? "> SOHBET: KLAVYE" : "> ENTER / T: YAZ";

            public void Tick(bool pad, bool counting)
            {
                if (pad != lastPad) { lastPad = pad; SetPlaceholder(pad); }
                if (!Typing) return;
                Keyboard kb = Keyboard.current;
                if (kb != hookedKeyboard) Hook(true);   // a keyboard plugged in or swapped while typing
                if (kb != null)
                {
                    // Backspace: once on press, then repeating after 0.4 s while held
                    if (kb.backspaceKey.wasPressedThisFrame) { Erase(); backspaceNext = Time.unscaledTime + 0.4f; }
                    else if (kb.backspaceKey.isPressed && Time.unscaledTime >= backspaceNext) { Erase(); backspaceNext = Time.unscaledTime + 0.04f; }
                    bool ctrl = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed;
                    if (ctrl && kb.vKey.wasPressedThisFrame) Insert(GUIUtility.systemCopyBuffer);
                }
                Redraw();
            }

            public void StartTyping()
            {
                if (Typing) return;
                if (!p.CanType) { Audio?.Play(MenuAudio.Cue.Denied, 0.4f); return; }
                Typing = true;
                openFrame = Time.frameCount;
                Hook(true);
                SetPlaceholder(lastPad);
                Redraw();
                Paint(true);
                Audio?.Play(MenuAudio.Cue.Hover, 0.3f, 0.04f);
            }

            /// <summary>Closes typing; <paramref name="clear"/> drops the draft (Esc, sent).</summary>
            public void StopTyping(bool clear)
            {
                if (clear) buffer.Clear();
                if (!Typing) { Redraw(); SetPlaceholder(lastPad); return; }
                Typing = false;
                closeFrame = Time.frameCount;
                Hook(false);
                counter.text = "";
                Redraw();
                SetPlaceholder(lastPad);
                Paint(true);
                Audio?.Play(MenuAudio.Cue.Hover, 0.3f, 0.04f);
            }

            /// <summary>Kept for the panel's typing loop; the text events need no focus.</summary>
            public void KeepFocus() { }

            /// <summary>Unhooks the text events (the page is closing).</summary>
            public void Dispose() => Hook(false);

            void Hook(bool on)
            {
                if (hooked && hookedKeyboard != null) hookedKeyboard.onTextInput -= OnChar;
                hooked = false;
                hookedKeyboard = null;
                if (!on || Keyboard.current == null) return;
                hookedKeyboard = Keyboard.current;
                hookedKeyboard.onTextInput += OnChar;
                hooked = true;
            }

            void OnChar(char c)
            {
                if (!Typing || Time.frameCount <= openFrame) return;   // the T / Enter that opened typing never lands
                if (char.IsControl(c)) return;                        // Enter, Esc, Backspace and friends are keys, not text
                Insert(c.ToString());
            }

            void Insert(string s)
            {
                if (string.IsNullOrEmpty(s)) return;
                foreach (char c in s)
                {
                    if (buffer.Length >= ChatLimit) { Audio?.Play(MenuAudio.Cue.Denied, 0.3f); break; }
                    if (char.IsControl(c)) continue;
                    buffer.Append(c);
                }
                Redraw();
            }

            void Erase()
            {
                if (buffer.Length == 0) return;
                int n = 1;
                // keep surrogate pairs whole
                if (buffer.Length >= 2 && char.IsLowSurrogate(buffer[buffer.Length - 1]) && char.IsHighSurrogate(buffer[buffer.Length - 2])) n = 2;
                buffer.Length -= n;
                Redraw();
            }

            void Redraw()
            {
                bool caretOn = Typing && Mathf.Repeat(Time.unscaledTime, 1f) < 0.5f;   // 0.5 s on, 0.5 s off
                string body = buffer.ToString();
                text.text = Typing ? body + (caretOn ? "_" : " ") : body;
                // long drafts scroll: the end of the line stays in view
                text.ForceMeshUpdate();
                text.alignment = text.preferredWidth > text.rectTransform.rect.width ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
                if (Typing)
                {
                    int n = buffer.Length;
                    counter.text = n + "/" + ChatLimit;
                    counter.color = n >= 110 ? MenuColors.Brass : MenuColors.BoneDim;
                }
            }

            void Paint(bool animate)
            {
                GameObject g = Root.gameObject;
                bool lit = Selected || Typing;
                Color fc = MenuColors.Bone.A(lit ? 1f : 0.3f);
                foreach (Image f in frame) { f.DOKill(); if (animate && !GameSettings.ReducedMotion) f.DOColor(fc, 0.1f).Link(g); else f.color = fc; }
                bar.enabled = lit;
            }

            protected override void OnSelected(bool on, bool instant)
            {
                Paint(!instant);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
            }

            public override void Press()
            {
                if (p.host.LobbyPad)
                {
                    // gamepad-only play covers everything but writing chat (§4)
                    Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
                    p.Info("> SOHBET İÇİN KLAVYE GEREKİR");
                    return;
                }
                StartTyping();
            }
        }
    }
}
