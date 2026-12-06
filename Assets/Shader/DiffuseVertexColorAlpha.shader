// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/Diffuse Vertex Color Alpha" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base RGB", 2D) = "white" {}
    _Overbright ("Overbright", Float) = 1.0
}
SubShader {
    Tags { "Queue"="Transparent" "RenderType"="Transparent" }
    LOD 150
    ZWrite Off
    Cull Back
    Blend SrcAlpha OneMinusSrcAlpha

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
            o.color = v.color;
            float3 worldNormal = UnityObjectToWorldNormal(v.normal);
            fixed3 ambient = ShadeSH9(float4(worldNormal, 1.0));
            fixed3 diffuse = _LightColor0.rgb * max(0, dot(worldNormal, _WorldSpaceLightPos0.xyz));
            o.lightColor = ambient + diffuse;
            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 tex = tex2D(_MainTex, i.uv);
            fixed4 c;
            c.rgb = tex.rgb * i.color.rgb * _Color.rgb * i.lightColor * _Overbright;
            c.a = tex.a * i.color.a * _Color.a;
            UNITY_APPLY_FOG(i.fogCoord, c);
            return c;
        }
        ENDCG
    }
}
FallBack "Legacy Shaders/Transparent/Diffuse"
}
