// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "Unlit-Alpha" {
Properties {
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" { }
}
SubShader
{
    Tags {  "Queue"="Transparent" "RenderType"="Transparent"  }
    UsePass "Unlit/Transparent/ORIGINAL"
}
Fallback Off
}
