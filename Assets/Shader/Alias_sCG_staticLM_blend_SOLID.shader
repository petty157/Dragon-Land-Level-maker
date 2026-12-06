Shader "sCG_staticLM_blend_SOLID"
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
        UsePass "socialPointCG/sCG_staticLM_blend_SOLID/LM_BLEND"
    }
    Fallback "Diffuse"
}
