// CRT_Sonar_Contacts - the American sonar's contact scope (MAIN_GDD: Karşı torpido). Drawn procedurally on one quad
// over Listening_Contact_CRT: a bow-up 360° scope with range rings, bearing ticks and a turning sweep; American
// submarines (diamonds) and torpedoes (dots with a wake) glow when the sweep passes and fade; our torpedo runs out on a
// dashed line; the large crosshair (its ring is the blast radius) closes its corner brackets and pulses over a target,
// and its ring fills like a gauge while the tube reloads. Side panels: tube load bar (left), four hull blocks (right).
// Blasts ring out, a hull hit flashes the tube with static. Phosphor green like the station's other screens.
// Pipeline: URP 17 forward, Unity 6000.6; one small screen, no texture reads, up to 16 contacts and 4 blasts per pixel.
// Contacts and blasts come in as arrays from SonarScopePresenter. Author: Turan with Claude Code, 2026-11-28.
Shader "UnderPressure/CRT_Sonar_Contacts"
{
    Properties
    {
        _Phosphor    ("Phosphor", Color) = (0.36, 1, 0.45, 1)
        _PhosphorDim ("Phosphor dim", Color) = (0.04, 0.16, 0.07, 1)
        _Back        ("Tube black", Color) = (0.006, 0.03, 0.012, 1)
        _Warn        ("Warning", Color) = (1, 0.32, 0.2, 1)
        _Brightness  ("Brightness", Range(0, 6)) = 2.2
        _Aspect      ("Width / height", Float) = 1.76
        _ScopeR      ("Scope radius (of height)", Float) = 0.43
        _Curvature   ("Barrel curve", Range(0, 0.3)) = 0.06
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "SonarScope"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define MAX_CONTACTS 16
            #define MAX_BLASTS 4
            #define TAU 6.2831853

            CBUFFER_START(UnityPerMaterial)
                half4 _Phosphor, _PhosphorDim, _Back, _Warn;
                float _Brightness, _Aspect, _ScopeR, _Curvature;
            CBUFFER_END

            // set per frame by script (not per material)
            float _ScopeTime;          // unscaled seconds
            float _Sweep;              // sweep angle, radians clockwise from the bow
            float4 _AimState;          // xy crosshair (scope), z ring radius (scope), w lock 0..1
            float4 _TubeState;         // x load 0..1, y ready 0/1, z dry-fire flash 0..1, w power-on 0..1
            float4 _HullState;         // x hits, y max, z hit flash 0..1, w sink 0..1
            float _ContactCount;
            float4 _C[MAX_CONTACTS];   // xy scope pos, z kind (0 sub, 1 American torpedo, 2 ours), w glow 0..1
            float4 _CD[MAX_CONTACTS];  // xy scope direction (unit); ours: zw target (scope); theirs: z seconds since first seen
            float4 _B[MAX_BLASTS];     // xy scope pos, z age s (<0 unused), w 1 = killed something
            float4 _HitDir;            // xy direction of the last hull hit (scope), z age s (<0 none)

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

            // soft line of width w at distance d (in scope units); px = one screen "pixel" in scope units
            float Line(float d, float w, float px) { return saturate(1 - (abs(d) - w) / px); }

            float SegDist(float2 p, float2 a, float2 b)
            {
                float2 pa = p - a, ba = b - a;
                float h = saturate(dot(pa, ba) / max(dot(ba, ba), 1e-6));
                return length(pa - ba * h);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 c = i.uv * 2 - 1;
                c *= (1 + _Curvature * dot(c, c)) / (1 + 2 * _Curvature);
                float2 uv = c * 0.5 + 0.5;

                // power-on: the picture opens from a bright line
                float on = _TubeState.w;
                float openY = smoothstep(0, 0.6, on);
                float band = abs(uv.y - 0.5);
                float lineOn = (1 - smoothstep(0, 0.012 + 0.5 * openY, band)) * (1 - openY) * 3 * step(0.001, on);
                float visible = step(band, 0.5 * openY + 0.004);

                // p: centred, height units; q: scope units (unit disc = range)
                float2 p = float2((uv.x - 0.5) * _Aspect, uv.y - 0.5);
                float2 q = p / _ScopeR;
                float r = length(q);
                float px = 1.6 / (_ScopeR * 340);   // ~1 texel of a 340-line tube, in scope units

                float3 col = _Back.rgb;
                float g = 0;      // phosphor glow accumulated
                float warn = 0;   // warning tint

                // ---- scope face
                float inside = 1 - smoothstep(1 - px, 1 + px, r);
                col += _PhosphorDim.rgb * 0.35 * inside * (1 - r * 0.5);
                float rings = Line(r - 1, 0.008, px) * 0.9 + Line(r - 2.0 / 3.0, 0.002, px) * 0.35 + Line(r - 1.0 / 3.0, 0.002, px) * 0.35;
                float ang = atan2(q.x, q.y);                  // clockwise from the bow
                float a01 = frac(ang / TAU + 1);
                float tick30 = Line(frac(a01 * 12 + 0.5) - 0.5, 0.012, 0.02) * step(0.93, r) * step(r, 1.0);
                float tick10 = Line(frac(a01 * 36 + 0.5) - 0.5, 0.02, 0.04) * step(0.965, r) * step(r, 1.0) * 0.6;
                float cross = (Line(q.x, 0.0015, px) + Line(q.y, 0.0015, px)) * inside * 0.18;
                // the bow mark: a small notch above the rim
                float bow = step(abs(q.x), 0.035 * (1.12 - q.y) * 5) * step(1.03, q.y) * step(q.y, 1.1);
                g += rings + tick30 + tick10 * 0.7 + cross + bow * 0.8;
                float rimMarks = g;   // the only marks allowed outside the scope's disc

                // own boat: small bright cross in the middle
                g += (Line(q.x, 0.004, px) * step(abs(q.y), 0.03) + Line(q.y, 0.004, px) * step(abs(q.x), 0.03)) * 0.9;

                // ---- sweep
                float behind = frac((_Sweep - ang) / TAU + 1);   // 0 at the beam, grows behind it
                float wedge = exp(-behind * 10) * 0.28 * inside;
                float edge = Line(behind * r * TAU, 0.004, px * 1.5) * inside * step(behind, 0.5);
                g += wedge + edge * 0.9;

                // ---- contacts
                [loop] for (int k = 0; k < MAX_CONTACTS; k++)
                {
                    if (k >= (int)_ContactCount) break;
                    float4 cc = _C[k];
                    float4 cd = _CD[k];
                    float2 d = q - cc.xy;
                    float glow = cc.w;
                    if (cc.z < 0.5)
                    {
                        // American submarine: hollow diamond with a bright core, long axis along its course
                        float2 f = cd.xy, s = float2(f.y, -f.x);
                        float2 l = float2(dot(d, s), dot(d, f));
                        float dm = abs(l.x) / 0.05 + abs(l.y) / 0.08;      // big enough to read at a glance
                        float shape = Line(dm - 1, 0.08, 0.1) + saturate(1 - dm * 2.2);
                        float halo = exp(-dot(d, d) / 0.012) * 0.4;
                        g += (shape + halo) * glow;
                    }
                    else if (cc.z < 1.5)
                    {
                        // American torpedo: the danger on the scope, drawn red: a hot dot, a pulsing ring, a long wake
                        float blink = 0.7 + 0.3 * step(0.5, frac(_ScopeTime * 3.1 + k * 0.37));
                        float dot0 = exp(-dot(d, d) / 0.0006) * 1.8;
                        float2 tail = cc.xy - cd.xy * 0.18;
                        float wake = Line(SegDist(q, tail, cc.xy), 0.004, px) * saturate(dot(q - tail, cd.xy) / 0.18) * 0.9;
                        float pr = 0.035 + 0.012 * sin(_ScopeTime * 9 + k);
                        float ring = Line(length(d) - pr, 0.003, px) * 0.9;
                        float v = (dot0 + wake + ring) * glow * blink;
                        warn += v * 1.6;
                        g += v * 0.15;
                    }
                    else
                    {
                        // ours: always bright (it is our own signal); dashed run from it to its target, target tick
                        // a bright head with a wake back towards our boat, so the run out from the centre is seen
                        float dot0 = exp(-dot(d, d) / 0.0005) * 2.4;
                        float2 owake = cc.xy - cd.xy * 0.14;
                        dot0 += Line(SegDist(q, owake, cc.xy), 0.004, px) * saturate(dot(q - owake, cd.xy) / 0.14) * 1.1;
                        float2 tgt = cd.zw;
                        float sd = SegDist(q, cc.xy, tgt);
                        float along = length(q - cc.xy);
                        float dash = step(0.5, frac(along * 28 - _ScopeTime * 6));
                        float run = Line(sd, 0.002, px) * dash * 0.7;
                        float2 dt = q - tgt;
                        float mark = Line(abs(dt.x) + abs(dt.y) - 0.025, 0.002, px) * 0.8;
                        g += dot0 + run + mark;
                    }
                }

                // ---- a new American contact rings out once so it is noticed (subs green, torpedoes red)
                [loop] for (int n2 = 0; n2 < MAX_CONTACTS; n2++)
                {
                    if (n2 >= (int)_ContactCount) break;
                    float4 nc = _C[n2];
                    float age = _CD[n2].z;
                    if (nc.z > 1.5 || age > 1.6) continue;
                    float nr = 0.03 + 0.22 * (1 - exp(-age * 2.5));
                    float ping = Line(length(q - nc.xy) - nr, 0.004, px * 1.5) * (1 - age / 1.6) * 1.3;
                    if (nc.z < 0.5) g += ping; else warn += ping * 1.5;
                }

                // ---- the direction the last hit came from: a red arc on the rim and a short pointer, fading
                if (_HitDir.z >= 0)
                {
                    float hd = atan2(_HitDir.x, _HitDir.y);
                    float da = abs(frac((ang - hd) / TAU + 0.5) - 0.5) * TAU;   // angle to the hit bearing
                    float fade = saturate(1 - _HitDir.z / 3.0) * (0.75 + 0.25 * step(0.5, frac(_ScopeTime * 5)));
                    float arc = Line(r - 1.0, 0.018, px * 2) * saturate(1 - da / 0.45);
                    float2 hp = normalize(_HitDir.xy + 1e-5);
                    float pointer = Line(SegDist(q, hp * 0.75, hp * 0.97), 0.006, px) * step(r, 1.0);
                    warn += (arc * 2.5 + pointer * 2) * fade;
                }

                // ---- blasts: white-hot flash, an expanding ring, a soft afterglow
                [unroll] for (int b = 0; b < MAX_BLASTS; b++)
                {
                    float4 bb = _B[b];
                    if (bb.z < 0) continue;
                    float t = bb.z;
                    float dd = length(q - bb.xy);
                    float rr = 0.03 + 0.55 * (1 - exp(-t * 4.5));
                    float ring = Line(dd - rr, 0.006 + 0.01 * t, px * 2) * exp(-t * 2.2);
                    float core = exp(-dd * dd / (0.004 + 0.02 * t)) * (t < 0.07 ? 5 : 2.5 * exp(-t * 5));
                    float shards = 0;
                    if (bb.w > 0.5)
                    {
                        // a kill: a few bright fragments fly out and fade
                        [unroll] for (int s = 0; s < 6; s++)
                        {
                            float aa = s * 1.047 + bb.x * 7.1;
                            float2 sp = bb.xy + float2(sin(aa), cos(aa)) * (0.02 + 0.16 * (1 - exp(-t * 3)));
                            float2 sd2 = q - sp;
                            shards += exp(-dot(sd2, sd2) / 0.00008) * exp(-t * 1.8) * 1.4;
                        }
                    }
                    g += ring * 1.4 + core + shards;
                }

                // ---- crosshair (large: its ring is the blast radius)
                {
                    float2 a = _AimState.xy;
                    float R = _AimState.z;
                    float lock = _AimState.w;
                    float load = _TubeState.x;
                    float ready = _TubeState.y;
                    float2 d = q - a;
                    float dl = length(d);
                    float da = frac(atan2(d.x, d.y) / TAU + 1);    // 0 at top, clockwise
                    float pulse = 0.5 + 0.5 * sin(_ScopeTime * 12);
                    float ringW = 0.0035 + 0.002 * lock * pulse;
                    float ring = Line(dl - R, ringW, px);
                    // reloading: dim dashed ring with a bright arc that fills clockwise
                    float dashes = step(0.45, frac(da * 24));
                    float filled = step(da, load);
                    float ringLook = ready > 0.5 ? 1 : lerp(0.18 * dashes, 0.85, filled);
                    float bright = (0.9 + 0.6 * lock * pulse) * ringLook;
                    g += ring * bright;
                    // four ticks outside the ring, a gap in the middle with a small centre dot
                    float tx = Line(d.x, 0.0025, px) * step(R + 0.012, abs(d.y)) * step(abs(d.y), R + 0.05);
                    float ty = Line(d.y, 0.0025, px) * step(R + 0.012, abs(d.x)) * step(abs(d.x), R + 0.05);
                    float inner = (Line(d.x, 0.002, px) * step(0.02, abs(d.y)) * step(abs(d.y), 0.045)
                                 + Line(d.y, 0.002, px) * step(0.02, abs(d.x)) * step(abs(d.x), 0.045)) * 0.8;
                    float centre = exp(-dl * dl / 0.00002) * 1.2;
                    g += (tx + ty) * 0.9 + inner + centre;
                    // corner brackets close in over a target
                    float bo = R * lerp(1.42, 1.08, lock);
                    float bl = R * 0.32;
                    float2 ad = abs(d);
                    float br = (Line(ad.x - bo, 0.0035, px) * step(bo - bl, ad.y) * step(ad.y, bo)
                              + Line(ad.y - bo, 0.0035, px) * step(bo - bl, ad.x) * step(ad.x, bo));
                    g += br * (0.35 + 1.2 * lock * (0.7 + 0.3 * pulse));
                    // dry fire: the ring blinks red once
                    warn += ring * _TubeState.z * 3;
                }

                g = rimMarks + (g - rimMarks) * inside;   // blasts, contacts and the crosshair stop at the rim

                // ---- side panels: tube load (left), hull (right)
                float side = _ScopeR + 0.07;
                float px2 = 1.0 / 340;
                {
                    // tube: a vertical bar, 20 cells, fills while loading; full and bright when ready
                    float2 pp = p - float2(-side - 0.12, 0);
                    float inBar = step(abs(pp.x), 0.035) * step(abs(pp.y + 0.03), 0.26);
                    float cellY = (pp.y + 0.29) / 0.52;            // 0 bottom … 1 top
                    float cell = step(0.18, frac(cellY * 20));
                    float fill = step(cellY, _TubeState.x);
                    float frame = Line(max(abs(pp.x) - 0.045, abs(pp.y + 0.03) - 0.27), 0.0015, px2);
                    float blinkReady = _TubeState.y > 0.5 ? 0.85 + 0.15 * sin(_ScopeTime * 4) : 0.75;
                    g += inBar * cell * (fill * blinkReady * 1.2 + 0.08) + frame * 0.6;
                }
                {
                    // hull: four blocks top to bottom; a lost block goes dark with a red outline and blinks right after the hit
                    float2 pp = p - float2(side + 0.12, 0);
                    float hits = _HullState.x;
                    float maxH = max(1, _HullState.y);
                    [unroll] for (int h = 0; h < 4; h++)
                    {
                        if (h >= (int)maxH) break;
                        float cy = 0.17 - h * 0.115;
                        float2 bp = pp - float2(0, cy);
                        float box = step(abs(bp.x), 0.04) * step(abs(bp.y), 0.04);
                        float outline = Line(max(abs(bp.x) - 0.045, abs(bp.y) - 0.045), 0.0015, px2);
                        bool lost = h >= (int)(maxH - hits);          // blocks go from the bottom up
                        if (!lost) g += box * 1.0 + outline * 0.6;
                        else
                        {
                            float justLost = (h == (int)(maxH - hits)) ? _HullState.z : 0;
                            float blink = justLost > 0 ? step(0.5, frac(_ScopeTime * 6)) : 0;
                            warn += outline * 1.2 + box * (0.08 + justLost * blink * 1.5);
                        }
                    }
                }

                // ---- hull hit: red flash and static over the whole tube; sinking: the picture tears and dies
                float hitF = _HullState.z;
                float sink = _HullState.w;
                float noise = Hash(floor(uv * float2(220, 140)) + floor(_ScopeTime * 30));
                float flashNoise = noise * saturate(hitF + sink);
                col += _Phosphor.rgb * g * 0.42;
                col += _Warn.rgb * warn * 0.55;
                col += (_Warn.rgb * 0.5 + flashNoise * 0.3) * hitF * 0.6;
                col = lerp(col, noise.xxx * _PhosphorDim.rgb * 2, saturate(hitF * 0.5 + sink));

                // ---- tube character: scanlines, rolling band, flicker, vignette
                float scan = 0.78 + 0.22 * sin(uv.y * 340 * 3.14159);
                float roll = 1 + 0.06 * exp(-pow(frac(uv.y * 0.5 - _ScopeTime * 0.11) - 0.5, 2) * 60);
                float flick = 1 - 0.025 * Hash(float2(floor(_ScopeTime * 24), 3));
                float2 vc = uv - 0.5;
                float vig = saturate(1 - dot(vc, vc) * 1.4);
                col *= scan * roll * flick * vig;
                col += _PhosphorDim.rgb * noise * 0.05;   // faint green grain

                float3 outC = col * _Brightness * visible * on + _Phosphor.rgb * lineOn;
                float edgeMask = step(abs(c.x), 1) * step(abs(c.y), 1);
                return half4(outC * edgeMask, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
