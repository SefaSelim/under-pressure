using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The defeat ending's set (MAIN_GDD › Kötü son): the cabin losing its lamps under a turning red alarm light, the
    /// cause in the cabin (oxygen: steam and sparks at the cylinders; torpedo: jets of sea water through the hull), the
    /// boat's floodlights dying outside and the air leaving it in bubbles, and the radio's call lamp. Everything it
    /// changes is restored in <see cref="Restore"/>. Local only.
    /// </summary>
    public sealed class DefeatStage : MonoBehaviour
    {
        public enum Cause { Oxygen, Torpedo }

        DefeatConfig cfg;
        Cause cause;
        readonly List<GameObject> built = new List<GameObject>();
        Material spray;

        Transform alarm;
        readonly List<Light> alarmLights = new List<Light>();
        readonly List<ParticleSystem> causeFx = new List<ParticleSystem>();
        ParticleSystem bubbles, breach;
        Light radioLamp, topFill;
        readonly List<(Light l, float intensity, bool enabled)> floodlights = new List<(Light, float, bool)>();

        public Bounds Hull { get; private set; }
        public Vector3 RadioPoint { get; private set; }
        public Vector3 RadioFacing { get; private set; } = Vector3.right;

        public void Build(DefeatConfig config, Material sprayMaterial, Cause why)
        {
            cfg = config;
            cause = why;
            if (sprayMaterial != null)
            {
                spray = new Material(sprayMaterial);
                spray.mainTexture = SoftDot(64);
            }
            Measure();
            BuildAlarm();
            BuildCauseFx();
            BuildBubbles();
            BuildRadioLamp();
            BuildTopFill();
            foreach (string n in new[] { "Searchlight_Port", "Searchlight_Starboard", "Bow_Wide_Fill", "Bow_Water_Skylight" })
                foreach (Light l in FindObjectsByType<Light>(FindObjectsInactive.Include))
                    if (l.name == n) floodlights.Add((l, l.intensity, l.enabled));
        }

        void Measure()
        {
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            Bounds hull = new Bounds(new Vector3(0f, 2.45f, -1.81f), new Vector3(7.08f, 8.16f, 16.23f));
            Transform ext = sub != null ? FindDeep(sub.transform, "Exterior_Hull") : null;
            if (ext != null)
            {
                bool any = false;
                foreach (Renderer r in ext.GetComponentsInChildren<Renderer>())
                {
                    if (r is ParticleSystemRenderer) continue;
                    if (!any) { hull = r.bounds; any = true; } else hull.Encapsulate(r.bounds);
                }
            }
            Hull = hull;
            // The radio on the port bench (TwoWayRadio): its face looks into the cabin (+x).
            GameObject radio = GameObject.Find("TwoWayRadio");
            Transform lamp = radio != null ? FindDeep(radio.transform, "TwoWayRadio_Lamp_Call") : null;
            RadioPoint = lamp != null ? lamp.GetComponent<Renderer>().bounds.center : new Vector3(-1.44f, 0.98f, -0.57f);
        }

        // ------------------------------------------------------------------ shot 1: the last moment

        void BuildAlarm()
        {
            var go = new GameObject("DefeatAlarm");
            built.Add(go);
            go.transform.position = new Vector3(0f, 2.55f, 0.6f);
            alarm = go.transform;
            for (int i = 0; i < 2; i++)
            {
                var lg = new GameObject("Beam" + i);
                lg.transform.SetParent(alarm, false);
                lg.transform.localRotation = Quaternion.Euler(35f, i * 180f, 0f);
                var l = lg.AddComponent<Light>();
                l.type = LightType.Spot;
                l.color = cfg.alarmColor;
                l.range = 9f;
                l.spotAngle = 70f;
                l.innerSpotAngle = 30f;
                l.intensity = 0f;
                l.shadows = LightShadows.None;
                lg.AddComponent<UniversalAdditionalLightData>();
                alarmLights.Add(l);
            }
            go.SetActive(false);
        }

        void BuildCauseFx()
        {
            if (cause == Cause.Oxygen)
            {
                // Steam out of the burst cylinders (starboard wall, forward of the bunks) and sparks off the torn fittings.
                Vector3 at = new Vector3(1.6f, 1.2f, 1.6f);
                GameObject st = GameObject.Find("OxygenPressureStation");
                if (st != null) at = st.transform.position + new Vector3(-0.15f, 0.3f, 0f);
                var steam = Emitter("DefeatSteam", at, Quaternion.Euler(-60f, -90f, 0f), 160);
                var m = steam.main;
                m.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
                m.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
                m.startSize = new ParticleSystem.MinMaxCurve(0.4f, 1.1f);
                m.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
                m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.82f, 0.84f, 0.85f, 0.12f), new Color(0.9f, 0.92f, 0.92f, 0.22f));
                m.gravityModifier = -0.05f;
                var sh = steam.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 25f; sh.radius = 0.15f;
                var em = steam.emission; em.rateOverTime = 45f;
                var size = steam.sizeOverLifetime; size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
                var drag = steam.limitVelocityOverLifetime; drag.enabled = true; drag.drag = 1.4f;
                causeFx.Add(steam);

                var sparks = Emitter("DefeatSparks", at + Vector3.up * 0.2f, Quaternion.Euler(-70f, -90f, 0f), 200);
                m = sparks.main;
                m.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.9f);
                m.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6f);
                m.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.035f);
                m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.45f, 1f), new Color(1f, 0.55f, 0.2f, 1f));
                m.gravityModifier = 1.2f;
                sh = sparks.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 50f; sh.radius = 0.05f;
                em = sparks.emission; em.rateOverTime = 0f;
                em.SetBursts(new[] { new ParticleSystem.Burst(0f, 40), new ParticleSystem.Burst(0.6f, 18), new ParticleSystem.Burst(1.5f, 10), new ParticleSystem.Burst(2.7f, 6) });
                var r = sparks.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.04f; r.lengthScale = 1f;
                causeFx.Add(sparks);
            }
            else
            {
                // Sea water forced through split seams: thin, hard jets from both walls and the deckhead.
                var jets = new[]
                {
                    (new Vector3(-1.95f, 1.75f, 0.9f), Quaternion.LookRotation(new Vector3(1f, 0.15f, 0.1f))),
                    (new Vector3(2.0f, 1.45f, -0.6f), Quaternion.LookRotation(new Vector3(-1f, 0.25f, -0.1f))),
                    (new Vector3(-1.6f, 2.45f, 2.6f), Quaternion.LookRotation(new Vector3(0.5f, -0.6f, 0.1f))),
                    (new Vector3(1.85f, 0.9f, 2.4f), Quaternion.LookRotation(new Vector3(-1f, 0.4f, 0f))),
                };
                for (int i = 0; i < jets.Length; i++)
                {
                    var jet = Emitter("DefeatJet" + i, jets[i].Item1, jets[i].Item2, 500);
                    var m = jet.main;
                    m.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.8f);
                    m.startSpeed = new ParticleSystem.MinMaxCurve(5f, 7.5f);
                    m.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.07f);
                    m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.75f, 0.82f, 0.82f, 0.55f), new Color(0.9f, 0.94f, 0.94f, 0.8f));
                    m.gravityModifier = 1f;
                    var sh = jet.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 4f; sh.radius = 0.02f;
                    var em = jet.emission; em.rateOverTime = 260f;
                    var r = jet.GetComponent<ParticleSystemRenderer>();
                    r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.05f; r.lengthScale = 1.4f;
                    causeFx.Add(jet);
                }
            }
        }

        /// <summary>Shot 1 is on: the cause's effects run, the alarm turns.</summary>
        public void StartLastMoment()
        {
            alarm.gameObject.SetActive(true);
            foreach (var ps in causeFx) ps.Play();
        }

        /// <summary>Per frame in shot 1 (shot time).</summary>
        public void UpdateLastMoment(float t)
        {
            alarm.localRotation = Quaternion.Euler(0f, t * 240f, 0f);
            float swell = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1.2f, t));
            foreach (Light l in alarmLights) l.intensity = cfg.alarmIntensity * swell;
            if (cause == Cause.Oxygen && causeFx.Count > 0)
            {
                var em = causeFx[0].emission;
                em.rateOverTime = Mathf.Lerp(70f, 18f, t / 5f);   // the burst cylinders empty
            }
        }

        public void EndLastMoment()
        {
            alarm.gameObject.SetActive(false);
            foreach (var ps in causeFx) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        // ------------------------------------------------------------------ shot 2: sinking

        void BuildBubbles()
        {
            Bounds h = Hull;
            bubbles = Emitter("DefeatBubbles", new Vector3(h.center.x, h.max.y - 2.6f, h.center.z), Quaternion.Euler(-90f, 0f, 0f), 900);
            var m = bubbles.main;
            m.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
            m.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.6f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.16f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.6f, 0.75f, 0.8f, 0.35f), new Color(0.85f, 0.92f, 0.95f, 0.6f));
            m.gravityModifier = -0.12f;   // buoyant
            var sh = bubbles.shape; sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(h.size.x * 0.6f, h.size.z * 0.8f, 0.5f);   // emitter z points up: shape y = world -z
            var em = bubbles.emission; em.rateOverTime = 0f;
            var noise = bubbles.noise; noise.enabled = true; noise.strength = 0.35f; noise.frequency = 0.8f;

            if (cause == Cause.Torpedo)
            {
                // The hole aft: a thick column of air and a few dark scraps.
                breach = Emitter("DefeatBreach", new Vector3(h.center.x + h.extents.x * 0.5f, h.center.y + 0.5f, h.center.z - h.extents.z * 0.45f),
                    Quaternion.Euler(-90f, 0f, 0f), 700);
                m = breach.main;
                m.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3.5f);
                m.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3f);
                m.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.3f);
                m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.65f, 0.78f, 0.82f, 0.45f), new Color(0.88f, 0.94f, 0.96f, 0.7f));
                m.gravityModifier = -0.15f;
                sh = breach.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = 0.4f;
                em = breach.emission; em.rateOverTime = 160f;
                noise = breach.noise; noise.enabled = true; noise.strength = 0.5f; noise.frequency = 0.6f;
            }
        }

        public void StartSinking()
        {
            var em = bubbles.emission;
            em.rateOverTime = 140f;
            bubbles.Play();
            if (breach != null) breach.Play();
            if (topFill != null) topFill.enabled = true;
        }

        /// <summary>Per frame in shot 2: the floodlights stutter and die in the first 2.5 s, the air thins out.</summary>
        public void UpdateSinking(float t)
        {
            float flicker = Mathf.PerlinNoise(t * 18f, 0.4f);
            float level = t < 2.5f ? (flicker > 0.45f ? 1f - t / 3f : 0.05f) : 0f;
            foreach (var (l, intensity, _) in floodlights)
                if (l != null) l.intensity = intensity * level;
            var em = bubbles.emission;
            em.rateOverTime = Mathf.Lerp(140f, 25f, t / 7f);
        }

        public void EndSinking()
        {
            foreach (var ps in new[] { bubbles, breach })
                if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (topFill != null) topFill.enabled = false;
            RestoreFloodlights();
        }

        // Faint daylight from far above, so the dark hull still reads as a shape.
        void BuildTopFill()
        {
            var go = new GameObject("DefeatTopFill");
            built.Add(go);
            go.transform.position = Hull.center + new Vector3(4f, 14f, 2f);
            go.transform.rotation = Quaternion.LookRotation(Hull.center - go.transform.position);
            topFill = go.AddComponent<Light>();
            topFill.type = LightType.Spot;
            topFill.color = new Color(0.35f, 0.55f, 0.6f);
            topFill.range = 40f;
            topFill.spotAngle = 60f;
            topFill.intensity = 220f;
            topFill.shadows = LightShadows.None;
            go.AddComponent<UniversalAdditionalLightData>();
            topFill.enabled = false;
        }

        void RestoreFloodlights()
        {
            foreach (var (l, intensity, enabled) in floodlights)
                if (l != null) { l.intensity = intensity; l.enabled = enabled; }
        }

        // ------------------------------------------------------------------ shot 4: the radio

        void BuildRadioLamp()
        {
            var go = new GameObject("DefeatRadioLamp");
            built.Add(go);
            go.transform.position = RadioPoint + new Vector3(0.05f, 0.01f, 0f);
            radioLamp = go.AddComponent<Light>();
            radioLamp.type = LightType.Point;
            radioLamp.color = new Color(1f, 0.45f, 0.12f);
            radioLamp.range = 0.35f;
            radioLamp.intensity = 0f;
            radioLamp.shadows = LightShadows.None;
            go.AddComponent<UniversalAdditionalLightData>();
            go.SetActive(false);
        }

        readonly List<Renderer> nearRadio = new List<Renderer>();

        /// <summary>
        /// The tutorial radio's stand-in cube sits on the bench in front of the radio (MAIN_GDD: a placeholder until its
        /// model comes): hidden for the radio shot.
        /// </summary>
        public void HideNearRadio(bool hide)
        {
            if (hide && nearRadio.Count == 0)
            {
                GameObject g = GameObject.Find("Tutorial_Radio");
                if (g != null)
                    foreach (Renderer r in g.GetComponentsInChildren<Renderer>())
                        if (r.enabled) { r.enabled = false; nearRadio.Add(r); }
            }
            else if (!hide)
            {
                foreach (Renderer r in nearRadio) if (r != null) r.enabled = true;
                nearRadio.Clear();
            }
        }

        public void ShowRadioLamp(bool on)
        {
            if (radioLamp != null) radioLamp.gameObject.SetActive(on);
        }

        /// <summary>The call lamp: 0..1 (the director blinks it while the handler calls).</summary>
        public void SetRadioLamp(float k)
        {
            if (radioLamp != null) radioLamp.intensity = 0.12f * Mathf.Clamp01(k);
        }

        // ------------------------------------------------------------------ helpers

        ParticleSystem Emitter(string name, Vector3 pos, Quaternion rot, int max)
        {
            var go = new GameObject(name);
            built.Add(go);
            go.transform.SetPositionAndRotation(pos, rot);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0.6f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = spray;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        static Texture2D SoftDot(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float x = (i + 0.5f) / size * 2f - 1f, y = (j + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(x * x + y * y);
                    px[j * size + i] = new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1f, r)));
                }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform c in root)
            {
                Transform f = FindDeep(c, name);
                if (f != null) return f;
            }
            return null;
        }

        public void Restore()
        {
            RestoreFloodlights();
            HideNearRadio(false);
            foreach (GameObject g in built)
                if (g != null) Destroy(g);
            built.Clear();
            if (spray != null) Destroy(spray);
        }

        void OnDestroy() => Restore();
    }
}
