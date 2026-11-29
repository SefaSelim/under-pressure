# Project Silent: Main Menu UX, Motion and Sound Spec

Scope: Main, Settings and Credits screens over the animated key-art backdrop. uGUI + TMP, reference 1920x1080 (CanvasScaler Scale With Screen Size, match 0.5), DOTween. No new mechanics. Should take one programmer about a day.

> **GDD conflict, settle first:** `MAIN_GDD.md` currently says "Oyunda menü arayüzü yoktur" (Ayarlar section) and "Oyun iki kişiliktir ve menüsüzdür" (Oyuncular ve bağlantı). Adding this menu is a user decision. It must be recorded in `MAIN_GDD.md` in the same task, with a new "Ana menü" section, both lines updated, and a Değişiklik geçmişi entry.

---

## 1. Visual language

**Tone:** a Soviet naval document seen in a dark control room. It is restrained, with few elements and lots of dark water. Red is used only for the selected item and for stamps. Phosphor green is used only for "machine" text (version, hints, countdowns) and echoes the intro's CRT screens.

### Palette
| Token | Hex | Use |
|---|---|---|
| `ink` | `#06161A` | panel backing (alpha 0.55 Main, 0.88 Settings/Credits) |
| `bone` | `#E6DCC3` | primary text (contrast on `ink` about 13:1) |
| `bone-dim` | `#8E9C95` | idle items, labels, secondary text |
| `disabled` | `#4A5753` | disabled text and controls |
| `red` | `#B8281E` | selection bar, star, stamps, slider fill |
| `red-hot` | `#E0412F` | press flash, star glow |
| `phosphor` | `#7DE39A` | VT323 accents, hints, countdown (alpha 0.85) |
| `brass` | `#E3A24A` | warm highlight (matches lit sail windows), focus glow on sliders |
| `paper` | `#16130E` | credits dossier card (alpha 0.92) |
| `rule` | `#E6DCC3` @ 0.18 | hairline dividers, 1 px |

### Type (sizes at 1080p; nothing under 22 px)
| Role | Font | Size / tracking |
|---|---|---|
| Title `PROJECT SILENT` | Black Ops One | 112 px, char spacing 6, `bone` |
| Cyrillic subtitle `ПРОЕКТ «ТИШИНА»` | PT Mono | 26 px, spacing 18, `bone-dim` |
| Menu items | Barlow Semi Condensed SemiBold | 44 px, spacing 4, uppercase |
| Item index `01 02 03 04` | PT Mono | 20 px, `bone-dim` → `red` on select |
| Settings labels / values | Barlow Semi Condensed Medium | 30 px / 30 px |
| Tab labels | Barlow Semi Condensed Bold | 32 px, spacing 6 |
| Stamps / file headers | PT Mono Bold (Cyrillic) | 22–34 px, spacing 10 |
| Hints, version, countdown | VT323 | 28 px, `phosphor` |
| Handwritten margin note (Credits only) | Caveat Brush | 40 px, `red` @ 0.9 |

Turkish glyphs: use **Barlow** for any Turkish text containing İ Ş Ğ Ç Ö Ü ı. Black Ops One is for the Latin title only. Check that Caveat Brush has ş ğ ı before using it for Turkish; if it lacks any, use Latin-only text.

### Motifs (use sparingly)
- **Red star:** 5-point and flat, never 3D or with a gradient. It appears only as the selection marker (18 px) and inside the dossier stamp.
- **Stencil:** only the title.
- **Stamp:** one rotated rubber stamp per screen at most, with a rough edge mask and alpha 0.85: `СОВЕРШЕННО СЕКРЕТНО` (Main, small, under the title) and `ЛИЧНЫЙ СОСТАВ` (Credits).
- **CRT/phosphor:** VT323 footer and hint line, plus a 1 px scanline overlay on VT323 text only. No full-screen CRT effect, because the backdrop already has grain.
- **Hairlines and file codes** like `ДЕЛО № 0417-С` are a callback to the intro's `FILE 0417-S`.

---

## 2. Screen layouts (1920x1080, origin top-left, anchors left)

The panel lives in the empty left third of the picture, x 120–720. Settings and Credits widen to x 1040 with a darker backing. The backdrop pushes in slightly so the sub stays visible on the right.

