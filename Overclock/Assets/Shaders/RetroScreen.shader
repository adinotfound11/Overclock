Shader "Overclock/RetroScreen"
{
    // A full screen effect that runs after the bloom (it is added to Renderer2D as a "Full Screen Pass").
    // It turns the picture into big pixels, splits the colours near the edges,
    // and glitches when the player gets hit. RetroScreen.cs tells it where the player is.
    Properties
    {
        _PixelSize ("Pixel Size (1 = same as the sprites)", Range(1, 4)) = 1
        _ColorSplit ("Colour Split At The Edges", Range(0, 3)) = 1
        _PixelLines ("Dark Lines Between Pixels", Range(0, 1)) = 0.35
        _Noise ("Noise", Range(0, 0.5)) = 0.12
        _RollingBand ("Rolling Band", Range(0, 0.5)) = 0.08
        _Glitch ("Glitch When Hit", Range(0, 3)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "RetroScreen"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _PixelSize;
            float _ColorSplit;
            float _PixelLines;
            float _Noise;
            float _RollingBand;
            float _Glitch;

            // from RetroScreen.cs: x = screen pixels per sprite pixel (0 = effect off),
            // yz = the player's position on screen, w = glitch (1 right after a hit, then fades to 0)
            float4 _RetroGrid;

            float Random(float2 seed)
            {
                return frac(sin(dot(seed, float2(12.9898, 78.233))) * 43758.5453);
            }

            // which big pixel a screen position is in (the grid of big pixels lines up with the player)
            float2 CellOf(float2 pos, float size)
            {
                return floor((pos - _RetroGrid.yz) / size);
            }

            // the colour in the middle of a big pixel
            half3 ReadCell(float2 pos, float size)
            {
                float2 middle = (CellOf(pos, size) + 0.5) * size + _RetroGrid.yz;
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, middle / _ScreenParams.xy, 0).rgb;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // effect is off (edit mode, or the scene view)
                if (_RetroGrid.x <= 0)
                    return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, input.texcoord, 0);

                float size = _RetroGrid.x * floor(_PixelSize);
                float glitch = _RetroGrid.w * _Glitch;
                float frame = fmod(floor(_Time.y * 20), 997);

                float2 uv = input.texcoord;
                float2 fromCenter = uv - 0.5;
                float2 pos = uv * _ScreenParams.xy; // position in screen pixels

                // 1) glitch: strips of the screen jump sideways for a moment
                float strip = floor(pos.y / (size * 3));
                if (Random(float2(strip, frame)) < glitch * 0.35)
                    pos.x += (Random(float2(frame, strip)) - 0.5) * size * 10 * glitch;

                // 2) big pixels, with red and blue taken from a bit further out near the edges
                float2 split = fromCenter * 2 * size * (_ColorSplit + glitch * 2);
                half3 color;
                color.r = ReadCell(pos + split, size).r;
                color.g = ReadCell(pos, size).g;
                color.b = ReadCell(pos - split, size).b;

                // 3) thin dark lines between the big pixels
                float2 inCell = pos - (CellOf(pos, size) * size + _RetroGrid.yz);
                float2 onLine = 1 - saturate(inCell - 0.5);
                color *= 1 - _PixelLines * max(onLine.x, onLine.y);

                // 4) flickering noise, and a soft bright band that slowly rolls up the screen
                color *= 1 + (Random(CellOf(pos, size) + frame * 0.37) - 0.5) * _Noise;
                float band = frac(uv.y - _Time.y * 0.1);
                color *= 1 + _RollingBand * smoothstep(0, 0.05, band) * (1 - smoothstep(0.05, 0.1, band));

                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
