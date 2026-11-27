# Project baseline — read this before any generic toolkit advice

(File name kept from the crewout project because agents and skills link to it. It describes **Under Pressure**.)

Every agent and skill in `.claude/` comes from a generic, engine-neutral toolkit that was tuned for the crewout
project. This page is what is true for **this** project. Where it disagrees with an agent or skill file, this
page and `AGENTS.md` win. crewout-only facts in agent/skill files (Mirror, Steam, the ship, islands, harbor,
`PlayerScaling`, the `ShipHull` layer, `Solark/...` menus, Okey/card minigames) do not apply here.

## The game and the stack

- **Under Pressure:** design not written yet — see `MAIN_GDD.md`.
- **Engine:** Unity `6000.6.0f1`, URP 17.6, Input System 1.20, AI Navigation, Timeline, Test Framework,
  uGUI, Visual Scripting package present. Godot and Unreal agents do not apply.
- **Netcode:** none yet.
- **Code:** no game scripts yet (Assembly-CSharp).

## Find things without scanning (token budget)

1. `python .claude/project-index/kg.py stale` — is the index current? (Build it first with
   `python .claude/project-index/build.py --full` once there is code.)
2. `kg.py find <words>`, `kg.py bug "<symptom>"`, `kg.py show <Script>`, `kg.py usedby <Type>`,
   `kg.py where <prefab>`, `kg.py tests <words>`.
3. Open only the files and `file:line` doc sections the node names.
See `.claude/skills/project-index/SKILL.md`.

## Documents (paths in generic agents are replaced by these)

| Generic toolkit path | Here |
|---|---|
| `design/gdd/<system>.md`, `design/gdd/game-concept.md`, `game-pillars.md`, `systems-index.md` | **`MAIN_GDD.md`** — the one living GDD, in Turkish. Edit the section, its status label (✅ 🟡 ⬜ ❓ ⛔ 🧪), *Son güncelleme* (`date`, UTC+3) and one *Değişiklik geçmişi* line. Never create a second GDD. |
| `design/levels/`, `design/narrative/` | `production/levels/` (level plans), `Docs/level/`, `Docs/design/` |
| `docs/architecture/` (ADRs), `docs/engine-reference/` | `Docs/architecture/`, `Docs/engine-reference/` (capital D) |
| `production/session-state/active.md` | optional working note; the record of change is **`WORKLOG.md`** (append-only, template at its top) |
| "current implementation" | `CURRENT_STATE.md`; technical map `SYSTEM_MAP.md`; GDD gaps `TASKS.md`; decisions `PROJECT_CONTEXT.md` |
| hooks (`session-start.sh`, `validate-commit.sh` ...) | **none are wired** (no `.claude/settings.json`); do their job by hand |

## Rules that bind every agent (from `AGENTS.md`)

- Do not add mechanics that are not in `MAIN_GDD.md`; never close an ❓ AÇIK question yourself.
- Follow the closest existing mechanic's pattern; propose refactors separately; report every
  Scene/Prefab/ProjectSettings change and the manual Editor steps.
- Log every change in `WORKLOG.md` (`scene or prefab › GameObject › component › fields (old → new)`).

## Unity 6 facts agents get wrong

- `Rigidbody.linearVelocity`, `linearDamping`, `angularDamping`; `PhysicsMaterial`;
  `FindFirstObjectByType` / `FindAnyObjectByType` / `FindObjectsByType(FindObjectsSortMode.None)`.
- uGUI and the Particle System are **not** deprecated. URP uses Render Graph; Compatibility Mode is hidden
  behind `URP_COMPATIBILITY_MODE` and scheduled for removal — new renderer features implement `RecordRenderGraph`.
- `Awaitable` (pooled; await once; `destroyCancellationToken`) is available; coroutines remain fine.
- Navigation: `NavMeshSurface` components (AI Navigation 2.0); the old Navigation window is gone.
- Facts for 6.4-6.6 are not in `Docs/engine-reference/unity/` (it describes 6.3): say NOT SOURCED rather
  than guessing.

## Testing (what exists)

No tests and no CI yet. A verdict that could not run a layer says **NOT ASSESSED** for that layer
(see `.claude/rules/skill-authoring.md`).
