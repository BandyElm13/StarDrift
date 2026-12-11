Shader "StarDrift/EnergyPickup"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 0.84, 0.25, 1)
        _BaseMap ("Albedo", 2D) = "white" {}
        _EmissionColor ("Emission", Color) = (1, 0.75, 0.2, 1)
        _PulseSpeed ("Pulse Speed", Range(0, 8)) = 2.5
        _PulseAmount ("Pulse Amount", Range(0, 2)) = 0.45
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
        _Wobble ("Wobble", Range(0, 0.2)) = 0.035
        _Bob ("Bob", Range(0, 0.4)) = 0.08
        _FlashAmount ("Flash", Range(0, 1)) = 0
        _Dissolve ("Dissolve", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "Energy"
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
                float4 _EmissionColor;
                float _PulseSpeed;
                float _PulseAmount;
                float _RimPower;
                float _Wobble;
                float _Bob;
                float _FlashAmount;
                float _Dissolve;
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
                float bob = sin(_Time.y * 2.2 + v.positionOS.x * 3.0) * _Bob;
                float wob = sin(_Time.y * 3.4 + v.positionOS.y * 8.0) * _Wobble;
                float3 pos = v.positionOS.xyz + v.normalOS * wob + float3(0, bob, 0);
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
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                float rim = pow(1.0 - saturate(dot(n, view)), _RimPower);
                float3 col = albedoRgb * (0.35 + ndotl * 0.4) + _EmissionColor.rgb * pulse;
                col += _EmissionColor.rgb * rim * 1.3;
                col = lerp(col, float3(1, 1, 1), saturate(_FlashAmount));
                float d = StarDriftNoise(i.uv * 8.0 + _Time.y);
                clip(d + 0.05 - _Dissolve);
                return float4(col, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
