Shader "Oath/Environment/Drowned Stone"
{
    Properties
    {
        _MainTex ("Stone", 2D) = "white" {}
        _SecondTex ("Wet stone", 2D) = "white" {}
        _LightMap ("Baked lighting", 2D) = "white" {}
        _Exposure ("Exposure", Range(0,8)) = 1
        _Floor ("Use second tile", Float) = 0
        _Backdrop ("Distant cavern", Float) = 0
        _Cutoff ("Alpha cutout", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            sampler2D _MainTex, _SecondTex, _LightMap;
            CBUFFER_START(UnityPerMaterial)
                float _Exposure, _Floor, _Backdrop, _Cutoff;
            CBUFFER_END
            struct Input { float4 pos : POSITION; float2 uv : TEXCOORD0; float2 lightUV : TEXCOORD1; half4 color : COLOR; };
            struct Varyings { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float3 world : TEXCOORD1; half4 color : COLOR; };
            Varyings Vert(Input v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.uv = float4(v.uv, v.lightUV);
                o.color = v.color;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half4 base = tex2D(_MainTex, i.uv.xy);
                clip(base.a - _Cutoff);
                half3 stone = lerp(base.rgb, tex2D(_SecondTex, i.uv.xy).rgb, _Floor*(1-i.color.r));
                half3 light = tex2D(_LightMap, i.uv.zw).rgb;
                float d = distance(i.world, _WorldSpaceCameraPos);
                half3 lit = stone * (light + half3(.04,.055,.07)) * _Exposure;
                half wet = saturate(1-i.world.y*2) * (1-_Floor);
                lit *= lerp(half3(1,1,1),half3(.57,.74,.78),wet);
                lit = lerp(lit, base.rgb * _Exposure, _Backdrop);
                half haze = smoothstep(17,45,d) * .68;
                return half4(lerp(lit,half3(.009,.039,.043),haze),1);
            }
            ENDHLSL
        }
    }
}
