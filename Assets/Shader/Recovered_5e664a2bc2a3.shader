// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: 4ac3054c2ca11cec82ab745f2e12665798a76ac6593d867855a8b53da5a15619
Shader "DragonLand/Recovered/sCG_staticVC_tint_ALPHA/5e664a2bc2a3" {
Properties {
 _MainTex ("Diffuse", 2D) = "white" { }
 _TintColor ("Color Tint", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"

sampler2D _MainTex; fixed4 _TintColor;
struct output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR0; };
output vert(appdata_full v) { output o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.color=v.color*_TintColor; return o; }
fixed4 frag(output i):SV_Target { return tex2D(_MainTex,i.uv)*i.color; }

ENDCG
}
}
Fallback Off
}
