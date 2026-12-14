Shader "Oath/Environment/Tidal Water"
{
    Properties
    {
        [Normal] _Bump ("Wave normals", 2D) = "bump" {}
        _LightMap ("Baked lighting", 2D) = "white" {}
        _PanUV01_UV02 ("Two currents", Vector) = (-5,-10,-8,10)
        _SpeedScale ("Flow rate", Float) = .0025
        _scaleUV01_UV02 ("Wave scale", Vector) = (1,1,3,3)
        _waterColorIn ("Deep water", Color) = (0,.125,.09,1)
        _waterColorOut ("Reflected light", Color) = (.114,.706,.537,1)
        _FresnelPower ("Grazing reflection", Float) = 1.7
        _reflectionStrength ("Sheen", Range(0,1)) = .5
        _Opacity ("Opacity", Range(0,1)) = .64
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CavernLight.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            sampler2D _Bump, _LightMap;
            CBUFFER_START(UnityPerMaterial)
                float4 _PanUV01_UV02, _scaleUV01_UV02, _waterColorIn, _waterColorOut;
                float _SpeedScale, _FresnelPower, _reflectionStrength, _Opacity;
            CBUFFER_END
            struct Input { float4 pos : POSITION; float2 uv : TEXCOORD0; float2 lightUV : TEXCOORD1; };
            struct Varyings { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float3 world : TEXCOORD1; };
            Varyings Vert(Input v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.uv = float4(v.uv,v.lightUV);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float4 uv = i.uv.xyxy * _scaleUV01_UV02 + _Time.y * _SpeedScale * _PanUV01_UV02;
                half2 ripple = UnpackNormal(tex2D(_Bump,uv.xy)).xy + .52 * UnpackNormal(tex2D(_Bump,uv.zw)).xy;
                half3 n = normalize(half3(ripple.x*.42,1,ripple.y*.42));
                half3 v = normalize(_WorldSpaceCameraPos-i.world);
                half rim = pow(saturate(1-dot(n,v)),_FresnelPower);
                half3 light = tex2D(_LightMap,i.uv.zw + ripple*.006).rgb;
                half gleam = pow(saturate(dot(reflect(-v,n), normalize(half3(-1,.38,-.22)))),185);
                half3 water = lerp(_waterColorIn.rgb,_waterColorOut.rgb,rim*_reflectionStrength);
                water *= (light*1.2 + .15) * half3(.55,.65,1.23);
                float glow = ShoreLight(i.world.xz + ripple*.58);
                water += half3(.013,.48,.305) * glow * saturate(.72 + 1.15*ripple.x);
                // Fade broken foam into the shallow band where the floor meets the water.
                float depth = SampleSceneDepth(GetNormalizedScreenSpaceUV(i.pos));
                float gap = max(0,LinearEyeDepth(depth,_ZBufferParams)-i.pos.w);
                float wave = CaveNoise(i.world.xz*4.6+ripple*.5+_Time.y*.18);
                float edge = 1-smoothstep(.006,.105,gap);
                water += half3(.13,.27,.25)*edge*smoothstep(.38,.77,wave+ripple.y*.2);
                water += half3(.22,.51,.56)*gleam*_reflectionStrength;
                return half4(CavernAir(water,i.world),saturate(_Opacity + rim*.22));
            }
            ENDHLSL
        }
    }
}
