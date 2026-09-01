Shader "Curso/AimVignette"
{
    Properties
    {
        _Color ("Overlay Color", Color) = (0, 0, 0, 1)
        _Radius ("Hole Radius", Range(0, 1)) = 0.22
        _Softness ("Edge Softness", Range(0.001, 0.5)) = 0.05
        _Darkness ("Darkness", Range(0, 1)) = 0.8
        _Aspect ("Aspect", Float) = 1.777
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            Lighting Off

            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader
            #include "UnityCG.cginc"

            uniform fixed4 _Color;
            uniform float _Radius;
            uniform float _Softness;
            uniform float _Darkness;
            uniform float _Aspect;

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
                float2 p = o.uv - 0.5;
                p.x *= _Aspect;
                float d = length(p);

                fixed4 col = _Color;
                col.a = smoothstep(_Radius, _Radius + _Softness, d) * _Darkness;
                return col;
            }
            ENDCG
        }
    }

    Fallback "Unlit/Transparent"
}
