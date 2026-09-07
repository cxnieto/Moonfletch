Shader "Custom/WoodButton"
{
    Properties
    {
        _WoodDark ("Wood Dark", Color) = (0.28, 0.16, 0.07, 1)
        _WoodLight ("Wood Light", Color) = (0.55, 0.36, 0.18, 1)
        _FrameColor ("Frame Color", Color) = (0.18, 0.10, 0.04, 1)
        _GrainScale ("Grain Scale", Range(1, 60)) = 22
        _GrainStretch ("Grain Stretch", Range(1, 30)) = 9
        _RingContrast ("Ring Contrast", Range(0, 1)) = 0.55
        _FrameWidth ("Frame Width", Range(0, 0.3)) = 0.07
        _CornerRadius ("Corner Radius", Range(0, 0.5)) = 0.12
        _Tint ("Tint", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader
            #include "UnityCG.cginc"

            uniform float4 _WoodDark;
            uniform float4 _WoodLight;
            uniform float4 _FrameColor;
            uniform float _GrainScale;
            uniform float _GrainStretch;
            uniform float _RingContrast;
            uniform float _FrameWidth;
            uniform float _CornerRadius;
            uniform float4 _Tint;

            struct vertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct vertexOutput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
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

            float roundedBox(float2 uv, float radius)
            {
                float2 centered = abs(uv - 0.5) - (0.5 - radius);
                float2 clamped = max(centered, 0.0);
                return length(clamped) + min(max(centered.x, centered.y), 0.0) - radius;
            }

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.vertex = UnityObjectToClipPos(i.vertex);
                o.uv = i.uv;
                o.color = i.color;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float2 uv = o.uv;

                float2 grainUv = float2(uv.x * _GrainScale, uv.y * _GrainScale / _GrainStretch);
                float grain = fbm(grainUv);

                float rings = frac(grain * 6.0);
                rings = abs(rings * 2.0 - 1.0);
                rings = lerp(1.0, rings, _RingContrast);

                float fiber = valueNoise(float2(uv.x * _GrainScale * 4.0, uv.y * 2.0));

                float3 wood = lerp(_WoodDark.rgb, _WoodLight.rgb, saturate(grain * 1.2));
                wood *= 0.72 + 0.42 * rings;
                wood *= 0.92 + 0.16 * fiber;

                float outer = roundedBox(uv, _CornerRadius);
                float inner = roundedBox(uv, max(_CornerRadius - _FrameWidth, 0.001)) + _FrameWidth;

                float edge = fwidth(outer) + 0.0005;
                float shape = 1.0 - smoothstep(-edge, edge, outer);
                float frameMask = 1.0 - smoothstep(-edge, edge, inner);

                float3 finalColor = lerp(_FrameColor.rgb, wood, frameMask);

                float bevel = smoothstep(0.0, 0.35, uv.y);
                finalColor *= 0.85 + 0.25 * bevel;

                fixed4 result = fixed4(finalColor, shape) * _Tint * o.color;
                return result;
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
