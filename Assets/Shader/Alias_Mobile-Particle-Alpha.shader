Shader "Mobile-Particle-Alpha"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        UsePass "Mobile/Particles/Alpha Blended/MOBILE_ALPHA"
    }
    Fallback Off
}
