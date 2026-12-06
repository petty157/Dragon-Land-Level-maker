// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointGLSL/sGLSL_none_tintable"
{
Properties {
 _ColorHi ("Color Hi", Color) = (0,1,1,1)
 _ColorLow ("Color Low", Color) = (0,1,1,1)
 _Overbright ("Overbright", Float) = 2
 _DF ("Diffuse map (ch1)", 2D) = "white" { }
}
    SubShader
    {
        Tags { "LIGHTMODE"="ForwardBase" }

        Pass
        {
            Name "NONE_TINTABLE"
            Tags { "LightMode"="ForwardBase" }
            
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0
            #define DL_TINTABLE
            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback Off
}
