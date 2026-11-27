#!/usr/bin/env python3
"""Build the crewout project node index (.claude/project-index/index/).

Standard library only. Run from anywhere:

    python3 .claude/project-index/build.py            # incremental (cache)
    python3 .claude/project-index/build.py --full     # ignore the cache
    python3 .claude/project-index/build.py --check    # build into memory, exit 1 if the committed index differs

Nodes: one per system (systems.json), one per project script, one per project prefab and scene.
Edges kept on the script node: uses / used_by (project types named in code), on_prefabs,
in_scenes (with GameObject names), via_prefab_in_scenes, docs (SYSTEM_MAP / CURRENT_STATE / TASKS
headings), worklog (latest WORKLOG.md entries that name the script), menu items, test legs.
"""
import hashlib
from collections import Counter
import json
import os
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[1]
ASSETS = REPO / "Assets"
OUT = HERE / "index"
CACHE = HERE / ".cache" / "cache.json"
CACHE_VERSION = 6

# Third-party folders under Assets/ (top level). Anything else holding .cs files is project code,
# and the build report names it, so a new folder is never skipped silently.
VENDOR_TOP = {
    "Mirror", "VolFx", "Synty", "TextMesh Pro", "Plugins", "Kevin Iglesias", "QuickOutline",
    "ScriptTemplates", "Pugarius_Stylized Pirate Monkey", "_Recovery", "SimpleForestAnimal", "ZeftarimAssets",
}
VENDOR_PREFIXES = ("Polygon",)
SKIP_DIRS = {"graphify-out", "Library", "Temp", "obj"}
DOCS = ["SYSTEM_MAP.md", "CURRENT_STATE.md", "TASKS.md"]
MAX_LIST = 12


# ---------------------------------------------------------------- helpers

def rel(p: Path) -> str:
    return p.relative_to(REPO).as_posix()


def is_vendor_top(name: str) -> bool:
    return name in VENDOR_TOP or name.startswith(VENDOR_PREFIXES)


def walk(root: Path, exts):
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames[:] = sorted(d for d in dirnames if d not in SKIP_DIRS and not d.startswith("."))
        for f in sorted(filenames):
            if f.endswith(exts):
                yield Path(dirpath) / f


def file_key(p: Path):
    st = p.stat()
    return f"{st.st_size}:{int(st.st_mtime)}"


def slug(heading: str) -> str:
    s = heading.strip().lower()
    s = re.sub(r"[`*]", "", s)
    s = re.sub(r"[^\w\- ]", "", s)
    return s.replace(" ", "-")


def git(*args):
    try:
        return subprocess.run(["git", "-C", str(REPO), *args], capture_output=True, text=True,
                              check=True).stdout
    except (OSError, subprocess.CalledProcessError):
        return None


# ---------------------------------------------------------------- C# parsing

RX_NS = re.compile(r"^\s*namespace\s+([\w.]+)", re.M)
RX_TYPE = re.compile(
    r"^[ \t]*((?:(?:public|internal|private|protected|static|sealed|abstract|partial|readonly|unsafe|new|ref)\s+)*)"
    r"(class|struct|interface|enum|record)\s+(\w+)(?:\s*<[^>{]*>)?\s*(?::\s*([^{\n]+))?", re.M)
RX_SUMMARY = re.compile(r"((?:^[ \t]*///.*\n)+)", re.M)
RX_RPC = re.compile(r"\[(Command|ClientRpc|TargetRpc)\b[^\]]*\][\s\S]{0,240}?\b(\w+)\s*\(")
RX_SYNCVAR = re.compile(
    r"\[SyncVar\b[^\]]*\]\s*(?:\[[^\]]*\]\s*)*(?:(?:public|private|protected|internal|static|readonly)\s+)*"
    r"[\w<>\[\],.?]+\s+(\w+)")
RX_SYNCCOLL = re.compile(r"\b(Sync(?:List|Dictionary|HashSet|SortedSet))<[^;{]*?>\s+(\w+)\s*=")
RX_PUBLIC = re.compile(
    r"^[ \t]*public\s+(?:(?:static|override|virtual|async|new|sealed|abstract)\s+)*"
    r"(?!class\b|struct\b|interface\b|enum\b|record\b|event\b|const\b)[\w<>\[\],.?]+\s+(\w+)\s*\(", re.M)