### 2.1 Main
```
y  96  ┌ thin red rule 64x3 at (120,96)
y 150  PROJECT SILENT                       (120,150) see title fit rule below
y 278  ПРОЕКТ «ТИШИНА»                      (124,278)
y 318  [СОВЕРШЕННО СЕКРЕТНО] stamp           (124,318) 22px, rot -4°
y 520  01  OYNA                             rows: x 120 index, x 176 label
y 592  02  AYARLAR                          row height 72, hit box 560x64
y 664  03  EMEĞİ GEÇENLER
y 736  04  ÇIKIŞ
y 1012 SÜRÜM · STEAM durumu (VT323)        (120,1012)
       bottom-right (1800,1012, right-aligned): ↑↓ SEÇ   ENTER ONAYLA   ESC GERİ
```
Title fit rule: Black Ops One at 112 px is about 900 px wide, which overruns the empty water. Use **96 px on one line** (about 770 px; it may overlap the dark water to x ~890, which is fine), or stack it as `PROJECT` / `SILENT` at 112 px. **Recommended: stacked**, at y 150 and y 262, with the subtitle moved to y 390, the stamp to y 430, and items starting at y 560.

Selection marker: a red bar 4x40 at x 96 plus an 18 px star at x 132 that replaces the index while selected.

### 2.2 Settings
```
Backing panel: (80,80) → (1040,1000), ink @0.88, 1px rule border, square corners
y 120  AYARLAR (Barlow Bold 52) ........ ДЕЛО № 0417-С / НАСТРОЙКИ (PT Mono 22, right at x 1000)
y 200  [ Q ]  SES   GÖRÜNTÜ   OYNANIŞ  [ E ]      tabs x 160/320/520, active = bone + red underline 3px
y 240  hairline
y 280  rows start, row height 68, label x 160, control area x 600–1000
...    max 7 rows per tab (fits to y 756)
y 900  hairline
y 930  SIFIRLA (x 160)                     GERİ AL (x 640)   UYGULA (x 840)
y 1012 hint line (bottom-right, outside panel): ←→ DEĞİŞTİR  Q/E SEKME  ESC GERİ
```
Control types (all 1 row, keyboard/gamepad-operable):
- **Slider:** track 300x4 `bone-dim`@0.4, fill `red`, 16x28 handle in `bone`, numeric value `%70` at x 960 right-aligned (PT Mono 28). Left/Right steps 5%, holding accelerates after 0.4 s (one step every 0.06 s).
- **Stepper** (replaces dropdowns, which are awkward on gamepad): `‹  TAM EKRAN  ›`. Arrows are 28 px chevrons, and each side greys out at the end of the list. Clicking a chevron or pressing Left/Right steps it.
- **Toggle:** a two-position switch, 56x28, plus the text `AÇIK` / `KAPALI`. The text is the primary cue, colour is secondary.

### 2.3 Credits
```
Dossier card: (120,110) → (980,970), paper @0.92, 1px bone@0.18 border, slight inner shadow
y 150  ДЕЛО № 0417-С · ЛИЧНЫЙ СОСТАВ        PT Mono 24 bone-dim
y 184  DOSYA 0417-S · PERSONEL               Barlow 22 bone-dim
       stamp "СОВЕРШЕННО СЕКРЕТНО" red, rot -7°, at (700,140), 34px, outlined box
y 250  GELİŞTİRME EKİBİ                     Barlow Bold 30 red, spacing 8
y 300  Sefa Selim Tura                       Barlow SemiBold 44 bone
y 360  Turan
y 420  Mahmut Berk Yaman
y 510  hairline
y 540  ÜÇÜNCÜ TARAF                          Barlow Bold 30 red
y 585  two columns, PT Mono 22 bone-dim, 34px leading:
       col x 160: Mirror · Steamworks.NET · FizzySteamworks · DOTween (Demigiant)
       col x 560: QuickOutline · TextMeshPro (Unity)
y 760  YAZI TİPLERİ (SIL Open Font License 1.1)  Barlow Bold 26
y 800  Black Ops One · Barlow Semi Condensed · PT Mono · VT323 · Caveat Brush   PT Mono 22, wraps
y 900  margin note, Caveat Brush red, rot -3°: "Oynadığın için teşekkürler, yoldaş."
       (no studio name or date on the card)
y 1012 hint: ESC / B GERİ
```
Team order is as given; no roles are invented. Licence texts: include the notices each package's licence requires (put the full texts in a `THIRD_PARTY_NOTICES` file shipped with the build). Before release, confirm each licence name with whoever owns legal and licensing; the spec does not guess them.
The page fits without scrolling. The only interactive element is GERİ (or Esc/B anywhere).

