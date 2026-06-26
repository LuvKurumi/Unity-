Shader "Custom/FoodOutline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1, 0.8, 0, 1)
        _OutlineWidth ("Outline Width", Range(0.0, 0.1)) = 0.03
        _OutlineIntensity ("Outline Intensity", Range(0.0, 2.0)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "Always" }
            
            Cull Front
            ZWrite On
            ColorMask RGB
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _OutlineWidth;
            float4 _OutlineColor;
            float _OutlineIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                

                float4 pos = mul(UNITY_MATRIX_MV, v.vertex);
                float3 normal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal);
                normal.z = -0.5;
                pos = pos + float4(normalize(normal), 0) * _OutlineWidth;
                o.pos = mul(UNITY_MATRIX_P, pos);
                
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _OutlineColor * _OutlineIntensity;
            }
            ENDCG
        }
    }
    
    FallBack "Diffuse"
}
