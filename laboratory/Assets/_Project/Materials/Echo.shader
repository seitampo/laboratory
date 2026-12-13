Shader "Laboratory/Echo"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend One One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float3 pos:POSITION; half4 tint:COLOR; float4 data:TEXCOORD0; };
            struct Varyings { float4 pos:SV_POSITION; half3 color:COLOR; float2 uv:TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                float age=_Time.y-v.data.z;
                float3 p=TransformWorldToView(v.pos);
                float radius=v.data.w*1.55;
                p.xy+=v.data.xy*radius;
                o.pos=mul(UNITY_MATRIX_P,float4(p,1));
                o.uv=v.data.xy;
                float gain=step(0,age)*(1-smoothstep(1.35,5.25,age))*(1.13+1.9*saturate(1-age*4));
                o.color=v.tint.rgb*gain;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float r=dot(i.uv,i.uv);
                return half4(i.color*((1-smoothstep(.04,.19,r))+.105*saturate(1-r)),1);
            }
            ENDHLSL
        }
    }
}
