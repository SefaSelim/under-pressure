// Builds the living underwater surroundings of the submarine's start area (environment only; no gameplay):
//  - blue-green water look (sky material colours, fog, window/snow tints, camera far clip),
//  - procedural low-poly canyon rock, seabed, boulders and fog silhouettes (layout from the level-designer pass),
//  - procedural fish / jellyfish meshes and the sea-life components (FishSchool, FishCruisers, JellyfishField),
//  - a subtle VolFx volume (grain + edge chromatic split),
//  - Env_SubExterior: bow searchlights, a wide fill and hull bubble streams that follow the submarine
//    (FollowTarget) without editing the submarine prefab,
//  - and places both prefabs in the open scene.
// Menu: Tools/Under Pressure/Build Underwater World. Re-runnable: it replaces what it built.
using System.Collections.Generic;
using UnderPressure.Sea;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.EditorTools
{
    public static partial class UnderwaterWorldBuilder
    {
        const string Root = "Assets/Environment/Underwater";
        const string WorldDir = Root + "/World";
        const string MeshAssetPath = WorldDir + "/Env_UnderwaterWorld_Meshes.asset";
        const string WorldPrefabPath = WorldDir + "/Env_UnderwaterWorld.prefab";
        const string ExteriorPrefabPath = WorldDir + "/Env_SubExterior.prefab";
        const string VolumeProfilePath = WorldDir + "/Env_Underwater_VolFx.asset";
        const string LitShader = "UnderPressure/Lit_Env_Underwater";

        // ---------- water colours (linear values written as gamma colours where Unity expects them) ----------
        // Darkened (×0.5, then ×0.65) on 2026-11-28 after the first in-game look was too bright.
        // 2026-11-28 (ocean map rebuild, user): keep the dark ocean but a little more light: the water colours are
        // about 1.6x brighter (still near-black blue-green), the world ambient and the searchlights a step up.
        static readonly Color DeepColor = new Color(0.0021f, 0.0160f, 0.0190f);
        static readonly Color HorizonColor = new Color(0.0032f, 0.0256f, 0.0310f);
        static readonly Color ShallowColor = new Color(0.0053f, 0.0490f, 0.0600f);
        static readonly Color GlowColor = new Color(0.0100f, 0.0560f, 0.0610f);
        static readonly Color FogColor = new Color(0.0032f, 0.0240f, 0.0280f);
        /// <summary>Water ambient strength of rock, sand and plants (was 2).</summary>
        const float AmbientWorld = 2.6f;
        /// <summary>PS1-style vertex snap grid for everything outside (screen cells x, y).</summary>
        static readonly Vector4 SnapRes = new Vector4(480f, 270f, 0f, 0f);
        static readonly Color WindowHaze = new Color(0.012f, 0.055f, 0.06f);   // window "breathing" tint (gamma)
        const float WindowHazeStrength = 0.35f;
        // VolFx Pixelation scale: 0.98 ≈ 317 pixel rows (0.95 ≈ 249, 0.99 ≈ 341, 1 = off).
        // The user set 0.99 and switched the component off in the Inspector (2026-11-28); kept here so a rebuild
        // does not override that. Set PixelationOn = true to bring it back.
        const float PixelationScale = 0.99f;
        const bool PixelationOn = false;
        // 2026-11-28: fog end 70 → 85 and far clip 90 → 110 so rocks come out of the water earlier and more gently
        // (the shader eases the fog and fades into the sky's own colour in each direction, see UnderwaterFog).
        const float FogStart = 12f, FogEnd = 85f, FarClip = 110f;

        // ---------- canyon layout (level-designer pass, 2026-11-28): name, type, centre, size w×h×d, yaw, rough ----------
        enum Kind { Slab, Column, Buttress, Shelf, Boulder, Talus }
        struct Piece
        {
            public string group, name; public Kind kind; public Vector3 c, size; public float yaw, rough;
            public Piece(string g, string n, Kind k, float x, float y, float z, float w, float h, float d, float yaw, float rough)
            { group = g; name = n; kind = k; c = new Vector3(x, y, z); size = new Vector3(w, h, d); this.yaw = yaw; this.rough = rough; }
        }

        static readonly Piece[] Layout =
        {
            new Piece("Seabed", "SB_TalusL", Kind.Talus, -12, -5.2f, 20, 6, 1.6f, 50, 3, 0.6f),
            new Piece("Seabed", "SB_TalusR", Kind.Talus, 12, -5.2f, 25, 6, 1.6f, 50, -4, 0.6f),
            new Piece("Canyon_Walls", "L01", Kind.Slab, -11.5f, 8, -30, 5, 30, 16, 4, 0.5f),
            new Piece("Canyon_Walls", "L02", Kind.Column, -10.5f, 10, -16, 4, 34, 8, -6, 0.6f),
            new Piece("Canyon_Walls", "L03", Kind.Slab, -11.5f, 6, -2, 5, 26, 18, 3, 0.5f),
            new Piece("Canyon_Walls", "L04", Kind.Slab, -12, 9, 14, 5, 32, 14, -8, 0.55f),
            new Piece("Canyon_Walls", "L05", Kind.Column, -10, 7, 24, 4, 28, 6, 10, 0.7f),
            new Piece("Canyon_Walls", "L06", Kind.Slab, -13, 10, 34, 6, 34, 16, -5, 0.5f),
            new Piece("Canyon_Walls", "L07", Kind.Slab, -18, 9, 58, 6, 34, 16, -15, 0.5f),
            new Piece("Canyon_Walls", "R01", Kind.Slab, 11.5f, 9, -28, 5, 32, 18, -3, 0.5f),
            new Piece("Canyon_Walls", "R02", Kind.Slab, 12, 7, -12, 5, 28, 14, 5, 0.5f),
            new Piece("Canyon_Walls", "R03", Kind.Column, 10, 9, 0, 4, 32, 7, -8, 0.65f),
            new Piece("Canyon_Walls", "R04", Kind.Slab, 12, 8, 10, 5, 30, 14, 4, 0.5f),
            new Piece("Canyon_Walls", "R05", Kind.Slab, 11.5f, 11, 22, 5, 36, 12, -6, 0.55f),
            new Piece("Canyon_Walls", "R06", Kind.Column, 11, 6, 32, 5, 26, 7, 12, 0.7f),
            new Piece("Canyon_Walls", "R07", Kind.Slab, 19, 9, 58, 6, 34, 14, 18, 0.5f),
            new Piece("Opening", "B_L", Kind.Buttress, -14, 13, 45, 8, 40, 10, 20, 0.6f),
            new Piece("Opening", "B_Lfoot", Kind.Buttress, -10.5f, -2, 43, 5, 10, 7, 25, 0.7f),
            new Piece("Opening", "B_R", Kind.Buttress, 14.5f, 12, 52, 9, 38, 11, -18, 0.6f),
            new Piece("Opening", "B_Rfoot", Kind.Buttress, 11, -2.5f, 50, 5, 9, 8, -22, 0.7f),
            new Piece("Shelf", "Sh_Wall", Kind.Slab, 21, 7, 80, 8, 40, 24, -4, 0.5f),
            new Piece("Shelf", "Sh_Slab", Kind.Shelf, 6, 11.5f, 80, 26, 3.5f, 18, -6, 0.55f),
            new Piece("Shelf", "Sh_Lip", Kind.Shelf, 4, 10.3f, 71.5f, 18, 1.5f, 2, -6, 0.7f),
            new Piece("Shelf", "Sh_LeftWall", Kind.Slab, -18, 7, 82, 6, 40, 22, 6, 0.5f),
            new Piece("Boulders", "Bo01", Kind.Boulder, -7.5f, -5.4f, 16, 3, 3, 3.5f, 30, 0.7f),
            new Piece("Boulders", "Bo02", Kind.Boulder, -8.5f, -5.6f, 19, 2, 2, 2.2f, 110, 0.8f),
            new Piece("Boulders", "Bo03", Kind.Boulder, 7.5f, -5.2f, 26, 4, 4, 3.5f, 60, 0.7f),
            new Piece("Boulders", "Bo04", Kind.Boulder, 6.5f, -5.7f, 29, 1.5f, 1.5f, 1.8f, 15, 0.8f),
            new Piece("Boulders", "Bo05", Kind.Boulder, -8, -5.3f, 38, 3.5f, 3.5f, 4, 75, 0.7f),
            new Piece("Boulders", "Bo06", Kind.Boulder, -6.5f, -5.7f, 40, 1.6f, 1.6f, 1.6f, 140, 0.8f),
            new Piece("Boulders", "Bo07", Kind.Boulder, 7.5f, -5.4f, 44, 3, 3, 3, 200, 0.7f),
            new Piece("Boulders", "Bo08", Kind.Boulder, 3, -5.6f, 60, 2, 2, 2.4f, 35, 0.75f),
            new Piece("Boulders", "Bo09", Kind.Boulder, -4, -5.5f, 58, 2.5f, 2.5f, 2.5f, 95, 0.7f),
            new Piece("Boulders", "Bo10", Kind.Boulder, -7.8f, -5.4f, -22, 3, 3, 3, 50, 0.7f),
            new Piece("Boulders", "Bo11", Kind.Boulder, 8, -5.5f, -20, 2.5f, 2.5f, 2.5f, 170, 0.75f),
            new Piece("Boulders", "Bo12", Kind.Boulder, -2, -5.6f, -30, 2, 2, 2, 80, 0.8f),
            new Piece("Silhouettes", "S1", Kind.Column, -11, 12, 66, 8, 42, 5, -30, 0.4f),
            new Piece("Silhouettes", "S2", Kind.Column, 12, 13, 67, 5, 44, 5, 10, 0.4f),
            new Piece("Silhouettes", "S3_Back", Kind.Slab, -5, 14, -50, 20, 40, 6, 15, 0.4f),
            new Piece("Silhouettes", "S4_Back", Kind.Slab, 7, 12, -58, 18, 36, 6, -20, 0.4f),
        };

        [MenuItem("Tools/Under Pressure/Build Underwater World")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(WorldDir)) AssetDatabase.CreateFolder(Root, "World");
            ApplyWaterLook();

            // One container asset for every generated mesh (replaced on each build).
            AssetDatabase.DeleteAsset(MeshAssetPath);
            s_MainMesh = null;

            // Ambient 2 (was 1, 2026-11-28): the canyon reads ahead through the window; the searchlights fade out by ~20 m.
            // 2026-11-28 (ocean map rebuild): layered rock a touch warmer; the sea floor is pale sand that reads in the dark.
            // Rocks are drawn two-sided (2026-11-28, user: faces missing from some angles; the layered shape can fold a
            // face inward): no face disappears whichever side it is seen from.
            var rockMat = LitMaterial("M_Env_Rock", new Color(0.33f, 0.36f, 0.33f), m =>
            {
                m.SetFloat("_Wrap", 0.3f); m.SetFloat("_AmbientStrength", AmbientWorld); m.SetVector("_SnapRes", SnapRes);
                m.SetFloat("_Cull", (float)CullMode.Off); m.SetFloat("_TwoSided", 1f);
            });
            // Sand: warm pale base and a greyer water ambient than the rock's teal, so it reads as sand, not moss.
            var seabedMat = LitMaterial("M_Env_Seabed", new Color(0.80f, 0.72f, 0.54f), m =>
            {
                m.SetFloat("_Wrap", 0.5f); m.SetFloat("_AmbientStrength", AmbientWorld * 1.2f); m.SetVector("_SnapRes", SnapRes);
                m.SetColor("_AmbientTop", new Color(0.10f, 0.14f, 0.135f)); m.SetColor("_AmbientBottom", new Color(0.03f, 0.035f, 0.03f));
            });
            var fishMat = LitMaterial("M_Env_Fish", new Color(0.70f, 0.80f, 0.82f), m =>
            {
                Keyword(m, "_WIGGLE", "_Wiggle", true);
                m.SetFloat("_WiggleAmp", 0.03f); m.SetFloat("_WiggleFreq", 22f); m.SetFloat("_WiggleSpeed", 14f);
                m.SetFloat("_BodyLength", 0.25f); m.SetFloat("_Sheen", 1.4f); m.SetFloat("_AmbientStrength", 1.6f);
                m.enableInstancing = true;
            });
            var bigFishMat = LitMaterial("M_Env_FishLarge", new Color(0.36f, 0.42f, 0.44f), m =>
            {
                Keyword(m, "_WIGGLE", "_Wiggle", true);
                m.SetFloat("_WiggleAmp", 0.025f); m.SetFloat("_WiggleFreq", 16f); m.SetFloat("_WiggleSpeed", 4f);
                m.SetFloat("_BodyLength", 0.25f); m.SetFloat("_Sheen", 0.6f); m.SetFloat("_AmbientStrength", 1.4f);
            });
            var jellyMat = LitMaterial("M_Env_Jellyfish", new Color(0.45f, 0.70f, 0.75f), m =>
            {
                Keyword(m, "_PULSE", "_Pulse", true);
                m.SetColor("_EmissionColor", new Color(0.04f, 0.28f, 0.32f) * 1.2f);
                m.SetFloat("_PulseAmp", 0.18f); m.SetFloat("_PulseSpeed", 1.4f); m.SetFloat("_GlowPulse", 0.6f);
                m.SetFloat("_AmbientStrength", 2f);
                m.enableInstancing = true;
            });

            var fishMesh = Save(BuildFishMesh(), "Fish");
            var jellyMesh = Save(BuildJellyMesh(), "Jellyfish");

            // ---------------- world prefab ----------------
            var world = new GameObject("Env_UnderwaterWorld");
            try
            {
                var groups = new Dictionary<string, Transform>();
                Transform Group(string n)
                {
                    if (!groups.TryGetValue(n, out var t)) { t = new GameObject(n).transform; t.SetParent(world.transform, false); groups[n] = t; }
                    return t;
                }

                var seabed = Save(BuildSeabed(), "Seabed_Main");
                AddRenderer(Group("Seabed"), "SB_Main", seabed, seabedMat, Vector3.zero, 0f, ShadowCastingMode.Off);

                int seed = 101;
                foreach (var p in Layout)
                {
                    var mesh = Save(BuildRock(p, seed++), p.name);
                    var mat = p.kind == Kind.Talus ? seabedMat : rockMat;
                    AddRenderer(Group(p.group), p.name, mesh, mat, p.c, p.yaw,
                        p.group == "Silhouettes" ? ShadowCastingMode.Off : ShadowCastingMode.On);
                }

                // The canyon network ahead (a braided maze with clearings and the station), with its own life.
                BuildNetwork(world.transform, Group, rockMat, seabedMat, fishMesh, fishMat, bigFishMat, jellyMesh, jellyMat);

                // Sea life.
                var life = Group("Life");
                AddSchool(life, "School_A", fishMesh, fishMat, new Vector3(-5, 3, 22), new Vector3(10, 5, 14), 30, 301);
                AddSchool(life, "School_B", fishMesh, fishMat, new Vector3(5, -1.5f, 34), new Vector3(10, 5, 12), 36, 302);
                AddSchool(life, "School_C", fishMesh, fishMat, new Vector3(0, 5, -22), new Vector3(12, 6, 12), 24, 303);
                AddSchool(life, "School_D", fishMesh, fishMat, new Vector3(-2, -2.5f, 50), new Vector3(12, 6, 14), 40, 304);

                var cruisers = new GameObject("Cruisers").AddComponent<FishCruisers>();
                cruisers.transform.SetParent(life, false);
                cruisers.transform.localPosition = new Vector3(0, 1.5f, 28);
                cruisers.fishMesh = fishMesh; cruisers.material = bigFishMat; cruisers.count = 3; cruisers.seed = 7;
                cruisers.travel = true;   // the start-area life travels with the submarine (moved ahead once left behind)

                var jellies = new GameObject("Jellyfish").AddComponent<JellyfishField>();
                jellies.transform.SetParent(life, false);
                jellies.transform.localPosition = new Vector3(0, 4, 30);
                jellies.jellyMesh = jellyMesh; jellies.material = jellyMat; jellies.count = 9;
                jellies.areaSize = new Vector3(14, 10, 50); jellies.seed = 21;
                jellies.travel = true;

                // 2026-11-28 (user): now and then a big fish crosses in front of the bow, all along the way: groups that
                // travel with the submarine (moved ahead once left behind) and swim side to side across the passage.
                for (int k = 0; k < 2; k++)
                {
                    var crossers = new GameObject("BigFish_Crossing_" + k).AddComponent<FishCruisers>();
                    crossers.transform.SetParent(life, false);
                    crossers.transform.localPosition = new Vector3(0f, 2.5f + k * 1.5f, 40f + k * 25f);
                    crossers.fishMesh = fishMesh; crossers.material = bigFishMat; crossers.count = 1; crossers.seed = 61 + k;
                    crossers.sizeRange = new Vector2(12f, 20f);                // 3-5 m
                    crossers.radiusXRange = new Vector2(8f, 11f);              // across the passage
                    crossers.radiusZRange = new Vector2(2f, 5f);
                    crossers.periodRange = new Vector2(26f, 38f);
                    crossers.travel = true; crossers.travelBehind = 30f; crossers.travelAhead = new Vector2(38f + k * 12f, 52f + k * 12f);
                }

                // Distant geometry fades into the sky's water colour (shader globals from the sky material).
                world.AddComponent<UnderwaterFog>().sky = AssetDatabase.LoadAssetAtPath<Material>(Root + "/M_Env_UnderwaterSky.mat");

                // Subtle VolFx look (whole screen).
                var volGo = new GameObject("Env_Underwater_Volume");
                volGo.transform.SetParent(world.transform, false);
                var vol = volGo.AddComponent<Volume>();
                vol.isGlobal = true; vol.priority = 5; vol.sharedProfile = BuildVolumeProfile();

                PrefabUtility.SaveAsPrefabAsset(world, WorldPrefabPath);
            }
            finally { Object.DestroyImmediate(world); }

            BuildExteriorPrefab();
            AssetDatabase.SaveAssets();
            PlaceInScene();
            Debug.Log("[UnderwaterWorldBuilder] Built underwater world.");
        }

        // ================= water look =================
        static void ApplyWaterLook()
        {
            var sky = AssetDatabase.LoadAssetAtPath<Material>(Root + "/M_Env_UnderwaterSky.mat");
            if (sky != null)
            {
                sky.SetColor("_DeepColor", DeepColor.gamma);
                sky.SetColor("_HorizonColor", HorizonColor.gamma);
                sky.SetColor("_ShallowColor", ShallowColor.gamma);
                sky.SetColor("_GlowColor", GlowColor.gamma);
                EditorUtility.SetDirty(sky);
            }
            var window = AssetDatabase.LoadAssetAtPath<Material>(Root + "/M_Env_UnderwaterWindow.mat");
            if (window != null) { window.SetColor("_BreathColor", WindowHaze); window.SetFloat("_BreathStrength", WindowHazeStrength); EditorUtility.SetDirty(window); }
            var snow = AssetDatabase.LoadAssetAtPath<Material>(Root + "/M_Env_MarineSnow.mat");
            if (snow != null) { snow.SetColor("_BaseColor", new Color(0.55f, 0.70f, 0.72f)); EditorUtility.SetDirty(snow); }

            RenderSettings.fogColor = FogColor.gamma;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = FogStart;
            RenderSettings.fogEndDistance = FogEnd;
            var cam = Camera.main;
            if (cam != null) { cam.farClipPlane = FarClip; EditorUtility.SetDirty(cam); }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        // ================= exterior (follows the submarine) =================
        static void BuildExteriorPrefab()
        {
            var root = new GameObject("Env_SubExterior");
            try
            {
                root.AddComponent<FollowTarget>();
                // Bow searchlights outside the hull, slightly down and toed out, cool white.
                // 2026-11-28: brighter and farther (28, 52 m) with a soft cone edge (inner 8°), see AddSpot.
                // 2026-11-28 (ocean map rebuild): 28 to 36, 52 to 58 m, aimed a little lower (7 to 10 degrees) so the
                // sand and the seagrass ahead catch the light.
                AddSpot(root.transform, "Searchlight_Port", new Vector3(-1.3f, 0.6f, 6.9f), new Vector3(10f, -5f, 0f), 46f, 36f, 58f, LightShadows.Soft);
                AddSpot(root.transform, "Searchlight_Starboard", new Vector3(1.3f, 0.6f, 6.9f), new Vector3(10f, 5f, 0f), 46f, 36f, 58f, LightShadows.None);
                // Wide, weak fill so near rock passing the glass stays readable (6.5 to 8, 20 to 24 m).
                AddSpot(root.transform, "Bow_Wide_Fill", new Vector3(0f, 2.2f, 6.6f), new Vector3(6f, 0f, 0f), 130f, 8f, 24f, LightShadows.None);
                // Visible light in the water in front of each searchlight (2026-11-28: the lit water near the bow
                // should read): an additive cone, strongest at the lamp, gone after ~18 m.
                AddBeam(root.transform.Find("Searchlight_Port"), 18f, 24f);
                AddBeam(root.transform.Find("Searchlight_Starboard"), 18f, 24f);

                var snowMat = AssetDatabase.LoadAssetAtPath<Material>(Root + "/M_Env_MarineSnow.mat");
                AddBubbles(root.transform, "Bubbles_BowPort", new Vector3(-1.4f, -0.6f, 7.3f), snowMat, 501);
                AddBubbles(root.transform, "Bubbles_BowStarboard", new Vector3(1.4f, -0.6f, 7.3f), snowMat, 502);
                AddBubbles(root.transform, "Bubbles_Aft", new Vector3(0f, 3.2f, -7.5f), snowMat, 503);
                PrefabUtility.SaveAsPrefabAsset(root, ExteriorPrefabPath);
            }
            finally { Object.DestroyImmediate(root); }
        }

        static void AddSpot(Transform parent, string name, Vector3 pos, Vector3 euler, float angle, float intensity, float range, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = new Color(0.82f, 0.95f, 1f);
            l.intensity = intensity; l.range = range;
            l.spotAngle = angle; l.innerSpotAngle = name.StartsWith("Searchlight") ? 8f : angle * 0.45f;
            l.shadows = shadows; l.shadowStrength = 0.9f; l.shadowNearPlane = 0.5f;
            l.lightmapBakeType = LightmapBakeType.Realtime;
            var ad = go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>();
            ad.softShadowQuality = UnityEngine.Rendering.Universal.SoftShadowQuality.Medium;
        }

        static void AddBeam(Transform lamp, float length, float halfAngle)
        {
            if (lamp == null) return;
            const string path = Root + "/M_Env_SearchlightBeam.mat";
            var sh = Shader.Find("UnderPressure/Beam_Env_Underwater");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(sh); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = sh;
            mat.SetColor("_Color", new Color(0.55f, 0.78f, 0.85f));
            // Soft beam (2026-11-28): fainter, softer sides, slow fade-in, thins near the camera, drifts.
            mat.SetFloat("_Intensity", 0.18f);
            mat.SetFloat("_Falloff", 2.2f);
            mat.SetFloat("_EdgeSoftness", 3f);
            mat.SetFloat("_StartFade", 0.25f);
            mat.SetFloat("_NearFade", 5f);
            mat.SetFloat("_Drift", 0.35f);
            EditorUtility.SetDirty(mat);
            var go = new GameObject("Beam");
            go.transform.SetParent(lamp, false);
            float r = Mathf.Tan(halfAngle * Mathf.Deg2Rad) * length;
            go.transform.localScale = new Vector3(r, r, length);
            go.AddComponent<MeshFilter>().sharedMesh = Save(ConeMesh(24, 6), "Searchlight_Beam_" + lamp.name);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        /// <summary>Open cone along +Z: apex at the origin, rim of radius 1 at z = 1; uv.y = distance share.</summary>
        static Mesh ConeMesh(int seg, int rings)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int j = 0; j <= rings; j++)
            {
                float z = j / (float)rings;
                for (int i = 0; i <= seg; i++)
                {
                    float a = i * Mathf.PI * 2f / seg;
                    var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    v.Add(dir * z + Vector3.forward * z);
                    n.Add((dir - Vector3.forward).normalized);
                    uv.Add(new Vector2(i / (float)seg, z));
                }
            }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < seg; i++)
                {
                    int a = j * (seg + 1) + i, b = a + 1, c = a + seg + 1, d = c + 1;
                    tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d);
                }
            var m = new Mesh();
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }

        static void AddBubbles(Transform parent, string name, Vector3 pos, Material mat, uint seed)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 9f; main.loop = true; main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 1f, 1f, 0.55f), new Color(0.7f, 0.9f, 0.95f, 0.25f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;   // bubbles stay behind when the boat moves
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 220; main.playOnAwake = true;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var em = ps.emission;
            em.rateOverTime = 3f;                                          // a trickle...
            em.SetBursts(new[] { new ParticleSystem.Burst(1.5f, 18, 30, 1, 0.01f), new ParticleSystem.Burst(6.2f, 10, 20, 1, 0.01f) }); // ...and puffs
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = 0.15f;
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0f, 0f); vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.y = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);           // bubbles rise
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.25f; noise.frequency = 0.8f; noise.scrollSpeed = 0.4f; noise.damping = true;
            var size = ps.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 1.4f)); // expand as they rise
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            ps.randomSeed = seed; ps.useAutoRandomSeed = false;
            var pr = go.GetComponent<ParticleSystemRenderer>();
            pr.sharedMaterial = mat; pr.shadowCastingMode = ShadowCastingMode.Off; pr.receiveShadows = false; pr.maxParticleSize = 0.05f;
            ps.Play(true);
        }

        // ================= VolFx =================
        static VolumeProfile BuildVolumeProfile()
        {
            AssetDatabase.DeleteAsset(VolumeProfilePath);
            var prof = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(prof, VolumeProfilePath);
            var grain = prof.Add<VolFx.GrainVol>(false);
            grain.m_Grain.Override(0.12f);
            grain.m_Fps.Override(24);
            grain.m_GainTex.Override(VolFx.GrainPass.GrainTex.Grain_Thin_A);
            var chroma = prof.Add<VolFx.ChromaticVol>(false);
            chroma._Radial.Override(0.012f);
            chroma._Weight.Override(1f);
            // Light pixelation (~317 rows of square pixels at any resolution): fits the low-poly look,
            // gauges and the rulebook stay readable. Grid stays 1 (no gaps between pixels).
            var pix = prof.Add<VolFx.PixelationVol>(false);
            pix.m_Scale.Override(PixelationScale);
            pix.m_Roundness.Override(0f);
            pix.m_Grid.Override(1f);
            pix.active = PixelationOn;
            foreach (var c in prof.components) { c.name = c.GetType().Name; AssetDatabase.AddObjectToAsset(c, prof); }
            EditorUtility.SetDirty(prof);
            return prof;
        }

        // ================= scene =================
        static void PlaceInScene()
        {
            Ensure(WorldPrefabPath, "Env_UnderwaterWorld");
            Ensure(ExteriorPrefabPath, "Env_SubExterior");
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        static void Ensure(string path, string name)
        {
            if (GameObject.Find(name) != null) return;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, EditorSceneManager.GetActiveScene());
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        // ================= helpers =================
        static Material LitMaterial(string name, Color baseColor, System.Action<Material> setup)
        {
            string path = WorldDir + "/" + name + ".mat";
            var sh = Shader.Find(LitShader);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
            m.shader = sh;
            m.SetColor("_BaseColor", baseColor);
            m.SetColor("_AmbientTop", new Color(0.05f, 0.18f, 0.20f));
            m.SetColor("_AmbientBottom", new Color(0.012f, 0.035f, 0.04f));
            m.SetFloat("_AmbientStrength", 1f);
            setup?.Invoke(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        static void Keyword(Material m, string keyword, string prop, bool on)
        {
            m.SetFloat(prop, on ? 1f : 0f);
            if (on) m.EnableKeyword(keyword); else m.DisableKeyword(keyword);
        }

        // The first generated mesh becomes the asset; every other mesh is stored inside it as a sub-asset.
        static Mesh s_MainMesh;
        // 2026-11-28: the generated meshes are stored compactly (float position, 8-bit normal, 8-bit colour: 20 bytes a
        // vertex instead of 40), so the mesh asset stays small enough for git.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct PackedVertex { public Vector3 pos; public sbyte nx, ny, nz, nw; public Color32 col; }

        static void Compact(Mesh m)
        {
            Vector3[] v = m.vertices;
            if (v.Length == 0) return;
            Vector3[] n = m.normals; Color[] c = m.colors;
            bool hasN = n != null && n.Length == v.Length, hasC = c != null && c.Length == v.Length;
            var data = new PackedVertex[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                Vector3 nn = hasN ? n[i] : Vector3.up;
                data[i] = new PackedVertex
                {
                    pos = v[i],
                    nx = (sbyte)Mathf.RoundToInt(Mathf.Clamp(nn.x, -1f, 1f) * 127f), ny = (sbyte)Mathf.RoundToInt(Mathf.Clamp(nn.y, -1f, 1f) * 127f),
                    nz = (sbyte)Mathf.RoundToInt(Mathf.Clamp(nn.z, -1f, 1f) * 127f), nw = 0,
                    col = hasC ? (Color32)c[i] : new Color32(255, 255, 255, 255),
                };
            }
            int subs = m.subMeshCount;
            var indices = new int[subs][]; var topo = new MeshTopology[subs];
            for (int sm = 0; sm < subs; sm++) { indices[sm] = m.GetIndices(sm); topo[sm] = m.GetTopology(sm); }
            Bounds bounds = m.bounds;
            m.SetVertexBufferParams(v.Length,
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4));
            m.SetVertexBufferData(data, 0, 0, v.Length);
            m.subMeshCount = subs;
            for (int sm = 0; sm < subs; sm++) m.SetIndices(indices[sm], topo[sm], sm, false);
            m.bounds = bounds;
        }

        static Mesh Save(Mesh mesh, string name)
        {
            mesh.name = name;
            Compact(mesh);
            if (s_MainMesh == null) { AssetDatabase.CreateAsset(mesh, MeshAssetPath); s_MainMesh = mesh; }
            else AssetDatabase.AddObjectToAsset(mesh, s_MainMesh);
            return mesh;
        }

        static void AddRenderer(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, float yaw, ShadowCastingMode shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat; r.shadowCastingMode = shadows; r.receiveShadows = true;
            // Not static: the whole environment moves past the submarine at runtime (SubmarineDrive).
        }

        static void AddSchool(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 area, int count, int seed)
        {
            var s = new GameObject(name).AddComponent<FishSchool>();
            s.transform.SetParent(parent, false);
            s.transform.localPosition = pos;
            s.fishMesh = mesh; s.material = mat; s.count = count; s.areaSize = area; s.seed = seed;
            s.travel = parent.name == "Life";   // start-area schools travel with the submarine; clearing schools stay
        }

        // ---------- noise ----------
        static float Hash(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + z * 2147483647 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (h ^ (h >> 16)) / 4294967295f;
            }
        }

        static float ValueNoise(Vector3 p, int seed)
        {
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
            Vector3 f = new Vector3(p.x - x, p.y - y, p.z - z);
            f = new Vector3(f.x * f.x * (3 - 2 * f.x), f.y * f.y * (3 - 2 * f.y), f.z * f.z * (3 - 2 * f.z));
            float L(float a, float b, float t) => a + (b - a) * t;
            float c000 = Hash(x, y, z, seed), c100 = Hash(x + 1, y, z, seed), c010 = Hash(x, y + 1, z, seed), c110 = Hash(x + 1, y + 1, z, seed);
            float c001 = Hash(x, y, z + 1, seed), c101 = Hash(x + 1, y, z + 1, seed), c011 = Hash(x, y + 1, z + 1, seed), c111 = Hash(x + 1, y + 1, z + 1, seed);
            return L(L(L(c000, c100, f.x), L(c010, c110, f.x), f.y), L(L(c001, c101, f.x), L(c011, c111, f.x), f.y), f.z);
        }

        static float Fbm(Vector3 p, int seed)
        {
            float v = 0f, a = 0.5f;
            for (int i = 0; i < 3; i++) { v += a * ValueNoise(p, seed + i * 17); p *= 2.07f; a *= 0.5f; }
            return v / 0.875f;
        }

        // ---------- rock ----------
        static Mesh BuildRock(Piece pc, int seed)
        {
            Vector3 s = pc.size;
            float cell = pc.kind == Kind.Boulder ? 0.6f : 2.4f;
            int nx = Mathf.Clamp(Mathf.RoundToInt(s.x / cell), 2, 14);
            int ny = Mathf.Clamp(Mathf.RoundToInt(s.y / cell), 2, 16);
            int nz = Mathf.Clamp(Mathf.RoundToInt(s.z / cell), 2, 14);
            // How round: boulders/talus become blobs; slabs keep blocky cliff faces.
            float round = pc.kind == Kind.Boulder ? 0.9f : pc.kind == Kind.Talus ? 0.75f : pc.kind == Kind.Shelf ? 0.25f : 0.35f;
            float minDim = Mathf.Min(s.x, Mathf.Min(s.y, s.z));
            float amp = pc.rough * (pc.kind == Kind.Boulder ? 0.22f * minDim : Mathf.Min(0.35f * minDim, 2.2f));

            var tris = new List<Vector3>();
            void Face(Vector3 o, Vector3 u, Vector3 v, int nu, int nv)
            {
                var grid = new Vector3[(nu + 1) * (nv + 1)];
                for (int j = 0; j <= nv; j++)
                    for (int i = 0; i <= nu; i++)
                        grid[j * (nu + 1) + i] = Shape(o + u * ((float)i / nu) + v * ((float)j / nv));
                for (int j = 0; j < nv; j++)
                    for (int i = 0; i < nu; i++)
                    {
                        Vector3 a = grid[j * (nu + 1) + i], b = grid[j * (nu + 1) + i + 1], c = grid[(j + 1) * (nu + 1) + i], d = grid[(j + 1) * (nu + 1) + i + 1];
                        tris.Add(a); tris.Add(c); tris.Add(b);
                        tris.Add(b); tris.Add(c); tris.Add(d);
                    }
            }
            // q: point on the unit cube [-0.5, 0.5]^3.
            Vector3 Shape(Vector3 q)
            {
                Vector3 dir = q.normalized;
                Vector3 sphere = dir * 0.5f;
                Vector3 blended = Vector3.Lerp(q, sphere * 1.15f, round);
                Vector3 p = Vector3.Scale(blended, s);
                Vector3 np = p * (1f / Mathf.Max(3f, minDim * 0.9f));
                float n = Fbm(np + new Vector3(seed * 1.7f, 0, 0), seed) * 2f - 1f;
                // Sedimentary layers (2026-11-28, after canyon-wall photos): the cliff is a stack of beds about 2.2 m
                // thick; each bed sticks out or sits back by its own amount, so the wall reads as ledges and recesses.
                float strata = 0f;
                if (pc.kind != Kind.Boulder && pc.kind != Kind.Talus)
                {
                    float bedY = p.y / 2.2f + Fbm(new Vector3(p.x * 0.05f, 0f, p.z * 0.05f), seed + 9) * 0.8f;   // beds dip and wander a little
                    int bed = Mathf.FloorToInt(bedY);
                    float inBed = bedY - bed;
                    float jut = Hash(bed, seed, 3, 41) * 2f - 1f;                                                  // this bed sticks out (+) or sits back
                    float lip = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.18f, inBed)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.82f, 1f, inBed));
                    strata = (0.55f * jut * lip - 0.25f * (1f - lip)) * pc.rough;
                }
                Vector3 outward = Vector3.Scale(dir, new Vector3(1f / s.x, 1f / s.y, 1f / s.z)).normalized;
                return p + outward * (n * amp + strata * Mathf.Min(amp * 2.2f, 3.2f));
            }
            Vector3 X = Vector3.right, Y = Vector3.up, Z = Vector3.forward;
            Vector3 h = new Vector3(-0.5f, -0.5f, -0.5f);
            Face(h, Z, Y, nz, ny);                                   // -X
            Face(new Vector3(0.5f, -0.5f, 0.5f), -Z, Y, nz, ny);     // +X
            Face(new Vector3(0.5f, -0.5f, -0.5f), -X, Y, nx, ny);    // -Z
            Face(new Vector3(-0.5f, -0.5f, 0.5f), X, Y, nx, ny);     // +Z
            Face(new Vector3(-0.5f, 0.5f, -0.5f), Z, X, nz, nx);     // +Y
            Face(new Vector3(-0.5f, -0.5f, 0.5f), -Z, X, nz, nx);    // -Y
            return FlatMesh(tris, seed, pc.kind == Kind.Talus);
        }

        // ---------- seabed ----------
        static Mesh BuildSeabed()
        {
            const float x0 = -45f, x1 = 45f, z0 = -65f, z1 = 125f, cell = 2.5f;
            int nx = Mathf.RoundToInt((x1 - x0) / cell), nz = Mathf.RoundToInt((z1 - z0) / cell);
            var hgt = new Vector3[(nx + 1) * (nz + 1)];
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell;
                    float baseY = -6f + Mathf.Clamp01((z - 60f) / 20f) * (SeabedY + 6f);   // trench for the shelf descent, down to the network floor
                    bool nearHull = Mathf.Abs(x) < 8f && z > -14f && z < 12f;
                    float amp = nearHull ? 0.2f : 0.8f;
                    float n = Fbm(new Vector3(x * 0.08f, 0f, z * 0.08f), 77) * 2f - 1f;
                    // Rises gently toward the canyon walls (talus apron).
                    float rise = Mathf.Clamp01((Mathf.Abs(x) - 9f) / 14f) * 3.5f;
                    // The start canyon's own sides (2026-11-28): the same continuous canyon side as in the network,
                    // just outside the hand-placed wall rocks, and behind the start.
                    float startHalf = z < 45f ? 10.5f : z < 85f ? Mathf.Lerp(10.5f, 16f, Mathf.InverseLerp(45f, 60f, z)) : Mathf.Lerp(16f, 13.5f, Mathf.InverseLerp(85f, 100f, z));
                    float sdStart = Mathf.Max(Mathf.Abs(x) - startHalf, -40f - z);
                    hgt[j * (nx + 1) + i] = new Vector3(x, baseY + n * amp + rise + SandRipple(x, z) + CliffLift(x, z, sdStart), z);
                }
            var tris = new List<Vector3>();
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    Vector3 a = hgt[j * (nx + 1) + i], b = hgt[j * (nx + 1) + i + 1], c = hgt[(j + 1) * (nx + 1) + i], d = hgt[(j + 1) * (nx + 1) + i + 1];
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            return CanyonGroundMesh(tris);
        }

        // Split every triangle (flat facets), colour each facet: darker low down and on overhangs,
        // a little lighter silt on up-facing facets, plus noise so it is not uniform.
        static Mesh FlatMesh(List<Vector3> tris, int seed, bool sediment)
        {
            var verts = new Vector3[tris.Count];
            var norms = new Vector3[tris.Count];
            var cols = new Color[tris.Count];
            var idx = new int[tris.Count];
            for (int t = 0; t < tris.Count; t += 3)
            {
                Vector3 a = tris[t], b = tris[t + 1], c = tris[t + 2];
                Vector3 n = Vector3.Cross(b - a, c - a).normalized;
                Vector3 mid = (a + b + c) / 3f;
                float k = Fbm(mid * 0.35f, seed + 5);
                float up = Mathf.Clamp01(n.y);
                float shade = Mathf.Lerp(0.72f, 1.12f, k);
                Color col = new Color(shade, shade * 1.02f, shade * 0.98f);
                if (n.y < -0.3f) col *= 0.75f;                                    // overhang undersides
                if (up > 0.6f) col = Color.Lerp(col, new Color(1.10f, 1.12f, 0.98f), sediment ? 0.6f : 0.35f); // silt on ledges
                if (!sediment)
                {
                    // rock beds: each layer its own tone (pale grey-buff, darker grey-green), as on real canyon walls
                    int bed = Mathf.FloorToInt(mid.y / 1.9f + Fbm(new Vector3(mid.x * 0.08f, 0f, mid.z * 0.08f), seed + 13) * 0.7f);
                    float tone = Hash(bed, seed, 7, 59);
                    col *= Mathf.Lerp(0.78f, 1.18f, tone);
                    col = Color.Lerp(col, new Color(col.r * 1.08f, col.g * 1.02f, col.b * 0.9f), tone > 0.6f ? 0.6f : 0f);
                }
                for (int k2 = 0; k2 < 3; k2++) { verts[t + k2] = tris[t + k2]; norms[t + k2] = n; cols[t + k2] = col; idx[t + k2] = t + k2; }
            }
            var m = new Mesh { indexFormat = verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.vertices = verts; m.normals = norms; m.colors = cols; m.SetTriangles(idx, 0);
            m.RecalculateBounds();
            return m;
        }

        // ---------- fish (≈0.25 m, head +Z) ----------
        static Mesh BuildFishMesh()
        {
            Vector3 nose = new Vector3(0, 0, 0.13f);
            Vector3 top = new Vector3(0, 0.045f, 0.02f), bot = new Vector3(0, -0.04f, 0.02f);
            Vector3 left = new Vector3(-0.028f, 0, 0.02f), right = new Vector3(0.028f, 0, 0.02f);
            Vector3 tTop = new Vector3(0, 0.016f, -0.08f), tBot = new Vector3(0, -0.014f, -0.08f);
            Vector3 tL = new Vector3(-0.01f, 0, -0.08f), tR = new Vector3(0.01f, 0, -0.08f);
            Vector3 finT = new Vector3(0, 0.055f, -0.13f), finB = new Vector3(0, -0.045f, -0.13f), finM = new Vector3(0, 0, -0.105f);
            Vector3 dorsal = new Vector3(0, 0.07f, -0.01f);
            var tris = new List<Vector3>();
            void T(Vector3 a, Vector3 b, Vector3 c) { tris.Add(a); tris.Add(b); tris.Add(c); }
            void T2(Vector3 a, Vector3 b, Vector3 c) { T(a, b, c); T(a, c, b); }      // double-sided fin
            // head
            T(nose, top, right); T(nose, right, bot); T(nose, bot, left); T(nose, left, top);
            // body
            T(top, tTop, right); T(right, tTop, tR); T(right, tR, bot); T(bot, tR, tBot);
            T(bot, tBot, left); T(left, tBot, tL); T(left, tL, top); T(top, tL, tTop);
            // tail fin and dorsal fin
            T2(tTop, finT, finM); T2(tBot, finM, finB); T2(tTop, finM, tBot);
            T2(top, dorsal, tTop);
            var m = FlatMesh(tris, 9, false);
            // Countershading: dark back, pale belly.
            var cols = m.colors; var v = m.vertices;
            for (int i = 0; i < cols.Length; i++) { float k = Mathf.InverseLerp(0.05f, -0.04f, v[i].y); cols[i] = Color.Lerp(new Color(0.45f, 0.55f, 0.58f), new Color(1.15f, 1.15f, 1.1f), k); }
            m.colors = cols;
            return m;
        }

        // ---------- jellyfish (bell r≈0.5, tentacles to y -0.9) ----------
        static Mesh BuildJellyMesh()
        {
            const int seg = 10;
            var tris = new List<Vector3>();
            void T(Vector3 a, Vector3 b, Vector3 c) { tris.Add(a); tris.Add(b); tris.Add(c); tris.Add(a); tris.Add(c); tris.Add(b); } // translucent look: both sides
            float[] ringY = { 0.42f, 0.33f, 0.18f, 0.0f };
            float[] ringR = { 0.0f, 0.28f, 0.45f, 0.5f };
            Vector3 P(int ring, int k) { float a = k * Mathf.PI * 2f / seg; return new Vector3(Mathf.Cos(a) * ringR[ring], ringY[ring], Mathf.Sin(a) * ringR[ring]); }
            for (int r = 0; r < ringY.Length - 1; r++)
                for (int k = 0; k < seg; k++)
                {
                    if (r == 0) { T(P(0, 0), P(1, k + 1), P(1, k)); continue; }
                    T(P(r, k), P(r, k + 1), P(r + 1, k)); T(P(r, k + 1), P(r + 1, k + 1), P(r + 1, k));
                }
            // Tentacles: thin ribbons with a slight kink.
            for (int k = 0; k < 6; k++)
            {
                float a = k * Mathf.PI * 2f / 6f + 0.3f;
                Vector3 b = new Vector3(Mathf.Cos(a) * 0.32f, 0.02f, Mathf.Sin(a) * 0.32f);
                Vector3 side = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)) * 0.025f;
                Vector3 mid = b + new Vector3(Mathf.Cos(a) * 0.06f, -0.45f, Mathf.Sin(a) * 0.06f);
                Vector3 tip = b + new Vector3(-Mathf.Cos(a) * 0.04f, -0.9f, -Mathf.Sin(a) * 0.04f);
                T(b - side, b + side, mid - side); T(b + side, mid + side, mid - side);
                T(mid - side, mid + side, tip);
            }
            var m = FlatMesh(tris, 11, false);
            var cols = m.colors; var v = m.vertices;
            for (int i = 0; i < cols.Length; i++) cols[i] = v[i].y < 0f ? new Color(0.7f, 0.85f, 0.9f) : new Color(1f, 1f, 1f);
            m.colors = cols;
            return m;
        }
    }
}
