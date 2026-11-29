using System.Collections.Generic;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// The recorded hull sounds on the events that cause them (MAIN_GDD › Sürüş — çarpma, Karşı torpido, Ses ve ortam):
    /// <list type="bullet">
    /// <item>a rock hit: light ones strain the steel and knock the pipes, hard ones land a deep thud, the steel strains
    /// after it and sometimes a rivet pops;</item>
    /// <item>grinding along rock: a metal screech that follows how hard the hull grinds, plus a hit on the first touch;</item>
    /// <item>a torpedo hit: thud, rivet pop, a pressure leak hiss, then the whole hull strains;</item>
    /// <item>sinking: a distant boom, a long groan and a screech.</item>
    /// </list>
    /// Layered over the existing synth impact and torpedo sounds. Heard everywhere in the cabin (the whole hull rings).
    /// </summary>
    /// <remarks>
    /// Local presentation on every peer, driven by what the server already sends: <c>RpcHullImpact</c>, the synced
    /// scrape value and the torpedo station's hull-hit / sunk effects. Clips are the hull table's
    /// (<see cref="CabinSoundConfig.hull"/>), levelled by <see cref="PackClips"/>.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HullFeelAudio : MonoBehaviour
    {
        CabinSoundConfig cfg;
        readonly List<AudioSource> pool = new List<AudioSource>();
        AudioSource grind;
        float grindLevel;
        float scrape, lastScrape;
        float lastHitAt = -9f;
        struct Pending { public float at; public string id; public float vol; public float pitch; }
        readonly List<Pending> pending = new List<Pending>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        /// <summary>Recorded layers played on this peer (for checks).</summary>
        public int Played { get; private set; }

        /// <summary>The one on the submarine (made by <see cref="SubmarineSystems.HullImpactFeel"/>).</summary>
        public static HullFeelAudio Instance { get; private set; }

        void Awake()
        {
            Instance = this;
            cfg = CabinSoundConfig.Load();
            for (int i = 0; i < 5; i++)
                pool.Add(MakeSource("HullFeel_" + i));
            grind = MakeSource("HullFeel_Grind");
            grind.loop = true;
            grind.volume = 0f;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        AudioSource MakeSource(string n)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.dopplerLevel = 0f;
            s.priority = 60;
            return s;
        }

        AudioClip Clip(string id)
        {
            if (cfg == null || cfg.hull == null)
                return null;
            if (clips.TryGetValue(id, out AudioClip c) && c != null)
                return c;
            foreach (HullSound h in cfg.hull)
                if (h != null && h.id == id && h.clip != null)
                {
                    c = PackClips.Loud(h.clip, cfg.hullLoudnessDb);
                    clips[id] = c;
                    return c;
                }
            return null;
        }

        void Layer(string id, float volume, float pitch, float delay = 0f)
        {
            if (delay > 0f)
            {
                pending.Add(new Pending { at = Time.time + delay, id = id, vol = volume, pitch = pitch });
                return;
            }
            AudioClip c = Clip(id);
            if (c == null)
                return;
            AudioSource s = pool[0];
            foreach (AudioSource p in pool)
                if (!p.isPlaying) { s = p; break; }
            s.pitch = pitch;
            s.PlayOneShot(c, Mathf.Clamp01(volume));
            Played++;
        }

        static float J(float p, float j = 0.04f) => p * Random.Range(1f - j, 1f + j);

        /// <summary>A rock hit, <paramref name="strength"/> 0–1.</summary>
        public void Impact(float strength)
        {
            if (cfg == null)
                return;
            strength = Mathf.Clamp01(strength);
            lastHitAt = Time.time;
            float g = cfg.impactVolume;
            if (strength < cfg.impactHeavyFrom)
            {
                Layer("hull_pipe_knock", g * (0.55f + 0.4f * strength), J(1.05f));
                Layer("hull_steel_strain", g * (0.45f + 0.4f * strength), J(1.02f), 0.08f);
                return;
            }
            Layer("hull_pressure_thud", g * (0.65f + 0.35f * strength), J(Mathf.Lerp(1.02f, 0.9f, strength), 0.03f));
            Layer("hull_steel_strain", g * 0.7f, J(0.96f), 0.18f);
            if (strength >= 0.7f && Random.value < cfg.impactRivetChance)
                Layer("hull_rivet_pop", g * 0.8f, J(1f, 0.06f), Random.Range(0.3f, 0.6f));
        }

        /// <summary>How hard the hull grinds along rock this frame, 0–1.</summary>
        public void Scrape(float value) => scrape = Mathf.Clamp01(value);

        /// <summary>A torpedo hit the hull.</summary>
        public void TorpedoHit()
        {
            if (cfg == null)
                return;
            float g = cfg.torpedoHitVolume;
            Layer("hull_pressure_thud", g, J(0.88f, 0.02f));
            Layer("hull_rivet_pop", g * 0.85f, J(1f, 0.05f), 0.22f);
            Layer("hull_steam_hiss", g * 0.7f, J(0.95f), 0.45f);
            Layer("hull_groan_swell", g * 0.75f, J(0.94f, 0.02f), 1.1f);
        }

        /// <summary>The fourth hit: the boat goes down.</summary>
        public void Sink()
        {
            if (cfg == null)
                return;
            float g = cfg.torpedoHitVolume;
            Layer("hull_distant_boom", g, 0.8f);
            Layer("hull_groan_low", g * 0.9f, 0.85f, 0.4f);
            Layer("hull_metal_screech", g * 0.8f, 0.9f, 1.2f);
        }

        void Update()
        {
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (Time.time < pending[i].at)
                    continue;
                Pending p = pending[i];
                pending.RemoveAt(i);
                Layer(p.id, p.vol, p.pitch);
            }
            if (cfg == null)
                return;

            // First touch of the rock while grinding: a hit of its own (the drive only counts a fresh contact).
            if (lastScrape < 0.1f && scrape >= 0.1f && Time.time - lastHitAt > 0.8f)
                Impact(Mathf.Lerp(0.3f, 0.6f, scrape));
            lastScrape = scrape;

            // The grinding screech follows the scrape: up fast, away a little slower.
            float goal = scrape > cfg.grindFrom ? cfg.grindVolume * Mathf.InverseLerp(cfg.grindFrom, 1f, scrape) * 0.7f + cfg.grindVolume * 0.3f : 0f;
            grindLevel = Mathf.MoveTowards(grindLevel, goal, Time.deltaTime * (goal > grindLevel ? 4f : 1.6f));
            if (grindLevel > 0.001f)
            {
                if (!grind.isPlaying)
                {
                    grind.clip = Clip("hull_metal_screech");
                    if (grind.clip != null)
                    {
                        grind.timeSamples = Random.Range(0, grind.clip.samples / 2);
                        grind.Play();
                    }
                }
                grind.pitch = Mathf.Lerp(0.85f, 1.05f, scrape);
                grind.volume = grindLevel;
            }
            else if (grind.isPlaying)
                grind.Stop();
        }
    }
}
