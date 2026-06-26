Shader "Custom/MeltingEffect"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _MainTex("Main Tex", 2D) = "white" {}
        _MaxAmplitude ("Max Amplitude", Range(0,1)) = 0.1
        _WaveFrequency ("Wave Frequency", Range(0,10)) = 2
        _WaveSpeed ("Wave Speed", Range(0,10)) = 1
    }

    SubShader
    {
        Tags {"RenderType" = "Opaque"}
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard vertex:vert

        sampler2D _MainTex;
        fixed4 _Color;
        float _MaxAmplitude;
        float _WaveSpeed;
        float _WaveFrequency;

        struct Input
        {
            float2 uv_MainTex;
        };

        void vert(inout appdata_full v)
        {
            if(_MaxAmplitude > 0)
            {
                float wave = sin(v.vertex.x * _WaveFrequency + _Time.y * _WaveSpeed) * _MaxAmplitude;
                v.vertex.y += wave;
            }
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = c.rgb * _Color.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}