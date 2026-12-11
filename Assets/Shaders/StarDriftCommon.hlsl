#ifndef STARDDRIFT_COMMON_INCLUDED
#define STARDDRIFT_COMMON_INCLUDED

// Gameplay feeds these every frame from GravityChange / PlayerStats.
float3 _GravityDir;
float _GravityShiftPulse;
float _LowHealth;
float _SpeedStretch;
float _DeathFade;
float _DareDevil;
float _WarpChromatic;

float StarDriftHash(float2 p)
{
    p = frac(p * float2(123.34, 345.45));
    p += dot(p, p + 34.345);
    return frac(p.x * p.y);
}

float StarDriftNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = StarDriftHash(i);
    float b = StarDriftHash(i + float2(1, 0));
    float c = StarDriftHash(i + float2(0, 1));
    float d = StarDriftHash(i + float2(1, 1));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

float StarDriftFbm(float2 p)
{
    float v = 0.0;
    float a = 0.5;
    [unroll]
    for (int i = 0; i < 5; i++)
    {
        v += a * StarDriftNoise(p);
        p = p * 2.03 + 17.13;
        a *= 0.5;
    }
    return v;
}

// An unassigned material texture samples as magenta in the editor. Keep the flat color.
float3 StarDriftMapOrColor(float4 tex, float3 color)
{
    float missing = step(0.85, tex.r) * step(tex.g, 0.15) * step(0.85, tex.b);
    return lerp(color * tex.rgb, color, missing);
}

float StarDriftGrid(float2 uv)
{
    float2 w = fwidth(uv);
    float2 g = abs(frac(uv - 0.5) - 0.5);
    float gridLine = 1.0 - saturate(min(g.x / max(w.x, 1e-4), g.y / max(w.y, 1e-4)));
    return gridLine;
}

#endif
