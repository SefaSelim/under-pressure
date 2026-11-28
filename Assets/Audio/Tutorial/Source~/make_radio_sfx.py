"""Synthesises the tutorial radio's sound effects (mono 44.1 kHz 16-bit) into ../:
  SFX_Radio_Static.wav  - 4 s seamless loop of band-limited radio hiss with slow flutter (under the voice)
  SFX_Radio_Click.wav   - the press-to-talk click and a short squelch burst before a line
  SFX_Radio_Cutoff.wav  - the jammed signal breaking up: crackles, a warbling tone, then dead air (the ending)
Run: python make_radio_sfx.py
"""
import os, wave
import numpy as np

SR = 44100
rng = np.random.default_rng(1128)
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")


def bandpass(x, lo, hi):
    spec = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1 / SR)
    spec *= ((f > lo) & (f < hi)).astype(float) * 0.9 + 0.1 * np.exp(-((f - (lo + hi) / 2) / hi) ** 2)
    return np.fft.irfft(spec, len(x))


def save(name, x, peak=0.8):
    x = x / (np.max(np.abs(x)) + 1e-9) * peak
    with wave.open(os.path.join(OUT, name), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes((np.clip(x, -1, 1) * 32767).astype("<i2").tobytes())
    print("wrote", name)


# Static loop: hiss with a slow flutter; FFT filtering of a whole-period signal loops seamlessly.
n = SR * 4
t = np.arange(n) / SR
hiss = bandpass(rng.standard_normal(n), 300, 3400)
flutter = 0.75 + 0.25 * np.sin(2 * np.pi * 0.5 * t) * np.sin(2 * np.pi * 0.25 * t + 1)
crackle = (rng.random(n) > 0.9993) * rng.standard_normal(n) * 6
crackle = bandpass(crackle, 800, 5000)
save("SFX_Radio_Static.wav", hiss * flutter + crackle, 0.5)

# Click: a sharp key click and 0.18 s of squelch.
n = int(SR * 0.3)
t = np.arange(n) / SR
click = np.zeros(n); click[:int(SR * 0.004)] = np.hanning(int(SR * 0.004)) * 1.0
squelch = bandpass(rng.standard_normal(n), 500, 4000) * np.exp(-t * 14) * (t > 0.01)
save("SFX_Radio_Click.wav", click + squelch * 0.6, 0.7)

# Cutoff: 2.2 s of breaking signal (crackles, a warbling jammer tone, bursts of hiss), then silence.
n = int(SR * 2.6)
t = np.arange(n) / SR
env = np.clip(1 - (t - 1.9) / 0.3, 0, 1)
hiss = bandpass(rng.standard_normal(n), 300, 4500) * (0.4 + 0.6 * (np.sin(2 * np.pi * 7 * t) > 0.3))
jam = np.sin(2 * np.pi * (900 + 400 * np.sin(2 * np.pi * 11 * t)) * t) * 0.35 * np.clip((t - 0.4) / 0.5, 0, 1)
pops = (rng.random(n) > 0.997) * rng.standard_normal(n) * 8
x = (hiss + jam + bandpass(pops, 600, 6000)) * env
save("SFX_Radio_Cutoff.wav", x, 0.75)
