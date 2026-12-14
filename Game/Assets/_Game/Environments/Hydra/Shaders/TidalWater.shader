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
        _RuinReflection ("Reflected ruins", Range(0,1)) = .76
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            sampler2D _Bump, _LightMap;
            CBUFFER_START(UnityPerMaterial)
                float4 _PanUV01_UV02, _scaleUV01_UV02, _waterColorIn, _waterColorOut;
                float _SpeedScale, _FresnelPower, _reflectionStrength, _Opacity, _RuinReflection;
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
            // Trace visible opaque geometry only. Fade misses into the existing cavern sheen.
            half4 TraceRuins(float3 origin, float3 direction)
            {
                float3 start = TransformWorldToView(origin);
                float3 dir = TransformWorldToViewDir(direction);
                float previous = .03;
                UNITY_LOOP
                for(int j=1;j<=16;j++)
                {
                    float t = .08*j + .033*j*j;
                    float3 p = start + dir*t;
                    float4 clipPos = TransformWViewToHClip(p);
                    float2 uv = ComputeScreenPos(clipPos).xy / clipPos.w;
                    if(any(uv<=0) || any(uv>=1)) break;
                    float delta = -p.z - LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
                    if(delta>=0)
                    {
                        if(delta>1.3 || j==1) break;
                        float2 edge = min(uv,1-uv);
                        float fade = saturate(min(edge.x,edge.y)*16)*saturate((10-t)*.35);
                        half3 reflected = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture,sampler_CameraOpaqueTexture,uv,0).rgb;
                        return half4(reflected,fade*saturate(previous*4));
                    }
                    previous = t;
                }
                return 0;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float4 uv = i.uv.xyxy * _scaleUV01_UV02 + _Time.y * _SpeedScale * _PanUV01_UV02;
                half2 ripple = UnpackNormal(tex2D(_Bump,uv.xy)).xy + .52 * UnpackNormal(tex2D(_Bump,uv.zw)).xy;
                half3 n = normalize(half3(ripple.x*.42,1,ripple.y*.42));
                half3 v = normalize(_WorldSpaceCameraPos-i.world);
                half rim = pow(saturate(1-dot(n,v)),_FresnelPower);
                half3 light = tex2D(_LightMap,i.uv.zw + ripple*.006).rgb;
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                half gleam = pow(saturate(dot(reflect(-v,n), sun.direction)),145);
                half3 water = lerp(_waterColorIn.rgb,_waterColorOut.rgb,rim*_reflectionStrength);
                water *= (light*1.2 + .15) * half3(.55,.65,1.23);
                float glow = ShoreLight(i.world.xz + ripple*.58);
                water *= lerp(.45,1,sun.shadowAttenuation);
                half4 reflection = TraceRuins(i.world,reflect(-v,normalize(half3(.09*ripple.x,1,.09*ripple.y))));
                water = lerp(water,reflection.rgb*half3(.66,.87,.94),reflection.a*_RuinReflection*(.65+.35*rim));
                water += half3(.018,.73,.47) * glow * saturate(.72 + 1.15*ripple.x);
                // Fade broken foam into the shallow band where the floor meets the water.
                float depth = SampleSceneDepth(GetNormalizedScreenSpaceUV(i.pos));
                float gap = max(0,LinearEyeDepth(depth,_ZBufferParams)-i.pos.w);
                float bands = CausticBands(i.world.xz + ripple*.065);
                water += half3(.035,.16,.13)*bands*exp2(-gap*1.8)*(.15+glow);
                // Narrow luminous streaks extend toward the viewer beneath the wisps.
                float2 p = i.world.xz + ripple*.32;
                float2 axis = normalize(v.xz + .00001);
                float2 crossAxis = float2(-axis.y,axis.x);
                float3 dist = float3(dot(p-float2(-1.5,-6.6),crossAxis),
                                     dot(p-float2(-2.72,5.9),crossAxis),
                                     dot(p-float2(-7.3,1.4),crossAxis));
                water += half3(.04,.63,.36)*glow*dot(exp2(-dist*dist*32),float3(1,1,1));
                float wave = CaveNoise(i.world.xz*4.6+ripple*.5+_Time.y*.18);
                float edge = 1-smoothstep(.006,.105,gap);
                water += half3(.09,.21,.19)*edge*smoothstep(.38,.77,wave+ripple.y*.2);
                water += sun.color*half3(.24,.38,.43)*gleam*_reflectionStrength*sun.shadowAttenuation;
                return half4(CavernAir(water,i.world),saturate(_Opacity + rim*.22));
            }
            ENDHLSL
        }
    }
}
