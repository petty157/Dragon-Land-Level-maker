// Upgrade NOTE: replaced '_Projector' with 'unity_Projector'
// Upgrade NOTE: replaced '_ProjectorClip' with 'unity_ProjectorClip'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: de1765b21364afb72cea90cc315daf7d3741428a74ae4f0a0677ede0f9d78e49
Shader "DragonLand/Recovered/ProjectorMultiply/8329ee6676c0" {
Properties {
 _ShadowTex ("Cookie", 2D) = "gray" { }
 _FalloffTex ("FallOff", 2D) = "white" { }
}
SubShader { 
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  ZWrite Off
  Blend DstColor Zero
  ColorMask RGB
  Offset -1, -1
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#pragma multi_compile __ FOG_LINEAR
#include "UnityCG.cginc"

sampler2D _ShadowTex,_FalloffTex; float4x4 unity_Projector,unity_ProjectorClip;
struct output { float4 pos:SV_POSITION; float4 shadow:TEXCOORD0; float4 falloff:TEXCOORD1; float fog:TEXCOORD2; };
output vert(appdata_full v) { output o; o.pos=UnityObjectToClipPos(v.vertex); o.shadow=mul(unity_Projector,v.vertex); o.falloff=mul(unity_ProjectorClip,v.vertex); o.fog=o.pos.z*unity_FogParams.z+unity_FogParams.w; return o; }
fixed4 frag(output i):SV_Target {
 fixed4 cookie=tex2Dproj(_ShadowTex,i.shadow); cookie.a=1-cookie.a;
 fixed4 result=lerp(fixed4(1,1,1,0),cookie,tex2Dproj(_FalloffTex,i.falloff).a);
 #ifdef FOG_LINEAR
 result.rgb=lerp(half3(1,1,1),result.rgb,saturate(i.fog));
 #endif
 return result;
}

ENDCG
}
}
Fallback Off
}
