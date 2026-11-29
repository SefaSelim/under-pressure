// Outro_LensWater - sea water on the camera lens for the victory finale (full-screen uGUI RawImage material).
// Author: Turan with Claude Code, 2026-11-29.
// Pipeline: Screen Space - Overlay canvas (UI shader, works under URP 17, Unity 6000.6). Target: PC, runs ~5 s.
// Input: _MainTex = RenderTexture with the finished finale image (LDR). No other textures, no keywords (one variant).
// Look: "Heartfelt"-style drops on glass (static beads + two running layers, uv offset by the height-field gradient)
// plus a wavy, blurred, tinted sheet of water below a wobbling _WashLine with a bright meniscus.
// Cost: 3 drop-height evaluations (only when _Drops > 0), 7 texture taps under the wash (only when _Wash > 0),
// otherwise 1 tap. _Drops = 0 and _Wash = 0 is an exact pass-through of _MainTex.
Shader "UnderPressure/Outro_LensWater"
{
    Properties
    {
        [PerRendererData] _MainTex ("Finale image (RenderTexture)", 2D) = "white" {}
        _Color ("Tint (UI vertex colour fallback)", Color) = (1,1,1,1)

        [Header(Animation)]
        _LensTime     ("Lens time (seconds, driven by C#)", Float) = 0
        [Header(Drops)]
        _Drops        ("Drops amount", Range(0, 1)) = 0
        _BeadScale    ("Bead grid (cells per screen height)", Float) = 22
        _BeadDensity  ("Share of cells holding a bead", Range(0, 1)) = 0.3
        _DropStrength ("Drop refraction strength", Float) = 1
        [Header(Water sheet)]
        _Wash         ("Wash strength", Range(0, 1)) = 0
        _WashLine     ("Wash line (screen v, 0 bottom)", Float) = -0.2
        _Tint         ("Water tint", Color) = (0.62, 0.72, 0.70, 1)

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="False" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex;
            float _LensTime, _Drops, _DropStrength, _Wash, _WashLine, _BeadScale, _BeadDensity;
            fixed4 _Tint, _Color;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            // ---- Heartfelt hashing helpers ----
            float N(float t) { return frac(sin(t * 12345.564) * 7658.76); }
            float3 N13(float p)
            {
                float3 p3 = frac(float3(p, p, p) * float3(.1031, .11369, .13787));
                p3 += dot(p3, p3.yzx + 19.19);
                return frac(float3((p3.x + p3.y) * p3.z, (p3.x + p3.z) * p3.y, (p3.y + p3.z) * p3.x));
            }
            float Saw(float b, float t) { return smoothstep(0., b, t) * smoothstep(1., b, t); }

            // Beads that sit on the glass and slowly fade in and out. Sea spray on a lens is a few scattered drops of
            // mixed size, not a fine rain mist: a coarse grid, and only _BeadDensity of its cells hold a bead.
            float StaticDrops(float2 uv, float t)
            {
                uv *= _BeadScale;
                float2 id = floor(uv);
                uv = frac(uv) - .5;
                float3 n = N13(id.x * 107.45 + id.y * 3543.654);
                float2 p = (n.xy - .5) * .7;
                float d = length(uv - p);
                float fade = Saw(.025, frac(t + n.z));
                float kept = step(frac(n.z * 7.31 + n.x * 3.1), _BeadDensity);
                float size = lerp(.18, .38, frac(n.y * 13.7));          // mixed sizes
                return smoothstep(size, 0., d) * lerp(.6, 1., frac(n.z * 10.)) * fade * kept;
            }

            // One layer of running drops: each column cell holds one drop that slides down in a stuttering saw motion,
            // wiggling sideways, and leaves a trail of tiny beads behind it.
            float DropLayer(float2 uv, float t)
            {
                float2 UV = uv;
                uv.y += t * 0.75;
                float2 a = float2(6., 1.);
                float2 grid = a * 2.;
                float2 id = floor(uv * grid);
                uv.y += N(id.x);                       // per-column vertical shift
                id = floor(uv * grid);
                float3 n = N13(id.x * 35.2 + id.y * 2376.1);
                float2 st = frac(uv * grid) - float2(.5, 0.);
                float x = n.x - .5;
                float y = UV.y * 20.;
                float wiggle = sin(y + sin(y));
                x += wiggle * (.5 - abs(x)) * (n.z - .5);
                x *= .7;
                float ti = frac(t + n.z);
                y = (Saw(.85, ti) - .5) * .9 + .5;     // stuttering slide
                float2 p = float2(x, y);
                float d = length((st - p) * a.yx);
                float mainDrop = smoothstep(.4, .0, d);
                float r = sqrt(smoothstep(1., y, st.y));
                float trailFront = smoothstep(-.02, .02, st.y - y);
                float yy = frac(UV.y * 10.) + (st.y - .5);
                float dd = length(st - float2(x, yy));
                float droplets = smoothstep(.3, 0., dd);
                return mainDrop + droplets * r * trailFront;
            }

            // Height field of all drops at p (screen-height units, x aspect-corrected). Called 3 times per pixel.
            float DropHeight(float2 p, float t, float3 lv)
            {
                float s = StaticDrops(p, t) * lv.x;
                float m1 = DropLayer(p * 1.85, t) * lv.y;
                float m2 = DropLayer(p, t) * lv.z;
                return smoothstep(.3, 1., s + m1 + m2);
            }

            float4 Tap(float2 uv) { return tex2Dlod(_MainTex, float4(uv, 0, 0)); }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float px = 1. / _ScreenParams.y;
                float t = _LensTime;
                float3 add = 0;       // additive highlights
                float dark = 1;       // multiplicative darkening

                // ---- Drops: refract the sample uv by the height-field gradient ----
                if (_Drops > 0.001)
                {
                    float rain = _Drops;
                    float g = smoothstep(0., .04, rain);
                    float3 lv = float3(smoothstep(0., 1., rain) * 1.4, smoothstep(.25, .75, rain), smoothstep(0., .5, rain)) * g;
                    float2 p = (uv - .5) * float2(aspect, 1.);
                    float tt = t * .3;
                    const float e = .001;
                    float c  = DropHeight(p, tt, lv);
                    float cx = DropHeight(p + float2(e, 0), tt, lv);
                    float cy = DropHeight(p + float2(0, e), tt, lv);
                    float2 n = float2(cx - c, cy - c);
                    uv += n * _DropStrength * .6 * float2(1. / aspect, 1.);
                    float inDrop = step(.01, c);
                    dark *= 1. - .35 * saturate(length(n) * 9.) * inDrop;                   // darker rim
                    add += smoothstep(.04, .14, -n.y) * inDrop * .35;                        // highlight, upper side
                }

                // ---- Water sheet below the wobbling line ----
                float4 col;
                if (_Wash > 0.001)
                {
                    float u = i.uv.x, v = i.uv.y;
                    float wg = smoothstep(0., .05, _Wash);
                    float line_ = _WashLine + .012 * sin(u * 17. + t * 2.3) + .008 * sin(u * 43. - t * 3.1) + .004 * sin(u * 97. + t * 5.);
                    float d = v - line_;
                    float under = (1. - smoothstep(-2. * px, 2. * px, d)) * wg;

                    // wavy refraction, about 1.6 % of the screen at full strength
                    float2 wob = float2(sin(v * 18. + t * 2.1) + .5 * sin(v * 41. - t * 3.3 + u * 7.),
                                        sin(u * 14. + t * 1.7) + .5 * sin(u * 33. + v * 9. - t * 2.6));
                    uv += wob * .011 * _Wash * under * float2(1. / aspect, 1.);
                    // slight magnified bulge just under the line
                    uv.y += exp(-pow(max(-d, 0.) / .04, 2.)) * .03 * _Wash * under;

                    // cheap blur: centre + 6 taps on a ring (radius 0.5 % of screen height), only inside the water
                    float2 r = float2(.005 / aspect, .005) * under;
                    col = Tap(uv);
                    [unroll] for (int k = 0; k < 6; k++)
                    {
                        float a = k * 1.0472 + t * .5;
                        col += Tap(uv + float2(cos(a), sin(a)) * r);
                    }
                    col /= 7.;

                    // vertical flowing streaks, darker and tinted
                    float streak = sin(u * 120. + sin(u * 37.) * 3.) * sin(v * 8. - t * 4. + sin(u * 53.) * 2.);
                    col.rgb *= 1. + .06 * streak * under;
                    col.rgb = lerp(col.rgb, col.rgb * _Tint.rgb * 1.25, .55 * under);
                    dark *= 1. - .12 * under;

                    // thin bright meniscus on the line, wobbling along u
                    float m = exp(-pow(d / (2.5 * px), 2.)) * (.6 + .4 * sin(u * 60. + t * 4.));
                    add += m * .55 * wg * float3(.9, .95, 1.);
                }
                else
                {
                    col = Tap(uv);
                }

                col.rgb = col.rgb * dark + add;
                return fixed4(col.rgb * i.color.rgb, i.color.a);
            }
            ENDCG
        }
    }
}
