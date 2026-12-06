// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "SocialPoint/Unlit Texture FX" {
Properties {
 _MainTex ("Diffuse Texture", 2D) = "white" { }
 _FXTex ("FX Texture", 2D) = "white" { }
 _FXUspeed ("FX U speed", Float) = 0
 _FXVspeed ("FX V speed", Float) = 0
}
SubShader
{
    Tags { "Queue"="Geometry" "RenderType"="Opaque" }
    Pass
    {
        Name "ORIGINAL"
        
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        
        #include "UnityCG.cginc"

        sampler2D _MainTex,_FXTex;
        float4 _MainTex_ST,_FXTex_ST;
        float _FXUspeed,_FXVspeed;
        struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 fx:TEXCOORD1; };
        v2f vert(appdata_base v)
        {
            v2f o;o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);
            o.fx=TRANSFORM_TEX(v.texcoord,_FXTex)+float2(_FXUspeed,_FXVspeed)*_Time.x;
            return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            fixed4 diffuse=tex2D(_MainTex,i.uv);
            return fixed4(diffuse.rgb+tex2D(_FXTex,i.fx).rgb*diffuse.a,1);
        }

        ENDCG
    }
}
Fallback Off
}
