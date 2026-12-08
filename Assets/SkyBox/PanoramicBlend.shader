Shader "Skybox/PanoramicBlend"
{
    Properties
    {
        _TexA ("Sky A (360 panorama)", 2D) = "grey" {}
        _TexB ("Sky B (360 panorama)", 2D) = "grey" {}
        _Blend ("Blend A to B", Range(0,1)) = 0
        _Exposure ("Exposure", Range(0,8)) = 1
        _Rotation ("Rotation", Range(0,360)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _TexA; sampler2D _TexB;
            float _Blend; float _Exposure; float _Rotation;

            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                float a = _Rotation * UNITY_PI / 180.0;
                float s, c; sincos(a, s, c);
                float3 d = v.vertex.xyz;
                o.dir = float3(c * d.x - s * d.z, d.y, s * d.x + c * d.z);
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = normalize(i.dir);
                float2 uv = float2(0.5, 1.0) - float2(atan2(n.z, n.x), acos(n.y)) * float2(0.5 / UNITY_PI, 1.0 / UNITY_PI);
                float4 lod = float4(uv, 0, 0);
                half3 a = tex2Dlod(_TexA, lod).rgb;
                half3 b = tex2Dlod(_TexB, lod).rgb;
                return fixed4(lerp(a, b, _Blend) * _Exposure, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
