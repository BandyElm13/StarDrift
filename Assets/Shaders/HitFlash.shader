Shader "StarDrift/HitFlash"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.8, 0.2, 0.35, 1)
        _BaseMap ("Albedo", 2D) = "white" {}
        _FlashAmount ("Flash Amount", Range(0, 1)) = 0
        _FlashColor ("Flash Color", Color) = (1, 0.95, 0.9, 1)
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _RimColor ("Rim", Color) = (1, 0.3, 0.45, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "HitFlash"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StarDriftCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float _FlashAmount;
                float4 _FlashColor;
                float _Dissolve;
                float4 _RimColor;
                float _RimPower;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes v)
            {
                float shatter = _Dissolve * 0.15;
                float3 pos = v.positionOS.xyz + v.normalOS * shatter;
                Varyings o;
                o.positionWS = TransformObjectToWorld(pos);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                return o;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                float3 view = normalize(GetWorldSpaceViewDir(i.positionWS));
                float3 albedoRgb = StarDriftMapOrColor(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv), _BaseColor.rgb);
                Light light = GetMainLight();
                float ndotl = saturate(dot(n, light.direction));
                float3 col = albedoRgb * (SampleSH(n) + light.color * ndotl);
                float rim = pow(1.0 - saturate(dot(n, view)), _RimPower);
                col += _RimColor.rgb * rim;
                col = lerp(col, _FlashColor.rgb, saturate(_FlashAmount));
                float d = StarDriftNoise(i.positionWS.xz * 5.0 + i.positionWS.y);
                clip(d + 0.02 - _Dissolve * 1.05);
                return float4(col, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