RX_MENU = re.compile(r"\[MenuItem\(\s*\"([^\"]+)\"")
RX_LEG = re.compile(r"\bLeg\(\s*\"([^\"]+)\"\)|OnlyKey[^;]{0,80}?(?:Contains\(\s*|==\s*)\"([a-z0-9_:]+)\"")
RX_CASE = re.compile(r"\bcase\s+\"([^\"]+)\"\s*:")
RX_IDENT = re.compile(r"\b[A-Z]\w+\b")
RX_STRIP = re.compile(r"//[^\n]*|/\*[\s\S]*?\*/|@\"(?:[^\"]|\"\")*\"|\"(?:\\.|[^\"\\\n])*\"|'(?:\\.|[^'\\\n])'")
AUTH_HINTS = [
    ("server-authoritative", "server"), ("server authoritative", "server"),
    ("owner-authoritative", "owner"), ("owner authoritative", "owner"),
    ("presentation only", "presentation"), ("visual only", "presentation"),
    ("local only", "local"), ("client only", "local"),
]


def clean_doc(block: str) -> str:
    text = " ".join(l.strip()[3:].strip() for l in block.splitlines())
    m = re.search(r"<summary>([\s\S]*?)(</summary>|$)", text)
    if m:
        text = m.group(1)
    text = re.sub(r"<see\s+cref=\"([^\"]+)\"\s*/>", lambda mm: mm.group(1).split(".")[-1], text)
    text = re.sub(r"<paramref\s+name=\"([^\"]+)\"\s*/>", r"\1", text)
    text = re.sub(r"<[^>]+>", "", text)
    text = re.sub(r"\s+", " ", text).strip()
    return text


def first_sentences(text: str, limit=230) -> str:
    if len(text) <= limit:
        return text
    cut = text[:limit]
    dot = max(cut.rfind(". "), cut.rfind("; "))
    return (cut[: dot + 1] if dot > 60 else cut.rstrip() + "…")


def parse_cs(path: Path) -> dict:
    raw = path.read_text(encoding="utf-8", errors="replace")
    code = RX_STRIP.sub(" ", raw)
    ns = RX_NS.search(code)
    types = []
    for m in RX_TYPE.finditer(code):
        mods, kind, name, bases = m.group(1) or "", m.group(2), m.group(3), m.group(4)
        base = ""
        if bases:
            first = re.split(r",(?![^<]*>)", bases)[0].strip()
            base = re.sub(r"<.*", "", first).strip().split(".")[-1]
            if base.startswith("where"):
                base = ""
        types.append({"name": name, "kind": kind, "base": base, "partial": "partial" in mods,
                      "line": code.count("\n", 0, m.start()) + 1})
    summary = ""
    first_type_pos = None
    if types:
        tm = RX_TYPE.search(raw)
        first_type_pos = tm.start() if tm else None
    for m in RX_SUMMARY.finditer(raw):
        if first_type_pos is None or m.start() < first_type_pos + 1:
            summary = clean_doc(m.group(1))
            if summary:
                break
    if not summary:
        for m in RX_SUMMARY.finditer(raw):
            summary = clean_doc(m.group(1))
            if summary:
                break
    low = raw.lower()
    auth = sorted({tag for key, tag in AUTH_HINTS if key in low})
    rpcs = {"Command": [], "ClientRpc": [], "TargetRpc": []}
    for m in RX_RPC.finditer(code):
        if m.group(2) not in rpcs[m.group(1)]:
            rpcs[m.group(1)].append(m.group(2))
    syncvars = sorted(set(RX_SYNCVAR.findall(code)))
    synccoll = sorted({n for _, n in RX_SYNCCOLL.findall(code)})
    publics = []
    for n in RX_PUBLIC.findall(code):
        if n not in publics and not any(n == t["name"] for t in types):
            publics.append(n)
    legs = []
    for a, b in RX_LEG.findall(raw):
        v = a or b
        if v and v not in legs:
            legs.append(v)
    if path.name.startswith("DevTestHook"):
        for v in RX_CASE.findall(raw):
            if v not in legs:
                legs.append(v)
    return {
        "namespace": ns.group(1) if ns else "",
        "types": types,
        "summary": summary,
        "auth_hints": auth,
        "rpc": {k: v for k, v in rpcs.items() if v},
        "server_methods": len(re.findall(r"\[(?:Server|ServerCallback)\]", code)),
        "syncvars": syncvars,
        "sync_collections": synccoll,
        "public": publics[:30],
        "menu": RX_MENU.findall(raw),
        "legs": legs,
        "idents": dict(sorted(Counter(RX_IDENT.findall(code)).items())),
        "lines": raw.count("\n") + 1,
        "bytes": len(raw.encode("utf-8", "replace")),
        "hash": hashlib.sha1(raw.encode("utf-8", "replace")).hexdigest()[:12],
    }


