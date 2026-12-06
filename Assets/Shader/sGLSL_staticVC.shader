// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointGLSL/sGLSL_staticVC"
{
Properties {
 _Overbright ("Overbright", Float) = 2
 _DF ("Diffuse map", 2D) = "white" { }
}
    SubShader
    {
        Tags { "LIGHTMODE"="ForwardBase" }

        Pass
        {
            Name "BASIC_VC"
            Tags { "LightMode"="ForwardBase" }
            
            CGPROGRAM
            #pragma vertex dl_vc_vert
            #pragma fragment dl_vc_frag
            #pragma target 2.0

            #include "DL_VertexColor.cginc"
            ENDCG
        }
    }
    Fallback Off
}
