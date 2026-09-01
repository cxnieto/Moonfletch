Shader "Curso/TargetFace"
{
    Properties
    {
        _ColorGold ("Gold", Color) = (1, 0.84, 0.1, 1)
        _ColorRed ("Red", Color) = (0.85, 0.12, 0.12, 1)
        _ColorBlue ("Blue", Color) = (0.1, 0.45, 0.85, 1)
        _ColorBlack ("Black", Color) = (0.08, 0.08, 0.08, 1)
        _ColorWhite ("White", Color) = (0.95, 0.95, 0.95, 1)
        _LineColor ("Ring Line", Color) = (0, 0, 0, 1)
        _LineWidth ("Ring Line Width", Range(0, 0.02)) = 0.004
        _Rings ("Ring Count", Range(2, 10)) = 10
    }

    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader
            #include "UnityCG.cginc"

            uniform fixed4 _ColorGold;
            uniform fixed4 _ColorRed;
            uniform fixed4 _ColorBlue;
            uniform fixed4 _ColorBlack;
            uniform fixed4 _ColorWhite;
            uniform fixed4 _LineColor;
            uniform float _LineWidth;
            uniform float _Rings;

            struct vertexInput
            {
                float4 vertex : POSITION;
            };

            struct vertexOutput
            {
                float4 position : SV_POSITION;
                float2 local : TEXCOORD0;
            };

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.position = UnityObjectToClipPos(i.vertex);
                o.local = i.vertex.xz;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float radius = saturate(length(o.local) * 2.0);
                float zone = radius * 5.0;

                fixed4 col = _ColorWhite;
                if (zone < 1.0) col = _ColorGold;
                else if (zone < 2.0) col = _ColorRed;
                else if (zone < 3.0) col = _ColorBlue;
                else if (zone < 4.0) col = _ColorBlack;

                float edge = frac(radius * _Rings);
                float width = _LineWidth * _Rings;
                float lineMask = saturate(step(edge, width) + step(1.0 - width, edge));

                return lerp(col, _LineColor, lineMask);
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