def meta_guid(path: Path) -> str:
    meta = Path(str(path) + ".meta")
    if not meta.exists():
        return ""
    m = re.search(r"^guid:\s*([0-9a-f]{32})", meta.read_text(encoding="utf-8", errors="replace"), re.M)
    return m.group(1) if m else ""


# ---------------------------------------------------------------- Unity YAML (scenes, prefabs)

RX_DOC = re.compile(r"^--- !u!(\d+) &(-?\d+)", re.M)
RX_SCRIPT = re.compile(r"m_Script: \{fileID: \d+, guid: ([0-9a-f]{32})")
RX_GO = re.compile(r"m_GameObject: \{fileID: (-?\d+)\}")
RX_NAME = re.compile(r"^  m_Name: (.*)$", re.M)
RX_SRCPREFAB = re.compile(r"m_SourcePrefab: \{fileID: \d+, guid: ([0-9a-f]{32})")


def parse_unity_yaml(path: Path) -> dict:
    text = path.read_text(encoding="utf-8", errors="replace")
    heads = list(RX_DOC.finditer(text))
    names = {}
    comps = []          # (script guid, gameobject fileID)
    prefabs = {}        # source prefab guid -> count
    for i, h in enumerate(heads):
        body = text[h.end(): heads[i + 1].start() if i + 1 < len(heads) else len(text)]
        cls = h.group(1)
        if cls == "1":
            m = RX_NAME.search(body)
            if m:
                names[h.group(2)] = m.group(1).strip()
        elif cls == "114":
            s = RX_SCRIPT.search(body)
            g = RX_GO.search(body)
            if s:
                comps.append((s.group(1), g.group(1) if g else "0"))
        elif cls == "1001":
            s = RX_SRCPREFAB.search(body)
            if s:
                prefabs[s.group(1)] = prefabs.get(s.group(1), 0) + 1
    scripts = {}
    for guid, go in comps:
        entry = scripts.setdefault(guid, {"count": 0, "objects": []})
        entry["count"] += 1
        nm = names.get(go)
        if nm and nm not in entry["objects"] and len(entry["objects"]) < 6:
            entry["objects"].append(nm)
    return {"scripts": scripts, "prefabs": prefabs}


# ---------------------------------------------------------------- build

def load_cache(full: bool):
    if full or not CACHE.exists():
        return {"version": CACHE_VERSION, "cs": {}, "yaml": {}}
    try:
        c = json.loads(CACHE.read_text(encoding="utf-8"))
        if c.get("version") == CACHE_VERSION:
            return c
    except (OSError, ValueError):
        pass
    return {"version": CACHE_VERSION, "cs": {}, "yaml": {}}


def code_roots():
    roots, vendor = [], []
    for d in sorted(ASSETS.iterdir()):
        if not d.is_dir() or d.name in SKIP_DIRS:
            continue
        has_cs = any(True for _ in walk(d, (".cs",)))
        if not has_cs:
            continue
        (vendor if is_vendor_top(d.name) else roots).append(d)
    return roots, vendor


def asset_files():
    """Project prefabs and scenes: everything outside vendor top folders, plus the build scenes."""
    out = []
    for d in sorted(ASSETS.iterdir()):
        if not d.is_dir() or is_vendor_top(d.name) or d.name in SKIP_DIRS:
            continue
        out.extend(walk(d, (".prefab", ".unity")))
    return out


