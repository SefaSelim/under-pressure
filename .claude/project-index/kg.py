#!/usr/bin/env python3
"""Query the crewout project index without reading the codebase.

    python3 .claude/project-index/kg.py stale                 FRESH / NOT FRESH (changed files) / NOT ASSESSED
    python3 .claude/project-index/kg.py find <words...>       ranked scripts for the words (name, summary, RPCs, menu, docs)
    python3 .claude/project-index/kg.py bug "<symptom>"       find + the doc sections and WORKLOG entries to read first
    python3 .claude/project-index/kg.py show <Name|path>      one node card (a script, a type, or a partial family)
    python3 .claude/project-index/kg.py uses <Name>           project types this script names
    python3 .claude/project-index/kg.py usedby <Name>         scripts that name this type (runtime first, then tools)
    python3 .claude/project-index/kg.py where <prefab|scene>  project scripts on a prefab or scene (name fragment ok)
    python3 .claude/project-index/kg.py system [id] [--brief] systems, or one system's scripts (one line each)
    python3 .claude/project-index/kg.py net <Name|system>     the Mirror surface: Commands, Rpcs, SyncVars
    python3 .claude/project-index/kg.py tests <words...>      host-check legs, DevTestHook scenarios and test files for a topic
    python3 .claude/project-index/kg.py paths <words...>      file paths only (cheapest answer)
    python3 .claude/project-index/kg.py map [--budget N] [--focus words|Script ...]
                                                              ranked repo map that fits N tokens (aider-style PageRank)
    python3 .claude/project-index/kg.py outline <Script>      signatures + line ranges, no bodies (read only what you need)
    python3 .claude/project-index/kg.py sym <Type.Member|Member> [--body]
                                                              where a symbol is (file:start-end); --body prints just it
    python3 .claude/project-index/kg.py refs <Name> [--in system]  call sites (file:line) of a type/member, comments ignored
    python3 .claude/project-index/kg.py impact <Script>       what a change reaches (dependents, depth 2) and the tests/legs to rerun
    python3 .claude/project-index/kg.py build [--full]        rebuild the index (same as build.py)

Standard library only. Reads index/nodes.jsonl. Prints compact text meant to be read by Claude.
"""
import json
import math
import os
import re
import signal
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import codeintel as ci  # noqa: E402
REPO = HERE.parents[1]
NODES = HERE / "index" / "nodes.jsonl"

STOP = {"the", "a", "an", "and", "or", "of", "to", "in", "on", "at", "is", "it", "when", "after", "before",
        "with", "for", "not", "does", "doesnt", "dont", "no", "from", "by", "be", "are", "was", "this",
        "that", "bug", "issue", "broken", "wrong", "player", "players"}


def load():
    if not NODES.exists():
        sys.exit("NOT ASSESSED: index/nodes.jsonl missing. Run: python3 .claude/project-index/build.py")
    meta, systems, scripts, assets = {}, [], [], []
    for line in NODES.read_text(encoding="utf-8").splitlines():
        n = json.loads(line)
        k = n["kind"]
        if k == "meta":
            meta = n
        elif k == "system":
            systems.append(n)
        elif k == "script":
            scripts.append(n)
        else:
            assets.append(n)
    return meta, systems, scripts, assets


def git(*args):
    try:
        return subprocess.run(["git", "-C", str(REPO), *args], capture_output=True, text=True, check=True).stdout
    except (OSError, subprocess.CalledProcessError):
        return None


def words(text):
    out = []
    for w in re.findall(r"[A-Za-z][A-Za-z0-9]+", text):
        for part in re.findall(r"[A-Z]?[a-z0-9]+|[A-Z]+(?![a-z])", w):
            p = part.lower()
            if len(p) > 2 and p not in STOP:
                out.append(p)
        lw = w.lower()
        if lw not in STOP and len(lw) > 2:
            out.append(lw)
    return out


def stemish(w):
    for suf in ("ing", "ed", "es", "s"):
        if w.endswith(suf) and len(w) - len(suf) >= 4:
            return w[: -len(suf)]
    return w


def fields(n):
    if "_f" not in n:
        n["_f"] = tuple(set(words(x)) for x in (
            n["stem"] + " " + " ".join(t["name"] for t in n["types"]),
            n["summary"] + " " + n.get("doc_desc", ""),
            " ".join(sum(n["rpc"].values(), [])) + " " + " ".join(n["syncvars"]),
            " ".join(n["public"]) + " " + " ".join(n["menu"]) + " " + " ".join(n["legs"]),
            " ".join(n["docs"]) + " " + " ".join(n["worklog"]),
        ))
    return n["_f"]


