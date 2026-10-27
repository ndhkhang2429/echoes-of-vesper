// Assets/_Project/Art/Shaders/EchoSprite.hlsl
// Custom Function used by sg_EchoGlitch (task 2.4). Node name: EchoSprite, Precision: Single.
// Every effect works on the sprite's own pixel grid, so it stays pixel perfect
// and moves with the echo. Visual only: nothing here can change gameplay.
#ifndef ECHO_SPRITE_INCLUDED
#define ECHO_SPRITE_INCLUDED

static const float ScanlinePeriod = 4.0;      // sprite pixel rows per scanline cycle (2 lit, 2 dim)
static const float GlitchBandHeight = 3.0;    // sprite pixel rows that jump sideways together
static const float GlitchRate = 12.0;         // new glitch pattern per second
static const float DissolveEdgeWidth = 0.12;  // share of pixels glowing at the dissolve front

// Cheap stable random number in [0, 1) for a 2D cell.
float EchoHash(float2 p)
{
    return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
}

void EchoSprite_float(
    UnityTexture2D MainTex, float2 UV, float Time,
    float4 Tint, float4 GlowColor, float BodyAlpha,
    float ScanlineStrength, float ScanlineSpeed, float GlitchChance,
    float Dissolve, float4 DissolveEdgeColor,
    out float3 Color, out float Alpha)
{
    float2 texel = MainTex.texelSize.xy;              // size of one sprite pixel in UV
    float2 pixel = floor(UV * MainTex.texelSize.zw);  // which sprite pixel this fragment is

    // Glitch: now and then a band of rows jumps one pixel left or right.
    float frame = floor(Time * GlitchRate);
    float band = floor(pixel.y / GlitchBandHeight);
    float jump = EchoHash(float2(band, frame)) < GlitchChance ? 1.0 : 0.0;
    float side = EchoHash(float2(frame, band + 31.0)) < 0.5 ? -1.0 : 1.0;
    float2 uv = UV + float2(jump * side * texel.x, 0.0);

    // Outline: a transparent pixel next to an opaque one glows.
    float4 sprite = SAMPLE_TEXTURE2D(MainTex.tex, MainTex.samplerstate, uv);
    float around = max(
        max(SAMPLE_TEXTURE2D(MainTex.tex, MainTex.samplerstate, uv + float2(texel.x, 0.0)).a,
            SAMPLE_TEXTURE2D(MainTex.tex, MainTex.samplerstate, uv - float2(texel.x, 0.0)).a),
        max(SAMPLE_TEXTURE2D(MainTex.tex, MainTex.samplerstate, uv + float2(0.0, texel.y)).a,
            SAMPLE_TEXTURE2D(MainTex.tex, MainTex.samplerstate, uv - float2(0.0, texel.y)).a));
    float outline = saturate(around - sprite.a);

    // Body: cyan tint that keeps the sprite's light and dark shapes, crossed by moving scanlines.
    float luminance = dot(sprite.rgb, float3(0.299, 0.587, 0.114));
    float scanline = frac(pixel.y / ScanlinePeriod - Time * ScanlineSpeed) < 0.5 ? 1.0 - ScanlineStrength : 1.0;
    float3 body = Tint.rgb * (0.5 + luminance) * scanline;

    Color = lerp(body, GlowColor.rgb, outline);
    Alpha = max(sprite.a * BodyAlpha, outline * GlowColor.a);

    // Dissolve: pixels disappear in a random order; the next ones to go glow.
    float noise = EchoHash(pixel + 17.0);
    float edge = (Dissolve > 0.0 && noise < Dissolve + DissolveEdgeWidth) ? 1.0 : 0.0;
    Color = lerp(Color, DissolveEdgeColor.rgb, edge);
    Alpha *= noise < Dissolve ? 0.0 : 1.0;
}

#endif
