Shader "Mobile-Particle-Add"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        UsePass "Mobile/Particles/Additive/MOBILE_ADD"
    }
    Fallback Off
}
