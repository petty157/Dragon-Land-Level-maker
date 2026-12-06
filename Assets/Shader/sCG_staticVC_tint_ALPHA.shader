// Original properties, vertex colors, tint, reflections and alpha.
Shader "socialPointCG/sCG_staticVC_tint_ALPHA"
{
Properties {
 _Overbright ("Overbright", Float) = 0.5
 _ReflectionAmount ("ReflectionAmount", Float) = 1
 _ReflectionBend ("ReflectionBend", Float) = 0
 _Tint ("Tint", Color) = (1,0,0,0)
 _TintAmount ("TintAmount", Float) = 0
 _DF ("DiffuseMap", 2D) = "black" { }
 _MK ("MaskMap", 2D) = "white" { }
 _NDIS ("NdisMap", 2D) = "white" { }
}
    SubShader
    {
        Tags { "LIGHTMODE"="Always" "QUEUE"="Transparent" "RenderType"="Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0
            #define DL_REFLECTION
            #define DL_TINT_NDIS
            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback "Legacy Shaders/Transparent/Diffuse"
}