def build(full=False):
    cache = load_cache(full)
    systems_cfg = json.loads((HERE / "systems.json").read_text(encoding="utf-8"))["systems"]
    for s in systems_cfg:
        s["_rx"] = [re.compile(p) for p in s["patterns"]]
    report = []

    roots, vendor = code_roots()
    report.append("code roots: " + ", ".join(rel(r) for r in roots))
    report.append("vendor roots skipped: " + ", ".join(rel(v) for v in vendor))

    # scripts
    files = {}
    new_cache_cs = {}
    for root in roots:
        for p in walk(root, (".cs",)):
            key = rel(p)
            fk = file_key(p)
            hit = cache["cs"].get(key)
            data = hit["data"] if hit and hit.get("k") == fk else parse_cs(p)
            new_cache_cs[key] = {"k": fk, "data": data}
            node = dict(data)
            node["path"] = key
            node["stem"] = p.stem
            node["guid"] = meta_guid(p)
            files[key] = node
    cache["cs"] = new_cache_cs

    # systems
    sys_of = {}
    unassigned = []
    for key in files:
        sub = key[len("Assets/"):]
        sid = next((s["id"] for s in systems_cfg if any(rx.search(sub) for rx in s["_rx"])), None)
        if sid is None:
            sid = "unassigned"
            unassigned.append(key)
        files[key]["system"] = sid
        sys_of[key] = sid

    # type table
    type_files = {}
    for key, n in files.items():
        for t in n["types"]:
            type_files.setdefault(t["name"], []).append(key)
    # names that are also Mirror/Unity attributes or too short to grep reliably
    generic = {k for k in type_files if len(k) < 3} | {
        "Command", "ClientRpc", "TargetRpc", "Server", "Client", "SyncVar", "ServerCallback", "Header",
        "Tooltip", "Range", "Serializable", "SerializeField", "Test", "Settings", "Item", "State", "Kind"}

    for key, n in files.items():
        own = {t["name"] for t in n["types"]}
        uses_w = {}
        for ident, cnt in n["idents"].items():
            if ident in type_files and ident not in own and ident not in generic:
                uses_w[ident] = cnt
        n["uses"] = sorted(uses_w)
        n["uses_w"] = uses_w
    used_by = {}
    for key, n in files.items():
        for t in n["uses"]:
            for target in type_files[t]:
                used_by.setdefault(target, set()).add(n["stem"])
    tool_systems = {"host-checks", "editor-setup", "tests"}
    stem_system = {n["stem"]: n["system"] for n in files.values()}
    for key, n in files.items():
        users = used_by.get(key, set()) - {n["stem"]}
        n["used_by"] = sorted(u for u in users if stem_system.get(u) not in tool_systems)
        n["used_by_tools"] = sorted(u for u in users if stem_system.get(u) in tool_systems)

    # global rank: aider-style weighted PageRank over the reference graph
    sys.path.insert(0, str(HERE))
    import codeintel
    graph_nodes = [{"path": k, "types": n["types"], "uses_w": n["uses_w"]} for k, n in files.items()]
    ranks = codeintel.pagerank(files.keys(), codeintel.build_graph(graph_nodes))
    for k, n in files.items():
        n["rank"] = round(ranks.get(k, 0.0) * 1000, 4)   # per-mille, rounded for deterministic output
        n["fan_in"] = len(n["used_by"]) + len(n["used_by_tools"])

    # scenes and prefabs
    guid_to_file = {n["guid"]: k for k, n in files.items() if n["guid"]}
    assets = {}
    new_cache_yaml = {}
    for p in asset_files():
        key = rel(p)
        fk = file_key(p)
        hit = cache["yaml"].get(key)
        data = hit["data"] if hit and hit.get("k") == fk else parse_unity_yaml(p)
        new_cache_yaml[key] = {"k": fk, "data": data}
        assets[key] = {"path": key, "kind": "scene" if p.suffix == ".unity" else "prefab",
                       "guid": meta_guid(p), **data}
    cache["yaml"] = new_cache_yaml
    prefab_by_guid = {a["guid"]: k for k, a in assets.items() if a["kind"] == "prefab" and a["guid"]}

    # scripts carried by each prefab, nested prefabs included
    carried = {k: set(a["scripts"]) for k, a in assets.items() if a["kind"] == "prefab"}
    for _ in range(6):
        changed = False
        for k, a in assets.items():
            if a["kind"] != "prefab":
                continue
            for g in a["prefabs"]:
                inner = prefab_by_guid.get(g)
                if inner and inner != k and not carried[inner] <= carried[k]:
                    carried[k] |= carried[inner]
                    changed = True
        if not changed:
            break

    for n in files.values():
        n["on_prefabs"], n["in_scenes"], n["via_prefab_in_scenes"] = [], [], []
    for k, a in sorted(assets.items()):
        if a["kind"] == "prefab":
            for g in sorted(carried[k]):
                f = guid_to_file.get(g)
                if f:
                    files[f]["on_prefabs"].append(k)
        else:
            for g, e in sorted(a["scripts"].items()):
                f = guid_to_file.get(g)
                if f:
                    files[f]["in_scenes"].append({"scene": k, "count": e["count"], "objects": e["objects"]})
            for pg in sorted(a["prefabs"]):
                pk = prefab_by_guid.get(pg)
                if not pk:
                    continue
                for g in carried.get(pk, ()):
                    f = guid_to_file.get(g)
                    if f:
                        files[f]["via_prefab_in_scenes"].append({"scene": k, "prefab": Path(pk).stem})
    for n in files.values():
        seen, out = set(), []
        for e in n["via_prefab_in_scenes"]:
            t = (e["scene"], e["prefab"])
            if t not in seen:
                seen.add(t)
                out.append(e)
        n["via_prefab_in_scenes"] = out

    # docs
    stems = {}
    for key, n in files.items():
        stems.setdefault(n["stem"], set()).add(key)
        for t in n["types"]:
            if len(t["name"]) >= 4 and t["name"] not in generic:
                stems.setdefault(t["name"], set()).add(key)
    names_sorted = sorted(stems, key=len, reverse=True)
    rx_names = re.compile(r"(?<![\w.])(" + "|".join(re.escape(s) for s in names_sorted) + r")(?![\w])")
    heading_index = {}
    for n in files.values():
        n["docs"], n["doc_desc"] = [], ""
    for doc in DOCS:
        dp = REPO / doc
        if not dp.exists():
            report.append(f"NOT ASSESSED: doc {doc} missing")
            continue
        heading = (0, doc)
        per_file = {}
        lines = dp.read_text(encoding="utf-8", errors="replace").splitlines()
        for i, line in enumerate(lines, 1):
            if line.startswith("#"):
                heading = (i, line.lstrip("#").strip())
                heading_index[(doc, slug(heading[1]))] = i
                continue
            if doc == "SYSTEM_MAP.md" and line.startswith("|"):
                cells = [c.strip() for c in line.strip().strip("|").split("|")]
                if len(cells) >= 2:
                    for pth in re.findall(r"`([^`]+\.cs)`", cells[0]):
                        for key in files:
                            if key.endswith("/" + pth.split("/")[-1]) and (pth.startswith("Assets/") and key == pth or key.endswith(pth)):
                                files[key]["doc_desc"] = first_sentences(re.sub(r"`", "", cells[1]), 260)
            for m in rx_names.finditer(line):
                for key in stems[m.group(1)]:
                    lst = per_file.setdefault(key, [])
                    if not lst or lst[-1][0] != heading[0]:
                        lst.append(heading)
        # a heading that names most scripts is an index table, not a description: drop it
        per_heading = {}
        for key, lst in per_file.items():
            for h in lst:
                per_heading[h[0]] = per_heading.get(h[0], 0) + 1
        index_like = {h for h, c in per_heading.items() if c > 80}
        for key, lst in per_file.items():
            lst = [h for h in lst if h[0] not in index_like]
            if not lst:
                continue
            keep = {"SYSTEM_MAP.md": 3, "CURRENT_STATE.md": 2, "TASKS.md": 1}.get(doc, 2)
            picked = lst if len(lst) <= keep else [lst[0]] + lst[-(keep - 1):] if keep > 1 else lst[-1:]
            for h in picked:
                files[key]["docs"].append(f"{doc}:{h[0]} {h[1][:90]}")

    # worklog
    for n in files.values():
        n["worklog"] = []
    wl = REPO / "WORKLOG.md"
    if wl.exists():
        entry = None
        per_file = {}
        for i, line in enumerate(wl.read_text(encoding="utf-8", errors="replace").splitlines(), 1):
            if line.startswith("### "):
                entry = (i, line[4:].strip())
                continue
            if entry is None:
                continue
            for m in rx_names.finditer(line):
                for key in stems[m.group(1)]:
                    lst = per_file.setdefault(key, [])
                    if not lst or lst[-1][0] != entry[0]:
                        lst.append(entry)
        for key, lst in per_file.items():
            files[key]["worklog"] = [f"WORKLOG.md:{e[0]} {e[1][:110]}" for e in lst[-3:]]
    else:
        report.append("NOT ASSESSED: WORKLOG.md missing")

    # git last change per file
    # Stamp = the last commit that touched what the index reads (code roots and map docs), not HEAD,
    # so a commit that only changes .claude/ or WORKLOG.md does not make the index look stale.
    stamp_paths = [rel(r) for r in roots] + DOCS
    head = (git("log", "-1", "--format=%H", "--", *stamp_paths) or "").strip()
    head_date = (git("log", "-1", "--format=%ad", "--date=short", "--", *stamp_paths) or "").strip()
    log = git("log", "--name-only", "--format=@%ad", "--date=short", "--", *[rel(r) for r in roots])
    last = {}
    if log is None:
        report.append("NOT ASSESSED: git log unavailable, no last-changed dates")
    else:
        date = ""
        for line in log.splitlines():
            if line.startswith("@"):
                date = line[1:]
            elif line and line not in last:
                last[line] = date
    for key, n in files.items():
        n["last_changed"] = last.get(key, "")

    # system doc anchors
    systems = []
    for s in systems_cfg + [{"id": "unassigned", "title": "Not matched by any system pattern",
                             "summary": "Add a pattern for these in systems.json.", "docs": []}]:
        docs = []
        for d in s.get("docs", []):
            if "#" in d:
                doc, anchor = d.split("#", 1)
                line = heading_index.get((doc, anchor)) or next(
                    (v for (d2, sl), v in sorted(heading_index.items(), key=lambda kv: kv[1])
                     if d2 == doc and sl.startswith(anchor)), None)
                if line:
                    docs.append(f"{doc}:{line}")
                else:
                    docs.append(d + " (anchor not found)")
                    report.append(f"WARN: system {s['id']} doc anchor not found: {d}")
            else:
                docs.append(d)
        members = sorted(k for k in files if files[k]["system"] == s["id"])
        if s["id"] == "unassigned" and not members:
            continue
        systems.append({"id": s["id"], "title": s["title"], "summary": s["summary"], "docs": docs,
                        "files": members,
                        "networked": sum(1 for k in members if files[k]["rpc"] or files[k]["syncvars"]),
                        "lines": sum(files[k]["lines"] for k in members)})
    if unassigned:
        report.append(f"UNASSIGNED ({len(unassigned)}): " + ", ".join(unassigned))

    return {"head": head, "head_date": head_date, "roots": [rel(r) for r in roots], "files": files,
            "systems": systems, "assets": assets, "guid_to_file": guid_to_file}, cache, report


