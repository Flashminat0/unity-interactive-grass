Shader "Meadow/Ground"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Varyings { float4 clipPos : SV_POSITION; float3 world : TEXCOORD0; };
            Varyings Vert(float3 position : POSITION)
            {
                Varyings o;
                o.world = TransformObjectToWorld(position);
                o.clipPos = TransformWorldToHClip(o.world);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = floor(i.world.xz * 24) / 24;
                float value = sin(p.x * 3 - cos(p.y * 5)) + sin(p.y * 4 + p.x);
                float band = floor(2 * value) / 4;
                float speck = frac(52.982 * frac(dot(p, float2(1.63, 0.14))));
                float3 base = float3(0.093, 0.232, 0.046);
                base *= 1 + 0.085 * band + 0.032 * step(0.73, speck);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                return half4(base * lerp(0.48, 1, sun.shadowAttenuation), 1);
            }
            ENDHLSL
        }
    }
}
