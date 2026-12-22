Shader "Overclock/RetroScreen"
{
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

            float4 _RetroGrid;

            float Random(float2 seed)
            {
                return frac(sin(dot(seed, float2(12.9898, 78.233))) * 43758.5453);
            }

            float2 CellOf(float2 pos, float size)
            {
                return floor((pos - _RetroGrid.yz) / size);
            }

            half3 ReadCell(float2 pos, float size)
            {
                float2 middle = (CellOf(pos, size) + 0.5) * size + _RetroGrid.yz;
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, middle / _ScreenParams.xy, 0).rgb;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                if (_RetroGrid.x <= 0)
                    return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, input.texcoord, 0);

                float size = _RetroGrid.x * floor(_PixelSize);
                float glitch = _RetroGrid.w * _Glitch;
                float frame = fmod(floor(_Time.y * 20), 997);

                float2 uv = input.texcoord;
                float2 fromCenter = uv - 0.5;
                float2 pos = uv * _ScreenParams.xy;

                float strip = floor(pos.y / (size * 3));
                if (Random(float2(strip, frame)) < glitch * 0.35)
                    pos.x += (Random(float2(frame, strip)) - 0.5) * size * 10 * glitch;

                float2 split = fromCenter * 2 * size * (_ColorSplit + glitch * 2);
                half3 color;
                color.r = ReadCell(pos + split, size).r;
                color.g = ReadCell(pos, size).g;
                color.b = ReadCell(pos - split, size).b;

                float2 inCell = pos - (CellOf(pos, size) * size + _RetroGrid.yz);
                float2 onLine = 1 - saturate(inCell - 0.5);
                color *= 1 - _PixelLines * max(onLine.x, onLine.y);

                color *= 1 + (Random(CellOf(pos, size) + frame * 0.37) - 0.5) * _Noise;
                float band = frac(uv.y - _Time.y * 0.1);
                color *= 1 + _RollingBand * smoothstep(0, 0.05, band) * (1 - smoothstep(0.05, 0.1, band));

                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
