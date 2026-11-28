"""Synthesises the muffled hull-impact sound heard inside the cabin when the submarine hits rock.

Output: ../SFX_Hull_Impact.wav (mono, 44.1 kHz, 16 bit). Layers:
  - a deep body thump (45-70 Hz, pitch dropping, fast attack, ~0.6 s decay);
  - the steel hull ringing (inharmonic low partials 90-260 Hz, slow decay, slight beating);
  - a low-passed scrape/crunch of rock noise (first 0.35 s);
  - a soft creak tail (narrow-band noise around 180 Hz, swelling then fading).
Everything is low-passed hard, because it is heard through the hull and water.
Run: python make_hull_impact.py
"""
import os
import wave
import numpy as np

SR = 44100
DUR = 2.6
rng = np.random.default_rng(7)
t = np.arange(int(SR * DUR)) / SR


def lowpass(x, cutoff):
    # one-pole, run twice (12 dB/oct)
    a = np.exp(-2 * np.pi * cutoff / SR)
    for _ in range(2):
        y = np.empty_like(x)
        acc = 0.0
        for i in range(len(x)):
            acc = (1 - a) * x[i] + a * acc
            y[i] = acc
        x = y
    return x


def bandnoise(center, width, n):
    noise = rng.standard_normal(n)
    spec = np.fft.rfft(noise)
    f = np.fft.rfftfreq(n, 1 / SR)
    spec *= np.exp(-0.5 * ((f - center) / width) ** 2)
    return np.fft.irfft(spec, n)


# body thump
f0 = 42 + 30 * np.exp(-t * 9)
phase = 2 * np.pi * np.cumsum(f0) / SR
thump = np.sin(phase) * np.exp(-t * 6.5) * (1 - np.exp(-t * 400))

# hull ring
ring = np.zeros_like(t)
for f, amp, dec in [(93, 0.55, 2.2), (131, 0.45, 2.8), (178, 0.32, 3.4), (241, 0.22, 4.5), (262, 0.12, 5.0)]:
    ring += amp * np.sin(2 * np.pi * f * t + rng.uniform(0, 6.28)) * np.exp(-t * dec) * (1 + 0.15 * np.sin(2 * np.pi * 1.3 * t))
ring *= (1 - np.exp(-t * 60))

# rock crunch
crunch = rng.standard_normal(len(t)) * np.exp(-t * 11) * (1 - np.exp(-t * 300))
crunch *= 0.6 + 0.4 * (rng.random(len(t)) > 0.97)   # grit
crunch = lowpass(crunch, 520)

# creak tail
creak = bandnoise(185, 25, len(t))
creak /= np.max(np.abs(creak)) + 1e-9
creak *= np.clip((t - 0.25) / 0.4, 0, 1) * np.exp(-np.clip(t - 0.65, 0, None) * 2.4)

mix = 1.0 * thump + 0.55 * ring + 0.9 * crunch + 0.18 * creak
mix = lowpass(mix, 900)
mix *= np.minimum(1, (DUR - t) / 0.3)          # fade out
mix /= np.max(np.abs(mix))
mix *= 0.89                                    # about -1 dBFS peak

out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "SFX_Hull_Impact.wav")
with wave.open(out, "wb") as w:
    w.setnchannels(1)
    w.setsampwidth(2)
    w.setframerate(SR)
    w.writeframes((mix * 32767).astype("<i2").tobytes())
print("wrote", os.path.normpath(out))
