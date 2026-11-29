using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Intro
{
    /// <summary>
    /// The victory finale's set (MAIN_GDD › Zafer finali): the open sea at a leaden dawn built around the fixed submarine
    /// (a radial wave mesh, the dawn sky, a low sun), the water running off the sail, the webbing strap and buckle on the
    /// American sonar, and switching the scene between "on the surface" and "in the cabin" look for each shot. Everything
    /// it changes is restored in <see cref="Restore"/>. Local only.
    /// </summary>
    public sealed class OutroStage : MonoBehaviour
    {
        OutroConfig cfg;
        readonly List<GameObject> built = new List<GameObject>();

        // Sea and sky
        Transform sea;
        Material seaMat, skyMat, dropMat;
        Light sun;
        Vector2 scroll;

        // Hull and sail (measured at run time)
        public Bounds Hull { get; private set; }
        public Bounds Sail { get; private set; }

        // Runoff
        ParticleSystem streams, spray, mist;

        // Strap on the American sonar
        Transform buckle;
        Transform strapFront;
        Vector3 buckleRest;
        public Vector3 BucklePoint => buckle != null ? buckle.position : Vector3.zero;
        public Vector3 SonarScreenPoint { get; private set; }

        // Scene state to restore
        bool fog;
        FogMode fogMode;
        Color fogColor;
        float fogStart, fogEnd;
        AmbientMode ambientMode;
        Color ambientSky, ambientEquator, ambientGround, ambientLight;
        Material skybox;
        readonly List<Renderer> worldRenderers = new List<Renderer>();
        readonly List<Behaviour> seaLife = new List<Behaviour>();
        readonly List<GameObject> surfaceHidden = new List<GameObject>();
        readonly List<Light> surfaceDark = new List<Light>();
        readonly List<(Volume v, float w)> underwaterVolumes = new List<(Volume, float)>();
        readonly List<Light> sceneDirectional = new List<Light>();
        bool onSurface;

        public void Build(OutroConfig config)
        {
            cfg = config;
            fog = RenderSettings.fog;
            fogMode = RenderSettings.fogMode;
            fogColor = RenderSettings.fogColor;
            fogStart = RenderSettings.fogStartDistance;
            fogEnd = RenderSettings.fogEndDistance;
            ambientMode = RenderSettings.ambientMode;
            ambientSky = RenderSettings.ambientSkyColor;
            ambientEquator = RenderSettings.ambientEquatorColor;
            ambientGround = RenderSettings.ambientGroundColor;
            ambientLight = RenderSettings.ambientLight;
            skybox = RenderSettings.skybox;

            MeasureHull();
            CollectSceneParts();
            BuildSea();
            BuildSun();
            BuildRunoff();
            BuildStrap();
        }

        // ------------------------------------------------------------------ measuring

        void MeasureHull()
        {
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            Transform ext = sub != null ? FindDeep(sub.transform, "Exterior_Hull") : null;
            Bounds hull = new Bounds(new Vector3(0f, 2.45f, -1.81f), new Vector3(7.08f, 8.16f, 16.23f));
            Bounds sail = new Bounds(new Vector3(0f, 5.0f, -1.5f), new Vector3(2f, 2.2f, 4f));
            if (ext != null)
            {
                bool any = false, anySail = false;
                foreach (Renderer r in ext.GetComponentsInChildren<Renderer>())
                {
                    if (r is ParticleSystemRenderer) continue;
                    Bounds b = r.bounds;
                    if (!any) { hull = b; any = true; } else hull.Encapsulate(b);
                    // The sail: parts standing above the hull's top that are not the thin masts.
                    if (b.min.y > 3.6f && b.size.x > 0.6f)
                    {
                        if (!anySail) { sail = b; anySail = true; } else sail.Encapsulate(b);
                    }
                }
            }
            Hull = hull;
            Sail = sail;
            Debug.Log($"[Outro] hull {hull.center} {hull.size}, sail {sail.center} {sail.size}");
        }

        void CollectSceneParts()
        {
            foreach (Volume v in FindObjectsByType<Volume>())
                if (v.name == "Env_Underwater_Volume")
                    underwaterVolumes.Add((v, v.weight));
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            Transform snow = sub != null ? sub.transform.Find("Outside_Water") : null;
            if (snow != null && snow.gameObject.activeSelf) surfaceHidden.Add(snow.gameObject);
            GameObject ext = GameObject.Find("Env_SubExterior");
            if (ext != null)
                foreach (Transform t in ext.transform)
                {
                    if (t.name.StartsWith("Bubbles") && t.gameObject.activeSelf) surfaceHidden.Add(t.gameObject);
                    foreach (Light l in t.GetComponentsInChildren<Light>())
                        if (l.enabled) surfaceDark.Add(l);
                }
            foreach (Light l in FindObjectsByType<Light>())
                if (l.type == LightType.Directional && l.enabled)
                    sceneDirectional.Add(l);
        }

        // ------------------------------------------------------------------ sea, sky, sun

        void BuildSea()
        {
            if (cfg.seaMaterial == null)
            {
                Debug.LogError("[Outro] OutroConfig has no sea material.", cfg);
                return;
            }
            var go = new GameObject("OutroSea");
            built.Add(go);
            sea = go.transform;
            sea.position = new Vector3(0f, cfg.seaLevel, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = RadialGrid(96, 160, 0.6f, 900f);
            var mr = go.AddComponent<MeshRenderer>();
            seaMat = new Material(cfg.seaMaterial);
            mr.sharedMaterial = seaMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            Vector3 sunDir = cfg.sunDirection.normalized;
            seaMat.SetVector("_SunDir", sunDir);
            seaMat.SetColor("_SkyHorizonColor", cfg.seaReflectHorizon);
            Vector3 hc = Hull.center;
            seaMat.SetVector("_HullCenter", new Vector4(hc.x, hc.z, 0f, 0f));
            seaMat.SetFloat("_HullHalfLength", Hull.extents.z * 0.86f);
            seaMat.SetFloat("_HullHalfWidth", Hull.extents.x * 0.68f);
            seaMat.SetFloat("_WakeLength", 45f);
            go.SetActive(false);

            if (cfg.skyMaterial != null)
            {
                skyMat = new Material(cfg.skyMaterial);
                skyMat.SetVector("_DawnDir", sunDir);
                skyMat.SetColor("_HorizonColor", cfg.fogColor);
            }
        }

        void BuildSun()
        {
            var go = new GameObject("OutroSun");
            built.Add(go);
            Vector3 d = cfg.sunDirection.normalized;
            // A low, overcast dawn: light from the sun's side, a little higher so the hull top catches it.
            go.transform.rotation = Quaternion.LookRotation(-(d + Vector3.up * 0.35f).normalized);
            sun = go.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = cfg.sunColor;
            sun.intensity = cfg.sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;
            go.AddComponent<UniversalAdditionalLightData>();
            sun.enabled = false;
        }

        // Rings get wider with distance; the first ring is a small disc round the origin.
        static Mesh RadialGrid(int rings, int segments, float inner, float outer)
        {
            var v = new List<Vector3>();
            var tris = new List<int>();
            v.Add(Vector3.zero);
            for (int i = 0; i < rings; i++)
            {
                float k = i / (float)(rings - 1);
                float r = inner * Mathf.Pow(outer / inner, k);
                for (int s = 0; s < segments; s++)
                {
                    float a = 2f * Mathf.PI * s / segments;
                    v.Add(new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
                }
            }
            // Clockwise seen from above (+y): the top is the front face.
            for (int s = 0; s < segments; s++)
            {
                int a = 1 + s, b = 1 + (s + 1) % segments;
                tris.Add(0); tris.Add(b); tris.Add(a);
            }
            for (int i = 0; i < rings - 1; i++)
                for (int s = 0; s < segments; s++)
                {
                    int s1 = (s + 1) % segments;
                    int a = 1 + i * segments + s, b = 1 + i * segments + s1;
                    int c = 1 + (i + 1) * segments + s, d = 1 + (i + 1) * segments + s1;
                    tris.Add(a); tris.Add(b); tris.Add(c);
                    tris.Add(b); tris.Add(d); tris.Add(c);
                }
            var m = new Mesh { name = "OutroSeaGrid" };
            m.indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            m.SetVertices(v);
            var n = new Vector3[v.Count];
            for (int i = 0; i < n.Length; i++) n[i] = Vector3.up;
            m.normals = n;
            m.SetTriangles(tris, 0);
            m.bounds = new Bounds(Vector3.zero, new Vector3(outer * 2f, 20f, outer * 2f));
            return m;
        }

        // ------------------------------------------------------------------ the look per shot

        /// <summary>Out on the open sea (shots 1 and 4).</summary>
        public void EnterSurface(Camera cam)
        {
            onSurface = true;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = cfg.fogColor;
            RenderSettings.fogStartDistance = cfg.fogStart;
            RenderSettings.fogEndDistance = cfg.fogEnd;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = cfg.ambientSky;
            RenderSettings.ambientEquatorColor = cfg.ambientEquator;
            RenderSettings.ambientGroundColor = cfg.ambientGround;
            if (skyMat != null) RenderSettings.skybox = skyMat;
            // The canyon is 34 m under us now, but its highest rocks and the sea life near the boat would break the empty
            // sea: hide their renderers (only the renderers: the world's scripts keep running). Collected each time,
            // because the fish and jellyfish are spawned at run time.
            if (worldRenderers.Count == 0)
                foreach (string root in new[] { "Env_UnderwaterWorld", "Env_SeabedAtmosphere" })
                {
                    GameObject g = GameObject.Find(root);
                    if (g == null) continue;
                    foreach (Renderer r in g.GetComponentsInChildren<Renderer>())
                        if (r.enabled) { r.enabled = false; worldRenderers.Add(r); }
                }
            // The fish, jellyfish and drifting motes are drawn by script each frame (no renderers): switch those off too.
            if (seaLife.Count == 0)
            {
                var kinds = new System.Collections.Generic.List<Behaviour>();
                kinds.AddRange(FindObjectsByType<UnderPressure.Sea.FishSchool>());
                kinds.AddRange(FindObjectsByType<UnderPressure.Sea.FishCruisers>());
                kinds.AddRange(FindObjectsByType<UnderPressure.Sea.JellyfishField>());
                kinds.AddRange(FindObjectsByType<UnderPressure.Sea.ScatterField>());
                foreach (Behaviour b in kinds)
                    if (b.enabled) { b.enabled = false; seaLife.Add(b); }
            }
            foreach (GameObject g in surfaceHidden) if (g != null) g.SetActive(false);
            foreach (Light l in surfaceDark) if (l != null) l.enabled = false;
            foreach (var (v, _) in underwaterVolumes) if (v != null) v.weight = 0f;
            foreach (Light l in sceneDirectional) if (l != null) l.enabled = false;
            if (sun != null) sun.enabled = true;
            if (sea != null) sea.gameObject.SetActive(true);
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.farClipPlane = 1200f;
        }

        /// <summary>Back in the cabin (shots 2 and 3): the game's own look.</summary>
        public void EnterCabin(Camera cam, Camera mainCam)
        {
            RestoreLook();
            if (mainCam != null)
            {
                cam.clearFlags = mainCam.clearFlags;
                cam.backgroundColor = mainCam.backgroundColor;
                cam.farClipPlane = mainCam.farClipPlane;
            }
        }

        void RestoreLook()
        {
            onSurface = false;
            RenderSettings.fog = fog;
            RenderSettings.fogMode = fogMode;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;
            RenderSettings.ambientMode = ambientMode;
            RenderSettings.ambientSkyColor = ambientSky;
            RenderSettings.ambientEquatorColor = ambientEquator;
            RenderSettings.ambientGroundColor = ambientGround;
            RenderSettings.ambientLight = ambientLight;
            RenderSettings.skybox = skybox;
            foreach (Renderer r in worldRenderers) if (r != null) r.enabled = true;
            worldRenderers.Clear();
            foreach (Behaviour b in seaLife) if (b != null) b.enabled = true;
            seaLife.Clear();
            foreach (GameObject g in surfaceHidden) if (g != null) g.SetActive(true);
            foreach (Light l in surfaceDark) if (l != null) l.enabled = true;
            foreach (var (v, w) in underwaterVolumes) if (v != null) v.weight = w;
            foreach (Light l in sceneDirectional) if (l != null) l.enabled = true;
            if (sun != null) sun.enabled = false;
            if (sea != null) sea.gameObject.SetActive(false);
        }

        /// <summary>Sea level (world y), the boat's way through the water (m, the sea slides toward -z) and foam.</summary>
        public void SetSea(float level, float travelled, float hullFoam, float wakeFoam, float waveAmp = 1f)
        {
            if (sea == null) return;
            sea.position = new Vector3(0f, level, 0f);
            scroll = new Vector2(0f, travelled);
            seaMat.SetVector("_WaveScroll", new Vector4(scroll.x, 0f, scroll.y, 0f));
            seaMat.SetFloat("_HullFoam", Mathf.Clamp01(hullFoam));
            seaMat.SetFloat("_WakeFoam", Mathf.Clamp01(wakeFoam));
            seaMat.SetFloat("_WaveAmp", waveAmp);
        }

        // ------------------------------------------------------------------ water running off the sail

        void BuildRunoff()
        {
            if (cfg.dropletMaterial != null)
            {
                dropMat = new Material(cfg.dropletMaterial);
                dropMat.mainTexture = SoftDot(64);
            }
            Bounds s = Sail;
            // Sheets and strings of water falling down the sail's sides from its top rim.
            streams = Emitter("OutroRunoffStreams", new Vector3(s.center.x, s.max.y - 0.05f, s.center.z), 900);
            {
                var main = streams.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.5f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.065f);
                main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.78f, 0.84f, 0.86f, 0.55f), new Color(0.9f, 0.93f, 0.94f, 0.8f));
                main.gravityModifier = 1.1f;
                var shape = streams.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                // The emitters point +z at the sky (see Emitter): shape x = world x, shape y = world -z, shape z = world up.
                shape.scale = new Vector3(s.size.x + 0.12f, s.size.z + 0.12f, 0.02f);
                shape.boxThickness = new Vector3(0.04f, 0.04f, 0f);   // from the rim, not the roof
                var r = streams.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = 0.09f;
                r.lengthScale = 1.5f;
            }
            // The breach: a heavy throw of droplets off the sail's base, up and out.
            spray = Emitter("OutroBreachSpray", new Vector3(s.center.x, cfg.seaLevel + 0.1f, s.center.z), 500);
            {
                var main = spray.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.4f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6.5f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.11f);
                main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.75f, 0.8f, 0.82f, 0.6f), new Color(0.92f, 0.94f, 0.95f, 0.9f));
                main.gravityModifier = 1f;
                var shape = spray.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(s.size.x + 0.8f, s.size.z + 1.2f, 0.1f);
                var vel = spray.velocityOverLifetime;
                vel.enabled = true;
                vel.space = ParticleSystemSimulationSpace.Local;
                vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);   // all three axes in the same (two-constants) mode
                vel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
                vel.z = new ParticleSystem.MinMaxCurve(1.5f, 3f);  // local z is world up
                var drag = spray.limitVelocityOverLifetime;
                drag.enabled = true;
                drag.drag = 0.6f;
                var r = spray.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = 0.06f;
                r.lengthScale = 1.2f;
            }
            // Soft spray mist that hangs, grows and thins.
            mist = Emitter("OutroBreachMist", new Vector3(s.center.x, cfg.seaLevel + 0.6f, s.center.z), 60);
            {
                var main = mist.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1.2f);
                main.startSize = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
                main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.83f, 0.84f, 0.16f), new Color(0.88f, 0.9f, 0.9f, 0.26f));
                main.gravityModifier = -0.02f;
                var shape = mist.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(s.size.x + 1.5f, s.size.z + 2f, 0.6f);
                var size = mist.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 1.6f));
            }
        }

        ParticleSystem Emitter(string name, Vector3 pos, int max)
        {
            var go = new GameObject(name);
            built.Add(go);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);   // the shape's local up is +z: point it at the sky
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 30f;
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.useUnscaledTime = true;
            var em = ps.emission;
            em.rateOverTime = 0f;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = dropMat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        /// <summary>The boat breaks the surface: droplets, mist, and the sail starts to shed water.</summary>
        public void Breach(float strength)
        {
            if (spray == null) return;
            spray.transform.position = new Vector3(Sail.center.x, cfg.seaLevel + 0.1f, Sail.center.z);
            spray.Play();
            spray.Emit(Mathf.RoundToInt(260 * strength));
            mist.Play();
            mist.Emit(Mathf.RoundToInt(22 * strength));
            streams.Play();
        }

        /// <summary>Water still pouring off the sail, droplets per second.</summary>
        public void SetRunoff(float perSecond)
        {
            if (streams == null) return;
            var em = streams.emission;
            em.rateOverTime = Mathf.Max(0f, perSecond);
        }

        public void StopRunoff()
        {
            foreach (var ps in new[] { streams, spray, mist })
                if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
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

        // ------------------------------------------------------------------ the strap on the American sonar

        void BuildStrap()
        {
            // The American sonar (MAIN_GDD: the device left of the radio and Morse receiver) stands on the port desk.
            GameObject sub = GameObject.Find("UnderPressure_Submarine");
            Transform rack = sub != null ? FindDeep(sub.transform, "Listening_Receiver_Rack") : null;
            Bounds box = new Bounds(new Vector3(-1.61f, 1.09f, 0.80f), new Vector3(0.48f, 0.62f, 1.08f));
            float face = -1.35f;   // the front panel's outer plane (the case's face plate stands proud of the case)
            if (rack != null)
            {
                Transform caseT = FindDeep(rack, "Listening_Pressed_Case");
                Renderer cr = caseT != null ? caseT.GetComponent<Renderer>() : null;
                if (cr != null) box = cr.bounds;
                Transform esc = FindDeep(rack, "Listening_Escutcheon");
                Renderer er = esc != null ? esc.GetComponent<Renderer>() : null;
                face = er != null ? er.bounds.max.x : box.max.x;
                Transform crt = FindDeep(sub.transform, "Listening_Contact_CRT_Phosphor_Glass");
                SonarScreenPoint = crt != null ? crt.GetComponent<Renderer>().bounds.center : box.center;
            }
            else
                SonarScreenPoint = box.center;

            var root = new GameObject("OutroSonarStrap");
            built.Add(root);
            root.SetActive(false);
            Material web = cfg.strapMaterial, steel = cfg.buckleMaterial;
            const float width = 0.05f, thick = 0.006f;
            float z = box.min.z + 0.075f;                // near the aft end, clear of the contact screen's bezel
            float frontX = face + thick * 0.5f;          // the front face looks into the cabin (+x)
            float top = box.max.y + thick * 0.5f;
            float deskY = box.min.y;
            Cube(root.transform, "Strap_Top", new Vector3(box.center.x, top, z), new Vector3(box.size.x + 0.012f, thick, width), web);
            strapFront = Cube(root.transform, "Strap_Front", new Vector3(frontX, (top + deskY) * 0.5f, z),
                new Vector3(thick, top - deskY, width), web);
            Cube(root.transform, "Strap_Back", new Vector3(box.min.x - thick * 0.5f, (top + deskY) * 0.5f, z),
                new Vector3(thick, top - deskY, width), web);
            // The free tail past the buckle, loose and a little proud of the face.
            Cube(root.transform, "Strap_Tail", new Vector3(frontX + 0.006f, deskY + 0.16f, z), new Vector3(thick, 0.14f, width * 0.96f), web);

            // A worn steel buckle on the front run: a frame and a prong.
            var b = new GameObject("Buckle").transform;
            b.SetParent(root.transform, false);
            buckleRest = new Vector3(frontX + 0.008f, deskY + 0.25f, z);
            b.position = buckleRest;
            buckle = b;
            float bw = width + 0.016f, bh = 0.045f, bar = 0.007f;
            Cube(b, "Buckle_Top", new Vector3(0f, bh * 0.5f, 0f), new Vector3(bar, bar, bw), steel, true);
            Cube(b, "Buckle_Bottom", new Vector3(0f, -bh * 0.5f, 0f), new Vector3(bar, bar, bw), steel, true);
            Cube(b, "Buckle_Left", new Vector3(0f, 0f, -bw * 0.5f), new Vector3(bar, bh + bar, bar), steel, true);
            Cube(b, "Buckle_Right", new Vector3(0f, 0f, bw * 0.5f), new Vector3(bar, bh + bar, bar), steel, true);
            Cube(b, "Buckle_Bar", new Vector3(0f, 0.004f, 0f), new Vector3(bar * 0.8f, bar * 0.8f, bw), steel, true);
            Cube(b, "Buckle_Prong", new Vector3(0.002f, -0.01f, 0f), new Vector3(0.004f, bh * 0.55f, 0.004f), steel, true);
        }

        public void ShowStrap(bool on)
        {
            Transform root = buckle != null ? buckle.parent : null;
            if (root != null) root.gameObject.SetActive(on);
        }

        /// <summary>The roll takes up the slack (0..1): the webbing draws tight and the buckle seats with one tick.</summary>
        public void SetStrapTension(float k)
        {
            if (buckle == null) return;
            k = Mathf.Clamp01(k);
            buckle.position = buckleRest + new Vector3(-0.004f * k, 0.006f * k, 0f);
            buckle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-6f, 0f, k));
            if (strapFront != null)
                strapFront.localScale = new Vector3(strapFront.localScale.x, strapFront.localScale.y, 0.05f * Mathf.Lerp(1.02f, 0.97f, k));
        }

        static Transform Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool local = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            if (local) go.transform.localPosition = pos; else go.transform.position = pos;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            if (mat != null) r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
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

        // ------------------------------------------------------------------ end

        public void Restore()
        {
            if (onSurface || sea != null)
                RestoreLook();
            foreach (GameObject g in built)
                if (g != null) Destroy(g);
            built.Clear();
            if (seaMat != null) Destroy(seaMat);
            if (skyMat != null) Destroy(skyMat);
            if (dropMat != null) Destroy(dropMat);
        }

        void OnDestroy() => Restore();
    }
}
