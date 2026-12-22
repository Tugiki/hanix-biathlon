Shader "Volt/Studio"{
SubShader{Pass{
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Entry;
struct v2f{float4 p:SV_POSITION;float2 xz:TEXCOORD0;};
v2f vert(appdata_base v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.xz=v.vertex.xz*144;return o;}
float4 frag(v2f o):SV_Target{
 float2 p=o.xz;
 float d=length(p);
 float a=atan2(p.x,p.y);
 float3 aqua=float3(.12,.93,.86);
 float3 color=lerp(float3(.032,.049,.108),float3(.12,.19,.3),exp(-.043*d*d));
 float2 g=abs(frac(p*.5)-.5);
 color+=.032*saturate((.004-min(g.x,g.y))/max(.001,fwidth(p.x)));
 color+=aqua*(.17*exp(-4*abs(d-3.35))+.8*saturate((.031-abs(d-3.35))/max(.01,fwidth(d))))*smoothstep(.03,.07,abs(sin(3*a+.18)));
 color+=aqua*.37*saturate((.023-abs(d-3.56))/max(.01,fwidth(d)))*step(.7,frac(a*22.92));
 color+=float3(.19,.055,.31)*exp(-.06*dot(p-4,p-4));
 color*=.98-.49*exp(-.76*d*d);
 color+=aqua*.24*exp(-dot(p+float2(0,1.9),p+float2(0,1.9)));
 if(_Entry>.5){
 float pulse=.5+.5*cos(5*a-1.5*_Time.y);
 color+=aqua*.25*pulse*exp(-3.6*abs(d-3.35));
 color+=float3(.27,.09,.53)*exp(-1.6*abs(d-5.8));
 color+=float3(.21,.13,.56)*saturate((.065-abs(d-5.8))/max(.025,fwidth(d)));
 color+=float3(.2,.44,.6)*saturate((.05-abs(d-6.1))/max(.02,fwidth(d)))*step(.7,frac(a*37));
 float radial=abs(frac(a*52)-.5);
 color+=float3(.14,.32,.6)*smoothstep(6.5,8.,d)*exp(-d*.065)*saturate((.04-radial)/max(.025,fwidth(a*52)));
 float2 pos=o.p.xy/_ScreenParams.xy;
 color*=.28+.72*smoothstep(.21,.56,pos.x);
 }
 return float4(color,1);}
ENDCG
}}}


