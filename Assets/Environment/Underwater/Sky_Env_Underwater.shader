// Sky_Env_Underwater - deep-water skybox for Under Pressure.
// Author: SefaSelim with Claude Code, 2026-11-27.
// Pipeline: URP 17 (Forward / Forward+), Unity 6000.6. Target: PC. Budget: one full-screen background pass,
// no texture samples, 4-octave value-noise fbm x3 per pixel above the horizon only. No keywords, so one variant.
// No low-quality fallback: the cost is small on the PC target. Enable Dithering on the camera against banding.
// Looking up: faint light through a rippling surface, broken by dark moving patches and slow light shafts.
// Looking level or down: the water fades to an almost black deep colour.
Shader "UnderPressure/Sky_Env_Underwater"
{
    Properties
    {
        [Header(Water colour)]
        _DeepColor     ("Deep (below)", Color) = (0.110, 0.004, 0.020, 1)
        _HorizonColor  ("Horizon", Color) = (0.115, 0.022, 0.060, 1)
        _ShallowColor  ("Shallow (above)", Color) = (0.120, 0.040, 0.170, 1)
        _HorizonHeight ("Horizon height", Range(-0.5, 0.5)) = 0.0
        _GradientPower ("Upward falloff", Range(0.2, 4)) = 1.2

        [Header(Surface light)]
        _GlowColor     ("Surface glow", Color) = (0.150, 0.060, 0.200, 1)
        _GlowDir       ("Glow direction", Vector) = (0.15, 1, 0.25, 0)
        _GlowSize      ("Glow tightness", Range(1, 64)) = 6
        _GlowStrength  ("Glow strength", Range(0, 2)) = 0.55

        [Header(Surface ripples)]
        _RippleScale   ("Ripple scale", Range(0.1, 6)) = 1.4
        _RippleSpeed   ("Ripple speed", Range(0, 1)) = 0.04
        _PatchDarkness ("Dark patch strength", Range(0, 1)) = 0.55
        _PatchCoverage ("Dark patch coverage", Range(0, 1)) = 0.52
        _CausticStrength ("Light streak strength", Range(0, 1)) = 0.25
        _RippleFade    ("Ripple fade toward horizon", Range(0.01, 1)) = 0.28

        [Header(Light shafts)]
        _ShaftStrength ("Shaft strength", Range(0, 1)) = 0.18
        _ShaftCount    ("Shaft count", Range(2, 40)) = 13
        _ShaftSpeed    ("Shaft drift", Range(0, 0.5)) = 0.02

        [Header(Output)]
        _Exposure      ("Exposure", Range(0, 4)) = 1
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

            // Set globally by SubmarineDrive: the submarine's heading in degrees (the world turns around it).
            float _UP_WorldYaw;

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor, _HorizonColor, _ShallowColor, _GlowColor;
                float4 _GlowDir;
                float _HorizonHeight, _GradientPower, _GlowSize, _GlowStrength;
                float _RippleScale, _RippleSpeed, _PatchDarkness, _PatchCoverage, _CausticStrength, _RippleFade;
                float _ShaftStrength, _ShaftCount, _ShaftSpeed;
                float _Exposure;
            CBUFFER_END

            // Ripples are only drawn above this elevation: lower, the projected plane runs at pixel frequency and shimmers.
            static const float kRippleHorizon = 0.12;
            // Width of the dark-patch edge in noise units.
            static const float kPatchEdge = 0.12;
            // Crest streaks sit just below the patch threshold; this sets their thinness.
            static const float kCrestOffset = 0.06;
            static const float kCrestSharpness = 14.0;
            // Deep colour reaches full strength this far below the horizon.
            static const float kDeepFade = 0.35;
            // Domain-warp settings for the ripple fbm (frequency, strength, decorrelating offset).
            static const float kWarpFreq = 0.7;
            static const float kWarpAmount = 1.6;
            static const float kWarpOffset = 5.2;
            // Shafts: noise threshold and the band of elevations they appear in.
            static const float kShaftThreshold = 0.55;
            static const float2 kShaftLow = float2(-0.25, 0.25);
            static const float2 kShaftHigh = float2(0.55, 0.95);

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

            // Integer lattice hash: exact for large coordinates, so the noise does not turn blocky
            // as _Time grows over a long session.
            float Hash21(int2 i)
            {
                uint h = asuint(i.x) * 1664525u + asuint(i.y) * 1013904223u;
                h ^= h >> 16; h *= 0x7feb352du;
                h ^= h >> 15; h *= 0x846ca68bu;
                h ^= h >> 16;
                return h * (1.0 / 4294967295.0);
            }

            // Value noise; periodX > 0 wraps the lattice in x (used for the seamless ring of shafts).
            float ValueNoise(float2 p, int periodX)
            {
                float2 fl = floor(p);
                int2 i = int2(fl);
                float2 f = p - fl;
                float2 u = f * f * (3.0 - 2.0 * f);
                int x0 = i.x;
                int x1 = i.x + 1;
                if (periodX > 0)
                {
                    x0 = ((x0 % periodX) + periodX) % periodX;
                    x1 = ((x1 % periodX) + periodX) % periodX;
                }
                float a = Hash21(int2(x0, i.y));
                float b = Hash21(int2(x1, i.y));
                float c = Hash21(int2(x0, i.y + 1));
                float d = Hash21(int2(x1, i.y + 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                const float2x2 rot = float2x2(0.8, -0.6, 0.6, 0.8);
                [unroll] for (int k = 0; k < 4; k++)
                {
                    v += amp * ValueNoise(p, 0);
                    p = mul(rot, p) * 2.03 + 17.1;
                    amp *= 0.5;
                }
                return v;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 d = normalize(i.dirWS);
                // Rotate the view direction into the world's frame (the world turns by -heading around the sub).
                float yawRad = radians(_UP_WorldYaw);
                float cy = cos(yawRad), sy = sin(yawRad);
                d.xz = float2(d.x * cy + d.z * sy, -d.x * sy + d.z * cy);
                float t = _Time.y;

                // Vertical gradient: deep -> horizon -> shallow.
                float h = d.y - _HorizonHeight;
                float up = saturate(h);
                float down = saturate(-h);
                half3 col = lerp(_HorizonColor.rgb, _ShallowColor.rgb, pow(up, 1.0 / max(_GradientPower, 0.01)));
                col = lerp(col, _DeepColor.rgb, smoothstep(0.0, kDeepFade, down));

                // Surface glow where the light comes in from above.
                float3 g = normalize(_GlowDir.xyz);
                float glow = pow(saturate(dot(d, g)), _GlowSize);
                col += _GlowColor.rgb * glow * _GlowStrength;

                // Rippling surface, projected onto a plane overhead. Skipped below the ripple horizon
                // (screen-coherent branch: saves the 12 noise evaluations for the lower half of the sky).
                [branch] if (d.y > kRippleHorizon)
                {
                    float upMask = smoothstep(kRippleHorizon, kRippleHorizon + _RippleFade, d.y);
                    float2 uv = d.xz / d.y * _RippleScale;
                    float2 drift = float2(t * _RippleSpeed, t * _RippleSpeed * 0.63);
                    float2 warp = float2(Fbm(uv * kWarpFreq + drift * 1.3), Fbm(uv * kWarpFreq - drift + kWarpOffset));
                    float n = Fbm(uv + warp * kWarpAmount + drift);

                    // Dark wave patches (the troughs seen from below).
                    float patches = smoothstep(_PatchCoverage, _PatchCoverage + kPatchEdge, n);
                    col *= 1.0 - patches * _PatchDarkness * upMask;

                    // Thin brighter streaks along the wave crests.
                    float crest = 1.0 - abs(n - (_PatchCoverage - kCrestOffset)) * kCrestSharpness;
                    col += _GlowColor.rgb * saturate(crest) * _CausticStrength * upMask * (0.4 + glow);
                }

                // Slow light shafts fanning down from the surface.
                // The lattice wraps once around the horizon, so there is no seam where atan2 jumps.
                int shaftCount = max((int)round(_ShaftCount), 2);
                float az = atan2(d.x, d.z) / TWO_PI + 0.5;
                float shafts = ValueNoise(float2(az * shaftCount, t * _ShaftSpeed), shaftCount);
                shafts = smoothstep(kShaftThreshold, 1.0, shafts);
                float shaftMask = smoothstep(kShaftLow.x, kShaftLow.y, d.y) * (1.0 - smoothstep(kShaftHigh.x, kShaftHigh.y, d.y));
                col += _GlowColor.rgb * shafts * shaftMask * _ShaftStrength;

                col *= _Exposure;

                return half4(max(col, 0.0), 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
