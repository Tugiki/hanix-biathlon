using UnityEngine;
using static UnityEngine.Mathf;
public partial class Volt {
 AudioClip blast,clutch;
 AudioSource music;
 int scoreId=-1;
 void Score(){
 if(mode==4){music.Pause();return;}
 if(mode!=2&&mode!=1){music.Stop();return;}
 if(scoreId!=stage){
 music.Stop();scoreId=stage;var old=music.clip;
 music.clip=Resources.Load<AudioClip>("Grid"+stage);
 if(old&&old!=audition.clip)Resources.UnloadAsset(old);}
 if(!music.isPlaying){music.UnPause();if(!music.isPlaying)music.Play();}
 music.volume=Gain(Bus.Music)*(mode==1?(chapter==0&&t>3?.035f:.29f):clock<0?.22f:.49f);
 }
 AudioClip Impact(int kind){
 const int hz=32000;
 bool deep=kind==1;
 int n=(int)(hz*(deep?2.35f:kind==0?.86f:.21f));
 var data=new float[n];var rng=new System.Random(832+kind);
 float low=0,mid=0,slow=0;
 for(int i=0;i<n;i++){
 float time=i/(float)hz,noise=(float)rng.NextDouble()*2-1;
 low+=.032f*(noise-low);slow+=.009f*(low-slow);mid+=.29f*(noise-mid);
 float pressure=Sin(time*(deep?242:460)+6*(1-Exp(-73*time)));
 float a=deep?pressure*.64f*Exp(-5*time)+(low*3+slow*4)*Exp(-2.7f*time)+mid*Exp(-11*time):
 pressure*.52f*Exp(-28*time)+mid*Exp(-12*time)+.17f*(Sin(1991*time)+Sin(4227*time)+Sin(7902*time))*Exp(-13*time);
 a+=noise*.44f*Exp(-96*time);
 data[i]=a;}
 for(int j=0;j<(deep?25:9);j++){
 int start=rng.Next(760,n*3/4);float rate=rng.Next(1800,14300)/(float)hz;
 for(int i=start;i<n&&i<start+4000;i++){
 float dt=(i-start)/(float)hz;
 data[i]+=.17f*Sin((i-start)*rate)*Exp(-dt*55)*(1-start/(float)n);}}
 for(int i=0;i<n;i++)data[i]=(float)System.Math.Tanh(data[i])*Clamp01(i/42f)*Clamp01((n-i)/900f);
 var clip=AudioClip.Create("Impact "+kind,n,1,hz,false);clip.SetData(data,0);return clip;
 }
}
