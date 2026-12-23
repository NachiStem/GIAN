// I called it GPUHungry but it's the simplest and least GPUHungry shader ever
Shader "Custom/GPUHungryDisks"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _DiskTex("Disk Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        LOD 100
        AlphaToMask On

        Pass
        {
            HLSLPROGRAM
            
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            TEXTURE2D(_DiskTex);
            SAMPLER(sampler_BaseMap);
            SAMPLER(sampler_DiskTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                if(color[0] == 1 && color[1] == 1 && color[2] == 1 && color[3] != 1) // Don't ask, to me it looks like it does nothing, but apparently it does something, from my testing. Idk.
                    color = (1, 1, 1, color[3]);
                if(color[0] == 0 && color[1] == 0 && color[2] == 0 && color[3] == 1)
                {
                    color = SAMPLE_TEXTURE2D(_DiskTex, sampler_DiskTex, IN.uv);
                    color[3] = 1;
                }
                return color * _BaseColor;
            }
            ENDHLSL
        }
    }
}
