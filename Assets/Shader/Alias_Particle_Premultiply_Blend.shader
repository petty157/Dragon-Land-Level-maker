// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "Particle Premultiply Blend" {
Properties {
 _MainTex ("Particle Texture", 2D) = "white" { }
 _InvFade ("Soft Particles Factor", Range(0.01,3)) = 1
}
SubShader
{
    Tags {  "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"  }
    UsePass "Particles/Alpha Blended Premultiply/ORIGINAL"
}
Fallback Off
}
