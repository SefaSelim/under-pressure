using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.Power
{
    /// <summary>
    /// The submarine's interior electric light (MAIN_GDD › Sigorta kutusu): one 0–1 power level drives the cabin lamps,
    /// the glowing fixture diffusers and the ambient light. The power cut, the return and the wrong-fuse sputter are
    /// shaped sequences on that level, so the lights flicker like a real failing circuit instead of switching.
    /// </summary>
    /// <remarks>
    /// Local presentation only: every peer plays the same sequence when the station tells it to (the server decides the
    /// event). What goes dark was decided by an audit of the scene (2026-11-28): the four warm cabin spots, the three
    /// overhead diffusers, the aft door lamp and the ambient. The water light through the forward glass, the fuse panel's
    /// own small light, the helm cabinet light, the station screens and lamps stay on.
    /// Later, the red emergency light listens to <see cref="PowerLevelChanged"/> / <see cref="IsPowered"/>.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ShipPower : MonoBehaviour
    {
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public PowerFuseConfig config;

        [Tooltip("Root searched for the names below (the submarine instance in the scene).")]
        public string rootName = "UnderPressure_Submarine";
        public string[] lightNames = { "Practical_Down_A", "Practical_Down_B", "Practical_Down_C", "Aft_Deck_Fill" };
        public string[] emissiveNames = { "Fixture_00_Diffuser", "Fixture_01_Diffuser", "Fixture_02_Diffuser", "Aft_Lamp_Opal_Globe" };

        [Tooltip("Lights that only dim in the outage (to PowerFuseConfig.outageSeaLight): the sea light through the glass and " +
                 "the boat's outside floodlights, searched in the whole scene.")]
        public string[] seaLightNames = { "Bow_Water_Skylight", "Searchlight_Port", "Searchlight_Starboard", "Bow_Wide_Fill" };
        public string[] seaEmissiveNames = { "Light_Reflector", "Light_Reflector.001" };

        [Tooltip("Roots of unlit scene texts (chalk chart, dial numbers) that darken in the outage (to outageTextLevel).")]
        public string[] textRootNames = { "Morse_Chalk_Chart", "Radio_Dial_Right_Labels" };

        /// <summary>Current light level, 0 (dark) … 1 (full); may overshoot slightly while the power catches.</summary>
        public float Level { get; private set; } = 1f;

        /// <summary>0–1: how violently the level is jumping right now (drives the crackle sound).</summary>
        public float Instability { get; private set; }

        /// <summary>True when the power is on (the target state, not the flicker in between).</summary>
        public bool IsPowered { get; private set; } = true;

        /// <summary>Fires every frame the level changes (future red emergency light, sound).</summary>
        public event Action<float> PowerLevelChanged;

        /// <summary>The power state changed (true = on).</summary>
        public event Action<bool> PoweredChanged;

        enum Seq { None, Cut, Restore, Sputter, Jolt }

        struct Key
        {
            public float t, v;
            public bool step;   // hold the previous value until t (a hard electrical jump) instead of blending to it
            public Key(float t, float v, bool step = false) { this.t = t; this.v = v; this.step = step; }
        }

        readonly List<Light> lights = new List<Light>();
        readonly List<float> lightBase = new List<float>();
        readonly List<bool> lightWasEnabled = new List<bool>();
        readonly List<Renderer> emissives = new List<Renderer>();
        readonly List<Color> emissiveBase = new List<Color>();
        readonly List<float> lightFloor = new List<float>();     // brightness kept at power 0 (0 = off, sea light > 0)
        readonly List<float> emissiveFloor = new List<float>();
        readonly List<TMP_Text> texts = new List<TMP_Text>();
        readonly List<Color> textBase = new List<Color>();
        MaterialPropertyBlock block;
        Color ambSky, ambEquator, ambGround, ambFlat;
        float ambIntensity;
        bool captured;

        Seq seq;
        float seqTime, seqLength;
        Key[] keys = new Key[0];
        float lastApplied = -1f;
        float prevLevel = 1f;
        System.Random rng = new System.Random(Environment.TickCount);

        void Start() => Capture();

        void Capture()
        {
            if (captured)
                return;
            captured = true;
            block = new MaterialPropertyBlock();
            GameObject root = GameObject.Find(rootName);
            // The model inside the prefab has the same name as the scene instance: search from the scene root, where the
            // cabin lights live.
            Transform searchRoot = root != null ? root.transform.root : null;
            var lightSet = new HashSet<string>(lightNames);
            var seaSet = new HashSet<string>(seaLightNames);
            var emisSet = new HashSet<string>(emissiveNames);
            var seaEmisSet = new HashSet<string>(seaEmissiveNames);
            // Lights are searched in the whole scene: the outside floodlights live under their own scene root.
            foreach (Light l in FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                bool cabin = lightSet.Contains(l.name), sea = seaSet.Contains(l.name);
                if (!cabin && !sea)
                    continue;
                lights.Add(l);
                lightBase.Add(l.intensity);
                lightWasEnabled.Add(l.enabled);
                lightFloor.Add(cabin ? 0f : -1f); // -1: the sea level from the config, read when applied
            }
            foreach (Renderer r in FindRenderers(searchRoot))
            {
                bool cabin = emisSet.Contains(r.name), sea = seaEmisSet.Contains(r.name);
                if ((!cabin && !sea) || r.sharedMaterial == null || !r.sharedMaterial.HasProperty(EmissionId))
                    continue;
                emissives.Add(r);
                emissiveBase.Add(r.sharedMaterial.GetColor(EmissionId));
                emissiveFloor.Add(cabin ? 0f : -1f);
            }
            foreach (string rootText in textRootNames)
            {
                GameObject tr = GameObject.Find(rootText);
                if (tr == null)
                    continue;
                foreach (TMP_Text t in tr.GetComponentsInChildren<TMP_Text>(true))
                {
                    texts.Add(t);
                    textBase.Add(t.color);
                }
            }
            ambSky = RenderSettings.ambientSkyColor;
            ambEquator = RenderSettings.ambientEquatorColor;
            ambGround = RenderSettings.ambientGroundColor;
            ambFlat = RenderSettings.ambientLight;
            ambIntensity = RenderSettings.ambientIntensity;
            int expectLights = lightNames.Length + seaLightNames.Length, expectEmis = emissiveNames.Length + seaEmissiveNames.Length;
            if (lights.Count != expectLights || emissives.Count != expectEmis)
                Debug.LogWarning($"[Power] found {lights.Count}/{expectLights} lights and {emissives.Count}/{expectEmis} " +
                                 $"glowing fixtures; {texts.Count} scene texts dim with the power.", this);
        }

        static IEnumerable<Light> FindLights(Transform root) =>
            root != null ? root.GetComponentsInChildren<Light>(true) : FindObjectsByType<Light>();

        static IEnumerable<Renderer> FindRenderers(Transform root) =>
            root != null ? root.GetComponentsInChildren<Renderer>(true) : FindObjectsByType<Renderer>();

        // ------------------------------------------------------------ commands from the station

        /// <summary>Jumps straight to a state with no sequence (late join, start).</summary>
        public void SetImmediate(bool powered)
        {
            Capture();
            seq = Seq.None;
            SetPowered(powered);
            Apply(powered ? 1f : 0f, 0f);
        }

        /// <summary>The power cuts: a pop, a few dying flickers, dark.</summary>
        public void PlayCut()
        {
            Capture();
            SetPowered(false);
            float j = Jitter(0.08f);
            Begin(Seq.Cut, Cfg(c => c.cutSeconds, 0.75f), new[]
            {
                new Key(0f, Level),
                new Key(0.05f, 1.3f),                 // the surge just before the breaker trips
                new Key(0.09f, 0.08f, true),
                new Key(0.20f + j, 0.62f, true),
                new Key(0.27f + j, 0.05f, true),
                new Key(0.40f + j, 0.38f, true),
                new Key(0.46f + j, 0.03f, true),
                new Key(0.60f, 0.16f, true),
                new Key(1f, 0f),                      // the filaments fade out
            });
        }

        /// <summary>The power returns: the circuit catches with a stutter, overshoots a touch and settles.</summary>
        public void PlayRestore()
        {
            Capture();
            SetPowered(true);
            float j = Jitter(0.05f);
            Begin(Seq.Restore, Cfg(c => c.restoreSeconds, 0.9f), new[]
            {
                new Key(0f, Level),
                new Key(0.06f, 0.35f, true),
                new Key(0.12f + j, 0.02f, true),
                new Key(0.24f + j, 0.7f, true),
                new Key(0.31f + j, 0.12f, true),
                new Key(0.42f, 0.92f, true),
                new Key(0.52f, 0.72f, true),
                new Key(0.70f, 1.12f),
                new Key(1f, 1f),
            });
        }

        /// <summary>Wrong fuse: the power tries to come back, crackles unevenly, and drops again.</summary>
        public void PlaySputter()
        {
            Capture();
            SetPowered(false);
            float peak = Cfg(c => c.sputterPeak, 0.6f);
            var k = new List<Key> { new Key(0f, Level) };
            float t = 0.03f;
            bool high = true;
            while (t < 0.82f)
            {
                float v = high ? peak * (0.55f + 0.45f * (float)rng.NextDouble()) : peak * 0.12f * (float)rng.NextDouble();
                k.Add(new Key(t, v, true));
                t += high ? 0.04f + 0.09f * (float)rng.NextDouble() : 0.025f + 0.05f * (float)rng.NextDouble();
                high = !high;
            }
            k.Add(new Key(0.86f, peak * 0.2f, true));
            k.Add(new Key(1f, 0f));
            Begin(Seq.Sputter, Cfg(c => c.sputterSeconds, 0.55f), k.ToArray());
        }

        /// <summary>A torpedo hits the hull (MAIN_GDD › Karşı torpido): the lamps stutter hard and come back. Only while
        /// powered; the power state does not change. <paramref name="strength"/> 0…1 deepens the dips.</summary>
        public void PlayJolt(float strength)
        {
            if (!IsPowered || seq == Seq.Cut || seq == Seq.Sputter)
                return;
            Capture();
            float d = Mathf.Clamp01(strength);
            float j = Jitter(0.03f);
            Begin(Seq.Jolt, 0.7f + 0.3f * d, new[]
            {
                new Key(0f, Level),
                new Key(0.03f, 1.35f),                       // the shock surges the filaments
                new Key(0.08f, Mathf.Lerp(0.5f, 0.05f, d), true),
                new Key(0.18f + j, 0.85f, true),
                new Key(0.26f + j, Mathf.Lerp(0.7f, 0.25f, d), true),
                new Key(0.40f, 1.05f, true),
                new Key(0.55f, 0.8f),
                new Key(1f, 1f),
            });
        }

        float Jitter(float range) => ((float)rng.NextDouble() * 2f - 1f) * range;

        float Cfg(Func<PowerFuseConfig, float> get, float fallback) => config != null ? get(config) : fallback;

        void Begin(Seq s, float length, Key[] k)
        {
            seq = s;
            seqTime = 0f;
            seqLength = Mathf.Max(0.05f, length);
            keys = k;
        }

        void SetPowered(bool on)
        {
            if (IsPowered == on)
                return;
            IsPowered = on;
            PoweredChanged?.Invoke(on);
        }

        // ------------------------------------------------------------ per frame

        void Update()
        {
            if (!captured)
                return;
            float dt = Time.deltaTime;
            float level = Level;
            if (seq != Seq.None)
            {
                seqTime += dt;
                float u = Mathf.Clamp01(seqTime / seqLength);
                level = Sample(u);
                if (u >= 1f)
                {
                    seq = Seq.None;
                    level = IsPowered ? 1f : 0f;
                }
            }
            // Instability: big jumps between frames, decaying quickly (frame-rate independent).
            float jump = Mathf.Abs(level - prevLevel);
            prevLevel = level;
            float target = Mathf.Clamp01(jump * 2.2f + (seq == Seq.Sputter ? 0.35f : 0f));
            Instability = Mathf.Max(target, Instability * Mathf.Exp(-dt * 14f));
            Apply(level, Instability);
        }

        float Sample(float u)
        {
            if (keys.Length == 0)
                return Level;
            if (u <= keys[0].t)
                return keys[0].v;
            for (int i = 1; i < keys.Length; i++)
            {
                if (u > keys[i].t)
                    continue;
                Key a = keys[i - 1], b = keys[i];
                if (b.step)
                    return a.v;
                float s = Mathf.InverseLerp(a.t, b.t, u);
                return Mathf.Lerp(a.v, b.v, s * s * (3f - 2f * s));
            }
            return keys[keys.Length - 1].v;
        }

        void Apply(float level, float instability)
        {
            Level = level;
            Instability = instability;
            if (Mathf.Approximately(level, lastApplied))
                return;
            lastApplied = level;

            float sea = Cfg(c => c.outageSeaLight, 0.4f);
            float full = Cfg(c => c.fullLightLevel, 0.8f);   // all lights on is still a little dim (user, 2026-11-29)
            float lv = Mathf.Max(0f, level);
            for (int i = 0; i < lights.Count; i++)
            {
                if (lights[i] == null)
                    continue;
                float k = Mathf.LerpUnclamped(lightFloor[i] < 0f ? sea : lightFloor[i], lightFloor[i] < 0f ? 1f : full, lv);
                lights[i].intensity = lightBase[i] * k;
                lights[i].enabled = lightWasEnabled[i] && k > 0.001f;
            }
            for (int i = 0; i < emissives.Count; i++)
            {
                Renderer r = emissives[i];
                if (r == null)
                    continue;
                float k = Mathf.LerpUnclamped(emissiveFloor[i] < 0f ? sea : emissiveFloor[i], emissiveFloor[i] < 0f ? 1f : full, lv);
                r.GetPropertyBlock(block);
                block.SetColor(EmissionId, emissiveBase[i] * k);
                r.SetPropertyBlock(block);
            }
            // Unlit texts (chalk, dial numbers) follow the room light, but never to black: what the water light still shows.
            float tk = Mathf.Lerp(Cfg(c => c.outageTextLevel, 0.3f), 1f, Mathf.Clamp01(lv));
            for (int i = 0; i < texts.Count; i++)
                if (texts[i] != null)
                    texts[i].color = Dim(textBase[i], tk);
            float amb = Mathf.LerpUnclamped(Cfg(c => c.outageAmbient, 0.08f), full, Mathf.Clamp(level, 0f, 1.2f));
            if (RenderSettings.ambientMode == AmbientMode.Trilight)
            {
                RenderSettings.ambientSkyColor = Dim(ambSky, amb);
                RenderSettings.ambientEquatorColor = Dim(ambEquator, amb);
                RenderSettings.ambientGroundColor = Dim(ambGround, amb);
            }
            else if (RenderSettings.ambientMode == AmbientMode.Flat)
            {
                RenderSettings.ambientLight = Dim(ambFlat, amb);
            }
            else
            {
                RenderSettings.ambientIntensity = ambIntensity * amb;
            }
            PowerLevelChanged?.Invoke(level);
        }

        static Color Dim(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);

        // Mirror deactivates scene objects (not destroys) when a session stops; restore the lights then too, so a
        // disconnect during an outage never leaves the cabin dark. Re-enabling starts from the lit state.
        void OnDisable() => Restore();

        void OnDestroy() => Restore();

        void Restore()
        {
            // Leave the scene as it was (Play Mode exit, scene change, session stop): restore ambient and fixtures.
            if (!captured)
                return;
            seq = Seq.None;
            Level = 1f;
            prevLevel = 1f;
            Instability = 0f;
            lastApplied = -1f;
            IsPowered = true;
            RenderSettings.ambientSkyColor = ambSky;
            RenderSettings.ambientEquatorColor = ambEquator;
            RenderSettings.ambientGroundColor = ambGround;
            RenderSettings.ambientLight = ambFlat;
            RenderSettings.ambientIntensity = ambIntensity;
            for (int i = 0; i < emissives.Count; i++)
                if (emissives[i] != null)
                    emissives[i].SetPropertyBlock(null);
            for (int i = 0; i < texts.Count; i++)
                if (texts[i] != null)
                    texts[i].color = textBase[i];
            for (int i = 0; i < lights.Count; i++)
                if (lights[i] != null)
                {
                    lights[i].intensity = lightBase[i];
                    lights[i].enabled = lightWasEnabled[i];
                }
        }
    }
}
