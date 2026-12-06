// PC port of the mobile MADFINGER 3-layer scroll shader, recovered from the
// original compiled GLES program in the level bundle (see
// ConvertedAssets/V2/0c461c35e69afe7421fb/MADFINGER-Unlit-Scroll3Layers-Sine-AlphaBlend.asset).
// Layer 1 = _MainTex, layer 2 = _MainTex2, layer 3 = _DetailTex; all three
// scroll and sine-offset independently, then multiply with the vertex tint.
Shader "MADFINGER/Environment/Scroll 3 Layers Sine AlphaBlended" {
Properties {
	_MainTex ("Base layer (RGB)", 2D) = "white" {}
	_MainTex2 ("Base layer 2 (RGB)", 2D) = "white" {}
	_DetailTex ("2nd layer (RGB)", 2D) = "white" {}
	_ScrollX ("Base layer Scroll speed X", Float) = 1
	_ScrollY ("Base layer Scroll speed Y", Float) = 0
	_Scroll2BX ("Base2 layer Scroll speed X", Float) = 1
	_Scroll2BY ("Base2 layer Scroll speed Y", Float) = 0
	_Scroll2X ("2nd layer Scroll speed X", Float) = 1
	_Scroll2Y ("2nd layer Scroll speed Y", Float) = 0
	_SineAmplX ("Base layer sine amplitude X", Float) = 0.5
	_SineAmplY ("Base layer sine amplitude Y", Float) = 0.5
	_SineFreqX ("Base layer sine freq X", Float) = 10
	_SineFreqY ("Base layer sine freq Y", Float) = 10
	_SineAmpl2BX ("Base layer 2 sine amplitude X", Float) = 0.5
	_SineAmpl2BY ("Base layer 2 sine amplitude Y", Float) = 0.5
	_SineFreq2BX ("Base layer 2 sine freq X", Float) = 10
	_SineFreq2BY ("Base layer 2 sine freq Y", Float) = 10
	_SineAmplX2 ("2nd layer sine amplitude X", Float) = 0.5
	_SineAmplY2 ("2nd layer sine amplitude Y", Float) = 0.5
	_SineFreqX2 ("2nd layer sine freq X", Float) = 10
	_SineFreqY2 ("2nd layer sine freq Y", Float) = 10
	_Color ("Color", Color) = (1,1,1,1)
	_MMultiplier ("Layer Multiplier", Float) = 2
}
SubShader {
	Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
	Pass {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		ZWrite Off
		Cull Off
		Blend SrcAlpha OneMinusSrcAlpha

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma target 2.0
		#include "UnityCG.cginc"

		sampler2D _MainTex;
		sampler2D _MainTex2;
		sampler2D _DetailTex;
		float4 _MainTex_ST;
		float4 _MainTex2_ST;
		float4 _DetailTex_ST;
		float _ScrollX, _ScrollY, _Scroll2BX, _Scroll2BY, _Scroll2X, _Scroll2Y;
		float _SineAmplX, _SineAmplY, _SineFreqX, _SineFreqY;
		float _SineAmpl2BX, _SineAmpl2BY, _SineFreq2BX, _SineFreq2BY;
		float _SineAmplX2, _SineAmplY2, _SineFreqX2, _SineFreqY2;
		fixed4 _Color;
		float _MMultiplier;

		struct appdata {
			float4 vertex : POSITION;
			float2 uv : TEXCOORD0;
			fixed4 color : COLOR;
		};

		struct v2f {
			float4 pos : SV_POSITION;
			float4 uv : TEXCOORD0;
			float2 uv2 : TEXCOORD1;
			fixed4 color : TEXCOORD2;
		};

		v2f vert(appdata v) {
			v2f o;
			o.pos = UnityObjectToClipPos(v.vertex);
			float2 scroll1 = float2(_ScrollX, _ScrollY);
			float2 scroll2 = float2(_Scroll2BX, _Scroll2BY);
			float2 scroll3 = float2(_Scroll2X, _Scroll2Y);
			float4 uv;
			uv.xy = TRANSFORM_TEX(v.uv, _MainTex) + frac(scroll1 * _Time.xy);
			uv.zw = TRANSFORM_TEX(v.uv, _DetailTex) + frac(scroll3 * _Time.xy);
			o.uv2 = TRANSFORM_TEX(v.uv, _MainTex2) + frac(scroll2 * _Time.xy);
			uv.x += sin(_Time.x * _SineFreqX) * _SineAmplX;
			uv.y += sin(_Time.x * _SineFreqY) * _SineAmplY;
			o.uv2.x += sin(_Time.x * _SineFreq2BX) * _SineAmpl2BX;
			o.uv2.y += sin(_Time.x * _SineFreq2BY) * _SineAmpl2BY;
			uv.z += sin(_Time.x * _SineFreqX2) * _SineAmplX2;
			uv.w += sin(_Time.x * _SineFreqY2) * _SineAmplY2;
			o.uv = uv;
			o.color = (_MMultiplier * _Color) * v.color;
			return o;
		}

		fixed4 frag(v2f i) : SV_Target {
			fixed4 t1 = tex2D(_MainTex, i.uv.xy);
			fixed4 t2 = tex2D(_MainTex2, i.uv2);
			fixed4 t3 = tex2D(_DetailTex, i.uv.zw);
			fixed4 col = (t1 * t2) * (t3 * i.color);
			return col;
		}
		ENDCG
	}
}
Fallback "Mobile/Particles/Additive"
}
