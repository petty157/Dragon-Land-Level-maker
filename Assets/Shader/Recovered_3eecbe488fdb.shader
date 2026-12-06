// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: c7159f573a2da64d00866dd76f21d88134068219b13bfaec2214830ed4cc080f
Shader "DragonLand/Recovered/sGLSL_none_diffuseDetailmap_SOLID/3eecbe488fdb" {
Properties {
 _Overbright ("Overbright", Float) = 1
 _UVMultiplier ("UV multiplier", Float) = 1
 _DF ("Diffuse map", 2D) = "white" { }
 _DM ("Detail map", 2D) = "white" { }
}
SubShader { 
 Tags { "LIGHTMODE"="Always" "QUEUE"="Geometry" }
 Pass {
  Tags { "LIGHTMODE"="Always" "QUEUE"="Geometry" }
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"

sampler2D _DF,_DM; float _UVMultiplier,_Overbright;
struct output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 detail:TEXCOORD1; };
output vert(appdata_full v) { output o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.detail=v.texcoord.xy*_UVMultiplier; return o; }
fixed4 frag(output i):SV_Target { fixed4 c=tex2D(_DF,i.uv)*tex2D(_DM,i.detail)*_Overbright; return fixed4(c.rgb,1); }

ENDCG
}
}
Fallback Off
}
