Shader "Equipe/TerrainLayersEquipe"
{
    Properties
    {
        _Terre ("Texture terre", 2D) = "gray" {}
        _Herbe ("Texture herbe", 2D) = "green" {}
        _Flaque ("Texture flaque", 2D) = "black" {}
        _Melange ("Masque terre/herbe/flaque", 2D) = "black" {}
        _Smoothness ("Lissage", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "ForwardEquipe"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Terre);
            SAMPLER(sampler_Terre);
            TEXTURE2D(_Herbe);
            SAMPLER(sampler_Herbe);
            TEXTURE2D(_Flaque);
            SAMPLER(sampler_Flaque);
            TEXTURE2D(_Melange);
            SAMPLER(sampler_Melange);

            CBUFFER_START(UnityPerMaterial)
                float4 _Terre_ST;
                float4 _Herbe_ST;
                float4 _Flaque_ST;
                float4 _Melange_ST;
                float _Smoothness;
            CBUFFER_END

            struct AppData
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct VertexOut
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            VertexOut Vert(AppData input)
            {
                VertexOut output;
                VertexPositionInputs vertex = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normal = GetVertexNormalInputs(input.normalOS);

                output.positionCS = vertex.positionCS;
                output.positionWS = vertex.positionWS;
                output.normalWS = normal.normalWS;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(VertexOut input) : SV_Target
            {
                float2 uvTerre = input.uv * _Terre_ST.xy + _Terre_ST.zw;
                float2 uvHerbe = input.uv * _Herbe_ST.xy + _Herbe_ST.zw;
                float2 uvFlaque = input.uv * _Flaque_ST.xy + _Flaque_ST.zw;
                float2 uvMelange = input.uv * _Melange_ST.xy + _Melange_ST.zw;

                half4 terre = SAMPLE_TEXTURE2D(_Terre, sampler_Terre, uvTerre);
                half4 herbe = SAMPLE_TEXTURE2D(_Herbe, sampler_Herbe, uvHerbe);
                half4 flaque = SAMPLE_TEXTURE2D(_Flaque, sampler_Flaque, uvFlaque);
                half melange = SAMPLE_TEXTURE2D(_Melange, sampler_Melange, uvMelange).r;

                half3 albedo = lerp(terre.rgb, herbe.rgb, saturate(melange * 2.0h));
                albedo = lerp(albedo, flaque.rgb, saturate(max(melange - 0.5h, 0.0h) * 2.0h));

                Light light = GetMainLight();
                half3 normal = normalize(input.normalWS);
                half ndotl = saturate(dot(normal, normalize(light.direction)));
                half shadow = light.shadowAttenuation * light.distanceAttenuation;
                half3 lit = albedo * (0.24h + ndotl * shadow);

                return half4(lit, 1.0h);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Lit"
}
