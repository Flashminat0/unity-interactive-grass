Shader "Meadow/Grass"
{
    Properties
    {
        _Mask ("Mask", 2D) = "white" {}
        _Direction ("Wind direction XZ", Vector) = (1,0,0,0)
        _Strength ("Wind strength", Range(0,1)) = 0.55
        _Spacing ("Gust spacing", Range(0.5,10)) = 3.5
        _Speed ("Speed", Range(0,5)) = 2
        _Sway ("Sway", Range(0,0.5)) = 0.06
        _Phase ("Phase variation", Range(0,1)) = 1
        _Curve ("Curve", Range(0,1)) = 0
        _Radius ("Push radius", Range(0.1,3)) = 1.1
        [HideInInspector] _Feet ("Feet", Vector) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Pass
        {
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Grass.hlsl"
            ENDHLSL
        }
    }
}
