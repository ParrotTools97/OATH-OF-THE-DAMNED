Shader "Endura/Spectral"
{
 Properties { _MainTex("Mask",2D)="white"{} _Channel("Channel",Vector)=(1,0,0,0) _Tint("Tint",Color)=(1,1,1,1) }
 SubShader {
 Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Blend SrcAlpha One
 Cull Off ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _Channel, _Tint, _MainTex_ST;
 CBUFFER_END
 struct Input { float4 pos:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
 struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
 Output vert(Input v) { Output o; o.pos=TransformObjectToHClip(v.pos.xyz); o.uv=TRANSFORM_TEX(v.uv,_MainTex); o.color=v.color*_Tint; return o; }
 half4 frag(Output i):SV_Target {
    half m=saturate(dot(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv),_Channel));
    if(_MainTex_ST.x<.4){
        float2 p=(i.uv-_MainTex_ST.zw)/_MainTex_ST.xy;
        float d=abs(p.x-.5)*2;
        float edge=min(min(.92-.13*d-p.y,p.y-.065-.39*d*d),.88-d);
        float crack=abs(p.x-.5+.13*(p.y-.5)+.047*sin(p.y*14));
        m=step(0,edge)*step(.04,crack)*(.2+.3*m+.5*step(edge,.043));
    }
    return half4(i.color.rgb,i.color.a*m);
 }
 ENDHLSL
 }
 }
}
