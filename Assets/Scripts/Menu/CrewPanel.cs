using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The cabin's crew panel (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): opened by the two push buttons on the
    /// aft door (or F2 for inviting), in the main menu's look — a dossier card with a red rule, stencil-free Barlow
    /// headings, Cyrillic file codes, phosphor status lines and the same selection, sounds and tweens. Two lists:
    /// ARKADAŞ DAVET ET (online Steam friends, a click sends the invite to this boat's room) and OYUNA KATIL (friends
    /// playing now in a room this player may board, a click joins it). Local UI; the Steam work is SteamLobby's.
    /// </summary>
    public sealed class CrewPanel : MonoBehaviour
    {
        public enum Mode { Invite, Join }

        /// <summary>The look (fonts) the panel is built with; set by the aft door's buttons.</summary>
        public static MainMenuConfig Config;
        static CrewPanel open;

        public static bool IsOpen => open != null;
        public static bool CanOpen => Config != null;

        const int VisibleRows = 8;
        const float RowH = 58f;

        Mode mode;
        MenuAudio audioFx;
        RectTransform canvasRt, card, rowsRoot;
        CanvasGroup group;
        Image dim;
        TextMeshProUGUI status, empty;
        readonly List<FriendRow> rows = new List<FriendRow>();
        readonly List<MenuFocusable> focus = new List<MenuFocusable>();
        MenuButton refreshBtn, steamBtn, closeBtn;
        int sel = -1, scroll;
        float nextRefresh;
        string listKey = "";
        readonly HashSet<ulong> invited = new HashSet<ulong>();
        CursorLockMode lockBefore;
        bool cursorBefore, closing;
        int heldDir;
        float heldNext;
        Vector2 lastMouse;

        public static void Open(Mode m)
        {
            if (Config == null) return;
            if (open != null)
            {
                if (open.mode == m) return;
                open.CloseNow();
            }
            var go = new GameObject("CrewPanel");
            var p = go.AddComponent<CrewPanel>();
            p.mode = m;
            open = p;
            p.Build();
        }

        public static void CloseAny() => open?.Close();

        // ------------------------------------------------------------------ build

        void Build()
        {
            MenuUI.Cfg = Config;
            lockBefore = Cursor.lockState;
            cursorBefore = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 70;   // over the crosshair HUD and the danger markers
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            canvasRt = (RectTransform)transform;
            group = gameObject.AddComponent<CanvasGroup>();
            audioFx = MenuAudio.Create(transform, Config, uiOnly: true);

            dim = MenuUI.Box(canvasRt, new Color(0f, 0f, 0f, 0f));
            MenuUI.Stretch(dim.rectTransform);
            dim.DOFade(0.6f, 0.15f).Link(gameObject);

            card = MenuUI.Node("Card", canvasRt);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(980f, 800f);
            card.anchoredPosition = Vector2.zero;
            Image bg = MenuUI.Box(card, MenuColors.Ink.A(0.95f));
            MenuUI.Stretch(bg.rectTransform);
            MenuUI.Frame(card, MenuColors.Bone.A(0.18f));
            Image rule = MenuUI.Box(card, MenuColors.Red);
            MenuUI.Place(rule.rectTransform, 0, 0, 980, 3);

            bool invite = mode == Mode.Invite;
            RawImage star = MenuUI.Raw(card, MenuUI.Star, MenuColors.Red);
            MenuUI.Place(star.rectTransform, 48, 48, 28, 28);
            TextMeshProUGUI title = MenuUI.Text(card, Config.boldFont, invite ? "ARKADAŞ DAVET ET" : "OYUNA KATIL", 52, MenuColors.Bone, TextAlignmentOptions.TopLeft, 4);
            MenuUI.Place(title.rectTransform, 92, 30, 600, 64);
            TextMeshProUGUI cyr = MenuUI.Text(card, Config.monoFont, invite ? "ПРИГЛАСИТЬ ТОВАРИЩА" : "ПРИСОЕДИНИТЬСЯ К ЭКИПАЖУ", 22, MenuColors.BoneDim, TextAlignmentOptions.TopLeft, 8);
            MenuUI.Place(cyr.rectTransform, 96, 96, 600, 30);
            TextMeshProUGUI file = MenuUI.Text(card, Config.monoFont, "ДЕЛО № 0417-С / ЭКИПАЖ", 22, MenuColors.BoneDim, TextAlignmentOptions.TopRight, 4);
            MenuUI.Place(file.rectTransform, 560, 40, 380, 30);
            status = MenuUI.Text(card, Config.crtFont, "", 28, MenuColors.Phosphor.A(0.85f));
            MenuUI.Place(status.rectTransform, 48, 140, 880, 34);
            Image hair = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair.rectTransform, 48, 182, 884, 1);

            rowsRoot = MenuUI.Place(MenuUI.Node("Rows", card), 48, 196, 884, VisibleRows * RowH);
            rowsRoot.gameObject.AddComponent<RectMask2D>();
            empty = MenuUI.Text(rowsRoot, Config.crtFont, "", 30, MenuColors.Phosphor.A(0.7f), TextAlignmentOptions.Center);
            empty.textWrappingMode = TextWrappingModes.Normal;
            MenuUI.Place(empty.rectTransform, 40, 140, 804, 160);

            Image hair2 = MenuUI.Box(card, MenuColors.Bone.A(0.18f));
            MenuUI.Place(hair2.rectTransform, 48, 196 + VisibleRows * RowH + 12, 884, 1);
            float by = 196 + VisibleRows * RowH + 34;
            refreshBtn = new MenuButton(card, "YENİLE", 48, by, 190, () => Refresh(true)) { Audio = audioFx };
            if (invite)
                steamBtn = new MenuButton(card, "STEAM PENCERESİ", 260, by, 290, () => SteamLobby.OpenInviteOverlay()) { Audio = audioFx };
            closeBtn = new MenuButton(card, "KAPAT", 742, by, 190, Close) { Audio = audioFx };
            TextMeshProUGUI hint = MenuUI.Text(card, Config.crtFont, "↑↓ SEÇ   ENTER ONAYLA   ESC KAPAT", 24, MenuColors.Phosphor.A(0.55f), TextAlignmentOptions.TopRight);
            MenuUI.Place(hint.rectTransform, 380, 766, 552, 28);

            card.localScale = Vector3.one * 0.94f;
            group.alpha = 0f;
            group.DOFade(1f, 0.18f).Link(gameObject);
            card.DOScale(1f, 0.2f).SetEase(Ease.OutBack, 1.2f).Link(gameObject);
            audioFx.Play(MenuAudio.Cue.Page, 0.6f, 0f);
            Refresh(true);
        }

        // ------------------------------------------------------------------ list

        void Refresh(bool force)
        {
            nextRefresh = Time.unscaledTime + 3f;
            bool invite = mode == Mode.Invite;
            var entries = new List<(ulong id, string name, string state, string action, bool can)>();
            string emptyText = "";
            if (!SteamBootstrap.Ready)
            {
                status.text = "> STEAM KAPALI";
                emptyText = "Steam çalışmıyor.\nSteam'i açıp oyunu yeniden başlat.";
            }
            else if (invite)
            {
                if (!SteamLobby.InLobby)
                {
                    status.text = Mirror.NetworkServer.active ? "> ODA HAZIRLANIYOR..." : "> BAŞKASININ DENİZALTISINDASIN";
                    emptyText = Mirror.NetworkServer.active ? "Steam odası hazırlanıyor, birazdan dene." : "Davet etmek için kendi denizaltının sahibi olmalısın.";
                }
                else
                {
                    int crew = Mirror.NetworkServer.active ? Mirror.NetworkServer.connections.Count : 2;
                    status.text = $"> ODA HAZIR · MÜRETTEBAT {crew}/2";
                    foreach (SteamLobby.Friend f in SteamLobby.OnlineFriends())
                    {
                        ulong id = f.id.m_SteamID;
                        string state = f.inRoom ? "ODADA" : invited.Contains(id) ? "DAVET EDİLDİ" : f.inThisGame ? "OYUNDA" : "ÇEVRİMİÇİ";
                        entries.Add((id, f.name, state, f.inRoom ? "" : invited.Contains(id) ? "TEKRAR ›" : "DAVET ET ›", !f.inRoom));
                    }
                    emptyText = "Çevrimiçi arkadaş yok.";
                }
            }
            else
            {
                status.text = SteamLobby.Joining ? "> KATILINIYOR..." : "> OYUNDA OLAN ARKADAŞLAR";
                foreach (SteamLobby.JoinableFriend f in SteamLobby.JoinableFriends())
                    entries.Add((f.lobby.m_SteamID, f.name, "DENİZALTISI AÇIK", "KATIL ›", true));
                emptyText = "Şu an oynayan arkadaşın yok.\nArkadaşın oyunu açınca burada görünür.";
            }
            if (!string.IsNullOrEmpty(SteamLobby.LastError))
                status.text += "   ! " + SteamLobby.LastError.ToUpperInvariant();

            string key = string.Join("|", entries.ConvertAll(e => e.id + e.state));
            if (!force && key == listKey) return;
            bool first = listKey.Length == 0 || force;
            listKey = key;

            ulong keepId = sel >= 0 && sel < focus.Count && focus[sel] is FriendRow fr ? fr.Id : 0;
            foreach (FriendRow r in rows) Destroy(r.Root.gameObject);
            rows.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                var row = new FriendRow(rowsRoot, e.id, e.name, e.state, e.action, e.can, OnRow) { Audio = audioFx };
                rows.Add(row);
                if (first)
                {
                    CanvasGroup g = row.Root.gameObject.AddComponent<CanvasGroup>();
                    g.alpha = 0f;
                    g.DOFade(1f, 0.15f).SetDelay(0.06f + 0.03f * Mathf.Min(i, 10)).Link(row.Root.gameObject);
                }
            }
            empty.text = entries.Count == 0 ? emptyText : "";
            focus.Clear();
            focus.AddRange(rows);
            focus.Add(refreshBtn);
            if (steamBtn != null) { focus.Add(steamBtn); steamBtn.SetEnabled(SteamBootstrap.OverlayAvailable && SteamLobby.InLobby); }
            focus.Add(closeBtn);
            sel = -1;
            int keep = rows.FindIndex(r => r.Id == keepId);
            Select(keep >= 0 ? keep : 0, true);
            Layout();
        }

        void OnRow(FriendRow r)
        {
            if (!r.CanAct) { audioFx.Play(MenuAudio.Cue.Denied, 0.4f); return; }
            if (mode == Mode.Invite)
            {
                if (SteamLobby.Invite(new Steamworks.CSteamID(r.Id)))
                {
                    invited.Add(r.Id);
                    audioFx.Play(MenuAudio.Cue.Stamp, 0.7f);
                    r.Stamp("DAVET EDİLDİ");
                }
                else audioFx.Play(MenuAudio.Cue.Denied, 0.4f);
            }
            else
            {
                audioFx.Play(MenuAudio.Cue.Select, 0.8f, 0f);
                r.Stamp("KATILINIYOR...");
                var lobby = new Steamworks.CSteamID(r.Id);
                DOVirtual.DelayedCall(0.45f, () =>
                {
                    Close();
                    SteamLobby.Instance?.JoinFromInvite(lobby);
                }).Link(gameObject);
            }
        }

        void Layout()
        {
            scroll = Mathf.Clamp(scroll, 0, Mathf.Max(0, rows.Count - VisibleRows));
            for (int i = 0; i < rows.Count; i++)
            {
                RectTransform rt = rows[i].Root;
                rt.DOKill();
                rt.DOAnchorPosY(-(i - scroll) * RowH, 0.14f).SetEase(Ease.OutCubic).Link(rt.gameObject);
            }
        }

        // ------------------------------------------------------------------ selection and input

        void Select(int i, bool instant = false)
        {
            if (focus.Count == 0) return;
            i = Mathf.Clamp(i, 0, focus.Count - 1);
            if (i == sel && focus[i].Selected) return;
            if (sel >= 0 && sel < focus.Count) focus[sel].SetSelected(false, instant);
            sel = i;
            focus[sel].SetSelected(true, instant);
            if (sel < rows.Count)
            {
                if (sel < scroll) { scroll = sel; Layout(); }
                else if (sel >= scroll + VisibleRows) { scroll = sel - VisibleRows + 1; Layout(); }
            }
        }

        void Move(int dir)
        {
            for (int n = 1; n <= focus.Count; n++)
            {
                int j = sel + dir * n;
                if (j < 0 || j >= focus.Count) return;
                if (focus[j].Enabled) { Select(j); return; }
            }
        }

        void Update()
        {
            if (closing) return;
            if (Time.unscaledTime >= nextRefresh) Refresh(false);
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad pad = Gamepad.current;
            // keep the cursor free while the panel is open (the player's motor would lock it on a click)
            if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

            if (mouse != null)
            {
                Vector2 mp = mouse.position.ReadValue();
                bool moved = (mp - lastMouse).sqrMagnitude > 4f;
                lastMouse = mp;
                if (moved)
                    for (int i = 0; i < focus.Count; i++)
                        if (focus[i].Enabled && Visible(i) && focus[i].Contains(mp, null)) { if (i != sel) Select(i); break; }
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    bool hit = false;
                    for (int i = 0; i < focus.Count; i++)
                        if (Visible(i) && focus[i].Contains(mp, null)) { Select(i); focus[i].Press(); hit = true; break; }
                    if (!hit && !RectTransformUtility.RectangleContainsScreenPoint(card, mp, null)) Close();   // a click outside closes
                }
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.1f && rows.Count > VisibleRows) { scroll -= (int)Mathf.Sign(wheel); Layout(); }
                if (mouse.rightButton.wasPressedThisFrame) Close();
            }
            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) ||
                           (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool back = (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (back) { Close(); return; }
            if (confirm && sel >= 0 && sel < focus.Count) focus[sel].Press();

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
            int dir = v != 0 ? v : h;
            if (dir == 0) { heldDir = 0; return; }
            if (dir != heldDir) { heldDir = dir; heldNext = Time.unscaledTime + 0.35f; }
            else if (Time.unscaledTime < heldNext) return;
            else heldNext = Time.unscaledTime + 0.12f;
            if (v != 0) Move(v);
            else if (sel >= rows.Count) Move(h);   // the buttons sit side by side
        }

        bool Visible(int i) => i >= rows.Count || (i >= scroll && i < scroll + VisibleRows);

        void Close()
        {
            if (closing) return;
            closing = true;
            audioFx.Play(MenuAudio.Cue.Back, 0.6f, 0.03f);
            group.DOFade(0f, 0.14f).Link(gameObject).OnComplete(CloseNow);
            card.DOScale(0.96f, 0.14f).Link(gameObject);
        }

        void CloseNow()
        {
            if (open == this) open = null;
            Cursor.lockState = lockBefore;
            Cursor.visible = cursorBefore;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (open == this)
            {
                open = null;
                Cursor.lockState = lockBefore;
                Cursor.visible = cursorBefore;
            }
        }

        // ------------------------------------------------------------------ a friend in the list

        sealed class FriendRow : MenuFocusable
        {
            public readonly ulong Id;
            public readonly bool CanAct;
            readonly TextMeshProUGUI name, state, action;
            readonly Image bar, backing;
            readonly Action<FriendRow> onPress;

            public FriendRow(Transform parent, ulong id, string friend, string stateText, string actionText, bool can, Action<FriendRow> onPress)
            {
                Id = id;
                CanAct = can;
                this.onPress = onPress;
                Root = MenuUI.Place(MenuUI.Node("Friend_" + friend, parent), 0, 0, 884, RowH - 6);
                backing = MenuUI.Box(Root, MenuColors.Bone.A(0f));
                MenuUI.Stretch(backing.rectTransform);
                bar = MenuUI.Box(Root, MenuColors.Red);
                MenuUI.Place(bar.rectTransform, 0, 8, 4, RowH - 22);
                bar.rectTransform.localScale = new Vector3(1f, 0f, 1f);
                name = MenuUI.Text(Root, Config.itemFont, friend, 32, MenuColors.BoneDim, TextAlignmentOptions.Left, 2);
                MenuUI.Place(name.rectTransform, 24, 0, 420, RowH - 6);
                name.overflowMode = TextOverflowModes.Ellipsis;
                state = MenuUI.Text(Root, Config.crtFont, stateText, 26, MenuColors.Phosphor.A(0.75f), TextAlignmentOptions.Left);
                MenuUI.Place(state.rectTransform, 470, 0, 220, RowH - 6);
                action = MenuUI.Text(Root, Config.boldFont, actionText, 26, MenuColors.BoneDim.A(0.6f), TextAlignmentOptions.Right, 3);
                MenuUI.Place(action.rectTransform, 690, 0, 180, RowH - 6);
            }

            protected override void OnSelected(bool on, bool instant)
            {
                GameObject go = Root.gameObject;
                float d = instant ? 0f : 0.12f;
                name.DOColor(on ? MenuColors.Bone : MenuColors.BoneDim, d).Link(go);
                name.rectTransform.DOAnchorPosX(on ? 34f : 24f, instant ? 0f : 0.16f).SetEase(Ease.OutCubic).Link(go);
                bar.rectTransform.DOScaleY(on ? 1f : 0f, d).SetEase(Ease.OutCubic).Link(go);
                backing.DOFade(on ? 0.05f : 0f, d).Link(go);
                action.DOColor(on && CanAct ? MenuColors.RedHot : MenuColors.BoneDim.A(0.6f), d).Link(go);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.4f, 0.06f);
            }

            public override void Press()
            {
                Root.localScale = Vector3.one * 0.98f;
                Root.DOScale(1f, 0.14f).SetEase(Ease.OutBack, 3f).Link(Root.gameObject);
                bar.rectTransform.DOPunchScale(new Vector3(0f, 0.3f, 0f), 0.2f, 6, 0.5f).Link(Root.gameObject);
                onPress?.Invoke(this);
            }

            /// <summary>The state changes with a stamp-like thump.</summary>
            public void Stamp(string text)
            {
                state.text = text;
                state.color = MenuColors.RedHot;
                state.rectTransform.localScale = Vector3.one * 1.4f;
                state.rectTransform.DOScale(1f, 0.16f).SetEase(Ease.OutBack, 1.5f).Link(Root.gameObject);
                action.text = "";
            }
        }
    }
}
