// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "MatCap/Vertex/Plain" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
 _MatCap ("MatCap (RGB)", 2D) = "white" { }
}
SubShader
{
    Tags { "RenderType"="Opaque" }
    Pass
    {
        Name "ORIGINAL"
        Tags { "LightMode"="Always" }
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        #define DL_MATCAP_PLAIN
        #include "UnityCG.cginc"

        sampler2D _MainTex,_MatCap;
        float4 _MainTex_ST,_Color;
        struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 cap:TEXCOORD1; };
        v2f vert(appdata_base v)
        {
            v2f o; o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);
            float3 normal=UnityObjectToWorldNormal(v.normal);
            o.cap=mul((float3x3)UNITY_MATRIX_V,normal).xy*0.5+0.5;
            return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            fixed4 mc=tex2D(_MatCap,i.cap);
            #ifdef DL_MATCAP_PLAIN
            return _Color*mc*2;
            #elif defined(DL_MATCAP_ADD)
            return tex2D(_MainTex,i.uv)+mc*2-1;
            #else
            return tex2D(_MainTex,i.uv)*mc*2;
            #endif
        }

        ENDCG
    }
}
Fallback Off
}
