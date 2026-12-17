float SparkleRays(float2 p, float thinness)
{
    float cross = saturate(1.0 - abs(p.x * p.y) * thinness);
    float fade = saturate(1.0 - length(p));
    return cross * fade * fade;
}

void Sparkle_float(float2 UV, float Random, float Time, float RayThinness, float DiagonalRays, float CoreSize, float RotationSpeed, float TwinkleSpeed, float MinBrightness, out float Intensity)
{
    float2 p = UV * 2.0 - 1.0;

    float angle = Time * RotationSpeed + Random * 6.2831;
    float s = sin(angle);
    float c = cos(angle);
    p = float2(c * p.x - s * p.y, s * p.x + c * p.y);

    float r = length(p);
    float core = pow(saturate(1.0 - r / CoreSize), 3.0);
    float glow = saturate(1.0 - r);
    glow = glow * glow * 0.3;

    float rays = SparkleRays(p, RayThinness);
    float2 pd = float2(p.x - p.y, p.x + p.y) * 0.7071;
    rays += SparkleRays(pd * 1.6, RayThinness) * DiagonalRays;

    float twinkle = 0.5 + 0.5 * sin(Time * TwinkleSpeed + Random * 6.2831);
    twinkle = lerp(MinBrightness, 1.0, twinkle * twinkle);

    Intensity = saturate(core + rays + glow) * twinkle;
}
