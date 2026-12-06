// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Toon/Basic" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base (RGB)", 2D) = "white" {}
    _ToonShade ("ToonShader Cubemap(RGB)", CUBE) = "" {}
    _DF ("DiffuseMap", 2D) = "white" {}
    _MK ("MaskMap", 2D) = "white" {}
    _NDIS ("NdisMap", 2D) = "white" {}
    _Tint ("Tint Color", Color) = (1,1,1,1)
    _TintColor ("Tint Color (Particle)", Color) = (1,1,1,1)
    _TintAmount ("Tint Amount", Range(0,1)) = 0.0
    _Overbright ("Overbright", Float) = 1.0
}
SubShader {
    Tags { "RenderType"="Opaque" }
    LOD 100
    Pass {
        Name "BASE"
        Tags { "LightMode" = "ForwardBase" "RenderType"="Opaque" }
        Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #include "UnityCG.cginc"
        #include "Lighting.cginc"

        sampler2D _MainTex;
        sampler2D _DF;
        samplerCUBE _ToonShade;
        float4 _MainTex_ST;
        float4 _DF_ST;
        fixed4 _Color;
        fixed4 _Tint;
        fixed4 _TintColor;
        half _TintAmount;
        half _Overbright;

        struct appdata_t {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 texcoord : TEXCOORD0;
            fixed4 color : COLOR;
        };

        struct v2f {
            float4 vertex : SV_POSITION;
            half2 uv : TEXCOORD0;
            float3 cubenormal : TEXCOORD1;
            fixed4 color : COLOR;
            fixed3 lightColor : TEXCOORD2;
            UNITY_FOG_COORDS(3)
        };

        v2f vert(appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.cubenormal = mul((float3x3)UNITY_MATRIX_MV, v.normal);
            fixed4 vcol = (v.color.r == 0.0 && v.color.g == 0.0 && v.color.b == 0.0 && v.color.a == 0.0) ? fixed4(1,1,1,1) : v.color;
            o.color = vcol * _Color;
            float3 worldNormal = UnityObjectToWorldNormal(v.normal);
            float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
            float nl = max(0.0, dot(worldNormal, lightDir));
            o.lightColor = _LightColor0.rgb * nl + UNITY_LIGHTMODEL_AMBIENT.rgb;
            UNITY_TRANSFER_FOG(o, o.vertex);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 texMain = tex2D(_MainTex, i.uv);
            fixed4 texDF = tex2D(_DF, i.uv);
            float bMain = dot(texMain.rgb, 1) + texMain.a;
            float bDF = dot(texDF.rgb, 1) + texDF.a;
            fixed4 tex = (bMain > 0.01) ? texMain : ((bDF > 0.01) ? texDF : fixed4(1,1,1,1));
            
            fixed4 col = tex * i.color;
            fixed4 cube = texCUBE(_ToonShade, i.cubenormal);
            if (dot(cube.rgb, 1.0) > 0.01) {
                col.rgb *= 2.0 * cube.rgb;
            } else {
                col.rgb *= max(i.lightColor, fixed3(0.65, 0.65, 0.65));
            }

            fixed4 activeTint = (_TintColor.a > 0.0) ? _TintColor : _Tint;
            if (_TintAmount > 0.0) {
                col.rgb = lerp(col.rgb, col.rgb * activeTint.rgb, _TintAmount);
            }
            half ob = (_Overbright > 0.01) ? _Overbright : 1.0;
            col.rgb *= ob;
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback "VertexLit"
}