---

## 3. Input and focus model

- **One selection, shared by every device.** Mouse hover *moves* the selection; keyboard and gamepad move the same selection. There are never two highlighted items. (`EventSystem.SetSelectedGameObject` on `PointerEnter`.)
- On opening a screen, the first item is selected: OYNA, the first row of the current tab, or GERİ.
- Navigation:

| Action | Keyboard | Gamepad | Mouse |
|---|---|---|---|
| Move | ↑↓ (Settings: ↑↓ rows) | D-pad / left stick (0.35 s initial repeat, 0.12 s repeat) | hover |
| Change value | ←→ | D-pad ←→ / stick | drag slider, click chevrons/toggle |
| Confirm | Enter / Space | A (South) | left click |
| Back | Esc / Backspace | B (East) | right click on panel = back (optional) |
| Tabs | Q / E | LB / RB | click tab |
| Apply (Settings) | — (select UYGULA) | Y (North) shortcut | click |

- **Esc on Main moves the selection to ÇIKIŞ and does not quit.** ÇIKIŞ opens a small confirm dialog (§5.4) with HAYIR focused by default.
- Hint line glyphs swap to gamepad glyphs (A/B/LB/RB as text badges) when the last input came from a gamepad.
- Cursor: visible while the mouse is used, hidden after the first gamepad input, shown again on mouse move. Parallax freezes (eases back to centre over 0.6 s) while the cursor is hidden.
- All input is locked during the OYNA transition and during the boot sequence, except "skip boot".

---

## 4. Interaction states (DOTween)

Defaults: UI tweens use `SetUpdate(true)` (unscaled time) and `SetLink(gameObject)`. Kill the previous tween on the same target before starting a new one.

### 4.1 Main menu item
| State | Visual | Tween |
|---|---|---|
| Idle | label `bone-dim`, index `bone-dim`, x = 176 | — |
| Selected / focus (hover, key, pad: identical) | label → `bone`, label x +14, index fades out and red star scales 0→1 in its place, red bar 4x40 grows from height 0 | colour 0.12 s `OutQuad`; x 0.18 s `OutCubic`; star scale 0.22 s `OutBack(2)` + rotation -30°→0; bar height 0.16 s `OutCubic` |
| Deselect | reverse | 0.12 s `InQuad` |
| Press (down) | label scale 0.96, colour `red-hot` for 1 frame then `bone` | 0.06 s `OutQuad` |
| Release / confirm | scale back with overshoot, short brightness punch on the bar | 0.14 s `OutBack(3)`; bar `DOPunchScale(0, 0.3 y)` 0.2 s |
| Disabled | `disabled` colour, no star, not selectable via nav (skipped) | — (Main has none; reserved) |

Selected item breathing: the star alpha loops 1.0↔0.75 over 1.6 s with `InOutSine` (`SetLoops(-1, Yoyo)`). Kill it on deselect. It is turned off under reduced motion.

### 4.2 Settings row
| State | Visual | Tween |
|---|---|---|
| Idle | label `bone-dim`, control normal | — |
| Focus | label `bone`, a 3 px left red bar at x 136 grows in, row backing `bone`@0.05 fades in | 0.12 s `OutQuad` |
| Value change | value text punch: `DOPunchScale(0.08)` 0.15 s; slider handle moves `DOAnchorPosX` 0.08 s `OutQuad` | slider tick sound every 5% step |
| Edge of range | chevron at the end blinks `red` once, with a dull "thunk" | 0.1 s |
| Disabled (e.g. FRAME SINIRI while VSYNC AÇIK) | label and control `disabled`, value replaced by `VSYNC AÇIK` in VT323 | still focusable (so the reason is readable), changes rejected with the dull sound |
| Changed and not yet applied (display only) | a small `brass` dot (8 px) left of the label, plus `*` after the value | fade 0.15 s |

