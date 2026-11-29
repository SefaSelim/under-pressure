using System.Collections.Generic;
using Mirror;
using UnderPressure.Events;
using UnderPressure.Oxygen;
using UnderPressure.Power;
using UnderPressure.Radio;
using UnderPressure.Torpedo;
using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>One hull stress sound the server picked, played the same way by every peer (sent by
    /// <see cref="SubmarineSystems.SubmarineDrive.RpcHullSound"/>).</summary>
    public struct HullSoundMessage
    {
        public byte index;      // into CabinSoundConfig.hull
        public Vector3 point;   // submarine local space
        public float volume;
        public float pitch;
        public float delay;     // seconds to wait (the beds pull back before a big sound)
    }

    /// <summary>
    /// The tense deep-water ambience inside the submarine (MAIN_GDD › Ses ve ortam): the pressure drone and the muffled
    /// water behind the forward glass always on, and recorded hull stress sounds (bolts, thermal ticks, steel strain,
    /// groans, pipe knocks, hatch creaks, the rare thud, screech and rivet pop) on their own random timers, at points in
    /// the cabin. The density follows the run: calm the first 45 s, denser later and during mandatory events, only short
    /// sounds while the oxygen siren sounds. A power cut drops the beds, leaves a short silence and then one long groan.
    /// Morse and the oxygen siren duck the beds.
    /// </summary>
    /// <remarks>
    /// Both players hear the same hull sound at the same moment from the same spot (user decision 2026-11-29, closes
    /// the sound list's question 9.3): the server runs the scheduler and sends a <see cref="HullSoundMessage"/> to every
    /// client (the host's own client too); clients only play what arrives. Offline (no network) it plays directly.
    /// The beds and their ducking stay local. Made by the local player (<see cref="Ensure"/>), lives in the scene, so a
    /// restart (scene reload) starts it over. Values: <see cref="CabinSoundConfig"/>.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CabinAmbience : MonoBehaviour
    {
        const string SubmarineName = "UnderPressure_Submarine";

        CabinSoundConfig cfg;
        Transform frame;
        AudioSource deep, water;
        readonly List<AudioSource> pool3D = new List<AudioSource>();
        AudioSource flat;

        float elapsed;         // run clock: stops while the tutorial holds the events
        float clock;           // wall clock (queue, power-cut timing)
        float master;          // fade in / out
        float cutLevel = 1f;   // power cut dip on the beds (0..1 relative)
        float duck = 1f;       // eased duck (Morse, siren, pre-big)

        // Scheduler state (server / offline only).
        float[] nextAt;
        int[] left;            // plays left this run (-1 = no limit)
        float lastAt = -99f, lastBigAt = -99f, sirenOffAt = -99f;
        int lastIndex = -1;
        Vector3 lastPoint = new Vector3(999f, 0f, 0f);
        int burstIndex = -1, burstLeft;
        float burstAt;

        // Received sounds waiting for their moment (every peer).
        struct Queued { public float at; public HullSoundMessage msg; }
        readonly List<Queued> queue = new List<Queued>();

        // Power cut sequence.
        bool wasPowered = true;
        float cutGroanAt = -1f;
        bool cutGroanDone = true;

        ShipPower power;
        OxygenStation oxygen;
        RadioAudio radio;
        TorpedoStation torpedo;
        SubmarineSystems.SubmarineDrive drive;
        float nextFind;

        static CabinAmbience current;

        /// <summary>Hull sounds played on this peer since the start (for checks).</summary>
        public int Played { get; private set; }
        public string LastPlayed { get; private set; }

        /// <summary>Makes the cabin ambience once for this scene (called by the local player when it starts).</summary>
        public static CabinAmbience Ensure()
        {
            CabinAmbience a = FindAnyObjectByType<CabinAmbience>();
            if (a != null)
                return a;
            CabinSoundConfig c = CabinSoundConfig.Load();
            if (c == null)
            {
                Debug.LogWarning("[Audio] Resources/" + CabinSoundConfig.ResourcePath + " missing: no cabin ambience.");
                return null;
            }
            var go = new GameObject("CabinAmbience");
            a = go.AddComponent<CabinAmbience>();
            a.Init(c);
            return a;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        void OnEnable() => current = this;

        void OnDisable()
        {
            if (current == this)
                current = null;
        }

        /// <summary>A hull sound from the server; dropped when this peer's ambience is not up (intro, scene reload).</summary>
        public static void OnHullSound(HullSoundMessage m)
        {
            if (current != null)
                current.Receive(m);
        }

        void Init(CabinSoundConfig c)
        {
            cfg = c;
            GameObject sub = GameObject.Find(SubmarineName);
            frame = sub != null ? sub.transform : null;

            deep = MakeSource("Amb_DeepPressure", 0f, 1f, 30f, 10);
            deep.clip = PackClips.Loud(cfg.deepPressure, cfg.bedLoudnessDb);
            water = MakeSource("Amb_WaterBed", cfg.waterBedSpatial, cfg.waterBedMinDistance, cfg.waterBedMaxDistance, 20);
            water.clip = PackClips.Loud(cfg.waterBed, cfg.bedLoudnessDb);
            water.transform.position = ToWorld(cfg.waterBedPoint);
            foreach (AudioSource s in new[] { deep, water })
            {
                s.loop = true;
                s.volume = 0f;
                if (s.clip != null)
                {
                    s.timeSamples = Random.Range(0, s.clip.samples); // never the same opening twice
                    s.Play();
                }
            }

            for (int i = 0; i < 3; i++)
                pool3D.Add(MakeSource("Hull_3D_" + i, 1f, 1.5f, 16f, 150));
            flat = MakeSource("Hull_2D", 0f, 1f, 30f, 120);

            int n = cfg.hull != null ? cfg.hull.Length : 0;
            nextAt = new float[n];
            left = new int[n];
            for (int i = 0; i < n; i++)
            {
                HullSound h = cfg.hull[i];
                left[i] = h.perRun == Vector2Int.zero ? -1 : Random.Range(h.perRun.x, h.perRun.y + 1);
                nextAt[i] = h.calm ? Random.Range(3f, Mathf.Max(4f, h.interval.x)) * cfg.calmMultiplier
                                   : Mathf.Max(cfg.calmSeconds, h.earliest) + Random.Range(0.3f, 1f) * h.interval.x;
            }
        }

        AudioSource MakeSource(string name, float spatial, float min, float max, int priority)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = spatial;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = min;
            s.maxDistance = max;
            s.dopplerLevel = 0f;
            s.priority = priority;
            return s;
        }

        Vector3 ToWorld(Vector3 local) => frame != null ? frame.TransformPoint(local) : local;

        void FindSystems()
        {
            if (Time.unscaledTime < nextFind)
                return;
            nextFind = Time.unscaledTime + 1f;
            if (power == null) power = FindAnyObjectByType<ShipPower>();
            if (oxygen == null) oxygen = FindAnyObjectByType<OxygenStation>();
            if (radio == null) radio = FindAnyObjectByType<RadioAudio>();
            if (torpedo == null) torpedo = FindAnyObjectByType<TorpedoStation>();
        }

        bool Lost => (oxygen != null && oxygen.Exploded) || (torpedo != null && torpedo.Sunk);
        bool SirenOn => oxygen != null && !oxygen.Exploded && oxygen.config != null && oxygen.Pressure >= oxygen.config.alarmYellow;
        bool MorseOn => radio != null && radio.MorseActive;
        bool Powered => power == null || power.IsPowered;
        bool EventRunning => MandatoryEventDirector.AnyRunning || !Powered || (torpedo != null && torpedo.WaveActive);
        /// <summary>This peer picks the hull sounds: the server (host), or a game with no network at all.</summary>
        static bool Decides => NetworkServer.active || !NetworkClient.active;

        void Update()
        {
            if (cfg == null)
                return;
            float dt = Time.deltaTime;
            clock += dt;
            bool held = MandatoryEventDirector.Held; // the tutorial runs its own outage and wire fault
            if (!held)
                elapsed += dt;
            FindSystems();

            bool lost = Lost;
            float goal = lost ? 0f : 1f;
            float rate = lost ? 1f / Mathf.Max(0.05f, cfg.fadeOutSeconds) : 1f / Mathf.Max(0.05f, cfg.fadeInSeconds);
            master = Mathf.MoveTowards(master, goal, rate * dt);

            UpdatePowerCut(dt);
            bool siren = SirenOn;
            if (!siren && sirenOffAt < 0f) sirenOffAt = elapsed;
            if (siren) sirenOffAt = -1f;

            bool bigWaiting = false;
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                if (clock >= queue[i].at)
                {
                    HullSoundMessage m = queue[i].msg;
                    queue.RemoveAt(i);
                    PlayMessage(m);
                }
                else
                    bigWaiting = true;
            }

            float duckGoal = 1f;
            if (MorseOn) duckGoal *= cfg.morseDuck;
            if (siren) duckGoal *= cfg.sirenBedDuck;
            if (bigWaiting) duckGoal *= cfg.bigPreDuck;
            duck += (duckGoal - duck) * (1f - Mathf.Exp(-dt / 0.1f));

            float bed = master * duck;
            if (deep != null) deep.volume = cfg.deepPressureVolume * bed * Mathf.Lerp(cfg.cutDeepLevel, 1f, cutLevel);
            if (water != null) water.volume = cfg.waterBedVolume * bed * Mathf.Lerp(cfg.cutWaterLevel, 1f, cutLevel);

            // While the tutorial holds the events no hull sound plays (it talks over its own outage and wire fault).
            if (Decides && !lost && !held && master > 0.5f)
                Schedule(siren);
        }

        void UpdatePowerCut(float dt)
        {
            // ShipPower plays the same cut on every peer, so the beds dip everywhere; only the decider sends the groan.
            bool powered = Powered;
            if (wasPowered && !powered)
            {
                cutGroanAt = clock + Random.Range(cfg.cutGroanDelay.x, cfg.cutGroanDelay.y);
                cutGroanDone = false;
                burstLeft = 0;
            }
            wasPowered = powered;

            if (!cutGroanDone)
                cutLevel = Mathf.MoveTowards(cutLevel, 0f, dt / Mathf.Max(0.02f, cfg.cutDipSeconds));
            else
                cutLevel = Mathf.MoveTowards(cutLevel, 1f, dt / Mathf.Max(0.1f, cfg.cutRecoverSeconds));

            if (!cutGroanDone && clock >= cutGroanAt)
            {
                cutGroanDone = true;
                if (!Decides || MandatoryEventDirector.Held)
                    return;
                int g = IndexOf(Random.value < 0.5f ? "hull_groan_low" : "hull_groan_swell");
                if (g < 0) g = IndexOf("hull_groan_low");
                if (g >= 0 && master > 0.1f)
                    Emit(g, cfg.cutGroanVolume, Random.Range(cfg.cutGroanPitch.x, cfg.cutGroanPitch.y), Point(cfg.hull[g]), 0f);
            }
        }

        int IndexOf(string id)
        {
            if (cfg.hull == null) return -1;
            for (int i = 0; i < cfg.hull.Length; i++)
                if (cfg.hull[i] != null && cfg.hull[i].id == id && cfg.hull[i].enabled && cfg.hull[i].clip != null)
                    return i;
            return -1;
        }

        float Multiplier()
        {
            if (elapsed < cfg.calmSeconds) return cfg.calmMultiplier * cfg.intervalScale;
            float m = elapsed >= cfg.lateSeconds ? cfg.lateMultiplier : 1f;
            if (EventRunning) m = Mathf.Min(m, cfg.eventMultiplier);
            return m * cfg.intervalScale;
        }

        // ------------------------------------------------------------ deciding (server / offline)

        void Schedule(bool siren)
        {
            if (!cutGroanDone)
                return; // the silence after the lights go

            // The rest of a burst (thermal ticks in a cluster), all from the same spot.
            if (burstLeft > 0)
            {
                if (elapsed >= burstAt)
                {
                    HullSound h = cfg.hull[burstIndex];
                    burstLeft--;
                    burstAt = elapsed + Random.Range(h.burstGap.x, h.burstGap.y);
                    Emit(burstIndex, Random.Range(h.volume.x, h.volume.y) * 0.85f * (siren ? cfg.sirenHullVolume : 1f),
                         Random.Range(h.pitch.x, h.pitch.y), lastPoint, 0f);
                }
                return;
            }

            if (elapsed - lastAt < cfg.minGap || Busy() >= cfg.maxSimultaneous)
                return;

            // The most overdue sound that may play now.
            int pick = -1;
            float most = 0f;
            for (int i = 0; i < nextAt.Length; i++)
            {
                HullSound h = cfg.hull[i];
                if (h == null || !h.enabled || h.clip == null || left[i] == 0 || elapsed < nextAt[i])
                    continue;
                if (!Allowed(h, siren))
                {
                    if (elapsed < cfg.calmSeconds || h.big)
                        continue; // waits for its time
                    nextAt[i] = elapsed + Random.Range(h.interval.x, h.interval.y) * 0.3f; // try again a little later
                    continue;
                }
                if (i == lastIndex && nextAt.Length > 1)
                {
                    nextAt[i] = elapsed + cfg.minGap * 2f; // never the same clip twice in a row
                    continue;
                }
                float over = elapsed - nextAt[i];
                if (pick < 0 || over > most)
                {
                    pick = i;
                    most = over;
                }
            }
            if (pick < 0)
                return;

            HullSound s = cfg.hull[pick];
            nextAt[pick] = elapsed + Random.Range(s.interval.x, s.interval.y) * Multiplier();
            if (left[pick] > 0) left[pick]--;
            lastIndex = pick;
            Vector3 at = Point(s);
            lastPoint = at;
            lastAt = elapsed;
            if (s.big)
            {
                lastBigAt = elapsed;
                lastAt = elapsed + cfg.bigPreDuckSeconds;
            }
            Emit(pick, Random.Range(s.volume.x, s.volume.y) * (siren ? cfg.sirenHullVolume : 1f),
                 Random.Range(s.pitch.x, s.pitch.y), at, s.big ? cfg.bigPreDuckSeconds : 0f);
            if (!s.big && s.burstChance > 0f && Random.value < s.burstChance)
            {
                burstIndex = pick;
                burstLeft = Random.Range(s.burstCount.x, s.burstCount.y + 1) - 1;
                burstAt = elapsed + Random.Range(s.burstGap.x, s.burstGap.y);
            }
        }

        bool Allowed(HullSound h, bool siren)
        {
            if (elapsed < cfg.calmSeconds && !h.calm) return false;
            if (elapsed < h.earliest) return false;
            if (h.big && elapsed - lastBigAt < cfg.bigGap) return false;
            if (siren && (h.big || h.clip.length > cfg.sirenMaxClipSeconds)) return false;
            if (h.big && sirenOffAt >= 0f && elapsed - sirenOffAt < cfg.sirenBigHoldSeconds) return false;
            return true;
        }

        int Busy()
        {
            int n = flat.isPlaying ? 1 : 0;
            foreach (AudioSource s in pool3D)
                if (s.isPlaying) n++;
            return n;
        }

        /// <summary>Sends the pick to every peer (the host's client included), or plays it when there is no network.</summary>
        void Emit(int index, float volume, float pitch, Vector3 localPoint, float delay)
        {
            var m = new HullSoundMessage
            {
                index = (byte)index,
                point = localPoint,
                volume = volume,
                pitch = pitch,
                delay = delay,
            };
            if (NetworkServer.active && drive == null)
                drive = FindAnyObjectByType<SubmarineSystems.SubmarineDrive>();
            if (NetworkServer.active && drive != null && drive.isServer)
                drive.RpcHullSound(m);   // every client, the host's own included
            else
                Receive(m);
        }

        // ------------------------------------------------------------ playing (every peer)

        void Receive(HullSoundMessage m)
        {
            if (cfg == null || cfg.hull == null || m.index >= cfg.hull.Length)
                return;
            if (m.delay > 0f)
                queue.Add(new Queued { at = clock + m.delay, msg = m });
            else
                PlayMessage(m);
        }

        void PlayMessage(HullSoundMessage m)
        {
            HullSound h = cfg.hull[m.index];
            if (h == null || h.clip == null || master <= 0.01f)
                return;
            AudioSource s;
            if (!h.spatial)
                s = flat;
            else
            {
                s = pool3D[0];
                foreach (AudioSource p in pool3D)
                    if (!p.isPlaying) { s = p; break; }
                s.transform.position = ToWorld(m.point);
                s.minDistance = h.minDistance;
                s.maxDistance = h.maxDistance;
            }
            s.priority = h.priority;
            s.pitch = m.pitch;
            s.PlayOneShot(PackClips.Loud(h.clip, cfg.hullLoudnessDb), Mathf.Clamp01(m.volume * master));
            Played++;
            LastPlayed = h.id;
        }

        /// <summary>A point for the sound in submarine local space.</summary>
        Vector3 Point(HullSound h)
        {
            switch (h.anchor)
            {
                case HullAnchor.Pipes:
                    if (cfg.pipePoints != null && cfg.pipePoints.Length > 0)
                        return cfg.pipePoints[Random.Range(0, cfg.pipePoints.Length)];
                    break;
                case HullAnchor.AftHatch: return cfg.aftHatchPoint;
                case HullAnchor.TopHatch: return cfg.topHatchPoint;
                case HullAnchor.UsDevice: return cfg.usDevicePoint;
            }
            // Anywhere in the cabin's shell, never right where the last one was.
            Vector3 p = Vector3.zero;
            for (int k = 0; k < 8; k++)
            {
                p = new Vector3(Random.Range(cfg.cabinMin.x, cfg.cabinMax.x),
                                Random.Range(cfg.cabinMin.y, cfg.cabinMax.y),
                                Random.Range(cfg.cabinMin.z, cfg.cabinMax.z));
                if ((p - lastPoint).sqrMagnitude >= cfg.emitterSpread * cfg.emitterSpread)
                    break;
            }
            return p;
        }
    }
}
