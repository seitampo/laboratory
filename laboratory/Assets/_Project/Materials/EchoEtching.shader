Shader "Laboratory/EchoEtching"
{
    Properties { _Cuts("Cuts",2D)="white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Cuts);
            SAMPLER(sampler_Cuts);
            CBUFFER_START(UnityPerMaterial)
                float4 _Cuts_ST;
            CBUFFER_END
            struct Attr {float3 position:POSITION;float2 uv:TEXCOORD0;};
            struct Varyings {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            Varyings Vert(Attr i){
                Varyings o;
                o.pos=TransformObjectToHClip(i.position);
                o.uv=i.uv;
                return o;
            }
            half4 Frag(Varyings i):SV_Target{
                half ink=SAMPLE_TEXTURE2D(_Cuts,sampler_Cuts,TRANSFORM_TEX(i.uv,_Cuts)).a;
                ink=saturate(ink*1.8);
                float2 edge=abs(i.uv-.5);
                float fade=(1-smoothstep(.31,.5,edge.x))*(1-smoothstep(.08,.32,edge.y));
                return half4(half3(.22,1.22,1.6)*ink,max(ink,.83*fade));
            }
            ENDHLSL
        }
    }
}
