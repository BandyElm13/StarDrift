Shader "StarDrift/GravityShiftSkybox"
{
    Properties
    {
        _Tint ("Void Tint", Color) = (0.02, 0.015, 0.05, 1)
        _NebulaViolet ("Nebula Violet", Color) = (0.45, 0.18, 0.85, 1)
        _NebulaMagenta ("Nebula Magenta", Color) = (0.95, 0.25, 0.55, 1)
        _NebulaAqua ("Nebula Aqua", Color) = (0.25, 0.85, 0.95, 1)
        _StarColor ("Star Color", Color) = (0.85, 0.9, 1, 1)
        _StarDensity ("Star Density", Range(10, 80)) = 38
        _Twinkle ("Twinkle", Range(0, 2)) = 1
        _Drift ("Drift Speed", Range(0, 0.2)) = 0.035
        _NebulaScale ("Nebula Scale", Range(0.4, 4)) = 1.35
        _NebulaIntensity ("Nebula Intensity", Range(0, 2)) = 0.85
        _PlanetDir ("Planet Direction", Vector) = (0.35, 0.25, 0.85, 0)
        _PlanetColor ("Planet Color", Color) = (0.55, 0.45, 0.85, 1)
        _PlanetSize ("Planet Size", Range(0.02, 0.25)) = 0.09
        _RibbonStrength ("Gravity Ribbon", Range(0, 1)) = 0.35
        _Exposure ("Exposure", Range(0, 3)) = 1.15
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "StarDriftCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _NebulaViolet;
                float4 _NebulaMagenta;
                float4 _NebulaAqua;
                float4 _StarColor;
                float _StarDensity;
                float _Twinkle;
                float _Drift;
                float _NebulaScale;
                float _NebulaIntensity;
                float4 _PlanetDir;
                float4 _PlanetColor;
                float _PlanetSize;
                float _RibbonStrength;
                float _Exposure;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dir = v.positionOS.xyz;
                return o;
            }

            float StarLayer(float3 dir, float scale, float speed, float twinkle)
            {
                float3 d = normalize(dir);
                float2 uv = float2(atan2(d.z, d.x), asin(clamp(d.y, -1.0, 1.0)));
                uv = uv * scale + _Time.y * speed;
                float2 cell = floor(uv);
                float2 f = frac(uv);
                float n = StarDriftHash(cell);
                float star = step(0.965, n);
                float2 c = float2(0.5, 0.5) + (StarDriftHash(cell + 19.2) - 0.5) * 0.6;
                float r = length(f - c);
                star *= saturate(1.0 - smoothstep(0.0, 0.08, r));
                float tw = 0.65 + 0.35 * sin(_Time.y * (2.0 + n * 6.0) + n * 20.0);
                return star * lerp(1.0, tw, twinkle);
            }

            float4 frag(Varyings i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float ang = _Time.y * _Drift;
                float s = sin(ang);
                float c = cos(ang);
                dir = float3(c * dir.x + s * dir.z, dir.y, -s * dir.x + c * dir.z);

                float3 col = _Tint.rgb;

                float2 nuv = float2(atan2(dir.z, dir.x), dir.y) * _NebulaScale;
                float n1 = StarDriftFbm(nuv + _Time.y * 0.015);
                float n2 = StarDriftFbm(nuv * 1.7 - _Time.y * 0.02 + 4.2);
                float hueShift = saturate(_GravityShiftPulse);
                float3 nebula = _NebulaViolet.rgb * n1 + _NebulaMagenta.rgb * n2 * 0.65;
                nebula += _NebulaAqua.rgb * StarDriftFbm(nuv * 0.6 + 8.0) * 0.45;
                nebula = lerp(nebula, nebula.gbr, hueShift * 0.65);
                col += nebula * _NebulaIntensity * smoothstep(0.35, 0.85, n1);

                float stars = 0.0;
                stars += StarLayer(dir, _StarDensity, 0.02, _Twinkle);
                stars += StarLayer(dir + float3(2.1, 0.4, 1.2), _StarDensity * 1.7, 0.05, _Twinkle) * 0.7;
                stars += StarLayer(dir + float3(0.2, 3.4, 0.7), _StarDensity * 2.6, 0.09, _Twinkle) * 0.45;
                col += _StarColor.rgb * stars * (1.5 + hueShift);

                float3 planetDir = normalize(_PlanetDir.xyz);
                float planet = saturate(dot(dir, planetDir));
                float disk = smoothstep(1.0 - _PlanetSize, 1.0 - _PlanetSize + 0.01, planet);
                float rim = smoothstep(1.0 - _PlanetSize - 0.04, 1.0 - _PlanetSize, planet) - disk;
                col += _PlanetColor.rgb * disk * 0.85;
                col += (_NebulaAqua.rgb * 0.6 + _NebulaViolet.rgb * 0.4) * rim * 1.8;

                float3 g = normalize(_GravityDir + float3(1e-4, 1e-4, 1e-4));
                float ribbon = pow(saturate(1.0 - abs(dot(dir, g))), 8.0);
                ribbon *= 0.5 + 0.5 * sin(dot(dir, float3(1, 0, 0)) * 12.0 + _Time.y * 0.8);
                col += lerp(_NebulaViolet.rgb, _NebulaAqua.rgb, 0.5) * ribbon * _RibbonStrength;

                float axis = saturate(dot(dir, g));
                float shock = abs(axis - (1.0 - _GravityShiftPulse));
                shock = exp(-shock * shock * 40.0) * _GravityShiftPulse;
                col += float3(0.7, 0.85, 1.0) * shock;

                col *= _Exposure;
                return float4(col, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
