using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Volt {
 readonly float[] gearLimit={0,.236f,.412f,.576f,.729f,.868f,1};
 void Rev(Rider r,float dt,float demoTime=-1){
 float fraction=r.v/top(r.id);
 int previous=r.gear;
 if(r.gear<5&&fraction>=gearLimit[r.gear+1])r.gear++;
 else if(r.gear>0&&fraction<gearLimit[r.gear]-.044f)r.gear--;
 if(r.gear!=previous){r.shift=.139f;if(r==me&&!test&&mode==2)Effect(Bus.Jet,clutch,.34f);}
 float progress=InverseLerp(gearLimit[r.gear],gearLimit[r.gear+1],fraction);
 float tone=Lerp(r.gear==0?.68f:1.33f+.049f*r.gear,2.03f+.074f*r.gear,progress);
 float phase=(demoTime<0?clock:demoTime)+r.id*.45f;
 float ripple=SmoothStep(0,1,InverseLerp(.93f,1,fraction));
 float load=PerlinNoise(phase*.76f,8.23f+r.id)-.5f;
 float flutter=Sin(phase*8.5f+Sin(phase*2.26f)*1.8f);
 tone+=.028f*flutter*progress-.09f*Sin(PI*r.shift/.139f);tone+=ripple*(.13f*load+.046f*flutter+.023f*Sin(phase*15.7f)+.035f*Sin(phase*3.81f));
 tone+=.35f*Clamp01((fraction-1)/.35f);
 r.shift=Max(0,r.shift-dt);
 r.rev=Lerp(r.rev,tone,1-Exp(-dt*(r.shift>0?25:15)));
 r.level=(1-.36f*Sin(PI*r.shift/.139f))*(1+ripple*(.11f*flutter+.24f*load));
 }
 AudioClip revDemo;int demoCar=-1;
 AudioClip RevDemo(int id=0){
 if(revDemo&&demoCar==id)return revDemo;
 if(revDemo)Destroy(revDemo);demoCar=id;
 var drive=EngineFor(id);int hz=drive.frequency,step=hz/50;
 var src=new float[drive.samples];drive.GetData(src,0);
 var data=new float[hz*18];var r=new Rider{id=id};float phase=0;
 for(int i=0;i<data.Length;i+=step){
 float elapsed=(float)i/hz,old=r.rev,level=r.level;
 r.v=Min(top(id),Max(0,elapsed-.25f)*Acceleration);
 Rev(r,1f/50,elapsed);
 for(int j=0;j<step;j++){
 float u=(float)j/step;
 int k=(int)phase;
 data[i+j]=Lerp(src[k],src[(k+1)%src.Length],phase-k)*Lerp(level,r.level,u)*Clamp01((data.Length-i-j)/11025f);
 phase+=Lerp(old,r.rev,u);if(phase>=src.Length)phase-=src.Length;}}
 revDemo=AudioClip.Create("Gear preview",data.Length,1,hz,false);revDemo.SetData(data,0);return revDemo;}
 void ExportRevDemo(){
 var clip=RevDemo();var data=new float[clip.samples];clip.GetData(data,0);
 using(var w=new BinaryWriter(File.Create(Path.Combine(Application.temporaryCachePath,"Engine.wav")))){
 w.Write(0x46464952);w.Write(36+2*data.Length);w.Write(0x45564157);w.Write(0x20746D66);
 w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(clip.frequency);w.Write(clip.frequency*2);
 w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(data.Length*2);
 foreach(float value in data)w.Write((short)(32767*Clamp(value,-1,1)));}}
 Mesh[] pickupMesh=new Mesh[5];
 Material pickupPaint,signPaint;
 Mesh ringMesh;
 Transform[] pointers=new Transform[7];
 MaterialPropertyBlock[] signs=new MaterialPropertyBlock[7];
 float[] occupied=new float[7];
 int indicators;
 void Instruments(){
 using(var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Pickups").bytes))){
 for(int i=0;i<5;i++){
 int n=stream.ReadInt32();var verts=new V[n];var colors=new Color[n];var indices=new int[n];
 for(int j=0;j<n;j++){
 verts[j]=new V(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
 colors[j]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),255);indices[j]=j;}
 pickupMesh[i]=MeshOf(verts,colors,indices);}}
 pickupPaint=new Material(paint);pickupPaint.SetFloat("_Vehicle",1.24f);
 for(int i=0;i<36;i++){
 if(i%9==8)continue;
 V Ring(float r,int j)=>new V(Cos(j*PI/18)*r,0,Sin(j*PI/18)*r);
 Quad(Ring(.94f,i),Ring(1.08f,i),Ring(1.08f,i+1),Ring(.94f,i+1),Color.white);}
 ringMesh=Bake();
 signPaint=new Material(Resources.Load<Shader>("RearAlert"));
 for(int i=0;i<pointers.Length;i++){
 var tr=pointers[i]=Obj(glowMesh,cam.transform);
 tr.localPosition=V.forward;tr.GetComponent<Renderer>().sharedMaterial=signPaint;
 signs[i]=new MaterialPropertyBlock();tr.gameObject.SetActive(false);}
 }
 void PutItem(Item a){
 if(a.tr)Destroy(a.tr.gameObject);
 a.tr=Obj(ringMesh);a.tr.name=gifts[a.kind];a.tr.SetPositionAndRotation(At(a.s,a.x,.083f),Q(a.s));
 var mp=new MaterialPropertyBlock();mp.SetColor("_Tint",colors[a.kind]);a.tr.GetComponent<Renderer>().SetPropertyBlock(mp);
 a.model=Obj(pickupMesh[a.kind],a.tr);a.model.GetComponent<Renderer>().sharedMaterial=pickupPaint;
 AnimatePickup(a);}
 void AnimatePickup(Item a){
 float phase=clock*2.9f+a.s;
 a.model.localPosition=V.up*(1.43f+.108f*Sin(phase));
 a.model.localRotation=Quaternion.Euler(0,16*Sin(phase*.67f),a.kind==1?-13:0);
 }
 void RearView(){
 indicators=0;
 if(mode==2&&clock>0&&me.hp>0){
 V rear=cam.WorldToViewportPoint(me.tr.TransformPoint(0,.54f,-2.1f));
 float aspect=cam.aspect;
 for(int i=1;i<8;i++){
 var r=racers[i];float back=me.s-r.s;
 if(laps)back=Repeat(back+length*.5f,length)-length*.5f;
 if(r.hp==0||back<.2f||back>38||r.finish>0)continue;
 float dx=r.x-me.x;
 float range=Sqrt(back*back+dx*dx);
 if(range>36||(range>17&&r.v<me.v+.2f))continue;
 float urgency=1-InverseLerp(5,36,range);
 float bearing=Clamp(Atan2(dx,Max(2,back*.65f)),-1.28f,1.28f);
 float x=Clamp(rear.x+Clamp(dx*.021f,-.191f,.191f)/aspect,.14f,.86f);
 float y=Clamp(rear.y-.047f+.045f*Abs(Sin(bearing)),.278f,.59f);
 for(int k=0;k<indicators;k++)if(Abs(occupied[k]-x)<.052f/aspect)y+=.052f;
 occupied[indicators]=x;
 var tr=pointers[indicators];var mp=signs[indicators++];
 tr.gameObject.SetActive(true);
 mp.SetVector("_Alert",new Vector4(x,y,bearing,urgency));
 tr.GetComponent<Renderer>().SetPropertyBlock(mp);}
 }
 for(int i=indicators;i<7;i++)pointers[i].gameObject.SetActive(false);}
}




