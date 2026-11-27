// Glass_Env_UnderwaterWindow - the submarine's forward observation glass.
// Author: SefaSelim with Claude Code, 2026-11-28.
// Purpose: clear glass with no reflection or highlight. What is seen through it gently wobbles, as if
// the water outside moves, and slowly breathes in tint. The wobble grows with distance behind the glass,
// so nearby things stay readable and the far water swims.
// Pipeline: URP 17 (Forward / Forward+), Unity 6000.6. Needs the URP asset's Opaque Texture and Depth
// Texture (both on in PC_RPAsset). Target: PC. Budget: 1 opaque-colour sample + 1 depth sample per pixel,
// a few sines; only covers the window. No keywords, so one variant. No fallback: without the opaque
// texture it would show black, so it is used only on the PC renderer.
// Queue Transparent-499: drawn first among transparents (right after the opaque-colour copy), so particles
// and other transparents behind the glass are drawn over it afterwards instead of being overwritten.
Shader "UnderPressure/Glass_Env_UnderwaterWindow"
{
    Properties
    {
        [Header(Glass)]
        _Tint             ("Glass tint (multiplies the view)", Color) = (0.92, 0.95, 0.97, 1)
        _EdgeDarken       ("Darken toward glancing angles", Range(0, 1)) = 0.15

        [Header(Water wobble)]
        _WobbleAmount     ("Wobble at full distance (screen fraction)", Range(0, 0.03)) = 0.006
        _WobbleScale      ("Wobble size (waves per metre of glass)", Range(0.1, 20)) = 3.0
        _WobbleSpeed      ("Wobble speed", Range(0, 4)) = 0.6
        _WobbleNear       ("No wobble closer than (m behind glass)", Range(0, 20)) = 0.5
        _WobbleFar        ("Full wobble from (m behind glass)", Range(0.5, 60)) = 8

        [Header(Water breathing)]
        _BreathColor      ("Slow light change colour", Color) = (0.08, 0.03, 0.12, 1)
        _BreathStrength   ("Slow light change strength", Range(0, 1)) = 0.35
        _BreathSpeed      ("Slow light change speed", Range(0, 2)) = 0.25
    }

    SubShader
    {
        Tags { "Queue" = "Transparent-499" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "UnderwaterWindow"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint, _BreathColor;
                float _EdgeDarken;
                float _WobbleAmount, _WobbleScale, _WobbleSpeed, _WobbleNear, _WobbleFar;
                float _BreathStrength, _BreathSpeed;
            CBUFFER_END

            // Wave directions and rates for the two summed wobble waves (chosen to avoid a visible repeat).
            static const float2 kWaveDirA = float2(0.83, 0.56);
            static const float2 kWaveDirB = float2(-0.41, 0.91);
            static const float kWaveRateB = 1.37;
            // The displaced sample must be at least this far behind the glass, so a frame flush with the glass
            // does not flicker at its edge.
            static const float kRejectBias = 0.02;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.positionOS = input.positionOS.xyz;
                return o;
            }

            // Linear eye depth of the scene at a screen UV, for perspective and orthographic cameras.
            float SceneEyeDepth(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
                return unity_OrthoParams.w == 1.0 ? LinearDepthToEyeDepth(raw) : LinearEyeDepth(raw, _ZBufferParams);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float t = _Time.y;
                float2 screenUV = GetNormalizedScreenSpaceUV(i.positionCS);

                // How far the scene behind the glass is: wobble only what lies well beyond it.
                // Eye depths work for perspective and orthographic cameras.
                float glassEye = -TransformWorldToView(i.positionWS).z;
                float sceneEye = SceneEyeDepth(screenUV);
                float behind = sceneEye - glassEye;
                float wobbleMask = smoothstep(_WobbleNear, max(_WobbleFar, _WobbleNear + 0.01), behind);

                // Two crossing sine waves anchored to the glass itself (object space), so the pattern neither
                // slides when the head turns nor streams across the glass when the submarine moves.
                float2 p = i.positionOS.xy * _WobbleScale + i.positionOS.z * _WobbleScale * 0.5;
                float wa = sin(dot(p, kWaveDirA) + t * _WobbleSpeed);
                float wb = sin(dot(p, kWaveDirB) * kWaveRateB - t * _WobbleSpeed * kWaveRateB);
                float2 offset = float2(wa + wb, wa - wb) * 0.5 * _WobbleAmount * wobbleMask;

                // Do not pull in pixels that are in front of the glass (the helm, a hand): keep the
                // offset only if the displaced sample is still behind the glass.
                float2 uv2 = screenUV + offset;
                float sceneEye2 = SceneEyeDepth(uv2);
                uv2 = sceneEye2 > glassEye + kRejectBias ? uv2 : screenUV;

                half3 col = SampleSceneColor(uv2);

                // Slow, uneven light change in the water (light filtering down from far above).
                float breath = sin(t * _BreathSpeed + p.x * 0.3) * 0.5 + 0.5;
                breath *= sin(t * _BreathSpeed * 0.61 + 1.7) * 0.5 + 0.5;
                col += _BreathColor.rgb * breath * _BreathStrength * wobbleMask;

                // Plain glass: a light tint and slight darkening at glancing angles. No reflection.
                float3 viewDir = normalize(GetWorldSpaceViewDir(i.positionWS));
                float facing = abs(dot(normalize(i.normalWS), viewDir));
                col *= _Tint.rgb * lerp(1.0 - _EdgeDarken, 1.0, facing);

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
