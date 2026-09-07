Shader "Hidden/AimBlur"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 100
        ZWrite Off
        Cull Off

        Pass
        {
            Name "AimBlurPass"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment frag

            float _AimBlurRadius;
            float _AimBlurSoftness;
            float _AimBlurStrength;
            float _AimBlurSize;
            float _AimBlurAspect;
            float _AimBlurFalloff;
            float4 _AimBlurTint;
            float _AimBlurTintAmount;

            half4 frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half4 sharp = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                float2 p = uv - 0.5;
                p.x *= max(_AimBlurAspect, 0.0001);
                float d = length(p);

                float mask = smoothstep(_AimBlurRadius, _AimBlurRadius + _AimBlurSoftness, d);
                mask *= saturate(_AimBlurStrength);

                if (mask < 0.002) return sharp;

                float ramp = saturate((d - _AimBlurRadius) * _AimBlurFalloff);
                float spreadPx = _AimBlurSize * mask * (0.35 + 0.65 * ramp);
                float2 texel = (1.0 / _ScreenParams.xy) * spreadPx;

                half4 sum = sharp;
                float total = 1.0;

                [unroll]
                for (int k = 0; k < 16; k++)
                {
                    float a = k * 0.3926991;
                    float r = 0.4 + 0.6 * frac(k * 0.618034);
                    float2 offset = float2(cos(a), sin(a)) * r * texel;
                    sum += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + offset);
                    total += 1.0;

                    offset *= 0.5;
                    sum += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - offset);
                    total += 1.0;
                }

                half4 blurred = sum / total;
                blurred.rgb = lerp(blurred.rgb, _AimBlurTint.rgb, _AimBlurTintAmount * mask);

                return lerp(sharp, blurred, mask);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
