// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointGLSL/sGLSL_staticVC_NDIS_ALPHA"
{
Properties {
 _Overbright ("Overbright (VC)", Float) = 1
 _DF ("DF Map", 2D) = "white" { }
 _NDIS ("NDIS Map", 2D) = "white" { }
 _ReflectionBend ("Reflection Bend", Float) = 0
 _DiffuseAlphaAmount ("Alpha DF", Float) = 1
 _ReflectionAlphaAmount ("Alpha NDIS", Float) = 1
}
    SubShader
    {
        Tags { "LIGHTMODE"="Always" "QUEUE"="Transparent" }

        Pass
        {
            Name "NDIS_ALPHA"
            
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0
            #define DL_REFLECTION
            #define DL_GLSL_REFLECTION
            #define DL_NDIS_ALPHA
            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback Off
}
