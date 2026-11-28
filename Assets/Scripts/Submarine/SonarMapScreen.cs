using System.Collections.Generic;
using UnderPressure.Power;
using UnderPressure.Sea;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The helm's sonar map screen (MAIN_GDD: Sonar minimap ekranı): a 3D, phosphor-green picture of the canyon round
    /// the submarine on the octagonal CRT between the DIFF lever and the torpedo joystick. A ping runs out from the
    /// submarine and draws the wireframe and contour lines it passes (<see cref="outTime"/>); its echo comes back and
    /// wipes the map away behind it (<see cref="backTime"/>); only the submarine stays for <see cref="pauseTime"/>. No route is drawn: the crew explores (user decision).
    /// The submarine is a clear outline with a yellow dot and a pixel "SUB" tag. North is always up (user decision
    /// 2026-11-28: the frame carries fixed K/G/D/B letters, see <see cref="SonarCompass"/>); the submarine mark turns.
    /// Without ship power the tube collapses to a bright line and goes dark, and warms up again when the power returns.
    /// </summary>
    /// <remarks>
    /// Built at start, nothing saved in the scene: a height texture made from the canyon map's distance field
    /// (<see cref="CanyonMinimap.DistanceField"/>: water low, rock high, walls in between), a terrain grid that fills
    /// the whole tube, the submarine's mark and its tag, all on the <see cref="LayerName"/> layer far below the world, seen by a camera of
    /// its own that renders into a texture shown by the tube's CRT_Helm_Sonar material. The grid stays centred on the
    /// submarine; the shader (Map_Helm_Sonar) moves the map under it. Every peer draws its own picture from the drive's
    /// simulated pose, like <see cref="CanyonMinimap"/>; nothing is networked.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class SonarMapScreen : MonoBehaviour
    {
        public const string LayerName = "SonarMap";

        [Tooltip("The canyon minimap (map data, drive and frame).")]
        public CanyonMinimap minimap;
        [Tooltip("The tube face (Screen_Sonar) with the CRT_Helm_Sonar material.")]
        public Renderer screen;
        [Tooltip("Material with the Map_Helm_Sonar shader; the mark and the tag use copies of it.")]
        public Material mapMaterial;

        [Header("Picture")]
        public Vector2Int resolution = new Vector2Int(560, 480);
        [Tooltip("Half size of the terrain square round the submarine, metres (larger than the view, so the picture fills the tube).")]
        public float range = 160f;
        [Tooltip("How far the ping travels before it turns back, metres (about the view's far corners).")]
        public float pingReach = 160f;
        [Tooltip("On: the bow always points up the screen. Off: north is up (user decision 2026-11-28: north up, the frame has K/G/D/B letters).")]
        public bool headingUp = false;
        [Tooltip("Height drawn per metre of terrain (1 = true scale).")]
        public float heightScale = 1.1f;
        [Tooltip("Camera tilt below the horizon, degrees.")]
        public float cameraPitch = 50f;
        public float cameraFov = 32f;
        [Tooltip("Camera distance as a share of what would fit the whole terrain square.")]
        public float cameraZoom = 0.42f;
        [Tooltip("Shifts the view up the screen (share of the range), so more lies ahead of the bow.")]
        public float lookAhead = 0.07f;

        [Header("Ping")]
        [Tooltip("Seconds the ping takes to reach the edge; the map is drawn behind it.")]
        public float outTime = 1.44f;
        [Tooltip("Seconds the echo takes to come back; the map is wiped away behind it.")]
        public float backTime = 2.2f;
        [Tooltip("Seconds with only the submarine on the screen before the next ping.")]
        public float pauseTime = 0.75f;

        [Header("Terrain")]
        [Tooltip("Height texture resolution, metres per texel.")]
        public float metresPerTexel = 1.25f;
        [Tooltip("Rock height above the passage floor, metres.")]
        public float rockHeight = 20f;
        [Tooltip("How far into the rock the walls climb to full height, metres.")]
        public float wallRise = 11f;
        [Tooltip("Extra height variation on the rock (peaks and pillars), metres.")]
        public float rockNoise = 12f;
        [Tooltip("Sand ripples and mounds on the passage floor, metres.")]
        public float floorNoise = 1.3f;
        [Tooltip("Grid cells across the terrain patch.")]
        [Range(64, 250)] public int gridCells = 220;

        [Header("Marks")]
        [Tooltip("Size of the submarine outline (1 = 16 m long).")]
        public float markerScale = 1.25f;
        [Tooltip("Height of the SUB tag over the submarine, metres.")]
        public float labelHeight = 21f;
        [Tooltip("Mark the station (off: the crew finds the way out; also needs the minimap's showStation).")]
        public bool showStation = false;
        [Tooltip("Ship power: the tube goes dark while the power is out. Found in the scene when empty.")]
        public PowerFuseStation power;
        [Tooltip("Where the hidden sonar scene sits, world metres (far under everything).")]
        public Vector3 rigOrigin = new Vector3(0f, -6000f, 0f);

        Transform rig, marker, label;
        Camera cam;
        RenderTexture picture;
        Texture2D heightTex;
        float[] heights;
        int hw, hh;
        Vector2 mapMin, mapSize;
        readonly List<Object> owned = new List<Object>();
        float floorAtSub;
        Material tube;
        bool shownPowered = true;
        float powerChangedAt = -100f;

        static readonly int HeightTexId = Shader.PropertyToID("_SonarHeightTex");
        static readonly int MapRectId = Shader.PropertyToID("_SonarMapRect");
        static readonly int CentreId = Shader.PropertyToID("_SonarCentre");
        static readonly int AxesId = Shader.PropertyToID("_SonarAxes");
        static readonly int PingId = Shader.PropertyToID("_SonarPing");
        static readonly int StationId = Shader.PropertyToID("_SonarStation");
        static readonly int ExtentId = Shader.PropertyToID("_SonarExtent");
        static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        static readonly int PowerScaleId = Shader.PropertyToID("_PowerScale");
        static readonly int PowerFlashId = Shader.PropertyToID("_PowerFlash");
        static readonly int PowerLevelId = Shader.PropertyToID("_PowerLevel");

        void Start()
        {
            if (minimap == null || minimap.map == null || minimap.drive == null || screen == null || mapMaterial == null)
            {
                Debug.LogWarning("SonarMapScreen: minimap (with map and drive), screen or map material missing; screen stays dark.", this);
                enabled = false;
                return;
            }
            int layer = LayerMask.NameToLayer(LayerName);
            if (layer < 0)
            {
                Debug.LogWarning($"SonarMapScreen: layer '{LayerName}' is missing (Tags and Layers); screen stays dark.", this);
                enabled = false;
                return;
            }
            BuildHeights();
            BuildRig(layer);
            if (power == null) power = FindAnyObjectByType<PowerFuseStation>();
            tube = screen.material;                     // a per-renderer copy, so the asset is never changed
            owned.Add(tube);
            tube.SetTexture(MainTexId, picture);
            LateUpdate();
        }

        // ------------------------------------------------------------------------------------------------ terrain

        void BuildHeights()
        {
            float reach = wallRise + 4f;
            float[] dist = minimap.DistanceField(metresPerTexel, out hw, out hh, reach);
            mapMin = minimap.WorldMin;
            mapSize = new Vector2(hw, hh) * metresPerTexel;
            heights = new float[hw * hh];
            for (int y = 0; y < hh; y++)
                for (int x = 0; x < hw; x++)
                {
                    int k = y * hw + x;
                    float d = dist[k] == float.MaxValue ? reach : dist[k];
                    float wx = mapMin.x + (x + 0.5f) * metresPerTexel, wz = mapMin.y + (y + 0.5f) * metresPerTexel;
                    // 0 on the passage floor, 1 a wall's rise into the rock; slightly steepened so walls read as cliffs
                    float wall = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1.5f, wallRise, d));
                    wall = Mathf.Pow(wall, 0.75f);
                    float rock = rockHeight + rockNoise * (Fbm(wx * 0.018f, wz * 0.018f) - 0.35f)
                                 + rockNoise * 0.6f * Mathf.Max(0f, Fbm(wx * 0.06f + 31f, wz * 0.06f + 7f) - 0.55f) * 3f;
                    float floor = floorNoise * (Fbm(wx * 0.035f + 101f, wz * 0.035f + 57f) - 0.5f) * 2f
                                  + 0.25f * Mathf.Sin(wx * 0.45f + Mathf.Sin(wz * 0.12f) * 2f);
                    heights[k] = Mathf.Lerp(floor, rock, wall);
                }
            TextureFormat format = SystemInfo.SupportsTextureFormat(TextureFormat.RFloat) ? TextureFormat.RFloat : TextureFormat.RHalf;
            heightTex = new Texture2D(hw, hh, format, false, true)
            {
                name = "SonarHeights", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            if (format == TextureFormat.RFloat)
                heightTex.SetPixelData(heights, 0);
            else
                heightTex.SetPixelData(ToHalf(heights), 0);
            heightTex.Apply(false, true);
            owned.Add(heightTex);
        }

        static ushort[] ToHalf(float[] src)
        {
            var dst = new ushort[src.Length];
            for (int i = 0; i < src.Length; i++) dst[i] = Mathf.FloatToHalf(src[i]);
            return dst;
        }

        static float Fbm(float x, float y)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int o = 0; o < 4; o++)
            {
                sum += Mathf.PerlinNoise(x, y) * amp;
                norm += amp;
                x *= 2.03f; y *= 2.03f; amp *= 0.5f;
            }
            return sum / norm;
        }

        float HeightAt(Vector2 map)
        {
            float fx = (map.x - mapMin.x) / metresPerTexel - 0.5f, fy = (map.y - mapMin.y) / metresPerTexel - 0.5f;
            int x0 = Mathf.Clamp(Mathf.FloorToInt(fx), 0, hw - 1), y0 = Mathf.Clamp(Mathf.FloorToInt(fy), 0, hh - 1);
            int x1 = Mathf.Min(x0 + 1, hw - 1), y1 = Mathf.Min(y0 + 1, hh - 1);
            float tx = Mathf.Clamp01(fx - x0), ty = Mathf.Clamp01(fy - y0);
            float a = Mathf.Lerp(heights[y0 * hw + x0], heights[y0 * hw + x1], tx);
            float b = Mathf.Lerp(heights[y1 * hw + x0], heights[y1 * hw + x1], tx);
            return Mathf.Lerp(a, b, ty);
        }

        // ------------------------------------------------------------------------------------------------ the rig

        void BuildRig(int layer)
        {
            rig = new GameObject("SonarMapRig").transform;
            rig.position = rigOrigin;
            owned.Add(rig.gameObject);

            Part("SonarTerrain", TerrainMesh(), mapMaterial, layer);
            marker = Part("SonarSubmarineMark", MarkerMesh(markerScale), Overlay("mark", "_SONAR_MARKER", 2450), layer);
            Material tagMat = Overlay("tag", "_SONAR_LABEL", 2460);
            Texture2D tagPixels = LabelTexture();
            owned.Add(tagPixels);
            tagMat.SetTexture("_LabelTex", tagPixels);
            label = Part("SonarSubTag", LabelMesh(tagPixels.width, tagPixels.height), tagMat, layer);

            picture = new RenderTexture(resolution.x, resolution.y, 24, RenderTextureFormat.ARGB32)
            {
                name = "SonarPicture", antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            picture.Create();
            owned.Add(picture);

            var camGo = new GameObject("SonarMapCamera");
            camGo.transform.SetParent(rig, false);
            cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 1 << layer;
            cam.targetTexture = picture;
            cam.fieldOfView = cameraFov;
            cam.allowHDR = false;
            cam.allowMSAA = true;
            cam.depth = -50f;
            cam.useOcclusionCulling = false;
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            data.requiresDepthOption = CameraOverrideOption.Off;
            data.requiresColorOption = CameraOverrideOption.Off;
        }

        Transform Part(string name, Mesh mesh, Material mat, int layer)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.SetParent(rig, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            owned.Add(mesh);
            return go.transform;
        }

        static readonly Bounds Everywhere = new Bounds(Vector3.zero, Vector3.one * 100000f);   // the shader moves vertices

        Mesh TerrainMesh()
        {
            int n = gridCells, row = n + 1;
            var v = new Vector3[row * row];
            for (int y = 0; y <= n; y++)
                for (int x = 0; x <= n; x++)
                    v[y * row + x] = new Vector3(Mathf.Lerp(-range, range, x / (float)n), 0f, Mathf.Lerp(-range, range, y / (float)n));
            var t = new int[n * n * 6];
            int i = 0;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int a = y * row + x, b = a + 1, c = a + row, d = c + 1;
                    t[i++] = a; t[i++] = c; t[i++] = b;
                    t[i++] = b; t[i++] = c; t[i++] = d;
                }
            var mesh = new Mesh { name = "SonarTerrain", indexFormat = v.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices = v;
            mesh.triangles = t;
            mesh.bounds = Everywhere;
            return mesh;
        }

        /// <summary>A copy of the map material for the marks: its own variant, drawn after the terrain and never hidden by it.</summary>
        Material Overlay(string what, string keyword, int queue)
        {
            var m = new Material(mapMaterial) { name = "Map_Helm_Sonar (" + what + ")", renderQueue = queue };
            m.EnableKeyword(keyword);
            m.SetFloat("_ZTest", (float)CompareFunction.Always);
            owned.Add(m);
            return m;
        }

        static readonly Color HullColor = new Color(0.62f, 1f, 0.66f);
        static readonly Color SailColor = new Color(0.08f, 0.38f, 0.16f);
        static readonly Color DotColor = new Color(1f, 0.82f, 0.18f);

        /// <summary>
        /// The submarine seen from above, bow along +z, 16 m long at scale 1: a bright hull with tail planes, a dark
        /// conning tower and a yellow dot on it. Later triangles draw over earlier ones (no depth test on the marks).
        /// </summary>
        static Mesh MarkerMesh(float scale)
        {
            var verts = new List<Vector3>();
            var cols = new List<Color>();
            var tris = new List<int>();
            void Fan(Vector2[] outline, float y, Color c)
            {
                int centre = verts.Count;
                Vector2 mid = Vector2.zero;
                foreach (Vector2 p in outline) mid += p;
                mid /= outline.Length;
                verts.Add(new Vector3(mid.x * scale, y, mid.y * scale)); cols.Add(c);
                foreach (Vector2 p in outline) { verts.Add(new Vector3(p.x * scale, y, p.y * scale)); cols.Add(c); }
                for (int i = 0; i < outline.Length; i++)
                {
                    tris.Add(centre); tris.Add(centre + 1 + i); tris.Add(centre + 1 + (i + 1) % outline.Length);
                }
            }
            Vector2[] Ellipse(Vector2 c, float rx, float rz, int n)
            {
                var pts = new Vector2[n];
                for (int i = 0; i < n; i++)
                {
                    float a = i * Mathf.PI * 2f / n;
                    pts[i] = c + new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * rz);
                }
                return pts;
            }
            const float lift = 2.5f;
            // hull: rounded bow, straight sides, tapering stern
            Fan(new[]
            {
                new Vector2(0f, 8f), new Vector2(1.1f, 7.4f), new Vector2(1.9f, 6f), new Vector2(2.2f, 3.5f),
                new Vector2(2.2f, -2.5f), new Vector2(1.8f, -5f), new Vector2(1.0f, -6.8f), new Vector2(0.35f, -7.6f),
                new Vector2(-0.35f, -7.6f), new Vector2(-1.0f, -6.8f), new Vector2(-1.8f, -5f), new Vector2(-2.2f, -2.5f),
                new Vector2(-2.2f, 3.5f), new Vector2(-1.9f, 6f), new Vector2(-1.1f, 7.4f),
            }, lift, HullColor);
            // tail planes
            Fan(new[] { new Vector2(0.6f, -5.4f), new Vector2(3.4f, -7.2f), new Vector2(3.4f, -8f), new Vector2(0.6f, -7.2f) }, lift, HullColor);
            Fan(new[] { new Vector2(-0.6f, -5.4f), new Vector2(-0.6f, -7.2f), new Vector2(-3.4f, -8f), new Vector2(-3.4f, -7.2f) }, lift, HullColor);
            // conning tower and the yellow dot on it
            Fan(Ellipse(new Vector2(0f, 1.6f), 1.0f, 2.3f, 12), lift + 0.3f, SailColor);
            Fan(Ellipse(new Vector2(0f, 1.6f), 0.75f, 0.75f, 10), lift + 0.6f, DotColor);
            var mesh = new Mesh { name = "SonarSubmarineMark" };
            mesh.SetVertices(verts);
            mesh.SetColors(cols);
            mesh.SetTriangles(tris, 0);
            mesh.bounds = Everywhere;
            return mesh;
        }

        // 5 x 7 pixel letters, top row first, in the torpedo screen's blocky style
        static readonly string[] Glyphs =
        {
            ".###.", "#...#", "#....", ".###.", "....#", "#...#", ".###.",   // S
            "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.",   // U
            "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####.",   // B
        };

        /// <summary>"SUB" as hard-edged pixels with a one-pixel margin (alpha = ink).</summary>
        static Texture2D LabelTexture()
        {
            const int letters = 3, gw = 5, gh = 7, gap = 1, margin = 1;
            int w = margin * 2 + letters * gw + (letters - 1) * gap, h = margin * 2 + gh;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = "SonarSubTag", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[w * h];
            for (int l = 0; l < letters; l++)
                for (int row = 0; row < gh; row++)
                    for (int col = 0; col < gw; col++)
                        if (Glyphs[l * gh + row][col] == '#')
                        {
                            int x = margin + l * (gw + gap) + col, y = h - 1 - margin - row;
                            px[y * w + x] = new Color32(255, 255, 255, 255);
                        }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return tex;
        }

        /// <summary>A quad for the tag, 1.1 m per pixel, centred, in the XY plane (turned to the camera each frame).</summary>
        static Mesh LabelMesh(int w, int h)
        {
            float hx = w * 0.55f, hy = h * 0.55f;
            var mesh = new Mesh { name = "SonarSubTag" };
            mesh.vertices = new[] { new Vector3(-hx, -hy, 0f), new Vector3(hx, -hy, 0f), new Vector3(hx, hy, 0f), new Vector3(-hx, hy, 0f) };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) };
            mesh.colors = new[] { DotColor, DotColor, DotColor, DotColor };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.bounds = Everywhere;
            return mesh;
        }

        // ------------------------------------------------------------------------------------------------ each frame

        void LateUpdate()
        {
            if (cam == null)
                return;
            if (!UpdatePower())
                return;   // tube dark: nothing to draw
            SubmarineDrive drive = minimap.drive;
            Vector3 p3 = drive.SimPosition3;
            var centre = new Vector2(p3.x, p3.z);
            float heading = drive.SimHeading * Mathf.Deg2Rad;
            Vector2 fwd = headingUp ? new Vector2(Mathf.Sin(heading), Mathf.Cos(heading)) : Vector2.up;
            Vector2 right = headingUp ? new Vector2(Mathf.Cos(heading), -Mathf.Sin(heading)) : Vector2.right;
            if (marker != null)
                marker.localRotation = headingUp ? Quaternion.identity : Quaternion.Euler(0f, drive.SimHeading, 0f);

            float floor = HeightAt(centre);
            floorAtSub = Mathf.Lerp(floorAtSub, floor, 1f - Mathf.Exp(-4f * Time.deltaTime));

            CanyonMapData map = minimap.map;
            bool station = showStation && minimap.showStation && map.Station != null;
            Vector2 stationPos = station ? map.Station.pos : Vector2.zero;

            Shader.SetGlobalTexture(HeightTexId, heightTex);
            Shader.SetGlobalVector(MapRectId, new Vector4(mapMin.x, mapMin.y, mapSize.x, mapSize.y));
            Shader.SetGlobalVector(CentreId, new Vector4(centre.x, centre.y, heightScale, floorAtSub));
            Shader.SetGlobalVector(AxesId, new Vector4(right.x, right.y, fwd.x, fwd.y));
            float cycle = Mathf.Max(0.1f, outTime) + Mathf.Max(0.1f, backTime) + Mathf.Max(0f, pauseTime);
            float t = Mathf.Repeat(Time.timeSinceLevelLoad, cycle);
            Shader.SetGlobalVector(PingId, new Vector4(pingReach, t, Mathf.Max(0.1f, outTime), Mathf.Max(0.1f, backTime)));
            Shader.SetGlobalVector(ExtentId, new Vector4(range, 0f, 0f, 0f));
            Shader.SetGlobalVector(StationId, new Vector4(stationPos.x, stationPos.y, station ? 1f : 0f, 0f));

            if (label != null)
            {
                label.localPosition = new Vector3(0f, floorAtSub * heightScale + labelHeight, 0f);
                label.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
            }

            // camera: tilted down at the submarine, following the floor height; the terrain square reaches past every edge
            float fit = range / Mathf.Tan(cameraFov * 0.5f * Mathf.Deg2Rad);
            Quaternion tilt = Quaternion.Euler(cameraPitch, 0f, 0f);
            var target = new Vector3(0f, floorAtSub * heightScale, range * lookAhead);
            cam.transform.localRotation = tilt;
            cam.transform.localPosition = target - tilt * Vector3.forward * (fit * cameraZoom);
            cam.nearClipPlane = 1f;
            cam.farClipPlane = fit * 2f + range * 2f;
            cam.fieldOfView = cameraFov;
        }

        /// <summary>
        /// Ship power on the tube (same feel as the radio and sonar screens): off = the picture squeezes into a bright
        /// line, shrinks and goes dark; on = the line opens, flickers and settles. Returns false while the tube is dark.
        /// </summary>
        bool UpdatePower()
        {
            bool on = power == null || power.Powered;
            float now = Time.unscaledTime;
            if (on != shownPowered)
            {
                shownPowered = on;
                powerChangedAt = now + (on ? Random.Range(0.2f, 0.45f) : Random.Range(0f, 0.05f));
            }
            float a = now - powerChangedAt;
            float sx = 1f, sy = 1f, flash = 0f, level = 1f;
            if (!shownPowered)
            {
                if (a < 0f) { }
                else if (a < 0.08f) { float u = a / 0.08f; sy = Mathf.Lerp(1f, 0.02f, u * u); flash = 0.6f * u; }
                else if (a < 0.26f) { float u = (a - 0.08f) / 0.18f; sy = 0.02f; sx = Mathf.Lerp(1f, 0.02f, u); flash = 0.6f * (1f - u * u); }
                else { sx = 0f; sy = 0f; level = 0f; }
            }
            else if (powerChangedAt > -50f)
            {
                if (a < 0f) { sx = 0f; sy = 0f; level = 0f; }
                else if (a < 0.07f) { float u = a / 0.07f; sy = Mathf.Lerp(0.02f, 1f, 1f - (1f - u) * (1f - u)); flash = 0.5f - 0.25f * u; }
                else if (a < 0.45f)
                {
                    float u = (a - 0.07f) / 0.38f;
                    float flick = Mathf.PerlinNoise(now * 31f, 4.2f) > 0.35f ? 1f : 0.45f;
                    level = Mathf.Lerp(flick, 1f, u * u);
                    flash = 0.25f * (1f - u);
                }
            }
            if (tube != null)
            {
                tube.SetVector(PowerScaleId, new Vector4(sx, sy, 0f, 0f));
                tube.SetFloat(PowerFlashId, flash);
                tube.SetFloat(PowerLevelId, level);
            }
            bool drawing = level > 0f || flash > 0f;
            cam.enabled = drawing;
            return drawing;
        }

        void OnDestroy()
        {
            foreach (Object o in owned)
                if (o != null)
                    Destroy(o);
            owned.Clear();
        }
    }
}
