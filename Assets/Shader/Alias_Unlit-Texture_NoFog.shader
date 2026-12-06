// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "Unlit-Texture_NoFog" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
}
SubShader
{
    Tags {  "Queue"="Geometry" "RenderType"="Opaque"  }
    UsePass "Unlit/Texture No Fog/ORIGINAL"
}
Fallback Off
}
