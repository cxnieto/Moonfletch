Shader "Moonfletch/Engraving"
{
    Properties
    {
        _Ink ("Ink", Color) = (0.09, 0.094, 0.165, 1)
        _Paper ("Paper", Color) = (0.914, 0.886, 0.8, 1)
        _Exposure ("Exposure", Float) = 10
        _Gamma ("Gamma", Float) = 0.6
        _Spacing ("Line spacing", Float) = 5
        _DepthEdge ("Depth edge", Float) = 0.12
        _NormalEdge ("Normal edge", Float) = 1
        _EdgeFade ("Edge fade distance", Float) = 45
        _Amount ("Amount", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        ZWrite Off ZTest Always Blend Off Cull Off

        Pass
        {
            Name "Engraving"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float4 _Ink, _Paper;
            // The place sets these two. While they are empty the ones of the material count.
            float4 _NightInk, _NightPaper;
            float _Exposure, _Gamma, _Spacing, _DepthEdge, _NormalEdge, _EdgeFade, _Amount;

            float Depth(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }

            bool IsSky(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
            #if UNITY_REVERSED_Z
                return raw < 0.00001;
            #else
                return raw > 0.99999;
            #endif
            }

            float Lines(float2 px, float2 dir, float spacing)
            {
                float s = dot(px, float2(-dir.y, dir.x)) / spacing;
                return abs(frac(s) - 0.5) * 2.0;
            }

            float Edge(float2 uv, float depth, float3 normal)
            {
                float2 t = _ScreenSize.zw;
                float l = Depth(uv - float2(t.x, 0)), r = Depth(uv + float2(t.x, 0));
                float d = Depth(uv - float2(0, t.y)), u = Depth(uv + float2(0, t.y));
                float depthEdge = (abs(l + r - 2.0 * depth) + abs(u + d - 2.0 * depth)) / max(depth, 0.01);
                float3 nr = SampleSceneNormals(uv + float2(t.x, 0)), nu = SampleSceneNormals(uv + float2(0, t.y));
                float normalEdge = (2.0 - dot(normal, nr) - dot(normal, nu)) * saturate(1.0 - depth / _EdgeFade);
                return step(_DepthEdge, depthEdge) + step(_NormalEdge, normalEdge);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float2 px = floor(input.positionCS.xy);
                float3 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, uv).rgb;

                float lum = dot(color, float3(0.2126, 0.7152, 0.0722));
                float light = pow(saturate(lum * _Exposure), _Gamma);

                bool sky = IsSky(uv);
                float3 normal = SampleSceneNormals(uv);
                float2 dir = sky ? float2(1.0, 0.0)
                           : normal.y > 0.6 ? normalize(float2(1.0, 0.18))
                           : normal.x > 0.0 ? normalize(float2(0.55, 1.0)) : normalize(float2(-0.55, 1.0));

                float spacing = sky ? _Spacing * 1.4 : _Spacing;
                float paper = step(Lines(px, dir, spacing), light * 0.85 - 0.04);
                paper = max(paper, step(Lines(px, float2(dir.y, -dir.x), spacing), (light - 0.6) * 1.6));
                paper = max(paper, step(0.92, light));
                if (!sky) paper = max(paper, saturate(Edge(uv, Depth(uv), normal)));

                float ink = 1.0 - paper;
                float3 engraved = lerp(_NightPaper.a > 0.5 ? _NightPaper.rgb : _Paper.rgb, _NightInk.a > 0.5 ? _NightInk.rgb : _Ink.rgb, ink);
                return float4(lerp(color, engraved, _Amount), 1.0);
            }
            ENDHLSL
        }
    }
}
