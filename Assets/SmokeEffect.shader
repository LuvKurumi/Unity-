Shader "Custom/SoftSmokeParticle"
{
    Properties
    { 
        _MainTex("Noise Tex", 2D) = "white"{}
        _Color("Smoke Color", Color) = (0.7,0.7,0.7,0.5)
        _Speed("Flow Speed", Float) = 1.0
    }

    SubShader
    {
        Tags{"Queue" = "Transparent" "RenderType" = "Transparent"}
        Cull Off
        ZWrite Off
        Blend One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Color;
            float _Speed;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv + float2(_Time.y * _Speed * 0.5, _Time.y * _Speed * 0.02);
                float noise = tex2D(_MainTex, uv).r;
                float3 finalColor = i.color.rgb * _Color.rgb * noise;
                float alpha = i.color.a * _Color.a * noise;

                return float4(finalColor * alpha, alpha);
            }
             
            ENDCG
        }
    }

}