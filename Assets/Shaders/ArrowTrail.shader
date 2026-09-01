Shader "Curso/ArrowTrail"
{
    Properties
    {
        _HeadColor ("Head Color", Color) = (1, 0.92, 0.45, 1)
        _TailColor ("Tail Color", Color) = (0.95, 0.25, 0.05, 1)
        _Softness ("Edge Softness", Range(0.01, 1)) = 0.6
        _Fade ("Tail Fade", Range(0.1, 4)) = 1.5
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader
            #include "UnityCG.cginc"

            uniform fixed4 _HeadColor;
            uniform fixed4 _TailColor;
            uniform float _Softness;
            uniform float _Fade;

            struct vertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct vertexOutput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            vertexOutput vertexShader(vertexInput i)
            {
                vertexOutput o;
                o.position = UnityObjectToClipPos(i.vertex);
                o.uv = i.uv;
                return o;
            }

            fixed4 fragmentShader(vertexOutput o) : SV_TARGET
            {
                float along = saturate(o.uv.x);
                float across = abs(o.uv.y * 2.0 - 1.0);

                fixed4 col = lerp(_HeadColor, _TailColor, along);

                float lengthFade = pow(1.0 - along, _Fade);
                float edgeFade = 1.0 - smoothstep(1.0 - _Softness, 1.0, across);

                col.a *= lengthFade * edgeFade;
                return col;
            }
            ENDCG
        }
    }

    Fallback "Unlit/Transparent"
}
