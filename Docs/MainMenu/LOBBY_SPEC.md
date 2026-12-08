# Project Silent: Lobby Screen UX, Motion and Sound Spec

A new page of the main menu in `UX_SPEC.md`. It uses the same palette tokens, type table, 1920x1080 top-left coordinates, DOTween defaults (§4), transitions (§5), sound bus rules (§9) and accessibility rules (§10). Nothing here changes Main, Settings or Credits. There is no character select, no colour change, no kick and no operation select.

> **Supersedes, record first:**
> - OYNA now opens the lobby instead of the dive. The §6 dive plays when the lobby countdown ends (§7 below).
> - The open question in UX_SPEC §13 ("Steam invite accepted while in the menu") is decided: the invitee lands in the lobby, or in the boat if a game is already running.
> - `MainMenuController.Start` currently sends invite launches straight to the cabin (`GameFlow.StartGame(joining: true)`). It must route to the lobby when no game is running.
> - `MAIN_GDD.md` (Ana menü / Oyuncular ve bağlantı) and `WORKLOG.md` must record this in the build task.

---

## 1. Layout (card = Settings card, 1920x1080, origin top-left)

Backing: (80,80) → (1040,1000), `ink`@0.88, 1 px `rule` border, square corners. Content runs from x 160 to 1000 (840 px).

```
y 120  MÜRETTEBAT (Barlow Bold 52, bone) ........ ДЕЛО № 0417-С / ЭКИПАЖ (PT Mono 22, bone-dim, right at x 1000)
y 186  > 2/4 KİŞİ · 1 HAZIR · STEAM BAĞLI        (VT323 26, phosphor@0.85)
y 230  hairline
y 244  column heads, Barlow Medium 22 bone-dim:  İSİM (x 210)   GECİKME (x 620)   DURUM (x 800)
y 280  roster: 4 rows × 72 (280 / 352 / 424 / 496 → ends 568)
y 584  hairline
y 600  chat log  (160,600) → (1000,792), 6 lines × 32
y 800  chat input (160,800) 840x48, 1 px bone@0.3 frame
y 860  status line (VT323 26), x 160
y 900  hairline
y 930  [AYRIL]      [AYARLAR]      [DAVET ET]      [HAZIR | DALIŞ BAŞLAT]
y 1012 hint line, bottom-right outside the card (1800, right-aligned), as on Main
```

**Buttons** (`MenuButton`, height 56, Barlow SemiBold 30 as built). x / width: AYRIL 160/160, AYARLAR 336/180, DAVET ET 540/180, primary 740/260. "DALIŞ BAŞLAT" and "HAZIR DEĞİL" are about 210 px at 30 px with spacing 3, so they fit in 260. The primary sits rightmost like UYGULA, and AYRIL sits far left like SIFIRLA.

### 1.1 Roster row (72 high, no backing unless a state says so)
| Element | Position (row-relative) | Font / size / token |
|---|---|---|
| Slot index `01`–`04` | x 160, y +26 | PT Mono 22, `bone-dim` |
| Steam name | x 210, y +14, box 380x44 | Barlow SemiBold 34, `bone`. Rich text off. `TextOverflowModes.Ellipsis` with wrapping off; `MenuUI.Text` defaults to Overflow, so set both. |
| `· SEN` (local player only) | right after the name; on the local row the name box clamps to 320 px so the tag (about 50 px) ends before x 600 | Barlow Medium 22, `bone-dim` |
| Signal bars | x 620, 3 bars 6 px wide, 3 px gap, heights 10/16/22, bottom at y +48 | lit bars use the tier colour, unlit bars `bone-dim`@0.25 |
| Ping number `42 ms` | x 650–770, right-aligned, y +22 | PT Mono 26, tier colour |
| Status cell | x 800–1000 | see states |

Ping tiers: **good < 80 ms** (3 bars, `phosphor`), **mid 80–149** (2 bars, `brass`), **bad ≥ 150** (1 bar, `red-hot`). The bar count and the number carry the meaning; colour is secondary (§10). The host row shows `—` in `bone-dim` with no bars, because its ping is 0. Each client's value is its round trip to the host, synced to everyone. Refresh it every 2 s and do not tween the digits.

---

## 2. States

| Element | State | Look |
|---|---|---|
| Row | **vacant** | index `bone-dim`. `BOŞ YER` in Barlow Medium 30, `bone-dim`. A 1 px `rule` dashed line from x 210 to 1000 at y +48. No bars, empty status cell. |
| Row | **occupied, not ready** | name `bone`. Status: a 14x14 hollow square (1 px `bone-dim`) + `BEKLİYOR` in Barlow Medium 26, `bone-dim`. |
| Row | **ready** | Status: a 14x14 filled `bone` square + `HAZIR` in Barlow Bold 26, `bone`, spacing 4. (14 px, not 10, so the filled-vs-hollow value read survives at 720p, where 10 px drops to about 7.) |
| Row | **host** | Status: `ODA SAHİBİ` in Barlow Bold 22, `brass`, inside a 1 px `brass`@0.6 frame (padding 6/2). The host has no ready state. |
| Row | **joining** (seat taken, name not known yet) | name slot: `BAĞLANIYOR…` in VT323 26, `phosphor`@0.6, with dots cycling every 0.4 s |
| Button | idle / focus / press / disabled | UX §4.3 unchanged, with one exception: **disabled buttons stay focusable** so the status line can say why (the Settings disabled-row precedent, §4.2). Press on a disabled button gives `Denied` + the reason. **Focused + disabled:** frame `bone`, no `red` fill, text `disabled`, plus a 3 px `red` bar 40 high, 8 px left of the button (the Settings row focus bar). The frame and bar carry focus, because `disabled` text on the `red`@0.85 fill would be about 1.2:1. |
| Primary (client) | `HAZIR` ↔ `HAZIR DEĞİL` | The label swaps on press. A crossfade of 0.1 s; the frame does not move. |
| Primary (host) | `DALIŞ BAŞLAT` | Enabled when every other member is ready, or the host is alone. During the countdown it becomes `İPTAL`, enabled and focused. Clients' `HAZIR DEĞİL` stays enabled during the countdown (pressing it cancels, §6). |
| DAVET ET | disabled | Steam off, lobby full (4/4), or the countdown is running |
| Chat input | idle | `> ENTER / T: YAZ` in VT323 28, `phosphor`@0.45 (gamepad: `> SOHBET: KLAVYE`) |
| Chat input | **focused** (selection on it) | frame `bone`, a 3 px red bar at x 136 (Settings row focus) |
| Chat input | **typing** | frame `bone`, a `phosphor` caret `_` blinking 0.5 s, the counter `37/120` in PT Mono 22 at x 990 right-aligned (`bone-dim`, `brass` from 110). Backdrop is unchanged. |
| Status line | info / blocker | `> 1 KİŞİ HAZIR DEĞİL`, in `phosphor`@0.85 |
| Status line | error | `! STEAM ARAYÜZÜ AÇILAMADI`, in `brass` with a `!` prefix (colour is not the only cue) |
| Whole card | **countdown** | see §6 |

