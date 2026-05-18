Shader "Custom/AnaglyphShader"
{
    Properties
    {
        _LeftTex ("Texture", 2D) = "white" {}
        _RightTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _LeftTex;
            sampler2D _RightTex;

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 colLeft = tex2D(_LeftTex, i.uv);
                fixed4 colRight = tex2D(_RightTex, i.uv);
                fixed4 col = fixed4(colLeft.r, colRight.gba);
                return col;
            }
            ENDCG
        }
    }
}