# ---------------------------------------------------------------- render

def net_line(n):
    parts = []
    r = n["rpc"]
    if r.get("Command"):
        parts.append("Cmd " + ", ".join(r["Command"][:MAX_LIST]))
    if r.get("ClientRpc"):
        parts.append("Rpc " + ", ".join(r["ClientRpc"][:MAX_LIST]))
    if r.get("TargetRpc"):
        parts.append("Target " + ", ".join(r["TargetRpc"][:MAX_LIST]))
    if n["syncvars"]:
        parts.append("SyncVar " + ", ".join(n["syncvars"][:MAX_LIST]))
    if n["sync_collections"]:
        parts.append("Sync* " + ", ".join(n["sync_collections"]))
    if n["server_methods"]:
        parts.append(f"[Server]x{n['server_methods']}")
    return " · ".join(parts)


def types_line(n):
    out = []
    for t in n["types"][:8]:
        s = t["name"]
        extra = [x for x in ((t["kind"] if t["kind"] != "class" else ""), ("partial" if t["partial"] else ""), t["base"]) if x]
        if extra:
            s += " (" + ", ".join(extra) + ")"
        out.append(s)
    if len(n["types"]) > 8:
        out.append(f"+{len(n['types']) - 8} more")
    return ", ".join(out)


def clip(items, k=MAX_LIST):
    items = list(items)
    return ", ".join(items[:k]) + (f" +{len(items) - k}" if len(items) > k else "")


