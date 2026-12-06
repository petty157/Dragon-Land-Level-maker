// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/AlphaTest-Cutout" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
    _Cutoff ("Alpha cutoff", Range(0,1)) = 0.3
    _Overbright ("Overbright", Float) = 1.0
}
SubShader {
    Tags { "Queue"="AlphaTest" "IgnoreProjector"="True" "RenderType"="TransparentCutout" }
    LOD 200
    Cull Off
    ZWrite On

    Pass {
        Tags { "LightMode" = "ForwardBase" }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #include "UnityCG.cginc"
        #include "Lighting.cginc"

        sampler2D _MainTex;
        float4 _MainTex_ST;
        fixed4 _Color;
        half _Cutoff;
        half _Overbright;

        struct appdata {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 texcoord : TEXCOORD0;
            fixed4 color : COLOR;
        };

        struct v2f {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            fixed4 color : COLOR;
            fixed3 lightColor : TEXCOORD1;
            UNITY_FOG_COORDS(2)
        };

        v2f vert(appdata v) {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            
            fixed4 vcol = (v.color.r == 0.0 && v.color.g == 0.0 && v.color.b == 0.0 && v.color.a == 0.0) ? fixed4(1,1,1,1) : v.color;
            o.color = vcol * _Color;

            float3 worldNormal = UnityObjectToWorldNormal(v.normal);
            float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
            float nl = max(0.0, dot(worldNormal, lightDir));
            o.lightColor = _LightColor0.rgb * nl + UNITY_LIGHTMODEL_AMBIENT.rgb;

            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 tex = tex2D(_MainTex, i.uv);
            fixed4 col = tex * i.color;
            clip(col.a - _Cutoff);

            half ob = (_Overbright > 0.01) ? _Overbright : 1.0;
            fixed3 light = max(i.lightColor, fixed3(0.7, 0.7, 0.75));
            col.rgb *= light * ob;
            
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback "Diffuse"
}
