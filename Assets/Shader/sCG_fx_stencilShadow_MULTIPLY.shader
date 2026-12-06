// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "socialPointCG/sCG_fx_stencilShadow_MULTIPLY" {
Properties {
    _Color ("Color", Color) = (0.5,0.5,0.5,1)
}
SubShader { 
    LOD 100
    Tags { "Queue"="AlphaTest+101" "IgnoreProjector"="True" "RenderType"="Transparent" }
    
    Pass {
        Name "FRONTFACES_SIMPLESTENCIL_BIT1"
        Tags { "LightMode"="Always" }
        ZTest Less
        ZWrite Off
        ColorMask 0
        Cull Back
        Stencil {
            Ref 1
            ReadMask 1
            WriteMask 1
            Pass Replace
            ZFail Zero
        }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        struct appdata_t { float4 vertex : POSITION; };
        struct v2f { float4 vertex : SV_POSITION; };
        v2f vert(appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            return o;
        }
        fixed4 frag(v2f i) : COLOR { return fixed4(0,0,0,0); }
        ENDCG
    }
    
    Pass {
        Name "BACKFACES_SIMPLESTENCIL_BIT2_DRAW"
        Tags { "LightMode"="Always" }
        ZTest Greater
        ZWrite Off
        Cull Front
        Blend DstColor Zero
        Stencil {
            Ref 1
            ReadMask 3
            WriteMask 2
            Comp Equal
            Pass Invert
        }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        fixed4 _Color;
        struct appdata_t { float4 vertex : POSITION; };
        struct v2f { float4 vertex : SV_POSITION; };
        v2f vert(appdata_t v) {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            return o;
        }
        fixed4 frag(v2f i) : COLOR {
            return _Color;
        }
        ENDCG
    }
}
Fallback Off
}
