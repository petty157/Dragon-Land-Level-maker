// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "DragonLand/Aliases/MatCap Vertex Textured Multiply" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
 _MatCap ("MatCap (RGB)", 2D) = "white" { }
}
SubShader
{
    Tags {  "RenderType"="Opaque"  }
    UsePass "MatCap/Vertex/Textured Multiply/ORIGINAL"
}
Fallback Off
}
