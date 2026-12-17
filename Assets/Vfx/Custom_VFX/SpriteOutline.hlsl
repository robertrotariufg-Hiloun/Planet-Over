void SpriteOutline_float(UnityTexture2D MainTex, UnitySamplerState SS, float2 UV, float4 VertexColor, float4 OutlineColor, float Thickness, float BlinkSpeed, float MinBlink, float Time, float Enabled, out float3 Color, out float Alpha)
{
    float4 tex = MainTex.Sample(SS, UV);
    float4 sprite = tex * VertexColor;
    float2 offset = MainTex.texelSize.xy * Thickness;

    float neighbor = 0.0;
    [unroll]
    for (int i = 0; i < 8; i++)
    {
        float angle = i * 0.785398;
        float2 dir = float2(cos(angle), sin(angle));
        neighbor = max(neighbor, MainTex.Sample(SS, UV + dir * offset).a);
    }

    float outline = saturate(neighbor - tex.a) * Enabled;
    float blink = lerp(MinBlink, 1.0, 0.5 + 0.5 * sin(Time * BlinkSpeed));
    float outlineAlpha = outline * OutlineColor.a * blink * VertexColor.a;

    Alpha = sprite.a + outlineAlpha * (1.0 - sprite.a);
    Color = (sprite.rgb * sprite.a + OutlineColor.rgb * outlineAlpha * (1.0 - sprite.a)) / max(Alpha, 0.0001);
}
