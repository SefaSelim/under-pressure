# Automated host checks and probes (Editor) (`host-checks`)

Index of commit `1de1f671f4` (2026-11-29).

Editor-only test drivers. WorldHostCheck (about 60 partial files) starts a host in Play Mode and runs named legs (WorldHostCheck.StartOnly("<leg>")), each one asserting a mechanic on the server and logging PASS/FAIL lines. *HostCheck classes do the same per feature; *Probe/*Check classes measure (frame cost, clips, rays). Use these to verify a fix before touching code; add a leg for a new mechanic.

Docs: WORKLOG.md (search 'Host check') · .claude/skills/mp-local-test/SKILL.md

0 scripts, 0 networked, 0 lines.