**Status line priority** (the first one that applies is shown):
1. An error from the last 4 s (`! …`).
2. The reason for a focused disabled control: DAVET ET shows `> STEAM KAPALI: DAVET GÖNDERİLEMEZ` or `> EKİP DOLU (4/4)`; DALIŞ BAŞLAT shows `> 2 KİŞİ HAZIR DEĞİL`.
3. Progress: `> ODA KURULUYOR…`.
4. The host's standing blocker, shown even when unfocused: `> 1 KİŞİ HAZIR DEĞİL`.
5. Empty.

---

## 3. Chat

- **Font: VT323 28 for the chat body, kept in `phosphor`.** Evidence, from reading the assets: `VT323 SDF.asset` is a dynamic atlas whose character table already holds U+0130 İ, U+0131 ı, U+015E Ş, U+015F ş, U+011E Ğ, U+011F ğ, and the menu already prints Turkish in it ("SÜRÜM", "KABİNDEKİ…"). `PT Mono SDF.asset` is also dynamic, and its table shows no Ş yet, which only means it was never requested.
- **Fallback chain on the chat and name texts:** VT323 → PT Mono (Cyrillic names) → LiberationSans. Emoji are not supported and show TMP's missing glyph.
- **Build check:** type `İŞĞÇÖÜ ışğçöü` in a chat line and in a Steam name, at 720p.
- **Line format:** `Turan> mesaj`. Each log entry is **two TMP objects**, because rich text is off and one text can't hold two colours:
  - the name `Turan>` in `bone`, truncated to 16 characters + `…`, sized to its preferred width;
  - the message in `phosphor`@0.85, starting 8 px after the name, wrapping inside its own column to x 1000, so continuation lines align under the message start.
- **System lines** are one object in `phosphor`@0.55: `> Ahmet katıldı` / `> Ahmet ayrıldı` / `> Ahmet hazır` / `> Dalış başlıyor`.
- **Rich text off** on both log objects and on the `TMP_InputField` (`richText = false`, `characterLimit = 120`, `SingleLine`). Trim whitespace and drop empty messages.
- **Wrap:** VT323 28 is about 14 px per character, so a line holds about 60 characters (measure this at build). A full message wraps to about 3 lines. The log shows the newest 6 visual lines; older lines push out upward. There is no scrollback in this version.
- **Server rate limit:** the numbers belong to network-programmer. The suggested value is 3 messages per 5 s per player. When a message is rejected, the status line shows `! ÇOK HIZLI, BEKLE`, the draft stays in the field and `Denied` plays.

---

## 4. Input and focus

Focus stops, in order: **chat input → button row** (AYRIL, AYARLAR, DAVET ET, primary). Roster rows are not focusable because they have no actions. The selection is the same shared one as on Main: mouse hover moves it.

- **Default focus on open:** client → HAZIR. Host → DAVET ET if Steam is on, otherwise DALIŞ BAŞLAT.
- **Navigation:** ↑↓ moves between the chat input and the button row. ←→ moves along the row and does not wrap (Settings precedent). Returning to the row restores the last focused button.

| Action | Keyboard | Gamepad | Mouse |
|---|---|---|---|
| Start typing | **T** anywhere, or Enter / Space on the chat input | not available, see below | click the input |
| Send | Enter (empty → just closes typing) | — | — |
| Cancel typing | Esc (clears the draft) | — | click outside the input |
| Confirm button | Enter / Space | A | click |
| Primary shortcut | — | **Y** (HAZIR toggle / DALIŞ BAŞLAT / İPTAL), Settings' Y=apply precedent | — |
| Esc / Backspace / B | 1. typing → cancel typing; 2. countdown and host → cancel; 3. otherwise → select AYRIL (Esc-on-Main precedent, it does not leave) | B, same as 2–3 | — |

- **Typing lifecycle:**
  - T works only on the lobby page with no dialog, no Settings and no countdown.
  - The key that opens typing (T, Enter or Space) is consumed that frame, so no `t` lands in the field and no empty line is sent.
  - Enter sends and **closes** typing, and the selection returns to the chat input; press T again for the next message.
  - A mouse click on a button while typing closes typing (the draft is kept) and then presses that button.
- **While typing**, the input field swallows every key except Enter and Esc: arrows, Q/E, Space, Backspace, T, Y and letters all go to the field, and menu navigation and hover selection are suspended. The hint line reads `ENTER GÖNDER   ESC VAZGEÇ`.
- **Gamepad chat (decided simply):** the chat log is readable, but writing needs a keyboard. A on the chat input shows `> SOHBET İÇİN KLAVYE GEREKİR` on the status line and plays `Denied`. This is the one documented exception to gamepad-only operation. Steam's gamepad text input is out of scope.
- **AYRIL** opens a dialog: `LOBİDEN AYRILINSIN MI?` with HAYIR (default focus) / EVET. For the host the sub-line is `Ekip ana menüye döner.` (VT323).
- **AYARLAR** opens the existing Settings page. The card is already the same size, so only the content swaps (§5.1 steps 1 and 4; the panel does not resize). Back returns to the lobby with focus on AYARLAR. Lobby events keep running underneath and chat lines queue.
- **Hint line:** idle `↑↓←→ SEÇ   ENTER ONAYLA   T SOHBET   ESC GERİ`; host countdown `ESC İPTAL`; gamepad glyphs per §3.

---

## 5. Motion (DOTween defaults from UX §4; RM = reduced motion via `GameSettings.ReducedMotion`)

