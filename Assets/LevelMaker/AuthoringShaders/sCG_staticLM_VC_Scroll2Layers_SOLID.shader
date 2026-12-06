// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "LevelMaker/Editable/socialPointCG/sCG_staticLM_VC_Scroll2Layers_SOLID" {
Properties {
	_MainTex ("Base layer (RGB)", 2D) = "white" {}
	_DetailTex ("2nd layer (RGB)", 2D) = "white" {}
	_Overbright ("Overbright", Float) = 1.0
	_ScrollX ("Base layer Scroll speed X", Float) = 1.0
	_ScrollY ("Base layer Scroll speed Y", Float) = 0.0
	_Scroll2X ("2nd layer Scroll speed X", Float) = 1.0
	_Scroll2Y ("2nd layer Scroll speed Y", Float) = 0.0
	_Color ("Color", Color) = (1,1,1,1)
	_MMultiplier ("Layer Multiplier", Float) = 2.0
}

SubShader {
	Tags { "Queue"="Geometry" "IgnoreProjector"="true" "RenderType"="Geometry" }
	LOD 300
	ZWrite On
	Cull Back

	Pass {
		Tags { "LightMode" = "ForwardBase" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma target 2.0
		#pragma multi_compile_fwdbase

		#include "UnityCG.cginc"

		sampler2D _MainTex;
		sampler2D _DetailTex;
		float4 _MainTex_ST;
		float4 _DetailTex_ST;
		float _ScrollX, _ScrollY, _Scroll2X, _Scroll2Y;
		fixed4 _Color;
		float _Overbright;
		float _MMultiplier;

		struct appdata_t {
			float4 vertex : POSITION;
			float2 texcoord : TEXCOORD0;
			float2 texcoord1 : TEXCOORD1;
			fixed4 color : COLOR;
		};

		struct v2f {
			float4 vertex : SV_POSITION;
			half4 uv1 : TEXCOORD0;
			#ifndef LIGHTMAP_OFF
			half2 uvLM : TEXCOORD1;
			#endif
			fixed4 color : COLOR;
		};

		v2f vert(appdata_t v) {
			v2f o;
			o.vertex = UnityObjectToClipPos(v.vertex);
			o.uv1.xy = (v.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw) + frac(float2(_ScrollX, _ScrollY) * _Time.xy);
			o.uv1.zw = (v.texcoord.xy * _DetailTex_ST.xy + _DetailTex_ST.zw) + frac(float2(_Scroll2X, _Scroll2Y) * _Time.xy);
			o.color = v.color * _Color;
			#ifndef LIGHTMAP_OFF
			o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
			#endif
			return o;
		}

		fixed4 frag(v2f i) : SV_Target {
			fixed3 col1 = tex2D(_MainTex, i.uv1.xy).rgb;
			fixed3 col2 = tex2D(_DetailTex, i.uv1.zw).rgb;
			fixed3 detail = min(fixed3(1.0, 1.0, 1.0), (col1 * col2) * _MMultiplier);

			#ifndef LIGHTMAP_OFF
			fixed4 lm = half4(0.5, 0.5, 0.5, 1);
			fixed3 lmColor = 2.0 * lm.rgb;
			fixed3 finalColor = (i.color.rgb * lmColor * _Overbright) + detail;
			#else
			fixed3 finalColor = (i.color.rgb * (2.0 * _Overbright)) + detail;
			#endif

			return fixed4(finalColor, 1.0);
		}
		ENDCG
	}
}
Fallback "Mobile/Diffuse"
}
