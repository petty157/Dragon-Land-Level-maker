// Independent authoring variant: neutral dLDR illumination for an unbaked object.
// Original textures, blending, scrolling, alpha and material properties are retained.
// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced '_World2Object' with 'unity_WorldToObject'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "LevelMaker/Editable/MADFINGER/Environment/Lightmap + Wind RGB + no alpha" {
    Properties {
        _MainTex ("Base (RGB) Gloss (A)", 2D) = "white" {}
        _Wind ("Wind params", Vector) = (1,1,1,1)
        _WindEdgeFlutter ("Wind edge flutter factor", Float) = 0.5
        _WindEdgeFlutterFreqScale ("Wind edge flutter freq scale", Float) = 0.5
    }
    SubShader {
        LOD 100
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Wind;
            float _WindEdgeFlutter;
            float _WindEdgeFlutterFreqScale;

            struct appdata {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float3 normal : NORMAL;
                float4 texcoord : TEXCOORD0;
                float4 texcoord1 : TEXCOORD1;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 lmap : TEXCOORD1;
                float3 color : TEXCOORD2;
            };

            v2f vert(appdata v) {
                v2f o;
                float bendingFact = v.color.x;
                float3 windDir = mul((float3x3)unity_WorldToObject, _Wind.xyz);
                float4 wind = float4(windDir, _Wind.w * bendingFact);
                float2 freqScale = float2(_WindEdgeFlutterFreqScale, 1.0);
                float4 pos = v.vertex;

                float objWorldDot = dot(unity_ObjectToWorld[0].xyz + unity_ObjectToWorld[1].xyz + unity_ObjectToWorld[2].xyz, float3(1.0, 1.0, 1.0));
                float2 flutter;
                flutter.x = dot(v.vertex.xyz, float3(_WindEdgeFlutter + objWorldDot, _WindEdgeFlutter + objWorldDot, _WindEdgeFlutter + objWorldDot));
                flutter.y = objWorldDot;

                float4 t = abs(frac((frac((_Time.y * freqScale.x + flutter.xxyy) * float4(1.975, 0.793, 0.375, 0.193)) * 2.0 - 1.0) + 0.5) * 2.0 - 1.0);
                float4 s = (t * t) * (3.0 - 2.0 * t);
                float2 wave = s.xz + s.yw;

                float3 bend;
                bend.xz = (_WindEdgeFlutter * 0.1 * v.normal).xz;
                bend.y = bendingFact * 0.3;

                pos.xyz += ((wave.xyx * bend + wind.xyz * wave.y * bendingFact) * wind.w);
                pos.xyz += bendingFact * wind.xyz;

                o.pos = UnityObjectToClipPos(pos);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.lmap = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                o.color = v.color.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                fixed4 c = tex2D(_MainTex, i.uv);
                #ifndef LIGHTMAP_OFF
                fixed3 lm = DecodeLightmap(half4(0.5, 0.5, 0.5, 1));
                c.rgb *= lm;
                #endif
                return c;
            }
            ENDCG
        }
    }
    FallBack "Mobile/Unlit (Supports Lightmap)"
}
