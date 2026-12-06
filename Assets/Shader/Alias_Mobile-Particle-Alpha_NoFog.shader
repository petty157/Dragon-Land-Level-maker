Shader "Mobile-Particle-Alpha_NoFog"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        UsePass "Mobile/Particles/Alpha Blended No Fog/MOBILE_ALPHA_NO_FOG"
    }
    Fallback Off
}
