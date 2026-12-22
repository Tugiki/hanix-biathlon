Shader "Grid/Track" {
SubShader { Pass {
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Tint, _Sky;
struct vout { float4 pos:SV_POSITION; float4 col:COLOR; };
vout vert(appdata_full v){
 vout o; o.pos=UnityObjectToClipPos(v.vertex);
 float3 n=UnityObjectToWorldNormal(v.normal);
 float light=.69+.44*max(0,dot(n,normalize(float3(.4,.8,-.35))));
 float3 col=v.color.rgb*_Tint.rgb*light;
 o.col=float4(lerp(col,_Sky.rgb,smoothstep(75.,410.,o.pos.w)),1);
 return o;
}
fixed4 frag(vout i):SV_Target{return i.col;}
ENDCG
} } }
