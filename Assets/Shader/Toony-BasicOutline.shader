// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Toon/Basic Outline" {
Properties {
    _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
    _OutlineColor ("Outline Color", Color) = (0,0,0,1)
    _Outline ("Outline width", Range(0.002,0.03)) = 0.005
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
    UsePass "Toon/Basic/BASE"
    Pass {
        Name "OUTLINE"
        Tags { "LightMode"="Always" "RenderType"="Opaque" }
        Cull Front
        ZWrite On
        ColorMask RGB
        Blend SrcAlpha OneMinusSrcAlpha

        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #include "UnityCG.cginc"

        struct appdata_t {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
        };

        struct v2f {
            float4 pos : SV_POSITION;
            fixed4 color : COLOR;
            UNITY_FOG_COORDS(0)
        };

        uniform float _Outline;
        uniform fixed4 _OutlineColor;

        v2f vert(appdata_t v) {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            float3 norm = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal);
            float2 offset = TransformViewToProjection(norm.xy);
            o.pos.xy += offset * o.pos.z * _Outline;
            o.color = _OutlineColor;
            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 col = i.color;
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback "Toon/Basic"
}
