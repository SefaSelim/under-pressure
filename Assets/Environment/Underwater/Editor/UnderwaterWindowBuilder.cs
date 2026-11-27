// Builds the underwater view through the submarine's forward glass:
//  - M_Env_UnderwaterWindow (Glass_Env_UnderwaterWindow shader) on Forward_Observation_Glass,
//  - two marine-snow particle layers in the water ahead of the bow (Outside_Water child of the prefab),
//  - the soft-dot texture and the particle material they use.
// Menu: Tools/Under Pressure/Build Underwater Window. Safe to run again: it replaces what it built.
using UnityEditor;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    public static class UnderwaterWindowBuilder
    {
        const string Folder = "Assets/Environment/Underwater";
        const string PrefabPath = "Assets/Models/Gemi/UnderPressure_Submarine.prefab";
        const string DotPath = Folder + "/T_Env_SoftDot.png";
        const string SnowMatPath = Folder + "/M_Env_MarineSnow.mat";
        const string WindowMatPath = Folder + "/M_Env_UnderwaterWindow.mat";
        const string GlassName = "Forward_Observation_Glass";
        const string RootName = "Outside_Water";

        // Water volume ahead of the bow, in prefab space (bow +Z, glass at z 4.81, bow tip at z 6.3).
        static readonly Vector3 VolumeCentre = new Vector3(0f, 1.6f, 17.5f);
        static readonly Vector3 VolumeSize = new Vector3(18f, 10f, 22f);

        [MenuItem("Tools/Under Pressure/Build Underwater Window")]
        public static void Build()
        {
            var dot = BuildDotTexture();
            var snowMat = BuildSnowMaterial(dot);
            var windowMat = BuildWindowMaterial();

            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                    if (r.name == GlassName)
                    {
                        r.sharedMaterial = windowMat;
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }

                var old = root.transform.Find(RootName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var water = new GameObject(RootName).transform;
                water.SetParent(root.transform, false);

                // Layer 1: fine snow - many, tiny, slow sinking specks; the main sense of depth and drift.
                BuildLayer(water, "Marine_Snow_Fine", snowMat,
                    rate: 75f, maxParticles: 1800,
                    lifetime: new Vector2(10f, 16f), size: new Vector2(0.03f, 0.07f),
                    speed: new Vector2(0.02f, 0.10f), sink: new Vector2(-0.09f, -0.03f),
                    colorA: new Color(0.62f, 0.50f, 0.78f, 0.42f), colorB: new Color(0.50f, 0.40f, 0.65f, 0.16f),
                    noiseStrength: 0.12f, noiseFrequency: 0.35f, seed: 1101);

                // Layer 2: motes - few, larger and fainter, slower; gives near/far contrast.
                BuildLayer(water, "Marine_Snow_Motes", snowMat,
                    rate: 10f, maxParticles: 260,
                    lifetime: new Vector2(14f, 22f), size: new Vector2(0.14f, 0.32f),
                    speed: new Vector2(0.01f, 0.05f), sink: new Vector2(-0.04f, -0.01f),
                    colorA: new Color(0.62f, 0.52f, 0.80f, 0.16f), colorB: new Color(0.50f, 0.40f, 0.65f, 0.06f),
                    noiseStrength: 0.08f, noiseFrequency: 0.2f, seed: 2203);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[UnderwaterWindowBuilder] Built underwater window and marine snow.");
        }

        static void BuildLayer(Transform parent, string name, Material mat, float rate, int maxParticles,
            Vector2 lifetime, Vector2 size, Vector2 speed, Vector2 sink, Color colorA, Color colorB,
            float noiseStrength, float noiseFrequency, uint seed)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = VolumeCentre;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 20f;                       // ambient loop; long so the loop seam never shows
            main.loop = true;
            main.prewarm = true;                       // water is already full when the scene opens
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime.x, lifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
            main.gravityModifier = 0f;                 // sinking is set explicitly below, independent of physics gravity
            main.simulationSpace = ParticleSystemSimulationSpace.World; // the submarine moves through the snow
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = maxParticles;
            main.playOnAwake = true;
            main.stopAction = ParticleSystemStopAction.None; // ambient, never stops
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate; // world space disables procedural culling anyway

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = rate;              // count ~ rate x mean lifetime fills the volume evenly

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = VolumeSize;
            shape.randomDirectionAmount = 1f;          // drift in every direction, no cone

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.y = new ParticleSystem.MinMaxCurve(sink.x, sink.y);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var noise = ps.noise;
            noise.enabled = true;                      // slow meander, like water currents
            noise.strength = noiseStrength;
            noise.frequency = noiseFrequency;
            noise.scrollSpeed = 0.1f;
            noise.damping = true;
            noise.octaveCount = 1;
            noise.quality = ParticleSystemNoiseQuality.Medium;

            var col = ps.colorOverLifetime;
            col.enabled = true;                        // fade in and out: nothing pops
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);

            ps.randomSeed = seed;
            ps.useAutoRandomSeed = false;

            var pr = go.GetComponent<ParticleSystemRenderer>();
            pr.renderMode = ParticleSystemRenderMode.Billboard;
            pr.sharedMaterial = mat;
            pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pr.receiveShadows = false;
            pr.sortingFudge = 0f;
            pr.minParticleSize = 0f;
            pr.maxParticleSize = 0.05f;               // caps fill-rate when a mote passes right by the glass

            ps.Play(true);
        }

        static Texture2D BuildDotTexture()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - r);
                    a = a * a * (3f - 2f * a);           // smooth falloff, soft edge
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            tex.Apply();
            System.IO.File.WriteAllBytes(DotPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(DotPath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(DotPath);
            imp.textureType = TextureImporterType.Default;
            imp.alphaIsTransparency = true;
            imp.sRGBTexture = true;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(DotPath);
        }

        static Material BuildSnowMaterial(Texture2D dot)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SnowMatPath);
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (mat == null) { mat = new Material(sh); AssetDatabase.CreateAsset(mat, SnowMatPath); }
            mat.shader = sh;
            mat.SetTexture("_BaseMap", dot);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);              // transparent
            mat.SetFloat("_Blend", 2f);                // additive: specks catch the faint light, never darken
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_SoftParticlesEnabled", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_BLENDMODE_ADD");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material BuildWindowMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(WindowMatPath);
            var sh = Shader.Find("UnderPressure/Glass_Env_UnderwaterWindow");
            if (mat == null) { mat = new Material(sh); AssetDatabase.CreateAsset(mat, WindowMatPath); }
            mat.shader = sh;
            mat.SetFloat("_WobbleAmount", 0.008f);
            mat.SetColor("_BreathColor", new Color(0.012f, 0.055f, 0.06f, 1f));   // dark blue-green water (matches UnderwaterWorldBuilder)
            mat.SetFloat("_BreathStrength", 0.35f);
            mat.renderQueue = -1;                      // use the shader queue (Transparent-499)
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
