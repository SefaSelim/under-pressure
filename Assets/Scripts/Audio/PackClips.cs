using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// Evens out the recorded PS1 pack (MAIN_GDD › Ses ve ortam): the clips came at very different levels (the steps
    /// peak at −24 dBFS, the thermal ticks at −0.4), so every one-shot is brought to the same perceived loudness once,
    /// when it is first played, and the volumes in <see cref="CabinSoundConfig"/> then work as a real mix table.
    /// Loudness = RMS of the loudest 50 ms window (what the ear hears as "how loud the hit is"), with a peak ceiling so
    /// a sharp transient never clips.
    /// </summary>
    /// <remarks>
    /// Needs the clip's samples (import Load Type Decompress On Load; *Under Pressure/Setup/Cabin Sound* sets it).
    /// A clip whose samples cannot be read is played as it is. Copies are cached per clip and rebuilt after Unity
    /// destroys them (leaving Play Mode).
    /// </remarks>
    public static class PackClips
    {
        const float Window = 0.05f;
        const float PeakCeiling = 0.97f;
        const float MaxGain = 24f;

        static readonly Dictionary<(AudioClip, int), AudioClip> cache = new Dictionary<(AudioClip, int), AudioClip>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cache.Clear();

        /// <summary>
        /// <paramref name="clip"/> brought to <paramref name="targetDb"/> (dBFS RMS of its loudest 50 ms); the same clip
        /// when <paramref name="targetDb"/> is 0 or above, or its samples cannot be read.
        /// </summary>
        public static AudioClip Loud(AudioClip clip, float targetDb)
        {
            if (clip == null || targetDb >= 0f)
                return clip;
            var key = (clip, Mathf.RoundToInt(targetDb * 10f));
            if (cache.TryGetValue(key, out AudioClip done) && done != null)
                return done;

            if (clip.loadState != AudioDataLoadState.Loaded)
            {
                clip.LoadAudioData();
                if (clip.loadState != AudioDataLoadState.Loaded)
                    return clip; // still loading: as recorded this time, levelled next time
            }
            int ch = clip.channels;
            var data = new float[clip.samples * ch];
            if (!clip.GetData(data, 0))
            {
                cache[key] = clip;
                return clip;
            }

            float peak = 0f;
            foreach (float x in data) peak = Mathf.Max(peak, Mathf.Abs(x));
            int win = Mathf.Max(1, Mathf.RoundToInt(clip.frequency * Window)) * ch;
            double loudest = 0;
            for (int i = 0; i < data.Length; i += win / 2)
            {
                double sum = 0;
                int n = Mathf.Min(win, data.Length - i);
                for (int k = 0; k < n; k++) sum += data[i + k] * data[i + k];
                if (n > 0) loudest = System.Math.Max(loudest, sum / n);
            }
            float rms = Mathf.Sqrt((float)loudest);
            if (rms < 1e-5f || peak < 1e-5f)
            {
                cache[key] = clip;
                return clip;
            }
            float gain = Mathf.Pow(10f, targetDb / 20f) / rms;
            gain = Mathf.Min(gain, PeakCeiling / peak, MaxGain);
            if (Mathf.Abs(gain - 1f) < 0.05f)
            {
                cache[key] = clip;
                return clip;
            }
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
            AudioClip result = AudioClip.Create(clip.name + "_lvl", clip.samples, ch, clip.frequency, false);
            result.SetData(data, 0);
            cache[key] = result;
            return result;
        }
    }
}
