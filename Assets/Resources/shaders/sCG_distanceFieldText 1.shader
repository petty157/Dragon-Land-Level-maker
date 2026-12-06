// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "socialPointCG/sCG_distanceFieldText 1"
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
				float2 worldPos : TEXCOORD1;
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

			v2f vert (appdata_t v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.texcoord = v.texcoord;
				o.color = v.color;
				o.worldPos = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;
				return o;
			}

			fixed4 frag (v2f i) : COLOR
			{
				float2 uv = i.texcoord;
				fixed4 t0 = tex2D(tex0, uv);
				fixed4 tMain = tex2D(_MainTex, uv);
				float dist = max(t0.a, tMain.a);

				float2 ddist = float2(ddx(dist), ddy(dist));
				float w = 0.7 * length(ddist);
				float alpha;
				if (w > 0.001)
				{
					float2 dUV = _DScale * (ddx(uv) + ddy(uv));
					float a0 = clamp((dist - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					float d1 = max(tex2D(tex0, uv - dUV).a, tex2D(_MainTex, uv - dUV).a);
					float d2 = max(tex2D(tex0, uv + dUV).a, tex2D(_MainTex, uv + dUV).a);
					float d3 = max(tex2D(tex0, uv + float2(-dUV.x, dUV.y)).a, tex2D(_MainTex, uv + float2(-dUV.x, dUV.y)).a);
					float d4 = max(tex2D(tex0, uv + float2(dUV.x, -dUV.y)).a, tex2D(_MainTex, uv + float2(dUV.x, -dUV.y)).a);
					float a1 = clamp((d1 - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					float a2 = clamp((d2 - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					float a3 = clamp((d3 - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					float a4 = clamp((d4 - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					alpha = (a0 + a1 + a2 + a3 + a4) * 0.2;
				}
				else
				{
					float aMin = (_AlphaMin > 0.01 && _AlphaMin < 0.99) ? _AlphaMin : 0.46;
					float aMax = (_AlphaMax > 0.01 && _AlphaMax < 0.99) ? _AlphaMax : 0.54;
					if (aMax <= aMin) aMax = aMin + 0.05;
					alpha = smoothstep(aMin, aMax, dist);
				}
				float2 factor = (float2(1.0, 1.0) - abs(i.worldPos)) * _ClipArgs0.xy;
				float clipFactor = clamp(min(factor.x, factor.y), 0.0, 1.0);
				alpha *= clipFactor;

				return fixed4(i.color.rgb, i.color.a * alpha);
			}
			ENDCG
		}
	}
	FallBack "Unlit/Transparent Colored"
}
