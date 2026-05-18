Shader "Custom/MinimalAnaglyph"
{
    Properties
    {
        _MainTex ("Left Eye Texture", 2D) = "white" {}
        _RightTex ("Right Eye Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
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
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_RightTex);
            SAMPLER(sampler_RightTex);
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }
            half4 frag(Varyings IN) : SV_Target
            {
                half4 leftColor  = SAMPLE_TEXTURE2D(_MainTex,  sampler_MainTex,  IN.uv);
                half4 rightColor = SAMPLE_TEXTURE2D(_RightTex, sampler_RightTex, IN.uv);

                // True-color red-cyan anaglyph:
                // Left eye contributes the red channel, right eye contributes green + blue.
                half3 anaglyph;
                anaglyph.r = leftColor.r;
                anaglyph.g = rightColor.g;
                anaglyph.b = rightColor.b;

                return half4(anaglyph, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "None"
}