| Event | Motion | RM version | Sound |
|---|---|---|---|
| Open (OYNA → lobby) | UX §5.1: Main items out, panel widens to 960 and goes 0.55→0.88, backdrop push-in. Lobby rows stagger in (0.24 s `OutCubic`, 0.03 s apart). The status line reads `> ODA KURULUYOR…` until the room exists. | panel and backdrop snap, content alpha 0→1 over 0.15 s | `Page` |
| Back to Main (AYRIL EVET) | UX §5.2 mirror | fade 0.15 s | `Back` |
| Members already present when the page opens (including the host's own row) | arrive with the page's row stagger, silently, with no system chat line | same | — |
| Player joins (only after the page is shown) | Vacant text out (0.1 s). The name types in at 0.03 s/char, capped at 0.45 s total, with a `phosphor` caret `_` riding the last letter that blinks twice (0.15 s on/off) and disappears, as on the boot subtitle (UX §7). Row backing `bone`@0.08→0 over 0.4 s. Ping and status fade in at +0.2 s. | name appears instantly, no caret; backing flash only | `Radio` (new) |
| Player leaves | A 2 px `bone` strike-through draws left→right across the name (0.2 s `OutCubic`), holds 0.5 s, then the row fades 0.2 s. Rows below slide up one slot (0.2 s `OutCubic`), keeping join order with the host always in row 01. | strike shown instantly, hold 0.5 s, cut | `Strike` (new) |
| Ready | Filled square scales 1.4→1 and `HAZIR` alpha 0→1 + scale 1.15→1 (0.16 s `OutBack(1.5)`). Not rotated, no panel shake. | instant swap | `Stamp` @0.35 |
| Unready | `HAZIR` fades out 0.1 s, `BEKLİYOR` fades in 0.12 s | instant | `Back` @0.4 |
| Chat line | New line alpha 0→1, y +8→0 (0.12 s `OutQuad`). Older lines move up (0.12 s). Player text reveals at 0.008 s/char, capped at 0.25 s; system lines appear whole. | instant, no slide | `Chat` (new), at most one per 0.12 s |
| Start / stop typing | input frame alpha 0.3→1 and caret on (0.1 s) / reverse | same, no caret blink | `Hover` @0.3 |
| Countdown start | §6, plus the backdrop's sail-window glows brighten to 1.15 over 0.3 s `OutQuad` (UX §11.12, "the crew is waiting"; `MenuBackdrop.glowBoost`) and hold until the dive or cancel | §6; glows snap to 1.15 | `Stamp` + `Dialog` |
| Countdown tick (3, 2, 1) | the number swaps with scale 1.25→1 (0.18 s `OutCubic`) and the previous number fades 0.1 s; the last second is drawn in `red-hot` | swap, no scale | `Countdown` @0.5; the last one sharper (needs a pitch argument on `MenuAudio.Play`, or a second clip) |
| Cancel | A 2 px `bone` line strikes through the stamp left→right (0.12 s `OutCubic`, the same stroke as a leaving player's name), then stamp alpha → 0 (0.15 s); number scales 1→0.8 + fade (0.12 s), chat block back to alpha 1 (0.2 s), glows back to 1.0 (0.3 s), buttons re-enable | strike shown instantly, then fades only; glows snap back | `Relay` @0.5 |
| Dive | §7 | UX §6 RM version | UX §6 cues |
| Error / denied | the status line types in at 0.015 s/char | instant | `Denied` @0.4 |

**Idle drift (UX §11.11), if built, is off on this page:** players wait and read chat here, so the card stays at alpha 0.88 and the hint line stays visible.

---

## 6. Countdown (3 s, visible to everyone)

- The host presses DALIŞ BAŞLAT. The server stamps a start time, and every client shows the same number from that time, not from local timers.
- The chat log and input dim to alpha 0.25; typing closes and the draft is kept.
- Over the chat block:
  - Stamp `ПОГРУЖЕНИЕ` in PT Mono (`monoFont`, as on the existing stamps) 34, spacing 10, `red`@0.85, in an outlined box, rotated -4°, rough edge mask, at (176,612); the box is about 340 px wide, so it ends near x 520. It thumps in exactly like the boot stamp (UX §7): scale 1.5→1, rot -12°→-4°, alpha 0→0.85, 0.16 s `OutBack(1.5)`, panel `DOShakeAnchorPos` 0.12 s strength 3 (RM: no shake, no scale, no rotation tween; it appears at -4°).
  - The number `3` in VT323 120, `phosphor`, centred at (680,700), spanning about y 640–760 and x 650–710, clear of the stamp box (measure both at build; at (300,612) the box overlapped the digit).
  - Sub-line in Barlow Medium 26, `bone-dim`, top at y 770: host `DALIŞ BAŞLIYOR · ESC İPTAL`, clients `DALIŞ BAŞLIYOR`.
- The system chat line `> Dalış başlıyor` is posted.
- **Cancel:** the host only, with İPTAL / Esc / B. Ready states stay as they were.
- **Membership change during the countdown, TO CONFIRM (recommended default):** a member leaving, a member un-readying, or a new joiner arriving (they are not ready) cancels the countdown. The status line reads `> DALIŞ İPTAL: EKİP DEĞİŞTİ`. This keeps "everyone is ready" true at the moment of loading. Clients keep AYRIL and HAZIR DEĞİL during the countdown for this reason.
- **A client is in Settings when the countdown starts:** Settings closes as if VAZGEÇ was chosen, and a running keep/revert dialog reverts. The lobby shows the countdown. The host cannot open AYARLAR while counting.

---

## 7. Dive (UX §6 reused)

At 0 the number `1` takes OYNA's role in §6:
- **t 0.00:** `PlaySelect` plays, input locks and the `ПОГРУЖЕНИЕ` stamp holds.
- **t 0.05–0.30:** everything else on the card fades (header, roster, buttons, hints).
- **t 0.40–0.70:** the stamp's letters scatter one by one (alpha + y -6 px, 0.03 s stagger), as the OYNA letters do, and the `1` fades last, in the role of OYNA's red bar.

The backdrop push-in, snow, vignette and bed sweep are unchanged; the window glows start from the countdown's 1.15 and fade with the rest of §6.

**Network note for network-programmer:** the scene change comes from the host's network scene load, not from §6's local `LoadSceneAsync`. Every client plays the 1.2 s visual when it receives the change and holds black until its scene is ready.

**Joining a running game** (late join, or an invite accepted while the crew is already on the boat): there is no lobby. The menu shows the lobby card's header only, with `BAĞLANILIYOR…` (VT323 28 `phosphor`, dots cycling 0.4 s) at (160,300) and `ESC VAZGEÇ`. On success it plays the §6 dive; on failure it returns to Main with a toast.

**Joining a lobby that is not in a game** (invite accepted from the menu or at launch): the boot is skipped and the same header + `BAĞLANILIYOR…` card is shown. When connected, the roster and buttons come in with the §5 open stagger.

---

## 8. New MenuAudio cues (code-generated, Effects bus, < 300 ms, 40 ms limit)

| Cue | Trigger | Character | Vol |
|---|---|---|---|
| `Radio` | a player joins | a radio squelch: band-passed noise (1.2–3.5 kHz) burst of 0.18 s with fast attack, a 4 ms open click and a 1 kHz tone tail of 0.06 s | 0.45 |
| `Strike` | a player leaves | a pen or marker scratch: high-passed noise (above 3 kHz) whose cutoff sweeps down over 0.2 s, with a rough amplitude flutter of about 40 Hz | 0.4 |
| `Chat` | a chat line arrives (player or system) | one teletype key (the `Type` recipe at 2.4 kHz, body 1.0), separate from `Type` so the per-event limiter applies; plus a lobby limit of one per 0.12 s | 0.3 |

Reused cues: `Stamp` (ready, countdown), `Dialog` (countdown start), `Countdown` (ticks), `Relay` (cancel), `Back` (unready, leave lobby), `Denied` (blocked or rate-limited), `Select` (DAVET ET opens the overlay), `PlaySelect` / `PlayPing` (dive). When a chat flood arrives, sound plays at most once per 0.12 s and lines still appear.

---

## 9. Rule bends (explicit)

1. **One stamp per screen:** kept. The ready mark is a flat bone square + text, not a stamp, and the single stamp `ПОГРУЖЕНИЕ` is used only during the countdown.
2. **Red only for selection and stamps:** bent once. A bad ping uses `red-hot`, following UX §5.3's precedent (urgent seconds in `red-hot`). It always comes with 1 bar and the number.
3. **Disabled buttons are skipped by nav (§4.3):** bent. They stay focusable so the reason is readable (the §4.2 precedent). The reason text is `phosphor`, never `disabled`.
4. **Phosphor only for machine text:** chat is shown as teletype output, so it counts as machine text. The VT323 scanline overlay goes on chat text too.

## 10. Accessibility

- **Never colour alone:** ping uses bars + number; ready uses a filled vs hollow square + word; host uses a framed word; errors carry a `!` prefix; the countdown uses number + tick + stamp.
- **Text size:** nothing under 22 px. The chat is VT323 28, which needs the 720p legibility check (UX §10).
- **Keyboard-only:** full. **Gamepad-only:** everything except writing chat, and that exception is shown in the UI.
- **Reduced motion:** every row in §5 has an RM version. The countdown is still shown and heard.
- **Photosensitivity:** no flashes beyond the 0.4 s join backing (alpha 0.08). The countdown glow rise (+15% over 0.3 s, held) is a slow ramp, not a flash.

## 11. Edge cases

- **Host leaves or quits:** every client returns to Main (UX §5.2) with the toast `ODA SAHİBİ AYRILDI` (existing Main toast, VT323 30). A lost connection shows the toast `BAĞLANTI KOPTU`.
- **Full lobby:** the joiner stays on Main with the toast `EKİP DOLU (4/4)`. The host's DAVET ET is disabled with that reason.
- **Steam off / KCP dev:**
  - The header reads `STEAM KAPALI · YEREL`.
  - DAVET ET is disabled with its reason.
  - Names are whatever the transport provides.
  - The lobby otherwise works the same.
- **Room creation fails:** the status line shows an error (`! ODA KURULAMADI`), and AYRIL stays available.
- **Long or odd names:** ellipsis at 380 px in the roster and 16 characters in chat. Rich text is off. Missing glyphs use the fallback chain (§3).
- **Chat flood:** the server limit, a client sound cap, and a 6-line view in which only the newest lines stay.
- **The Steam overlay is disabled by the user:** the status line shows `! STEAM ARAYÜZÜ AÇILAMADI`.

## 12. Build order (about a day)

1. Lobby card, roster rows (all states, ellipsis, ping tiers), buttons, focus model and Esc ladder: 2.5 h.
2. Bind to lobby data (join/leave/ready/host/ping), the status-line rules and the AYARLAR round trip: 2 h, with network-programmer.
3. Chat log + input (TMP_InputField, swallow rules, limits, fallback fonts, Turkish glyph test): 1.5 h.
4. Countdown (server-timed), cancel, and the dive hand-off to the network scene load; plus the late-join "BAĞLANILIYOR…" card: 1.5 h.
5. Three new cues, the motion polish and an RM pass; 720p keyboard-only and pad-only runs: 1 h.

---

## 13. Operation picker (the "operasyon dosyası" folder), added 2026-12-08

> **Supersedes, record first:**
> - Line 3's "no operation select" no longer applies. The lobby now picks the operation; nothing else in that line changes.
> - §4 focus stops become **chat input → button row → folder**.
> - §2 status-line priority gains three ranks (§13.6).
> - §9 rule 1 is bent (§13.9).
> - §5 Unready: a mass ready-clear plays **one** `Back` sound, not one per row.

The data and rules already exist and the UI is the only missing part:
- `OperationCatalog` holds the order, names, Cyrillic names and briefings, plus `IsUnlocked`, `IsCompleted` and `DefaultPick`.
- The lobby state carries `operation` and `hostCompleted`.
- `UPNetworkManager.ServerSelectOperation` validates the unlock, clears every member's ready and stops a running countdown.

The UI only *requests* a pick; the server stays the authority.

### 13.1 Placement: bottom-right, over the hull's shadow

The card (80–1040) is full from y 120 to 1000, so the folder cannot go inside it without cutting chat to 3 lines. The key art, `T_MenuKeyArt` at 2560×1440 scaled by 0.75, has these features:

| Feature | Screen position before the lobby push-in | Rule for the folder |
|---|---|---|
| Sail windows | x 1335–1462, y 345 | the countdown glow and the dive target them, so keep them clear |
| Red star | about (1265, 460) | keep clear |
| Lamp | (1100, 562) | keep clear |
| Hull side windows | x 1190–1340, y 742–772 (about y 780 after the +3% push) | keep clear |
| Top-right cliff | — | keep clear |
| Area below y 800, right of x 1080 | the hull's underside, near-black with no detail | the folder goes here |

**Folder rect: (1100,800) → (1840,992)**, 740×192. It ends 20 px above the hint line at y 1012. It is a second document lying beside the crew file: `paper`@0.92 (the Credits dossier fill) with a 1 px `rule` border and square corners.

```
y 800  OPERASYON (Barlow Bold 24, bone, spacing 6, x 1100) ...... ДЕЛО № 0417-С / ОПЕРАЦИИ (PT Mono 22, bone-dim, right at x 1840)
y 836  tabs, 3 × 240 wide, 10 gap, 44 high: x 1100 / 1350 / 1600
y 880  body (1100,880) → (1840,992), its 1 px top border is broken under the front tab (folder look)
y 894    Cyrillic codename, PT Mono 22, bone-dim, spacing 6, x 1124
y 926    briefing, Barlow Medium 26, bone, box 692×64 (2 lines max, wrap on, no ellipsis)
```

**Tab content** (row-relative):
- index `01`–`03` in PT Mono 22, `bone-dim`, at x +12;
- the Turkish name in Barlow SemiBold 28, spacing 3, at x +48;
- a state icon right-aligned at x +220.

Draw the icons as Images, not glyphs:
- **tick:** two bars, 3 px thick, forming a 16 px check, `bone`;
- **padlock:** a 14×11 filled body plus a 10×9 hollow shackle with a 2 px stroke, `bone-dim`.

### 13.2 States

| Element | State | Look |
|---|---|---|
| Tab | **picked** (the host's pick, seen by everyone) | The front tab: fill `paper`, no bottom border, raised 6 px (y 830). Name `bone`, plus a 3 px `red` underline under the name, as on Settings tabs. Two channels: raised front plus the underline. |
| Tab | open, not picked | fill none, 1 px `rule` frame, name `bone-dim` |
| Tab | **finished** | the tick icon, in any of the states above |
| Tab | **locked** | padlock; the name is replaced by a redaction bar, 110×20, `#000`@0.9 with a 1 px `rule` outline; index `disabled` |
| Tab | **looked at** (focus cursor, §13.4) | 1 px `bone` frame. If it is not also the picked tab, nothing else changes. |
| Body | open op | codename + briefing |
| Body | finished op | as open, plus the stamp `ВЫПОЛНЕНО` / `TAMAMLANDI` (2 lines, PT Mono 26 / 22, spacing 8, `red`@0.85, outlined box about 200×64, rough edge mask, rot -6°, centred at (1730,900)). If it touches line 1 of the briefing at build, move the centre to y 892. |
| Body | locked op (only while looked at) | codename `ОПЕРАЦИЯ «` + a black bar + `»`. Briefing replaced by two redaction bars (520×18 and 360×18, `#000`@0.9) at y 930 / 954. Stamp `ЗАСЕКРЕЧЕНО` (same stamp style, 1 line, `bone-dim`@0.7 not red, because it is a lock and not an achievement) at (1730,900). Reason line, VT323 26 `phosphor`@0.85, at y 962: the lock text (§13.7). |
| Body | look ≠ pick | VT323 22 `phosphor`@0.6, right-aligned at (1824,884): `ÖNİZLEME · SEÇİLİ: KAÇIŞ` |
| Folder | **focused** | frame `bone`, plus a 3 px `red` bar 40 high at x 1088, y 838 (Settings row focus) |
| Folder | countdown | tabs other than the picked one go to alpha 0.4; the folder is inert (§13.5) |
| Folder | no state yet (client before the first lobby state) | not shown; it fades in 0.2 s on the first state |

### 13.3 Pick versus look

- **Pick** is the server's `operation`. Everyone sees the same pick, and it is always drawn as the front tab.
- **Look** is a local cursor that exists only while the folder has focus. It lets a client, or the host, read every briefing and every lock reason without changing anything.
- When focus leaves the folder, look snaps back to pick, and the body crossfades back after 0.2 s.
- **Commit** happens only with Enter / Space / A on the looked tab, a click on a tab, or the host's Q/E / LB/RB step (which commits directly).

### 13.4 Input and navigation

| Action | Keyboard | Gamepad | Mouse |
|---|---|---|---|
| Enter the folder | → on the primary button (end of the button row) | D-pad → | hover any tab |
| Move look | ←→ on the folder (no wrap; at the last tab, the edge thunk of UX §4.2: `Denied` @0.25, tab border blinks `red` 0.1 s) | D-pad ←→ | hover a tab |
| Commit the looked tab | Enter / Space | A | click a tab |
| Step the pick (host) | **Q / E**, anywhere on the page | **LB / RB** | — |
| Leave the folder | **←** on the first tab, or **↓** → primary button; **↑** → chat input | same | — |

- **Esc ladder**, inserted before §4's step 3: if the folder is focused and look ≠ pick, look snaps to pick (`Back` @0.3). Otherwise §4 applies unchanged.
- **Q/E steps** skip nothing, because the order is linear. E onto a locked op is a denied attempt; Q or E onto a finished op opens the dialog (§13.7).
- **Clients:** they focus and look freely. Commit, Q/E and LB/RB are denied with `> OPERASYONU KOMUTAN SEÇER`.
- **Q/E and LB/RB are ignored** while typing (the field swallows them, §4), with a dialog open, or on the Settings page (Settings owns Q/E there).
- **Hint line:**
  - host idle: `↑↓←→ SEÇ   ENTER ONAYLA   Q/E OPERASYON   T SOHBET   ESC GERİ`;
  - folder focused: host `←→ BAK   ENTER SEÇ   ↓ GERİ`, client `←→ BAK   ↓ GERİ`;
  - gamepad glyphs per UX §3.
- **Rapid Q/E:** the front tab moves locally at once. The request goes to the server after **0.3 s with no further step**, and only if the value differs from the server's pick. So three quick presses give one ready-clear and one chat line.

### 13.5 Commit moment and lifecycle

A **real change** happens only when the server accepts a different index. Then:
- every ready clears (one `Back` @0.4);
- the system chat line `> Operasyon: AV · herkes yeniden HAZIR olmalı` posts. This replaces the current `Operasyon: AV`; it is about 46 characters, so it fits one line.
- clients get the status line `> OPERASYON DEĞİŞTİ: YENİDEN HAZIR OL` for 4 s.

**Nothing fires** on:
- the default pick at open;
- re-committing the current pick (`Select` only);
- VAZGEÇ;
- a denied locked attempt.

**Default:** `DefaultPick(hostCompleted)` is the first op not finished, or the last op when all are finished. The open-stagger sets it silently.

| Moment | Folder behaviour |
|---|---|
| Lobby open (§5) | slides in x +40→0, alpha 0→1, 0.28 s `OutCubic`, starting at t 0.24 (after the card rows). RM: fade 0.15 s. Silent; the page's `Page` cue covers it. |
| Back to Main | x 0→+40, alpha→0, 0.14 s `InCubic`, with the card content |
| AYARLAR open | folder alpha → 0.35 (0.15 s), inert; restored on return |
| Dialog open / typing | visible, inert (typing: only the Q/E shortcut is lost) |
| Countdown | inert, unpicked tabs at 0.4. Host commit or Q/E → `Denied` + `> GERİ SAYIMDA OPERASYON DEĞİŞMEZ`. (The server would cancel the countdown on a change; the UI blocks it so İPTAL stays the only way to stop.) |
| Dive §7 | fades with the card at t 0.05–0.30 |
| `BAĞLANILIYOR…` card (§7) | not shown |

### 13.6 Status-line ranks (inserted into §2)

1. An error from the last 4 s (unchanged).
2. **New:** a picker denial from the last 3 s: the lock reason, `> OPERASYONU KOMUTAN SEÇER`, or `> GERİ SAYIMDA OPERASYON DEĞİŞMEZ`.
3. A focused disabled control (unchanged), **plus** a client with the folder focused: `> OPERASYONU KOMUTAN SEÇER`.
4. **New:** a client's `> OPERASYON DEĞİŞTİ: YENİDEN HAZIR OL` (4 s).
5. Then progress, the host's blocker and empty, as before.

### 13.7 Exact texts

| Op | Tab | Codename | Briefing (from `OperationCatalog`) | Lock reason |
|---|---|---|---|---|
| 1 | `KAÇIŞ` | `ОПЕРАЦИЯ «ПОБЕГ»` | `Çalınan Amerikan sonarıyla Sovyet sularına kaçın.` | never locked |
| 2 | `AV` | `ОПЕРАЦИЯ «ОХОТА»` | `Amerikan gemilerinin arasından geçin, uçak gemisini torpidolayıp açık denize kaçın.` | `> KİLİTLİ — önce KAÇIŞ'ı bitirin` |
| 3 | `BUZ ALTI` | `ОПЕРАЦИЯ «ПОДО ЛЬДОМ»` | `Arktik buzunun altındaki Sovyet üssüne gizli yükü götürün.` | `> KİLİTLİ — önce AV'ı bitirin` |

**Replay dialog** (`MenuDialog`, host only). Its arguments are (`VAZGEÇ`, keep the old pick) and (`TEKRAR OYNA`, commit); the first is the safe default, left and focused. Esc / B = VAZGEÇ.
- Title: `BU OPERASYONU ZATEN TAMAMLADINIZ`. It is about 570 px at Barlow 34 in a 600 box; measure it, and if it overflows, set TMP auto-size with a minimum of 30.
- Sub, 2 lines: `Bu bir tekrar oynanış.` / `Kayıtlı ilerlemeniz olduğu gibi kalır.` For this dialog only, the Sub box is 600×68 at y 92, line spacing -10.
- Buttons are 230 wide at x 80 and 330 (TEKRAR OYNA does not fit the default 190).
- VAZGEÇ: the front tab slides back to the old pick and `Back` @0.4 plays. TEKRAR OYNA: commit (§13.5).

**TO CONFIRM (recommended default):** when every op is finished, the default pick is a finished op. Recommended: no dialog, because the host did not pick it. The body's `ВЫПОЛНЕНО` stamp says it all.

### 13.8 Motion and sound (`MenuAudio.Cue` has no `Paper`; only existing cues are used)

| Event | Motion | RM version | Sound |
|---|---|---|---|
| Look moves | Looked frame moves (`DOAnchorPosX` 0.14 s `OutCubic`). Body: old content alpha →0 (0.08 s). The new codename types at 0.02 s/char (cap 0.3 s). The briefing does alpha 0→1, x +12→0, 0.18 s `OutCubic` (Settings tab-switch precedent). | instant swap | `Tab` @0.5 |
| Commit accepted | The front tab drops on the old tab (y 830→836, fill out 0.12 s) and rises on the new one (y 836→830, 0.16 s `OutBack(1.5)`). The red underline slides across (`DOAnchorPosX` + `DOSizeDelta` 0.22 s `OutCubic`). | snap | `Select` @0.7 |
| `ВЫПОЛНЕНО` shown | Stamp thump: scale 1.4→1, rot -14°→-6°, alpha 0→0.85, 0.16 s `OutBack(1.5)`. No panel shake; shake stays the countdown's. | appears at -6° | `Stamp` @0.4 |
| `ЗАСЕКРЕЧЕНО` shown (look on a locked op) | Redaction bars draw left→right (`DOScaleX` 0→1, 0.14 s `OutCubic`, 0.04 s apart), then the stamp thumps as above at alpha 0.7 | bars and stamp appear | `Strike` @0.3 |
| Locked attempt | Locked tab `DOShakeAnchorPos` 0.25 s, strength (6,0), vibrato 20; padlock `DOPunchScale` 0.25 for 0.2 s; reason types in the status line at 0.015 s/char | no shake; padlock tints `red-hot` for 0.15 s | `Denied` @0.4 |
| Client commit / Q/E | Folder frame blinks `red` once (0.1 s) | same | `Denied` @0.4 |
| Remote pick change (clients) | Same as Commit accepted, then their HAZIR→BEKLİYOR swap (§5 Unready) | snap | `Tab` @0.5, plus one `Back` @0.4 if they were ready |
| Unlock seen (optional polish) | The first time an op shows as open after being locked on this machine: its redaction bar pulls off right (`DOScaleX` 1→0, pivot right, 0.3 s `InCubic`, after the open stagger) and the name types in. Store the last-seen unlocked count locally. | bar gone, name shown | `Page` @0.5 |

### 13.9 Rule bends and accessibility

- **One stamp per screen (§9.1):** bent to **one stamp per document**. The folder shows at most one (`ВЫПОЛНЕНО` or `ЗАСЕКРЕЧЕНО`, only for the op on show), and the crew card keeps `ПОГРУЖЕНИЕ`. The two can coexist only during the countdown.
- **Never colour alone:**
  - picked = raised front + underline;
  - finished = tick + stamp;
  - locked = padlock + redaction + reason text;
  - focus = frame + red side bar.
- **Fonts:** Turkish (KAÇIŞ, KİLİTLİ, ÖNİZLEME) only in Barlow or VT323. PT Mono carries only Cyrillic and ASCII (`TAMAMLANDI`, `ДЕЛО`).
- **Sizes:** nothing under 22 px. The 22 px VT323 preview tag needs the 720p check.
- **Keyboard-only and gamepad-only:** full, including clients' look.
- **Reduced motion:** every row in §13.8 has an RM column.

### 13.10 Build order (about 3 h)

1. Folder, tabs, body and icons in all states (§13.1–13.2): 1 h.
2. Look/pick model, nav links (→ from primary, ←/↓/↑ out), Q/E with the 0.3 s settle, status ranks, lifecycle table: 1 h.
3. Replay dialog sizes, the system-line text change in `ServerSelectOperation`, motion and sound, an RM pass, and a 720p check with keyboard-only, pad-only and client-only runs: 1 h.

---

## 14. Operation dossier (large), added 2026-12-08

> **Supersedes, record first:** the user found the §13 folder far too small and wants a real file: photo, more text.
> - **Replaced:** §13.1 (placement, rect, header, tab geometry, icons' positions) and §13.2 (every look). §13.8 rows *Look moves*, *Commit accepted* (positions only), *ВЫПОЛНЕНО shown* and *ЗАСЕКРЕЧЕНО shown* (positions), and §13.5's *Lobby open* / *Back to Main* motion rows.
> - **Kept unchanged:** §13.3 pick vs look, §13.4 input (focus stops, Q/E · LB/RB with the 0.3 s settle, client denials, Esc ladder, hints), §13.5 commit rules and lifecycle (except the two motion rows), §13.6 status ranks, §13.7 texts and replay dialog, §13.8 *Locked attempt*, *Client commit*, *Remote pick change*, *Unlock seen*, §13.9 bends (one stamp **per document**).
> - The build task owes the `MAIN_GDD.md` / `WORKLOG.md` lines; this section changes no rule, only the look.

### 14.1 Placement and anchoring
- **Rect 780×900**, anchor and pivot **right-bottom (1,0)**, `anchoredPosition (-80, 96)`. On 1920×1080: **(1060,84) → (1840,984)**; the tabs stick out above to y 30. Crew card ends at x 1040 (20 px gap); the hint line (y 1004–1038) stays 20 px clear.
- Wider screens (21:9 = 2520 wide) keep it 80 px from the right edge; the extra width opens up key art between card and dossier.
- **Flag, not decided:** below 16:9 (16:10 = 1728 wide) it would overlap the card by 172 px. Scale-to-fit (pivot right-bottom) would put 26 px text at about 20 px, under the 22 px floor. 16:9 and wider is the supported range until the user decides.
- **Flag, not decided:** it covers the sail windows, so the §5/§6 countdown glow (`glowBoost`) is hidden. Recommended default: accept it (the `ПОГРУЖЕНИЕ` stamp carries the countdown); the dive fades the dossier first as before.

### 14.2 Surfaces and colours (new colours are dossier-only; **art-director to confirm**)
**Light aged paper, not dark:** a 780×900 dark block would read as a second UI panel beside the crew card; only light paper reads as a physical file, and the tone is held at about 55 % luminance (not white) and sits under the backdrop's global grain + vignette (`MoveOverlaysOnTop` keeps them above the UI), so it does not glare over the night art.

| Token | Hex | Use | Contrast on `DossierPaper` |
|---|---|---|---|
| `DossierPaper` | `#CBBF9F` | the sheet | — |
| `Manila` | `#8F7D57` | folder body + front tab | ink on it 4.4:1 (28 px SemiBold = large text) |
| `ManilaBack` | `#5E5240` | back tabs | `bone` text 5.5:1 |
| `DossierInk` | `#1C1812` | body text, rules, frames | 9.7:1 |
| `DossierInkDim` | `#4A4234` | labels, typed header, caption | 5.4:1 |
| `PenBlue` | `#22304A` | handwritten note only | 7:1 |
| `Red` (existing) | `#B8281E` | stamp, picked underline, focus bar | 3.4:1, stamps are ≥ 30 px |

`Bone`, `BoneDim`, `Phosphor`, `Brass` all fail on the paper: they are used only on dark surfaces (back tabs, the photo cover, the preview tape). Redaction bars: `#000`@0.9.

### 14.3 Element rects (px relative to the dossier's top-left; negative y = above the top edge)
Hierarchy: `Dossier` (no rotation) › `Folder` (Manila, full 780×900, 1 px `DossierInk`@0.5 border) + `Tabs` › `Sheet` (20,20)→(760,880), **740×860**, rotation **-0.6°** about its centre, all content below is a child of `Sheet` (coordinates still given in dossier space before rotation). Sheet shadow: a `#000`@0.35 rect offset (+6,+8) under it.

| Element | Rect (x, y, w, h) | Font / size / colour | Lines and overflow |
|---|---|---|---|
| Tabs ×3 | x 24 / 270 / 516, y -48, 236×48 (front: y -56, h 58, overlaps the folder 2 px to hide the seam) | content as §13.1: index PT Mono 22 at +12, name Barlow SemiBold 28 sp 3 at +48, icon right at +212 | 1 line |
| Focus bar | (-14, -46, 3, 40) | `Red` | — |
| `dosyaNo` | (52, 40, 380, 28) | PT Mono 22, `DossierInkDim`, sp 2 | 1 line |
| `tarih` | (52, 68, 380, 28) | PT Mono 22, `DossierInkDim` | 1 line |
| `gizlilik` box | (508, 40, 220, 52), 2 px `DossierInk` frame, **not rotated** | PT Mono 22, `DossierInk`, centred, sp 4 | ≤ 2 lines |
| Hairline | (52, 104, 676, 1) | `DossierInk`@0.35 | — |
| Name | (52, 118, 340, 68) | Black Ops One 60, `DossierInk` (static atlas has Ç Ş İ Ğ, checked) | 1 line, auto-size min 44 |
| Codename | (52, 190, 340, 30) | PT Mono 22, `DossierInkDim`, sp 2 | 1 line, auto-size min 22 |
| `HEDEF` label | (52, 244, 340, 26) | Barlow Bold 22, `DossierInkDim`, sp 4 | — |
| `hedef` | (52, 272, 340, 102) | Barlow SemiBold 26, `DossierInk`, line 34 | ≤ 3 lines |
| Photo print | (412, 116, 320, 262), rot **+2.5°** | border `Bone` (#E6DCC3), shadow `#000`@0.4 (+4,+5) | — |
| Photo image | print-local (14, 14, 292, 214) | RawImage, §14.4 | — |
| Paperclip | print-local (40, -22, 20, 64), rot -6° | two nested hollow Image frames (20×64 and 12×44, 3 px), `BoneDim`; the lower half sits under the print's border | — |
| `fotoAltyazi` | (412, 386, 320, 56) | Barlow Medium 22, `DossierInkDim`, centred, line 28 | ≤ 2 lines |
| Hairline | (52, 452, 676, 1) | `DossierInk`@0.35 | — |
| `GÖREV` label | (52, 466, 300, 26) | Barlow Bold 22, `DossierInkDim`, sp 4 | — |
| `gorev` | (52, 494, 676, 170) | Barlow Medium 26, `DossierInk`, line 34 | ≤ 5 lines (230 chars ≈ 4) |
| `BİLİNEN TEHDİTLER` label | (52, 678, 400, 26) | Barlow Bold 22, `DossierInkDim`, sp 4 | — |
| Threat rows ×3 | y 706 / 740 / 774; bullet 10×10 `DossierInk` square at (52, y+12); text (76, y, 652, 34) | Barlow Medium 26, `DossierInk` | 1 line each |
| Stamp slot | centre (172, 842), box 240×64, rot -6°, 2 px frame, rough edge mask | `ВЫПОЛНЕНО` PT Mono 30 sp 8 + `TAMAMLANDI` PT Mono 22 sp 8, `Red`@0.85 | if it covers threat 3's letters at build, move the centre to y 848 |
| Handwritten `not` | (310, 812, 418, 60), rot -2° | Caveat Brush 30, `PenBlue`, line 30 | ≤ 2 lines |
| Preview tape (look ≠ pick) | (420, 26, 320, 36), rot +3°, `Ink`@0.92 | VT323 24, `Phosphor`@0.85: `ÖNİZLEME · SEÇİLİ: KAÇIŞ` | 1 line; it covers part of the header, by intent |

**Overflow rule:** wrap on, no ellipsis; every width above is an estimate, so measure at build. A field over its line cap is a writer fix, not a layout change.

**Fonts and the writer:** PT Mono has no Turkish letters, so `dosyaNo`, `tarih` and `gizlilik` must be **ASCII or Cyrillic only** (e.g. `ДЕЛО № 0417-С/1`, `14.X.1985`, `СОВ. СЕКРЕТНО`). Give `PT Mono SDF` a fallback to Barlow Semi Condensed Medium as a safety net. **Caveat Brush:** a dynamic atlas whose table holds only ş so far; the Google TTF is latin-ext, but this is **not verified**: build check `İıŞşĞğÇçÖöÜü` at 720p; fallback on its SDF → Barlow Semi Condensed Medium.

### 14.4 The photo
- RawImage, `texture = T_MenuKeyArt`, `uvRect` per op (Unity **bottom-left origin**; §13.1's coordinates are top-left). Image aspect 292:214 = 1.364, so uv w/h = 0.767.

| Op | Reads as | `uvRect (x, y, w, h)` | Art pixels (2560×1440, top-left) |
|---|---|---|---|
| 1 KAÇIŞ | periscopes and the lit sail windows | (0.617, 0.627, 0.180, 0.234) | x 1580–2040, y 200–537 |
| 2 AV | sail side with the red star, lamp, hull windows | (0.547, 0.292, 0.234, 0.306) | x 1400–2000, y 580–1020 |
| 3 BUZ ALTI | pale cliff face above the boat as "ice" | (0.781, 0.715, 0.219, 0.285) | x 2000–2560, y 0–410 |

- Each op has an optional `Texture2D photo` slot; when set it wins, with `uvRect` centre-cropped to 1.364.
- **Sepia, stated plainly:** a RawImage colour multiply tints but **cannot desaturate**; the red star would stay red. Options for the user (caller decides):
  1. **(Recommended) Runtime grey copy, no shader:** once at menu load, `Graphics.Blit` the key art into a 1024×576 `RenderTexture`, `ReadPixels` into a `Texture2D`, convert on the CPU to luminance × sepia `#C8B28A` (+ a gain of 1.6 on crop 3, which is dark), `Apply`. About 10 ms, once; no import-flag or asset change.
  2. Editor bake of the same into a new `T_MenuKeyArt_Recon` asset (an asset change to report).
  3. Tint only: `color = #B8A888` (warm, still colour). Fallback if 1 fails.
- **Grain:** none added; the backdrop's film grain already lies over the UI.

### 14.5 States (replaces §13.2; the rules behind them are unchanged)

| Element | State | Look on the new surfaces |
|---|---|---|
| Tab | picked (front) | `Manila`, raised (y -56), seamless with the folder; name `DossierInk` + 3 px `Red` underline under the name |
| Tab | open, not picked | `ManilaBack`, y -48, name `Bone`; it sits behind the folder edge (sibling under `Folder`) |
| Tab | finished | tick icon (§13.1 shape) in the tab's text colour, any state |
| Tab | locked | padlock in the tab's text colour; name → redaction bar 110×20 `#000`@0.9; index `Disabled` |
| Tab | looked at | a 2 px frame in the tab's text colour |
| Sheet | open op | all fields of §14.3, no stamp |
| Sheet | finished op | as open + the `ВЫПОЛНЕНО / TAMAMLANDI` stamp in the stamp slot (the document's one stamp) |
| Sheet | locked op | header and `gizlilik` shown. Photo image covered by a `#000`@0.95 sheet with `ЗАСЕКРЕЧЕНО` (stamp style, PT Mono 30 sp 8, `BoneDim`@0.8, 2 px frame, rot -6°, centred on the print), which is this document's one stamp; the bottom stamp slot is empty. Name → bar 300×52; codename → `ОПЕРАЦИЯ «` + bar 120×20 + `»`; `hedef` → bars 320/220; `gorev` → bars 660/640/600/380; threats → bars 420/360/300 (all 22 high, on each line's centre); caption → bar 200; note hidden. Lock reason (§13.7, without `>`) at (52, 826, 676, 34), Barlow SemiBold 26, `DossierInk`. |
| Sheet | look ≠ pick | preview tape (§14.3) |
| Dossier | focused | Folder border 2 px `DossierInk` → 2 px `Bone`, plus the `Red` focus bar |
| Dossier | countdown | unpicked tabs alpha 0.4, inert (§13.5) |
| Dossier | no state yet | not shown; fades in 0.2 s on the first state |
| Dossier | AYARLAR open | alpha 0.35, inert (§13.5) |

### 14.6 Motion and sound (DOTween; RM = `GameSettings.ReducedMotion`; existing cues only)

| Event | Motion | RM | Sound |
|---|---|---|---|
| Lobby open (replaces §13.5 row) | t 0.24: Folder x +80→0, alpha 0→1, 0.32 s `OutCubic`. t 0.32: Sheet x +30→0, rot -4°→-0.6°, 0.36 s `OutCubic`. t 0.50: header types (§ below). t 0.56: photo **slap**: scale 1.25→1, rot +9°→+2.5°, alpha 0→1, 0.18 s `OutBack(1.4)`, then `DOPunchRotation(0.8°, 0.25 s, vibrato 4)`; paperclip y -10→0, 0.1 s `OutQuad` on landing. t 0.60: text blocks alpha 0→1, 0.2 s, 0.04 s stagger (name, codename, hedef, gorev, threats). t 0.85: note writes (RectMask2D width 0→full, 0.4 s Linear). t 1.0: stamp thump (§13.8 values). Input is live from t 0. | Folder fades 0.15 s, everything in place, no typing; stamp appears at -6° | `Page` (page cue covers it); slap `Stamp`@0.2; note `Strike`@0.2; stamp `Stamp`@0.4 |
| Back to Main (replaces §13.5 row) | Dossier x 0→+60, alpha→0, 0.16 s `InCubic` | fade 0.15 s | — (`Back` of the page) |
| Header typewriter | `dosyaNo` then `tarih` at 0.02 s/char, each capped at 0.3 s; `gizlilik` box alpha 0→1, 0.12 s after | whole text | `Type`@0.25, at most one per 0.06 s |
| Sheet swap (look moves, commit, remote change; replaces §13.8 *Look moves*) | Old sheet x 0→-30, rot →-3°, alpha →0, 0.14 s `InCubic`. From t 0.08 the new sheet x +40→0, rot +2°→-0.6°, alpha 0→1, 0.22 s `OutCubic`. t 0.14 photo slap (scale 1.15→1, rot +6°→+2.5°, 0.14 s `OutBack(1.4)`, no punch). Header types (cap 0.2 s each). t 0.30 note writes 0.25 s; t 0.36 stamp thump or the locked sequence of §13.8 (bars then `ЗАСЕКРЕЧЕНО` on the photo cover). Tabs: §13.8 *Commit accepted* motion at the new tab positions (raise 8 px). | crossfade 0.12 s, no slide or rotation, no typing | `Page`@0.45 (replaces `Tab`@0.5), at most one per 0.1 s; `Stamp`@0.4 / `Strike`@0.3 as §13.8 |
| Interruption | Any new swap (rapid ←→, Q/E steps inside the 0.3 s settle, a remote pick change, look snapping back to pick) **kills** the running sequence with `Complete()` and starts the new one from its first frame. If swaps come < 0.25 s apart, typing and the note write are skipped (text shown whole) until 0.25 s of quiet. The Q/E settle timing itself is unchanged. | n/a | the cue cap above |
| Dive §7 / countdown | as §13.5 (fades with the card at t 0.05–0.30; inert in countdown) | same | — |

### 14.7 Accessibility (adds to §13.9)
- Never colour alone: picked = raised + seamless + underline; finished = tick + stamp; locked = padlock + redaction + photo cover + reason line; preview = the tape's words; focus = border + red bar.
- Nothing under 22 px. The 22 px PT Mono header, the Barlow 22 caption and Caveat 30 need the 720p check on the rotated sheet (-0.6° keeps TMP crisp; if not, drop the sheet to 0° and keep the photo's rotation).
- Contrast: all text pairs ≥ 4.5:1 except the 28 px front-tab name (4.4:1, large text) and the stamps (3.4:1, ≥ 30 px).
- Reduced motion: every row of §14.6 has an RM version; no flashes.

### 14.8 Build order (about 4 h, replaces §13.10 step 1)
1. Folder, tabs, sheet, all §14.3 rects and the §14.5 states with stand-in text: 1.5 h.
2. Photo crops, grey-copy bake (option 1), paperclip, locked cover: 1 h.
3. §14.6 motion, interruption rule, sounds, RM pass: 1 h.
4. Load the writer's fields from `OPERATION_DOSSIERS.md`; line-cap and glyph checks (Caveat, PT Mono); 720p keyboard-only, pad-only and client-only runs: 0.5 h.