def hit(st, tokens):
    if st in tokens:
        return True
    return len(st) >= 4 and any(t.startswith(st) for t in tokens)


def idf(pool, terms):
    total = max(len(pool), 1)
    out = {}
    for t in terms:
        st = stemish(t)
        df = sum(1 for n in pool if any(hit(st, f) for f in fields(n)[:2]))
        out[t] = math.log((total + 1) / (df + 1)) + 0.2
    return out


def score(n, terms, weights):
    name, summ, net, pub, docs = fields(n)
    s = 0.0
    matched = 0
    for t in terms:
        st = stemish(t)
        w = weights.get(t, 1.0)
        if any(hit(st, f) for f in (name, summ, net, pub)):
            matched += 1
        if hit(st, name):
            s += 6 * w
        if hit(st, summ):
            s += 3 * w
        if hit(st, net):
            s += 2 * w
        if hit(st, pub):
            s += 1.5 * w
        if hit(st, docs):
            s += 0.5 * w
    s *= (matched / max(len(set(terms)), 1)) ** 2
    if s and n["system"] in ("host-checks", "editor-setup"):
        s *= 0.6
    return s


FIELDS = {"name": 7.0, "summary": 2.5, "net": 1.5, "api": 1.0, "docs": 0.3}


def bm25_rank(pool, query):
    docs = [{
        "name": n["stem"] + " " + " ".join(t["name"] for t in n["types"]),
        "summary": n["summary"] + " " + n.get("doc_desc", ""),
        "net": " ".join(sum(n["rpc"].values(), [])) + " " + " ".join(n["syncvars"]),
        "api": " ".join(n["public"]) + " " + " ".join(n["menu"]) + " " + " ".join(n["legs"]),
        "docs": " ".join(n["docs"]) + " " + " ".join(n["worklog"]),
    } for n in pool]
    scores = ci.BM25(docs, FIELDS).score(ci.tokens(query))
    stems = {n["stem"] for n in pool}
    out = []
    for s, n in zip(scores, pool):
        if s and n["system"] in ("host-checks", "editor-setup"):
            s *= 0.6
        if s and n["stem"].endswith("Tests"):
            s *= 0.7                                  # the code under test first, its tests second
        if s and "." not in n["stem"] and any(x.startswith(n["stem"] + ".") for x in stems):
            s *= 1.3                                  # a partial family's main file before its parts
        if s:
            s *= 1 + 0.08 * math.log1p(n.get("rank", 0))   # small prior for central scripts
        out.append(round(s, 2))
    return out


def src_text(n):
    return (REPO / n["path"]).read_text(encoding="utf-8", errors="replace")


def tok(n):
    return f"~{n.get('bytes', 0) // 4} tok"


def resolve(scripts, name):
    name_l = name.lower().removesuffix(".cs")
    exact = [n for n in scripts if n["stem"].lower() == name_l or n["path"].lower().endswith("/" + name_l + ".cs")
             or n["path"].lower() == name_l + ".cs" or n["path"].lower() == name_l]
    if exact:
        return exact
    typed = [n for n in scripts if any(t["name"].lower() == name_l for t in n["types"])]
    if typed:
        return typed
    return [n for n in scripts if name_l in n["stem"].lower()]


def family(scripts, n):
    base = n["stem"].split(".")[0]
    return [m for m in scripts if m["stem"] == base or m["stem"].startswith(base + ".")]


def one_line(n):
    s = n["summary"] or n.get("doc_desc", "") or "(no summary)"
    if len(s) > 140:
        s = s[:139] + "…"
    flag = " [net]" if (n["rpc"] or n["syncvars"]) else ""
    return f"{n['path']}{flag} ({tok(n)}) — {s}"


