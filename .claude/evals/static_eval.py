#!/usr/bin/env python3
"""Static evaluation of every agent and skill against crewout's rules (deterministic, no model calls).

    python3 .claude/evals/static_eval.py            # table + failures, exit 1 if any item < threshold
    python3 .claude/evals/static_eval.py --json     # machine-readable scores
    python3 .claude/evals/static_eval.py --threshold 95

Each item gets a score = passed checks / applicable checks (%). The set of items is derived from the folders, so a new
agent or skill is evaluated automatically. Checks that cannot run for an item are left out of its denominator and listed
as NOT ASSESSED.
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
AG = ROOT / ".claude" / "agents"
SK = ROOT / ".claude" / "skills"
NOT_USED = re.compile(r"^(godot|ue-|unreal)")
NEG = re.compile(r"\b(Godot|Unreal|NGO|not|never|no|don't|do not|instead|crewout|mirror|obsolete|deprecated|was|renamed|NOT|avoid|unless|only if|rather than|replaces?)\b", re.I)

# lines that would be wrong advice for this project unless the same line negates/qualifies them
FORBIDDEN = [
    ("recommends Netcode for GameObjects", re.compile(r"Netcode for GameObjects|NetworkVariable<|\[ServerRpc\]|NetworkObject\b")),
    ("prefers UI Toolkit for runtime UI", re.compile(r"[Pp]refer UI Toolkit|UI Toolkit is recommended for new")),
    ("uses Rigidbody.velocity / drag", re.compile(r"\brb\.velocity\b|\.velocity\s*=|\bRigidbody\.drag\b")),
    ("recommends FindObjectOfType", re.compile(r"\bFindObjectOfType\s*[<(]")),
    ("lowercase docs/engine-reference path", re.compile(r"(?<![A-Za-z0-9_./-])docs/(engine-reference|architecture)")),
    ("promises host migration", re.compile(r"host migration", re.I)),
    ("says uGUI/Particle System deprecated", re.compile(r"(UGUI|uGUI|Particle System)[^.\n]{0,30}\bdeprecated", re.I)),
]
PLACEHOLDER = re.compile(r"[<>\[\]{}*|]|\.\.\.|NNNN|XXX")
# Paths a skill or agent CREATES (outputs) or that exist only on request, so their absence is not a broken reference.
# Kept as a list because "output vs input" is not mechanically derivable from prose (skill-authoring rule 5);
# extend it when a new skill writes a new artifact.
GENERATED_ON_DEMAND = re.compile(
    r"^(Docs/architecture/|\.claude/settings(\.local)?\.json$|\.claude/agent-memory|\.claude/docs/templates/patch-notes-template\.md$"
    r"|Docs/engine-reference/(godot|unreal)/|\.claude/CLAUDE\.md$)")


def frontmatter(text):
    m = re.match(r"---\n(.*?)\n---\n", text, re.S)
    return (m.group(1), text[m.end():]) if m else ("", text)


def fm_field(fm, key):
    m = re.search(r"^" + key + r":\s*(.*)$", fm, re.M)
    return m.group(1).strip().strip('"') if m else None


def forbidden_hits(body):
    hits = []
    for i, line in enumerate(body.splitlines(), 1):
        if line.lstrip().startswith(">"):
            continue  # crewout override/banner lines are allowed to name the wrong thing
        for label, rx in FORBIDDEN:
            if rx.search(line) and not NEG.search(line):
                hits.append(f"{label} (line {i}: {line.strip()[:80]})")
    return hits


def missing_paths(body, own_dir):
    bad = []
    for ref in set(re.findall(r"`((?:\.claude|Docs)/[^`\s]+)`", body)):
        ref = ref.rstrip(".,:;)")
        if PLACEHOLDER.search(ref) or GENERATED_ON_DEMAND.search(ref):
            continue
        if not (ROOT / ref).exists():
            bad.append(ref)
    for ref in set(re.findall(r"`(references/[^`\s]+|scripts/[^`\s]+)`", body)):
        ref = ref.rstrip(".,:;)")
        if not PLACEHOLDER.search(ref) and own_dir and not (own_dir / ref).exists():
            bad.append(ref)
    return bad


AGENTS = {p.stem for p in AG.glob("*.md")}
SKILLS = {p.parent.name for p in SK.glob("*/SKILL.md")}


def eval_agent(p):
    text = p.read_text(encoding="utf-8")
    fm, body = frontmatter(text)
    name = p.stem
    checks, notes = {}, []
    checks["frontmatter name matches file"] = fm_field(fm, "name") == name
    desc = fm_field(fm, "description") or ""
    checks["description 20-450 chars"] = 20 <= len(desc) <= 450
    checks["tools declared"] = fm_field(fm, "tools") is not None
    if NOT_USED.search(name):
        checks["marked not used in crewout"] = "Not used in crewout" in body[:800]
    else:
        checks["crewout banner"] = "crewout-baseline.md" in body[:900]
        checks["In crewout section"] = "## In crewout" in body or "## How you work" in body
        checks["Craft section with sources"] = "## Craft (researched" in body and ("research/agents/" in body or "Sources" in body)
        fh = forbidden_hits(body)
        checks["no project-wrong advice"] = not fh
        notes += fh
    sk = fm_field(fm, "skills")
    if sk:
        listed = [x.strip() for x in re.sub(r"[\[\]]", "", sk).split(",") if x.strip()]
        checks["skills field is a YAML list"] = sk.startswith("[") and sk.endswith("]")
        missing = [x for x in listed if x not in SKILLS]
        checks["preloaded skills exist"] = not missing
        notes += [f"missing skill {m}" for m in missing]
    mp = missing_paths(body, None)
    checks["referenced paths exist"] = not mp
    notes += [f"missing path {m}" for m in mp]
    return checks, notes


def eval_skill(p):
    text = p.read_text(encoding="utf-8")
    fm, body = frontmatter(text)
    name = p.parent.name
    checks, notes = {}, []
    checks["frontmatter name matches folder"] = fm_field(fm, "name") == name
    desc = fm_field(fm, "description") or ""
    checks["description says what and when (>= 40 chars)"] = len(desc) >= 40
    checks["crewout override block"] = "crewout override" in body[:1500]
    fh = forbidden_hits(body)
    checks["no project-wrong advice"] = not fh
    notes += fh
    if re.search(r"\b(PASS|FAIL|verdict|APPROVED|READY)\b", body):
        checks["gating verdict has NOT ASSESSED"] = "NOT ASSESSED" in body or "NOT ASSESSED" in text
    agents_named = set(re.findall(r'subagent_type[:=]\s*"?([a-z][a-z0-9-]+)', body))
    if agents_named:
        bad = sorted(a for a in agents_named if a not in AGENTS)
        checks["spawned agents exist"] = not bad
        notes += [f"unknown agent {b}" for b in bad]
    mp = missing_paths(body, p.parent)
    checks["referenced paths exist"] = not mp
    notes += [f"missing path {m}" for m in mp]
    return checks, notes


def main(argv):
    thr = float(argv[argv.index("--threshold") + 1]) if "--threshold" in argv else 95.0
    rows = []
    for p in sorted(AG.glob("*.md")):
        c, n = eval_agent(p)
        rows.append(("agent", p.stem, c, n))
    for p in sorted(SK.glob("*/SKILL.md")):
        c, n = eval_skill(p)
        rows.append(("skill", p.parent.name, c, n))
    out = []
    for kind, name, c, n in rows:
        score = 100.0 * sum(c.values()) / len(c) if c else 0.0
        out.append({"kind": kind, "name": name, "score": round(score, 1),
                    "failed": [k for k, v in c.items() if not v], "notes": n})
    if "--json" in argv:
        print(json.dumps(out, indent=1))
    else:
        below = [o for o in out if o["score"] < thr]
        avg = sum(o["score"] for o in out) / len(out)
        print(f"Static eval: {len(out)} items ({sum(1 for o in out if o['kind']=='agent')} agents, "
              f"{sum(1 for o in out if o['kind']=='skill')} skills), mean {avg:.1f}%, below {thr:.0f}%: {len(below)}")
        for o in sorted(below, key=lambda o: o["score"]):
            print(f"  {o['score']:5.1f}% {o['kind']} {o['name']}: failed {o['failed']}")
            for note in o["notes"][:6]:
                print(f"         - {note}")
    return 1 if any(o["score"] < thr for o in out) else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
