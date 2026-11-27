# Project index

A node map of the crewout code, so an agent can find the right 2-5 files without reading the repo.
How to use it: `.claude/skills/project-index/SKILL.md`. Rule: `.claude/rules/project-index.md`.

| File | What it is |
|---|---|
| `build.py` | Builder (Python 3 standard library). `--full` ignores the cache, `--check` exits 1 if the committed index is out of date. |
| `kg.py` | Query tool: `stale`, `find`, `bug`, `show`, `uses`, `usedby`, `where`, `system`, `net`, `tests`, `paths`, `map`, `outline`, `sym`, `refs`, `impact`, `build`. |
| `codeintel.py` | BM25 (camelCase-aware), aider-weighted PageRank, live C# outline with line ranges, reference finder. |
| `systems.json` | Hand-written system nodes: id, title, path patterns (first match wins), summary, key doc anchors. |
| `index/ROOT.md` | Entry point: systems table, partial-class families, scenes. Generated. |
| `index/systems/<id>.md` | One card per script in that system. Generated. |
| `index/assets.md` | Project prefabs and scenes → the project scripts on them. Generated. |
| `index/nodes.jsonl` | Machine form read by `kg.py`. Generated; do not read it by hand. |
| `.cache/` | Parse cache (gitignored). Safe to delete. |

Where the data comes from:

- **Scripts:** every `.cs` under the top-level `Assets/` folders that are not third-party (`VENDOR_TOP` in
  `build.py`). Today: `Assets/Scripts`, `Assets/_Okey101`, `Assets/_Minigames`, `Assets/Editor`. The
  build prints the roots it used and the vendor roots it skipped.
- **Purpose line:** the first `/// <summary>` in the file, else the row for that file in
  `SYSTEM_MAP.md`'s script tables.
- **Placement:** `m_Script` GUIDs in project `.prefab` / `.unity` YAML joined to each `.cs.meta` GUID;
  nested prefabs and prefab instances in scenes are followed.
- **Docs:** headings of `SYSTEM_MAP.md`, `CURRENT_STATE.md`, `TASKS.md` whose section names the script
  (first and latest mentions; index-like tables that name most scripts are skipped); the latest 3
  `WORKLOG.md` entries that name it.
- **Edges:** project type names found in the code (comments and strings removed). This is a name
  match, not a compiler: a common word that is also a type name can give a false edge.

Limits: no call graph, no runtime wiring made in code (`AddComponent`, `FindAnyObjectByType`) beyond the
type name, no vendor code. `graphify-out/` (an older, unused third-party graph of `Assets/Scripts`,
2026-10-19) is separate and not used by this index.

Freshness: the index is stamped with the last commit that touched the code roots or the map docs
(`SYSTEM_MAP.md`, `CURRENT_STATE.md`, `TASKS.md`), so `.claude/`-only commits do not stale it. `kg.py stale`
watches code and map docs; WORKLOG references refresh on the next rebuild (they only point to entries).

## Where the ideas come from (researched 2026-11-05)

| Tool | Idea | Here |
|---|---|---|
| aider repo map (`aider/repomap.py`, read in source) | tree-sitter defs/refs → graph; edge weight ×10 for mentioned and long camelCase identifiers, ×50 from files in chat, ×0.1 for names defined in >5 places or `_private`, √(ref count); personalized PageRank; binary search for the largest map within the token budget | `codeintel.build_graph` + `pagerank`; `kg.py map --budget --focus`; global rank and hotspots in ROOT |
| Serena (`src/serena/tools/symbol_tools.py`, read in source) | `get_symbols_overview`, `find_symbol` (optionally with body), `find_referencing_symbols` through a language server | `kg.py outline`, `sym --body`, `refs` (regex C# parser, live from the file, so never stale) |
| codebase-memory-mcp (README read) | BM25 via FTS5 with a camelCase/snake_case tokenizer; fan-in hotspots; test impact; docs linked to code | `codeintel.BM25` (field-weighted), fan-in, `kg.py impact`, doc/WORKLOG refs on nodes |
| repomix `--compress` | keep signatures, drop bodies; token counts per file | `outline`; `~N tok` on every result |

Not adopted: embeddings/vector search (claude-context, codebase-memory semantic mode) — they need a model or a
service; BM25 + graph prior is enough at this repo's size and stays offline and deterministic.
