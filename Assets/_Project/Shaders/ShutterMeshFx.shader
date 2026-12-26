// Parçacık, çizgi ve kodla üretilen mesh'ler (görüş konisi, flaş huzmesi) için köşe renkli, ışıksız shader.
Shader "Shutter/Mesh FX"
{
    Properties
    {
        _MainTex ("Doku", 2D) = "white" {}
        _Boost ("Parlaklik (HDR, bloom icin)", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Hedef karisimi", Float) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha [_DstBlend], One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half _Boost;
                half _DstBlend;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS);
                o.uv = TRANSFORM_TEX(input.uv, _MainTex);
                o.color = input.color;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                tex.rgb *= _Boost;
                return tex;
            }
            ENDHLSL
        }
    }
}
