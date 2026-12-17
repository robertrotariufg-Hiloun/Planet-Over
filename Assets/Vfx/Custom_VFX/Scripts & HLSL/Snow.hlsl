float2 SnowHash(float2 p)
{
    p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
    return frac(sin(p) * 43758.5453);
}

float SnowLayer(float2 p, float scale, float speed, float size, float wind, float time, float density)
{
    p *= scale;
    p.y += time * speed;
    p.x += time * wind;

    float2 cell = floor(p);
    float2 f = frac(p);
    float2 r = SnowHash(cell);
    float spawn = step(1.0 - density, frac(r.x * r.y * 91.37));

    float2 center = 0.2 + 0.6 * r;
    center.x += sin(time * (1.0 + r.y * 2.0) + r.x * 6.2831) * 0.15;

    float s = size * (0.5 + r.y * 0.5);
    float d = length(f - center);
    return spawn * (1.0 - smoothstep(s * 0.4, s, d));
}

void Snow_float(float2 WorldPos, float2 CameraPos, float Time, float Density, float Speed, float Wind, float Scale, out float Alpha)
{
    float a = 0.0;
    a += SnowLayer(WorldPos - CameraPos * 0.7, Scale * 2.0, Speed * 0.4, 0.06, Wind * 0.4, Time, Density) * 0.5;
    a += SnowLayer(WorldPos - CameraPos * 0.4, Scale * 1.3, Speed * 0.7, 0.08, Wind * 0.7, Time + 17.0, Density) * 0.75;
    a += SnowLayer(WorldPos, Scale, Speed, 0.1, Wind, Time + 43.0, Density);
    Alpha = saturate(a);
}