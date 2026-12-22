Shader "Volt/Aura" {
SubShader{Tags{"Queue"="Transparent"} Pass{
Cull Off ZWrite Off Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Tint;
struct outputData{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
outputData vert(appdata_base i){
 outputData o;o.p=UnityObjectToClipPos(i.vertex);o.uv=i.vertex.xy*2;return o;}
float4 frag(outputData o):SV_Target{
 float d=length(o.uv);float glow=pow(saturate(1-d),3)+.55*pow(saturate(1-abs(o.uv.y)*10),2)*saturate(1-d);
 return float4(_Tint.rgb*glow,1);}
ENDCG
}}}
