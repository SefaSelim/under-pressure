// CRT_Helm_Sonar - the sonar screen's tube face (MAIN_GDD: Sonar minimap ekranı): shows the sonar map camera's picture like
// the torpedo screen's phosphor green monitor: slight barrel curve, scanlines, phosphor bloom, a slow rolling band,
// faint flicker and a dark rim. Mesh: Screen_Sonar in Helm_Sonar_Screen.fbx (0-1 UVs over the tube).
// Pipeline: URP 17 forward, Unity 6000.6; one small screen: 17 texture taps (fixed, unrolled bloom ring). Author: Mahmut Berk Yaman with Claude Code, 2026-11-28.
Shader "UnderPressure/CRT_Helm_Sonar"
{
    Properties
    {
        _MainTex          ("Sonar picture (render texture)", 2D) = "black" {}
        _BackColor        ("Tube black", Color) = (0.012, 0.035, 0.024, 1)
        _Brightness       ("Brightness", Range(0, 4)) = 1.3
        _Curvature        ("Barrel curve", Range(0, 0.3)) = 0.07
        _ScanlineCount    ("Scanlines", Float) = 220
        _ScanlineStrength ("Scanline depth", Range(0, 1)) = 0.35
        _Glow             ("Phosphor bloom", Range(0, 2)) = 0.4
        _GlowRadius       ("Bloom radius (texels)", Range(0.5, 8)) = 3
        _Vignette         ("Dark rim", Range(0, 1.5)) = 0.3
        _Flicker          ("Flicker", Range(0, 0.2)) = 0.03
        [Header(Ship power (set by SonarMapScreen))]
        _PowerScale       ("Picture scale x, y (1 = on; collapses to a line when the power goes)", Vector) = (1, 1, 0, 0)
        _PowerFlash       ("Bright line flash while collapsing / warming up", Range(0, 1)) = 0
        _PowerLevel       ("Picture brightness (0 = tube dark)", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "SonarCRT"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize;
                half4 _BackColor;
                float _Brightness, _Curvature, _ScanlineCount, _ScanlineStrength, _Glow, _GlowRadius, _Vignette, _Flicker;
                float4 _PowerScale;
                float _PowerFlash, _PowerLevel;
            CBUFFER_END
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 c = i.uv * 2 - 1;
                // barrel curve, scaled so the corners still land on the picture's corners: the tube is filled edge to edge
                c *= (1 + _Curvature * dot(c, c)) / (1 + 2 * _Curvature);
                // Power cut: the picture squeezes into a bright horizontal line, then shrinks to nothing (like an old CRT).
                float2 pc = c / max(_PowerScale.xy, 0.001);
                float2 uv = pc * 0.5 + 0.5;
                float inside = step(abs(pc.x), 1) * step(abs(pc.y), 1);

                float3 pic = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
                float3 bloom = 0;
                float2 t = _MainTex_TexelSize.xy * _GlowRadius;
                [unroll] for (int k = 0; k < 8; k++)
                {
                    float a = k * 0.785398;
                    bloom += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(cos(a), sin(a)) * t).rgb;
                    bloom += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(cos(a + 0.39), sin(a + 0.39)) * t * 2.2).rgb * 0.5;
                }
                pic += bloom / 12 * _Glow;

                float scan = lerp(1, 0.55 + 0.45 * sin(uv.y * _ScanlineCount * 6.28318), _ScanlineStrength);
                float band = frac(uv.y * 0.8 - _Time.y * 0.11);
                float roll = 1 + 0.07 * exp(-pow((band - 0.5) * 9, 2));
                float flicker = 1 + _Flicker * (Hash(floor(_Time.yy * 30)) - 0.5);
                float vignette = saturate(1 - dot(c, c) * 0.5 * _Vignette);
                float noise = (Hash(uv * 512 + frac(_Time.y * 7.3)) - 0.5) * 0.012;

                float3 col = (pic * scan * roll * flicker + noise) * vignette * inside * _PowerLevel;
                col += _PowerFlash * inside * float3(0.75, 1.0, 0.8);
                col += _BackColor.rgb * vignette * lerp(0.35, 1.0, _PowerLevel);   // the dead tube is a little darker
                return half4(col * _Brightness, 1);
            }
            ENDHLSL
        }
    }
}