def card(n):
    out = [f"{n['stem']}  ({n['path']}, {n['lines']} lines, system {n['system']})"]
    out.append("  " + (n["summary"] or n.get("doc_desc") or "(no summary comment)"))
    if n.get("doc_desc") and n["summary"]:
        out.append("  SYSTEM_MAP: " + n["doc_desc"])
    if n["types"]:
        out.append("  types: " + ", ".join(
            f"{t['name']}:{t['line']}" + (f" ({t['base']})" if t["base"] else "") + (" partial" if t["partial"] else "")
            for t in n["types"][:10]))
    if n["auth_hints"]:
        out.append("  authority (from comments): " + ", ".join(n["auth_hints"]))
    for k, v in n["rpc"].items():
        out.append(f"  {k}: " + ", ".join(v))
    if n["syncvars"]:
        out.append("  SyncVar: " + ", ".join(n["syncvars"]))
    if n["sync_collections"]:
        out.append("  Sync collections: " + ", ".join(n["sync_collections"]))
    if n["public"]:
        out.append("  public: " + ", ".join(n["public"][:20]))
    if n["menu"]:
        out.append("  menu: " + "; ".join(n["menu"]))
    if n["legs"]:
        out.append("  test legs/scenarios: " + ", ".join(n["legs"]))
    if n["uses"]:
        out.append("  uses: " + ", ".join(n["uses"]))
    if n["used_by"]:
        ub = n["used_by"]
        out.append(f"  used by ({len(ub)}): " + ", ".join(ub[:30]) + (" … (kg.py usedby for all)" if len(ub) > 30 else ""))
    if n.get("used_by_tools"):
        out.append(f"  used by tools/tests ({len(n['used_by_tools'])}): " + ", ".join(n["used_by_tools"][:15])
                   + (" …" if len(n["used_by_tools"]) > 15 else ""))
    if n["on_prefabs"]:
        out.append("  on prefabs: " + ", ".join(n["on_prefabs"][:10]) + (" …" if len(n["on_prefabs"]) > 10 else ""))
    for s in n["in_scenes"]:
        out.append(f"  in scene {s['scene']} x{s['count']}: " + ", ".join(s["objects"]))
    via = {}
    for e in n["via_prefab_in_scenes"]:
        via.setdefault(e["scene"], set()).add(e["prefab"])
    for sc, pf in sorted(via.items()):
        out.append(f"  in scene {sc} via prefab: " + ", ".join(sorted(pf)[:8]))
    for d in n["docs"]:
        out.append("  doc " + d)
    for w in n["worklog"]:
        out.append("  log " + w)
    if n["last_changed"]:
        out.append("  last commit " + n["last_changed"])
    return "\n".join(out)


def cmd_stale(meta, scripts):
    head = meta.get("head", "")
    if not head or git("cat-file", "-e", head + "^{commit}") is None:
        print("NOT ASSESSED: index commit unknown or not in this clone; run build.py")
        return 2
    roots = meta.get("roots", [])
    tracked = {n["path"] for n in scripts}
    changed = set()
    diff = git("diff", "--name-status", head, "--", *roots, "SYSTEM_MAP.md", "CURRENT_STATE.md", "TASKS.md")
    status = git("status", "--porcelain", "--untracked-files=all", "--", *roots)
    if diff is None or status is None:
        print("NOT ASSESSED: git unavailable")
        return 2
    for line in diff.splitlines():
        parts = line.split("\t")
        if len(parts) >= 2 and (parts[-1].endswith(".cs") or parts[-1].endswith(".md")):
            changed.add(parts[0][0] + " " + parts[-1])
    for line in status.splitlines():
        p = line[3:].strip().strip('"')
        if p.endswith(".cs"):
            changed.add(line[:2].strip() + " " + p)
    new = sorted(c for c in changed if c.split(" ", 1)[1] not in tracked and c.endswith(".cs"))
    if not changed:
        print(f"FRESH: no script or map-doc changes since index commit {head[:10]} ({meta.get('head_date')})")
        return 0
    print(f"NOT FRESH: {len(changed)} change(s) since index commit {head[:10]}; nodes for these may be wrong:")
    for c in sorted(changed)[:40]:
        print("  " + c)
    if len(changed) > 40:
        print(f"  … {len(changed) - 40} more")
    if new:
        print(f"  {len(new)} file(s) are not in the index at all.")
    print("Rebuild: python3 .claude/project-index/build.py   (about 5 s)")
    return 1


