// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "MatCap/Vertex/Textured Multiply_Rim_Bumped" {
Properties {
 _MainTex ("Diffuse (RGB)", 2D) = "white" { }
 _NormalTex ("Normal (RGB)", 2D) = "white" { }
 _MatCap ("MatCap (RGB)", 2D) = "white" { }
 _Color ("Color", Color) = (1,1,1,1)
 _MatCapBlendFactor ("MatCap Blend Factor", Float) = 1
 _MatRim ("RimTex (RGB)", 2D) = "white" { }
 _RimPower ("RimPower", Float) = 1
 _RimColor ("Rim Color", Color) = (1,1,1,1)
}
SubShader
{
    Tags { "RenderType"="Opaque" }
    Pass
    {
        Name "ORIGINAL"
        Tags { "LightMode"="Always" }
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        
        #include "UnityCG.cginc"

        sampler2D _MainTex,_NormalTex,_MatCap,_MatRim;
        float4 _MainTex_ST,_NormalTex_ST,_RimColor;
        float _RimPower,_MatCapBlendFactor;
        struct v2f
        {
            float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 normalUV:TEXCOORD1;
            float3 rowX:TEXCOORD2;float3 rowY:TEXCOORD3;
        };
        v2f vert(appdata_full v)
        {
            v2f o;o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);o.normalUV=TRANSFORM_TEX(v.texcoord,_NormalTex);
            float3 binormal=cross(normalize(v.normal),normalize(v.tangent.xyz))*v.tangent.w;
            // Original matrix uses authored tangent/normal magnitudes for these rows.
            float3x3 tangentBasis=float3x3(v.tangent.xyz,binormal,v.normal);
            o.rowX=mul(tangentBasis,UNITY_MATRIX_IT_MV[0].xyz);
            o.rowY=mul(tangentBasis,UNITY_MATRIX_IT_MV[1].xyz);
            return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            fixed3 normal=tex2D(_NormalTex,i.normalUV).rgb*2-1;
            float2 cap=float2(dot(i.rowX,normal),dot(i.rowY,normal))*0.5+0.5;
            fixed4 mc=tex2D(_MatCap,cap)*_MatCapBlendFactor;
            return tex2D(_MainTex,i.uv)*mc*2+tex2D(_MatRim,cap)*_RimColor*_RimPower;
        }

        ENDCG
    }
}
Fallback Off
}
