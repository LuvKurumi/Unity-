Shader "Custom/ToonShading"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1, 1, 1, 1)
        
        _ShadowColor ("Shadow Color", Color) = (0.3, 0.3, 0.5, 1)
        _ShadowThreshold ("Shadow Threshold", Range(0, 1)) = 0.5
        _ShadowSoftness ("Shadow Softness", Range(0.001, 0.5)) = 0.05
        
        _RimColor ("Rim Color", Color) = (1, 1, 1, 1)
        _RimAmount ("Rim Amount", Range(0, 1)) = 0.7
        _RimThreshold ("Rim Threshold", Range(0, 1)) = 0.1
        _RimSoftness ("Rim Softness", Range(0.001, 0.5)) = 0.05
        
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _SpecularThreshold ("Specular Threshold", Range(0, 1)) = 0.9
        _SpecularSoftness ("Specular Softness", Range(0.001, 0.5)) = 0.02
        _Glossiness ("Glossiness", Range(1, 100)) = 32
        
        _AmbientColor ("Ambient Color", Color) = (0.4, 0.4, 0.5, 1)
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "LightMode"="ForwardBase" }
        LOD 200
        
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                SHADOW_COORDS(3)
                UNITY_FOG_COORDS(4)
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float4 _ShadowColor;
            float _ShadowThreshold;
            float _ShadowSoftness;
            float4 _RimColor;
            float _RimAmount;
            float _RimThreshold;
            float _RimSoftness;
            float4 _SpecularColor;
            float _SpecularThreshold;
            float _SpecularSoftness;
            float _Glossiness;
            float4 _AmbientColor;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            
            float toonStep(float edge, float softness, float value)
            {
                return smoothstep(edge - softness, edge + softness, value);
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 texColor = tex2D(_MainTex, i.uv);
                
                float3 normal = normalize(i.worldNormal);
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                
                float NdotL = dot(normal, lightDir);
                
                float shadow = SHADOW_ATTENUATION(i);
                float lightIntensity = NdotL * shadow;
                
                float toonDiffuse = toonStep(_ShadowThreshold, _ShadowSoftness, lightIntensity);
                
                float4 diffuseColor = lerp(_ShadowColor, _Color, toonDiffuse);
                
                float rimDot = 1.0 - dot(viewDir, normal);
                float rimIntensity = rimDot * pow(NdotL, _RimThreshold);
                rimIntensity = toonStep(_RimAmount, _RimSoftness, rimIntensity);
                float4 rimColor = rimIntensity * _RimColor;
                
                float3 halfVector = normalize(lightDir + viewDir);
                float NdotH = dot(normal, halfVector);
                float specularIntensity = pow(saturate(NdotH) * shadow, _Glossiness);
                float specularToon = toonStep(_SpecularThreshold, _SpecularSoftness, specularIntensity);
                float4 specular = specularToon * _SpecularColor;
                
                float4 finalColor = texColor * (diffuseColor + _AmbientColor) + rimColor + specular;
                finalColor *= _LightColor0;
                
                UNITY_APPLY_FOG(i.fogCoord, finalColor);
                return finalColor;
            }
            ENDCG
        }
        
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                V2F_SHADOW_CASTER;
            };
            
            v2f vert(appdata v)
            {
                v2f o;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }
            
            float4 frag(v2f i) : SV_Target
            {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
    
    FallBack "Diffuse"
}

