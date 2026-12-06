// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Original full UV scale/offset, red-mask blend and Lambert lighting.
// Original mobile lightmaps are double LDR RGB, retained by the PC texture conversion.
Shader "LevelMaker/Editable/Social Point/Terrain2Layers"
{
    Properties
    {
        _Texture01 ("Texture01", 2D) = "white" {}
        _Texture02 ("Texture02", 2D) = "white" {}
        _ColorMask ("ColorMask", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" "ShadowSupport"="true" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            sampler2D _Texture01, _Texture02, _ColorMask;
            float4 _Texture01_ST, _Texture02_ST, _ColorMask_ST;
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 uvLM : TEXCOORD1;
                half3 normalWorld : TEXCOORD2;
                float3 worldPos : TEXCOORD3;
                half3 vertexLight : TEXCOORD4;
                LIGHTING_COORDS(5,6)
                UNITY_FOG_COORDS(7)
            };
            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.uvLM = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                o.normalWorld = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.vertexLight = 0;
                #ifdef VERTEXLIGHT_ON
                o.vertexLight = Shade4PointLights(unity_4LightPosX0, unity_4LightPosY0, unity_4LightPosZ0,
                    unity_LightColor[0].rgb, unity_LightColor[1].rgb, unity_LightColor[2].rgb, unity_LightColor[3].rgb,
                    unity_4LightAtten0, o.worldPos, o.normalWorld);
                #endif
                TRANSFER_VERTEX_TO_FRAGMENT(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                half3 a = tex2D(_Texture01, i.uv * _Texture01_ST.xy + _Texture01_ST.zw).rgb;
                half3 b = tex2D(_Texture02, i.uv * _Texture02_ST.xy + _Texture02_ST.zw).rgb;
                half mask = tex2D(_ColorMask, i.uv * _ColorMask_ST.xy + _ColorMask_ST.zw).r;
                half3 illumination;
                #ifdef LIGHTMAP_ON
                illumination = 2 * half4(0.5, 0.5, 0.5, 1).rgb;
                #else
                half3 lightDirection = normalize(UnityWorldSpaceLightDir(i.worldPos));
                illumination = ShadeSH9(half4(i.normalWorld,1)) + i.vertexLight
                    + saturate(dot(i.normalWorld, lightDirection)) * _LightColor0.rgb * LIGHT_ATTENUATION(i);
                #endif
                fixed4 color = fixed4(lerp(a,b,mask) * illumination, 1);
                UNITY_APPLY_FOG(i.fogCoord, color);
                return color;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
