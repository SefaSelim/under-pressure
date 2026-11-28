# Handwheel sounds (2026-11-29): the aft hatch's steel handwheel being turned (a loopable grinding creak with
# stick-slip ratchet ticks) and a short ratchet tick for the small volume wheels. Synthesised, no samples.
# Run: python make_handwheel.py  (numpy). Writes next to this folder's parent (Assets/Audio/Submarine/).
import wave
from pathlib import Path

import numpy as np

SR = 44100
OUT = Path(__file__).resolve().parent.parent
rng = np.random.default_rng(1129)


def write(name, x):
    x = x / max(1e-9, np.max(np.abs(x))) * 0.89
    data = (x * 32767).astype(np.int16)
    with wave.open(str(OUT / name), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(data.tobytes())
    print("wrote", OUT / name, len(x) / SR, "s")


def lowpass(x, cut):
    a = np.exp(-2 * np.pi * cut / SR)
    y = np.zeros_like(x)
    acc = 0.0
    for i, v in enumerate(x):
        acc = (1 - a) * v + a * acc
        y[i] = acc
    return y


def resonator(x, f, q):
    """Two-pole band resonance (a steel part ringing)."""
    r = np.exp(-np.pi * f / (q * SR))
    c = 2 * r * np.cos(2 * np.pi * f / SR)
    y = np.zeros_like(x)
    y1 = y2 = 0.0
    for i, v in enumerate(x):
        y0 = v + c * y1 - r * r * y2
        y[i] = y0
        y2, y1 = y1, y0
    return y


def tick(length=0.09, f=(1850, 3100, 5200), amp=1.0):
    n = int(SR * length)
    t = np.arange(n) / SR
    burst = rng.standard_normal(n) * np.exp(-t * 900)
    ring = sum(resonator(burst, fi, 30 + 10 * k) * (0.6 ** k) for k, fi in enumerate(f))
    return amp * (ring / np.max(np.abs(ring)) + 0.4 * burst)


# ---- turning loop: 1.6 s, loops cleanly (crossfaded ends)
L = 1.6
n = int(SR * L)
t = np.arange(n) / SR
grind = lowpass(rng.standard_normal(n), 900) * 0.6 + lowpass(rng.standard_normal(n), 2600) * 0.25
# Friction pulses (stick-slip) a few times per second, slowly wavering.
rate = 7.0 + 1.5 * np.sin(2 * np.pi * t / L)
phase = np.cumsum(rate) / SR
pulse = (0.5 + 0.5 * np.cos(2 * np.pi * phase)) ** 6
creak = resonator(grind * (0.35 + 0.9 * pulse), 310, 18) * 0.5 + resonator(grind * pulse, 740, 25) * 0.35
body = resonator(lowpass(rng.standard_normal(n), 220), 95, 6) * 0.4
loop = creak + body + grind * 0.15
# Ratchet ticks on a few of the pulses.
for k, ts in enumerate(np.arange(0.11, L - 0.1, 0.2)):
    tk = tick(0.07, (1600 + 90 * (k % 3), 2900, 4700), 0.55)
    i = int(ts * SR)
    loop[i:i + len(tk)] += tk[: n - i] * np.max(np.abs(loop)) * 0.5
# Seamless loop: crossfade the last 0.15 s into the start.
xf = int(0.15 * SR)
ramp = np.linspace(0, 1, xf)
loop[:xf] = loop[:xf] * ramp + loop[-xf:] * (1 - ramp)
loop = loop[:-xf]
write("SFX_Handwheel_Turn.wav", loop)

# ---- small ratchet tick (volume wheels): one dry click
write("SFX_Handwheel_Tick.wav", tick(0.08, (2300, 3900, 6100), 1.0))

# ---- end clunk (the hatch wheel reaches its stop)
m = int(SR * 0.5)
tt = np.arange(m) / SR
hit = rng.standard_normal(m) * np.exp(-tt * 60)
clunk = resonator(hit, 140, 9) * 0.8 + resonator(hit, 520, 22) * 0.4 + resonator(hit, 1900, 40) * 0.15
clunk *= np.exp(-tt * 7)
write("SFX_Handwheel_Stop.wav", clunk)
