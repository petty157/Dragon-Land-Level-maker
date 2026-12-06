// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "socialPointGLSL/sGLSL_staticVC_animDF" {
Properties {
	_Overbright ("Overbright", Float) = 2.0
	_DF ("Diffuse map", 2D) = "white" {}
	_UVscale ("Map: Scale(xy) AND Speed (zw)", Vector) = (1,1,0,0)
}
SubShader {
	Tags { "Queue"="Geometry" "RenderType"="Opaque" }
	Pass {
		Tags { "LightMode"="ForwardBase" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma target 2.0
		#include "UnityCG.cginc"

		sampler2D _DF;
		float _Overbright;
		float4 _UVscale;

		struct appdata_t {
			float4 vertex : POSITION;
			float4 texcoord : TEXCOORD0;
			fixed4 color : COLOR;
		};

		struct v2f {
			float4 pos : SV_POSITION;
			float2 uv : TEXCOORD0;
			fixed4 color : COLOR;
		};

		v2f vert(appdata_t v) {
			v2f o;
			o.pos = UnityObjectToClipPos(v.vertex);
			o.uv = (v.texcoord.xy * _UVscale.xy) + ((_Time.y * 0.3) * _UVscale.zw);
			o.color = v.color;
			return o;
		}

		fixed4 frag(v2f i) : SV_Target {
			fixed4 df = tex2D(_DF, i.uv);
			fixed3 rgb = df.rgb * i.color.rgb * _Overbright;
			fixed a = df.a * i.color.a;
			return fixed4(rgb, a);
		}
		ENDCG
	}
}
Fallback "socialPointCG/sCG_staticVC_animDF"
}
