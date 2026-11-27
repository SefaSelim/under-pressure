---
name: unity-editor-mcp
description: "Drive the open crewout Unity Editor from Claude through the Unity MCP relay (com.unity.ai.assistant 2.19): run C#, stop/enter Play Mode, recompile, run tests, read the console and logs, take screenshots — and the traps that locked or crashed the Editor before. Use whenever a task needs the Editor (host checks, setup menus, measurements, screenshots). Turkish: editörü çalıştır, Unity MCP, play mode, ekran görüntüsü, konsol."
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Every Scene/Prefab/ProjectSettings change an Editor command makes is listed in `WORKLOG.md`.

# Unity Editor through MCP

crewout uses the MCP relay of Unity's AI Assistant package (`com.unity.ai.assistant` **2.19.0-pre.2** in
`Packages/manifest.json`). The client connects through the relay and must be approved in *Edit › Project Settings ›
AI › Unity MCP Server*. Unity marks this MCP server **deprecated as of package 2.20** in favour of the Unity CLI: do
not upgrade the package without planning the switch (the `unity:unity-cli` skill describes the CLI).

Tool names seen in this project's logs: `Unity_RunCommand` (run C#/menu code), `editor_status`, `editor_stop`,
`recompile`, `run_tests` / `async_tests`, screenshots. List the tools the session actually has before calling one
(ToolSearch "unity"); if none are connected, the Editor work is **NOT ASSESSED** — say so instead of guessing.

## Safe sequence

1. `editor_status` → if playing, `editor_stop`.
2. After code edits: `recompile`, then wait about 30 s — the MCP link drops during the domain reload; reconnect before
   the next call.
3. Run one thing at a time (a host-check leg, a setup menu, a measurement). Long runs: start them, then poll the
   result file/log; do not block a call for minutes.
4. Read results from files: `Logs/Editor.log` or `%LOCALAPPDATA%/Unity/Editor/Editor.log` (check which was written
   last), the host-check result file, `Temp/...png` pictures. Use `tail -c` and grep, the logs are large.
5. Stop Play Mode at the end.

## Known traps (from WORKLOG.md and `Assets/_Minigames/BLOCKERS.md`)

- `run_tests` right after leaving Play Mode, with an MPPM client open, timed out after 340 s and locked the Editor
  (2026-10-31). Close MPPM clients and wait a few seconds after Play Mode before running tests.
- With the main Editor unresponsive, the tool silently attached to the **MPPM clone** project; the test script now
  passes `--project-path`. Always confirm which project answered.
- After a crash the Editor offers "Scene Backup Detected": keep backups; they land in `Assets/_Recovery/` — never
  commit or delete them without the user.
- Rebuilding Animator layers while a preview Animator is bound crashed Unity natively (see `unity-rig-animation`).
- A D3D12 device-lost crash happened during a long session (2026-10-25): after reopening, recheck compile and console
  errors before trusting results.
- The Editor re-generates `.meta` files with new GUIDs when assets are imported oddly (3460 Synty metas on
  2026-11-01): check `git status` for mass `.meta` changes and restore them from git before committing.

## Measuring instead of eyeballing

Write the measurement as an Editor method (static, in an `Editor/` folder) that prints numbers and `PASS/FAIL`, run
it through `Unity_RunCommand`, and keep it if it is useful (`*Probe`, `*Check` naming). Screenshots: from more than
one angle, at a known camera pose, saved under `Temp/`.
