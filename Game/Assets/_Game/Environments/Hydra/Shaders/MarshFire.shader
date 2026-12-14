Shader "Oath/Environment/Marsh Fire"
{
    Properties
    {
        _Mist ("Mist veil", Float) = 0
        _Intensity ("Radiance", Range(0,3)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            Blend One One
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CavernLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Mist, _Intensity;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float phase : TEXCOORD1; };
            Varyings Vert(float3 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                float3 center = TransformObjectToWorld(float3(0,0,0));
                float3 right = normalize(cross(float3(0,1,0), _WorldSpaceCameraPos-center));
                float width = length(TransformObjectToWorldDir(float3(1,0,0),false));
                float height = length(TransformObjectToWorldDir(float3(0,1,0),false));
                o.pos = TransformWorldToHClip(center + right*vertex.x*width + float3(0,vertex.y*height,0));
                o.uv = uv;
                o.phase = dot(center.xz,float2(2.7,1.3));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float t = _Time.y + i.phase;
                float2 uv = i.uv;
                float x = uv.x*2-1;
                float h = uv.y;
                float envelope = saturate(1-x*x)*smoothstep(0,.14,h)*(1-smoothstep(.62,1,h));
                if (_Mist>.5)
                {
                    float2 p = uv*float2(6,2)-float2(t*.28,t*.1);
                    float fog = CaveNoise(p) * .68 + .32*CaveNoise(p*2.5+t*.18);
                    return half4(half3(.083,.175,.19)*envelope*envelope*smoothstep(.25,.9,fog)*_Intensity,0);
                }
                float2 flow = float2(x*3+i.phase,h*3-t*1.35);
                float curl = CaveNoise(flow)+.38*CaveNoise(flow*2.8);
                float bend = h*(.28*sin(7*h-2*t)+.5*(curl-.65));
                float width = abs(x+bend);
                float fuel = saturate(.55+.55*curl-h);
                float fire = pow(saturate(1-width/(.05+.68*fuel)),1.6)*fuel;
                float split = abs(x-.22+.12*sin(8*h-t*3)+.12*(curl-.7));
                fire += .52*saturate(1-split/.17)*saturate(1.05-1.6*h)*curl;
                float halo = exp2(-6*x*x-5*h*h);
                half3 light = half3(.022,1,.56)*(fire*1.8+.15*halo)
                            + half3(.65,1,.91)*pow(fire,3)*2;
                return half4(light * envelope * _Intensity,0);
            }
            ENDHLSL
        }
    }
}
