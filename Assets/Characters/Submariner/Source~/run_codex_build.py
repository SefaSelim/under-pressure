"""Build the submarine crew character from an empty Blender session.

blender -b --factory-startup --python run_codex_build.py
"""
from pathlib import Path

import bpy

source = Path(__file__).resolve().parent
inputs = source / "codex_up_crew_1128"
destination = source.parent
(destination / "Animations").mkdir(exist_ok=True)
scripts = ("base", "rig", "cloth", "gear", "head", "gear_upgrade", "panels", "photo_trim", "bake", "build")
environment = {"__name__": "__main__", "INPUTS": inputs, "DESTINATION": destination}
scene = bpy.context.scene
with bpy.context.temp_override(scene=scene, view_layer=scene.view_layers[0], collection=scene.collection):
    for name in scripts:
        script = inputs / (name + ".py")
        exec(compile(script.read_text(encoding="utf-8-sig"), str(script), "exec"), environment)
