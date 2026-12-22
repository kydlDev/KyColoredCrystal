// KCC_Pattern.shader - the crystal patterns (Bubbles, Frosted, Cracked, Faceted, Stars, Stained crystal, Chipped,
// Honeycomb), drawn as a second layer over the game's crystal material. Everything is computed from the position in the world, in metres: no texture, the same size on
// every piece, and the pattern runs on over neighbouring pieces. Bubbles and Stars move by the shader's own clock, so the
// movement costs no CPU time.
Shader "KyColoredCrystal/Pattern"
{
    Properties
    {
        _Color ("Pattern colour", Color) = (1, 1, 1, 1)
        _Pattern ("0 Bubbles, 1 Frosted, 2 Cracked, 3 Faceted, 4 Stars, 5 Stained, 6 Chipped, 7 Honeycomb", Float) = 0
        _Strength ("Strength", Range(0, 1)) = 0.8
        _TimeShift ("Extra seconds (previews)", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+1" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            CGPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)
            float _Pattern, _Strength, _TimeShift;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 at : TEXCOORD0;     // world position along the piece's own axes, metres
                float3 side : TEXCOORD1;   // normal along the piece's own axes
                float3 normal : TEXCOORD2; // world normal
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3x3 axes = float3x3(normalize(unity_ObjectToWorld._m00_m10_m20),
                    normalize(unity_ObjectToWorld._m01_m11_m21), normalize(unity_ObjectToWorld._m02_m12_m22));
                o.at = mul(axes, world);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.side = mul(axes, o.normal);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            // whole-number hash: steady far away from the world's centre, where sin() hashes break up
            float2 hash2(int2 cell, int salt)
            {
                uint2 h = uint2(cell) * uint2(1597334677u, 3812015801u) + uint(salt) * 2798796415u;
                uint n = (h.x ^ h.y) * 1597334677u;
                n ^= n >> 15;
                uint m = n * 2246822519u;
                m ^= m >> 13;
                return float2(n & 0xffffu, m & 0xffffu) / 65535.0;
            }

            float noise(float2 p)
            {
                int2 c = int2(floor(p));
                float2 f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash2(c, 7).x, hash2(c + int2(1, 0), 7).x, f.x),
                    lerp(hash2(c + int2(0, 1), 7).x, hash2(c + int2(1, 1), 7).x, f.x), f.y);
            }

            // nearest and second nearest cell point: x = distance to the edge between them, yz = random of the cell
            float3 cells(float2 p, int salt)
            {
                int2 c = int2(floor(p));
                float2 f = frac(p);
                float2 best = 0;
                float2 id = 0;
                float near = 9;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 r = float2(x, y) + hash2(c + int2(x, y), salt) - f;
                        float d = dot(r, r);
                        if (d < near) { near = d; best = r; id = hash2(c + int2(x, y), salt + 31); }
                    }
                float edge = 9;
                for (int j = -2; j <= 2; j++)
                    for (int i = -2; i <= 2; i++)
                    {
                        float2 r = float2(i, j) + hash2(c + int2(i, j), salt) - f;
                        float2 away = r - best;
                        if (dot(away, away) > 0.0001) edge = min(edge, dot(0.5 * (best + r), normalize(away)));
                    }
                return float3(edge, id);
            }

            float bubbleLayer(float2 p, float size, float speed, float t, float wide, int salt)
            {
                p = p / size;
                p.y -= t * speed / size;
                int2 c = int2(floor(p));
                float sum = 0;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        int2 id = c + int2(x, y);
                        float2 rnd = hash2(id, salt);
                        float2 more = hash2(id, salt + 5);
                        if (more.x > 0.62) continue; // empty cells, so the bubbles are not in rows
                        float radius = lerp(0.10, 0.30, more.y);
                        float2 centre = float2(id) + 0.3 + 0.4 * rnd;
                        centre.x += 0.12 * sin(t * 1.3 + rnd.y * 40);
                        float2 r = p - centre;
                        float d = length(r) / radius;
                        float soft = wide / (size * radius) + 0.02;
                        float ring = smoothstep(0.62, 0.95, d) * (1 - smoothstep(1 - soft, 1 + soft, d));
                        float body = 0.16 * (1 - smoothstep(1 - soft, 1 + soft, d));
                        float shine = 1 - smoothstep(0.10, 0.24, length(r / radius - float2(-0.35, 0.40)));
                        sum = max(sum, max(ring * 0.9 + body, shine));
                    }
                return sum;
            }

            float starLayer(float2 p, float size, float2 drift, float t, int salt)
            {
                p = p / size + drift * t / size;
                int2 c = int2(floor(p));
                float sum = 0;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        int2 id = c + int2(x, y);
                        float2 rnd = hash2(id, salt);
                        float2 more = hash2(id, salt + 5);
                        if (more.x > 0.7) continue;
                        float2 r = (p - float2(id) - 0.25 - 0.5 * rnd) / lerp(0.10, 0.26, more.y);
                        float twinkle = 0.55 + 0.45 * sin(t * lerp(1.0, 2.6, rnd.x) + rnd.y * 40);
                        float2 a = abs(r);
                        float rays = saturate(1 - (sqrt(a.x) + sqrt(a.y)));    // a star with four points
                        float core = saturate(1 - length(r) * 3.5);
                        sum = max(sum, saturate(rays * 2.6 + core * 1.5) * twinkle);
                    }
                return sum;
            }

            // six-sided cells: x = distance to the wall (0 at the wall, 0.5 in the middle), yz = random of the cell
            float3 hexagons(float2 p, int salt)
            {
                const float2 s = float2(1, 1.7320508);
                float4 c = floor(float4(p, p - float2(0.5, 1)) / s.xyxy) + 0.5;
                float4 r = float4(p - c.xy * s, p - (c.zw + 0.5) * s);
                bool first = dot(r.xy, r.xy) < dot(r.zw, r.zw);
                float2 at = first ? r.xy : r.zw;
                int2 id = first ? int2(floor(c.xy)) * 2 : int2(floor(c.zw)) * 2 + 1;
                float2 a = abs(at);
                return float3(0.5 - max(dot(a, s * 0.5), a.x), hash2(id, salt));
            }

            // x = how much of the pattern colour, y = -1..1 darker or lighter than it (facets)
            float2 pattern(float2 p, float t, float wide)
            {
                int kind = int(_Pattern + 0.5);
                float2 drawn = 0;
                if (kind == 4)
                {
                    drawn = float2(max(starLayer(p, 0.42, float2(0.018, 0.010), t, 81),
                        0.8 * starLayer(p + 5.3, 0.20, float2(-0.012, 0.016), t, 91)), 0);
                }
                if (kind == 5)
                {
                    // stained crystal: panes of different shades between lead lines
                    float3 cut = cells(p * 4.2, 71);
                    float line1 = 1 - smoothstep(0.012, 0.035 + wide * 8, cut.x);
                    float sheen = dot(cut.yz * 2 - 1, normalize(float2(0.5, 0.8)));
                    drawn = float2(saturate(max(abs(sheen) * 0.55, line1 * 0.8)), line1 > 0.5 ? 1 : sheen);
                }
                if (kind == 6)
                {
                    // chipped: a net of breaks, some fields splintered into small ones
                    float2 bent = p + 0.06 * (float2(noise(p * 5), noise(p * 5 + 9)) - 0.5);
                    float3 big = cells(bent * 2.4, 51);
                    float3 small = cells(bent * 7.5, 61);
                    float line1 = 1 - smoothstep(0.010, 0.026 + wide * 4.8, big.x);
                    float line2 = (1 - smoothstep(0.012, 0.035 + wide * 15, small.x)) * step(0.62, big.y);
                    float veil = 0.13 * big.z * (1 - smoothstep(0, 0.35, big.x));
                    drawn = float2(saturate(max(line1, 0.6 * line2) + veil), 0);
                }
                if (kind == 7)
                {
                    // honeycomb: thick wax walls, cells that get deeper to the middle, some of them filled
                    const float size = 0.34;
                    float3 cell = hexagons(p / size + 0.05 * (float2(noise(p * 9), noise(p * 9 + 13)) - 0.5), 101);
                    float soft = wide / size * 1.5;
                    float wall = 1 - smoothstep(0.055, 0.075 + soft, cell.x);
                    float rim = (1 - smoothstep(0.075, 0.22, cell.x)) * 0.30;
                    float filled = step(0.66, cell.y) * (0.24 + 0.16 * cell.z);
                    drawn = float2(saturate(max(wall * 0.95, max(rim, filled))), 0);
                }
                if (kind == 0)
                {
                    drawn = float2(max(bubbleLayer(p, 0.34, 0.10, t, wide, 11),
                        0.75 * bubbleLayer(p + 3.7, 0.17, 0.065, t, wide, 23)), 0);
                }
                if (kind == 1)
                {
                    float cloud = noise(p * 3) * 0.5 + noise(p * 8) * 0.3 + noise(p * 21) * 0.2;
                    float grain = noise(p * 160);
                    float3 ice = cells(p * 26, 41);
                    float needles = 1 - smoothstep(0, 0.10, ice.x);
                    drawn = float2(saturate(0.34 + 0.38 * cloud + 0.16 * grain + 0.16 * needles * cloud), 0);
                }
                if (kind == 2)
                {
                    // long cracks that thin out and end, finer ones branching off in places, a pale break surface
                    float2 bent = p + 0.16 * (float2(noise(p * 2.3), noise(p * 2.3 + 17)) - 0.5) +
                        0.03 * (float2(noise(p * 13), noise(p * 13 + 29)) - 0.5);
                    float3 big = cells(bent * 1.55, 51);
                    float3 small = cells(bent * float2(5.5, 4.3), 61);
                    float alive = smoothstep(0.30, 0.52, noise(p * 1.9 + 5));
                    float fine = smoothstep(0.52, 0.72, noise(p * 2.7 + 41));
                    float width1 = 0.0045 * alive * (0.5 + noise(p * 9)) * 1.55;
                    float width2 = 0.0022 * fine * 4.9;
                    float line1 = alive * (1 - smoothstep(width1, width1 + wide * 1.8 + 0.002, big.x));
                    float line2 = fine * (1 - smoothstep(width2, width2 + wide * 5.5 + 0.004, small.x));
                    float veil = 0.30 * alive * pow(saturate(1 - big.x * 5), 3) * noise(p * 17);
                    drawn = float2(saturate(max(line1, 0.65 * line2) + veil), 0);
                }
                if (kind == 3)
                {
                    // a cut gem: rows of triangles, each one tilted to the light in its own way
                    float2 q = p * 3.1;
                    float2 s = float2(q.x - q.y * 0.57735, q.y * 1.1547);
                    int2 c = int2(floor(s));
                    float2 r = frac(s);
                    int upper = r.x + r.y > 1 ? 1 : 0;
                    float3 bary = upper == 1 ? float3(1 - r.x, 1 - r.y, r.x + r.y - 1) : float3(r.x, r.y, 1 - r.x - r.y);
                    float2 rnd = hash2(c, 71 + upper);
                    float edge = min(bary.x, min(bary.y, bary.z));
                    float line1 = 1 - smoothstep(0.006, 0.014 + wide * 3.6, edge);
                    float across = dot(bary, float3(0.9, 0.2, -0.6)) * 0.35; // the light runs over each face
                    float sheen = (rnd.x * 2 - 1) * 0.8 + across;
                    drawn = float2(saturate(max(abs(sheen) * 0.62, line1 * 0.55)), line1 > 0.4 ? 1 : sheen);
                }
                return drawn;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 n = abs(i.side);
                float2 p = n.y > max(n.x, n.z) ? i.at.xz : (n.x > n.z ? i.at.zy : i.at.xy);
                float wide = max(length(ddx(i.at)), length(ddy(i.at))); // metres per pixel
                float2 drawn = pattern(p, _Time.y + _TimeShift, wide);
                float4 colour = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                // facets that turn away from the light go the other way (dark on a light pattern and back)
                float bright = dot(colour.rgb, float3(0.299, 0.587, 0.114));
                float3 other = bright > 0.5 ? colour.rgb * 0.12 : lerp(colour.rgb, 1, 0.85);
                if (int(_Pattern + 0.5) == 5) other = 1 - colour.rgb; // stained panes take the opposite colour
                float3 paint = drawn.y < 0 ? other : colour.rgb;
                float3 normal = normalize(i.normal);
                float3 light = max(0, ShadeSH9(float4(normal, 1))) +
                    _LightColor0.rgb * (0.35 + 0.65 * saturate(dot(normal, _WorldSpaceLightPos0.xyz)));
                fixed4 result = fixed4(paint * saturate(light), saturate(drawn.x * _Strength * colour.a));
                UNITY_APPLY_FOG(i.fogCoord, result);
                return result;
            }
            ENDCG
        }
    }
    Fallback Off
}