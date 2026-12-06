Shader "Mobile/Particles/Additive+100"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent+100" "IgnoreProjector"="True" "RenderType"="Transparent" }
        UsePass "Mobile/Particles/Additive/MOBILE_ADD"
    }
    Fallback Off
}
