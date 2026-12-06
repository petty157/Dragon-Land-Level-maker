// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointGLSL/sGLSL_staticVCtint_NDIS_SOLID"
{
Properties {
 _Overbright ("Overbright", Float) = 1
 _ReflectionAmount ("ReflectionAmount", Float) = 0
 _ReflectionBend ("ReflectionBend", Float) = 0
 _Tint ("Tint", Color) = (1,0,0,0)
 _TintAmount ("TintAmount", Float) = 0
 _DF ("DiffuseMap", 2D) = "black" { }
 _MK ("MaskMap", 2D) = "white" { }
 _NDIS ("NdisMap", 2D) = "white" { }
 _OutlineColor ("OutlineColor", Color) = (0,0,0,1)
}
    SubShader
    {
        Tags { "LIGHTMODE"="Always" "QUEUE"="Geometry" }

        Pass
        {
            Name "OUTLINE"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_outline_frag
            #pragma target 2.0
            #include "DL_VertexColor.cginc"
            ENDCG
        }
        Pass
        {
            Name "TINT_NDIS"
            
            
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0
            #define DL_REFLECTION
            #define DL_GLSL_REFLECTION
            #define DL_TINT_NDIS
            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback Off
}
