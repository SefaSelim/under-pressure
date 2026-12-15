using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// Muffles every sound of the game on this computer (MAIN_GDD › Hidrofon: while the headset is on, the crew's voices,
    /// the ship, the alarms and the music come through dull) except the sources given as exempt (the headset's own).
    /// A low-pass filter is put on each playing source; sources made later are caught by a sweep twice a second. Turning
    /// it off opens the filters again and removes the ones it added; filters that were there before get their own cutoff
    /// back. Purely local. The shared mixer is not touched.
    /// </summary>
    public sealed class AudioMuffle : MonoBehaviour
    {
        const float MuffledHz = 650f, OpenHz = 22000f, SweepSeconds = 0.5f, RampSeconds = 0.35f;

        sealed class Entry
        {
            public AudioLowPassFilter filter;
            public bool added;
            public float ownCutoff;
        }

        static AudioMuffle instance;
        readonly Dictionary<AudioSource, Entry> entries = new Dictionary<AudioSource, Entry>();
        readonly HashSet<AudioSource> exempt = new HashSet<AudioSource>();
        [System.NonSerialized] bool on;
        [System.NonSerialized] float amount;   // 0 open .. 1 muffled
        [System.NonSerialized] float nextSweep;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        /// <summary>Muffles (or opens) the game's sound; <paramref name="keepClear"/> stay untouched.</summary>
        public static void Set(bool muffled, params AudioSource[] keepClear)
        {
            if (instance == null)
            {
                if (!muffled)
                    return;
                var go = new GameObject("AudioMuffle");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<AudioMuffle>();
            }
            instance.on = muffled;
            instance.exempt.Clear();
            if (keepClear != null)
                foreach (AudioSource s in keepClear)
                    if (s != null)
                        instance.exempt.Add(s);
            instance.nextSweep = 0f;
        }

        void Update()
        {
            if (on && Time.unscaledTime >= nextSweep)
            {
                nextSweep = Time.unscaledTime + SweepSeconds;
                Sweep();
            }
            amount = Mathf.MoveTowards(amount, on ? 1f : 0f, Time.unscaledDeltaTime / RampSeconds);
            // perceptual ramp: move the cutoff on a log scale
            float hz = Mathf.Exp(Mathf.Lerp(Mathf.Log(OpenHz), Mathf.Log(MuffledHz), amount));
            List<AudioSource> gone = null;
            foreach (KeyValuePair<AudioSource, Entry> kv in entries)
            {
                if (kv.Key == null || kv.Value.filter == null)
                {
                    (gone ??= new List<AudioSource>()).Add(kv.Key);
                    continue;
                }
                kv.Value.filter.cutoffFrequency = Mathf.Min(hz, kv.Value.ownCutoff);
            }
            if (gone != null)
                foreach (AudioSource s in gone)
                    entries.Remove(s);
            if (!on && amount <= 0f)
                Release();
        }

        void Sweep()
        {
            foreach (AudioSource s in FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude))
            {
                if (exempt.Contains(s) || entries.ContainsKey(s))
                    continue;
                var e = new Entry { filter = s.GetComponent<AudioLowPassFilter>() };
                e.added = e.filter == null;
                if (e.added)
                {
                    e.filter = s.gameObject.AddComponent<AudioLowPassFilter>();
                    e.filter.lowpassResonanceQ = 1f;
                    e.ownCutoff = OpenHz;
                }
                else
                    e.ownCutoff = e.filter.cutoffFrequency;
                entries[s] = e;
            }
            // a source that became exempt after it was muffled is let go at once
            foreach (AudioSource s in exempt)
                if (s != null && entries.TryGetValue(s, out Entry e))
                {
                    Undo(e);
                    entries.Remove(s);
                }
        }

        static void Undo(Entry e)
        {
            if (e.filter == null)
                return;
            if (e.added) Destroy(e.filter);
            else e.filter.cutoffFrequency = e.ownCutoff;
        }

        void Release()
        {
            foreach (Entry e in entries.Values)
                Undo(e);
            entries.Clear();
            instance = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }
}
