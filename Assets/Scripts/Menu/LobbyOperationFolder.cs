using System;
using DG.Tweening;
using TMPro;
using UnderPressure.Menu.Logic;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The lobby's operation dossier (Docs/MainMenu/LOBBY_SPEC.md §13 rules, §14 look; MAIN_GDD › Steam sürümü ›
    /// Operasyon seçimi): a large manila file at the bottom right with three tabs (KAÇIŞ / AV / BUZ ALTI) and a typed
    /// sheet (file number, date, secrecy, name, codename, goal, a clipped recon photo, mission, threats, the commander's
    /// handwritten note, the ВЫПОЛНЕНО stamp; locked ones are redacted with ЗАСЕКРЕЧЕНО on the photo). The pick is the server's; "look" is a local cursor while the folder is focused so
    /// everyone can read every briefing. Only the host commits (Enter / click on a tab, or Q/E · LB/RB from anywhere,
    /// sent after 0.3 s of quiet); locked ones are refused with their reason; a finished one asks for a replay first.
    /// One focusable in the lobby's list; the lobby routes its navigation here.
    /// </summary>
    public sealed class LobbyOperationFolder : MenuFocusable
    {
        public interface IOwner
        {
            bool Calm { get; }
            bool Counting { get; }
            void Deny(string text);
            void Notice(string text);
            void Confirm(string title, string sub, string safe, Action onSafe, string other, Action onOther);
        }

        // dossier geometry (LOBBY_SPEC §14.3, px from the dossier's top-left; the sheet's children use the same space)
        const float W = 780f, H = 900f, SheetX = 20f, SheetY = 20f, SheetW = 740f, SheetH = 860f, SheetRot = -0.6f;
        const float TabW = 236f, TabY = -48f, TabH = 48f, FrontY = -56f, FrontH = 58f;
        static readonly float[] TabX = { 24f, 270f, 516f };
        const float PhotoRot = 2.5f, StampRot = -6f;
        const float Settle = 0.3f, QuietSwap = 0.25f;

        // dossier-only colours (§14.2; art-director to confirm)
        static readonly Color Paper = new Color32(0xCB, 0xBF, 0x9F, 0xFF);
        static readonly Color Manila = new Color32(0x8F, 0x7D, 0x57, 0xFF);
        static readonly Color ManilaBack = new Color32(0x5E, 0x52, 0x40, 0xFF);
        static readonly Color Ink = new Color32(0x1C, 0x18, 0x12, 0xFF);
        static readonly Color InkDim = new Color32(0x4A, 0x42, 0x34, 0xFF);
        static readonly Color PenBlue = new Color32(0x22, 0x30, 0x4A, 0xFF);
        static readonly Color Redact = new Color(0f, 0f, 0f, 0.9f);
        static readonly Color SepiaTone = new Color32(0xC8, 0xB2, 0x8A, 0xFF);
        static readonly Color TintOnly = new Color32(0xB8, 0xA8, 0x88, 0xFF);

        // key-art crops per operation (uvRect, bottom-left origin) and the sepia gain (crop 3 is dark)
        static readonly Rect[] Crops =
        {
            new Rect(0.617f, 0.627f, 0.180f, 0.234f),
            new Rect(0.547f, 0.292f, 0.234f, 0.306f),
            new Rect(0.781f, 0.715f, 0.219f, 0.285f),
        };
        static readonly float[] Gains = { 1.15f, 1.15f, 1.6f };
        static Texture2D[] reconCache;
        static Texture reconSource;

        readonly IOwner owner;
        readonly MainMenuConfig cfg;
        readonly CanvasGroup group;
        readonly RectTransform folder, sheet, print, photoCover, seam, focusFrame, idleFrame;
        readonly CanvasGroup sheetGroup;
        readonly Image focusBar;
        readonly Tab[] tabs = new Tab[3];
        readonly TextMeshProUGUI fileNo, date, secrecy, nameText, codename, codeClose, goal, mission, caption, note, reason, preview;
        readonly TextMeshProUGUI[] threats = new TextMeshProUGUI[3];
        readonly Image[] threatDots = new Image[3];
        readonly RawImage photo;
        readonly RectTransform clip, tape, doneStamp, sealedStamp, secrecyBox;
        readonly CanvasGroup[] blocks;   // name, codename, goal, mission, threats (the staggered fade)
        readonly Image nameBar, codeBar, captionBar;
        readonly Image[] goalBars, missionBars, threatBars;
        readonly Vector2 sheetPos, printPos;
        Sequence swap;
        int arrivingFor = -1;   // the operation the running swap / open sequence is bringing in
        float lastSwapAt = -10f, lastPageAt = -10f, lastTypeAt = -10f;

        bool hasState, counting, shown;
        int serverPick, completed, shownPick, look, bodyFor = -1;
        int pendingPick = -1;
        float pendingAt;
        bool dialogOpen;
        readonly Vector2 basePos;

        /// <summary>Raised on clients when the host's pick changed after the first state (not the default pick).</summary>
        public event Action RemotePickChanged;

        public bool Visible => hasState && shown;
        public bool AtFirstTab => look == 0;

        public LobbyOperationFolder(Transform parent, MainMenuConfig cfg, MenuAudio audio, IOwner owner)
        {
            this.cfg = cfg;
            this.owner = owner;
            Audio = audio;
            EnsureHandFallback(cfg);

            Root = MenuUI.Place(MenuUI.Node("OperationDossier", parent), 0, 0, W, H);
            // pinned bottom-right (80 px from the right, 96 from the bottom on 1920×1080): (1060,84)→(1840,984);
            // wider screens keep it at the right, over the hull's dark side
            Root.anchorMin = Root.anchorMax = new Vector2(1f, 0f);
            Root.pivot = new Vector2(1f, 0f);
            Root.anchoredPosition = new Vector2(-80f, 96f);
            group = Root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.alpha = 0f;
            basePos = Root.anchoredPosition;

            // tabs first: they sit behind the folder's top edge; the front one is hidden into it by the seam patch
            for (int i = 0; i < tabs.Length; i++)
                tabs[i] = new Tab(this, Root, i);

            folder = MenuUI.Node("Folder", Root);
            MenuUI.Stretch(folder);
            Image folderFill = MenuUI.Box(folder, Manila);
            MenuUI.Stretch(folderFill.rectTransform);
            idleFrame = MenuUI.Node("IdleFrame", folder);
            MenuUI.Stretch(idleFrame);
            MenuUI.Frame(idleFrame, Ink.A(0.5f));
            focusFrame = MenuUI.Node("FocusFrame", folder);
            MenuUI.Stretch(focusFrame);
            MenuUI.Frame(focusFrame, MenuColors.Bone, 2f);
            focusFrame.gameObject.SetActive(false);
            seam = MenuUI.Box(folder, Manila).rectTransform;
            MenuUI.Place(seam, 0, -1, TabW - 2f, 4);

            // the sheet: aged paper, rotated -0.6° about its centre, with a drop shadow
            sheet = MenuUI.Place(MenuUI.Node("Sheet", Root), SheetX, SheetY, SheetW, SheetH);
            sheet.pivot = new Vector2(0.5f, 0.5f);
            sheet.anchoredPosition = new Vector2(SheetX + SheetW * 0.5f, -(SheetY + SheetH * 0.5f));
            sheetPos = sheet.anchoredPosition;
            sheet.localEulerAngles = new Vector3(0f, 0f, SheetRot);
            sheetGroup = sheet.gameObject.AddComponent<CanvasGroup>();
            sheetGroup.blocksRaycasts = false;
            Image shadow = MenuUI.Box(sheet, new Color(0f, 0f, 0f, 0.35f));
            MenuUI.Place(shadow.rectTransform, 6, 8, SheetW, SheetH);
            Image paper = MenuUI.Box(sheet, Paper);
            MenuUI.Place(paper.rectTransform, 0, 0, SheetW, SheetH);

            // header: file number (PT Mono, Cyrillic/ASCII), date (Barlow: it has Turkish letters), secrecy box
            fileNo = Txt(sheet, cfg.monoFont, 22, InkDim, 52, 40, 380, 28, TextAlignmentOptions.TopLeft, 2);
            date = Txt(sheet, cfg.bodyFont, 22, InkDim, 52, 68, 380, 28, TextAlignmentOptions.TopLeft, 1);
            secrecyBox = S(MenuUI.Node("Secrecy", sheet), 508, 40, 220, 52);
            MenuUI.Frame(secrecyBox, Ink, 2f);
            secrecy = MenuUI.Text(secrecyBox, cfg.boldFont, "", 22, Ink, TextAlignmentOptions.Center, 3);
            MenuUI.Stretch(secrecy.rectTransform);
            secrecy.textWrappingMode = TextWrappingModes.Normal;
            secrecy.margin = new Vector4(8f, 2f, 8f, 2f);
            Hairline(104);

            CanvasGroup bName = Block("Name"), bCode = Block("Codename"), bGoal = Block("Goal"), bMission = Block("Mission"), bThreats = Block("Threats");
            blocks = new[] { bName, bCode, bGoal, bMission, bThreats };

            nameText = Txt(bName.transform, cfg.titleFont, 60, Ink, 52, 118, 340, 68, TextAlignmentOptions.MidlineLeft, 0);
            nameText.enableAutoSizing = true;
            nameText.fontSizeMin = 44f;
            nameText.fontSizeMax = 60f;
            nameBar = Bar(bName.transform, 52, 126, 300, 52);

            codename = Txt(bCode.transform, cfg.monoFont, 22, InkDim, 52, 190, 340, 30, TextAlignmentOptions.MidlineLeft, 2);
            codeBar = Bar(bCode.transform, 52, 194, 120, 20);
            codeClose = Txt(bCode.transform, cfg.monoFont, 22, InkDim, 52, 190, 40, 30, TextAlignmentOptions.MidlineLeft, 2);
            codeClose.text = "»";

            Label(bGoal.transform, "HEDEF", 52, 244, 340);
            goal = Txt(bGoal.transform, cfg.itemFont, 26, Ink, 52, 272, 340, 102, TextAlignmentOptions.TopLeft, 0);
            Wrap(goal);
            goalBars = new[] { Bar(bGoal.transform, 52, 278, 320, 22), Bar(bGoal.transform, 52, 312, 220, 22) };

            // the photo print: Bone border, shadow, rotated +2.5°, a paperclip on top; locked = black cover + stamp
            print = S(MenuUI.Node("Print", sheet), 412, 116, 320, 262);
            print.pivot = new Vector2(0.5f, 0.5f);
            print.anchoredPosition += new Vector2(160f, -131f);
            printPos = print.anchoredPosition;
            print.localEulerAngles = new Vector3(0f, 0f, PhotoRot);
            Image pShadow = MenuUI.Box(print, new Color(0f, 0f, 0f, 0.4f));
            MenuUI.Place(pShadow.rectTransform, 4, 5, 320, 262);
            Image border = MenuUI.Box(print, MenuColors.Bone);
            MenuUI.Place(border.rectTransform, 0, 0, 320, 262);
            photo = MenuUI.Raw(print, null, Color.white);
            MenuUI.Place(photo.rectTransform, 14, 14, 292, 214);
            photoCover = MenuUI.Box(print, new Color(0f, 0f, 0f, 0.95f)).rectTransform;
            MenuUI.Place(photoCover, 14, 14, 292, 214);
            sealedStamp = Stamp(photoCover, "ЗАСЕКРЕЧЕНО", null, MenuColors.BoneDim.A(0.8f), 146, 107, 250);
            clip = MenuUI.Place(MenuUI.Node("Paperclip", print), 40, -22, 20, 64);
            clip.localEulerAngles = new Vector3(0f, 0f, -6f);
            MenuUI.Frame(clip, MenuColors.BoneDim, 3f);
            RectTransform clipIn = MenuUI.Place(MenuUI.Node("Inner", clip), 4, 10, 12, 44);
            MenuUI.Frame(clipIn, MenuColors.BoneDim, 3f);

            caption = Txt(sheet, cfg.bodyFont, 22, InkDim, 412, 386, 320, 56, TextAlignmentOptions.Top, 0);
            Wrap(caption);
            captionBar = Bar(sheet, 472, 392, 200, 22);
            Hairline(452);

            Label(bMission.transform, "GÖREV", 52, 466, 300);
            mission = Txt(bMission.transform, cfg.bodyFont, 26, Ink, 52, 494, 676, 170, TextAlignmentOptions.TopLeft, 0);
            Wrap(mission);
            missionBars = new[]
            {
                Bar(bMission.transform, 52, 500, 660, 22), Bar(bMission.transform, 52, 534, 640, 22),
                Bar(bMission.transform, 52, 568, 600, 22), Bar(bMission.transform, 52, 602, 380, 22),
            };

            Label(bThreats.transform, "BİLİNEN TEHDİTLER", 52, 678, 400);
            threatBars = new Image[3];
            float[] barW = { 420f, 360f, 300f };
            for (int i = 0; i < 3; i++)
            {
                float y = 706f + i * 34f;
                threatDots[i] = MenuUI.Box(bThreats.transform, Ink);
                S(threatDots[i].rectTransform, 52, y + 12f, 10, 10);
                threats[i] = Txt(bThreats.transform, cfg.bodyFont, 26, Ink, 76, y, 652, 34, TextAlignmentOptions.MidlineLeft, 0);
                threatBars[i] = Bar(bThreats.transform, 76, y + 6f, barW[i], 22);
            }

            // the commander's handwritten note (Caveat Brush, pen blue, -2°), the finished stamp, the lock reason
            note = Txt(sheet, cfg.handFont, 30, PenBlue, 310, 812, 418, 60, TextAlignmentOptions.TopLeft, 0);
            Wrap(note);
            note.lineSpacing = -14f;
            note.rectTransform.localEulerAngles = new Vector3(0f, 0f, -2f);
            doneStamp = Stamp(sheet, "ВЫПОЛНЕНО", "TAMAMLANDI", MenuColors.Red.A(0.85f), 172f - SheetX, 842f - SheetY, 240);
            reason = Txt(sheet, cfg.itemFont, 26, Ink, 52, 826, 676, 34, TextAlignmentOptions.MidlineLeft, 0);

            // preview tape over the header (look ≠ pick) and the focus bar, on the dossier itself
            tape = MenuUI.Place(MenuUI.Node("PreviewTape", Root), 420, 26, 320, 36);
            tape.localEulerAngles = new Vector3(0f, 0f, 3f);
            Image tapeFill = MenuUI.Box(tape, MenuColors.Ink.A(0.92f));
            MenuUI.Stretch(tapeFill.rectTransform);
            preview = MenuUI.Text(tape, cfg.crtFont, "", 24, MenuColors.Phosphor.A(0.85f), TextAlignmentOptions.Center, 1);
            MenuUI.Stretch(preview.rectTransform);
            tape.gameObject.SetActive(false);
            focusBar = MenuUI.Box(Root, MenuColors.Red);
            MenuUI.Place(focusBar.rectTransform, -14, -46, 3, 40);
            focusBar.enabled = false;
        }

        // ---- build helpers (x, y in dossier space; the sheet starts at 20, 20)

        static RectTransform S(RectTransform rt, float x, float y, float w, float h) =>
            MenuUI.Place(rt, x - SheetX, y - SheetY, w, h);

        TextMeshProUGUI Txt(Transform parent, TMP_FontAsset font, float size, Color c, float x, float y, float w, float h,
                            TextAlignmentOptions align, float spacing)
        {
            TextMeshProUGUI t = MenuUI.Text(parent, font != null ? font : cfg.bodyFont, "", size, c, align, spacing);
            S(t.rectTransform, x, y, w, h);
            return t;
        }

        static void Wrap(TextMeshProUGUI t)
        {
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            t.lineSpacing = 4f;
        }

        void Label(Transform parent, string text, float x, float y, float w)
        {
            TextMeshProUGUI t = Txt(parent, cfg.boldFont, 22, InkDim, x, y, w, 26, TextAlignmentOptions.TopLeft, 4);
            t.text = text;
        }

        void Hairline(float y) => S(MenuUI.Box(sheet, Ink.A(0.35f)).rectTransform, 52, y, 676, 1);

        CanvasGroup Block(string name)
        {
            RectTransform b = MenuUI.Place(MenuUI.Node(name, sheet), 0, 0, SheetW, SheetH);
            CanvasGroup cg = b.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            return cg;
        }

        // a redaction bar; pivot left-middle so it can be struck in with scaleX
        static Image Bar(Transform parent, float x, float y, float w, float h)
        {
            Image b = MenuUI.Box(parent, Redact);
            RectTransform rt = S(b.rectTransform, x, y, w, h);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition += new Vector2(0f, -h * 0.5f);
            return b;
        }

        // a rubber stamp centred on (cx, cy) in the parent's own top-left space, rotated -6°
        RectTransform Stamp(Transform parent, string top, string bottom, Color c, float cx, float cy, float w)
        {
            float h = bottom != null ? 64f : 46f;
            RectTransform s = MenuUI.Place(MenuUI.Node("Stamp", parent), 0, 0, w, h);
            s.pivot = new Vector2(0.5f, 0.5f);
            s.anchoredPosition = new Vector2(cx, -cy);
            s.localEulerAngles = new Vector3(0f, 0f, StampRot);
            MenuUI.Frame(s, c, 2f);
            if (bottom == null)
            {
                TextMeshProUGUI t = MenuUI.Text(s, cfg.monoFont, top, 30, c, TextAlignmentOptions.Center, 8);
                MenuUI.Stretch(t.rectTransform);
            }
            else
            {
                TextMeshProUGUI t1 = MenuUI.Text(s, cfg.monoFont, top, 30, c, TextAlignmentOptions.Center, 8);
                MenuUI.Place(t1.rectTransform, 0, 2, w, 34);
                TextMeshProUGUI t2 = MenuUI.Text(s, cfg.monoFont, bottom, 22, c, TextAlignmentOptions.Center, 8);
                MenuUI.Place(t2.rectTransform, 0, 34, w, 26);
            }
            CanvasGroup cg = s.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            s.gameObject.SetActive(false);
            return s;
        }

        // Caveat Brush's atlas may lack Turkish letters (not verified): fall back to Barlow for the missing ones
        static void EnsureHandFallback(MainMenuConfig cfg)
        {
            if (cfg.handFont == null || cfg.bodyFont == null) return;
            if (cfg.handFont.fallbackFontAssetTable == null) cfg.handFont.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
            if (!cfg.handFont.fallbackFontAssetTable.Contains(cfg.bodyFont)) cfg.handFont.fallbackFontAssetTable.Add(cfg.bodyFont);
        }

        // ------------------------------------------------------------------ state from the server

        /// <summary>A lobby state arrived (also ping-only ones; nothing moves unless pick or progress changed).</summary>
        public void OnState()
        {
            int newPick = UPNetworkManager.SelectedOperation;
            int newDone = UPNetworkManager.HostCompleted;
            bool first = !hasState;
            bool pickChanged = !first && newPick != serverPick;
            bool doneChanged = first || newDone != completed;
            serverPick = newPick;
            completed = newDone;
            if (first)
            {
                hasState = true;
                shownPick = look = serverPick;
                foreach (Tab t in tabs) t.Paint(false);
                ShowBody(look, false);
                if (shown) PlayIn(0f);
                return;
            }
            if (doneChanged) foreach (Tab t in tabs) t.Paint(false);
            if (pickChanged && pendingPick < 0 && !dialogOpen)
            {
                SetShownPick(serverPick, true);
                if (!UPNetworkManager.IsHost) RemotePickChanged?.Invoke();
            }
            else if (doneChanged) ShowBody(BodyTarget, false);
        }

        public void SetCountdown(bool on)
        {
            counting = on;
            foreach (Tab t in tabs) t.Paint(true);
        }

        // ------------------------------------------------------------------ per frame

        public void Tick(Vector2 mouse, bool mouseActive)
        {
            if (!hasState) return;
            if (pendingPick >= 0 && Time.unscaledTime >= pendingAt) SendPending();
            if (Selected && mouseActive)
            {
                int t = TabAt(mouse);
                if (t >= 0 && t != look) SetLook(t, true);
            }
        }

        int TabAt(Vector2 screen)
        {
            for (int i = 0; i < tabs.Length; i++)
                if (RectTransformUtility.RectangleContainsScreenPoint(tabs[i].Root, screen, null)) return i;
            return -1;
        }

        // ------------------------------------------------------------------ look (local)

        /// <summary>←/→ on the folder: moves the look; false at the far right edge (thunk) — the lobby handles ← on the first tab.</summary>
        public override bool Adjust(int dir, bool repeat)
        {
            int to = look + dir;
            if (to < 0 || to >= tabs.Length)
            {
                if (!repeat) { Audio?.Play(MenuAudio.Cue.Denied, 0.25f); tabs[look].Blink(); }
                return false;
            }
            SetLook(to, true);
            return true;
        }

        void SetLook(int i, bool sound)
        {
            int old = look;
            look = Mathf.Clamp(i, 0, tabs.Length - 1);
            if (old != look)
            {
                tabs[old].Paint(true);
                tabs[look].Paint(true);
            }
            ShowBody(BodyTarget, true);
        }

        /// <summary>Esc ladder: with look ≠ pick the look snaps back first. True when it did.</summary>
        public bool SnapLook()
        {
            if (look == shownPick) return false;
            Audio?.Play(MenuAudio.Cue.Back, 0.3f);
            SetLook(shownPick, false);
            return true;
        }

        int BodyTarget => Selected ? look : shownPick;

        // ------------------------------------------------------------------ commit (host)

        /// <summary>Enter / Space / A / a click: commit the looked-at tab (a click first looks at the tab under it).</summary>
        public override void Press()
        {
            Mouse m = Mouse.current;
            if (m != null && m.leftButton.wasPressedThisFrame)
            {
                int t = TabAt(m.position.ReadValue());
                if (t >= 0 && t != look) SetLook(t, false);
            }
            TryCommit(look, false);
        }

        /// <summary>Q/E · LB/RB from anywhere on the page: the host steps the pick (sent after 0.3 s of quiet).</summary>
        public void StepPick(int dir)
        {
            if (!hasState) return;
            int from = pendingPick >= 0 ? pendingPick : shownPick;
            int to = from + dir;
            if (to < 0 || to >= tabs.Length) { Audio?.Play(MenuAudio.Cue.Denied, 0.25f); tabs[from].Blink(); return; }
            TryCommit(to, true);
        }

        void TryCommit(int index, bool step)
        {
            if (!UPNetworkManager.IsHost)
            {
                Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
                BlinkFrame();
                owner.Deny("> OPERASYONU KOMUTAN SEÇER");
                return;
            }
            if (counting || owner.Counting)
            {
                Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
                owner.Deny("> GERİ SAYIMDA OPERASYON DEĞİŞMEZ");
                return;
            }
            if (!OperationCatalog.IsUnlocked(completed, index))
            {
                Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
                tabs[index].ShakeLocked(owner.Calm);
                owner.Deny(LockReason(index));
                return;
            }
            if (step)
            {
                // the front tab moves at once (the page swap plays Page); the request waits for a quiet 0.3 s
                pendingPick = index;
                pendingAt = Time.unscaledTime + Settle;
                SetShownPick(index, true);
                if (Selected) SetLook(index, false);
                return;
            }
            pendingPick = -1;
            Request(index);
        }

        void SendPending()
        {
            int index = pendingPick;
            pendingPick = -1;
            Request(index);
        }

        // a finished one asks first; the default pick never does (the host did not choose it)
        void Request(int index)
        {
            if (index == serverPick)
            {
                SetShownPick(serverPick, true);
                Audio?.Play(MenuAudio.Cue.Select, 0.7f, 0.03f);
                return;
            }
            if (OperationCatalog.IsCompleted(completed, index))
            {
                dialogOpen = true;
                SetShownPick(index, true);
                owner.Confirm("BU OPERASYONU ZATEN TAMAMLADINIZ",
                    "Bu bir tekrar oynanış.\nKayıtlı ilerlemeniz olduğu gibi kalır.",
                    "VAZGEÇ", () =>
                    {
                        dialogOpen = false;
                        Audio?.Play(MenuAudio.Cue.Back, 0.4f);
                        SetShownPick(serverPick, true);
                        if (Selected) SetLook(serverPick, false);
                    },
                    "TEKRAR OYNA", () =>
                    {
                        dialogOpen = false;
                        Send(index);
                    });
                return;
            }
            Send(index);
        }

        void Send(int index)
        {
            if (UPNetworkManager.ServerSelectOperation(index))
            {
                Audio?.Play(MenuAudio.Cue.Select, 0.7f, 0.03f);
                serverPick = UPNetworkManager.SelectedOperation;
                SetShownPick(serverPick, true);
            }
            else
            {
                Audio?.Play(MenuAudio.Cue.Denied, 0.4f);
                SetShownPick(serverPick, true);
                owner.Deny("! OPERASYON SEÇİLEMEDİ");
            }
        }

        static string LockReason(int index) =>
            index <= 0 ? "" : "> KİLİTLİ — önce " + OperationCatalog.Get(index - 1).Name + Apostrophe(OperationCatalog.Get(index - 1).Name) + " bitirin";

        // KAÇIŞ'ı, AV'ı: the accusative ending after the last vowel (front ü/i, back ı/u)
        static string Apostrophe(string name)
        {
            for (int i = name.Length - 1; i >= 0; i--)
            {
                char c = name[i];   // the names are upper case
                if ("EİÖÜ".IndexOf(c) >= 0) return c == 'Ö' || c == 'Ü' ? "'ü" : "'i";
                if ("AIOU".IndexOf(c) >= 0) return c == 'O' || c == 'U' ? "'u" : "'ı";
            }
            return "'ı";
        }

        // ------------------------------------------------------------------ show / hide / focus

        /// <summary>The lobby page showed or hid its full card (not the joining card): the dossier slides in at t 0.24 / out.</summary>
        public void Show(bool on, bool instant)
        {
            shown = on;
            KillSwap();
            group.DOKill();
            Root.DOKill();
            Root.anchoredPosition = basePos;
            if (on)
            {
                // without a lobby state yet it stays hidden; the first state brings it in (OnState)
                if (!hasState) { group.alpha = 0f; return; }
                if (instant) { group.alpha = 1f; Rest(); return; }
                PlayIn(0.24f);
                return;
            }
            if (instant || owner.Calm) { group.alpha = 0f; return; }
            GameObject g = Root.gameObject;
            Root.DOAnchorPos(basePos + new Vector2(60f, 0f), 0.16f).SetEase(Ease.InCubic).Link(g);
            group.DOFade(0f, 0.16f).Link(g);
        }

        // §14.6 Lobby open: folder slides in, the sheet lands, header types, the photo is slapped down, the note is
        // written, the stamp thumps. Reduced motion: a 0.15 s fade with everything in place.
        void PlayIn(float delay)
        {
            GameObject g = Root.gameObject;
            KillSwap();
            group.DOKill();
            Root.DOKill();
            Root.anchoredPosition = basePos;
            Fill(bodyFor < 0 ? BodyTarget : bodyFor);
            Rest();
            group.alpha = 0f;
            if (owner.Calm)
            {
                group.DOFade(1f, 0.15f).SetDelay(delay).Link(g);
                return;
            }
            Root.anchoredPosition = basePos + new Vector2(80f, 0f);
            Root.DOAnchorPos(basePos, 0.32f).SetDelay(delay).SetEase(Ease.OutCubic).Link(g);
            group.DOFade(1f, 0.32f).SetDelay(delay).Link(g);
            arrivingFor = bodyFor;
            swap = Arrive(delay + 0.08f, true, true);
        }

        public override bool Contains(Vector2 screenPoint, Camera cam) =>
            Visible && (base.Contains(screenPoint, cam) || TabAt(screenPoint) >= 0);

        protected override void OnSelected(bool on, bool instant)
        {
            focusFrame.gameObject.SetActive(on);
            idleFrame.gameObject.SetActive(!on);
            focusBar.enabled = on;
            if (!on && look != shownPick) { int old = look; look = shownPick; tabs[old].Paint(true); }
            tabs[look].Paint(!instant);
            ShowBody(BodyTarget, !instant);
            if (on) Audio?.Play(MenuAudio.Cue.Hover, 0.45f, 0.06f);
        }

        void BlinkFrame()
        {
            focusBar.DOKill();
            focusBar.enabled = true;
            focusBar.color = MenuColors.RedHot;
            focusBar.DOColor(MenuColors.Red, 0.2f).Link(Root.gameObject)
                .OnComplete(() => focusBar.enabled = Selected);
            if (owner.Calm) return;
            Root.DOKill(true);
            Root.DOShakeAnchorPos(0.2f, new Vector2(5f, 0f), 18, 0f, false, true).Link(Root.gameObject);
        }

        // ------------------------------------------------------------------ drawing

        void SetShownPick(int index, bool animate)
        {
            int old = shownPick;
            shownPick = index;
            if (old != index) { tabs[old].Paint(animate); tabs[index].Paint(animate); }
            if (!Selected) look = index;
            ShowBody(BodyTarget, animate);
        }

        /// <summary>Shows operation <paramref name="index"/> on the sheet; a new one swaps the page (§14.6), the same one refreshes.</summary>
        void ShowBody(int index, bool animate)
        {
            if (!hasState) return;
            UpdateTape();
            // the page for this operation is already on its way (a click looks, then commits; the Q/E settle sends
            // what is already shown): let it finish instead of cutting it
            if (animate && swap != null && arrivingFor == index) return;
            bool same = index == bodyFor;
            if (same || !animate || !Visible || group.alpha <= 0.01f)
            {
                KillSwap();
                Fill(index);
                Rest();
                return;
            }
            float now = Time.unscaledTime;
            bool hurried = now - lastSwapAt < QuietSwap;
            lastSwapAt = now;
            KillSwap();
            arrivingFor = index;
            if (now - lastPageAt >= 0.1f) { lastPageAt = now; Audio?.Play(MenuAudio.Cue.Page, 0.45f, 0.05f); }
            GameObject g = Root.gameObject;

            if (owner.Calm)
            {
                // reduced motion: a 0.12 s crossfade, no slide, rotation or typing
                swap = DOTween.Sequence().SetTarget(this).Link(g);
                swap.Append(sheetGroup.DOFade(0f, 0.06f));
                swap.AppendCallback(() => { Fill(index); Rest(); sheetGroup.alpha = 0f; });
                swap.Append(sheetGroup.DOFade(1f, 0.06f));
                Sequence calmSwap = swap;
                swap.OnKill(() => { if (swap == calmSwap) swap = null; });
                return;
            }

            // old page out (left, -3°), new page in (from the right, +2°), then the photo, header, note and stamp
            swap = DOTween.Sequence().SetTarget(this).Link(g);
            swap.Append(sheet.DOAnchorPos(sheetPos + new Vector2(-30f, 0f), 0.12f).SetEase(Ease.InCubic));
            swap.Join(sheet.DOLocalRotate(new Vector3(0f, 0f, -3f), 0.12f).SetEase(Ease.InCubic));
            swap.Join(sheetGroup.DOFade(0f, 0.12f));
            swap.AppendCallback(() =>
            {
                Fill(index);
                Rest();
                Sequence rest = Arrive(0f, false, !hurried);
                swap = rest;
            });
        }

        // the arrival of a filled sheet; full = the lobby-open version (bigger slap, punch, staggered text)
        Sequence Arrive(float delay, bool full, bool typing)
        {
            GameObject g = Root.gameObject;
            OperationInfo op = OperationCatalog.Get(bodyFor);
            bool locked = !OperationCatalog.IsUnlocked(completed, bodyFor);
            bool done = OperationCatalog.IsCompleted(completed, bodyFor) && !locked;
            Sequence s = DOTween.Sequence().SetTarget(this).Link(g);
            s.AppendInterval(delay);
            float t0 = delay;

            // the sheet lands
            sheet.anchoredPosition = sheetPos + new Vector2(full ? 30f : 40f, 0f);
            sheet.localEulerAngles = new Vector3(0f, 0f, full ? -4f : 2f);
            sheetGroup.alpha = 0f;
            s.Insert(t0, sheet.DOAnchorPos(sheetPos, full ? 0.36f : 0.22f).SetEase(Ease.OutCubic));
            s.Insert(t0, sheet.DOLocalRotate(new Vector3(0f, 0f, SheetRot), full ? 0.36f : 0.22f).SetEase(Ease.OutCubic));
            s.Insert(t0, sheetGroup.DOFade(1f, full ? 0.2f : 0.14f));

            // header typewriter (0.02 s/char, capped), the secrecy box after it
            if (typing)
            {
                float cap = full ? 0.3f : 0.2f;
                float th = t0 + (full ? 0.18f : 0.06f);
                float d1 = Type(s, fileNo, th, cap);
                float d2 = Type(s, date, th + d1, cap);
                CanvasGroup box = secrecyBox.GetComponent<CanvasGroup>();
                if (box == null) box = secrecyBox.gameObject.AddComponent<CanvasGroup>();
                box.alpha = 0f;
                s.Insert(th + d1 + d2, box.DOFade(1f, 0.12f));
            }

            // photo slap: scale 1.25→1, +9°→+2.5° (lobby open, then a small punch) or 1.15/+6° on a swap
            float tp = t0 + (full ? 0.24f : 0.06f);
            float fromScale = full ? 1.25f : 1.15f, fromRot = full ? 9f : 6f, slap = full ? 0.18f : 0.14f;
            print.localScale = Vector3.one * fromScale;
            print.localEulerAngles = new Vector3(0f, 0f, fromRot);
            CanvasGroup pg = print.GetComponent<CanvasGroup>();
            if (pg == null) { pg = print.gameObject.AddComponent<CanvasGroup>(); pg.blocksRaycasts = false; }
            pg.alpha = 0f;
            s.Insert(tp, print.DOScale(1f, slap).SetEase(Ease.OutBack, 1.4f));
            s.Insert(tp, print.DOLocalRotate(new Vector3(0f, 0f, PhotoRot), slap).SetEase(Ease.OutBack, 1.4f));
            s.Insert(tp, pg.DOFade(1f, slap * 0.6f));
            s.InsertCallback(tp + slap * 0.7f, () => Audio?.Play(MenuAudio.Cue.Stamp, 0.2f, 0.08f));
            clip.anchoredPosition = new Vector2(40f, 22f + 10f);
            s.Insert(tp + slap, clip.DOAnchorPos(new Vector2(40f, 22f), 0.1f).SetEase(Ease.OutQuad));
            if (full) s.Insert(tp + slap, print.DOPunchRotation(new Vector3(0f, 0f, 0.8f), 0.25f, 4));

            // text blocks fade in, staggered (lobby open only; a swap shows them with the sheet)
            if (full)
                for (int i = 0; i < blocks.Length; i++)
                {
                    blocks[i].alpha = 0f;
                    s.Insert(t0 + 0.28f + i * 0.04f, blocks[i].DOFade(1f, 0.2f));
                }

            // locked: the bars are struck in, then ЗАСЕКРЕЧЕНО lands on the photo cover
            float ts = t0 + (full ? 0.68f : 0.3f);
            if (locked)
            {
                Image[] bars = AllBars();
                for (int i = 0; i < bars.Length; i++)
                {
                    RectTransform b = bars[i].rectTransform;
                    b.localScale = new Vector3(0f, 1f, 1f);
                    s.Insert(t0 + 0.08f + i * 0.015f, b.DOScaleX(1f, 0.14f).SetEase(Ease.OutCubic));
                }
                s.InsertCallback(t0 + 0.08f, () => Audio?.Play(MenuAudio.Cue.Strike, 0.3f, 0.05f));
                Thump(s, sealedStamp, 0.8f, ts, false);
            }
            else
            {
                // the commander's note is written, then the finished stamp thumps
                if (typing && note.text.Length > 0)
                {
                    float tn = t0 + (full ? 0.53f : 0.24f);
                    note.maxVisibleCharacters = 0;
                    int n = note.text.Length;
                    s.Insert(tn, DOTween.To(() => note.maxVisibleCharacters, v => note.maxVisibleCharacters = v, n, full ? 0.4f : 0.25f).SetEase(Ease.Linear));
                    s.InsertCallback(tn, () => Audio?.Play(MenuAudio.Cue.Strike, 0.2f, 0.06f));
                }
                if (done) Thump(s, doneStamp, 0.85f, ts, true);
            }
            s.OnKill(() => { if (swap == s) swap = null; });
            return s;
        }

        // one header line typed in; returns how long it takes
        float Type(Sequence s, TextMeshProUGUI t, float at, float cap)
        {
            int n = t.text.Length;
            if (n == 0) return 0f;
            float d = Mathf.Min(cap, n * 0.02f);
            t.maxVisibleCharacters = 0;
            s.Insert(at, DOTween.To(() => t.maxVisibleCharacters, v =>
            {
                if (v > t.maxVisibleCharacters && Time.unscaledTime - lastTypeAt >= 0.06f)
                {
                    lastTypeAt = Time.unscaledTime;
                    Audio?.Play(MenuAudio.Cue.Type, 0.25f, 0.08f);
                }
                t.maxVisibleCharacters = v;
            }, n, d).SetEase(Ease.Linear));
            return d;
        }

        // the stamp thump (§13.8): big and tilted → its place, ink fades in, the sheet gives a 2 px nudge
        void Thump(Sequence s, RectTransform stamp, float alpha, float at, bool sound)
        {
            CanvasGroup cg = stamp.GetComponent<CanvasGroup>();
            stamp.gameObject.SetActive(true);
            cg.alpha = 0f;
            stamp.localScale = Vector3.one * 1.4f;
            stamp.localEulerAngles = new Vector3(0f, 0f, -14f);
            s.Insert(at, cg.DOFade(alpha, 0.16f));
            s.Insert(at, stamp.DOScale(1f, 0.16f).SetEase(Ease.OutBack, 1.5f));
            s.Insert(at, stamp.DOLocalRotate(new Vector3(0f, 0f, StampRot), 0.16f).SetEase(Ease.OutBack, 1.5f));
            s.Insert(at + 0.14f, sheet.DOPunchAnchorPos(new Vector2(0f, -2f), 0.15f, 6, 0.5f));
            s.InsertCallback(at + 0.12f, () => Audio?.Play(MenuAudio.Cue.Stamp, sound ? 0.4f : 0.3f, 0.05f));
        }

        // a running swap is cut off and everything put where it ends (§14.6 interruption)
        void KillSwap()
        {
            if (swap == null) return;
            Sequence s = swap;
            swap = null;
            s.Kill();
            if (bodyFor >= 0) Rest();
        }

        // the resting pose of every moving part
        void Rest()
        {
            sheet.anchoredPosition = sheetPos;
            sheet.localEulerAngles = new Vector3(0f, 0f, SheetRot);
            sheetGroup.alpha = 1f;
            print.localScale = Vector3.one;
            print.localEulerAngles = new Vector3(0f, 0f, PhotoRot);
            CanvasGroup pg = print.GetComponent<CanvasGroup>();
            if (pg != null) pg.alpha = 1f;
            CanvasGroup box = secrecyBox.GetComponent<CanvasGroup>();
            if (box != null) box.alpha = 1f;
            clip.anchoredPosition = new Vector2(40f, 22f);
            foreach (CanvasGroup b in blocks) b.alpha = 1f;
            foreach (Image b in AllBars()) b.rectTransform.localScale = Vector3.one;
            fileNo.maxVisibleCharacters = date.maxVisibleCharacters = note.maxVisibleCharacters = 99999;
            foreach (RectTransform st in new[] { doneStamp, sealedStamp })
            {
                st.localScale = Vector3.one;
                st.localEulerAngles = new Vector3(0f, 0f, StampRot);
            }
            doneStamp.GetComponent<CanvasGroup>().alpha = 0.85f;
            sealedStamp.GetComponent<CanvasGroup>().alpha = 0.8f;
        }

        Image[] AllBars()
        {
            var list = new System.Collections.Generic.List<Image>();
            foreach (Image b in new[] { nameBar, codeBar, captionBar }) if (b.enabled) list.Add(b);
            foreach (Image[] set in new[] { goalBars, missionBars, threatBars })
                foreach (Image b in set) if (b.enabled) list.Add(b);
            return list.ToArray();
        }

        // writes operation index's fields and its locked / finished state onto the sheet, no motion
        void Fill(int index)
        {
            bodyFor = index;
            OperationInfo op = OperationCatalog.Get(index);
            bool locked = !OperationCatalog.IsUnlocked(completed, index);
            bool done = OperationCatalog.IsCompleted(completed, index) && !locked;

            fileNo.text = op.FileNo ?? "";
            date.text = op.Date ?? "";
            secrecy.text = op.Secrecy ?? "";

            nameText.text = op.Name;
            nameText.enabled = !locked;
            nameBar.enabled = locked;

            string cyr = op.Cyrillic ?? "";
            int open = cyr.IndexOf('«');
            codename.text = locked && open >= 0 ? cyr.Substring(0, open + 1) : cyr;
            codeBar.enabled = codeClose.enabled = locked && open >= 0;
            if (codeBar.enabled)
            {
                codename.ForceMeshUpdate();
                float x = 52f - SheetX + codename.preferredWidth + 6f;
                RectTransform cb = codeBar.rectTransform;
                cb.anchoredPosition = new Vector2(x, cb.anchoredPosition.y);
                RectTransform cc = codeClose.rectTransform;
                cc.anchoredPosition = new Vector2(x + 126f, cc.anchoredPosition.y);
            }

            goal.text = locked ? "" : op.Goal ?? "";
            mission.text = locked ? "" : op.Mission ?? "";
            foreach (Image b in goalBars) b.enabled = locked;
            foreach (Image b in missionBars) b.enabled = locked;
            for (int i = 0; i < 3; i++)
            {
                string line = op.Threats != null && i < op.Threats.Length ? op.Threats[i] : null;
                threats[i].text = locked || line == null ? "" : line;
                threatBars[i].enabled = locked;
                threatDots[i].enabled = locked || line != null;
            }

            photo.texture = PhotoFor(index, out Rect uv, out Color tint);
            photo.uvRect = uv;
            photo.color = tint;
            photoCover.gameObject.SetActive(locked);
            sealedStamp.gameObject.SetActive(locked);
            caption.text = locked ? "" : op.Caption ?? "";
            captionBar.enabled = locked;

            note.text = locked ? "" : op.Note ?? "";
            note.gameObject.SetActive(!locked);
            doneStamp.gameObject.SetActive(done);
            reason.text = locked ? LockReason(index).TrimStart('>', ' ') : "";
        }

        void UpdateTape()
        {
            bool on = Selected && look != shownPick;
            tape.gameObject.SetActive(on);
            if (on) preview.text = "ÖNİZLEME · SEÇİLİ: " + OperationCatalog.Get(shownPick).Name;
        }

        // ------------------------------------------------------------------ the photo

        // a real photo from the config wins (centre-cropped to the print); otherwise a sepia crop of the key art
        Texture PhotoFor(int index, out Rect uv, out Color tint)
        {
            const float aspect = 292f / 214f;
            Texture2D own = cfg.operationPhotos != null && index < cfg.operationPhotos.Length ? cfg.operationPhotos[index] : null;
            if (own != null)
            {
                float a = (float)own.width / own.height;
                uv = a > aspect ? new Rect((1f - aspect / a) * 0.5f, 0f, aspect / a, 1f) : new Rect(0f, (1f - a / aspect) * 0.5f, 1f, a / aspect);
                tint = Color.white;
                return own;
            }
            Texture2D recon = Recon(cfg.keyArt, index);
            if (recon != null) { uv = new Rect(0f, 0f, 1f, 1f); tint = Color.white; return recon; }
            uv = Crops[Mathf.Clamp(index, 0, Crops.Length - 1)];
            tint = TintOnly;
            return cfg.keyArt;
        }

        // once per crop: blit the key-art crop into a small render texture, read it back and turn it into sepia
        // (luminance × #C8B28A × gain); about a few ms, no asset change. Null if the GPU read fails.
        static Texture2D Recon(Texture2D art, int index)
        {
            if (art == null) return null;
            if (reconSource != art) { reconSource = art; reconCache = new Texture2D[Crops.Length]; }
            index = Mathf.Clamp(index, 0, Crops.Length - 1);
            if (reconCache[index] != null) return reconCache[index];
            const int w = 584, h = 428;
            RenderTexture prev = RenderTexture.active;
            RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                Rect c = Crops[index];
                Graphics.Blit(art, rt, new Vector2(c.width, c.height), new Vector2(c.x, c.y));
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false, false) { name = "OperationRecon_" + index, hideFlags = HideFlags.DontSave };
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
                Color32[] px = tex.GetPixels32();
                float gain = Gains[index];
                for (int i = 0; i < px.Length; i++)
                {
                    float l = (0.299f * px[i].r + 0.587f * px[i].g + 0.114f * px[i].b) / 255f * gain;
                    px[i] = new Color32((byte)Mathf.Clamp(l * SepiaTone.r * 255f, 0f, 255f),
                                        (byte)Mathf.Clamp(l * SepiaTone.g * 255f, 0f, 255f),
                                        (byte)Mathf.Clamp(l * SepiaTone.b * 255f, 0f, 255f), 255);
                }
                tex.SetPixels32(px);
                tex.Apply(false, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                reconCache[index] = tex;
                return tex;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Lobby] operation photo: sepia copy failed, using a tinted crop (" + e.Message + ")");
                return null;
            }
            finally
            {
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        public string Hint(bool pad)
        {
            bool hostSide = UPNetworkManager.IsHost;
            if (pad) return hostSide ? "←→ BAK   A SEÇ   ↓ GERİ" : "←→ BAK   ↓ GERİ";
            return hostSide ? "←→ BAK   ENTER SEÇ   ↓ GERİ" : "←→ BAK   ↓ GERİ";
        }

        // ------------------------------------------------------------------ one tab

        /// <summary>A folder tab (§14.5): Manila and raised when picked (seamless with the folder), ManilaBack behind it otherwise.</summary>
        sealed class Tab
        {
            readonly LobbyOperationFolder f;
            readonly int index;
            public readonly RectTransform Root;
            public readonly TextMeshProUGUI Name;
            readonly TextMeshProUGUI number;
            readonly Image fill, redaction, underline;
            readonly Image[] lookEdge;
            readonly Image[] tickBars;
            readonly RectTransform tick, padlock;
            readonly Image[] padlockParts;

            public Tab(LobbyOperationFolder f, Transform parent, int index)
            {
                this.f = f;
                this.index = index;
                MainMenuConfig cfg = f.cfg;
                Root = MenuUI.Place(MenuUI.Node("Tab_" + index, parent), TabX[index], TabY, TabW, TabH);
                fill = MenuUI.Box(Root, ManilaBack);
                MenuUI.Stretch(fill.rectTransform);
                lookEdge = Frame(Root, MenuColors.Bone, 2f);
                number = MenuUI.Text(Root, cfg.monoFont, (index + 1).ToString("00"), 22, MenuColors.BoneDim, TextAlignmentOptions.MidlineLeft);
                MenuUI.Place(number.rectTransform, 12, 0, 40, TabH);
                Name = MenuUI.Text(Root, cfg.itemFont, OperationCatalog.Get(index).Name, 28, MenuColors.Bone, TextAlignmentOptions.MidlineLeft, 3);
                MenuUI.Place(Name.rectTransform, 48, 0, 160, TabH);
                underline = MenuUI.Box(Root, MenuColors.Red);
                MenuUI.Place(underline.rectTransform, 48, TabH - 9, 60, 3);
                underline.rectTransform.pivot = new Vector2(0f, 1f);
                redaction = MenuUI.Box(Root, Redact);
                MenuUI.Place(redaction.rectTransform, 48, 14, 110, 20);

                // tick: two bars from one corner
                tick = MenuUI.Node("Tick", Root);
                tick.anchorMin = tick.anchorMax = new Vector2(0f, 1f);
                tick.sizeDelta = Vector2.zero;
                tick.anchoredPosition = new Vector2(214f, -TabH * 0.5f - 2f);
                tickBars = new[] { Bar(tick, 7f, 135f), Bar(tick, 14f, 50f) };

                // padlock: a body and a hollow shackle
                padlock = MenuUI.Place(MenuUI.Node("Padlock", Root), 208, 14, 14, 20);
                Image lockBody = MenuUI.Box(padlock, MenuColors.BoneDim);
                MenuUI.Place(lockBody.rectTransform, 0, 9, 14, 11);
                RectTransform shackle = MenuUI.Place(MenuUI.Node("Shackle", padlock), 2, 0, 10, 10);
                MenuUI.Frame(shackle, MenuColors.BoneDim, 2f);
                padlockParts = padlock.GetComponentsInChildren<Image>(true);
            }

            static Image[] Frame(RectTransform rt, Color c, float px)
            {
                int before = rt.childCount;
                MenuUI.Frame(rt, c, px);
                var list = new Image[rt.childCount - before];
                for (int i = before; i < rt.childCount; i++) list[i - before] = rt.GetChild(i).GetComponent<Image>();
                return list;
            }

            static Image Bar(RectTransform parent, float length, float angle)
            {
                Image img = MenuUI.Box(parent, MenuColors.Bone);
                RectTransform b = img.rectTransform;
                b.anchorMin = b.anchorMax = new Vector2(0.5f, 0.5f);
                b.pivot = new Vector2(0f, 0.5f);
                b.sizeDelta = new Vector2(length, 3f);
                b.anchoredPosition = new Vector2(0f, -6f);
                b.localEulerAngles = new Vector3(0f, 0f, angle);
                return img;
            }

            Color TextColor(bool picked) => picked ? Ink : MenuColors.Bone;

            public void Paint(bool animate)
            {
                bool picked = f.shownPick == index;
                bool locked = !OperationCatalog.IsUnlocked(f.completed, index);
                bool done = OperationCatalog.IsCompleted(f.completed, index);
                bool looked = f.Selected && f.look == index;
                float a = f.counting && !picked ? 0.4f : 1f;
                Color text = TextColor(picked);
                GameObject g = f.Root.gameObject;

                Name.enabled = !locked;
                redaction.enabled = locked;
                padlock.gameObject.SetActive(locked);
                tick.gameObject.SetActive(done && !locked);
                number.color = (locked ? MenuColors.Disabled : picked ? InkDim : MenuColors.BoneDim).A(a);
                Name.color = text.A(a);
                foreach (Image t in tickBars) t.color = text.A(a);
                foreach (Image p in padlockParts) { p.DOKill(); p.color = text.A(a); }
                foreach (Image e in lookEdge) { e.DOKill(); e.enabled = looked; e.color = text; }

                // the picked tab's seam patch hides the folder's top border under it
                if (picked)
                {
                    f.seam.anchoredPosition = new Vector2(TabX[index] + 1f, f.seam.anchoredPosition.y);
                    Name.ForceMeshUpdate();
                    float w = Mathf.Clamp(Name.preferredWidth, 30f, 160f);
                    underline.rectTransform.sizeDelta = new Vector2(w, 3f);
                }
                underline.enabled = picked && !locked;

                float y = picked ? FrontY : TabY, h = picked ? FrontH : TabH;
                fill.DOKill();
                Root.DOKill(true);
                underline.rectTransform.DOKill();
                if (animate && !f.owner.Calm)
                {
                    fill.DOColor(picked ? Manila : ManilaBack, picked ? 0.16f : 0.12f).Link(g);
                    Root.DOAnchorPosY(-y, picked ? 0.16f : 0.12f).SetEase(picked ? Ease.OutBack : Ease.OutCubic).Link(g);
                    Root.DOSizeDelta(new Vector2(TabW, h), picked ? 0.16f : 0.12f).SetEase(Ease.OutCubic).Link(g);
                    if (picked)
                    {
                        underline.rectTransform.localScale = new Vector3(0f, 1f, 1f);
                        underline.rectTransform.DOScaleX(1f, 0.22f).SetEase(Ease.OutCubic).Link(g);
                    }
                }
                else
                {
                    fill.color = picked ? Manila : ManilaBack;
                    Root.anchoredPosition = new Vector2(Root.anchoredPosition.x, -y);
                    Root.sizeDelta = new Vector2(TabW, h);
                    underline.rectTransform.localScale = Vector3.one;
                }
            }

            public void Blink()
            {
                bool picked = f.shownPick == index;
                foreach (Image e in lookEdge)
                {
                    e.enabled = true;
                    e.DOKill();
                    e.color = MenuColors.Red;
                    e.DOColor(TextColor(picked), 0.1f).SetDelay(0.1f).Link(f.Root.gameObject)
                        .OnComplete(() => e.enabled = f.Selected && f.look == index);
                }
            }

            public void ShakeLocked(bool calm)
            {
                GameObject g = f.Root.gameObject;
                Color back = TextColor(f.shownPick == index);
                foreach (Image im in padlockParts)
                {
                    im.DOKill();
                    im.color = MenuColors.RedHot;
                    im.DOColor(back, 0.15f).Link(g);
                }
                if (calm) return;
                Root.DOKill(true);
                Root.DOShakeAnchorPos(0.25f, new Vector2(6f, 0f), 20, 0f, false, true).Link(g);
                padlock.DOKill(true);
                padlock.DOPunchScale(Vector3.one * 0.25f, 0.2f).Link(g);
            }
        }
    }
}
