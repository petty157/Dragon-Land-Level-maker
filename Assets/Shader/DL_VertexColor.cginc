// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Reconstructed from stock CG and GLSL programs. Authored zero values are retained.
#include "UnityCG.cginc"
sampler2D _DF, _MK, _NDIS;
float _Overbright, _ReflectionAmount, _ReflectionBend;
float _DiffuseAlphaAmount, _ReflectionAlphaAmount, _TintAmount;
float4 _Tint, _OutlineColor, _ColorHi, _ColorLow;
struct dl_vc_v2f
{
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    float2 reflectionUV : TEXCOORD1;
    fixed4 color : COLOR0;
};
dl_vc_v2f dl_vc_vert(appdata_full v)
{
    dl_vc_v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = v.texcoord.xy;
    o.color = v.color;
    o.reflectionUV = 0;
#ifdef DL_REFLECTION
    #ifdef DL_GLSL_REFLECTION
    float2 bend = normalize(o.pos).xy * 2;
    #else
    float2 bend = normalize(o.pos.xyz).xy * 2;
    #endif
    float3 normal = mul(UNITY_MATRIX_IT_MV, float4(v.normal, 0)).xyz;
    o.reflectionUV = normalize(normal + float3(bend * _ReflectionBend, 0)).xy * 0.5 + 0.5;
#endif
    return o;
}
fixed4 dl_vc_frag(dl_vc_v2f i) : SV_Target
{
    half4 diffuse = tex2D(_DF, i.uv);
#ifdef DL_TINTABLE
    half luminance = dot(diffuse.rgb, half3(0.333, 0.333, 0.333));
    half3 rgb = (diffuse * lerp(_ColorLow, _ColorHi, luminance) * 0.5 * _Overbright * i.color).rgb;
    return fixed4(rgb, diffuse.a);
#elif defined(DL_NDIS_ALPHA)
    half4 reflection = tex2D(_NDIS, i.reflectionUV);
    half alpha = reflection.a * _ReflectionAlphaAmount;
    return fixed4(lerp(diffuse.rgb, reflection.rgb, alpha) * _Overbright,
                  min(diffuse.a * _DiffuseAlphaAmount + alpha, 1));
#else
    #ifdef DL_TINT_NDIS
    diffuse += _Tint * _TintAmount;
    #endif
    half3 rgb = diffuse.rgb * i.color.rgb * _Overbright;
    #ifdef DL_REFLECTION
    rgb += tex2D(_NDIS, i.reflectionUV).rgb * tex2D(_MK, i.uv).r * _ReflectionAmount;
    #endif
    #ifdef DL_OPAQUE_ALPHA
    return fixed4(rgb, 1);
    #else
    return fixed4(rgb, diffuse.a * i.color.a);
    #endif
#endif
}
fixed4 dl_outline_frag(dl_vc_v2f i) : SV_Target { return _OutlineColor; }
