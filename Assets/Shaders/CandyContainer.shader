Shader "Custom/CandyContainer"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.2, 0.6, 1, 1)
        _BottomColor ("Bottom Color", Color) = (0, 0.1, 0.4, 1)
        _RimColor ("Rim Highlight", Color) = (1, 1, 1, 1)
        _GlossPower ("Gloss Intensity", Range(1, 10)) = 4
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
                float2 uv : TEXCOORD3;
            };

            fixed4 _TopColor;
            fixed4 _BottomColor;
            fixed4 _RimColor;
            float _GlossPower;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 1. Vertical Gradient (Procedural)
                fixed4 grad = lerp(_BottomColor, _TopColor, i.uv.y);

                // 2. Glossy Rim (Fresnel effect)
                float dotProduct = 1.0 - saturate(dot(normalize(i.worldNormal), normalize(i.viewDir)));
                float rim = pow(dotProduct, _GlossPower);
                
                // 3. Side Edge Highlight (Pseudo-Outline)
                float edge = step(0.95, i.uv.x) + step(i.uv.x, 0.05);

                fixed4 final = grad + (rim * _RimColor * 0.5);
                final = lerp(final, _RimColor, edge * 0.2);

                return final;
            }
            ENDCG
        }
    }
}
