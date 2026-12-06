// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: 4549be9556e6f7e3b1bbc938d120828bbf7d1693d53aa1f47cd7aad10fb56980
Shader "DragonLand/Recovered/Terrain2LayersUnlit/aa88ebf7a933" {
Properties {
 _Texture01 ("Texture01", 2D) = "white" { }
 _Texture02 ("Texture02", 2D) = "white" { }
 _ColorMask ("ColorMask", 2D) = "white" { }
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Name "FORWARDBASE"
  Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" }
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#pragma multi_compile __ LIGHTMAP_ON
#define ORIGINAL_HAS_LIGHTMAP_VARIANT 1
#include "UnityCG.cginc"

sampler2D _Texture01,_Texture02,_ColorMask;
float4 _Texture01_ST,_Texture02_ST,_ColorMask_ST;
struct output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
output vert(appdata_full v) { output o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; return o; }
fixed4 frag(output i):SV_Target {
 half3 a=tex2D(_Texture01,i.uv*_Texture01_ST.xy+_Texture01_ST.zw).rgb;
 half3 b=tex2D(_Texture02,i.uv*_Texture02_ST.xy+_Texture02_ST.zw).rgb;
 half mask=tex2D(_ColorMask,i.uv*_ColorMask_ST.xy+_ColorMask_ST.zw).r;
 return fixed4(lerp(a,b,mask),1);
}

ENDCG
}
}
Fallback Off
}
