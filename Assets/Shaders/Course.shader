Shader "Course/GradientBackground"
{
    Properties
    {
        _BgColor ("Background", Color) = (1, 1, 1, 1)
        _ColorA ("Color A", Color) = (0.85, 0.1, 0.05, 1)
        _ColorB ("Color B", Color) = (0.05, 0.6, 0.1, 1)
        _ColorC ("Color C", Color) = (0.9, 0.7, 0.1, 1)
        _Speed ("Speed", Range(0, 1)) = 0.15
        _Spread ("Spread", Range(0.3, 3)) = 1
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

            struct vertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct vertexOutput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 suv : TEXCOORD1;
            };

            uniform float4 _BgColor;
            uniform float4 _ColorA;
            uniform float4 _ColorB;
            uniform float4 _ColorC;
            uniform float _Speed;
            uniform float _Spread;

            float blob(float2 suv, float rate, float phase, float height)
            {
                float h = sin((suv.x * rate + phase) * 3.14159265);
                float v = sin((suv.y + height) * 3.14159265);
                float mask = saturate(h * _Spread) * saturate(v);
                return mask * mask;
            }

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.vertex = UnityObjectToClipPos(i.vertex);
                o.uv = i.uv;
                o.suv = i.uv;
                o.suv.x -= _Time.y * _Speed;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float a = blob(o.suv, 2, 0.0, 0.30);
                float b = blob(o.suv, 2, 0.9, -0.25);
                float c = blob(o.suv, 3, 0.4, 0.05);

                fixed4 col = _BgColor;
                col = lerp(col, _ColorA, a);
                col = lerp(col, _ColorB, b);
                col = lerp(col, _ColorC, c);
                return col;
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
