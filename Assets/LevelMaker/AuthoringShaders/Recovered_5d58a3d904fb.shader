// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced '_World2Object' with 'unity_WorldToObject'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: a5f19c38e6de4665e618b6ef928d253c72b5efeec6b8bff01dfda0d935de7c3b
Shader "LevelMaker/Editable/DragonLand/Recovered/MADFINGER-Lightmap-Unlit-Wind_VertexColor/5d58a3d904fb" {
Properties {
 _MainTex ("Base (RGB) Gloss (A)", 2D) = "white" { }
 _Wind ("Wind params", Vector) = (1,1,1,1)
 _WindEdgeFlutter ("Wind edge fultter factor", Float) = 0.5
 _WindEdgeFlutterFreqScale ("Wind edge fultter freq scale", Float) = 0.5
}
SubShader { 
 LOD 100
 Tags { "LIGHTMODE"="ForwardBase" "QUEUE"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "LIGHTMODE"="ForwardBase" "QUEUE"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"

sampler2D _MainTex; float4 _MainTex_ST,_Wind;
float _WindEdgeFlutter,_WindEdgeFlutterFreqScale;
struct output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 lm:TEXCOORD1; };
output vert(appdata_full v) {
 output o; float bending=v.color.r;
 float3 wind=mul((float3x3)unity_WorldToObject,_Wind.xyz); float strength=_Wind.w*bending;
 // GLSL column indexing [0..2].w is the bottom row, not the translation.
 float objectPhase=unity_ObjectToWorld[3][0]+unity_ObjectToWorld[3][1]+unity_ObjectToWorld[3][2];
 float2 phase=float2(dot(v.vertex.xyz,float3(_WindEdgeFlutter+objectPhase,_WindEdgeFlutter+objectPhase,_WindEdgeFlutter+objectPhase)),objectPhase);
 float2 times=_Time.y*float2(_WindEdgeFlutterFreqScale,1);
 float4 wave=abs(frac(frac((times.xx+phase).xxyy*float4(1.975,0.793,0.375,0.193))*2-1+0.5)*2-1);
 wave=wave*wave*(3-2*wave); float2 sums=wave.xz+wave.yw;
 float3 bend; bend.xz=(_WindEdgeFlutter*0.1*v.normal).xz; bend.y=bending*0.3;
 float4 pos=v.vertex; pos.xyz+=(sums.xyx*bend+wind*sums.y*bending)*strength+bending*wind;
 o.pos=UnityObjectToClipPos(pos); o.uv=v.texcoord.xy*_MainTex_ST.xy+_MainTex_ST.zw;
 o.lm=v.texcoord1.xy*unity_LightmapST.xy+unity_LightmapST.zw; return o;
}
fixed4 frag(output i):SV_Target { fixed4 c=tex2D(_MainTex,i.uv); return fixed4(c.rgb*2*half4(0.5, 0.5, 0.5, 1).rgb,c.a); }

ENDCG
}
}
Fallback Off
}
