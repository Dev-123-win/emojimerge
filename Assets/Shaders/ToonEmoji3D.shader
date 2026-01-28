Shader "Custom/ToonEmoji3D"
{
    Properties
    {
        [MainTexture] _MainTex ("Emoji Texture", 2D) = "white" {}
        _Color ("Base Tint", Color) = (1,1,1,1)
        
        [Header(Face Adjustment)]
        _FaceScale ("Face Scale", Range(0.1, 5.0)) = 1.0
        _FaceOffset ("Face Offset (X, Y)", Vector) = (0, 0, 0, 0)
        
        [Header(Toon Lighting)]
        _RampThreshold ("Ramp Threshold", Range(0, 1)) = 0.5
        _RampSmooth ("Ramp Smoothness", Range(0, 1)) = 0.05
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.5
        _SpecularSize ("Specular Size", Range(0, 1)) = 0.1
        _SpecularSmooth ("Specular Smoothness", Range(0, 1)) = 0.05
        
        [Header(Wobble)]
        _WobbleSpeed ("Wobble Speed", Range(0, 10)) = 0.0
        _WobbleAmount ("Wobble Amount", Range(0, 0.2)) = 0.0
        
        [Header(Rim Light)]
        _RimColor ("Rim Color", Color) = (1,1,1,1)
        _RimPower ("Rim Power", Range(0.1, 10)) = 3.0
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
            float _FaceScale;
            float4 _FaceOffset;
            
            float _RampThreshold;
            float _RampSmooth;
            float _ShadowStrength;
            float _SpecularSize;
            float _SpecularSmooth;
            
            float _WobbleSpeed;
            float _WobbleAmount;
            
            float4 _RimColor;
            float _RimPower;

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                // --- Wobble Effect ---
                // We displace vertices based on Y position and Time
                float wobble = sin(_Time.y * _WobbleSpeed + input.positionOS.y * 5.0) * _WobbleAmount;
                input.positionOS.x += wobble;
                input.positionOS.z += wobble; // Wobble in X/Z plane
                
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.uv = input.uv;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // Face Zoom Logic - Clamped to prevent white edge bug
                float2 adjustedUV = saturate((input.uv - 0.5) / _FaceScale + 0.5 + _FaceOffset.xy);
                float4 texColor = tex2D(_MainTex, adjustedUV);
                
                // --- Fake Outline / Edge Darkness ---
                // Darken the edges of the sphere to help them separate visually
                float edgeDist = length(input.uv - 0.5) * 2.0; // 0 at center, 1 at edge
                float edgeMask = smoothstep(0.8, 1.0, edgeDist);
                texColor.rgb *= (1.0 - edgeMask * 0.4); 

                // --- Toon Lighting Calculation ---
                float3 lightDir = normalize(_MainLightPosition.xyz);
                float3 normal = normalize(input.normalWS);
                
                // Diffuse (N dot L)
                float ndl = dot(normal, lightDir);
                // Step Function for Cel Shading
                float shadow = smoothstep(_RampThreshold - _RampSmooth, _RampThreshold + _RampSmooth, ndl);
                float lightIntensity = shadow + (1.0 - shadow) * (1.0 - _ShadowStrength);
                
                // Specular (Cartoon shiny spot)
                float3 viewDir = normalize(GetCameraPositionWS() - input.positionWS);
                float3 halfDir = normalize(lightDir + viewDir);
                float ndh = dot(normal, halfDir);
                float spec = smoothstep(1.0 - _SpecularSize - _SpecularSmooth, 1.0 - _SpecularSize + _SpecularSmooth, ndh);
                
                // Rim Light
                float rim = 1.0 - saturate(dot(viewDir, normal));
                float rimIntensity = smoothstep(_RimPower - 0.5, _RimPower + 0.5, rim);
                
                // Combine
                float4 finalColor = texColor * _Color;
                finalColor.rgb *= lightIntensity; // Apply Base Lighting
                finalColor.rgb += spec; // Add shiny spot
                finalColor.rgb += _RimColor.rgb * rimIntensity; // Add Rim

                return finalColor;
            }
            ENDHLSL
        }
    }
}
