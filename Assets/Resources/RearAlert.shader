Shader "Volt/RearAlert"{
SubShader{Tags{"Queue"="Overlay+5"} Pass{
Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Alert;
struct v2f {float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
v2f vert(appdata_base v){
 v2f o;o.uv=v.vertex.xy*2;
 float s=sin(_Alert.z),c=cos(_Alert.z);
 float2 d=float2(c*o.uv.x-s*o.uv.y,s*o.uv.x+c*o.uv.y);
 float2 pos=(_Alert.xy*2-1)+d*float2(_ScreenParams.y/_ScreenParams.x,1)*(.059+.019*_Alert.w);
 o.p=float4(pos.x,pos.y*_ProjectionParams.x,.5,1);
 return o;
}
float4 frag(v2f i):SV_Target{
 float2 p=i.uv;
 float x=abs(p.x);
 float d=max(max(.86*x-.67-p.y,p.y-.63*x+.15),x-.76);
 float3 fg=lerp(float3(1,.86,.2),float3(1,.12,.04),_Alert.w);
 float3 col=lerp(float3(.025,.035,.07),fg,saturate(.5-d*19));
 col+=float3(.46,.37,.19)*saturate(1-abs(p.y+.54-x*.86)*14);
 float mark=max(abs(p.y-.56*x-.21)-.067,x-.43);
 col=lerp(col,fg,saturate(.5-mark*19));
 return float4(col,saturate(.5-(min(d,mark)-.10)*16));
}
ENDCG
}}}
