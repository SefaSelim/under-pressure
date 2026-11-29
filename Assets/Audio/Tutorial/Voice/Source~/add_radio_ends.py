# Gives the new tutorial lines (TOR, DUM, EXT, INV) the same radio key-up / key-down burst as the earlier recordings
# (user, 2026-11-29: the new files start and end on bare silence). The burst is cut from the earlier lines themselves
# (first and last 0.30 s of TUT_F2, TUT_O1, TUT_R1, used in turn), the new speech is trimmed of its silent lead-in and
# tail, levelled to -16 LUFS like the others, and the three are joined with short crossfades at 44.1 kHz mono.
# The untouched originals are kept in new_lines_original/ next to this script.
# Run from the project root:  python "Assets/Audio/Tutorial/Voice/Source~/add_radio_ends.py" <ffmpeg.exe>
import shutil
import subprocess
import sys
import wave
from pathlib import Path

import numpy as np

FF = sys.argv[1]
VOICE = Path("Assets/Audio/Tutorial/Voice")
KEEP = VOICE / "Source~" / "new_lines_original"
NEW = ["TOR_00", "TOR_01", "TOR_02", "TOR_03", "DUM_00", "DUM_01", "EXT_00", "INV_00"]
DONORS = ["TUT_F2", "TUT_O1", "TUT_R1"]
SR = 44100
END = 0.30      # seconds of burst + static taken from each end of a donor
FADE = 0.015    # crossfade at each join, seconds
PAD = 0.04      # silence kept around the speech after trimming, seconds


def decode(path, extra=""):
    cmd = [FF, "-hide_banner", "-loglevel", "error", "-i", str(path)]
    if extra:
        cmd += ["-af", extra]
    cmd += ["-ac", "1", "-ar", str(SR), "-f", "f32le", "-"]
    return np.frombuffer(subprocess.run(cmd, capture_output=True, check=True).stdout, np.float32).astype(np.float64)


def write(path, x):
    x = np.clip(x, -1, 1)
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((x * 32767).astype(np.int16).tobytes())


def trim(x):
    win = int(SR * 0.01)
    n = len(x) // win
    rms = np.sqrt((x[: n * win].reshape(n, win) ** 2).mean(1))
    thr = rms.max() * 0.03
    loud = np.where(rms > thr)[0]
    a = max(0, loud[0] * win - int(PAD * SR))
    b = min(len(x), (loud[-1] + 1) * win + int(PAD * SR))
    return x[a:b]


def join(parts):
    f = int(FADE * SR)
    out = parts[0]
    for p in parts[1:]:
        ramp = np.linspace(0, 1, f)
        mix = out[-f:] * (1 - ramp) + p[:f] * ramp
        out = np.concatenate([out[:-f], mix, p[f:]])
    return out


KEEP.mkdir(parents=True, exist_ok=True)
for i, name in enumerate(NEW):
    src = VOICE / f"{name}.wav"
    keep = KEEP / f"{name}.wav"
    if not keep.exists():
        shutil.copy2(src, keep)      # first run only: never overwrite the true original
    speech = trim(decode(keep, "loudnorm=I=-16:TP=-1.5:LRA=11"))
    donor = decode(VOICE / f"{DONORS[i % len(DONORS)]}.wav")
    head, tail = donor[: int(END * SR)], donor[-int(END * SR):]
    out = join([head, speech, tail])
    write(src, out)
    print(f"{name}: {len(speech) / SR:.2f} s speech + bursts from {DONORS[i % len(DONORS)]} -> {len(out) / SR:.2f} s")
