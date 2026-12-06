Shader "Terrain2Layers"
{
    Properties
    {
        _Texture01 ("Texture01", 2D) = "white" {}
        _Texture02 ("Texture02", 2D) = "white" {}
        _ColorMask ("ColorMask", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        UsePass "Social Point/Terrain2Layers/FORWARD"
    }
    Fallback "Diffuse"
}