def placed_line(n):
    parts = []
    if n["on_prefabs"]:
        parts.append("prefabs " + clip((Path(p).stem for p in n["on_prefabs"]), 8))
    for s in n["in_scenes"]:
        objs = ", ".join(s["objects"])
        parts.append(f"{Path(s['scene']).stem} x{s['count']}" + (f" ({objs})" if objs else ""))
    via = {}
    for e in n["via_prefab_in_scenes"]:
        via.setdefault(Path(e["scene"]).stem, []).append(e["prefab"])
    for sc, pf in sorted(via.items()):
        parts.append(f"{sc} via {clip(sorted(set(pf)), 5)}")
    return "; ".join(parts)


def purpose(n):
    s = n["summary"] or n["doc_desc"]
    return first_sentences(s) if s else "(no summary comment; read the file header)"


def card(n, short=False):
    lines = [f"### {n['stem']} — `{n['path']}` ({n['lines']} l, ~{n['bytes'] // 4} tok, rank {n['rank']:.1f})", purpose(n)]
    t = types_line(n)
    if t:
        lines.append(f"- types: {t}" + (f" · ns {n['namespace']}" if n["namespace"] else ""))
    if n["auth_hints"]:
        lines.append("- authority: " + ", ".join(n["auth_hints"]))
    nl = net_line(n)
    if nl:
        lines.append("- net: " + nl)
    if n["menu"]:
        lines.append("- menu: " + clip(n["menu"], 6))
    if n["legs"]:
        lines.append("- test legs/scenarios: " + clip(n["legs"], 20))
    if not short:
        if n["uses"]:
            lines.append("- uses: " + clip(n["uses"]))
        if n["used_by"] or n["used_by_tools"]:
            ub = clip(n["used_by"]) if n["used_by"] else "-"
            if n["used_by_tools"]:
                ub += f" · tools/tests: {len(n['used_by_tools'])}"
            lines.append("- used by: " + ub)
    pl = placed_line(n)
    if pl:
        lines.append("- placed: " + pl)
    if n["docs"]:
        lines.append("- docs: " + " | ".join(n["docs"]))
    if n["worklog"]:
        lines.append("- worklog: " + " | ".join(n["worklog"]))
    if n["last_changed"]:
        lines.append(f"- last commit: {n['last_changed']}")
    return "\n".join(lines)


