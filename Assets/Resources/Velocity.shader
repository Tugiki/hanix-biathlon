Shader "Volt/Velocity"{
SubShader{Tags{"Queue"="Overlay"} Pass{
Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Meter, _Health;
struct odata{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
odata vert(appdata_base v){
 odata o;float2 xy=v.vertex.xy*float2(440,270);
 o.xy=xy;float2 uv=xy*2/min(_ScreenParams.y,_ScreenParams.x*.75)*min(1.,_ScreenParams.x/(_ScreenParams.y*1.44))*(_ScreenParams.y/720.);
 uv.x*=_ScreenParams.y/_ScreenParams.x;
 o.p=float4(uv.x,(uv.y-.192)*_ProjectionParams.x,0.5,1);return o;}
float4 frag(odata i):SV_Target{
 bool healthSide=i.xy.x<0;
 float3 hpColor=_Health>.5?float3(.29,1,.48):(_Health>.25?float3(1,.75,.17):float3(1,.22,.19));
 float2 icon=abs(i.xy-float2(-147,118));
 if(max(icon.x,icon.y)<14){
  float crossShape=max(max(icon.x,icon.y)-8.5,min(icon.x,icon.y)-2.65);
  return float4(lerp(float3(.018,.04,.084),hpColor,saturate(.5-crossShape)),.97*saturate(13.8-length(icon)));
 }
 float2 p=float2(abs(i.xy.x),i.xy.y);
 float angle=atan2(p.y,p.x);
 float u=angle/1.15+.5;
 clip(min(u,1-u));
 float dist=abs(length(p)-188);
 float filled=smoothstep(u-.004,u+.004,healthSide?_Health:_Meter);
 float ticks=smoothstep(.08,.19,abs(frac(u*32)-.5));
 float3 tone=healthSide?hpColor:lerp(float3(.2,1,.84),float3(1,.45,.13),smoothstep(.70,.78,u));
 float alpha=saturate(6-dist)*.8+.25*saturate(13-dist)*filled/13;
 float3 c=lerp(float3(.017,.037,.084),lerp(float3(.33,.4,.51),tone,filled),ticks*saturate(3.7-dist));
 return float4(c,alpha);}
ENDCG
}}}
