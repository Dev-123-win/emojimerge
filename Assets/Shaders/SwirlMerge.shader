Shader "Custom/SwirlMerge"
{
    Properties
    {
        [MainTexture] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [Header(Merge Effect)]
        _SwirlAmount ("Swirl Amount", Range(0, 10)) = 0
        _ImplodeAmount ("Implode Amount", Range(0, 1)) = 0
        _GlowIntensity ("Glow Intensity", Range(1, 5)) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD3;
            };

            sampler2D _MainTex;
            float4 _Color;
            float _SwirlAmount;
            float _ImplodeAmount;
            float _GlowIntensity;

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                float3 pos = input.positionOS.xyz;
                
                // --- IMPLOSION & SWIRL ---
                // Rotate vertices around Y axis based on height and SwirlStrength
                float angle = _SwirlAmount * pos.y;
                float s, c;
                sincos(angle, s, c);
                
                float3x3 rotY = float3x3(
                    c, 0, s,
                    0, 1, 0,
                    -s, 0, c
                );
                
                pos = mul(rotY, pos);
                
                // Shrink towards center (Implode)
                pos *= (1.0 - _ImplodeAmount);
                
                output.positionCS = TransformObjectToHClip(pos);
                output.positionWS = TransformObjectToWorld(pos);
                output.uv = input.uv;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 texColor = tex2D(_MainTex, input.uv);
                
                // Basic Lighting
                float3 lightDir = normalize(_MainLightPosition.xyz);
                float3 normal = normalize(input.normalWS);
                float ndl = saturate(dot(normal, lightDir));
                
                float4 finalColor = texColor * _Color * (0.5 + 0.5 * ndl);
                
                // Add Glow based on Implosion (brighter as it shrinks)
                finalColor.rgb += _Color.rgb * _ImplodeAmount * _GlowIntensity;

                return finalColor;
            }
            ENDHLSL
        }
    }
}
