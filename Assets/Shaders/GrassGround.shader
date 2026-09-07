Shader "Custom/GrassGround"
{
    Properties
    {
        _ColorDark ("Grass Dark", Color) = (0.12, 0.28, 0.08, 1)
        _ColorLight ("Grass Light", Color) = (0.35, 0.55, 0.18, 1)
        _DirtColor ("Dirt Patch", Color) = (0.32, 0.26, 0.15, 1)
        _Tiling ("Tiling", Range(1, 200)) = 60
        _PatchScale ("Patch Scale", Range(0.01, 1)) = 0.12
        _DirtAmount ("Dirt Amount", Range(0, 1)) = 0.25
        _BladeContrast ("Blade Contrast", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader
            #include "UnityCG.cginc"

            uniform float4 _ColorDark;
            uniform float4 _ColorLight;
            uniform float4 _DirtColor;
            uniform float _Tiling;
            uniform float _PatchScale;
            uniform float _DirtAmount;
            uniform float _BladeContrast;

            struct vertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct vertexOutput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float valueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

                float a = hash21(cell);
                float b = hash21(cell + float2(1.0, 0.0));
                float c = hash21(cell + float2(0.0, 1.0));
                float d = hash21(cell + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float sum = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    sum += valueNoise(p) * amp;
                    p *= 2.0;
                    amp *= 0.5;
                }
                return sum;
            }

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.vertex = UnityObjectToClipPos(i.vertex);
                o.uv = i.uv;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float2 uv = o.uv * _Tiling;

                float detailFade = saturate(1.0 - fwidth(uv.x) * 0.35);

                float patch = fbm(o.uv * _Tiling * _PatchScale);

                float2 bladeCell = float2(uv.x * 3.0, uv.y);
                float blades = hash21(floor(bladeCell));
                blades = lerp(0.5, blades, _BladeContrast * detailFade);

                float grain = valueNoise(uv * 2.0);
                grain = lerp(0.5, grain, detailFade);

                float3 grass = lerp(_ColorDark.rgb, _ColorLight.rgb, saturate(patch * 1.4));
                grass *= 0.7 + 0.6 * blades;
                grass *= 0.85 + 0.3 * grain;

                float dirtMask = saturate((fbm(o.uv * _Tiling * _PatchScale * 0.5 + 17.3) - (1.0 - _DirtAmount)) * 4.0);
                float3 finalColor = lerp(grass, _DirtColor.rgb, dirtMask * detailFade);

                return fixed4(finalColor, 1.0);
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
