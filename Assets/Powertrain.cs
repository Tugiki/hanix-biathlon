using UnityEngine;
using static UnityEngine.Mathf;
public partial class Volt{
 readonly AudioClip[] engines=new AudioClip[4];
 AudioClip EngineFor(int id){
 int variant=id%engines.Length;
 if(engines[variant])return engines[variant];
 const int hz=22050,n=hz*12;
 float[] data=new float[n];
 int root=new[]{64,72,59,68}[variant];
 float[] amplitudes={.072f,.172f,.059f,.094f,.026f,.052f,.019f,.025f,.016f,.012f,.005f,.012f};
 // Harmonics of an uneven firing cycle, with a slightly detuned second bank.
 for(int h=1;h<=amplitudes.Length;h++){
 float amplitude=amplitudes[h-1]*(h%4==variant?1.16f:1);
 for(int bank=0;bank<2;bank++){
 double step=2*System.Math.PI*(root*6*h+bank*(2+h%5))/n;
 double cs=System.Math.Cos(step),sn=System.Math.Sin(step),x=System.Math.Cos(h*.81+variant),y=System.Math.Sin(h*.81+variant);
 float weight=bank==0?.82f:.18f;
 for(int j=0;j<n;j++){
 data[j]+=(float)y*amplitude*weight;
 double nx=x*cs-y*sn;y=x*sn+y*cs;x=nx;
 }
 }}
 var rng=new System.Random(412+variant);float air=0,soft=0;
 for(int j=0;j<n;j++){
 float t=2*PI*j/n;
 air+=.18f*((float)rng.NextDouble()*2-1-air);soft+=.05f*(air-soft);
 float envelope=1+.061f*Sin(7*t+variant)+.028f*Sin(19*t);
 float turbulence=(air-soft)*.045f*Clamp01(Min(j,n-j)/900f);
 data[j]=envelope*data[j]+.022f*Sin(6*root*t*5+.9f*Sin(31*t))+.013f*Sin(6*root*t*9+.5f*Sin(17*t))+turbulence+.013f*Sin(6*root*t*11+.52f*Sin(27*t));
 }
 var clip=AudioClip.Create("Pulse drive "+variant,n,1,hz,false);clip.SetData(data,0);engines[variant]=clip;return clip;}
 void MotorForRace(){
 if(motor.clip!=EngineFor(me.id)){motor.clip=EngineFor(me.id);motor.Play();}}
}
