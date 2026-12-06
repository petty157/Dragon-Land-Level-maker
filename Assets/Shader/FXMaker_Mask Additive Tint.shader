// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "FXMaker/Mask Additive Tint" {
Properties {
    _TintColor ("Tint Color", Color) = (0.6,0.85,1.0,0.9)
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Particle Texture", 2D) = "white" {}
    _MaskTex ("Mask Texture", 2D) = "white" {}
    _Mask ("Mask Texture Fallback", 2D) = "white" {}
    _DF ("DiffuseMap Fallback", 2D) = "white" {}
    _MK ("MaskMap Fallback", 2D) = "white" {}
    _Overbright ("Overbright", Float) = 1.3
}
SubShader {
    Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
    LOD 100
    Cull Off
    Lighting Off
    ZWrite Off
    Blend SrcAlpha One

    Pass {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        sampler2D _MaskTex;
        sampler2D _Mask;
        sampler2D _DF;
        sampler2D _MK;
        float4 _MainTex_ST;
        float4 _MaskTex_ST;
        float4 _Mask_ST;
        fixed4 _TintColor;
        fixed4 _Color;
        half _Overbright;

        struct appdata_t {
            float4 vertex : POSITION;
            fixed4 color : COLOR;
            float2 texcoord : TEXCOORD0;
        };

        struct v2f {
            float4 vertex : SV_POSITION;
            fixed4 color : COLOR;
            float2 texcoord : TEXCOORD0;
            float2 maskcoord : TEXCOORD1;
            UNITY_FOG_COORDS(2)
        };

        v2f vert (appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            fixed4 vcol = (v.color.r == 0.0 && v.color.g == 0.0 && v.color.b == 0.0 && v.color.a == 0.0) ? fixed4(1,1,1,1) : v.color;
            o.color = vcol * _Color;
            o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.maskcoord = TRANSFORM_TEX(v.texcoord, _MaskTex);
            UNITY_TRANSFER_FOG(o, o.vertex);
            return o;
        }

        fixed4 frag (v2f i) : SV_Target {
            fixed4 tex = tex2D(_MainTex, i.texcoord);
            if (tex.r >= 0.99 && tex.g >= 0.99 && tex.b >= 0.99) {
                fixed4 df = tex2D(_DF, i.texcoord);
                if (df.r < 0.99 || df.g < 0.99 || df.b < 0.99 || df.a < 0.99) tex = df;
            }

            fixed4 mask = tex2D(_MaskTex, i.maskcoord);
            if (mask.r >= 0.99 && mask.g >= 0.99 && mask.b >= 0.99 && mask.a >= 0.99) {
                fixed4 m = tex2D(_Mask, i.maskcoord);
                if (m.r < 0.99 || m.g < 0.99 || m.b < 0.99 || m.a < 0.99) mask = m;
                else {
                    fixed4 mk = tex2D(_MK, i.maskcoord);
                    if (mk.r < 0.99 || mk.g < 0.99 || mk.b < 0.99 || mk.a < 0.99) mask = mk;
                }
            }

            half ob = (_Overbright > 0.01) ? _Overbright : 1.2;
            fixed4 activeTint = (_TintColor.a > 0.01) ? _TintColor : fixed4(0.6, 0.85, 1.0, 0.9);
            
            float maskFactor = mask.a;
            if (maskFactor >= 0.99 && (mask.r < 0.98 || mask.g < 0.98 || mask.b < 0.98)) {
                maskFactor = dot(mask.rgb, float3(0.3, 0.59, 0.11));
            }

            fixed4 col = 2.0f * i.color * activeTint * tex * maskFactor * ob;
            UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,0));
            return col;
        }
        ENDCG
    }
}
Fallback Off
}
