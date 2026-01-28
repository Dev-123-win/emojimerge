Shader "Custom/DeadlineScroll"
{
    Properties
    {
        _MainTex ("Dotted Line Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1, 0, 0, 1)
        _ScrollSpeed ("Scroll Speed", Float) = 1.0
        _PulseSpeed ("Pulse Speed", Float) = 2.0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _Color;
            float _ScrollSpeed;
            float _PulseSpeed;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // Scroll UVs
                float2 scrolledUV = input.uv;
                scrolledUV.x += _Time.y * _ScrollSpeed;
                
                float4 texColor = tex2D(_MainTex, scrolledUV);
                
                // Pulse Alpha
                float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);
                
                float4 finalColor = texColor * _Color;
                finalColor.a *= pulse;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
}