def render(idx):
    out = {}
    files, systems = idx["files"], idx["systems"]
    stamp = f"Index of commit `{idx['head'][:10]}` ({idx['head_date']})."
    root = [
        "# crewout project index — ROOT",
        "",
        stamp + " Generated by `.claude/project-index/build.py`; do not edit by hand.",
        "Check freshness first: `python3 .claude/project-index/kg.py stale`.",
        "",
        "Read order: this file → one `systems/<id>.md` → `kg.py show <Name>` → open only the files a node names.",
        "Query: `kg.py find <words>` · `kg.py bug \"<symptom>\"` · `kg.py usedby <Type>` · `kg.py where <prefab|scene>`.",
        "",
        f"Code roots: {', '.join(idx['roots'])} — {len(files)} scripts, "
        f"{sum(1 for a in idx['assets'].values() if a['kind'] == 'prefab')} project prefabs, "
        f"{sum(1 for a in idx['assets'].values() if a['kind'] == 'scene')} project scenes.",
        "",
        "| System | Scripts | Networked | Lines | What it is |",
        "|---|---|---|---|---|",
    ]
    for s in systems:
        root.append(f"| [`{s['id']}`](systems/{s['id']}.md) {s['title']} | {len(s['files'])} | {s['networked']} | "
                    f"{s['lines']} | {first_sentences(s['summary'], 170)} |")
    root += ["", "## Hotspots (highest PageRank: the scripts most of the code depends on)", ""]
    top = sorted(files.values(), key=lambda n: (-n["rank"], n["path"]))[:20]
    for n in top:
        root.append(f"- `{n['stem']}` ({n['system']}, rank {n['rank']:.1f}, fan-in {n['fan_in']}, ~{n['bytes'] // 4} tok) — "
                    + first_sentences(n["summary"] or n["doc_desc"] or "", 110))
    root += ["", "Token-saving reads: `kg.py map --budget 1200 --focus <words|Script>` (ranked map), "
             "`kg.py outline <Script>` (signatures + line ranges), `kg.py sym <Type.Member>` (one body), "
             "`kg.py refs <Name>` (call sites), `kg.py impact <Script>` (what to retest)."]
    fam = {}
    for n in files.values():
        if "." in n["stem"]:
            fam.setdefault(n["stem"].split(".")[0], []).append(n["stem"])
    root += ["", "## Partial-class families (one type over several files)", ""]
    for k, v in sorted(fam.items(), key=lambda kv: -len(kv[1])):
        if len(v) >= 3:
            root.append(f"- `{k}` ({len(v) + 1} files): " + clip(sorted(x.split('.', 1)[1] for x in v), 24))
    root += ["", "## Scenes", ""]
    for k, a in sorted(idx["assets"].items()):
        if a["kind"] == "scene":
            root.append(f"- `{k}`: {len(a['scripts'])} project script types on scene objects, "
                        f"{sum(a['prefabs'].values())} prefab instances")
    root += ["", "## Big docs (open only the section a node points to)", "",
             "- `SYSTEM_MAP.md` — technical map, written by date; nodes cite `SYSTEM_MAP.md:<line>`.",
             "- `CURRENT_STATE.md` — what is implemented; `TASKS.md` — GDD gaps.",
             "- `WORKLOG.md` — 9k+ lines, append-only; nodes cite the latest entries per script.",
             "- `MAIN_GDD.md` — design (Turkish), read the section for the mechanic only.",
             ""]
    out["ROOT.md"] = "\n".join(root)

    for s in systems:
        body = [f"# {s['title']} (`{s['id']}`)", "", stamp, "", s["summary"], ""]
        if s["docs"]:
            body += ["Docs: " + " · ".join(s["docs"]), ""]
        short = s["id"] in ("host-checks", "editor-setup")
        body.append(f"{len(s['files'])} scripts, {s['networked']} networked, {s['lines']} lines.")
        body.append("")
        for key in s["files"]:
            body.append(card(files[key], short=short))
            body.append("")
        out[f"systems/{s['id']}.md"] = "\n".join(body)

    # assets
    al = ["# Prefabs and scenes → project scripts", "", stamp, ""]
    for k, a in sorted(idx["assets"].items()):
        scripts = sorted({Path(idx["guid_to_file"][g]).stem for g in a["scripts"] if g in idx["guid_to_file"]})
        if not scripts and a["kind"] == "prefab":
            continue
        al.append(f"- `{k}`: " + clip(scripts, 30))
    out["assets.md"] = "\n".join(al) + "\n"

    # machine form
    jl = [json.dumps({"kind": "meta", "head": idx["head"], "head_date": idx["head_date"], "roots": idx["roots"]},
                     sort_keys=True)]
    for s in systems:
        jl.append(json.dumps({"kind": "system", **s}, sort_keys=True))
    for key in sorted(files):
        n = {k: v for k, v in files[key].items() if k not in ("idents", "hash")}
        jl.append(json.dumps({"kind": "script", **n}, sort_keys=True))
    for k, a in sorted(idx["assets"].items()):
        scripts = sorted(idx["guid_to_file"][g] for g in a["scripts"] if g in idx["guid_to_file"])
        if not scripts and not a["prefabs"]:
            continue
        nested = sorted(a["prefabs"])
        jl.append(json.dumps({"kind": a["kind"], "path": k, "guid": a["guid"], "scripts": scripts,
                              "prefab_guids": nested}, sort_keys=True))
    out["nodes.jsonl"] = "\n".join(jl) + "\n"
    return out


