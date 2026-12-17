#ifndef MINERAL_SPARKLE_INCLUDED
#define MINERAL_SPARKLE_INCLUDED

// Numero pseudoaleatorio estable por celda
float2 MineralHash22(float2 p)
{
    p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
    return frac(sin(p) * 43758.5453);
}

// Destellos en forma de estrella de 4 puntas que parpadean y se esparcen hacia fuera.
// UV: 0..1 del quad | Progress: 0..1 (lo anima MineralBreakFX)
// Density: celdas por eje | Speed: velocidad del parpadeo | Time: segundos
void MineralSparkle_float(float2 UV, float Progress, float Density, float Speed, float Time, out float Out)
{
    float2 grid = UV * Density;
    float2 id = floor(grid);
    float2 cellUV = frac(grid);

    // Aleatorios de esta celda
    float2 r = MineralHash22(id);
    float r3 = MineralHash22(id + 13.7).x;

    // Estrella: |x|^0.5 + |y|^0.5 < tamano (astroide), centro con algo de desplazamiento
    float2 p = cellUV - (0.5 + (r - 0.5) * 0.4);
    float size = lerp(0.35, 0.65, r3);
    float2 a = sqrt(abs(p));
    float star = saturate(1.0 - (a.x + a.y) / size);
    star *= star;

    // Parpadeo y celdas que no tienen destello
    float twinkle = sin(Time * Speed + r.x * 6.2831) * 0.5 + 0.5;
    float presence = step(0.4, r.y);

    // Zona que crece desde el centro (los destellos se esparcen)
    float radius = lerp(0.1, 0.5, Progress);
    float mask = 1.0 - smoothstep(radius - 0.1, radius, distance(UV, float2(0.5, 0.5)));

    // Se apaga al final
    float fade = pow(1.0 - Progress, 2.0);

    Out = saturate(star * twinkle * presence * mask * fade);
}

// Variante para grafos con precision Half
void MineralSparkle_half(half2 UV, half Progress, half Density, half Speed, half Time, out half Out)
{
    float o;
    MineralSparkle_float(UV, Progress, Density, Speed, Time, o);
    Out = o;
}

#endif
