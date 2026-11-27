"""Code-intelligence helpers for the crewout project index (standard library only).

Ideas taken from public token-saving tools and adapted to a Unity C# repo:
  * aider repo map (Aider-AI/aider, aider/repomap.py): a definition/reference graph ranked with personalized
    PageRank, edge weights boosted for long camelCase identifiers and for the files in focus, damped for very
    common names and by sqrt(reference count); the map is cut to a token budget with a binary search.
  * Serena (oraios/serena): symbol-level reads — an overview of a file's symbols, one symbol's body by line range,
    referencing symbols — so an agent reads 30 lines instead of 600.
  * codebase-memory-mcp (DeusData): BM25 full-text search with a camelCase/snake_case-aware tokenizer, fan-in
    hotspots, and test impact (which tests touch what a change reaches).
  * repomix --compress: signatures without bodies.
"""
import math
import re
from collections import Counter, defaultdict

# --------------------------------------------------------------------------- tokens

STOP = {"the", "a", "an", "and", "or", "of", "to", "in", "on", "at", "is", "it", "when", "after", "before",
        "with", "for", "not", "does", "doesnt", "dont", "no", "from", "by", "be", "are", "was", "this", "that",
        "bug", "issue", "broken", "wrong", "player", "players", "get", "set", "new", "var", "can", "has", "its",
        "into", "out", "one", "only", "each", "every", "same", "than", "then", "there", "they", "what", "which",
        "who", "why", "how", "all", "any", "but", "if", "so", "as", "we", "our", "you", "your"}


def split_ident(word):
    """CamelCase / snake_case aware split: 'NetworkPlayerController' -> network, player, controller."""
    parts = []
    for chunk in re.split(r"[_\-\s.]+", word):
        parts += re.findall(r"[A-Z]+(?=[A-Z][a-z])|[A-Z]?[a-z]+|[A-Z]+|\d+", chunk)
    return [p.lower() for p in parts if p]


def stem(w):
    for suf in ("ing", "ed", "es", "s"):
        if w.endswith(suf) and len(w) - len(suf) >= 4:
            return w[: -len(suf)]
    return w


def tokens(text):
    out = []
    for w in re.findall(r"[A-Za-z][A-Za-z0-9_]*", text or ""):
        whole = w.lower()
        if len(whole) > 2 and whole not in STOP:
            out.append(stem(whole))
        for p in split_ident(w):
            if len(p) > 2 and p not in STOP and p != whole:
                out.append(stem(p))
    return out


