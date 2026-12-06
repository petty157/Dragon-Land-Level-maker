// Original properties, vertex colors and reflection formulas; no inferred lighting/fog.
Shader "sGLSL_staticVC_NDIS_SOLID"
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
    Tags {  "LIGHTMODE"="Always" "QUEUE"="Geometry"  }
    UsePass "socialPointGLSL/sGLSL_staticVC_NDIS_SOLID/NDIS_SOLID"
}
Fallback Off
}
