// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "socialPointCG/sCG_distanceFieldText"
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
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D tex0;
			float4 tex0_ST;
			float _AlphaMin;
			float _AlphaMax;
			float _DScale;

			v2f vert (appdata_t v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.texcoord = v.texcoord;
				o.color = v.color;
				return o;
			}

			fixed4 frag (v2f i) : COLOR
			{
				float2 uv = i.texcoord;
				fixed4 t0 = tex2D(tex0, uv);
				fixed4 tMain = tex2D(_MainTex, uv);
				float dist = t0.a; // Original font materials bind their distance atlas to tex0.

				float2 ddist = float2(ddx(dist), ddy(dist));
				float w = 0.7 * length(ddist);
				float alpha;
				if (w > 0.001)
				{
					float2 dUV = _DScale * (ddx(uv) + ddy(uv));
					float a0 = clamp((dist - (0.5 - w)) / (2.0 * w), 0.0, 1.0);
					float d1 = tex2D(tex0, uv - dUV).a;
					float d2 = tex2D(tex0, uv + dUV).a;
					float d3 = tex2D(tex0, uv + float2(-dUV.x, dUV.y)).a;
					float d4 = tex2D(tex0, uv + float2(dUV.x, -dUV.y)).a;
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

				return fixed4(i.color.rgb, i.color.a * alpha);
			}
			ENDCG
		}
	}
	FallBack "Unlit/Transparent Colored"
}
