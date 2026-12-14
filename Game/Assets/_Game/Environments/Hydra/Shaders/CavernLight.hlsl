#ifndef OATH_CAVERN_LIGHT
#define OATH_CAVERN_LIGHT
float CaveHash(float2 p)
{
    float3 q = frac(p.xyx * float3(.1031,.1030,.0973));
    q += dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float CaveNoise(float2 p)
{
    float2 g = floor(p);
    float2 f = frac(p);
    f = f*f*(3-2*f);
    return lerp(lerp(CaveHash(g),CaveHash(g+float2(1,0)),f.x),
                lerp(CaveHash(g+float2(0,1)),CaveHash(g+1),f.x),f.y);
}
// World-space pools of light keep the reflections anchored during camera moves.
float ShoreLight(float2 p)
{
    float2 a=p-float2(-1.5,-6.6);
    float2 b=p-float2(-2.72,5.9);
    float2 c=p-float2(-7.3,1.4);
    float t = _Time.y;
    float3 pulse = .96 + .09*sin(float3(2.4,3.2,2.7)*t) + .05*sin(float3(6,5,7)*t);
    return dot(float3(exp2(-dot(a,a)*.57),exp2(-dot(b,b)*.72),exp2(-dot(c,c)*.29)),pulse);
}
// Fold intersecting wave fronts into narrow moving bands of refracted light.
float CausticBands(float2 p)
{
    float t = _Time.y*.52;
    float2 q = p*4.1 + sin(p.yx*2.7+t) + .43*cos(p*5.2-t);
    float2 waves = sin(q + sin(q.yx+t) + float2(t,-t));
    float ridge = abs(waves.x+waves.y*.87);
    return 1-smoothstep(.02,.18+min(fwidth(ridge),.15),ridge);
}
half3 CavernAir(half3 color, float3 world)
{
    float d = distance(_WorldSpaceCameraPos,world);
    float fog = smoothstep(18,37,d);
    float2 p = world.xz*.32 + _Time.y*float2(.048,-.018);
    float cloud = CaveNoise(p) * .48 + CaveNoise(p*2.7 + _Time.y*.035)*.32
        + CaveNoise(p*7.5 - _Time.y*.10)*.20;
    float mist = smoothstep(.3,.85,cloud)*saturate(1-world.y*.68);
    float edge = smoothstep(4,7,length(world.xz))*smoothstep(10,21,d);
    color = lerp(color,half3(.008,.092,.096),fog*.7);
    return color + half3(.044,.145,.143)*edge*mist*(.24+.52*fog);
}
#endif
