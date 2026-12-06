// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "LevelMaker/Editable/socialPointCG/sCG_staticLM_VC_Scroll2Layers_TRANSPARENT" {
Properties {
	_MainTex ("Base layer (RGB)", 2D) = "white" {}
	_DetailTex ("2nd layer (RGB)", 2D) = "white" {}
	_ScrollX ("Base layer Scroll speed X", Float) = 1.0
	_ScrollY ("Base layer Scroll speed Y", Float) = 0.0
	_Scroll2X ("2nd layer Scroll speed X", Float) = 1.0
	_Scroll2Y ("2nd layer Scroll speed Y", Float) = 0.0
	_Color ("Main Color", Color) = (1,1,1,1)
	_Overbright ("Overbright", Float) = 1.0
}

SubShader {
	Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
	LOD 150
	ZWrite Off
	Blend SrcAlpha OneMinusSrcAlpha
	Cull Off

	Pass {
		Tags { "LightMode" = "ForwardBase" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma target 2.0
		#pragma multi_compile_fwdbase
		#pragma multi_compile_fog

		#include "UnityCG.cginc"

		sampler2D _MainTex;
		sampler2D _DetailTex;
		float4 _MainTex_ST;
		float4 _DetailTex_ST;
		float _ScrollX, _ScrollY, _Scroll2X, _Scroll2Y;
		fixed4 _Color;
		float _Overbright;

		struct appdata_t {
			float4 vertex : POSITION;
			float2 texcoord : TEXCOORD0;
			float2 texcoord1 : TEXCOORD1;
			fixed4 color : COLOR;
		};

		struct v2f {
			float4 vertex : SV_POSITION;
			half2 uv1 : TEXCOORD0;
			half2 uv2 : TEXCOORD1;
			fixed4 color : COLOR;
			#ifndef LIGHTMAP_OFF
			half2 uvLM : TEXCOORD2;
			#endif
			UNITY_FOG_COORDS(3)
		};

		v2f vert(appdata_t v) {
			v2f o;
			o.vertex = UnityObjectToClipPos(v.vertex);
			float t = _Time.y;
			o.uv1 = TRANSFORM_TEX(v.texcoord, _MainTex) + float2(_ScrollX, _ScrollY) * t;
			o.uv2 = TRANSFORM_TEX(v.texcoord, _DetailTex) + float2(_Scroll2X, _Scroll2Y) * t;
			o.color = v.color * _Color;
			#ifndef LIGHTMAP_OFF
			o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
			#endif
			UNITY_TRANSFER_FOG(o, o.vertex);
			return o;
		}

		fixed4 frag(v2f i) : SV_Target {
			fixed4 col1 = tex2D(_MainTex, i.uv1);
			fixed4 col2 = tex2D(_DetailTex, i.uv2);
			fixed4 finalColor = col1 * col2 * i.color * 2.0;

			#ifndef LIGHTMAP_OFF
			fixed4 lm = half4(0.5, 0.5, 0.5, 1);
			fixed3 decodedLM = DecodeLightmap(lm);
			if (dot(decodedLM, fixed3(1,1,1)) > 0.05) {
				finalColor.rgb *= decodedLM;
			}
			#endif

			finalColor.rgb *= (_Overbright > 0.01 ? _Overbright : 1.0);
			UNITY_APPLY_FOG(i.fogCoord, finalColor);
			return finalColor;
		}
		ENDCG
	}
}
Fallback "Mobile/Particles/Alpha Blended"
}
