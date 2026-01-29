Shader "Custom/Emoji3DLite"
{
    Properties
    {
        [MainTexture] _MainTex ("Emoji Texture", 2D) = "white" {}
        _Color ("Base Tint", Color) = (1,1,1,1)
        _RampThreshold ("Ramp Threshold", Range(0, 1)) = 0.5
        _RampSmooth ("Ramp Smoothness", Range(0, 1)) = 0.05
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 100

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
            };

            sampler2D _MainTex;
            float4 _Color;
            float _RampThreshold;
            float _RampSmooth;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 texColor = tex2D(_MainTex, input.uv);
                float3 lightDir = normalize(_MainLightPosition.xyz);
                float3 normal = normalize(input.normalWS);
                
                float ndl = dot(normal, lightDir);
                float shadow = smoothstep(_RampThreshold - _RampSmooth, _RampThreshold + _RampSmooth, ndl);
                
                float4 finalColor = texColor * _Color;
                finalColor.rgb *= (0.6 + 0.4 * shadow); // Simple toon shadow

                return finalColor;
            }
            ENDHLSL
        }
    }
}
