Shader "Oath/Environment/Drowned Stone"
{
    Properties
    {
        _MainTex ("Stone", 2D) = "white" {}
        _SecondTex ("Wet stone", 2D) = "white" {}
        _LightMap ("Baked lighting", 2D) = "white" {}
        _Exposure ("Exposure", Range(0,8)) = 1
        _Wetness ("Wet highlights", Range(0,2)) = 1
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
            #include "CavernLight.hlsl"
            sampler2D _MainTex, _SecondTex, _LightMap;
            CBUFFER_START(UnityPerMaterial)
                float _Exposure, _Floor, _Backdrop, _Cutoff, _Wetness;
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
                half3 lit = stone * (light + half3(.04,.055,.07)) * _Exposure;
                float3 view = normalize(_WorldSpaceCameraPos-i.world);
                float3 normal = normalize(cross(ddy(i.world),ddx(i.world)));
                normal *= dot(normal,view)<0 ? -1 : 1;
                // Derive a shallow relief normal from the stone grain, including tile seams.
                float grain = dot(stone,float3(.25,.6,.15));
                float3 relief = normalize(normal + .32*(ddx(grain)*normalize(ddx(i.world)) + ddy(grain)*normalize(ddy(i.world))));
                float3 key = normalize(float3(-.84,.77,-.44));
                float pool = smoothstep(.2,.8,CaveNoise(i.world.xz*1.35));
                float wet = saturate(1.0-i.world.y*1.4) * (.22+.78*pool);
                float sheen = pow(saturate(dot(relief,normalize(view+key))),52);
                float bank = ShoreLight(i.world.xz);
                float focus = exp2(-.04*dot(i.world.xz,i.world.xz));
                lit *= lerp(float3(.28,.48,.60),float3(.97,1.08,1.13),focus);
                lit *= .65+.52*saturate(dot(normal,key));
                lit += wet * _Wetness * sheen * float3(.044,.075,.09);
                lit += bank * float3(.014,.63,.40) * (stone+.075) * saturate(1.5-i.world.y);
                lit = lerp(lit, base.rgb * _Exposure, _Backdrop);
                return half4(CavernAir(lit,i.world),1);
            }
            ENDHLSL
        }
    }
}
