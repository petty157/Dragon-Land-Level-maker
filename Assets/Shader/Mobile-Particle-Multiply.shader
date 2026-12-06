Shader "Mobile/Particles/Multiply"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Pass
        {
            Name "MOBILE_MULTIPLY"
            ZWrite Off
            Cull Off
            Blend Zero SrcColor
            CGPROGRAM
            #pragma vertex dl_particle_vert
            #pragma fragment dl_particle_frag
            #pragma target 2.0
            #pragma multi_compile __ FOG_LINEAR
            #define DL_PARTICLE_MULTIPLY
            #include "DL_MobileParticles.cginc"
            ENDCG
        }
    }
    Fallback Off
}
