// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "socialPointCG/sCG_staticVC"
{
Properties {
 _Overbright ("Overbright", Float) = 2
 _DF ("Diffuse map", 2D) = "white" { }
}
    SubShader
    {
        Tags { "QUEUE"="Geometry" }

        Pass
        {
            Name "BASIC_VC"
            
            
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
