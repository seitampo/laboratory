Shader "Laboratory/Afterlight" {
Properties { _MainTex("View",2D)="white"{} _Loss("Signal loss",Range(0,1))=0 }
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 float _Loss;
 struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 Out vert(float4 pos:POSITION,float2 uv:TEXCOORD0){
    Out o;o.pos=TransformObjectToHClip(pos.xyz);o.uv=uv;return o;
 }
 float hash(float2 p){return frac(sin(dot(p,float2(15.13,91.19)))*4375.22);}
 half4 frag(Out i):SV_Target {
    float2 uv=i.uv;
    float frame=floor(_Time.y*18);
    float scanBand=hash(float2(floor(uv.y*48),frame));
    float wave=sin(_Time.y*1.5708+uv.y*39+uv.x*14);
    half3 rgb=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
    float foliage=saturate((rgb.g-rgb.b)*6)*smoothstep(.28,.74,uv.y);
    uv.x+=.0016*foliage*wave+_Loss*(scanBand-.5)*.15;
    rgb=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,saturate(uv)).rgb;
    float snow=hash(floor(uv*float2(940,420))+frame);
    rgb=lerp(rgb*1.32,float3(.45,.58,.66)*snow,step(scanBand,_Loss)*_Loss);
    return half4(rgb*(1-.68*_Loss),1);
 }
 ENDHLSL
 }
}
}