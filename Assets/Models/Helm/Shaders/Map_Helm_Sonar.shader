// Map_Helm_Sonar - the 3D sonar picture behind the helm's sonar screen (MAIN_GDD: Sonar minimap ekranı). Drawn only by the
// sonar map camera into a render texture; CRT_Helm_Sonar then shows that texture on the tube.
// Three kinds of mesh share it (SonarMapScreen builds them; variants: none, _SONAR_MARKER, _SONAR_LABEL):
//   terrain (no keyword) - a flat square grid round the submarine (object x/z in metres, the sub at 0,0); the vertex
//                          shader looks the canyon up under each vertex and lifts it to the rock height.
//   _SONAR_MARKER        - the submarine's mark at the centre, object space, coloured by vertex colour.
//   _SONAR_LABEL         - the "SUB" tag: a camera-facing quad, pixel text from _LabelTex tinted by vertex colour.
// Each cycle a ping runs out from the centre and the map appears where it has passed (a short flash, then a steady
// glow; walls that face the submarine answer brightest). Then a fainter echo ring comes back to the centre and the map
// behind it is wiped away in patches, until only the submarine is left on a black tube; after a pause the next ping
// draws the map again. The map is made by the waves. Globals (_Sonar*) are set every frame by SonarMapScreen.
// Pipeline: URP 17 forward, Unity 6000.6; drawn once per frame into a 560 x 480 texture (one vertex texture fetch).
// Author: Mahmut Berk Yaman with Claude Code, 2026-11-28.
Shader "UnderPressure/Map_Helm_Sonar"
{
    Properties
    {
        [Header(Colours)]
        [HDR] _LineColor  ("Line colour (lit)", Color) = (0.28, 0.87, 0.41, 1)
        [HDR] _HotColor   ("Hot colour (station mark)", Color) = (0.75, 1.0, 0.77, 1)
        _FillColor        ("Rock face fill", Color) = (0.035, 0.16, 0.09, 1)
        _Revealed         ("Line brightness once the ping has passed", Range(0, 1)) = 0.5
        [Header(Lines)]
        _GridStep         ("Wire grid step (m)", Float) = 9
        _ContourStep      ("Contour step (m of height)", Float) = 2.2
        _LineWidth        ("Line width (pixels)", Range(0.3, 3)) = 1.0
        [Header(Ping)]
        _Decay            ("Flash fade after the front (s)", Float) = 0.6
        _WipeWidth        ("Echo wipe band (m)", Float) = 30
        _WipeGrain        ("Wipe patch size (m)", Float) = 4
        _FrontWidth       ("Ping front width (m)", Float) = 2.5
        _FrontStrength    ("Ping front brightness", Range(0, 2)) = 0.45
        [Header(Marks)]
        _LabelTex         ("Label pixels (SUB)", 2D) = "white" {}
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth test (Always for the marks)", Float) = 4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "SonarMap"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On
            ZTest [_ZTest]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ _SONAR_MARKER _SONAR_LABEL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _LineColor, _HotColor, _FillColor;
                float _Revealed, _WipeWidth, _WipeGrain, _GridStep, _ContourStep, _LineWidth, _Decay, _FrontWidth, _FrontStrength, _ZTest;
                float4 _LabelTex_ST;
            CBUFFER_END
            TEXTURE2D(_LabelTex); SAMPLER(sampler_LabelTex);

            TEXTURE2D(_SonarHeightTex); SAMPLER(sampler_SonarHeightTex);
            float4 _SonarMapRect;    // xy = map minimum (m), zw = map size (m)
            float4 _SonarCentre;     // xy = submarine on the map (m), z = display height scale, w = floor height at the sub (m)
            float4 _SonarAxes;       // xy = screen right on the map, zw = screen up (forward) on the map
            float4 _SonarPing;       // x = ping reach (m), y = time in the cycle (s), z = outward time (s), w = return time (s)
            float4 _SonarStation;    // xy = station on the map (m), z = 1 to show it
            float4 _SonarExtent;     // x = half size of the terrain square (m)

            float Height(float2 map)
            {
                float2 uv = (map - _SonarMapRect.xy) / _SonarMapRect.zw;
                return SAMPLE_TEXTURE2D_LOD(_SonarHeightTex, sampler_SonarHeightTex, uv, 0).r;
            }

            float2 LocalToMap(float2 local) { return _SonarCentre.xy + local.x * _SonarAxes.xy + local.y * _SonarAxes.zw; }

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            // Smooth value noise 0-1, used to break the wipe into patches.
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }

            // How much of the map is drawn at distance r (m) from the centre: 0 before the ping reaches it, 1 after,
            // wiped back to 0 behind the returning echo (patchy, like erasing), 0 through the pause.
            // flash: 1 just as the front passes, fading after it.
            float Reveal(float r, float2 map, out float flash)
            {
                float reach = _SonarPing.x, t = _SonarPing.y, outT = _SonarPing.z, backT = _SonarPing.w;
                float outward = step(t, outT);
                float frontR = t / outT * reach;
                float shown = saturate((frontR - r) / 2 + 0.5);
                float age = t - saturate(r / reach) * outT;
                flash = shown * exp(-max(age, 0) / max(_Decay, 0.01));
                float q = saturate((t - outT) / backT);
                float echoR = (1 - q) * reach;
                float behind = saturate((r - echoR) / max(_WipeWidth, 0.1));       // 0 inside the echo, 1 well behind it
                float grain = Noise(map / max(_WipeGrain, 0.1)) * 0.7 + Noise(map / max(_WipeGrain * 0.35, 0.05)) * 0.3;
                float kept = saturate((grain - behind * 1.25 + 0.15) * 6);
                kept *= step(t, outT + backT);                                     // the pause: all gone
                return lerp(kept, shown, outward);
            }

            // The outgoing front and the fainter returning echo ring.
            float Fronts(float r, out float echo)
            {
                float reach = _SonarPing.x, t = _SonarPing.y, outT = _SonarPing.z, backT = _SonarPing.w;
                float w = max(_FrontWidth, 0.1);
                float outward = step(t, outT);
                float front = outward * exp(-pow((r - t / outT * reach) / w, 2));
                float q = saturate((t - outT) / backT);
                float returning = (1 - outward) * step(t, outT + backT);
                echo = returning * exp(-pow((r - (1 - q) * reach) / (w * 1.4), 2)) * (0.45 - 0.3 * q);
                return front;
            }

            // An anti-aliased line every whole number of v, about px pixels wide.
            float Line(float v, float px)
            {
                float d = abs(frac(v - 0.5) - 0.5) / max(fwidth(v), 1e-4);
                return saturate(1 - d / px);
            }

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 local      : TEXCOORD0;   // x/z: display plane (m); y: height (m, before the display scale)
                float2 map        : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                half4  color      : COLOR;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float scale = _SonarCentre.z;
                float2 local = v.positionOS.xz;
                float3 p;
            #if defined(_SONAR_MARKER)
                float h = _SonarCentre.w;
                p = float3(local.x, h * scale + v.positionOS.y, local.y);
            #elif defined(_SONAR_LABEL)
                float h = 0;
                p = v.positionOS.xyz;                 // placed and turned to the camera by its transform
            #else
                float h = Height(LocalToMap(local));
                p = float3(local.x, h * scale, local.y);
            #endif
                o.positionCS = TransformObjectToHClip(p);
                o.local = float3(local.x, h, local.y);
                o.map = LocalToMap(local);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
            #if defined(_SONAR_MARKER)
                float flash = exp(-_SonarPing.y / 0.25);
                return half4(i.color.rgb * (0.8 + 0.5 * flash), 1);
            #elif defined(_SONAR_LABEL)
                half ink = SAMPLE_TEXTURE2D(_LabelTex, sampler_LabelTex, i.uv).a;
                clip(ink - 0.5);
                return half4(i.color.rgb, 1);
            #else
                float r = length(i.local.xz);
                // soft fade only at the very edge of the terrain square (normally outside the view)
                float2 sq = abs(i.local.xz) / _SonarExtent.x;
                float edge = 1 - smoothstep(0.9, 1.0, max(sq.x, sq.y));
                float flash;
                float shown = Reveal(r, i.map, flash);
                float echo;
                float front = Fronts(r, echo);
                float height = i.local.y;

                // facet normal of the displayed surface (gives the low-poly, wire-cut look)
                float3 sp = float3(i.local.x, height * _SonarCentre.z, i.local.z);
                float3 n = normalize(cross(ddy(sp), ddx(sp)));
                n *= n.y < 0 ? -1 : 1;
                float slope = saturate(1 - n.y);
                float3 toSub = normalize(float3(-i.local.x, (_SonarCentre.w - height) * _SonarCentre.z, -i.local.z) + 1e-5);
                float facing = saturate(dot(n, toSub));

                float grid = max(Line(i.map.x / _GridStep, _LineWidth), Line(i.map.y / _GridStep, _LineWidth));
                float contour = Line(height / _ContourStep, _LineWidth * 1.1) * smoothstep(0.03, 0.18, slope);
                // the wire grid stays quiet on flat floor and rock tops; walls and contours carry the shape
                float lines = max(grid * lerp(0.3, 0.8, smoothstep(0.05, 0.4, slope)), contour);

                float lit = shown * (_Revealed * (0.7 + 0.6 * facing * slope)) + flash * (0.5 + 0.9 * facing * slope);
                float3 col = _LineColor.rgb * lines * lit;
                col += _FillColor.rgb * (0.35 + slope) * shown * (0.35 + 0.8 * flash * (0.4 + facing));   // drawn ground glows green
                col += _LineColor.rgb * front * _FrontStrength * (0.3 + lines + 0.6 * slope * facing);
                col += _LineColor.rgb * echo * (0.1 + 0.5 * lines);

                // a range ring, and the station's mark when it is shown
                col += _LineColor.rgb * Line(r / (_SonarPing.x * 0.35), 0.8) * 0.12 * step(r, _SonarPing.x * 0.36) * shown;
                float ds = distance(i.map, _SonarStation.xy);
                float mark = saturate(1 - abs(ds - 6) / max(fwidth(ds) * 1.5, 1e-3)) + saturate(1 - ds / 2.5);
                col += _HotColor.rgb * mark * (0.6 + 0.4 * sin(_Time.y * 4.0)) * step(0.5, _SonarStation.z) * shown;
                // the submarine's own glow, bright for a moment as each ping leaves
                col += _LineColor.rgb * exp(-r / 4.0) * (0.1 + 0.4 * exp(-_SonarPing.y / 0.3));
                return half4(col * edge, 1);
            #endif
            }
            ENDHLSL
        }
    }
}