### 4.3 Buttons (UYGULA, GERİ AL, SIFIRLA, dialog buttons)
Text button in Barlow SemiBold 32 inside a 1 px `bone`@0.3 frame, 200x56.
- **Focus:** frame → `bone`, background `red`@0.85, text `bone`. 0.12 s `OutQuad`.
- **Press:** scale 0.95, 0.06 s; release `OutBack` 0.14 s.
- **Disabled:** frame and text `disabled`, no background. UYGULA and GERİ AL are disabled when there are no pending display changes, and nav skips them.

### 4.4 Tabs
- **Active:** text `bone` plus a 3 px red underline.
- **Switching:** the underline slides to the new tab (`DOAnchorPosX` + `DOSizeDelta` at the same time, 0.22 s `OutCubic`). The old rows fade out over 0.08 s, then the new rows fade in staggered (each 0.15 s `OutQuad`, 0.025 s apart, x +12→0).

---

## 5. Screen transitions

### 5.1 Main → Settings / Credits (≈0.45 s)
1. Main items leave: x 0→-40, alpha 1→0, 0.16 s `InCubic`, 0.03 s stagger (bottom-up feels like paper being pulled; top-down is fine too). The title stays but dims to alpha 0.35 over 0.25 s.
2. The backing panel widens from 640 to 960 px wide (`DOSizeDelta` 0.25 s `OutCubic`) and its alpha goes 0.55→0.88.
3. The backdrop pushes in (camera/rect scale +3%, offset x +40 so the sub shifts right) over 0.6 s `InOutSine`, and the vignette strengthens by +0.1.
4. New content comes in: x -24→0, alpha 0→1, 0.24 s `OutCubic`, rows staggered 0.03 s. Starts at t = 0.18.
5. Sound: `ui_page_open` (paper slide + switch) at t0.

### 5.2 Back to Main
Mirror of 5.1, about 0.35 s: content out over 0.14 s, panel shrinks, title back to full alpha, items stagger in. Sound: `ui_back`. Focus returns to the item that opened the screen.

### 5.3 Display confirm dialog (keep/revert)
- Modal over the Settings screen, centred on the panel at (560,540), 640x260, `ink`@0.96 with a red top border 3 px.
- Text: `GÖRÜNTÜ AYARLARI KORUNSUN MU?` (Barlow 34) and `15 sn içinde geri alınacak` (VT323 phosphor; the number counts down).
- Buttons: `KORU` and `GERİ AL`. **GERİ AL is focused by default**, so a blind Enter on a broken display reverts it.
- Countdown: **15 s**. A teletype tick plays each second, and the last 3 s tick in `red-hot`. At 0 it auto-reverts and shows the line "Eski ayarlara dönüldü" for 2 s.
- Motion: background dims by 0.4 over 0.15 s; the dialog scales 0.94→1 with alpha 0→1 over 0.18 s `OutBack(1.2)`.
- The dialog has to survive the resolution change, so it is anchored to the centre and rebuilt after `Screen.SetResolution` takes effect, one frame later.

### 5.4 Quit confirm (ÇIKIŞ)
Same dialog style. `OYUNDAN ÇIKILSIN MI?` with `HAYIR` (default focus) and `EVET`. EVET plays `ui_select`, fades to black over 0.4 s, then `Application.Quit()`.

### 5.5 Leaving Settings with pending display changes
Dialog: `UYGULANMAMIŞ GÖRÜNTÜ AYARLARI VAR` with `UYGULA` / `VAZGEÇ` (VAZGEÇ discards the pending changes and goes back). Esc counts as VAZGEÇ.

---

## 6. OYNA → game (1.2 s, dramatic "dive")

At t0, call `SceneManager.LoadSceneAsync(game, allowSceneActivation = false)`; activate the scene at 1.2 s, or as soon as loading reaches 0.9 if that happens later. The intro starts on black, so the cut lands invisibly.

