# Runs Codex's unfinished Submariner character build (copied unchanged into codex_up_crew_1128/) inside
# this project, without editing those files: the input/output paths in base.py are swapped in memory only.
#   inputs  (textures, report): Assets/Characters/Submariner/Source~/codex_up_crew_1128
#   outputs (FBX, animations, PNG copies, Source~/Submariner.blend): Assets/Characters/Submariner
# Turan's Assets/Characters/Sailor and the Player prefab are not touched.
# Run: blender -b --factory-startup --python run_codex_build.py
import os, pathlib, traceback

HERE = pathlib.Path(__file__).resolve().parent
CODEX = HERE / "codex_up_crew_1128"
OUT = HERE.parent                       # Assets/Characters/Submariner
(OUT / "Animations").mkdir(parents=True, exist_ok=True)

ORDER = ["base.py", "rig.py", "cloth.py", "gear.py", "head.py", "build.py"]
ORIG_T = "T=pathlib.Path(r'C:/Users/Selim/AppData/Local/Temp/up_crew_1128')"
ORIG_D = "D=T/'Stage/Assets/Characters/Sailor'"

env = {"__name__": "__main__"}
for name in ORDER:
    src = (CODEX / name).read_text(encoding="utf-8-sig")
    if name == "base.py":
        assert ORIG_T in src and ORIG_D in src, "base.py paths changed; refusing to guess"
        src = src.replace(ORIG_T, "T=pathlib.Path(r'%s')" % CODEX.as_posix())
        src = src.replace(ORIG_D, "D=pathlib.Path(r'%s')" % OUT.as_posix())
    print("RUN", name, flush=True)
    try:
        # Codex ran these in an interactive Blender (MCP add-on), where bpy.context.collection is the scene
        # collection. In background mode it can be None, so provide the same context explicitly.
        import bpy
        scene = bpy.context.scene
        with bpy.context.temp_override(scene=scene, view_layer=scene.view_layers[0], collection=scene.collection):
            exec(compile(src, str(CODEX / name), "exec"), env)
    except Exception:
        traceback.print_exc()
        print("FAILED_IN", name, flush=True)
        raise SystemExit(1)
    if name == "base.py":
        # Runtime patch (Codex's files stay unchanged): gear.py's block() passes ONE weight dict for a whole
        # part (e.g. a boot sole cleat), while surface() expects one entry per vertex and asserts on the
        # count. Expand a single dict to every vertex, which is what the caller means.
        _surface = env["surface"]
        def surface(name, verts, faces, mat, weights, _orig=_surface):
            verts = list(verts)
            if isinstance(weights, dict):
                weights = [weights] * len(verts)
            return _orig(name, verts, faces, mat, weights)
        env["surface"] = surface
# Post-fix (Codex's files unchanged): build.py exports the Idle/Walk FBXs with the ARMATURE only. Unity then
# collapses the single armature root into the file root (Sailor@Idle > Hips, root rotated -90 deg X), while the
# model is Character_01 > CrewRig > Hips. The clips copy the model's avatar, so the different hierarchy made
# Humanoid root motion land ~336 m below the floor. Re-export both clips with the skin selected too, so the
# animation files have exactly the model's hierarchy. Same export settings as build.py's fbx().
import bpy
scene = bpy.context.scene
with bpy.context.temp_override(scene=scene, view_layer=scene.view_layers[0], collection=scene.collection):
    for clip_name, file_name in [("Idle", "Idle"), ("Walk", "Walking")]:
        act = env["acts"][clip_name]
        env["bind"](act)
        scene.frame_start = int(act.frame_range[0]); scene.frame_end = int(act.frame_range[1])
        scene.frame_set(scene.frame_start)
        env["choose"]([env["skin"], env["ARM"]])
        env["fbx"](env["D"] / "Animations" / ("Sailor@" + file_name + ".fbx"), True)
        print("REEXPORTED", clip_name, "with skin", flush=True)
print("REPORT", (CODEX / "blender_report.json").read_text() if (CODEX / "blender_report.json").exists() else "none", flush=True)
