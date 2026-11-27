# Technical Preferences

<!-- project.yaml at the repo root is the machine-readable source of truth for
     engine, specialists, naming, performance, platform, and testing.framework.
     This file is the human-readable LEGACY FALLBACK: agents and skills resolve
     each key from project.yaml first and fall back here only when the
     project.yaml key is absent. /setup-engine dual-writes both.
     Forbidden patterns and allowed libraries are NOT migrated — they live only
     in this file. Populated by /setup-engine; updated as decisions are made. -->

## Engine & Language

- **Engine**: Unity 6000.6.0f1 (crewout; read from ProjectSettings/ProjectVersion.txt)
- **Language**: C#
- **Rendering**: URP 17.6 (Render Graph), Shader Graph 17.6, VolFx post effects
- **Physics**: Unity 3D physics (PhysX); ships simulated on the server (`ServerShipPhysics`), played back on clients

## Input & Platform

<!-- Written by /setup-engine. Read by /ux-design, /ux-review, /test-setup, /team-ui, and /dev-story -->
<!-- to scope interaction specs, test helpers, and implementation to the correct input methods. -->

- **Target Platforms**: [TO BE CONFIGURED — e.g., PC, Console, Mobile, Web]
- **Input Methods**: [TO BE CONFIGURED — e.g., Keyboard/Mouse, Gamepad, Touch, Mixed]
- **Primary Input**: [TO BE CONFIGURED — the dominant input for this game]
- **Gamepad Support**: [TO BE CONFIGURED — Full / Partial / None]
- **Touch Support**: [TO BE CONFIGURED — Full / Partial / None]
- **Platform Notes**: [TO BE CONFIGURED — any platform-specific UX constraints]

## Naming Conventions

- **Classes**: PascalCase, namespaces `Solark.<Area>` (`Solark.<Area>.EditorTools` for Editor code)
- **Variables**: camelCase fields and locals; PascalCase properties
- **Signals/Events**: C# events in past tense (`SlotsChanged`, `ServerEnded`); Mirror `Cmd*`, `Rpc*`, `Target*` prefixes
- **Files**: PascalCase, one type per file; partial classes as `Type.Aspect.cs`
- **Scenes/Prefabs**: `MainMenu_World`, `World`; prefabs PascalCase under `Assets/Prefabs/<Area>/`
- **Constants**: PascalCase

## Performance Budgets

- **Target Framerate**: [TO BE CONFIGURED]
- **Frame Budget**: [TO BE CONFIGURED]
- **Draw Calls**: [TO BE CONFIGURED]
- **Memory Ceiling**: [TO BE CONFIGURED]

## Testing

- **Framework**: Unity Test Framework 1.8 (NUnit EditMode) + `WorldHostCheck` host-check legs + `DevTestHook` two-instance scenarios (see `.claude/docs/crewout-baseline.md`)
- **Minimum Coverage**: [TO BE CONFIGURED]
- **Required Tests**: Balance formulas, gameplay systems, networking (if applicable)

## Forbidden Patterns

<!-- Add patterns that should never appear in this project's codebase -->
- Client-authoritative changes to shared game state (everything shared goes through a validated `[Command]`)
- `FindObjectOfType` (obsolete) and any `Find*`/`GetComponent` call per frame
- `Rigidbody.velocity`/`drag` (use `linearVelocity`/`linearDamping`)
- Physical objects without Exclude Layers = ShipHull

## Allowed Libraries / Addons

<!-- Add approved third-party dependencies here -->
- Mirror (vendored, `Assets/Mirror`) with KCP and FizzySteamworks; Steamworks.NET; Synty POLYGON packs; VolFx; QuickOutline; Kevin Iglesias animations
- Not approved without the user: Netcode for GameObjects, Addressables, DOTS/Entities, UI Toolkit runtime UI

## Architecture Decisions Log

<!-- Quick reference linking to full ADRs in Docs/architecture/ -->
- [No ADRs yet — use /architecture-decision to create one]

## Engine Specialists

<!-- Written by /setup-engine when engine is configured. -->
<!-- Read by /code-review, /architecture-decision, /architecture-review, and team skills -->
<!-- to know which specialist to spawn for engine-specific validation. -->

- **Primary**: [TO BE CONFIGURED — run /setup-engine]
- **Language/Code Specialist**: [TO BE CONFIGURED]
- **Shader Specialist**: [TO BE CONFIGURED]
- **UI Specialist**: [TO BE CONFIGURED]
- **Additional Specialists**: [TO BE CONFIGURED]
- **Routing Notes**: [TO BE CONFIGURED]

### File Extension Routing

<!-- Skills use this table to select the right specialist per file type. -->
<!-- If a row says [TO BE CONFIGURED], fall back to Primary for that file type. -->

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| Game code (primary language) | [TO BE CONFIGURED] |
| Shader / material files | [TO BE CONFIGURED] |
| UI / screen files | [TO BE CONFIGURED] |
| Scene / prefab / level files | [TO BE CONFIGURED] |
| Native extension / plugin files | [TO BE CONFIGURED] |
| General architecture review | Primary |
