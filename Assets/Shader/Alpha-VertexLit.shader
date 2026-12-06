// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Legacy Shaders/Transparent/VertexLit" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _Tint ("Tint Color", Color) = (1,1,1,1)
    _TintColor ("Tint Color (Particle)", Color) = (1,1,1,1)
    _TintAmount ("Tint Amount", Range(0,1)) = 0.0
    _DF ("DiffuseMap", 2D) = "white" {}
    _MainTex ("Base (RGB)", 2D) = "white" {}
    _MK ("MaskMap", 2D) = "white" {}
    _NDIS ("NdisMap", 2D) = "white" {}
    _Overbright ("Overbright", Float) = 1.0
    
}
SubShader {
    Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
    LOD 100
    ZWrite Off
    Blend SrcAlpha OneMinusSrcAlpha
    Cull Off

    Pass {
        Tags { "LightMode" = "ForwardBase" }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #include "UnityCG.cginc"
        #include "Lighting.cginc"

        sampler2D _DF;
        sampler2D _MainTex;
        sampler2D _MK;
        sampler2D _NDIS;
        float4 _DF_ST;
        float4 _MainTex_ST;
        fixed4 _Color;
        fixed4 _Tint;
        fixed4 _TintColor;
        half _TintAmount;
        half _Overbright;
        half _Cutoff;

        struct appdata_t {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 texcoord : TEXCOORD0;
            fixed4 color : COLOR;
        };

        struct v2f {
            float4 vertex : SV_POSITION;
            half2 uv : TEXCOORD0;
            fixed4 color : COLOR;
            fixed3 lightColor : TEXCOORD1;
            UNITY_FOG_COORDS(2)
        };

        v2f vert(appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            fixed4 vcol = (v.color.r == 0.0 && v.color.g == 0.0 && v.color.b == 0.0 && v.color.a == 0.0) ? fixed4(1,1,1,1) : v.color;
            o.color = vcol * _Color;
            float3 worldNormal = UnityObjectToWorldNormal(v.normal);
            float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
            float nl = max(0.0, dot(worldNormal, lightDir));
            o.lightColor = _LightColor0.rgb * nl + UNITY_LIGHTMODEL_AMBIENT.rgb;
            UNITY_TRANSFER_FOG(o, o.vertex);
            return o;
        }

        fixed4 frag(v2f i) : COLOR {
            fixed4 texDF = tex2D(_DF, i.uv);
            fixed4 texMain = tex2D(_MainTex, i.uv);
            fixed4 tex = texDF * texMain;
            
            fixed4 col = tex * i.color;
            fixed4 activeTint = (_TintColor.a > 0.0) ? _TintColor : _Tint;
            if (_TintAmount > 0.0) {
                col.rgb = lerp(col.rgb, col.rgb * activeTint.rgb, _TintAmount);
            }
            
            half ob = (_Overbright > 0.01) ? _Overbright : 1.0;
            col.rgb *= ob;
            col.rgb *= max(i.lightColor, fixed3(0.65, 0.65, 0.65));
            
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback Off
}
