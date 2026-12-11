Shader "StarDrift/GravityWarp"
{
    Properties
    {
        _WarpStrength ("Warp", Range(0, 0.2)) = 0.08
        _Vignette ("Vignette", Range(0, 1)) = 0.28
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "GravityWarp"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "StarDriftCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _WarpStrength;
                float _Vignette;
            CBUFFER_END

            float4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 center = uv - 0.5;
                float dist = length(center);
                float2 dir = dist > 1e-4 ? center / dist : float2(0, 0);

                float warp = _GravityShiftPulse * _WarpStrength * dist;
                float stretch = _SpeedStretch * 0.07;
                float2 suv = center * (1.0 + warp + stretch * abs(center.y) * 2.0) + 0.5;

                float chroma = (_GravityShiftPulse * 0.02 + _WarpChromatic * 0.006) * dist;
                float r = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, suv + dir * chroma).r;
                float g = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, suv).g;
                float b = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, suv - dir * chroma).b;
                float3 col = float3(r, g, b);

                float vig = smoothstep(0.28, 0.95, dist * (1.15 + _Vignette));
                col *= 1.0 - vig * _Vignette;
                float health = saturate(_LowHealth);
                col = lerp(col, col * float3(1.05, 0.18, 0.22), vig * health * 0.9);
                col += float3(0.35, 0.0, 0.05) * health * (0.5 + 0.5 * sin(_Time.y * 6.0)) * vig;

                col = lerp(col, col * float3(1.2, 0.72, 0.72), saturate(_DareDevil) * 0.45);

                float gray = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(col, gray.xxx * 0.2, saturate(_DeathFade));
                return float4(col, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
