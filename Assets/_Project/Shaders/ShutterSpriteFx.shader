// SpriteRenderer için ışıktan etkilenmeyen efekt shader'ı.
//   _Solid = 0 : dokunun kendi rengi (alev, parıltı)      _Solid = 1 : düz renk siluet (hasar parlaması)
//   Blend ayarı malzemeden gelir: SrcAlpha/One = toplamalı ışıma, SrcAlpha/OneMinusSrcAlpha = normal saydamlık.
Shader "Shutter/Sprite FX"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Boost ("Parlaklik (HDR, bloom icin)", Float) = 1
        [Toggle] _Solid ("Duz renk siluet", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Hedef karisimi", Float) = 1
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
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
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Boost;
                half _Solid;
                half _DstBlend;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonUnlitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                tex.rgb = lerp(tex.rgb, half3(1, 1, 1), _Solid) * input.color.rgb * _Boost;
                tex.a *= input.color.a;
                return tex;
            }
            ENDHLSL
        }
    }
}
