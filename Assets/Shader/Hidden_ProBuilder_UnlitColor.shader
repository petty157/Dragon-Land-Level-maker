// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Hidden/ProBuilder/UnlitColor" {
Properties {
    _Color ("Color", Color) = (1,1,1,1)
    _MainTex ("MainTex", 2D) = "white" {}
}
SubShader {
    Tags { "RenderType"="Opaque" "Queue"="Geometry" }
    LOD 100
    Pass {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile_fog
        #include "UnityCG.cginc"

        struct appdata_t {
            float4 vertex : POSITION;
            float2 texcoord : TEXCOORD0;
            fixed4 color : COLOR;
        };

        struct v2f {
            float4 vertex : SV_POSITION;
            float2 uv : TEXCOORD0;
            fixed4 color : COLOR;
            UNITY_FOG_COORDS(1)
        };

        fixed4 _Color;
        sampler2D _MainTex;
        float4 _MainTex_ST;

        v2f vert(appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.color = v.color * _Color;
            UNITY_TRANSFER_FOG(o, o.vertex);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 col = tex2D(_MainTex, i.uv) * i.color;
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback "Unlit/Texture"
}
