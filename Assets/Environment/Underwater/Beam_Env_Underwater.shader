// Beam_Env_Underwater - the visible cone of light in front of the submarine's searchlights (a cheap stand-in for
// volumetric light: the water itself glows where a searchlight shines, strongest near the lamp, gone after a few
// tens of metres). Additive, no depth write, both sides.
// Mesh: an open cone along +Z from the lamp (apex at 0, far rim at z = 1, radius 1; uv.y = 0 at the lamp, 1 at the
// far end), scaled to the beam's length and spread.
// Pipeline: URP 17, Unity 6000.6. Author: SefaSelim with Claude Code, 2026-11-28.
Shader "UnderPressure/Beam_Env_Underwater"
{
    Properties
    {
        [HDR] _Color     ("Beam colour", Color) = (0.55, 0.75, 0.80, 1)
        _Intensity       ("Intensity", Range(0, 2)) = 0.35
        _Falloff         ("Fade along the beam (power)", Range(0.5, 6)) = 2.2
        _EdgeSoftness    ("Soft sides (power)", Range(0.5, 6)) = 2.0
        _StartFade       ("Fade-in from the lamp (share of the length)", Range(0.001, 0.6)) = 0.06
        _NearFade        ("Fade out near the camera (metres)", Range(0, 10)) = 0
        _Drift           ("Slow drifting shimmer (0 = steady)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Beam"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Intensity, _Falloff, _EdgeSoftness, _StartFade, _NearFade, _Drift;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float along : TEXCOORD2; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.along = v.uv.y;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(GetCameraPositionWS() - i.positionWS);
                // Seen face-on the cone is thick with lit water; at its silhouette it is thin: soft sides.
                float edge = pow(saturate(abs(dot(normalize(i.normalWS), view))), _EdgeSoftness);
                float along = pow(saturate(1.0 - i.along), _Falloff) * smoothstep(0.0, _StartFade, i.along);
                // Close to the camera the beam thins out, so a camera in or by the beam is not washed out.
                float dist = distance(GetCameraPositionWS(), i.positionWS);
                float nearK = _NearFade > 0.0 ? smoothstep(0.0, _NearFade, dist) : 1.0;
                // Slow, uneven drift of brightness along the beam, like light hanging in moving water.
                float t = _Time.y;
                float drift = 1.0 - _Drift * 0.5 * (1.0 + sin(i.along * 7.0 - t * 0.6) * sin(i.along * 3.1 + t * 0.37));
                return half4(_Color.rgb * (_Intensity * edge * along * nearK * drift), 0);
            }
            ENDHLSL
        }
    }
}
