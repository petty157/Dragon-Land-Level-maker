// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// APK and IPA agree: raw baked RGB, red mask selects A, no parameter substitutions.
Shader "LevelMaker/Editable/socialPointCG/sCG_staticLM_blend_SOLID"
{
    Properties
    {
        _Overbright ("Overbright", Float) = 1
        _DF_A ("DiffuseMap A (red mask)", 2D) = "white" {}
        _UVmult_A ("UV mult. DF A", Float) = 1
        _DF_B ("DiffuseMap B", 2D) = "white" {}
        _UVmult_B ("UV mult. DF B", Float) = 1
        _MK ("MaskMap (ch1)", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Name "LM_BLEND"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            sampler2D _DF_A, _DF_B, _MK;
            float _Overbright, _UVmult_A, _UVmult_B;
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uvMask : TEXCOORD0;
                float2 uvA : TEXCOORD1;
                float2 uvB : TEXCOORD2;
                float2 uvLM : TEXCOORD3;
            };
            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uvMask = v.texcoord.xy;
                o.uvA = v.texcoord.xy * _UVmult_A;
                o.uvB = v.texcoord.xy * _UVmult_B;
                o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 blended = lerp(tex2D(_DF_B, i.uvB), tex2D(_DF_A, i.uvA), tex2D(_MK, i.uvMask).r);
                half3 lm = half4(0.5, 0.5, 0.5, 1).rgb;
                return fixed4(blended.rgb * lm * _Overbright, blended.a);
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
