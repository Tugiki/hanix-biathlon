Shader "Volt/Illuminated" {
SubShader {Pass{
Cull Off
CGPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Tint,_Sky,_SunTint,_Fill,_SunVector,_Lamps[12],_Flyers[8];
float _Night,_Vehicle;
struct v2f{float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float3 col:TEXCOORD2;};
v2f vert(appdata_full v){
 v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;
 o.n=UnityObjectToWorldNormal(v.normal);o.col=v.color.rgb*_Tint.rgb;return o;}
float4 frag(v2f i):SV_Target {
 float3 v=_WorldSpaceCameraPos-i.wp;
 float dist=length(v);v/=max(.001,dist);
 float3 n=normalize(i.n);n*=dot(v,n)<0?-1:1;
 float3 l=_SunVector.xyz;
 float3 c=i.col;
 float3 light=_Fill.rgb*(.73+.27*n.y)+_SunTint.rgb*saturate(dot(n,l));
 float3 spec=_SunTint.rgb*pow(saturate(dot(n,normalize(l+v))),36)*.28;
 float hi=max(max(c.r,c.g),c.b);
 float low=min(min(c.r,c.g),c.b);
 float neon=smoothstep(.76,.99,hi)*saturate((hi-low)*2+low*.6);
 float3 col=c*(light+.2*_Vehicle)+spec;
 if(i.wp.y>995)col=c*(float3(.77,.82,.93)+.54*saturate(dot(n,normalize(float3(.48,.91,.24)))))+spec;
 float fres=pow(1-saturate(dot(n,v)),3);
 col+=_Vehicle*fres*float3(.19,.32,.48);
 col+=c*neon*(.09+.67*_Night)*(1-.58*_Vehicle);
 if(dist<180&&i.wp.y<995){
 float3 shine=0;
 [unroll]for(int j=0;j<12;j++){
 float3 delta=_Lamps[j].xyz-i.wp;
 float r2=dot(delta,delta);float fall=pow(saturate(1-r2/605),2);
 float3 dir=delta*rsqrt(r2+.001);
 float3 tint=lerp(float3(.43,.72,1),float3(1,.62,.38),_Lamps[j].w);
 shine+=tint*fall*(saturate(dot(dir,n))*(c+.055)+.38*pow(saturate(dot(normalize(dir+v),n)),32));
 }
 col+=shine*(.32+_Night*1.76);
 if(i.wp.y<.17){
 [unroll]for(int k=0;k<8;k++){
 float2 d=i.wp.xz-_Flyers[k].xz;
 float r=dot(d,d);
 col*=1-.47*saturate(1-r*.12);
 col+=float3(.04,.26,.54)*pow(saturate(1-r*.053),3)*(.35+_Night);
 float2 back=d+_Flyers[k].yw*3;
 col+=float3(.45,.014,.02)*pow(saturate(1-dot(back,back)*.12),3)*(.35+_Night);
 }
 }
 }
 col=lerp(col,1-.26*exp(-max(col-.74,0)*3.85),step(.74,col));return float4(lerp(col,_Sky.rgb,smoothstep(42.,335.,dist)),1);
}
ENDCG
}}}


