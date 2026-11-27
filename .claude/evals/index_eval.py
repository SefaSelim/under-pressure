#!/usr/bin/env python3
"""Retrieval accuracy of the project index: does `kg.py find` put the right script in the top K?

    python3 .claude/evals/index_eval.py [--k 5]

Each query is a phrase a developer would type, with the script(s) that answer it (any one counts). Reports hit@1,
hit@3, hit@K and MRR, plus the misses. Exit 1 if hit@K < 90 %.
"""
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
KG = ROOT / ".claude" / "project-index" / "kg.py"

QUERIES = [
    ("who steers the ship wheel", ["ShipHelm", "ShipHelmInteraction"]),
    ("fish bucket keeps caught fish", ["FishBucket"]),
    ("fishing strike bar zones stars", ["FishingBarView", "FishingSettings", "FishingRod.Fishing"]),
    ("ship floats on waves and sinks", ["Buoyancy"]),
    ("holes in the hull water comes in", ["ShipHullDamage", "HullFloodSounds"]),
    ("player health downed revive cpr", ["NetworkPlayerController.Health", "ReviveInteraction", "PlayerHealthPresenter"]),
    ("skeleton enemy attacks nearest player", ["SkeletonEnemy"]),
    ("ghost ship event rises", ["GhostShipEvent", "GhostShipVisual"]),
    ("pirate ship comes alongside to board", ["PirateShipEvent.Approach", "PirateShipEvent", "BoardingPlanks"]),
    ("localization lookup by key language", ["Loc"]),
    ("steam lobby friends join room", ["SteamJoinPanel", "SteamLobby"]),
    ("network manager late join spawn", ["SolarkNetworkManager"]),
    ("enemy count scales with number of players", ["PlayerScaling"]),
    ("which way is up on the planet gravity", ["PlanetFrame"]),
    ("anchor dropped raised capstan", ["ShipAnchor", "CapstanInteraction", "AnchorChain"]),
    ("sails wind drive the ship", ["ShipSails", "SeaWind"]),
    ("cooking pot meal satiety", ["CookingPot"]),
    ("cutting board slicing", ["CuttingBoard", "MeshSlicer"]),
    ("hold pose item offset in hand grip bone", ["HeldPose"]),
    ("hand frame fingers thumb rest pose", ["HandFrame"]),
    ("great sword blow timing clock", ["HeavyBlowClock"]),
    ("pistol fires where crosshair points reload", ["NetworkPlayerController.Pistol"]),
    ("okey table tiles", ["OkeyTable", "Tile"]),
    ("card table hidden hand", ["TableGameHost", "CardTableHost"]),
    ("dev test hook command line scenarios", ["DevTestHook"]),
    ("world host check legs play mode", ["WorldHostCheck"]),
    ("item belt slots tool", ["ToolSlot", "BeltPlacement"]),
    ("storage crate", ["StorageCrate"]),
    ("treasure map", ["TreasureMapItem", "TreasureMapPanel"]),
    ("main menu in the world camera", ["MainMenuUI", "MenuCameraDirector"]),
]


def run(q):
    out = subprocess.run([sys.executable, str(KG), "find", q], capture_output=True, text=True).stdout
    stems = []
    for line in out.splitlines():
        parts = line.split()
        if len(parts) >= 2 and parts[1].endswith(".cs"):
            stems.append(Path(parts[1]).stem)
    return stems


def main(argv):
    k = int(argv[argv.index("--k") + 1]) if "--k" in argv else 5
    h1 = h3 = hk = 0
    mrr = 0.0
    misses = []
    for q, want in QUERIES:
        got = run(q)
        rank = next((i for i, s in enumerate(got) if s in want), None)
        if rank is not None:
            mrr += 1 / (rank + 1)
            h1 += rank < 1
            h3 += rank < 3
            hk += rank < k
        if rank is None or rank >= k:
            misses.append(f"{q!r}: want {want}, got {got[:k]}")
    n = len(QUERIES)
    print(f"Index retrieval: {n} queries, hit@1 {100*h1/n:.0f}%, hit@3 {100*h3/n:.0f}%, hit@{k} {100*hk/n:.0f}%, MRR {mrr/n:.2f}")
    for m in misses:
        print("  miss " + m)
    return 0 if hk / n >= 0.9 else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
