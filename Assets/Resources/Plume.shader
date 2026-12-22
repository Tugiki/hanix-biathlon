Shader "Volt/Plume"{
SubShader{Tags{"Queue"="Transparent+4"} Pass{
Cull Off ZWrite Off Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Boost;
struct v2f{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
v2f vert(appdata_base v){
 v2f o;float z=-v.vertex.z;
 float t=_Time.y*40+unity_ObjectToWorld._m03;
 v.vertex.x+=.024*sin(z*14-t)*z;
 v.vertex.y+=.03*sin(z*19-t*1.2)*z;
 o.p=UnityObjectToClipPos(v.vertex);o.uv=float2(v.vertex.x+v.vertex.y,z);return o;}
float4 frag(v2f o):SV_Target{
 float z=o.uv.y,w=abs(o.uv.x);
 float wave=.5+.5*sin(z*36-_Time.y*17);
 float r=w/(.235*pow(max(.005,1-z),.82)*(.78+wave*.38));
 float3 c=lerp(float3(.025,.22,1),float3(.56,.055,1),_Boost);
 c=lerp(c,float3(.05,.89,1),saturate(1.15-z-r));
 c+=float3(.9,.92,1)*saturate(1-2.8*r)*saturate(1.55-2*z+wave*.66);
 c+=float3(.31,.75,1)*pow(wave,5)*saturate(1-r*2)*(1-z);float glow=.092*pow(saturate(1-w/.47),2);
 float edge=saturate(1-r)*.63+glow;
 return float4(c*edge*saturate(2-2*z),1);}
ENDCG
}}}
