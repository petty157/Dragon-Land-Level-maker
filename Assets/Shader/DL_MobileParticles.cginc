// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Stock Android and iOS 3.2.4 mobile particle programs agree on these operations.
#include "UnityCG.cginc"
sampler2D _MainTex;
float4 _MainTex_ST;
struct dl_particle_v2f
{
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : COLOR0;
    fixed fog : TEXCOORD1;
};
dl_particle_v2f dl_particle_vert(appdata_full v)
{
    dl_particle_v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.color = saturate(v.color);
    o.fog = 1;
#ifdef FOG_LINEAR
    o.fog = saturate(length(mul(UNITY_MATRIX_MV, v.vertex).xyz) * unity_FogParams.z + unity_FogParams.w);
#endif
    return o;
}
fixed4 dl_particle_frag(dl_particle_v2f i) : SV_Target
{
    fixed4 col = tex2D(_MainTex, i.uv) * i.color;
#ifdef DL_PARTICLE_MULTIPLY
    col = lerp(fixed4(1,1,1,1), col, col.a);
#endif
#if defined(FOG_LINEAR) && !defined(DL_PARTICLE_NO_FOG)
    col.rgb = lerp(unity_FogColor.rgb, col.rgb, i.fog);
#endif
    return col;
}
