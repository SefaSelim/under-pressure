// Lit_Env_Underwater - shared lit shader for everything outside the submarine: canyon rock, seabed,
// fish and jellyfish.
// Author: SefaSelim with Claude Code, 2026-11-28.
// Why a custom shader: the scene's ambient is the warm cabin Trilight (it stands in for the cabin's bounce
// light). Outside, that would light rock warm. This shader ignores scene ambient and uses its own
// hemispheric water ambient (faint teal from above, near-black below), plus the real punctual lights
// (the submarine's searchlights), fog and simple wrap-diffuse.
// Pipeline: URP 17 (Forward and Forward+ light loop), Unity 6000.6. Target: PC.
// Keywords: _WIGGLE (fish swim sway, vertex), _PULSE (jellyfish bell pulse + glow), _SWAY (seaweed: a slow current
// sway plus being pushed aside by the passing submarine, from the globals _UP_SubPos / _UP_SubMotion). Plus URP's light,
// shadow, fog and instancing variants. Meshes are expected to carry flat (split) normals and vertex colour.
// Instancing: fish are drawn with Graphics.RenderMeshInstanced; the per-fish phase comes from the
// instance's scale (each fish/jelly gets a random, fixed size), so no per-instance buffers are needed and
// the phase does not change while the fish swims.
Shader "UnderPressure/Lit_Env_Underwater"
{
    Properties
    {
        [Header(Surface)]
        _BaseColor        ("Base colour", Color) = (0.30, 0.34, 0.32, 1)
        _VertexColorAmount("Vertex colour amount", Range(0, 1)) = 1
        _Wrap             ("Light wrap (soft terminator)", Range(0, 1)) = 0.25
        _Sheen            ("Sheen toward the viewer (fish scales)", Range(0, 2)) = 0

        [Header(Water ambient)]
        _AmbientTop       ("Ambient from above", Color) = (0.020, 0.090, 0.100, 1)
        _AmbientBottom    ("Ambient from below", Color) = (0.002, 0.010, 0.012, 1)
        _AmbientStrength  ("Ambient strength", Range(0, 4)) = 1

        [Header(Emission)]
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 1)

        [Header(Fish swim)]
        [Toggle(_WIGGLE)] _Wiggle ("Swim sway", Float) = 0
        _WiggleAmp        ("Sway amount (m at the tail)", Range(0, 0.5)) = 0.06
        _WiggleFreq       ("Sway waves along the body (per m)", Range(0, 30)) = 9
        _WiggleSpeed      ("Sway speed", Range(0, 30)) = 10
        _BodyLength       ("Body length (m, head at +Z)", Range(0.05, 5)) = 0.25

        [Header(Jellyfish pulse)]
        [Toggle(_PULSE)] _Pulse ("Bell pulse", Float) = 0
        _PulseAmp         ("Pulse amount", Range(0, 0.5)) = 0.18
        _PulseSpeed       ("Pulse speed", Range(0, 6)) = 1.6
        _GlowPulse        ("Glow change with pulse", Range(0, 1)) = 0.6

        [Header(Seaweed sway)]
        [Toggle(_SWAY)] _Sway ("Sway (seaweed)", Float) = 0
        _SwayHeight       ("Height that bends fully (m, object space)", Range(0.5, 12)) = 6
        _SwayAmp          ("Current sway at the tip (m)", Range(0, 2)) = 0.45
        _SwaySpeed        ("Current sway speed", Range(0, 4)) = 0.8
        _SwayWake         ("Push from the passing submarine (m at the tip)", Range(0, 4)) = 1.6
        _SwayWakeRadius   ("Reach of the push (m)", Range(1, 30)) = 13
    }

    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

    CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor, _AmbientTop, _AmbientBottom, _EmissionColor;
        float _VertexColorAmount, _Wrap, _Sheen, _AmbientStrength;
        float _WiggleAmp, _WiggleFreq, _WiggleSpeed, _BodyLength;
        float _PulseAmp, _PulseSpeed, _GlowPulse;
        float _SwayHeight, _SwayAmp, _SwaySpeed, _SwayWake, _SwayWakeRadius;
    CBUFFER_END

    // The submarine in world space (the cabin stays at the origin) and how fast it moves (x: 0..1 of full speed,
    // yzw: its forward direction in world space), set every frame by SubmarineDrive.
    float4 _UP_SubPos, _UP_SubMotion;

    // Water colour of the sky in every direction (set from the sky material at runtime by UnderwaterFog), so far
    // geometry fades into exactly the water behind it instead of into one flat fog colour (no dark silhouettes).
    half4 _UP_SkyHorizon, _UP_SkyShallow, _UP_SkyDeep;
    float4 _UP_SkyParams;   // x: horizon height, y: gradient power, z: deep fade, w: 1 when set

    // Per-object phase so neighbouring fish/jellies do not move in lockstep. Hashed from the object's
    // scale, which is random but fixed per fish (position would change every frame and make the sway pop).
    float ObjectPhase()
    {
        float scale = length(GetObjectToWorldMatrix()._m00_m10_m20);
        return frac(sin(scale * 91.3458) * 43758.5453) * TWO_PI;
    }

    // Same object -> world -> clip path in every pass, so depth priming matches the forward pass exactly.
    float4 ClipFromObject(float3 p) { return TransformWorldToHClip(TransformObjectToWorld(p)); }

    // Shared vertex deformation for all passes, so shadows and depth match what is drawn.
    float3 DeformObjectPosition(float3 p, out float pulse)
    {
        pulse = 0;
        float phase = ObjectPhase();
        #if defined(_WIGGLE)
            // Head at +Z stays almost still; sway grows toward the tail (-Z).
            float tail = saturate((-p.z + _BodyLength * 0.25) / _BodyLength);
            p.x += sin(p.z * _WiggleFreq - _Time.y * _WiggleSpeed + phase) * _WiggleAmp * tail * tail;
        #endif
        #if defined(_SWAY)
        {
            // Bend grows with height (squared: the root stays put). Current: two slow waves that differ per plant.
            float bend = saturate(p.y / _SwayHeight); bend *= bend;
            float3 rootWS = GetObjectToWorldMatrix()._m03_m13_m23;
            float t = _Time.y * _SwaySpeed;
            float3 d = float3(sin(t + rootWS.x * 0.21 + phase) + 0.4 * sin(t * 2.3 + rootWS.z * 0.37),
                              0,
                              sin(t * 0.77 + rootWS.z * 0.19 + phase * 1.7) + 0.4 * sin(t * 1.9 + rootWS.x * 0.29)) * (_SwayAmp * 0.5);
            // Wake: water shoved aside and dragged back as the hull passes (stronger the faster it goes),
            // with a quick flutter so the blades whip rather than lean.
            float3 away = rootWS - _UP_SubPos.xyz; away.y = 0;
            float dist = length(away);
            float near = smoothstep(_SwayWakeRadius, 0.0, dist) * _UP_SubMotion.x;
            float3 outward = dist > 1e-3 ? away / dist : float3(1, 0, 0);
            float flutter = 0.75 + 0.25 * sin(_Time.y * 6.0 + phase * 3.0 + p.y * 1.3);
            d += (outward - _UP_SubMotion.yzw * 0.6) * (_SwayWake * near * flutter);
            d *= bend;
            d.y -= length(d.xz) * 0.25 * bend;   // bending shortens the blade a little
            p += mul((float3x3)GetWorldToObjectMatrix(), d);
        }
        #endif
        #if defined(_PULSE)
            // Bell contracts and relaxes; the rim (low y) moves most.
            pulse = sin(_Time.y * _PulseSpeed + phase) * 0.5 + 0.5;
            float rim = saturate(1.0 - p.y * 2.0);
            p.xz *= 1.0 - pulse * _PulseAmp * rim;
            p.y += pulse * _PulseAmp * 0.15;
        #endif
        return p;
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _WIGGLE
            #pragma shader_feature_local _PULSE
            #pragma shader_feature_local _SWAY
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                half4  color      : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                half4  color      : TEXCOORD2;
                float  fogFactor  : TEXCOORD3;
                float  pulse      : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float pulse;
                float3 p = DeformObjectPosition(input.positionOS.xyz, pulse);
                o.positionWS = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                o.pulse = pulse;
                return o;
            }

            // Linear fog distances from the scene's fog settings, eased so things appear and vanish gently, mixed
            // toward the sky's water colour in the view direction (flat fog colour until the globals are set).
            half3 WaterFog(half3 col, float3 positionWS)
            {
            #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                float3 d = positionWS - GetCameraPositionWS();
                float dist = length(d);
                float vis = saturate(dist * unity_FogParams.z + unity_FogParams.w);   // 1 near … 0 at fog end
                vis = vis * vis * (3.0 - 2.0 * vis);
                half3 fogCol = unity_FogColor.rgb;
                if (_UP_SkyParams.w > 0.5)
                {
                    float h = d.y / max(dist, 1e-4) - _UP_SkyParams.x;
                    half3 sky = lerp(_UP_SkyHorizon.rgb, _UP_SkyShallow.rgb, pow(saturate(h), 1.0 / max(_UP_SkyParams.y, 0.01)));
                    fogCol = lerp(sky, _UP_SkyDeep.rgb, smoothstep(0.0, _UP_SkyParams.z, saturate(-h)));
                }
                return lerp(fogCol, col, vis);
            #else
                return col;
            #endif
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n = normalize(i.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                half3 albedo = _BaseColor.rgb * lerp(half3(1, 1, 1), i.color.rgb, _VertexColorAmount);

                // Own water ambient: faint teal from above, almost nothing from below.
                half3 col = albedo * lerp(_AmbientBottom.rgb, _AmbientTop.rgb, n.y * 0.5 + 0.5) * _AmbientStrength;

                // Punctual lights (searchlights, cabin lights leaking through the glass).
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalWS = n;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                half4 shadowMask = half4(1, 1, 1, 1);
                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light light = GetAdditionalLight(lightIndex, i.positionWS, shadowMask);
                    half ndl = saturate((dot(n, light.direction) + _Wrap) / (1.0 + _Wrap));
                    half atten = light.distanceAttenuation * light.shadowAttenuation;
                    half sheen = pow(saturate(dot(n, normalize(light.direction + v))), 24.0) * _Sheen;
                    col += (albedo * ndl + sheen) * light.color * atten;
                LIGHT_LOOP_END

                // Glow (jellyfish), optionally breathing with the bell pulse.
                col += _EmissionColor.rgb * lerp(1.0, 0.4 + i.pulse, _GlowPulse);

                col = WaterFog(col, i.positionWS);
                return half4(col, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma shader_feature_local _WIGGLE
            #pragma shader_feature_local _PULSE
            #pragma shader_feature_local _SWAY
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 ShadowVert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float pulse;
                float3 positionWS = TransformObjectToWorld(DeformObjectPosition(input.positionOS.xyz, pulse));
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                positionCS = ApplyShadowClamping(positionCS);
                return positionCS;
            }

            half4 ShadowFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma shader_feature_local _WIGGLE
            #pragma shader_feature_local _PULSE
            #pragma shader_feature_local _SWAY
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 DepthVert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float pulse;
                return ClipFromObject(DeformObjectPosition(input.positionOS.xyz, pulse));
            }

            half DepthFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex DNVert
            #pragma fragment DNFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma shader_feature_local _WIGGLE
            #pragma shader_feature_local _PULSE
            #pragma shader_feature_local _SWAY
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
            };

            Varyings DNVert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o;
                float pulse;
                o.positionCS = ClipFromObject(DeformObjectPosition(input.positionOS.xyz, pulse));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }

            half4 DNFrag(Varyings i) : SV_Target
            {
                float3 n = NormalizeNormalPerPixel(i.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    // Same packing as URP's DepthNormals pass when the renderer asks for octahedral normals.
                    float2 oct = PackNormalOctQuadEncode(n);
                    return half4(oct * 0.5 + 0.5, 0.0, 0.0);
                #else
                    return half4(n, 0.0);
                #endif
            }
            ENDHLSL
        }
    }
    Fallback Off
}
