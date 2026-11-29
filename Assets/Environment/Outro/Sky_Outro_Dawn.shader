// Sky_Outro_Dawn - leaden overcast dawn skybox for the victory outro cutscene of Under Pressure.
// Author: Turan with Claude Code, 2026-11-29.
// Pipeline: URP 17 (Forward), Unity 6000.6. Target: PC. Budget: one full-screen background pass, no texture samples,
// 5-octave + 3-octave value-noise fbm per pixel above the horizon only. No keywords, so one variant.
// Look: grey stratus on a plane overhead, thinning to a clean pale band at the horizon, with a thin muted
// warm dawn band low toward _DawnDir. Tiny screen-space dither against gradient banding.
Shader "UnderPressure/Sky_Outro_Dawn"
{
    Properties
    {
        [Header(Sky gradient)]
        _ZenithColor     ("Zenith", Color) = (0.27, 0.31, 0.35, 1)
        _HorizonColor    ("Horizon", Color) = (0.62, 0.64, 0.64, 1)
        _BelowColor      ("Below horizon", Color) = (0.12, 0.17, 0.17, 1)
        _HorizonSoftness ("Horizon softness", Range(0.005, 0.3)) = 0.05

        [Header(Dawn glow)]
        _DawnColor    ("Dawn colour", Color) = (0.92, 0.66, 0.46, 1)
        _DawnDir      ("Dawn direction (xz used)", Vector) = (0.5, 0, 0.85, 0)
        _DawnWidth    ("Dawn azimuth spread (radians)", Range(0.1, 3)) = 0.9
        _DawnStrength ("Dawn strength", Range(0, 3)) = 1

        [Header(Clouds)]
        _CloudColor    ("Cloud colour", Color) = (0.20, 0.22, 0.25, 1)
        _CloudCoverage ("Cloud coverage", Range(0, 1)) = 0.8
        _CloudScale    ("Cloud scale", Range(0.2, 8)) = 1.6
        _CloudSpeed    ("Cloud drift", Range(0, 0.1)) = 0.008

        [Header(Output)]
        _Exposure ("Exposure", Range(0, 4)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor, _HorizonColor, _BelowColor, _DawnColor, _CloudColor;
                float4 _DawnDir;
                float _HorizonSoftness, _DawnWidth, _DawnStrength;
                float _CloudCoverage, _CloudScale, _CloudSpeed, _Exposure;
            CBUFFER_END

            // Clouds are only drawn above this elevation; they thin out toward it so the horizon band stays clean.
            static const float kCloudHorizon = 0.01;
            static const float kCloudFadeTop = 0.14;
            // Plane height offset: avoids the divide by zero and caps how far the projection stretches.
            static const float kPlaneBias = 0.10;
            // Zenith blend rate: 1 - exp(-rate * elevation).
            static const float kZenithRate = 3.0;
            // Dawn band falloff per unit elevation above / below the horizon.
            static const float kBandAbove = 16.0;
            static const float kBandBelow = 55.0;
            static const float kGlowAbove = 4.5;   // wide faint glow under the band
            static const float kGlowShare = 0.22;
            // Sample offset (cloud-plane units) toward the dawn used for the cheap edge lighting.
            static const float kLightStep = 0.12;
            static const float kDitherAmp = 1.0 / 255.0;

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirWS      : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.dirWS = input.positionOS.xyz; // skybox mesh is centred on the camera: position = view direction
                return o;
            }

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

            // fbm with a given octave count (unrolled by the constant at the call site); result roughly 0..1.
            float Fbm(float2 p, int octaves)
            {
                float v = 0.0;
                float amp = 0.5;
                float norm = 0.0;
                const float2x2 rot = float2x2(0.8, -0.6, 0.6, 0.8);
                [loop] for (int k = 0; k < octaves; k++)
                {
                    v += amp * ValueNoise(p);
                    norm += amp;
                    p = mul(rot, p) * 2.03 + 17.1;
                    amp *= 0.5;
                }
                return v / norm;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 d = normalize(i.dirWS);
                float e = d.y;

                // Gradient: zenith -> horizon (smooth exponential), then a soft blend into the below-horizon colour.
                half3 up = lerp(_HorizonColor.rgb, _ZenithColor.rgb, 1.0 - exp(-kZenithRate * saturate(e)));
                half3 col = lerp(_BelowColor.rgb, up, smoothstep(-_HorizonSoftness, _HorizonSoftness, e));

                float2 dawn2 = normalize(_DawnDir.xz + 1e-5);
                float2 dir2 = normalize(d.xz + 1e-5);
                float ang = acos(clamp(dot(dir2, dawn2), -1.0, 1.0));
                float azMask = exp(-(ang * ang) / max(_DawnWidth * _DawnWidth, 1e-4));

                // Stratus on a plane overhead, only above the horizon.
                [branch] if (e > kCloudHorizon)
                {
                    float2 uv = d.xz / (e + kPlaneBias) * _CloudScale;
                    float2 drift = float2(_Time.y * _CloudSpeed, _Time.y * _CloudSpeed * 0.37);
                    uv += drift;
                    // Layer 1: broad banks, stretched a little along the drift for a stratus look.
                    float2 suv = uv * float2(0.7, 1.4);
                    float n = Fbm(suv, 5);
                    // Denser toward the horizon (lower threshold where the elevation is low).
                    float thr = lerp(0.72, 0.30, _CloudCoverage) - 0.10 * (1.0 - saturate(e * 2.5));
                    float dens = smoothstep(thr, thr + 0.28, n);
                    // Cheap lighting: density difference toward the dawn side gives brighter rims facing the dawn.
                    float2 lightUV = suv + dawn2 * kLightStep;
                    float lit = saturate((Fbm(lightUV, 3) - n) * 4.0 + 0.5);

                    float mask = smoothstep(kCloudHorizon, kCloudFadeTop, e);
                    float alpha = dens * mask * 0.92;

                    half3 cloud = lerp(_CloudColor.rgb, _HorizonColor.rgb * 0.8, lit * 0.45);
                    // Warm tint on the dawn-facing side of the cloud.
                    cloud += _DawnColor.rgb * azMask * lit * dens * 0.35 * _DawnStrength * (1.0 - saturate(e * 1.5));
                    col = lerp(col, cloud, alpha);
                }

                // Thin warm band right at the horizon toward the dawn, plus a faint wide glow above it.
                float band = exp(-abs(e) * (e > 0.0 ? kBandAbove : kBandBelow));
                float glow = exp(-saturate(e) * kGlowAbove) * kGlowShare;
                col += _DawnColor.rgb * azMask * (band + glow * step(0.0, e)) * _DawnStrength;

                col *= _Exposure;

                // Screen-space triangular-ish dither against banding on the long smooth gradient.
                float2 px = floor(i.positionCS.xy);
                col += (Hash21(int2(px)) - 0.5) * kDitherAmp * 2.0;

                return half4(max(col, 0.0), 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
