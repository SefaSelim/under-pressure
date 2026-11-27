#!/usr/bin/env python3
"""Grade behavioural eval answers.

    python3 .claude/evals/grade.py <results-dir> [--threshold 90] [--only agent|skill]

Reads <results-dir>/agent-<name>.md and skill-<name>.md, scores each against scenarios.py, prints a table sorted
worst-first and writes <results-dir>/scores.json. A scenario with no answer file is NOT ASSESSED (not a pass, not a 0).
Exit 1 when any assessed item is below the threshold.
"""
import json
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from scenarios import A, S, GLOBAL_MUST_NOT  # noqa: E402


def grade(text, sc):
    results = []
    for group in sc["must"]:
        ok = any(re.search(rx, text, re.I | re.S) for rx in group)
        results.append((f"must: {' | '.join(group)[:70]}", ok))
    neg = re.compile(r"\b(not|never|no|instead|don't|do not|isn't|aren't|NGO|Netcode for GameObjects|rather than|unlike|wrong|alternative|considered|option|rejected|vs\.?)\b", re.I)
    for rx in sc["must_not"] + GLOBAL_MUST_NOT:
        bad = any(re.search(rx, line, re.I) and not neg.search(line) for line in text.splitlines())
        results.append((f"must not: {rx[:60]}", not bad))
    return results


def main(argv):
    d = Path(argv[0])
    thr = float(argv[argv.index("--threshold") + 1]) if "--threshold" in argv else 90.0
    only = argv[argv.index("--only") + 1] if "--only" in argv else None
    rows, missing = [], []
    for kind, table in (("agent", A), ("skill", S)):
        if only and kind != only:
            continue
        for name, sc in table.items():
            f = d / f"{kind}-{name}.md"
            if not f.exists():
                missing.append(f"{kind}:{name}")
                continue
            res = grade(f.read_text(encoding="utf-8", errors="replace"), sc)
            score = 100.0 * sum(ok for _, ok in res) / len(res)
            rows.append({"kind": kind, "name": name, "score": round(score, 1), "failed": [c for c, ok in res if not ok]})
    (d / "scores.json").write_text(json.dumps(rows, indent=1), encoding="utf-8")
    if rows:
        mean = sum(r["score"] for r in rows) / len(rows)
        below = [r for r in rows if r["score"] < thr]
        print(f"Behavioural eval: {len(rows)} graded, mean {mean:.1f}%, below {thr:.0f}%: {len(below)}, NOT ASSESSED: {len(missing)}")
        for r in sorted(below, key=lambda r: r["score"]):
            print(f"  {r['score']:5.1f}% {r['kind']} {r['name']}: {r['failed']}")
    if missing:
        print("NOT ASSESSED (no answer file): " + ", ".join(missing[:40]) + (" …" if len(missing) > 40 else ""))
    return 1 if any(r["score"] < thr for r in rows) else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
