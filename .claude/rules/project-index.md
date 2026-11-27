---
paths:
  - "Assets/**/*.cs"
  - "SYSTEM_MAP.md"
  - "CURRENT_STATE.md"
  - "WORKLOG.md"
---

# Use the project index before scanning

Before a broad Grep over `Assets/`, or reading `SYSTEM_MAP.md`, `CURRENT_STATE.md` or `WORKLOG.md`
from the top, ask the index (`.claude/skills/project-index/SKILL.md`):

- `python3 .claude/project-index/kg.py stale` first; a `NOT FRESH` list names the nodes not to trust.
- `kg.py find` / `bug` / `show` / `usedby` / `where` / `net` / `tests` to get the few files and the
  `file:line` doc sections to open.
- Read big docs by section (offset/limit around the cited line), never whole.

When your change adds, removes, renames or moves a script, or rewrites a summary comment, run
`python3 .claude/project-index/build.py` before committing and commit the regenerated `index/`.
