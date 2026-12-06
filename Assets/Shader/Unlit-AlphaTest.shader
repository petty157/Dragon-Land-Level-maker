// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "Unlit/Transparent Cutout" {
Properties {
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" { }
 _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
}
SubShader
{
    Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
    Pass
    {
        Name "ORIGINAL"
        
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile __ FOG_LINEAR
#define DL_CUTOUT

        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_ST;
        float _Cutoff;
        struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float fog:TEXCOORD1; };
        v2f vert(appdata_base v)
        {
            v2f o; o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=TRANSFORM_TEX(v.texcoord,_MainTex); o.fog=1;
            #ifdef FOG_LINEAR
            o.fog=o.pos.z*unity_FogParams.z+unity_FogParams.w;
            #endif
            return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            fixed4 col=tex2D(_MainTex,i.uv);
            #ifdef DL_CUTOUT
            clip(col.a-_Cutoff);
            #endif
            #ifdef DL_FORCE_ALPHA
            col.a=1;
            #endif
            #ifdef FOG_LINEAR
            col.rgb=lerp(unity_FogColor.rgb,col.rgb,saturate(i.fog));
            #endif
            return col;
        }

        ENDCG
    }
}
Fallback Off
}
