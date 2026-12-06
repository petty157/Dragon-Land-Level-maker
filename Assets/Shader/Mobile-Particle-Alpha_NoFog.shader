Shader "Mobile/Particles/Alpha Blended No Fog"
{
    Properties { _MainTex ("Particle Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Pass
        {
            Name "MOBILE_ALPHA_NO_FOG"
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex dl_particle_vert
            #pragma fragment dl_particle_frag
            #pragma target 2.0
            #define DL_PARTICLE_NO_FOG
            
            #include "DL_MobileParticles.cginc"
            ENDCG
        }
    }
    Fallback Off
}
