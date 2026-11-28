// Builds the seabed atmosphere (MAIN_GDD: Çevre — deniz dibi atmosferi) in the open scene: a root
// "Env_SeabedAtmosphere" (SeabedAtmosphere follows the moving world) with, along the canyon route and in its
// clearings, cold-seep bubble columns, silt haze on the floor and faint bioluminescent plankton.
// Floor heights come from rays against temporary mesh colliders on the seabed (removed again).
// Menu: Tools/Under Pressure/Build Seabed Atmosphere. Re-runnable: it replaces what it built.
// Every particle module used is set explicitly (unity-vfx-game-feel: no factory defaults left unexamined).
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.EditorTools
{
    public static class SeabedAtmosphereBuilder
    {
        const string RootName = "Env_SeabedAtmosphere";
        const string WorldName = "Env_UnderwaterWorld";
        const string Dir = "Assets/Environment/Underwater";
        const string DotTexture = Dir + "/T_Env_SoftDot.png";
        const string BubbleMat = Dir + "/M_Env_MarineSnow.mat";
        const string SiltMatPath = Dir + "/M_Env_Silt.mat";
        const string PlanktonMatPath = Dir + "/M_Env_Plankton.mat";
        const string MapPath = Dir + "/World/Env_CanyonMap.asset";
        const string PrefabPath = Dir + "/World/Env_SeabedAtmosphere.prefab";

        [MenuItem("Tools/Under Pressure/Build Seabed Atmosphere")]
        public static string Build()
        {
            GameObject world = GameObject.Find(WorldName);
            var map = AssetDatabase.LoadAssetAtPath<CanyonMapData>(MapPath);
            if (world == null || map == null)
                return "missing " + (world == null ? WorldName : MapPath);

            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            var root = new GameObject(RootName);
            root.transform.SetPositionAndRotation(world.transform.position, world.transform.rotation);

            Material bubble = AssetDatabase.LoadAssetAtPath<Material>(BubbleMat);
            Material silt = ParticleMaterial(SiltMatPath, false, new Color(0.30f, 0.37f, 0.35f, 0.07f));
            Material plankton = ParticleMaterial(PlanktonMatPath, true, new Color(0.35f, 1.6f, 1.25f, 0.9f));

            // Floor rays: temporary colliders on the seabed meshes only (not the rock walls).
            var temp = new List<MeshCollider>();
            Transform seabed = world.transform.Find("Seabed");
            foreach (MeshFilter mf in seabed.GetComponentsInChildren<MeshFilter>())
                if (mf.sharedMesh != null && mf.GetComponent<Collider>() == null)
                {
                    var mc = mf.gameObject.AddComponent<MeshCollider>();
                    mc.sharedMesh = mf.sharedMesh;
                    temp.Add(mc);
                }
            Physics.SyncTransforms();

            int seeps = 0, silts = 0, planks = 0;
            var rng = new System.Random(1128);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

            // Places: along the start of the route (seen right away), then each node of the map.
            var places = new List<(Vector2 p, float radius, bool open)>
            {
                (new Vector2(-6f, 26f), 8f, false), (new Vector2(7f, 52f), 8f, false), (new Vector2(-4f, 78f), 9f, false),
            };
            foreach (CanyonMapData.Node n in map.nodes)
                places.Add((n.pos, Mathf.Max(10f, n.radius * 0.5f), n.kind == CanyonMapData.NodeKind.Clearing ||
                                                                    n.kind == CanyonMapData.NodeKind.Station));

            for (int i = 0; i < places.Count; i++)
            {
                var (p, radius, open) = places[i];
                // A seep column (two in clearings) somewhere off the centre line.
                int columns = open ? 2 : 1;
                for (int c = 0; c < columns; c++)
                {
                    Vector2 q = p + new Vector2(R(-1f, 1f), R(-1f, 1f)) * radius * 0.6f;
                    if (Floor(world.transform, q, out Vector3 at))
                    {
                        Seep(root.transform, "Seep_" + seeps.ToString("00"), at, bubble, R(0f, 1f));
                        seeps++;
                    }
                }
                // Silt haze at most places.
                if (Floor(world.transform, p, out Vector3 s))
                {
                    Silt(root.transform, "Silt_" + silts.ToString("00"), s, silt, radius);
                    silts++;
                }
                // Plankton in the open places and every other route point.
                if ((open || i % 2 == 1) && Floor(world.transform, p, out Vector3 f))
                {
                    Plankton(root.transform, "Plankton_" + planks.ToString("00"), f, plankton, radius);
                    planks++;
                }
            }

            foreach (MeshCollider mc in temp) Object.DestroyImmediate(mc);

            var atm = root.AddComponent<SeabedAtmosphere>();
            atm.followRoot = WorldName;
            // Kept as a prefab so the scene file stays small (51 particle systems would add ~120k YAML lines).
            PrefabUtility.SaveAsPrefabAssetAndConnect(root, PrefabPath, InteractionMode.AutomatedAction);
            EditorSceneManager.MarkSceneDirty(root.scene);
            EditorSceneManager.SaveScene(root.scene);
            return $"seeps {seeps}, silt {silts}, plankton {planks}";
        }

        static bool Floor(Transform world, Vector2 xz, out Vector3 at)
        {
            Vector3 top = world.TransformPoint(new Vector3(xz.x, 40f, xz.y));
            if (Physics.Raycast(top, -world.up, out RaycastHit hit, 120f))
            {
                at = hit.point;
                return true;
            }
            at = default;
            return false;
        }

        // ------------------------------------------------------------------ emitters

        // Cold seep: a thin wobbling stream of small bubbles from a crack in the floor, with an occasional burp.
        static void Seep(Transform parent, string name, Vector3 at, Material mat, float phase)
        {
            ParticleSystem ps = NewSystem(parent, name, at, Quaternion.Euler(-90f, 0f, 0f), mat);
            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.prewarm = true;
            main.startDelay = phase * 2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 10f);       // rises ~6-9 m, then fades
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.075f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.95f, 1f, 0.55f), new Color(0.7f, 0.9f, 1f, 0.85f));
            main.gravityModifier = -0.02f;                                       // buoyant: a little faster as they rise
            main.maxParticles = 90;

            var em = ps.emission;
            em.rateOverTime = 6f;
            em.SetBursts(new[] { new ParticleSystem.Burst(1.5f + phase, new ParticleSystem.MinMaxCurve(5f, 11f), 1, 0.01f) { repeatInterval = 4.5f, probability = 0.55f } });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 4f;
            shape.radius = 0.09f;

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.22f;
            noise.frequency = 0.55f;
            noise.scrollSpeed = 0.25f;
            noise.damping = true;

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.8f, 1f, 1.5f));   // they swell as the pressure drops

            Fade(ps, 0.06f, 0.75f);
        }

        // Silt haze: a few large, very faint puffs hanging and drifting just over the floor.
        static void Silt(Transform parent, string name, Vector3 at, Material mat, float radius)
        {
            ParticleSystem ps = NewSystem(parent, name, at + Vector3.up * 0.9f, Quaternion.identity, mat);
            var main = ps.main;
            main.duration = 10f;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(16f, 26f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            main.startSize = new ParticleSystem.MinMaxCurve(3f, 6.5f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.6f), new Color(0.85f, 0.9f, 0.9f, 1f));
            main.gravityModifier = 0f;
            main.maxParticles = 36;

            var em = ps.emission;
            em.rateOverTime = 1.4f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(radius * 1.6f, 1.2f, radius * 1.6f);

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.Local;
            vel.x = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);                 // a slow current along the floor
            vel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.z = new ParticleSystem.MinMaxCurve(-0.02f, 0.02f);

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 1.3f));

            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.sortingFudge = 2f;                                                  // behind the bubbles and plankton
            Fade(ps, 0.25f, 0.7f);
        }

        // Plankton: tiny cyan-green sparks that blink on and off while they drift.
        static void Plankton(Transform parent, string name, Vector3 at, Material mat, float radius)
        {
            ParticleSystem ps = NewSystem(parent, name, at + Vector3.up * 3.5f, Quaternion.identity, mat);
            var main = ps.main;
            main.duration = 6f;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3.5f, 7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.6f, 1f, 0.9f, 1f), new Color(0.4f, 0.8f, 1f, 1f));
            main.gravityModifier = 0f;
            main.maxParticles = 70;

            var em = ps.emission;
            em.rateOverTime = 8f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(radius * 1.4f, 5f, radius * 1.4f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.12f;
            noise.frequency = 0.35f;
            noise.scrollSpeed = 0.15f;
            noise.damping = true;

            // Blink: up, half down, up again, out.
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.2f, 0.42f),
                              new GradientAlphaKey(0.9f, 0.62f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
        }

        static ParticleSystem NewSystem(Transform parent, string name, Vector3 at, Quaternion rot, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at, rot);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;          // travel with the moving world
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.playOnAwake = true;
            main.stopAction = ParticleSystemStopAction.None;
            main.cullingMode = ParticleSystemCullingMode.Pause;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.maxParticleSize = 0.5f;
            return ps;
        }

        static void Fade(ParticleSystem ps, float inEnd, float outStart)
        {
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, inEnd), new GradientAlphaKey(1f, outStart), new GradientAlphaKey(0f, 1f) });
            col.color = g;
        }

        static Material ParticleMaterial(string path, bool additive, Color color)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(DotTexture));
            m.SetFloat("_Surface", 1f);                      // transparent
            m.SetFloat("_Blend", additive ? 2f : 0f);        // additive glow / alpha haze
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetColor("_BaseColor", color);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAMODULATE_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }
    }
}
