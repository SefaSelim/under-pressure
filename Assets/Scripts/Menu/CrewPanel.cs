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
    /// The cabin's crew terminal (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): opened by the two push buttons on
    /// the aft door (or F2), styled like an old Soviet field terminal / PDA (the user's reference): a dark metal bezel with
    /// screws, a dark olive screen with scanlines, thin olive frames, lime section bars, a lime-filled active tab, pixel
    /// green text, small square action buttons and a footer bar with a clock. Two tabs: ARKADAŞ DAVET ET (online Steam
    /// friends; "+" sends the invite to this boat's room) and OYUNA KATIL (friends playing now in a room this player may
    /// board; "›" joins). Left: this player's card (Steam avatar, name, session lines) and notes. Local UI; the Steam
    /// work is SteamLobby's.
    /// </summary>
    public sealed class CrewPanel : MonoBehaviour
    {
        public enum Mode { Invite, Join }

        /// <summary>The fonts the terminal is built with; set by the aft door's buttons.</summary>
        public static MainMenuConfig Config;
        static CrewPanel open;

        public static bool IsOpen => open != null;
        public static bool CanOpen => Config != null;

        // ------------------------------------------------------------------ the terminal's palette (from the reference)
        static readonly Color Bezel = MenuColors.Hex(0x23261D);
        static readonly Color BezelEdge = MenuColors.Hex(0x3A3F2E);
        static readonly Color Screen = MenuColors.Hex(0x12160E);
        static readonly Color PanelFill = MenuColors.Hex(0x181D12);
        static readonly Color Line = MenuColors.Hex(0x4C5729);
        static readonly Color LineBright = MenuColors.Hex(0x93AE3F);
        static readonly Color Lime = MenuColors.Hex(0xA9C64A);
        static readonly Color Text = MenuColors.Hex(0xC2D08A);
        static readonly Color TextDim = MenuColors.Hex(0x7C8A4E);
        static readonly Color HeaderFill = MenuColors.Hex(0x272F18);
        static readonly Color Ink = MenuColors.Hex(0x070A04);
        static readonly Color Alarm = MenuColors.Hex(0xD9653A);

        const float DevW = 1280f, DevH = 860f;
        const int VisibleRows = 10;
        const float RowH = 50f;

        Mode mode;
        MenuAudio audioFx;
        RectTransform device, screenRt, listRoot, profileRoot;
        CanvasGroup group;
        Image dim;
        TextMeshProUGUI listHeader, listCount, empty, clock, statusLine;
        readonly List<PdaTab> tabs = new List<PdaTab>();
        readonly List<FriendRow> rows = new List<FriendRow>();
        readonly List<MenuFocusable> focus = new List<MenuFocusable>();
        readonly List<PdaButton> footer = new List<PdaButton>();
        PdaButton steamBtn;
        int sel = -1, scroll;
        float nextRefresh;
        string listKey = "";
        readonly HashSet<ulong> invited = new HashSet<ulong>();
        CursorLockMode lockBefore;
        bool cursorBefore, closing;
        int heldDir;
        float heldNext;
        Vector2 lastMouse;
        static Sprite rounded, square;
        static Texture2D scanTex, screwTex;
        static readonly Dictionary<ulong, Texture2D> avatars = new Dictionary<ulong, Texture2D>();

        public static void Open(Mode m)
        {
            if (Config == null) return;
            if (open != null)
            {
                open.SetMode(m);
                return;
            }
            var go = new GameObject("CrewPanel");
            var p = go.AddComponent<CrewPanel>();
            p.mode = m;
            open = p;
            p.Build();
        }

        public static void CloseAny() => open?.Close();

        // ------------------------------------------------------------------ drawing helpers

        static Sprite Rounded
        {
            get
            {
                if (rounded != null) return rounded;
                const int n = 96, r = 30;
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "PdaRounded", wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float cx = Mathf.Clamp(x, r, n - 1 - r), cy = Mathf.Clamp(y, r, n - 1 - r);
                        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                        float a = Mathf.Clamp01(r - d + 0.5f);
                        // a lighter rim and a slightly darker lower half: pressed steel
                        float rim = Mathf.Clamp01(1f - Mathf.Abs(d - (r - 2.5f)) / 2f);
                        float shade = Mathf.Lerp(0.82f, 1f, y / (n - 1f));
                        byte v = (byte)Mathf.Clamp(255f * (shade + rim * 0.25f), 0f, 255f);
                        px[y * n + x] = new Color32(v, v, v, (byte)(a * 255));
                    }
                t.SetPixels32(px);
                t.Apply();
                rounded = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
                return rounded;
            }
        }

        static Texture2D Scan
        {
            get
            {
                if (scanTex != null) return scanTex;
                scanTex = new Texture2D(1, 4, TextureFormat.RGBA32, false) { name = "PdaScan", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                scanTex.SetPixels32(new[] { new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 70), new Color32(0, 0, 0, 30) });
                scanTex.Apply();
                return scanTex;
            }
        }

        static Texture2D Screw
        {
            get
            {
                if (screwTex != null) return screwTex;
                const int n = 32;
                screwTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "PdaScrew", wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[n * n];
                float c = (n - 1) * 0.5f;
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float dx = x - c, dy = y - c, d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01(c - 1f - d + 0.5f);
                        float slot = Mathf.Abs(dx * 0.7f - dy * 0.7f) < 1.6f && d < c - 4f ? 0.35f : 1f;   // the screw's slot
                        float lit = Mathf.Lerp(0.55f, 1f, (y + x) / (2f * n)) * slot;
                        byte v = (byte)(lit * 200);
                        px[y * n + x] = new Color32(v, v, (byte)(v * 0.92f), (byte)(a * 255));
                    }
                screwTex.SetPixels32(px);
                screwTex.Apply();
                return screwTex;
            }
        }

        static TextMeshProUGUI T(Transform p, string s, float size, Color c, TextAlignmentOptions a = TextAlignmentOptions.Left, bool cyr = false)
        {
            TextMeshProUGUI t = MenuUI.Text(p, cyr ? Config.monoFont : Config.crtFont, s, size, c, a, 1f);
            return t;
        }

        /// <summary>A panel: dark fill inside a thin olive frame.</summary>
        static RectTransform Panel(Transform p, float x, float y, float w, float h, Color? fill = null)
        {
            RectTransform rt = MenuUI.Place(MenuUI.Node("Panel", p), x, y, w, h);
            Image bg = MenuUI.Box(rt, fill ?? PanelFill);
            MenuUI.Stretch(bg.rectTransform);
            MenuUI.Frame(rt, Line, 2f);
            return rt;
        }

        /// <summary>A section bar: olive fill, lime frame, a title left and a value right (as "ХАРАКТЕРИСТИКИ … 5").</summary>
        static (TextMeshProUGUI title, TextMeshProUGUI value) Header(Transform p, float x, float y, float w, string title)
        {
            RectTransform rt = MenuUI.Place(MenuUI.Node("Header", p), x, y, w, 34);
            Image bg = MenuUI.Box(rt, HeaderFill);
            MenuUI.Stretch(bg.rectTransform);
            MenuUI.Frame(rt, Line, 2f);
            TextMeshProUGUI t = T(rt, title, 28, Text);
            MenuUI.Place(t.rectTransform, 12, 0, w - 120, 34);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            TextMeshProUGUI v = T(rt, "", 28, Lime, TextAlignmentOptions.MidlineRight);
            MenuUI.Place(v.rectTransform, w - 112, 0, 100, 34);
            return (t, v);
        }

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
            group = gameObject.AddComponent<CanvasGroup>();
            audioFx = MenuAudio.Create(transform, Config, uiOnly: true);
            var canvasRt = (RectTransform)transform;

            dim = MenuUI.Box(canvasRt, new Color(0f, 0f, 0f, 0f));
            MenuUI.Stretch(dim.rectTransform);
            dim.DOFade(0.62f, 0.18f).Link(gameObject);

            // the device: a rounded steel bezel with four screws
            device = MenuUI.Node("Device", canvasRt);
            device.anchorMin = device.anchorMax = device.pivot = new Vector2(0.5f, 0.5f);
            device.sizeDelta = new Vector2(DevW, DevH);
            Image bez = device.gameObject.AddComponent<Image>();
            bez.sprite = Rounded;
            bez.type = Image.Type.Sliced;
            bez.color = Bezel;
            bez.raycastTarget = false;
            foreach (var (sx, sy) in new[] { (22f, 22f), (DevW - 42f, 22f), (22f, DevH - 42f), (DevW - 42f, DevH - 42f) })
                MenuUI.Place(MenuUI.Raw(device, Screw, Color.white).rectTransform, sx, sy, 20, 20);
            TextMeshProUGUI brand = T(device, "ПОЛЕВОЙ ТЕРМИНАЛ  ПТ-17", 20, BezelEdge * 1.8f, TextAlignmentOptions.Center, true);
            MenuUI.Place(brand.rectTransform, 400, DevH - 34, DevW - 800, 26);

            // the screen
            screenRt = MenuUI.Place(MenuUI.Node("Screen", device), 48, 44, DevW - 96, DevH - 92);
            Image scr = MenuUI.Box(screenRt, Screen);
            MenuUI.Stretch(scr.rectTransform);
            MenuUI.Frame(screenRt, BezelEdge, 3f);
            float W = DevW - 96, H = DevH - 92;

            // top: this player's tag and the tabs
            RectTransform tag = Panel(screenRt, 14, 12, 300, 38, HeaderFill);
            TextMeshProUGUI tagText = T(tag, SteamName(), 28, Text);
            MenuUI.Place(tagText.rectTransform, 12, 0, 280, 38);
            tagText.alignment = TextAlignmentOptions.MidlineLeft;
            tabs.Clear();
            tabs.Add(new PdaTab(screenRt, "ARKADAŞ DAVET ET", W - 14 - 560, 14, 280, () => SetMode(Mode.Invite)));
            tabs.Add(new PdaTab(screenRt, "OYUNA KATIL", W - 14 - 280, 14, 280, () => SetMode(Mode.Join)));
            foreach (PdaTab t in tabs) t.Audio = audioFx;
            Image topRule = MenuUI.Box(screenRt, Line);
            MenuUI.Place(topRule.rectTransform, 14, 58, W - 28, 2);

            // left: the player's card and notes
            profileRoot = Panel(screenRt, 14, 72, 400, 330);
            BuildProfile();
            RectTransform notes = Panel(screenRt, 14, 414, 400, H - 414 - 70);
            Header(notes, 0, 0, 400, "NOTLAR");
            TextMeshProUGUI noteText = T(notes, "", 24, TextDim);
            noteText.textWrappingMode = TextWrappingModes.Normal;
            noteText.lineSpacing = -10f;
            noteText.alignment = TextAlignmentOptions.TopLeft;
            MenuUI.Place(noteText.rectTransform, 14, 44, 372, 220);
            noteText.text = "> Arkadaşın daveti kabul etmeden önce oyunu açmış olmalı (Spacewar 480).\n> Katılınca kendi denizaltından çıkarsın.\n> Denizaltıda en fazla iki kişi olur.";

            // right: the list
            RectTransform listPanel = Panel(screenRt, 426, 72, W - 440, H - 72 - 70);
            (listHeader, listCount) = Header(listPanel, 0, 0, W - 440, "");
            listRoot = MenuUI.Place(MenuUI.Node("Rows", listPanel), 10, 44, W - 460, VisibleRows * RowH);
            listRoot.gameObject.AddComponent<RectMask2D>();
            empty = T(listRoot, "", 28, TextDim, TextAlignmentOptions.Center);
            empty.textWrappingMode = TextWrappingModes.Normal;
            MenuUI.Place(empty.rectTransform, 30, 150, W - 520, 200);

            // footer: clock, status, the buttons, a star
            Image footRule = MenuUI.Box(screenRt, Line);
            MenuUI.Place(footRule.rectTransform, 14, H - 60, W - 28, 2);
            clock = T(screenRt, "", 26, Lime);
            MenuUI.Place(clock.rectTransform, 22, H - 50, 90, 40);
            clock.alignment = TextAlignmentOptions.MidlineLeft;
            statusLine = T(screenRt, "", 24, TextDim);
            MenuUI.Place(statusLine.rectTransform, 116, H - 50, 300, 40);
            statusLine.alignment = TextAlignmentOptions.MidlineLeft;
            footer.Clear();
            footer.Add(new PdaButton(screenRt, "YENİLE", 426, H - 50, 180, () => Refresh(true)));
            steamBtn = new PdaButton(screenRt, "STEAM PENCERESİ", 618, H - 50, 260, () => SteamLobby.OpenInviteOverlay());
            footer.Add(steamBtn);
            footer.Add(new PdaButton(screenRt, "KAPAT", W - 14 - 180 - 40, H - 50, 180, Close));
            foreach (PdaButton b in footer) b.Audio = audioFx;
            RawImage star = MenuUI.Raw(screenRt, MenuUI.Star, Lime.A(0.8f));
            MenuUI.Place(star.rectTransform, W - 46, H - 46, 30, 30);

            // CRT glass: scanlines over the whole screen
            RawImage scan = MenuUI.Raw(screenRt, Scan, Color.white);
            MenuUI.Stretch(scan.rectTransform);
            scan.uvRect = new Rect(0, 0, 1, H / 3f);

            // power on: the device rises, the screen opens from a line like an old CRT
            device.anchoredPosition = new Vector2(0f, -60f);
            group.alpha = 0f;
            group.DOFade(1f, 0.16f).Link(gameObject);
            device.DOAnchorPosY(0f, 0.28f).SetEase(Ease.OutBack, 1.1f).Link(gameObject);
            screenRt.localScale = new Vector3(1f, 0.02f, 1f);
            screenRt.pivot = new Vector2(0.5f, 0.5f);
            screenRt.anchoredPosition += new Vector2(W * 0.5f, -H * 0.5f);
            DOTween.Sequence().Link(gameObject).AppendInterval(0.12f)
                .Append(screenRt.DOScaleY(1f, 0.22f).SetEase(Ease.OutCubic));
            audioFx.Play(MenuAudio.Cue.Relay, 0.55f, 0f);
            DOVirtual.DelayedCall(0.14f, () => audioFx.Play(MenuAudio.Cue.Page, 0.45f, 0f)).Link(gameObject);
            SetMode(mode, true);
        }

        void BuildProfile()
        {
            foreach (Transform c in profileRoot) if (c.name != "Box" && c.name != "Frame") Destroy(c.gameObject);
            RectTransform av = MenuUI.Place(MenuUI.Node("Avatar", profileRoot), 16, 16, 112, 112);
            Image avBg = MenuUI.Box(av, Ink);
            MenuUI.Stretch(avBg.rectTransform);
            MenuUI.Frame(av, LineBright, 2f);
            Texture2D me = SteamBootstrap.Ready ? Avatar(Steamworks.SteamUser.GetSteamID().m_SteamID, true) : null;
            RawImage pic = MenuUI.Raw(av, me, me != null ? Color.white : Color.clear);
            MenuUI.Place(pic.rectTransform, 4, 4, 104, 104);
            if (me == null)
            {
                TextMeshProUGUI q = T(av, "?", 64, TextDim, TextAlignmentOptions.Center);
                MenuUI.Stretch(q.rectTransform);
            }
            TextMeshProUGUI name = T(profileRoot, SteamName(), 32, Text);
            MenuUI.Place(name.rectTransform, 144, 18, 240, 36);
            TextMeshProUGUI rank = T(profileRoot, "Rütbe: Denizaltıcı", 24, TextDim);
            MenuUI.Place(rank.rectTransform, 144, 56, 240, 28);
            TextMeshProUGUI cyr = T(profileRoot, "МАТРОС-ПОДВОДНИК", 18, TextDim, TextAlignmentOptions.Left, true);
            MenuUI.Place(cyr.rectTransform, 144, 88, 240, 24);
            Image rule = MenuUI.Box(profileRoot, Line);
            MenuUI.Place(rule.rectTransform, 16, 142, 368, 2);

            string role = Mirror.NetworkServer.active ? "Ev sahibi" : Mirror.NetworkClient.isConnected ? "Misafir" : "Bağlantı yok";
            int crew = Mirror.NetworkServer.active ? Mirror.NetworkServer.connections.Count : Mirror.NetworkClient.isConnected ? 2 : 1;
            string[] lines =
            {
                "Durum: " + role, "Mürettebat: " + crew + "/2",
                "Oda: " + (SteamLobby.InLobby ? "Hazır" : SteamLobby.Joining ? "Katılınıyor" : "Yok"),
                "Steam: " + (SteamBootstrap.Ready ? "Bağlı" : "Kapalı"),
                "Sürüm: " + Application.version, "Kanal: " + (SteamBootstrap.Ready ? "Steam" : "IP"),
            };
            for (int i = 0; i < lines.Length; i++)
            {
                TextMeshProUGUI l = T(profileRoot, lines[i], 24, Text);
                MenuUI.Place(l.rectTransform, i % 2 == 0 ? 16 : 206, 156 + 34 * (i / 2), 186, 30);
            }
        }

        static string SteamName()
        {
            try { return SteamBootstrap.Ready ? Steamworks.SteamFriends.GetPersonaName() : "Yoldaş"; }
            catch { return "Yoldaş"; }
        }

        /// <summary>A Steam avatar as a texture (cached), or null while Steam has not sent it yet.</summary>
        static Texture2D Avatar(ulong id, bool large)
        {
            if (avatars.TryGetValue(id * 2 + (large ? 1UL : 0UL), out Texture2D cached) && cached != null) return cached;
            if (!SteamBootstrap.Ready) return null;
            var sid = new Steamworks.CSteamID(id);
            int handle = large ? Steamworks.SteamFriends.GetMediumFriendAvatar(sid) : Steamworks.SteamFriends.GetSmallFriendAvatar(sid);
            if (handle <= 0 || !Steamworks.SteamUtils.GetImageSize(handle, out uint w, out uint h) || w == 0) return null;
            var buf = new byte[w * h * 4];
            if (!Steamworks.SteamUtils.GetImageRGBA(handle, buf, buf.Length)) return null;
            var t = new Texture2D((int)w, (int)h, TextureFormat.RGBA32, false) { name = "Avatar" };
            // Steam rows run top-down; textures bottom-up
            var flipped = new byte[buf.Length];
            int row = (int)w * 4;
            for (int y = 0; y < h; y++)
                Buffer.BlockCopy(buf, y * row, flipped, ((int)h - 1 - y) * row, row);
            t.LoadRawTextureData(flipped);
            t.Apply();
            avatars[id * 2 + (large ? 1UL : 0UL)] = t;
            return t;
        }

        void SetMode(Mode m, bool first = false)
        {
            if (!first && m == mode) return;
            mode = m;
            for (int i = 0; i < tabs.Count; i++) tabs[i].SetActive(i == (int)m, first);
            if (!first) audioFx.Play(MenuAudio.Cue.Tab, 0.5f, 0.05f);
            listHeader.text = m == Mode.Invite ? "ÇEVRİMİÇİ ARKADAŞLAR" : "OYUNDA OLAN ARKADAŞLAR";
            steamBtn.SetEnabled(m == Mode.Invite);
            scroll = 0;
            listKey = "";
            Refresh(true);
        }

        // ------------------------------------------------------------------ list

        void Refresh(bool force)
        {
            nextRefresh = Time.unscaledTime + 3f;
            bool invite = mode == Mode.Invite;
            var entries = new List<(ulong id, ulong person, string name, string state, bool can)>();
            string emptyText = "";
            string status;
            if (!SteamBootstrap.Ready)
            {
                status = "STEAM KAPALI";
                emptyText = "Steam çalışmıyor.\nSteam'i açıp oyunu yeniden başlat.";
            }
            else if (invite && !SteamLobby.InLobby)
            {
                status = Mirror.NetworkServer.active ? "ODA HAZIRLANIYOR" : "MİSAFİRSİN";
                emptyText = Mirror.NetworkServer.active ? "Steam odası hazırlanıyor, birazdan dene." : "Davet etmek için kendi denizaltının sahibi olmalısın.";
            }
            else if (invite)
            {
                status = "ODA HAZIR";
                foreach (SteamLobby.Friend f in SteamLobby.OnlineFriends())
                {
                    ulong id = f.id.m_SteamID;
                    string state = f.inRoom ? "ODADA" : invited.Contains(id) ? "DAVET EDİLDİ" : f.inThisGame ? "OYUNDA" : "ÇEVRİMİÇİ";
                    entries.Add((id, id, f.name, state, !f.inRoom));
                }
                emptyText = "Çevrimiçi arkadaş yok.";
            }
            else
            {
                status = SteamLobby.Joining ? "KATILINIYOR" : "TARANIYOR";
                foreach (SteamLobby.JoinableFriend f in SteamLobby.JoinableFriends())
                    entries.Add((f.lobby.m_SteamID, f.id.m_SteamID, f.name, "DENİZALTISI AÇIK", true));
                emptyText = "Şu an oynayan arkadaşın yok.\nArkadaşın oyunu açınca burada görünür.";
            }
            statusLine.text = "> " + status;
            listCount.text = entries.Count.ToString();
            if (!string.IsNullOrEmpty(SteamLobby.LastError)) statusLine.text = "! " + SteamLobby.LastError.ToUpperInvariant();

            string key = string.Join("|", entries.ConvertAll(e => e.id + e.state));
            if (!force && key == listKey) return;
            listKey = key;

            ulong keepId = sel >= 0 && sel < focus.Count && focus[sel] is FriendRow fr ? fr.Id : 0;
            foreach (FriendRow r in rows) Destroy(r.Root.gameObject);
            rows.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                var row = new FriendRow(listRoot, e.id, e.name, e.state, e.can, invite ? "+" : ">", Avatar(e.person, false), OnRow) { Audio = audioFx };
                MenuUI.Place(row.Root, 0, i * RowH, listRoot.sizeDelta.x, RowH - 6);
                rows.Add(row);
                if (force)
                {
                    CanvasGroup g = row.Root.gameObject.AddComponent<CanvasGroup>();
                    g.alpha = 0f;
                    g.DOFade(1f, 0.12f).SetDelay(0.2f + 0.035f * Mathf.Min(i, 12)).Link(row.Root.gameObject);
                }
            }
            empty.text = entries.Count == 0 ? emptyText : "";
            focus.Clear();
            focus.AddRange(rows);
            foreach (PdaButton b in footer) focus.Add(b);
            foreach (PdaTab t in tabs) focus.Add(t);
            sel = -1;
            int keep = rows.FindIndex(r => r.Id == keepId);
            Select(keep >= 0 ? keep : rows.Count > 0 ? 0 : rows.Count, true);
            Layout();
            BuildProfile();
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
                r.Stamp("KATILINIYOR");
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
                rt.DOAnchorPosY(-(i - scroll) * RowH, 0.12f).SetEase(Ease.OutCubic).Link(rt.gameObject);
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
            clock.text = DateTime.Now.ToString("HH:mm");
            if (Time.unscaledTime >= nextRefresh) Refresh(false);
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad pad = Gamepad.current;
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
                    if (!hit && !RectTransformUtility.RectangleContainsScreenPoint(device, mp, null)) Close();
                }
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.1f && rows.Count > VisibleRows) { scroll -= (int)Mathf.Sign(wheel); Layout(); }
                if (mouse.rightButton.wasPressedThisFrame) Close();
            }
            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) ||
                           (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool back = (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (back) { Close(); return; }
            bool prevTab = (kb != null && kb.qKey.wasPressedThisFrame) || (pad != null && pad.leftShoulder.wasPressedThisFrame);
            bool nextTab = (kb != null && kb.eKey.wasPressedThisFrame) || (pad != null && pad.rightShoulder.wasPressedThisFrame);
            if (prevTab) SetMode(Mode.Invite);
            if (nextTab) SetMode(Mode.Join);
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
            else if (sel >= rows.Count) Move(h);   // the footer buttons and the tabs sit side by side
        }

        bool Visible(int i) => i >= rows.Count || (i >= scroll && i < scroll + VisibleRows);

        void Close()
        {
            if (closing) return;
            closing = true;
            audioFx.Play(MenuAudio.Cue.Back, 0.6f, 0.03f);
            // power off: the screen collapses to a line, then the device drops away
            DOTween.Sequence().Link(gameObject)
                .Append(screenRt.DOScaleY(0.02f, 0.12f).SetEase(Ease.InCubic))
                .Append(group.DOFade(0f, 0.12f))
                .Join(device.DOAnchorPosY(-50f, 0.12f).SetEase(Ease.InQuad))
                .OnComplete(CloseNow);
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

        // ------------------------------------------------------------------ terminal widgets

        /// <summary>A top tab: framed box; the active one is filled lime with dark text (as the reference's tabs).</summary>
        sealed class PdaTab : MenuFocusable
        {
            readonly Image fill;
            readonly Image[] frame;
            readonly TextMeshProUGUI label;
            readonly Action onPress;
            bool active;

            public PdaTab(Transform p, string caption, float x, float y, float w, Action onPress)
            {
                this.onPress = onPress;
                Root = MenuUI.Place(MenuUI.Node("Tab_" + caption, p), x, y, w, 36);
                fill = MenuUI.Box(Root, Lime.A(0f));
                MenuUI.Stretch(fill.rectTransform);
                MenuUI.Frame(Root, Line, 2f);
                frame = Root.GetComponentsInChildren<Image>();
                label = T(Root, caption, 26, Text, TextAlignmentOptions.Center);
                MenuUI.Stretch(label.rectTransform);
            }

            public void SetActive(bool on, bool instant)
            {
                active = on;
                float d = instant ? 0f : 0.14f;
                fill.DOFade(on ? 0.92f : (Selected ? 0.18f : 0f), d).Link(Root.gameObject);
                label.DOColor(on ? Ink : Text, d).Link(Root.gameObject);
                label.fontStyle = on ? FontStyles.Bold : FontStyles.Normal;   // dark text on lime reads bolder
            }

            protected override void OnSelected(bool on, bool instant)
            {
                if (!active) fill.DOFade(on ? 0.18f : 0f, instant ? 0f : 0.1f).Link(Root.gameObject);
                foreach (Image f in frame) if (f != fill) f.DOColor(on ? LineBright : Line, 0.1f).Link(Root.gameObject);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.4f, 0.06f);
            }

            public override void Press() => onPress?.Invoke();
        }

        /// <summary>A footer button: framed text; selected = bright frame and a faint lime fill.</summary>
        sealed class PdaButton : MenuFocusable
        {
            readonly Image fill;
            readonly Image[] frame;
            readonly TextMeshProUGUI label;
            readonly Action onPress;

            public PdaButton(Transform p, string caption, float x, float y, float w, Action onPress)
            {
                this.onPress = onPress;
                Root = MenuUI.Place(MenuUI.Node("Btn_" + caption, p), x, y, w, 40);
                fill = MenuUI.Box(Root, Lime.A(0f));
                MenuUI.Stretch(fill.rectTransform);
                MenuUI.Frame(Root, Line, 2f);
                frame = Root.GetComponentsInChildren<Image>();
                label = T(Root, caption, 26, Text, TextAlignmentOptions.Center);
                MenuUI.Stretch(label.rectTransform);
            }

            public void SetEnabled(bool on)
            {
                Enabled = on;
                label.color = on ? Text : TextDim.A(0.5f);
            }

            protected override void OnSelected(bool on, bool instant)
            {
                float d = instant ? 0f : 0.1f;
                fill.DOFade(on && Enabled ? 0.9f : 0f, d).Link(Root.gameObject);
                label.DOColor(on && Enabled ? Ink : Enabled ? Text : TextDim.A(0.5f), d).Link(Root.gameObject);
                label.fontStyle = on && Enabled ? FontStyles.Bold : FontStyles.Normal;
                foreach (Image f in frame) if (f != fill) f.DOColor(on ? LineBright : Line, d).Link(Root.gameObject);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.4f, 0.06f);
            }

            public override void Press()
            {
                if (!Enabled) { Audio?.Play(MenuAudio.Cue.Denied, 0.4f); return; }
                Root.localScale = Vector3.one * 0.96f;
                Root.DOScale(1f, 0.12f).SetEase(Ease.OutBack, 2f).Link(Root.gameObject);
                Audio?.Play(MenuAudio.Cue.Select, 0.65f, 0.03f);
                onPress?.Invoke();
            }
        }

        /// <summary>A friend: small avatar, name, state in a framed value box and a square action button ("+" / "›").</summary>
        sealed class FriendRow : MenuFocusable
        {
            public readonly ulong Id;
            public readonly bool CanAct;
            readonly TextMeshProUGUI name, state, glyph;
            readonly Image backing, btnFill;
            readonly Image[] frame;
            readonly RectTransform btn;
            readonly Action<FriendRow> onPress;

            public FriendRow(Transform parent, ulong id, string friend, string stateText, bool can, string glyphText, Texture2D avatar, Action<FriendRow> onPress)
            {
                Id = id;
                CanAct = can;
                this.onPress = onPress;
                Root = MenuUI.Node("Friend_" + friend, parent);
                backing = MenuUI.Box(Root, Lime.A(0f));
                MenuUI.Stretch(backing.rectTransform);
                MenuUI.Frame(Root, Line.A(0f), 2f);
                frame = Root.GetComponentsInChildren<Image>();
                RectTransform av = MenuUI.Place(MenuUI.Node("Avatar", Root), 6, 4, 36, 36);
                Image avBg = MenuUI.Box(av, Ink);
                MenuUI.Stretch(avBg.rectTransform);
                MenuUI.Frame(av, Line, 1f);
                if (avatar != null) MenuUI.Place(MenuUI.Raw(av, avatar, Color.white).rectTransform, 2, 2, 32, 32);
                name = T(Root, friend, 30, Text);
                MenuUI.Place(name.rectTransform, 54, 0, 380, 44);
                name.alignment = TextAlignmentOptions.MidlineLeft;
                name.overflowMode = TextOverflowModes.Ellipsis;
                RectTransform box = MenuUI.Place(MenuUI.Node("State", Root), 450, 6, 230, 32);
                Image boxBg = MenuUI.Box(box, Ink);
                MenuUI.Stretch(boxBg.rectTransform);
                MenuUI.Frame(box, Line, 1f);
                state = T(box, stateText, 24, can ? Lime : TextDim, TextAlignmentOptions.Center);
                MenuUI.Stretch(state.rectTransform);
                btn = MenuUI.Place(MenuUI.Node("Act", Root), 692, 6, 32, 32);
                btnFill = MenuUI.Box(btn, can ? HeaderFill : Ink);
                MenuUI.Stretch(btnFill.rectTransform);
                MenuUI.Frame(btn, can ? LineBright : Line, 2f);
                glyph = T(btn, can ? glyphText : "-", 30, can ? Lime : TextDim, TextAlignmentOptions.Center);
                MenuUI.Stretch(glyph.rectTransform);
            }

            protected override void OnSelected(bool on, bool instant)
            {
                GameObject go = Root.gameObject;
                float d = instant ? 0f : 0.1f;
                backing.DOFade(on ? 0.08f : 0f, d).Link(go);
                foreach (Image f in frame) if (f != backing) f.DOFade(on ? 1f : 0f, d).Link(go);
                name.DOColor(on ? Lime : Text, d).Link(go);
                btnFill.DOColor(on && CanAct ? Lime : (CanAct ? HeaderFill : Ink), d).Link(go);
                glyph.DOColor(on && CanAct ? Ink : (CanAct ? Lime : TextDim), d).Link(go);
                if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.4f, 0.06f);
            }

            public override void Press()
            {
                btn.localScale = Vector3.one * 0.85f;
                btn.DOScale(1f, 0.14f).SetEase(Ease.OutBack, 3f).Link(Root.gameObject);
                onPress?.Invoke(this);
            }

            /// <summary>The state box flips with a thump (invited / joining).</summary>
            public void Stamp(string text)
            {
                state.text = text;
                state.color = Alarm;
                state.rectTransform.localScale = Vector3.one * 1.35f;
                state.rectTransform.DOScale(1f, 0.16f).SetEase(Ease.OutBack, 1.5f).Link(Root.gameObject);
                glyph.text = "OK"; glyph.fontSize = 18;
            }
        }
    }
}
