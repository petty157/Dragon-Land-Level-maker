// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Desktop transcription of original decoded GLSL. Proof: 30fec0602abd3fdd681be58bab360a6f9aafe51919c989e348c981abc9d17faf
Shader "LevelMaker/Editable/DragonLand/Recovered/sCG_staticLM_VC_Scroll2Layers_TRANSPARENT/b872b2add57a" {
Properties {
 _MainTex ("Base layer (RGB)", 2D) = "white" { }
 _DetailTex ("2nd layer (RGB)", 2D) = "white" { }
 _Overbright ("Overbright", Float) = 1
 _ScrollX ("Base layer Scroll speed X", Float) = 1
 _ScrollY ("Base layer Scroll speed Y", Float) = 0
 _Scroll2X ("2nd layer Scroll speed X", Float) = 1
 _Scroll2Y ("2nd layer Scroll speed Y", Float) = 0
 _Color ("Color", Color) = (1,1,1,1)
 _MMultiplier ("Layer Multiplier", Float) = 2
}
SubShader { 
 LOD 300
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }
 Pass {
  Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"

sampler2D _MainTex,_DetailTex;
float4 _MainTex_ST,_DetailTex_ST; fixed4 _Color;
float _ScrollX,_ScrollY,_Scroll2X,_Scroll2Y,_Overbright,_MMultiplier;
struct output { float4 pos:SV_POSITION; float4 uv:TEXCOORD0; float2 lm:TEXCOORD1; fixed4 color:COLOR0; };
output vert(appdata_full v) {
 output o; o.pos=UnityObjectToClipPos(v.vertex);
 o.uv.xy=v.texcoord.xy*_MainTex_ST.xy+_MainTex_ST.zw+frac(float2(_ScrollX,_ScrollY)*_Time.xy);
 o.uv.zw=v.texcoord.xy*_DetailTex_ST.xy+_DetailTex_ST.zw+frac(float2(_Scroll2X,_Scroll2Y)*_Time.xy);
 o.lm=v.texcoord1.xy*unity_LightmapST.xy+unity_LightmapST.zw; o.color=v.color*_Color; return o;
}
fixed4 frag(output i):SV_Target {
 fixed4 a=tex2D(_MainTex,i.uv.xy), b=tex2D(_DetailTex,i.uv.zw);
 half3 detail=min(half3(1,1,1),a.rgb*b.rgb*_MMultiplier);
 half3 light=half3(2,2,2);
 #if defined(LIGHTMAP_ON) && defined(ORIGINAL_HAS_LIGHTMAP_VARIANT)
 light=2*half4(0.5, 0.5, 0.5, 1).rgb;
 #endif
 return fixed4(i.color.rgb*light*_Overbright+detail,max(a.a,b.a)*i.color.a*_Overbright);
}

ENDCG
}
}
Fallback Off
}
