// 윤곽선용 단색 셰이더. 다른 조각이나 지형에 가려져도 보이도록 두 번 그린다.
//  1) 가려진 부분: 깊이 비교가 Greater일 때만, _OccludedAlpha의 일정한 세기로
//  2) 보이는 부분: 깊이 비교가 LEqual일 때, 원래 색 그대로
Shader "CaveEscape/OverlayOutline"
{
    Properties
    {
        _BaseColor("Color", Color) = (1, 1, 1, 1)
        _OccludedAlpha("Occluded Alpha", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Overlay" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half _OccludedAlpha;
        CBUFFER_END

        struct Attributes { float4 positionOS : POSITION; };
        struct Varyings { float4 positionCS : SV_POSITION; };

        Varyings vert(Attributes input)
        {
            Varyings output;
            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            return output;
        }
        ENDHLSL

        Pass
        {
            Name "Occluded"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZTest Greater
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragOccluded

            half4 fragOccluded(Varyings input) : SV_Target
            {
                return half4(_BaseColor.rgb, _BaseColor.a * _OccludedAlpha);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Visible"
            Tags { "LightMode" = "UniversalForward" }
            ZTest LEqual
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragVisible

            half4 fragVisible(Varyings input) : SV_Target
            {
                return _BaseColor;
            }
            ENDHLSL
        }
    }
}
