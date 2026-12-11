Shader "StarDrift/GravitySurface"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _BaseMap ("Albedo", 2D) = "white" {}
        _GridScale ("Panel Scale", Range(0.05, 8)) = 1.25
        _GridStrength ("Panel Strength", Range(0, 0.4)) = 0.08
        _NoiseStrength ("Noise", Range(0, 0.2)) = 0.04
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.35
        _FloorGlow ("Floor Glow", Range(0, 2)) = 0.45
        _Smoothness ("Smoothness", Range(0, 1)) = 0.35
        _Hologram ("Hologram", Range(0, 1)) = 0
        _FlashAmount ("Hit Flash", Range(0, 1)) = 0
        _FlashColor ("Flash Color", Color) = (1, 1, 1, 1)
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _EmissionColor ("Emission", Color) = (0, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StarDriftCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float _GridScale;
                float _GridStrength;
                float _NoiseStrength;
                float _RimPower;
                float _RimStrength;
                float _FloorGlow;
                float _Smoothness;
                float _Hologram;
                float _FlashAmount;
                float4 _FlashColor;
                float _Dissolve;
                float4 _EmissionColor;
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
                float fog : TEXCOORD3;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                float3 g = normalize(_GravityDir + 1e-4);

                float3 w = abs(n);
                w = pow(w, 4);
                w /= max(w.x + w.y + w.z, 1e-4);
                float grid = StarDriftGrid(i.positionWS.zy * _GridScale) * w.x
                           + StarDriftGrid(i.positionWS.xz * _GridScale) * w.y
                           + StarDriftGrid(i.positionWS.xy * _GridScale) * w.z;
                float noise = StarDriftNoise(i.positionWS.xz * _GridScale * 3.0);

                float4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                float3 albedoRgb = StarDriftMapOrColor(tex, _BaseColor.rgb);
                albedoRgb *= lerp(1.0 - _GridStrength, 1.0 + _GridStrength, grid);
                albedoRgb *= lerp(1.0 - _NoiseStrength, 1.0 + _NoiseStrength, noise);

                float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                Light light = GetMainLight(shadowCoord);
                float ndotl = saturate(dot(n, light.direction));
                float3 shade = light.color * ndotl * light.shadowAttenuation;
                float3 ambient = SampleSH(n);
                float3 lit = albedoRgb * (shade + ambient);

                float fres = pow(1.0 - saturate(dot(n, v)), _RimPower);
                float floorN = saturate(dot(n, -g));
                float ceilN = saturate(dot(n, g));
                float3 rimCol = lerp(float3(0.55, 0.35, 1.0), float3(0.35, 0.9, 1.0), floorN);
                rimCol = lerp(rimCol, float3(0.95, 0.35, 0.6), ceilN);
                lit += rimCol * fres * _RimStrength;
                lit += rimCol * floorN * _FloorGlow * 0.25;

                float scan = frac(i.positionWS.y * 8.0 + _Time.y * 1.5);
                float holo = smoothstep(0.45, 0.55, scan) * _Hologram;
                lit += float3(0.4, 0.9, 1.0) * holo * 0.8;
                lit = lerp(lit, lit * float3(0.45, 0.85, 1.0) + float3(0.15, 0.55, 0.7), _Hologram * 0.65);

                lit += _EmissionColor.rgb;
                lit = lerp(lit, _FlashColor.rgb, saturate(_FlashAmount));

                float dNoise = StarDriftNoise(i.positionWS.xy * 6.0 + i.positionWS.z);
                clip(dNoise - _Dissolve * 1.05 + 0.02);

                lit = MixFog(lit, i.fog);
                return float4(lit, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowVert(Attributes input)
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                Varyings o;
                o.positionCS = positionCS;
                return o;
            }

            float4 ShadowFrag(Varyings i) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthVert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            float4 DepthFrag(Varyings i) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack Off
}
