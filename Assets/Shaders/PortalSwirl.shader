Shader "StarDrift/PortalSwirl"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.55, 0.15, 1, 0.75)
        _BaseMap ("Texture", 2D) = "white" {}
        _EmissionColor ("Emission", Color) = (0.7, 0.3, 1, 1)
        _SwirlSpeed ("Swirl Speed", Range(-4, 4)) = 1.4
        _SwirlStrength ("Swirl Strength", Range(0, 2)) = 0.65
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.2
        _Pulse ("Pulse", Range(0, 4)) = 1.5
        _DepthFade ("Depth Fade", Range(0, 4)) = 1.2
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Portal"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "StarDriftCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _EmissionColor;
                float _SwirlSpeed;
                float _SwirlStrength;
                float _RimPower;
                float _Pulse;
                float _DepthFade;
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
                float4 screenPos : TEXCOORD3;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.screenPos = ComputeScreenPos(o.positionCS);
                return o;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float2 centered = i.uv - 0.5;
                float radius = length(centered);
                float angle = atan2(centered.y, centered.x);
                float spin = angle + _SwirlStrength * (1.0 - saturate(radius * 1.6)) + _Time.y * _SwirlSpeed;
                float2 suv = float2(cos(spin), sin(spin)) * radius + 0.5;
                float n = StarDriftFbm(suv * 4.0 + _Time.y * 0.15);
                float2 duv = suv + (n - 0.5) * 0.15;

                float4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, duv);
                float3 col = StarDriftMapOrColor(float4(lerp(1.0, tex.rgb, tex.a), tex.a), _BaseColor.rgb);
                float arms = abs(sin(spin * 3.0 + n * 6.0));
                col += _EmissionColor.rgb * (0.35 + arms * 0.65) * (1.0 - radius);
                float pulse = 0.75 + 0.25 * sin(_Time.y * _Pulse);
                col *= pulse;
                col += _EmissionColor.rgb * saturate(_GravityShiftPulse) * 0.5;

                float3 nrm = normalize(i.normalWS);
                float3 view = normalize(GetWorldSpaceViewDir(i.positionWS));
                float rim = pow(1.0 - saturate(abs(dot(nrm, view))), _RimPower);
                col += _EmissionColor.rgb * rim * 1.4;

                float alpha = _BaseColor.a * saturate(1.0 - smoothstep(0.42, 0.52, radius));
                alpha = max(alpha, rim * 0.85);
                alpha *= lerp(0.55, 1.0, n);

                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneZ = LinearEyeDepth(rawDepth, _ZBufferParams);
                float thisZ = LinearEyeDepth(i.positionCS.z / i.positionCS.w, _ZBufferParams);
                float fade = saturate((sceneZ - thisZ) * _DepthFade);
                // Missing depth (or a sky pixel) should not erase the vortex.
                if (rawDepth <= 0.0 || rawDepth >= 1.0)
                    fade = 1.0;
                alpha *= lerp(0.55, 1.0, fade);

                return float4(col, saturate(alpha));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
