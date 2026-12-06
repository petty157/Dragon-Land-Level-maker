// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "SocialPoint/Particles Additive First Top" {
Properties {
 _Color ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
 _MainTex ("Diffuse Texture", 2D) = "white" { }
}
SubShader
{
    Tags { "Queue"="Transparent+50" }
    Pass
    {
        Name "ORIGINAL"
        ZWrite Off
        Blend SrcAlpha One
        Offset -1, -1000000
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        #define DL_TOP_ADDITIVE
        #include "UnityCG.cginc"

        sampler2D _MainTex;float4 _MainTex_ST;
        struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR0; };
        v2f vert(appdata_full v)
        {
            v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.color=v.color;return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            fixed4 col=tex2D(_MainTex,i.uv*_MainTex_ST.xy+_MainTex_ST.zw);
            #ifdef DL_TOP_ADDITIVE
            col.a=dot(col.rgb,float3(1.0/3,1.0/3,1.0/3));
            #endif
            return col*i.color;
        }

        ENDCG
    }
}
Fallback Off
}