def main(argv):
    if not argv or argv[0] in ("-h", "--help", "help"):
        print(__doc__)
        return 0
    cmd, args = argv[0], argv[1:]
    if cmd == "build":
        return subprocess.call([sys.executable, str(HERE / "build.py"), *args])
    meta, systems, scripts, assets = load()
    q = " ".join(args)

    if cmd == "stale":
        return cmd_stale(meta, scripts)

    if cmd in ("find", "paths", "bug", "tests"):
        terms = words(q)
        if not terms:
            print("Give some words to look for.")
            return 2
        pool = scripts
        if cmd == "tests":
            pool = [n for n in scripts if n["system"] in ("host-checks", "tests") or n["legs"]]
        ranked = sorted(zip(bm25_rank(pool, q), pool), key=lambda x: (-x[0], x[1]["path"]))
        ranked = [(s, n) for s, n in ranked if s > 0]
        if not ranked:
            print(f"NO MATCH for {terms} in the index. Fall back to Grep, then consider adding a summary comment.")
            return 1
        top = ranked[: 8 if cmd == "bug" else 15]
        if cmd == "paths":
            for _, n in top:
                print(n["path"])
            return 0
        for s, n in top:
            print(f"{s:5.1f}  {one_line(n)}")
            if cmd == "tests" and n["legs"]:
                hits = [l for l in n["legs"] if any(stemish(t) in l.lower() for t in terms)]
                print("       legs: " + ", ".join(n["legs"]) if len(n["legs"]) <= 40 else
                      f"       legs matching: {', '.join(hits) or '-'}  ({len(n['legs'])} legs in all: kg.py show {n['stem']})")
        if cmd == "bug":
            docs, logs = {}, {}
            for s, n in top[:5]:
                for d in n["docs"]:
                    docs[d] = docs.get(d, 0) + s
                for w in n["worklog"]:
                    logs[w] = logs.get(w, 0) + s
            if docs:
                print("\nRead these doc sections first (file:line):")
                for d, _ in sorted(docs.items(), key=lambda kv: -kv[1])[:6]:
                    print("  " + d)
            if logs:
                print("\nRecent WORKLOG entries touching these scripts (check for a regression):")
                for w, _ in sorted(logs.items(), key=lambda kv: (-kv[1], kv[0]))[:6]:
                    print("  " + w)
            legs = [(n["stem"], n["legs"]) for _, n in ranked if n["system"] == "host-checks" and n["legs"]][:3]
            if legs:
                print("\nHost-check legs that may reproduce it:")
                for stem, lg in legs:
                    print(f"  {stem}: " + ", ".join(lg[:12]))
            nets = [n for _, n in top[:5] if n["rpc"] or n["syncvars"]]
            if nets:
                print("\nNetworked candidates: check host, client, late join and disconnect paths in:")
                print("  " + ", ".join(n["stem"] for n in nets))
        return 0

    if cmd == "show":
        hits = resolve(scripts, q)
        if not hits:
            print(f"NO NODE named {q!r}. Try: kg.py find {q}")
            return 1
        if len(hits) > 1 and not any(h["stem"].lower() == q.lower() for h in hits):
            print(f"{len(hits)} nodes match {q!r}:")
            for h in hits[:20]:
                print("  " + one_line(h))
            return 0
        n = next((h for h in hits if h["stem"].lower() == q.lower()), hits[0])
        print(card(n))
        fam = family(scripts, n)
        if len(fam) > 1:
            print(f"\n  partial family ({len(fam)} files): " + ", ".join(sorted(m["stem"] for m in fam)))
        return 0

    if cmd in ("uses", "usedby"):
        hits = resolve(scripts, q)
        if not hits:
            print(f"NO NODE named {q!r}")
            return 1
        n = hits[0]
        if cmd == "uses":
            print(f"{n['stem']} names: " + (", ".join(n["uses"]) or "(no project types)"))
        else:
            print(f"runtime users of {n['stem']}: " + (", ".join(n["used_by"]) or "-"))
            print(f"tool/test users: " + (", ".join(n.get("used_by_tools", [])) or "-"))
        return 0

    if cmd == "where":
        ql = re.sub(r"\.(prefab|unity)$", "", q.lower())
        exact = [a for a in assets if Path(a["path"]).stem.lower() == ql or a["path"].lower().removesuffix(".prefab").removesuffix(".unity") == ql]
        hits = exact or [a for a in assets if ql in Path(a["path"]).stem.lower()]
        if not hits:
            sc = resolve(scripts, q)
            if sc:
                print(card(sc[0]).split("\n  doc ")[0])
                return 0
            print(f"NO prefab or scene matches {q!r}")
            return 1
        for a in hits[:10]:
            print(f"{a['kind']} {a['path']}: " + (", ".join(Path(s).stem for s in a["scripts"]) or "(no project scripts)"))
        return 0

    if cmd == "system":
        brief = "--brief" in args
        ids = [a for a in args if not a.startswith("--")]
        if not ids:
            for s in systems:
                print(f"{s['id']:<14} {len(s['files']):>4} scripts {s['networked']:>3} net  {s['title']}")
            return 0
        s = next((x for x in systems if x["id"] == ids[0]), None)
        if not s:
            print(f"NO system {ids[0]!r}; ids: " + ", ".join(x["id"] for x in systems))
            return 1
        print(f"{s['title']} ({s['id']}): {s['summary']}")
        if s["docs"]:
            print("docs: " + " · ".join(s["docs"]))
        by_path = {n["path"]: n for n in scripts}
        for p in s["files"]:
            n = by_path[p]
            print("  " + (n["path"] if brief else one_line(n)))
        return 0

    if cmd == "net":
        s = next((x for x in systems if x["id"] == q), None)
        pool = [n for n in scripts if s and n["system"] == s["id"]] if s else resolve(scripts, q)
        if s is None and pool:
            pool = family(scripts, pool[0])
        shown = 0
        for n in pool:
            if n["rpc"] or n["syncvars"] or n["sync_collections"]:
                shown += 1
                print(f"{n['stem']}:")
                for k, v in n["rpc"].items():
                    print(f"  {k}: " + ", ".join(v))
                if n["syncvars"]:
                    print("  SyncVar: " + ", ".join(n["syncvars"]))
                if n["sync_collections"]:
                    print("  Sync*: " + ", ".join(n["sync_collections"]))
        if not shown:
            print(f"No Commands, Rpcs or SyncVars found for {q!r} (it may still call into a networked script; see `uses`).")
        return 0

    if cmd == "outline":
        hits = resolve(scripts, q)
        if not hits:
            print(f"NO NODE named {q!r}")
            return 1
        n = next((h for h in hits if h["stem"].lower() == q.lower()), hits[0])
        syms = ci.outline(src_text(n))
        print(f"{n['path']} ({n['lines']} lines, {tok(n)}) — {len(syms)} symbols; read a body with Read offset/limit or kg.py sym")
        for s in syms:
            attrs = f" [{s['attrs'].strip('[]')}]" if s["attrs"] and s["kind"] == "method" else ""
            print(f"{'  ' * s['depth']}{s['line_start']}-{s['line_end']} {s['kind'][:4]} {s['sig']}{attrs}")
        return 0

    if cmd == "sym":
        want = [a for a in args if not a.startswith("--")]
        if not want:
            print("Give Type.Member or Member")
            return 2
        tname, _, member = want[0].rpartition(".")
        pool = scripts
        if tname:
            pool = [n for n in scripts if any(t["name"] == tname for t in n["types"])] or resolve(scripts, tname)
        found = []
        for n in pool:
            if member.lower() not in src_text(n).lower():
                continue
            for s in ci.outline(src_text(n)):
                if s["name"] == member:
                    found.append((n, s))
        if not found:
            print(f"NO SYMBOL {want[0]!r} (try kg.py refs {member})")
            return 1
        for n, s in found[:12]:
            print(f"{n['path']}:{s['line_start']}-{s['line_end']}  {s['kind']} {s['sig']}")
        if "--body" in args and len(found) <= 3:
            for n, s in found:
                lines = src_text(n).splitlines()
                print(f"\n--- {n['path']}:{s['line_start']}-{s['line_end']}")
                for i in range(s["line_start"] - 1, min(s["line_end"], s["line_start"] + 199)):
                    print(f"{i + 1:5} {lines[i]}")
        return 0

    if cmd == "refs":
        want = [a for a in args if not a.startswith("--")]
        if not want:
            print("Give a name")
            return 2
        name = want[0].split(".")[-1]
        pool = scripts
        if "--in" in args:
            sysid = args[args.index("--in") + 1]
            pool = [n for n in scripts if n["system"] == sysid]
        total, shown = 0, 0
        for n in sorted(pool, key=lambda n: (n["system"] in ("host-checks", "editor-setup", "tests"), n["path"])):
            t = src_text(n)
            if name not in t:
                continue
            lines = ci.find_refs(t, name)
            if not lines:
                continue
            total += len(lines)
            if shown < 40:
                print(f"{n['path']}: " + ", ".join(map(str, lines[:15])) + (" …" if len(lines) > 15 else ""))
                shown += 1
        print(f"{total} reference(s)" + (" (first 40 files shown)" if shown >= 40 else ""))
        return 0 if total else 1

    if cmd == "impact":
        hits = resolve(scripts, q)
        if not hits:
            print(f"NO NODE named {q!r}")
            return 1
        n = next((h for h in hits if h["stem"].lower() == q.lower()), hits[0])
        by_stem = {m["stem"]: m for m in scripts}
        fam = family(scripts, n)
        level1 = sorted({u for m in fam for u in m["used_by"]} - {m["stem"] for m in fam})
        level2 = sorted({u for s in level1 if s in by_stem for u in by_stem[s]["used_by"]} - set(level1) - {m["stem"] for m in fam})
        tools = sorted({u for m in fam for u in m.get("used_by_tools", [])})
        print(f"Change in {n['stem']} ({len(fam)} file(s) in its family) reaches:")
        print(f"  direct runtime users ({len(level1)}): " + ", ".join(level1[:40]) + (" …" if len(level1) > 40 else ""))
        print(f"  second ring ({len(level2)}): " + ", ".join(level2[:30]) + (" …" if len(level2) > 30 else ""))
        nets = [s for s in [n["stem"]] + level1 if s in by_stem and (by_stem[s]["rpc"] or by_stem[s]["syncvars"])]
        if nets:
            print(f"  networked in reach: {', '.join(nets[:20])} → test host, client, late join, disconnect")
        print(f"  tests/tools that use it directly ({len(tools)}): " + ", ".join(tools[:30]))
        legs = []
        for m in scripts:
            if m["legs"] and (m["stem"] in tools or any(u in m["uses"] for u in [n["stem"]] + level1[:15])):
                legs.append(f"{m['stem']}: " + ", ".join(m["legs"][:12]) + (" …" if len(m["legs"]) > 12 else ""))
        if legs:
            print("  legs/scenarios that may cover it:")
            for l in legs[:10]:
                print("    " + l)
        prefabs = sorted({Path(p).stem for m in fam for p in m["on_prefabs"]})
        if prefabs:
            print("  prefabs carrying it: " + ", ".join(prefabs[:20]))
        return 0

    if cmd == "map":
        budget = 1200
        if "--budget" in args:
            budget = int(args[args.index("--budget") + 1])
        focus = []
        if "--focus" in args:
            focus = [a for a in args[args.index("--focus") + 1:] if not a.startswith("--")]
        focus_paths, focus_idents = set(), set()
        for f in focus:
            for h in resolve(scripts, f)[:5]:
                focus_paths.add(h["path"])
                focus_idents.update(t["name"] for t in h["types"])
        if focus and not focus_paths:   # free words: seed with the best BM25 matches
            scores = bm25_rank(scripts, " ".join(focus))
            for s, h in sorted(zip(scores, scripts), key=lambda x: -x[0])[:5]:
                if s:
                    focus_paths.add(h["path"])
                    focus_idents.update(t["name"] for t in h["types"])
        pers = {p: 1.0 for p in focus_paths} if focus_paths else None
        ranks = ci.pagerank([n["path"] for n in scripts], ci.build_graph(scripts, focus_paths, focus_idents), pers)
        order = sorted(scripts, key=lambda n: (-ranks.get(n["path"], 0), n["path"]))

        def render(k):
            out = []
            for n in order[:k]:
                pub = ", ".join(n["public"][:6])
                net = ", ".join(sum(n["rpc"].values(), [])[:4])
                out.append(f"{n['path']} ({tok(n)}): " + (n["summary"][:90] if n["summary"] else "")
                           + (f" | api: {pub}" if pub else "") + (f" | net: {net}" if net else ""))
            return "\n".join(out)

        lo, hi, best = 1, len(order), ""
        while lo <= hi:                         # binary search: the largest map that fits the budget
            mid = (lo + hi) // 2
            text = render(mid)
            if ci.estimate_tokens(text) <= budget:
                best, lo = text, mid + 1
            else:
                hi = mid - 1
        print(f"Repo map ({'focus: ' + ', '.join(focus) if focus else 'global'}; budget {budget} tokens, "
              f"{best.count(chr(10)) + 1 if best else 0} scripts):")
        print(best)
        return 0

    print(f"Unknown command {cmd!r}.")
    print(__doc__)
    return 2


if __name__ == "__main__":
    if hasattr(signal, "SIGPIPE"):
        signal.signal(signal.SIGPIPE, signal.SIG_DFL)
    sys.exit(main(sys.argv[1:]))
