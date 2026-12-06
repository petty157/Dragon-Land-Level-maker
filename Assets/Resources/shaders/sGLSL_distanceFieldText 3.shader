// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "socialPointGLSL/sGLSL_distanceFieldText 3"
{
	Properties
	{
		_DScale ("DScale", Range(0,2)) = 0.5
		_AlphaMin ("AlphaMin", Range(0,1)) = 0.45
		_AlphaMax ("AlphaMax", Range(0,1)) = 0.55
		_MainTex ("Base", 2D) = "black" {}
		tex0 ("Base", 2D) = "black" {}
	}
	
	SubShader
	{
		LOD 200
		Tags
		{
			"Queue" = "Transparent"
			"IgnoreProjector" = "True"
			"RenderType" = "Transparent"
		}
		
		Cull Off
		Lighting Off
		ZWrite Off
		ZTest Always
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"

			struct appdata_t
			{
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				half2 texcoord : TEXCOORD0;
				fixed4 color : COLOR;
				float4 worldPos : TEXCOORD1;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D tex0;
			float4 tex0_ST;
			float _AlphaMin;
			float _AlphaMax;
			float _DScale;
			float4 _ClipRange0;
			float4 _ClipArgs0;
			float4 _ClipRange1;
			float4 _ClipArgs1;

			float2 Rotate(float2 v, float2 rot)
			{
				float2 ret;
				ret.x = v.x * rot.y - v.y * rot.x;
				ret.y = v.x * rot.x + v.y * rot.y;
				return ret;
			}

			v2f vert (appdata_t v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.texcoord = v.texcoord;
				o.color = v.color;
				o.worldPos.xy = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;
				o.worldPos.zw = Rotate(v.vertex.xy, _ClipArgs1.zw) * _ClipRange1.zw + _ClipRange1.xy;
				return o;
			}

			fixed4 frag (v2f i) : COLOR
			{
				float2 uv = i.texcoord;
				fixed4 t0 = tex2D(tex0, uv);
				fixed4 tMain = tex2D(_MainTex, uv);
				float dist = max(t0.a, tMain.a);

				float aMin = (_AlphaMin > 0.01 && _AlphaMin < 0.99) ? _AlphaMin : 0.46;
				float aMax = (_AlphaMax > 0.01 && _AlphaMax < 0.99) ? _AlphaMax : 0.54;
				if (aMax <= aMin) aMax = aMin + 0.05;

				float alpha = smoothstep(aMin, aMax, dist);
				float2 factor0 = (float2(1.0, 1.0) - abs(i.worldPos.xy)) * _ClipArgs0.xy;
				float f0 = min(factor0.x, factor0.y);
				float2 factor1 = (float2(1.0, 1.0) - abs(i.worldPos.zw)) * _ClipArgs1.xy;
				float f1 = min(factor1.x, factor1.y);
				float clipFactor = clamp(min(f0, f1), 0.0, 1.0);
				alpha *= clipFactor;

				return fixed4(i.color.rgb, i.color.a * alpha);
			}
			ENDCG
		}
	}
	FallBack "Unlit/Transparent Colored"
}
