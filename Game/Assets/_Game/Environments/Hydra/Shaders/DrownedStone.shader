Shader "Oath/Environment/Drowned Stone"
{
    Properties
    {
        _MainTex ("Stone", 2D) = "white" {}
        _SecondTex ("Wet stone", 2D) = "white" {}
        _LightMap ("Baked lighting", 2D) = "white" {}
        _Exposure ("Exposure", Range(0,8)) = 1
        _Wetness ("Wet highlights", Range(0,2)) = 1
        _Cavity ("Contact shading", Range(0,2)) = 1.5
        _Floor ("Use second tile", Float) = 0
        _Backdrop ("Distant cavern", Float) = 0
        _Cutoff ("Alpha cutout", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "CavernLight.hlsl"
            sampler2D _MainTex, _SecondTex, _LightMap;
            CBUFFER_START(UnityPerMaterial)
                float _Exposure, _Floor, _Backdrop, _Cutoff, _Wetness, _Cavity;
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
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                half ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.pos),false).indirectAmbientOcclusion;
                half3 key = sun.direction;
                float pool = smoothstep(.2,.8,CaveNoise(i.world.xz*1.35));
                float wet = saturate(1.0-i.world.y*1.4) * (.22+.78*pool);
                float sheen = pow(saturate(dot(relief,normalize(view+key))),52);
                float bank = ShoreLight(i.world.xz);
                float focus = exp2(-.04*dot(i.world.xz,i.world.xz));
                lit *= lerp(float3(.28,.48,.60),float3(.97,1.08,1.13),focus);
                half3 skylight = sun.color * sun.shadowAttenuation;
                lit *= half3(.34,.43,.55)+skylight*saturate(dot(relief,key));
                lit += wet * _Wetness * sheen * skylight * float3(.07,.09,.11);
                lit += bank * float3(.025,1.1,.69) * (stone+.075) * saturate(1.5-i.world.y);
                float bands = CausticBands(i.world.xz + i.world.y*float2(.7,1.3));
                lit += float3(.015,.094,.069)*bands*bank*saturate(1-i.world.y)*wet;
                lit *= max(.28,1-(1-ao)*_Cavity);
                lit = lerp(lit, base.rgb * _Exposure, _Backdrop);
                return half4(CavernAir(lit,i.world),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
