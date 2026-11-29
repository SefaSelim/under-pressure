// Sea_Outro_Surface - leaden North Atlantic sea for the victory outro cutscene of Under Pressure.
// Author: Turan with Claude Code, 2026-11-29.
// Pipeline: URP 17 (Forward), Unity 6000.6. Target: PC. Opaque, Cull Off, ZWrite On, unlit custom shading (no URP lights).
// Mesh: flat radial grid at object-space y=0 (C# builds it); transform.y of the object is the sea level.
// Budget: vertex = 5 Gerstner waves (5 sin/cos pairs); fragment = ~12 value-noise taps (detail normal 6, glitter 1,
// crest foam 3, hull/wake foam only when their strength > 0). No texture samples. Only keyword: multi_compile_fog.
// SRP Batcher compatible (all material data in UnityPerMaterial). Back faces (camera under the surface) get _UndersideColor.
// Small waves and noise detail fade with distance (_DetailFade) so the far sea does not shimmer.
Shader "UnderPressure/Sea_Outro_Surface"
{
    Properties
    {
        [Header(Water colour)]
        _DeepColor      ("Deep colour", Color) = (0.05, 0.08, 0.085, 1)
        _ScatterColor   ("Scatter (crest tint)", Color) = (0.16, 0.24, 0.22, 1)
        _UndersideColor ("Underside (camera below)", Color) = (0.05, 0.10, 0.10, 1)
        _FoamColor      ("Foam", Color) = (0.82, 0.84, 0.82, 1)

        [Header(Reflection)]
        _SkyZenithColor  ("Sky zenith", Color) = (0.30, 0.34, 0.38, 1)
        _SkyHorizonColor ("Sky horizon", Color) = (0.62, 0.64, 0.64, 1)
        _FresnelPower    ("Fresnel power", Range(1, 10)) = 5

        [Header(Sun)]
        _SunDir       ("Direction toward sun", Vector) = (0.5, 0.06, 0.85, 0)
        _SunColor     ("Sun colour", Color) = (1.0, 0.72, 0.5, 1)
        _SunSharpness ("Sun sharpness", Float) = 200
        _SunStrength  ("Sun strength", Float) = 1.2

        [Header(Waves)]
        _WaveAmp    ("Wave height multiplier", Float) = 1
        _WaveScale  ("Wavelength multiplier", Float) = 1
        _WaveSpeed  ("Time multiplier", Float) = 1
        _WaveScroll ("World xz scroll (m)", Vector) = (0, 0, 0, 0)
        _Chop       ("Chop (Gerstner steepness)", Range(0, 1)) = 0.5
        _DetailFade ("Detail fade distance (m)", Float) = 120

        [Header(Hull foam)]
        _HullCenter     ("Hull centre (world x, z)", Vector) = (0, 0, 0, 0)
        _HullHalfLength ("Hull half length (z)", Float) = 35
        _HullHalfWidth  ("Hull half width (x)", Float) = 5
        _HullFoam       ("Hull foam collar", Range(0, 1)) = 0
        _WakeFoam       ("Wake foam", Range(0, 1)) = 0
        _WakeLength     ("Wake length (m)", Float) = 60
    }

    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite On

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor, _ScatterColor, _UndersideColor, _FoamColor;
                half4 _SkyZenithColor, _SkyHorizonColor, _SunColor;
                float4 _SunDir, _WaveScroll, _HullCenter;
                float _FresnelPower, _SunSharpness, _SunStrength;
                float _WaveAmp, _WaveScale, _WaveSpeed, _Chop, _DetailFade;
                float _HullHalfLength, _HullHalfWidth, _HullFoam, _WakeFoam, _WakeLength;
            CBUFFER_END

            // Five Gerstner components: xy = direction (normalised in code), z = wavelength (m), w = amplitude (m).
            // Two long swells from the main direction, then three shorter crossing chop waves.
            static const int kWaveCount = 5;
            static const int kSwellCount = 2; // components 0..1 are swell and never fade with distance
            static const float4 kWaves[5] =
            {
                float4( 0.80, 0.60, 56.0, 0.34),
                float4( 0.95, 0.31, 41.0, 0.22),
                float4( 0.55, 0.84, 17.0, 0.07),
                float4( 0.99, -0.14, 9.5, 0.04),
                float4(-0.30, 0.95, 5.5, 0.025)
            };
            static const float kGravity = 9.81;
            static const float kAmpSum = 0.695;       // sum of kWaves amplitudes, normalises height to about -1..1
            static const float kChopFadeStart = 1.2;  // chop waves start fading at this many _DetailFade
            static const float kChopFadeEnd = 3.5;
            static const float kNormalFarFade = 5.0;  // beyond this many _DetailFade the normal is almost flat
            static const float kSurfaceF0 = 0.02;     // water reflectance at normal incidence

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 posWS      : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 heightFog  : TEXCOORD2; // x: wave height / amplitude sum, y: fog factor
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float3 pw = TransformObjectToWorld(float3(input.positionOS.x, 0.0, input.positionOS.z));
                float2 p = pw.xz + _WaveScroll.xz;
                float dist = distance(pw, _WorldSpaceCameraPos);
                float chopFade = 1.0 - smoothstep(kChopFadeStart * _DetailFade, kChopFadeEnd * _DetailFade, dist);
                float t = _Time.y * _WaveSpeed;

                float3 disp = 0.0;
                float2 slope = 0.0;   // d height / d xz
                float dyDx = 0.0;     // sum of Q*k*a*sin, shrinks the normal's y like Gerstner
                [unroll] for (int w = 0; w < kWaveCount; w++)
                {
                    float2 dir = normalize(kWaves[w].xy);
                    float k = TWO_PI / (kWaves[w].z * max(_WaveScale, 0.05));
                    float a = kWaves[w].w * _WaveAmp * (w < kSwellCount ? 1.0 : chopFade);
                    float omega = sqrt(kGravity * k);          // deep-water dispersion
                    float ph = k * dot(dir, p) - omega * t;
                    float ka = k * a;
                    // Steepness: shared by all components so their sum cannot form loops (Q*k*a*5 <= _Chop*0.9).
                    float q = (w < kSwellCount ? 0.35 : 1.0) * _Chop * 0.9 / (5.0 * max(k * kWaves[w].w * _WaveAmp, 0.0001));
                    q = min(q, 1.0);
                    float s, c;
                    sincos(ph, s, c);
                    disp.xz += q * a * dir * c;
                    disp.y += a * s;
                    slope += dir * ka * c;
                    dyDx += q * ka * s;
                }
                pw += disp;

                o.posWS = pw;
                o.normalWS = normalize(float3(-slope.x, max(1.0 - dyDx, 0.2), -slope.y));
                o.positionCS = TransformWorldToHClip(pw);
                o.heightFog = float2(disp.y / (kAmpSum * max(_WaveAmp, 0.01)), ComputeFogFactor(o.positionCS.z));
                return o;
            }

            // Integer lattice hash (exact for large coordinates, no blockiness as the scroll grows).
            float Hash21(int2 i)
            {
                uint h = asuint(i.x) * 1664525u + asuint(i.y) * 1013904223u;
                h ^= h >> 16; h *= 0x7feb352du;
                h ^= h >> 15; h *= 0x846ca68bu;
                h ^= h >> 16;
                return h * (1.0 / 4294967295.0);
            }

            float ValueNoise(float2 p)
            {
                float2 fl = floor(p);
                int2 i = int2(fl);
                float2 f = p - fl;
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + int2(1, 0));
                float c = Hash21(i + int2(0, 1));
                float d = Hash21(i + int2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm3(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                const float2x2 rot = float2x2(0.8, -0.6, 0.6, 0.8);
                [unroll] for (int k = 0; k < 3; k++)
                {
                    v += amp * ValueNoise(p);
                    p = mul(rot, p) * 2.03 + 17.1;
                    amp *= 0.5;
                }
                return v / 0.875; // 0..1
            }

            // Slope of the noise field by forward differences (3 taps), used as a small-scale normal perturbation.
            float2 NoiseSlope(float2 p)
            {
                const float e = 0.25;
                float n0 = ValueNoise(p);
                return float2(ValueNoise(p + float2(e, 0)) - n0, ValueNoise(p + float2(0, e)) - n0) / e;
            }

            half4 Frag(Varyings i, bool isFront : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // Camera below the surface: murky colour, still fogged.
                if (!isFront)
                    return half4(MixFog(_UndersideColor.rgb, i.heightFog.y), 1.0);

                float3 pw = i.posWS;
                float3 toCam = _WorldSpaceCameraPos - pw;
                float dist = length(toCam);
                float3 V = toCam / max(dist, 0.001);
                float t = _Time.y * _WaveSpeed;
                float2 p = pw.xz + _WaveScroll.xz;

                // Distance fades: fine ripples vanish first, then the whole normal relaxes toward flat.
                float detailFade = 1.0 - smoothstep(0.35 * _DetailFade, 1.2 * _DetailFade, dist);
                float normalFade = 1.0 - 0.85 * smoothstep(_DetailFade, kNormalFarFade * _DetailFade, dist);

                // Small-scale normal detail from two scrolled noise layers.
                float3 Nbase = normalize(i.normalWS);
                float2 rip = NoiseSlope(p * 0.55 + float2(t * 0.20, t * 0.11)) * 0.5
                           + NoiseSlope(p * 1.7 + float2(-t * 0.45, t * 0.30)) * 0.22;
                float3 N = normalize(Nbase + float3(rip.x, 0.0, rip.y) * 0.18 * detailFade);
                N = normalize(lerp(float3(0, 1, 0), N, normalFade));
                Nbase = normalize(lerp(float3(0, 1, 0), Nbase, normalFade));

                float NdotV = saturate(dot(N, V));
                float fresnel = kSurfaceF0 + (1.0 - kSurfaceF0) * pow(1.0 - NdotV, _FresnelPower);

                // Body colour: darker troughs, greener crests, a little scatter at grazing angles.
                float crest = saturate(i.heightFog.x * 0.5 + 0.5);
                float scatter = saturate(crest * crest * 0.7 + (1.0 - NdotV) * 0.2);
                half3 body = lerp(_DeepColor.rgb, _ScatterColor.rgb, scatter);

                // Reflection: sky gradient by the elevation of the reflected vector.
                float3 R = reflect(-V, N);
                float elev = saturate(R.y);
                half3 sky = lerp(_SkyHorizonColor.rgb, _SkyZenithColor.rgb, 1.0 - exp(-3.0 * elev));
                half3 col = lerp(body, sky, fresnel);

                // Sun: Blinn highlight on the detailed normal, plus a glitter lobe along the sun path.
                float3 L = normalize(_SunDir.xyz);
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), max(_SunSharpness, 1.0));
                float lobe = pow(saturate(dot(Nbase, H)), max(_SunSharpness * 0.06, 1.0));
                float sparkle = smoothstep(0.78, 1.0, ValueNoise(p * 1.4 + float2(t * 0.6, -t * 0.4))) * lobe * detailFade;
                float sunFresnel = lerp(0.35, 1.0, fresnel) * step(0.0, L.y + 0.2);
                col += _SunColor.rgb * (spec + sparkle * 1.5) * _SunStrength * sunFresnel;

                // Foam on the crests (subtle, broken up by noise, gone in the distance).
                float foam = 0.0;
                float crestFoam = smoothstep(0.62, 1.0, i.heightFog.x + (Fbm3(p * 0.9 + t * 0.3) - 0.5) * 0.5) * detailFade;
                foam += crestFoam * 0.35;

                // Foam collar hugging the hull ellipse: ~1.5 m wide, broken and churning.
                float2 hp = pw.xz - _HullCenter.xy;
                float hl = max(_HullHalfLength, 0.1);
                float hw = max(_HullHalfWidth, 0.1);
                [branch] if (_HullFoam > 0.001)
                {
                    float e = length(float2(hp.x / hw, hp.y / hl));
                    float dEll = (e - 1.0) * min(hw, hl);              // approx metres outside the hull outline
                    float ring = smoothstep(-0.4, 0.2, dEll) * (1.0 - smoothstep(0.3, 1.5, dEll));
                    float n = Fbm3(pw.xz * 1.6 + float2(t * 0.9, -t * 0.7));
                    float thr = lerp(0.85, 0.35, _HullFoam);
                    foam += ring * smoothstep(thr, thr + 0.15, n * 0.75 + ring * 0.35) * _HullFoam;
                }

                // Wake behind the stern (toward -z): width of the hull, widening a little, fading over _WakeLength.
                [branch] if (_WakeFoam > 0.001)
                {
                    float behind = (-hp.y) - hl;                        // metres behind the stern
                    float u = saturate(behind / max(_WakeLength, 1.0));
                    float wide = hw * (1.0 + 0.8 * u);
                    float lateral = 1.0 - smoothstep(0.55, 1.0, abs(hp.x) / wide);
                    float fade = (1.0 - u) * (1.0 - u);
                    float start = smoothstep(-1.0, 3.0, behind);
                    // Noise stretched along z so the trail reads as streaks.
                    float n = Fbm3(float2(pw.x * 0.8, pw.z * 0.22 + t * 0.8));
                    foam += lateral * fade * start * smoothstep(0.35, 0.7, n + fade * 0.3) * _WakeFoam;
                }

                col = lerp(col, _FoamColor.rgb, saturate(foam) * _FoamColor.a);

                return half4(MixFog(col, i.heightFog.y), 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
