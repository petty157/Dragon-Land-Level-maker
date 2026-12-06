// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// PC reconstruction of matching stock APK + IPA shader behavior.
Shader "Particles/Alpha Blended" {
Properties {
 _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
 _MainTex ("Particle Texture", 2D) = "white" { }
 _InvFade ("Soft Particles Factor", Range(0.01,3)) = 1
}
SubShader
{
    Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
    Pass
    {
        Name "ORIGINAL"
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGB
        CGPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile_particles
        #pragma multi_compile __ FOG_LINEAR
        #define DL_PARTICLE_TINT
        #define DL_PARTICLE_ALPHA
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_ST;
        fixed4 _TintColor;
        float _InvFade;
        #ifdef SOFTPARTICLES_ON
        sampler2D_float _CameraDepthTexture;
        #endif
        struct v2f
        {
            float4 pos:SV_POSITION; float2 uv:TEXCOORD0;
            fixed4 color:COLOR0; float fog:TEXCOORD1;
            #ifdef SOFTPARTICLES_ON
            float4 projected:TEXCOORD2;
            #endif
        };
        v2f vert(appdata_full v)
        {
            v2f o;o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);o.color=v.color;o.fog=1;
            #ifdef FOG_LINEAR
            o.fog=o.pos.z*unity_FogParams.z+unity_FogParams.w;
            #endif
            #ifdef SOFTPARTICLES_ON
            o.projected=ComputeScreenPos(o.pos);
            COMPUTE_EYEDEPTH(o.projected.z);
            #endif
            return o;
        }
        fixed4 frag(v2f i):SV_Target
        {
            #ifdef SOFTPARTICLES_ON
            float depth=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.projected)));
            i.color.a*=saturate(_InvFade*(depth-i.projected.z));
            #endif
            fixed4 col=i.color*tex2D(_MainTex,i.uv);
            #ifdef DL_PARTICLE_TINT
            col*=2*_TintColor;
            #elif defined(DL_PARTICLE_PREMULTIPLY)
            col*=i.color.a;
            #elif defined(DL_PARTICLE_MULTIPLY)
            col=lerp(fixed4(1,1,1,1),col,col.a);
            #elif defined(DL_PARTICLE_SMOOTH)
            col.rgb*=col.a;
            #endif
            #ifdef FOG_LINEAR
                #ifdef DL_PARTICLE_MULTIPLY
                col.rgb=lerp(fixed3(1,1,1),col.rgb,saturate(i.fog));
                #elif defined(DL_PARTICLE_ALPHA)
                col.rgb=lerp(unity_FogColor.rgb,col.rgb,saturate(i.fog));
                #else
                col.rgb*=saturate(i.fog);
                #endif
            #endif
            return col;
        }

        ENDCG
    }
}
Fallback Off
}
