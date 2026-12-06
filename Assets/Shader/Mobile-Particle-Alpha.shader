// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Reconstructed from stock Android + iOS 3.2.4 shader programs (Unity 5.3).
// Saturated vertex color * texture, radial linear fog, straight alpha.
Shader "Mobile/Particles/Alpha Blended"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Pass
        {
            Name "MOBILE_ALPHA"
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile __ FOG_LINEAR
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR0;
                fixed fog : TEXCOORD1;
            };
            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = saturate(v.color);
                o.fog = 1;
                #ifdef FOG_LINEAR
                o.fog = saturate(length(mul(UNITY_MATRIX_MV, v.vertex).xyz) * unity_FogParams.z + unity_FogParams.w);
                #endif
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;
                #ifdef FOG_LINEAR
                col.rgb = lerp(unity_FogColor.rgb, col.rgb, i.fog);
                #endif
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
