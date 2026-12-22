Shader "Volt/Dome"{
SubShader{Tags{"Queue"="Background"}Pass{
Cull Off ZWrite Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Sky,_Zenith,_SunVector,_SunTint;
float _Night;
struct odata{float4 p:SV_POSITION;float3 dir:TEXCOORD0;};
odata vert(appdata_base v){odata o;o.dir=v.vertex.xyz;o.p=UnityWorldToClipPos(_WorldSpaceCameraPos+v.vertex.xyz*400);return o;}
float4 frag(odata i):SV_Target{
 float3 d=normalize(i.dir);float h=saturate(d.y);
 float3 c=lerp(_Sky.rgb,_Zenith.rgb,pow(h,.55));
 float sun=max(0,dot(d,_SunVector.xyz));
 c+=lerp(_SunTint.rgb,float3(.62,.85,1),_Night)*(.46*pow(sun,15)+.38*pow(sun,160)+smoothstep(.9983,.9986,sun));
 float2 cell=d.xz/(h+.17)*103;
 float hash=frac(sin(dot(floor(cell),float2(12.9898,78.233)))*43758.54);
 c+=_Night*step(.983,hash)*saturate(1-length(frac(cell)-.5)*6)*smoothstep(.04,.4,h);
 return float4(c,1);}
ENDCG
}}}
