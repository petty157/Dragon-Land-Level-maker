// Faithful transcription of the two recovered GLES ocean programs.
// Original uniforms, UV math, texture alpha and vertex RGB are preserved.
Shader "DragonLand/Recovered/ocean_node4" {
 Properties { _node_4 ("node_4", 2D) = "gray" {} _node_756 ("node_756", Float) = 0.03 }
 SubShader { Tags { "RenderType"="Opaque" }
  Pass { Name "FORWARDBASE" Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 2.0
   #include "UnityCG.cginc"
   sampler2D _node_4; float4 _node_4_ST, _TimeEditor; float _node_756;
   struct output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR0; };
   output vert(appdata_full v) { output o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.color=v.color; return o; }
   fixed4 frag(output i):SV_Target {
    float t=_node_756*(_Time+_TimeEditor).x;
    float a=tex2D(_node_4,(i.uv+t)*_node_4_ST.xy+_node_4_ST.zw).a;
    float b=tex2D(_node_4,(t-i.uv)*_node_4_ST.xy+_node_4_ST.zw).a;
    return fixed4(saturate(min(a,b))+i.color.rgb,1);
   }
   ENDCG
  }
 }
 Fallback Off
}
