// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Faithful desktop transcription of decoded original GLSL: 4ae2f0b065df68f00d11e251abf82cfc253bdaee19d6f49913abbd58aa8227e8
Shader "DragonLand/Recovered/sCG_staticLM_VC_Scroll2Layers_TRANSPARENT/4f195f5354aa" {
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
#pragma multi_compile __ LIGHTMAP_ON
#define ORIGINAL_HAS_LIGHTMAP_VARIANT 1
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
 light=2*UNITY_SAMPLE_TEX2D(unity_Lightmap,i.lm).rgb;
 #endif
 return fixed4(i.color.rgb*light*_Overbright+detail,max(a.a,b.a)*i.color.a*_Overbright);
}

ENDCG
}
}
Fallback Off
}
