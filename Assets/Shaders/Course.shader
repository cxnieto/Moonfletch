Shader "Course/GradientBackground"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BgColor ("Background", Color) = (1, 1, 1, 1)
        _ColorA ("Color A", Color) = (0.85, 0.1, 0.05, 1)
        _ColorB ("Color B", Color) = (0.05, 0.6, 0.1, 1)
        _ColorC ("Color C", Color) = (0.9, 0.7, 0.1, 1)
        _Speed ("Speed", Range(0, 1)) = 0.15
    }

    SubShader
    {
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

            uniform sampler2D _MainTex;
            uniform float4 _MainTex_ST;
            uniform float4 _BgColor;
            uniform float4 _ColorA;
            uniform float4 _ColorB;
            uniform float4 _ColorC;
            uniform float _Speed;

            float blob(float2 suv, float rate, float phase, float height)
            {
                float h = sin((suv.x * rate + phase) * 3.14159265) * 0.5 + 0.5;
                float v = sin((suv.y + height) * 3.14159265) * 0.5 + 0.5;
                float m = h * v;
                return m * m * m * m;
            }

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.vertex = UnityObjectToClipPos(i.vertex);
                o.uv = TRANSFORM_TEX(i.uv, _MainTex);
                o.suv = i.uv;
                o.suv.x -= _Time.y * _Speed;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float a = blob(o.suv, 2, 0.0, 0.30);
                float b = blob(o.suv, 2, 0.9, -0.25);
                float c = blob(o.suv, 3, 0.4, 0.05);

                fixed4 col = _BgColor * (1 - a) + _ColorA * a;
                col = col * (1 - b) + _ColorB * b;
                col = col * (1 - c) + _ColorC * c;
                return col * tex2D(_MainTex, o.uv);
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
