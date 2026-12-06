// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointGLSL/sGLSL_staticVC_NDIS_SOLID"
{
Properties {
 _Overbright ("Overbright", Float) = 0.5
 _ReflectionAmount ("ReflectionAmount", Float) = 1
 _ReflectionBend ("ReflectionBend", Float) = 0
 _DF ("DiffuseMap", 2D) = "white" { }
 _MK ("MaskMap", 2D) = "white" { }
 _NDIS ("NdisMap", 2D) = "white" { }
}
    SubShader
    {
        Tags { "LIGHTMODE"="Always" "QUEUE"="Geometry" }

        Pass
        {
            Name "NDIS_SOLID"
            
            
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0
            #define DL_REFLECTION
            #define DL_GLSL_REFLECTION
            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback Off
}
