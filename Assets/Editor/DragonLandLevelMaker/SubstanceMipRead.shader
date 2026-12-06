Shader "Hidden/DragonLandLevelMaker/SubstanceMipRead"
{
    Properties { _MainTex ("Source", 2D) = "white" {} _SourceMip ("Mip", Float) = 0 _QueryLevels ("Query levels", Float) = 0 _EncodeGamma ("Encode gamma", Float) = 0 }
    SubShader
    {
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 5.0
            #include "UnityCG.cginc"
            Texture2D _MainTex;
            SamplerState sampler_MainTex;
            float _SourceMip, _QueryLevels, _EncodeGamma;
            float4 frag(v2f_img i) : SV_Target
            {
                uint width, height, levels;
                _MainTex.GetDimensions(0, width, height, levels);
                if (_QueryLevels > 0) return float4(levels / 255.0, 0, 0, 1);
                float4 value = _MainTex.SampleLevel(sampler_MainTex, i.uv, _SourceMip);
                if (_EncodeGamma > 0) value.rgb = LinearToGammaSpace(value.rgb);
                return value;
            }
            ENDCG
        }
    }
    Fallback Off
}
