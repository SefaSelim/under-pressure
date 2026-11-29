using System.Collections.Generic;
using UnderPressure.Audio;
using UnityEditor;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Menu Under Pressure/Setup/Cabin Sound (MAIN_GDD › Ses ve ortam): sets the import settings of the recorded PS1
    /// pack in <c>Assets/Audio/PS1</c> (3D one-shots forced to mono, long beds streamed, 22 kHz kept) and writes
    /// <c>Assets/Resources/Audio/UP_CabinSound.asset</c>: the clips, the hull scheduler table (sound-designer spec,
    /// 2026-11-29) and the emitter points measured from the open scene (aft hatch, dorsal hatch, overhead pipes, the
    /// American listening station). Re-running refreshes clips and points and rewrites the hull table.
    /// No scene or prefab is changed.
    /// </summary>
    public static class CabinSoundSetup
    {
        const string Dir = "Assets/Audio/PS1/";
        const string AssetPath = "Assets/Resources/Audio/UP_CabinSound.asset";

        // Played 3D: forced to mono so they sit at one point in the cabin.
        static readonly HashSet<string> Mono = new HashSet<string>
        {
            "hull_bolt_tick", "hull_bolt_tighten", "hull_drip", "hull_groan_low", "hull_hatch_aft_creak",
            "hull_hatch_top_creak", "hull_metal_screech", "hull_pipe_creak", "hull_pipe_knock", "hull_pressure_thud",
            "hull_rivet_pop", "hull_steam_hiss", "hull_steel_strain", "hull_strap_creak", "hull_thermal_contract",
            "hull_thermal_expand", "player_step_remote", "oxy_bottle_hiss", "oxy_bottle_strain", "oxy_gauge_tick",
            "oxy_pump_grab", "oxy_pump_push", "oxy_pump_return", "oxy_release_hiss",
        };
        // Nothing streamed: PackClips levels the beds too (two 1-minute clips, ~5 MB each decompressed).
        static readonly HashSet<string> Streamed = new HashSet<string>();

        [MenuItem("Under Pressure/Setup/Cabin Sound")]
        public static string Run()
        {
            var log = new System.Text.StringBuilder();
            int changed = ApplyImport();
            log.Append("import settings changed on " + changed + " clips; ");

            var cfg = AssetDatabase.LoadAssetAtPath<CabinSoundConfig>(AssetPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<CabinSoundConfig>();
                AssetDatabase.CreateAsset(cfg, AssetPath);
                log.Append("created " + AssetPath + "; ");
            }

            cfg.deepPressure = Clip("Ambience/amb_deep_pressure");
            cfg.waterBed = Clip("Ambience/water_outer_bed");
            cfg.stepOwn = Clip("Player/player_step_own");
            cfg.stepRemote = Clip("Player/player_step_remote");
            cfg.oxyPumpGrab = Clip("Oxygen/oxy_pump_grab");
            cfg.oxyPumpPush = Clip("Oxygen/oxy_pump_push");
            cfg.oxyPumpReturn = Clip("Oxygen/oxy_pump_return");
            cfg.oxyReleaseHiss = Clip("Oxygen/oxy_release_hiss");
            cfg.oxyBottleHiss = Clip("Oxygen/oxy_bottle_hiss");
            cfg.oxyBottleStrain = Clip("Oxygen/oxy_bottle_strain");
            cfg.oxyExplosion = Clip("Oxygen/oxy_explosion");
            cfg.oxyGaugeTick = Clip("Oxygen/oxy_gauge_tick");
            cfg.hull = HullTable();
            cfg.doorOpenCreak = Clip("Hull/hull_hatch_top_creak");
            cfg.doorCloseCreak = Clip("Hull/hull_strap_creak");
            ApplyMix(cfg);
            log.Append(MeasurePoints(cfg));

            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssets();
            int missing = 0;
            foreach (HullSound h in cfg.hull)
                if (h.clip == null) missing++;
            log.Append("hull sounds " + cfg.hull.Length + ", missing clips " + missing);
            Debug.Log("[CabinSoundSetup] " + log);
            return log.ToString();
        }

        /// <summary>
        /// The mix (2026-11-29, after the user found the steps too quiet): every one-shot is levelled by PackClips, so
        /// these volumes are relative loudness. Steps clearly on top of the beds, ticks well under the steps, big hull
        /// sounds and the door creak in between, the beds a felt but low floor.
        /// </summary>
        static void ApplyMix(CabinSoundConfig cfg)
        {
            // Reference: the game's own sounds sit at about -7 / -8 dB (loudest 50 ms): hull impact -6.8, handwheel
            // -8.4, the tutorial voice -8.4. Effective level = loudness target + 20 log10(volume).
            cfg.bedLoudnessDb = -20f;
            cfg.deepPressureVolume = 0.6f;   // ≈ -24 dB: a low floor you feel, under speech
            cfg.waterBedVolume = 0.5f;       // ≈ -26 dB
            cfg.cutDeepLevel = 0.3f;
            cfg.cutWaterLevel = 0.6f;
            cfg.stepLoudnessDb = -8f;
            cfg.walkVolume = 0.76f;          // ≈ -10.4 dB (user: +20 %, 2026-11-29)
            cfg.runVolume = 0.96f;           // ≈ -8.4 dB
            cfg.crouchVolume = 0.42f;        // ≈ -15.5 dB
            cfg.hullLoudnessDb = -10f;       // table volumes: ticks ≈ -18, strains ≈ -16, groans ≈ -14, thud ≈ -12
            cfg.oxyLoudnessDb = -10f;
            cfg.doorLoudnessDb = -10f;
            cfg.doorOpenVolume = 0.75f;      // ≈ -12.5 dB
            cfg.doorCloseVolume = 0.85f;     // ≈ -18 dB (the short creak hits its peak ceiling)
        }

        static AudioClip Clip(string rel) => AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + rel + ".wav");

        static int ApplyImport()
        {
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Dir.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as AudioImporter;
                if (imp == null)
                    continue;
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                AudioImporterSampleSettings s = imp.defaultSampleSettings;
                bool mono = Mono.Contains(name);
                bool stream = Streamed.Contains(name);
                // Decompressed: PackClips reads the samples to level them.
                AudioClipLoadType load = stream ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                bool dirty = imp.forceToMono != mono || s.loadType != load || s.compressionFormat != AudioCompressionFormat.Vorbis
                             || s.sampleRateSetting != AudioSampleRateSetting.PreserveSampleRate || imp.loadInBackground != stream
                             || Mathf.Abs(s.quality - 0.7f) > 0.01f;
                if (!dirty)
                    continue;
                imp.forceToMono = mono;
                imp.loadInBackground = stream;
                s.loadType = load;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
                s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                s.preloadAudioData = !stream;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
                changed++;
            }
            return changed;
        }

        static HullSound H(string id, float iMin, float iMax, float vMin, float vMax, float pMin, float pMax,
                           bool spatial = true, HullAnchor anchor = HullAnchor.Anywhere)
        {
            return new HullSound
            {
                id = id,
                clip = Clip("Hull/" + id),
                interval = new Vector2(iMin, iMax),
                volume = new Vector2(vMin, vMax),
                pitch = new Vector2(pMin, pMax),
                spatial = spatial,
                anchor = anchor,
            };
        }

        // Sound-designer spec (2026-11-29), from Docs/Ses/SES_LISTESI.md § E.
        static HullSound[] HullTable()
        {
            var list = new List<HullSound>();
            HullSound h;

            h = H("hull_bolt_tick", 15, 30, .30f, .45f, .88f, 1.12f); h.calm = true; h.burstChance = .25f; h.burstCount = new Vector2Int(2, 3); h.burstGap = new Vector2(.15f, .45f); list.Add(h);
            h = H("hull_thermal_expand", 8, 20, .25f, .40f, .90f, 1.10f); h.calm = true; h.burstChance = .30f; h.burstCount = new Vector2Int(2, 4); list.Add(h);
            h = H("hull_thermal_contract", 20, 40, .25f, .40f, .92f, 1.08f); h.calm = true; list.Add(h);
            list.Add(H("hull_bolt_tighten", 35, 70, .35f, .55f, .94f, 1.06f));
            list.Add(H("hull_steel_strain", 20, 40, .40f, .60f, .94f, 1.06f));
            list.Add(H("hull_strap_creak", 45, 90, .30f, .45f, .94f, 1.06f, true, HullAnchor.UsDevice));
            list.Add(H("hull_pipe_knock", 40, 90, .40f, .60f, .92f, 1.08f, true, HullAnchor.Pipes));
            list.Add(H("hull_pipe_creak", 50, 100, .35f, .50f, .94f, 1.06f, true, HullAnchor.Pipes));
            list.Add(H("hull_hatch_aft_creak", 70, 140, .40f, .55f, .95f, 1.05f, true, HullAnchor.AftHatch));
            list.Add(H("hull_hatch_top_creak", 90, 160, .35f, .50f, .95f, 1.05f, true, HullAnchor.TopHatch));
            // Drip is AÇIK in the sound list (no visible leak decided): kept, switched off.
            h = H("hull_drip", 15, 40, .20f, .30f, .90f, 1.10f); h.enabled = false; list.Add(h);

            h = H("hull_groan_low", 60, 100, .55f, .75f, .90f, 1.04f); h.big = true; h.maxDistance = 20f; h.priority = 120; list.Add(h);
            h = H("hull_groan_swell", 120, 200, .50f, .70f, .92f, 1.02f, false); h.big = true; h.priority = 120; list.Add(h);
            h = H("hull_distant_boom", 90, 180, .45f, .65f, .88f, 1.00f, false); h.big = true; h.priority = 120; list.Add(h);
            h = H("hull_steam_hiss", 60, 120, .40f, .55f, .94f, 1.06f); h.perRun = new Vector2Int(2, 4); h.earliest = 60f; list.Add(h);
            h = H("hull_pressure_thud", 90, 150, .75f, .90f, .92f, 1.00f); h.big = true; h.minDistance = 3f; h.maxDistance = 25f; h.priority = 100;
            h.perRun = new Vector2Int(2, 3); h.earliest = 60f; list.Add(h);
            h = H("hull_metal_screech", 120, 240, .60f, .80f, .95f, 1.03f); h.big = true; h.maxDistance = 22f; h.priority = 100;
            h.perRun = new Vector2Int(1, 3); h.earliest = 90f; list.Add(h);
            h = H("hull_rivet_pop", 60, 120, .70f, .85f, .94f, 1.06f); h.big = true; h.priority = 110;
            h.perRun = new Vector2Int(1, 2); h.earliest = 240f; list.Add(h);
            return list.ToArray();
        }

        static string MeasurePoints(CabinSoundConfig cfg)
        {
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            if (sub == null)
                return "submarine not in the open scene: default points kept; ";
            Transform s = sub.transform;
            Transform Find(string n)
            {
                foreach (Transform t in sub.GetComponentsInChildren<Transform>(true))
                    if (t.name == n) return t;
                return null;
            }
            var sb = new System.Text.StringBuilder("points:");
            Transform wheel = Find("Aft_Hatch_Handwheel_Pivot");
            if (wheel != null) { cfg.aftHatchPoint = s.InverseTransformPoint(wheel.position) + new Vector3(0f, 0.15f, -0.1f); sb.Append(" aft"); }
            Transform top = Find("Dorsal_Escape_Hatch");
            if (top != null) { cfg.topHatchPoint = s.InverseTransformPoint(top.position) - new Vector3(0f, 0.45f, 0f); sb.Append(" top"); }
            GameObject us = GameObject.Find("ListeningStation");
            if (us != null) { cfg.usDevicePoint = s.InverseTransformPoint(us.transform.position) + new Vector3(0f, 0.35f, 0f); sb.Append(" us"); }
            Transform pipes = Find("Cabin_Overhead_Pipework");
            if (pipes != null)
            {
                Renderer[] rs = pipes.GetComponentsInChildren<Renderer>(true);
                if (rs.Length > 0)
                {
                    Bounds b = rs[0].bounds;
                    foreach (Renderer r in rs) b.Encapsulate(r.bounds);
                    Vector3 lo = s.InverseTransformPoint(b.min), hi = s.InverseTransformPoint(b.max);
                    float y = (lo.y + hi.y) * 0.5f;
                    var pts = new Vector3[4];
                    for (int i = 0; i < 4; i++)
                    {
                        float u = (i + 0.5f) / 4f;
                        pts[i] = new Vector3((i % 2 == 0 ? 0.25f : 0.75f) * (hi.x - lo.x) + lo.x, y, Mathf.Lerp(lo.z, hi.z, u));
                    }
                    cfg.pipePoints = pts;
                    sb.Append(" pipes(y " + y.ToString("F2") + ", z " + lo.z.ToString("F1") + ".." + hi.z.ToString("F1") + ")");
                }
            }
            Transform glass = Find("Forward_Observation_Glass");
            if (glass != null) { cfg.waterBedPoint = s.InverseTransformPoint(glass.position) - new Vector3(0f, 0f, 0.2f); sb.Append(" glass"); }
            return sb + "; ";
        }
    }
}
