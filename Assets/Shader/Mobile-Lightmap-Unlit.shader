// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Stock APK Mobile/Unlit (Supports Lightmap): Vertex / VertexLM / VertexLMRGBM, no _Color, no vertex-color multiply.
// ForwardBase kept for PC/Standalone (desktop does not use VertexLM the same way); still matches stock sampling (tex * LM only).
Shader "Mobile/Unlit (Supports Lightmap)"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
    }
    SubShader
    {
        LOD 100
        Tags { "RenderType"="Opaque" }
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float4 _MainTex_ST;

        struct dl_lm_v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            float2 uvLM : TEXCOORD1;
            fixed fog : TEXCOORD2;
        };

        dl_lm_v2f dl_lm_vert(appdata_full v)
        {
            dl_lm_v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
            o.fog = 1;
            #ifdef FOG_LINEAR
            o.fog = saturate(length(mul(UNITY_MATRIX_MV, v.vertex).xyz) * unity_FogParams.z + unity_FogParams.w);
            #endif
            return o;
        }

        fixed4 dl_lm_output(half3 rgb, fixed fog)
        {
            #ifdef FOG_LINEAR
            rgb = lerp(unity_FogColor.rgb, rgb, fog);
            #endif
            return fixed4(rgb, 1);
        }

        // PC ForwardBase must match stock VertexLM dLDR (2 * LM * albedo).
        // Converted mobile lightmaps are RGB24; RGBM/alpha heuristics wash or darken walls.
        fixed4 dl_lm_fwd(dl_lm_v2f i) : SV_Target
        {
            half3 c = tex2D(_MainTex, i.uv).rgb;
            #ifdef LIGHTMAP_ON
            c *= 2.0 * UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvLM).rgb;
            #endif
            return dl_lm_output(c, i.fog);
        }

        fixed4 dl_lm_unlit(dl_lm_v2f i) : SV_Target
        {
            return dl_lm_output(tex2D(_MainTex, i.uv).rgb, i.fog);
        }

        fixed4 dl_lm_dldr(dl_lm_v2f i) : SV_Target
        {
            half3 lm = 2.0 * UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvLM).rgb;
            half3 c = lm * tex2D(_MainTex, i.uv).rgb;
            return dl_lm_output(c, i.fog);
        }

        fixed4 dl_lm_rgbm(dl_lm_v2f i) : SV_Target
        {
            half4 lm = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvLM);
            half3 c = 8.0 * lm.rgb * lm.a * tex2D(_MainTex, i.uv).rgb;
            return dl_lm_output(c, i.fog);
        }
        ENDCG

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex dl_lm_vert
            #pragma fragment dl_lm_fwd
            #pragma target 2.0
            #pragma multi_compile LIGHTMAP_OFF LIGHTMAP_ON
            #pragma multi_compile __ FOG_LINEAR
            ENDCG
        }
        Pass
        {
            Name "MOBILE_UNLIT"
            Tags { "LightMode"="Vertex" }
            CGPROGRAM
            #pragma vertex dl_lm_vert
            #pragma fragment dl_lm_unlit
            #pragma target 2.0
            #pragma multi_compile __ FOG_LINEAR
            ENDCG
        }
        Pass
        {
            Name "MOBILE_LM"
            Tags { "LightMode"="VertexLM" }
            CGPROGRAM
            #pragma vertex dl_lm_vert
            #pragma fragment dl_lm_dldr
            #pragma target 2.0
            #pragma multi_compile __ FOG_LINEAR
            ENDCG
        }
        Pass
        {
            Name "MOBILE_LM_RGBM"
            Tags { "LightMode"="VertexLMRGBM" }
            CGPROGRAM
            #pragma vertex dl_lm_vert
            // PC often selects VertexLMRGBM; retained mobile pixels still need dLDR (*2).
            #pragma fragment dl_lm_dldr
            #pragma target 2.0
            #pragma multi_compile __ FOG_LINEAR
            ENDCG
        }
    }
    Fallback Off
}