def main():
    full = "--full" in sys.argv
    check = "--check" in sys.argv
    idx, cache, report = build(full)
    rendered = render(idx)
    if check:
        diff = [k for k, v in rendered.items() if not (OUT / k).exists() or (OUT / k).read_text(encoding="utf-8") != v]
        stale = [p for p in OUT.rglob("*") if p.is_file() and p.relative_to(OUT).as_posix() not in rendered]
        if diff or stale:
            print("NOT FRESH: index differs in " + ", ".join(diff + [s.name for s in stale]))
            return 1
        print("FRESH: committed index matches the working tree")
        return 0
    if OUT.exists():
        for p in OUT.rglob("*"):
            if p.is_file() and p.relative_to(OUT).as_posix() not in rendered:
                p.unlink()
    for k, v in rendered.items():
        p = OUT / k
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(v, encoding="utf-8", newline="\n")
    CACHE.parent.mkdir(parents=True, exist_ok=True)
    CACHE.write_text(json.dumps(cache), encoding="utf-8")
    for line in report:
        print(line)
    total = sum(len(v.encode("utf-8")) for v in rendered.values())
    print(f"index written: {len(idx['files'])} scripts, {len(idx['systems'])} systems, "
          f"{len(idx['assets'])} prefabs/scenes, {total // 1024} KB in {OUT.relative_to(REPO).as_posix()}/")
    return 0


if __name__ == "__main__":
    sys.exit(main())
