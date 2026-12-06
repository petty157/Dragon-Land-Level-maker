// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Stock APK DiffuseVertexColor / Custom/Diffuse Vertex Color (compiled GLES).
// Equation: albedo = tex * vertexColor.
// LIGHTMAP_ON:  * (2.0 * lightmap.rgb)  // Unity 5 dLDR
// LIGHTMAP_OFF: * (N·L * _LightColor0 + UNITY_LIGHTMODEL_AMBIENT)
// Material _Color / _Overbright are serialized for compatibility but unused (absent from stock uniforms).
Shader "Custom/Diffuse Vertex Color" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base RGB", 2D) = "white" {}
    _Overbright ("Overbright", Float) = 1.0
}
SubShader {
    Tags { "Queue"="Geometry" "RenderType"="Opaque" }
    LOD 150
    ZWrite On
    Cull Back

    Pass {
        Name "FORWARD"
        Tags { "LightMode" = "ForwardBase" }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 2.0
        #pragma multi_compile_fog
        #pragma multi_compile LIGHTMAP_OFF LIGHTMAP_ON
        #include "UnityCG.cginc"
        #include "Lighting.cginc"

        sampler2D _MainTex;
        float4 _MainTex_ST;

        struct appdata {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 texcoord : TEXCOORD0;
            float2 texcoord1 : TEXCOORD1;
            fixed4 color : COLOR;
        };

        struct v2f {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            fixed4 color : COLOR;
            #ifdef LIGHTMAP_ON
            float2 uvLM : TEXCOORD1;
            #else
            fixed3 lightColor : TEXCOORD1;
            #endif
            UNITY_FOG_COORDS(2)
        };

        v2f vert(appdata v) {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);

            // Missing/zero COLOR → white (mesh without vertex colors). No material tint.
            fixed4 vcol = (v.color.r == 0.0 && v.color.g == 0.0 && v.color.b == 0.0 && v.color.a == 0.0) ? fixed4(1,1,1,1) : v.color;
            o.color = vcol;

            #ifdef LIGHTMAP_ON
            o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
            #else
            float3 worldNormal = UnityObjectToWorldNormal(v.normal);
            float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
            float nl = max(0.0, dot(worldNormal, lightDir));
            o.lightColor = _LightColor0.rgb * nl + UNITY_LIGHTMODEL_AMBIENT.rgb;
            #endif

            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }

        fixed4 frag(v2f i) : SV_Target {
            fixed4 tex = tex2D(_MainTex, i.uv);
            fixed4 col;
            col.a = tex.a * i.color.a;
            #ifdef LIGHTMAP_ON
            // Stock APK compiled fragment: 2.0 * unity_Lightmap.xyz (dLDR)
            col.rgb = tex.rgb * i.color.rgb * (2.0 * UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvLM).rgb);
            #else
            col.rgb = tex.rgb * i.color.rgb * i.lightColor;
            #endif
            UNITY_APPLY_FOG(i.fogCoord, col);
            return col;
        }
        ENDCG
    }
}
Fallback "Mobile/Diffuse"
}