def estimate_tokens(text_or_len):
    n = text_or_len if isinstance(text_or_len, int) else len(text_or_len)
    return max(1, n // 4)


# --------------------------------------------------------------------------- BM25F

class BM25:
    """BM25 over weighted fields (BM25F-style: field term frequencies are weighted before saturation)."""

    def __init__(self, docs, fields, k1=1.2, b=0.75):
        # docs: list of dict field -> text ; fields: dict field -> weight
        self.fields, self.k1, self.b = fields, k1, b
        self.tf, self.len = [], []
        df = Counter()
        for d in docs:
            tf = Counter()
            length = 0
            for f, w in fields.items():
                toks = tokens(d.get(f, ""))
                length += len(toks) * w
                for t in toks:
                    tf[t] += w
            self.tf.append(tf)
            self.len.append(length)
            df.update(tf.keys())
        self.n = len(docs)
        self.avg = (sum(self.len) / self.n) if self.n else 1
        self.idf = {t: math.log(1 + (self.n - c + 0.5) / (c + 0.5)) for t, c in df.items()}

    def score(self, query_terms):
        scores = []
        q = [t for t in query_terms if t in self.idf]
        for i, tf in enumerate(self.tf):
            s, matched = 0.0, 0
            for t in q:
                f = tf.get(t, 0)
                if not f:
                    continue
                matched += 1
                s += self.idf[t] * f * (self.k1 + 1) / (f + self.k1 * (1 - self.b + self.b * self.len[i] / self.avg))
            if s and q:
                s *= (matched / len(set(q))) ** 2   # prefer documents that cover the whole query
            scores.append(s)
        return scores


# --------------------------------------------------------------------------- PageRank (aider weighting)

def edge_weight(ident, count, n_definers, focus_idents=(), from_focus=False):
    mul = 1.0
    if ident in focus_idents:
        mul *= 10
    if len(ident) >= 8 and any(c.isupper() for c in ident) and any(c.islower() for c in ident):
        mul *= 10
    if ident.startswith("_"):
        mul *= 0.1
    if n_definers > 5:
        mul *= 0.1
    if from_focus:
        mul *= 50
    return mul * math.sqrt(count)


def pagerank(nodes, edges, personalization=None, damping=0.85, iters=60, tol=1e-9):
    """edges: dict src -> dict dst -> weight. Returns dict node -> rank (sums to 1)."""
    nodes = list(nodes)
    n = len(nodes)
    if not n:
        return {}
    if personalization:
        tot = sum(personalization.values()) or 1
        p = {k: personalization.get(k, 0) / tot for k in nodes}
    else:
        p = {k: 1 / n for k in nodes}
    out_w = {s: sum(d.values()) for s, d in edges.items()}
    r = dict(p)
    for _ in range(iters):
        nr = {k: (1 - damping) * p[k] for k in nodes}
        dangling = sum(r[k] for k in nodes if not out_w.get(k))
        for k in nodes:
            nr[k] += damping * dangling * p[k]
        for s, dsts in edges.items():
            if not out_w.get(s):
                continue
            share = damping * r[s] / out_w[s]
            for d, w in dsts.items():
                nr[d] += share * w
        diff = sum(abs(nr[k] - r[k]) for k in nodes)
        r = nr
        if diff < tol:
            break
    return r


def build_graph(scripts, focus_paths=(), focus_idents=()):
    """scripts: nodes with 'path', 'types', 'uses_w'. Edges referencer -> definer (aider direction)."""
    definers = defaultdict(list)
    for n in scripts:
        for t in n["types"]:
            definers[t["name"]].append(n["path"])
    edges = defaultdict(lambda: defaultdict(float))
    for n in scripts:
        src = n["path"]
        for ident, cnt in (n.get("uses_w") or {}).items():
            ds = definers.get(ident, ())
            for d in ds:
                if d == src:
                    continue
                edges[src][d] += edge_weight(ident, cnt, len(ds), focus_idents, src in focus_paths)
    for ident, ds in definers.items():  # small self-edge for definitions nobody references (aider)
        for d in ds:
            if not edges.get(d):
                edges[d][d] += 0.1
    return edges


# --------------------------------------------------------------------------- C# outline (Serena-like, live)

RX_STRIP_KEEP_LINES = re.compile(r"//[^\n]*|/\*[\s\S]*?\*/|@\"(?:[^\"]|\"\")*\"|\"(?:\\.|[^\"\\\n])*\"|'(?:\\.|[^'\\\n])'")
RX_MEMBER = re.compile(
    r"^[ \t]*(?P<attrs>(?:\[[^\]\n]*\][ \t]*\n?[ \t]*)*)"
    r"(?P<mods>(?:(?:public|private|protected|internal|static|virtual|override|abstract|sealed|async|readonly|new|extern|unsafe|partial|const|event)\s+)*)"
    r"(?P<sig>(?:(?P<kind>class|struct|interface|enum|record)\s+(?P<tname>\w+)[^{;\n]*)"
    r"|(?:(?:(?P<rtype>[A-Za-z_][\w<>\[\],.?]*(?:\s*\([^)]*\))?)\s+)?(?P<mname>~?[A-Za-z_]\w*)\s*(?:<[^>(]*>)?\s*\((?P<params>[^)]*)\)[^{;=\n]*)"
    r"|(?:[A-Za-z_][\w<>\[\],.?]*\s+(?P<pname>\w+)\s*(?=\{|=>)))",
    re.M)
KEYWORDS = {"if", "for", "foreach", "while", "switch", "catch", "using", "return", "lock", "fixed", "else", "new", "when", "throw", "nameof", "typeof", "sizeof", "default"}


def _blank(text):
    return RX_STRIP_KEEP_LINES.sub(lambda m: re.sub(r"[^\n]", " ", m.group(0)), text)


def _block_end(code, start):
    """Index after the matching close brace of the first '{' at/after start, or the ';' for expression bodies."""
    i = start
    n = len(code)
    while i < n and code[i] not in "{;=":
        i += 1
    if i >= n:
        return n
    if code[i] == ";":
        return i + 1
    if code[i] == "=":
        if i + 1 < n and code[i + 1] == ">":
            j = code.find(";", i)
            return n if j < 0 else j + 1
        j = code.find(";", i)
        return n if j < 0 else j + 1
    depth = 0
    while i < n:
        c = code[i]
        if c == "{":
            depth += 1
        elif c == "}":
            depth -= 1
            if depth == 0:
                return i + 1
        i += 1
    return n


def outline(text):
    """List of symbols: dict(name, kind, line_start, line_end, sig, attrs, depth)."""
    code = _blank(text)
    line_of = lambda pos: code.count("\n", 0, pos) + 1
    syms = []
    for m in RX_MEMBER.finditer(code):
        name = m.group("tname") or m.group("mname") or m.group("pname")
        if not name or name in KEYWORDS:
            continue
        kind = m.group("kind") or ("method" if m.group("mname") else "property")
        if kind == "method":
            rtype = m.group("rtype")
            if rtype is None and not (m.group("mods") or "").strip():
                continue            # a call statement, not a declaration (constructors carry modifiers)
            head = rtype.split("(")[0].strip() if rtype else ""
            if rtype and (head in KEYWORDS or head in ("await", "else", "return", "yield", "var", "do", "try", "case")):
                continue
        sig_start = m.start("sig")
        end = _block_end(code, m.end("sig"))
        sig = re.sub(r"\s+", " ", text[sig_start:m.end("sig")]).strip()
        attrs = re.sub(r"\s+", " ", (m.group("attrs") or "")).strip()
        mods = (m.group("mods") or "").strip()
        syms.append({"name": name, "kind": kind, "line_start": line_of(m.start()), "line_end": line_of(end - 1),
                     "sig": (mods + " " + sig).strip()[:160], "attrs": attrs[:80]})
    # fields (one line, with optional attributes): public/serialized only, to keep the outline short
    for m in re.finditer(r"^[ \t]*(\[[^\]\n]*\][ \t]*)*(public|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*([\w<>\[\],.?]+)\s+(\w+)\s*(=[^;\n]*)?;", code, re.M):
        syms.append({"name": m.group(4), "kind": "field", "line_start": line_of(m.start()), "line_end": line_of(m.end()),
                     "sig": re.sub(r"\s+", " ", text[m.start(2):m.end()]).strip()[:120], "attrs": (m.group(1) or "").strip()[:60]})
    for m in re.finditer(r"^[ \t]*\[(SyncVar|SerializeField)[^\]\n]*\][ \t\n]*(?:private\s+|protected\s+|internal\s+)?(?:readonly\s+)?([\w<>\[\],.?]+)\s+(\w+)\s*(=[^;\n]*)?;", code, re.M):
        syms.append({"name": m.group(3), "kind": "field", "line_start": line_of(m.start()), "line_end": line_of(m.end()),
                     "sig": re.sub(r"\s+", " ", text[m.start():m.end()]).strip()[:120], "attrs": m.group(1)})
    syms.sort(key=lambda s: (s["line_start"], -s["line_end"]))
    # nesting depth by containment
    stack = []
    for s in syms:
        while stack and s["line_start"] > stack[-1]["line_end"]:
            stack.pop()
        s["depth"] = len(stack)
        if s["kind"] in ("class", "struct", "interface", "enum", "record"):
            stack.append(s)
    seen, out = set(), []
    for s in syms:
        key = (s["name"], s["line_start"])
        if key not in seen:
            seen.add(key)
            out.append(s)
    return out


def find_refs(text, ident):
    """Line numbers where ident appears as a whole word in code (comments and strings removed)."""
    code = _blank(text)
    rx = re.compile(r"(?<![\w])" + re.escape(ident) + r"(?![\w])")
    lines = []
    for i, line in enumerate(code.split("\n"), 1):
        if rx.search(line):
            lines.append(i)
    return lines
