// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: fdeadf9a0c832bd55244da7ed9c32574d3e4afc41cde6554f1c7c36c938111da
Shader "DragonLand/Recovered/MADFINGER-Unlit-Scroll2Layers-Sine-AlphaBlend_Fog/0e1ca3cf8f8f" {
Properties {
 _MainTex ("Base layer (RGB)", 2D) = "white" { }
 _DetailTex ("2nd layer (RGB)", 2D) = "white" { }
 _ScrollX ("Base layer Scroll speed X", Float) = 1
 _ScrollY ("Base layer Scroll speed Y", Float) = 0
 _Scroll2X ("2nd layer Scroll speed X", Float) = 1
 _Scroll2Y ("2nd layer Scroll speed Y", Float) = 0
 _SineAmplX ("Base layer sine amplitude X", Float) = 0.5
 _SineAmplY ("Base layer sine amplitude Y", Float) = 0.5
 _SineFreqX ("Base layer sine freq X", Float) = 10
 _SineFreqY ("Base layer sine freq Y", Float) = 10
 _SineAmplX2 ("2nd layer sine amplitude X", Float) = 0.5
 _SineAmplY2 ("2nd layer sine amplitude Y", Float) = 0.5
 _SineFreqX2 ("2nd layer sine freq X", Float) = 10
 _SineFreqY2 ("2nd layer sine freq Y", Float) = 10
 _Color ("Color", Color) = (1,1,1,1)
 _MMultiplier ("Layer Multiplier", Float) = 2
}
SubShader { 
 LOD 300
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
#pragma multi_compile __ LIGHTMAP_ON
#define ORIGINAL_HAS_LIGHTMAP_VARIANT 1
#include "UnityCG.cginc"

sampler2D _MainTex, _DetailTex;
float4 _MainTex_ST, _DetailTex_ST, _Color;
float _ScrollX,_ScrollY,_Scroll2X,_Scroll2Y,_MMultiplier;
float _SineAmplX,_SineAmplY,_SineFreqX,_SineFreqY;
float _SineAmplX2,_SineAmplY2,_SineFreqX2,_SineFreqY2;
struct output { float4 pos:SV_POSITION; float4 uv:TEXCOORD0; fixed4 color:TEXCOORD1; };
output vert(appdata_full v) {
 output o; o.pos=UnityObjectToClipPos(v.vertex);
 o.uv.xy=v.texcoord.xy*_MainTex_ST.xy+_MainTex_ST.zw+frac(float2(_ScrollX,_ScrollY)*_Time.xy);
 o.uv.zw=v.texcoord.xy*_DetailTex_ST.xy+_DetailTex_ST.zw+frac(float2(_Scroll2X,_Scroll2Y)*_Time.xy);
 o.uv+=sin(_Time.x*float4(_SineFreqX,_SineFreqY,_SineFreqX2,_SineFreqY2))*float4(_SineAmplX,_SineAmplY,_SineAmplX2,_SineAmplY2);
 o.color=_MMultiplier*_Color*v.color; return o;
}
fixed4 frag(output i):SV_Target { return tex2D(_MainTex,i.uv.xy)*tex2D(_DetailTex,i.uv.zw)*i.color; }

ENDCG
}
}
Fallback Off
}