| t (s) | Visual | Audio |
|---|---|---|
| 0.00 | OYNA press: label `red-hot`, bar punch, star spins 0→180° (0.3 s `OutCubic`). Input locked. | `ui_play_select` (heavy toggle clack) |
| 0.05–0.30 | Other items, title, stamp and footer fade to 0 (0.25 s `InQuad`, 0.02 s stagger) | Ambient bed starts a low-pass sweep from 22 kHz to 800 Hz over 1.1 s |
| 0.10–1.00 | **Push-in**: backdrop scale 1.0→1.22 toward the lit sail windows (pivot set at the windows' UV), `InQuad`. Parallax frozen. | `play_ping` (single deep sonar ping at 0.15, long tail) |
| 0.20–1.00 | Marine snow speed ×4 upward, bubbles ×3 emission (a "falling/diving" read). God rays fade out. | `play_hull_groan` (low metal creak, 0.3) |
| 0.40–0.70 | OYNA text dissolves: letters scatter out one by one (alpha + y -6 px, 0.03 s stagger), and the red bar shrinks last. | — |
| 0.55–1.15 | Vignette intensity 0.35→1.0 and exposure toward -6 EV (or a black overlay alpha 0→1), `InCubic`. Window glows are the last thing visible. | Master UI duck: bed volume → 0 over 0.6 s `InQuad` |
| 1.15–1.20 | Fully black, held for 1–2 frames | Silence (the intro's hull drone begins in the next scene) |
| 1.20 | Scene activates | — |

**Reduced motion version:** item flash, then a straight 0.5 s fade to black. Same audio, minus the groan.

---

## 7. Boot sequence (≈3.0 s)

This plays every launch; the menu is never re-entered from the game, because the game exits through the hatch wheel. **Any key, click or pad button skips it**: `DOTween.Complete()` on the boot sequence, then a 0.15 s alpha settle on everything. Skipping does not trigger the item under the cursor, because input is consumed on that frame.

| t (s) | Event | Audio |
|---|---|---|
| 0.00 | Black. Backdrop at exposure -8 EV, scale 1.06. | `amb_bed` fades in over 2.0 s |
| 0.00–1.20 | Backdrop exposure rises to 0 (`OutSine`), scale 1.06→1.00 (`OutCubic`, 2.5 s). The Ken Burns loop starts from there. | — |
| 0.40 | Window glows flicker on (2 quick blinks, then steady flicker), like the sub's lights waking | `boot_relay` (2 relay clicks) |
| 0.60 | God rays fade in (1.0 s). Marine snow is already running. | `boot_ping` (distant sonar ping) |
| 0.80–1.40 | Title letters appear one at a time: alpha 0→1, y +8→0, 0.12 s each `OutQuad`, 0.035 s stagger. The red rule wipes in (scaleX 0→1, 0.3 s `OutCubic`) at 1.2. | — |
| 1.40–2.00 | Cyrillic subtitle types in character by character (0.04 s/char) with a phosphor caret `_` that blinks twice and disappears | `type_tick` per character (pitch ±5%, vol 0.35) |
| 2.00 | Stamp *thumps*: scale 1.5→1.0, rot -12°→-4°, alpha 0→0.85, 0.16 s `OutBack(1.5)`, plus a panel micro-shake (`DOShakeAnchorPos` 0.12 s, strength 3) | `stamp_thud` |
| 2.20–2.75 | Menu items stagger in: x -24→0, alpha 0→1, 0.22 s `OutCubic`, 0.08 s apart | soft `hover_tick` on each, vol 0.2 (optional) |
| 2.80–3.00 | Footer and hint line fade in. OYNA becomes selected (normal select animation). Input unlocked. | — |

---

## 8. Settings content and behaviour

### Apply model (simplest that's still safe)
- **SES and OYNANIŞ apply live and save immediately** (PlayerPrefs on value change, debounced 0.3 s). No apply step: you hear and feel the change as you adjust it.
- **GÖRÜNTÜ changes are staged.** UYGULA applies them, then the keep/revert dialog appears for window mode or resolution changes. VSync, frame cap, quality and brightness apply on UYGULA without the dialog, since they can't blank the screen. GERİ AL drops the staged changes.
- **SIFIRLA resets the current tab only** after a confirm dialog (`SES AYARLARI SIFIRLANSIN MI?`, default HAYIR). On GÖRÜNTÜ, a reset is staged like any other display change.
- **Volume must use the same saved values as the cabin volume wheels**, with the same keys, so the menu and the wheels always agree. The 5% slider step matches the wheels' 5% ratchet ticks.

### SES
| Row | Control | Default |
|---|---|---|
| ANA SES | slider 0–100 | 100 |
| EFEKT SESİ | slider | 80 (or the wheel's existing default; the wheel default wins) |
| MÜZİK SESİ | slider | wheel default |
| KONUŞMA SESİ | slider | wheel default |

Ana ses scales the three channels; there is no cabin wheel for it.

### GÖRÜNTÜ
| Row | Control | Default |
|---|---|---|
| PENCERE MODU | stepper: TAM EKRAN (borderless) / ÖZEL TAM EKRAN (exclusive) / PENCERE | TAM EKRAN |
| ÇÖZÜNÜRLÜK | stepper over `Screen.resolutions` (deduped by WxH, highest refresh) | native |
| DİKEY SENKRON | toggle | AÇIK |
| KARE SINIRI | stepper 30 / 60 / 120 / 144 / SINIRSIZ; disabled while VSync is on | 60 |
| GRAFİK KALİTESİ | stepper over the project's existing quality levels | current project default |
| PARLAKLIK | slider 0–100 (maps to post exposure -1…+1 EV; 50 = 0) | 50 |

Brightness row: show a small calibration strip next to the slider, three swatches labelled "zor görünür / görünür / net". Static, no new system.

### OYNANIŞ
| Row | Control | Default |
|---|---|---|
| FARE HASSASİYETİ | slider 0.1–3.0, step 0.1, shown `1.0×` | 1.0 |
| Y EKSENİNİ TERS ÇEVİR | toggle | KAPALI |
| GÖRÜŞ ALANI | slider 60–90°, step 1 | current in-game FOV |
| KAMERA SARSINTISI | slider 0–100% (multiplier on existing shakes) | 100 |
| ALTYAZI BOYUTU | stepper KÜÇÜK 0.85 / NORMAL 1.0 / BÜYÜK 1.25 / ÇOK BÜYÜK 1.5; live preview line under the row: "Derinde ve sessiz kalın, yoldaşlar." | NORMAL |
| TEHLİKE İŞARETLERİ | toggle | AÇIK |
| (optional) HAREKETİ AZALT | toggle (see §10) | KAPALI |

---

## 9. Sound events

UI sounds go on the **Effects** bus, and the ambient bed goes on **Music**: it is atmosphere, like the intro's drone, which the GDD puts under Müzik. Sounds can be recorded or code-generated like the intro's. Keep each under 300 ms except the bed and the PLAY sounds. Every UI sound has a 40 ms rate limit per event.

| Event | Trigger | Character | Vol | Pitch var. |
|---|---|---|---|---|
| `amb_bed` | menu open, loop | low submarine hull hum (40–80 Hz), faint water movement, distant hull creak every 9–16 s (random), far sonar ping every 14–22 s (random, very quiet) | 0.6 | — |
| `hover_tick` | selection moves (any device) | small bakelite relay click | 0.45 | ±6% |
| `ui_select` | confirm on any button | chunky toggle-switch clack | 0.7 | ±3% |
| `ui_back` | back / close screen | the same switch, reversed and lower (-3 semitones) | 0.6 | ±3% |
| `ui_page_open` | enter Settings/Credits | switch + short paper slide | 0.6 | — |
| `tab_switch` | Q/E / LB/RB | file-folder flick | 0.5 | ±5% |
| `slider_tick` | each 5% step | dry ratchet tick (match the cabin wheel's ratchet) | 0.4 | rises +0…+12% with value |
| `toggle_on` / `toggle_off` | toggle | heavy toggle up / down | 0.6 | — |
| `stepper_step` | stepper change | rotary-switch detent | 0.5 | ±4% |
| `ui_denied` | change on a disabled row, end of range | dull muted thunk | 0.4 | — |
| `dialog_open` | confirm dialog | low two-tone teletype bell | 0.55 | — |
| `countdown_tick` | each second of the keep/revert dialog | teletype key; last 3 seconds sharper | 0.4 | — |
| `boot_relay`, `boot_ping`, `type_tick`, `stamp_thud` | boot (§7) | relay pair, deep distant ping, typewriter key, rubber-stamp thud on wood | 0.5 / 0.5 / 0.35 / 0.7 | ±5% on ticks |
| `play_ping`, `play_hull_groan` | OYNA (§6) | single deep close ping with long tail; low metal stress groan | 0.8 / 0.6 | — |

Mix: when a dialog is open, duck the bed by -4 dB over 0.2 s. Volume changes in Settings are heard right away: while dragging a slider, play a short preview of that channel (slider tick on Effects, a 0.3 s phrase of the bed on Music, and on Voice a short radio burst from the existing tutorial assets).

---

## 10. Accessibility

- **Colour is never the only cue.** Selection uses position shift + star + bar + colour. Toggles show `AÇIK/KAPALI` text. Disabled rows show a text reason. Pending display changes show a dot plus `*`. Countdown urgency uses number + tick sound + colour.
- **Contrast:** `bone` on `ink`@0.88 is about 13:1, and `bone-dim` about 6:1 (both pass 4.5:1). Never put text directly on the backdrop without the panel backing; the god rays can wash out contrast.
- **Minimum text** is 22 px at 1080p. At 1280x720 that becomes about 15 px, so check legibility at 720p in testing. If it fails, raise the minimum to 24.
- **Full keyboard-only and gamepad-only** operation (§3). Every control is reachable and changeable without a mouse. Nav wraps on Main (ÇIKIŞ→OYNA) but not on Settings rows (it stops at the buttons).
- **Photosensitivity:** window-glow flicker stays at low amplitude (alpha 0.75–1.0), with no full-screen flashes and no more than 3 bright flashes per second anywhere. The press flash affects one label only.
- **Subtitle size** is in Settings and previews live.
- **Reduced motion (open question for the user, see Decisions):** a single toggle that turns off Ken Burns drift, mouse parallax, the god-ray sweep, film grain, the selection breathing and the OYNA push-in (replaced by a fade). Marine snow drops to half speed. It is menu-only and cheap: one bool checked where those tweens start. Recommended, but it is a new option, so the user decides.
- Respect the saved Ana ses from the first frame of boot, so a player who muted the game isn't blasted by the boot sounds.

---

## 11. Polish ("juice"), ranked by impact per hour

1. **The OYNA dive** (§6): push-in toward the windows, snow speeding up, ping, fade to black into the intro. This is the menu's signature moment and gives continuity with the intro's black open.
2. **One shared selection** with the red star and bar plus hover tick. Every input feels the same and nothing double-highlights.
3. **Ambient bed** with randomised creaks and far pings. The menu feels inhabited rather than static.
4. **Boot title reveal + stamp thump.** It costs little and sets the tone.
5. **Mouse parallax in layers:** backdrop ±12 px, marine snow ±28 px, panel ±4 px *opposite* direction. Lerp at 4/s for depth.
6. **Slider ratchet ticks that match the cabin volume wheels**, so the menu and the cabin feel like the same machine.
7. **Credits redaction reveal:** each team name starts under a black redaction bar, as in the intro's dossier with the blacked-out suspects. Bars wipe right-to-left (0.35 s `InOutCubic`, 0.15 s stagger) when Credits opens, with a marker-scratch sound.
8. **Keep/revert countdown** with teletype ticks. It is a safety feature that also carries the theme.
9. **Tab underline slide** and staggered row entrance.
10. **Phosphor caret** on the Cyrillic subtitle, blinking twice and then gone.
11. **Idle drift:** after 30 s without input, the panel alpha eases to 0.7 and the hint line fades. Any input restores it in 0.2 s. This lets the art breathe.
12. **Window glows** briefly brighten (+15%, 0.3 s) when OYNA is selected, as if the crew is waiting.

Cut from the bottom up if the day runs short. Items 1–6 are the minimum bar.

---

## 12. One-day build order (suggested)
1. Canvas, panel, Main items, the shared selection model and nav (keyboard, pad, mouse): about 2 h.
2. Settings tabs, row prefabs (slider, stepper, toggle), save/load, the shared volume keys and the display apply/revert dialog: about 3 h.
3. Credits page, quit dialog and transitions: about 1 h.
4. Boot sequence, OYNA dive and sound hook-up: about 1.5 h.
5. Accessibility pass at 720p and 1440p with keyboard-only and pad-only runs, plus juice items 7 and beyond as time allows: about 0.5 h.

## 13. Edge cases to decide or handle
- **Steam invite accepted while in the menu:** not designed. The GDD's join flow assumes the player is already in the cabin. Options are to auto-load the game and join, or to ignore the invite until OYNA. Pass this to the user and network-programmer; do not guess.
- **The friend "must have the game open" (Spacewar 480):** with a menu, does sitting in the menu count? It depends on the decision above.
- **Resolution list duplicates and odd ultrawide sizes:** dedupe, and keep the panel anchored left with the title fit rule (§2.1).
- **Alt+Tab during the keep/revert countdown:** the countdown runs on unscaled real time and still reverts.
- **Gamepad connected mid-menu:** the hint glyphs swap on its first input; no popup.
