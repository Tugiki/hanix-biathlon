Shader "Volt/Insignia"{
SubShader{Tags{"Queue"="Overlay"} Pass{
Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct blit{float4 pos:SV_POSITION;float4 color:COLOR;float2 coord:TEXCOORD0;};
blit vert(appdata_full v){
 blit o;o.coord=v.vertex.xy;
 o.pos=float4(v.vertex.x/640-1,(1-v.vertex.y/360)*_ProjectionParams.x,.5,1);
 o.color=v.color;return o;}
float4 frag(blit i):SV_Target{
 float2 p=i.coord;
 float4 c=i.color;
 float glint=abs(frac(_Time.y*.155-p.x*.00087-p.y*.00035)-.5);
 c.rgb+=.2*exp(-glint*38)*c.g;
 if(p.y<320)c.rgb*=.84+.16*saturate((320-p.y)/96);
 return c;}
ENDCG
}}}
