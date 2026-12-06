Shader "ocean"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "black" {}
        _ExtraLayer ("Extra Layer", 2D) = "black" {}
        _LayersSpeed ("Layers speed (Main=xy, Extra=zw)", Vector) = (0,0.59,0,0.17)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        UsePass "Social Point/ocean/FORWARDBASE"
    }
    Fallback Off
}
