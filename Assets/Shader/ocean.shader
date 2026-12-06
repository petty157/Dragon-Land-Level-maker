// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Stock APK + IPA: opaque sea = mesh vertex RGB + min(two scrolling caustic layers).
Shader "Social Point/ocean"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "black" {}
        _ExtraLayer ("Extra Layer", 2D) = "black" {}
        _LayersSpeed ("Layers speed (Main=xy, Extra=zw)", Vector) = (0,0.59,0,0.17)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Name "FORWARDBASE"
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            sampler2D _MainTex, _ExtraLayer;
            float4 _MainTex_ST, _ExtraLayer_ST, _LayersSpeed;
            struct v2f { float4 pos : SV_POSITION; float2 uv0 : TEXCOORD0; float2 uv1 : TEXCOORD1; fixed4 color : COLOR0; };
            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float time = _Time.x * 0.3;
                o.uv0 = TRANSFORM_TEX(v.texcoord, _MainTex) + time * _LayersSpeed.xy;
                o.uv1 = TRANSFORM_TEX(v.texcoord, _ExtraLayer) + time * _LayersSpeed.zw;
                o.color = v.color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(i.color.rgb + min(tex2D(_MainTex, i.uv0).rgb, tex2D(_ExtraLayer, i.uv1).rgb), 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
