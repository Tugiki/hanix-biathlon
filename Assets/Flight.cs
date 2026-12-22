using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Volt {
 float yaw,upSpeed,rampAt,cutAt,cutSide,jumpDelay,steerRate;
 bool hasCut=>stage==1||stage==6||stage==10;
 bool hasRamp=>stage==0||stage==3||stage==7||stage==9||stage==13;
 void Features(){
 rampAt=length*(.34f+.08f*(stage%4));
 cutAt=-500;
 if(!hasCut)return;
 float peak=0;
 for(float s=length*.28f;s<length*.74f;s+=15){
 float diff=V.Dot((P(s-115)+P(s+115))*.5f-P(s),Q(s)*V.right);
 if(Abs(diff)>peak){peak=Abs(diff);cutAt=s;cutSide=Sign(diff);}
 }
 }
 float Extra(float s,float side){
 if(!hasCut||side!=cutSide)return 0;
 float u=(s-cutAt)/132;
 return 36*Max(0,1-u*u);}
 void Scenery(float s,float end,int side,int i,Quaternion q,Color accent){
 float w=Extra(s,side),w2=Extra(end,side);
 if(w+w2>0){
 V a=At(s,side*13),b=At(end,side*13),c=At(end,side*(13+w2)),d=At(s,side*(13+w));
 Quad(a,b,c,d,C("135565"));
 Quad(d+V.up*.05f,c+V.up*.05f,c-q*V.right*side*.46f+V.up*.05f,d-q*V.right*side*.46f+V.up*.05f,mint);
 if(i%2==0)Box(At(s,side*(13+w*.6f),.04f),new V(.6f,.06f,3),q,mint);
 }
 if(hasRamp&&side==1&&end>rampAt-15&&s<rampAt){
 float lo=Max(s,rampAt-15),hi=Min(end,rampAt);
 V A(float u,float x)=>At(u,x,(u-rampAt+15)*.12f+.05f);
 Quad(A(lo,3),A(hi,3),A(hi,10),A(lo,10),C("ff832f"));
 for(float x=3;x<11;x+=7)Quad(A(lo,x),A(hi,x),A(hi,x+.25f),A(lo,x+.25f),Color.white);
 }
 if(i%5==0&&w==0){
 Box(At(s,side*13.6f,1.7f),new V(.33f,1.4f,4),q,ink);
 for(int k=-1;k<=1;k++)Box(At(s,side*13.33f,1.74f)+q*V.forward*k,new V(.15f,.86f,.29f),q*Quaternion.Euler(-26,0,0),accent);}
 }
 void Fly(float dt,float steer){
 float rate=turn(p.car)*6.7f;
 steerRate=MoveTowards(steerRate,steer*rate,dt*rate*(steer==0?18:9));
 yaw+=steerRate*dt;
 bank=Lerp(bank,steerRate/rate,1-Exp(-dt*9));
 // Project the freely driven world position onto the track for timing and barriers only.
 V worldPos=At(me.s,me.x)+Quaternion.Euler(0,yaw,0)*V.forward*(me.v*dt);
 float old=me.s;
 for(int k=0;k<3;k++){
 V f=Q(me.s)*V.forward;
 float delta=V.Dot(worldPos-P(me.s),f);
 float derivative=V.Dot(At(me.s+1,me.x)-At(me.s-1,me.x),f)*.5f;
 me.s=Clamp(me.s+delta/Max(.5f,derivative),Max(-49,old-14),old+14);}
 me.x=V.Dot(worldPos-P(me.s),Q(me.s)*V.right);
 float limit=11.65f+Extra(me.s,Sign(me.x));
 if(Abs(me.x)>limit){Hit(me,Clamp(RoundToInt(6+me.v*.18f),7,24),false,.19f);if(me.hp==0)return;me.x=Sign(me.x)*limit;me.v=Min(me.v,top(p.car)*.76f);}
 if(hasCut&&Abs(me.x)>15&&Abs(me.s-cutAt)<8&&Abs(old-cutAt)>=8){Notice("Kestirme");Sound(6);}
 jumpDelay-=dt;
 if(lift<=0&&jumpDelay<=0&&!test&&((pressed&64)!=0||Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.RightShift))){upSpeed=6.7f;jumpDelay=.78f;Sound(4);}
 float floor=0;
 if(hasRamp&&me.x>=3&&me.x<=10){
 if(me.s>=rampAt-15&&me.s<rampAt)floor=(me.s-rampAt+15)*.12f;
 if(old<rampAt&&me.s>=rampAt){upSpeed=11;lift=1.8f;Sound(4);Notice("Rampa");}}
 if(lift>floor||upSpeed>0){upSpeed-=dt*25;lift+=dt*upSpeed;if(lift<=floor){if(upSpeed< -4)Sound(5);upSpeed=0;lift=floor;}}
 else lift=floor;
 }
 float Bot(){
 if(clock<.36f)return 0;
 float look=Max(20,me.v*.4f);
 V target=P(me.s+look)-At(me.s,me.x);
 return Clamp((DeltaAngle(yaw,Quaternion.LookRotation(target).eulerAngles.y)-steerRate*.045f)/15,-1,1);}
 Mesh fire;
 Material plume,plumeBoost;
 void Jets(Rider r){
 if(!fire){
 plume=new Material(Resources.Load<Shader>("Plume"));plumeBoost=new Material(plume);plumeBoost.SetFloat("_Boost",1);
 foreach(V dir in new[]{V.right,V.up}){
 V off=dir*.46f;
 Quad(-off,off,off-V.forward,-off-V.forward,Color.white);}
 fire=Bake();}
 r.jet=new GameObject("Afterburners").transform;r.jet.SetParent(r.tr,false);
 for(int j=0;j<2;j++){Transform a=Obj(fire,r.jet);a.GetComponent<Renderer>().sharedMaterial=plume;a.localPosition=new V(mounts[r.id][j],.57f,-2.17f);}
 }
 void Thrust(Rider r){
 r.jet.gameObject.SetActive(true);
 foreach(Transform a in r.jet){
 a.localPosition=new V(mounts[r.id][a.GetSiblingIndex()],.57f,-2.17f);
 bool nitro=r.burn>0;
 float power=.54f+Min(1,r.v/75)*1.42f+(nitro?1.22f:0);
 a.GetComponent<Renderer>().sharedMaterial=nitro?plumeBoost:plume;
 float pulse=Sin(Time.time*55+r.id+Sign(a.localPosition.x));a.localScale=new V(1+.09f*pulse,1+.06f*pulse,power*(1+.092f*pulse));}}
 void Laser(Rider r,V target){
 int type=r.id%5,count=1+type%3;
 Color color=Color.HSVToRGB(Repeat(.52f+type*.219f,1),.84f,1);
 for(int j=0;j<count;j++){
 V start=r.tr.TransformPoint(mounts[r.id].z+(j-(count-1)*.5f)*.21f,1.36f,mounts[r.id].w+.85f);
 V dir=(target-start).normalized;
 var bolt=Block(start,new V(.07f+type*.015f,.093f,.77f+.18f*type),color);
 bolt.rotation=Quaternion.LookRotation(dir);
 if(type==3||type==4)Block(V.zero,new V(2.7f,.54f,.48f),Color.white,bolt);
 fx.Add(new FX{tr=bolt,bolt=true,life=Max(.055f,V.Distance(start,target)/210),velocity=dir*210});}
 Gun(r.id,r!=me);}

 AudioSource wind,crowd,ambient;
 AudioClip[] sounds=new AudioClip[18];
 AudioSource Bed(AudioClip clip){
 var source=gameObject.AddComponent<AudioSource>();source.clip=clip;source.loop=true;source.volume=0;source.Play();return source;}
 // Sixteen seconds of overlapping notes. Tails wrap back onto the start of the loop.
 AudioClip Landscape(int id){
 const int hz=16000,n=16*hz;
 float[] data=new float[n];
 int root=new[]{50,53,45,55,48,51}[id-12];
 int[,] chord={{0,7,14,16},{-3,4,9,12},{-5,2,7,11},{-7,0,4,9}};
 void Voice(float start,float duration,int note,float gain,bool bell){
 float frequency=440*Pow(2,(note-69)/12f);
 double step=2*System.Math.PI*frequency/hz,cs=System.Math.Cos(step),sn=System.Math.Sin(step),x=1,y=0;
 int count=(int)(duration*hz),offset=RoundToInt(start*hz);
 for(int j=0;j<count;j++){
 float u=(float)j/count;
 float fade=bell?Min(1,u*29)*Exp(-4.8f*u)*(1-u):16*u*u*(1-u)*(1-u);
 data[(j+offset)%n]+=gain*fade*(float)(y*(1+(bell?.31:.09)*x));
 double next=x*cs-y*sn;y=x*sn+y*cs;x=next;
 }}
 for(int k=0;k<4;k++){
 for(int v=0;v<4;v++)Voice(k*4+v*.09f,6.2f,root+chord[k,v],v==0?.087f:.049f,false);
 Voice(4*k+.52f,3.9f,root+12+chord[k,2+(id+k)%2],.086f,true);
 Voice(4*k+2.32f,3.1f,root+12+chord[k,1],.048f,true);
 Voice(4*k+2.71f,3.2f,root+12+chord[k,1],.019f,true);
 }
 var bed=AudioClip.Create("Atmosphere "+id,n,1,hz,false);bed.SetData(data,0);return bed;}
 AudioClip Synth(int id){
 if(id>=12)return Landscape(id);
 bool loop=id>=10;int n=loop?88200:id==7?33075:9000;
 var clip=AudioClip.Create("Volt "+id,n,1,22050,false);var samples=new float[n];
 var rng=new System.Random(41+id);float bass=0,mid=0,last=0,soft=0;
 float[] notes={750,440,880,300,210,65,640,392,145,900};
 for(int i=0;i<n;i++){
 float t=i/22050f,k=t*2*PI,noise=(float)rng.NextDouble()*2-1;
 bass+=.024f*(noise-bass);mid+=.32f*(noise-mid);
 soft+=.055f*(bass-soft);
 float value;
 if(loop){
 float surf=.66f+.3f*Sin(k*.5f);
 if(id==10)value=soft*1.1f+.32f*bass;
 else{
 float chant=0;
 for(int j=0;j<12;j++)chant+=Sin(k*(260+19*j)+Sin(k*(3+j*.5f))*6+Sin(k*.75f)*18);
 value=(bass*.33f+chant*.036f+Sin(1220*k+8*Sin(5*k))*Pow(Max(0,Sin(k*.5f)),18)*.085f)*surf;}
 }else{
 float freq=notes[id],u=t;
 if(id==7){int step=Min(3,(int)(t*5));u=t-step*.2f;freq=step==0?392:step==1?494:step==2?587:784;}
 float phase=2*PI*u*freq*(1+(id==4||id==6?u*2:id==5?-u:0));
 value=(.36f*Sin(phase)+.12f*Sin(phase*2)+(id==5?mid*.9f:0))*Exp(-u*(id==0?38:id==7?5:10))*Min(1,u*340);}
 last=Lerp(last,value,.85f);samples[i]=Clamp(last,-1,1)*Min(1,Min(i,n-i)/100f);}
 clip.SetData(samples,0);return clip;}
 void Sound(int id,Bus? group=null){
 Bus bus=group??(id==0?Bus.Menu:id==4?Bus.Jump:id==5?Bus.Land:id==6?Bus.Nitro:id==9?Bus.Shield:Bus.Countdown);
 Effect(bus,sounds[id]);}
 void InitSound(){for(int i=0;i<sounds.Length;i++)sounds[i]=Synth(i);wind=Bed(sounds[10]);crowd=Bed(sounds[11]);ambient=Bed(sounds[12]);}
 void Mix(){
 float strength=mode==2?1:mode==1?.68f:mode==3?.46f:0;
 float speed=Clamp01(me.v/95);
 wind.volume=Gain(Bus.Wind)*strength*speed*.5f;wind.pitch=.72f+speed*.5f;
 float env=options?0:mode==5?.76f:mode==0?.38f:strength*.72f;
 ambient.volume=MoveTowards(ambient.volume,Gain(Bus.Environment)*env,Time.unscaledDeltaTime*1.8f);
 float near=laps?1-Clamp01((Abs(Repeat(me.s+length/2,length)-length/2)-95)/120):1-Clamp01(Min(Abs(me.s),Abs(me.s-length))/170);
 crowd.volume=Gain(Bus.Audience)*strength*(.055f+near*.64f);}
}












