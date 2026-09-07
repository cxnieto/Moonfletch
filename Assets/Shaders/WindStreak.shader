Shader "Course/WindStreak"
{
    Properties
    {
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _FadeSharpness ("Fade Sharpness", Range(0.5, 4)) = 1.6
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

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
                fixed4 color : COLOR;
            };

            struct vertexOutput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            uniform float4 _Color;
            uniform float _FadeSharpness;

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
                float head = pow(saturate(o.uv.x), _FadeSharpness);
                float tail = pow(saturate(1.0 - o.uv.x), _FadeSharpness);
                float along = head * tail * 4.0;

                float across = 1.0 - abs(o.uv.y * 2.0 - 1.0);
                across = pow(saturate(across), 2.0);

                fixed4 col = _Color * o.color;
                col.a *= saturate(along) * across;
                return col;
            }
            ENDCG
        }
    }

    Fallback "Mobile/VertexLit"
}
