# Applies Codex's adapt_setup.py (kept unchanged in codex_up_crew_1128/) to THIS project's
# Assets/Scripts/Editor/UnderPressureSetup.cs instead of the Stage copy it was written for, then points
# the setup's character folder at Assets/Characters/Submariner (Turan's Assets/Characters/Sailor stays as is).
# Run from anywhere: python apply_codex_setup_patch.py
import pathlib

HERE = pathlib.Path(__file__).resolve().parent
PROJECT = HERE.parents[3]                      # .../under-pressure
TARGET = PROJECT / "Assets/Scripts/Editor/UnderPressureSetup.cs"
CODEX = HERE / "codex_up_crew_1128/adapt_setup.py"

src = CODEX.read_text(encoding="utf-8")
orig_target = "p=Path(__file__).parent/'Stage/Assets/Scripts/Editor/UnderPressureSetup.cs'"
assert orig_target in src, "adapt_setup.py changed; refusing to guess"
src = src.replace(orig_target, "p=Path(r'%s')" % TARGET.as_posix())
exec(compile(src, str(CODEX), "exec"), {"__name__": "__main__", "__file__": str(CODEX)})

s = TARGET.read_text(encoding="utf-8")
old = 'const string Folder = "Assets/Characters/Sailor";'
assert s.count(old) == 1
s = s.replace(old, 'const string Folder = "Assets/Characters/Submariner";   // Codex\'s submariner (was Sailor)')
TARGET.write_text(s, encoding="utf-8")
print("patched", TARGET)
