Shader "Mobile-Lightmap-Unlit"
{
    Properties { _MainTex ("Base (RGB)", 2D) = "white" {} }
    SubShader
    {
        LOD 100
        Tags { "RenderType"="Opaque" }
        UsePass "Mobile/Unlit (Supports Lightmap)/FORWARD"
        UsePass "Mobile/Unlit (Supports Lightmap)/MOBILE_UNLIT"
        UsePass "Mobile/Unlit (Supports Lightmap)/MOBILE_LM"
        UsePass "Mobile/Unlit (Supports Lightmap)/MOBILE_LM_RGBM"
    }
    Fallback Off
}
