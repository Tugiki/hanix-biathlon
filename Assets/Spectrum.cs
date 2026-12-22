using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Volt{
 const int Count=32; 
 Vector4[] mounts=new Vector4[Count],bulbs=new Vector4[12],fleet=new Vector4[8];
 Transform heavens;
 Material dome,aura,paint;
 Mesh glowMesh;
 float pace;
 int Day=>stage%3;
 string DayName=>Day==2?"Akşam":"Gece";
 int Price(int id)=>450+480*id;
 int Victory(){
 int n=1;
 while(n<Count&&p.lv[n]>0)n++;
 int next=p.car+1;
 while(next<Count&&p.lv[next]>0)next++;
 if(next==Count)next=n;
 return Max(1250+stage*145,next<Count?Price(next):0);}
 void InitLight(){
 dome=new Material(Resources.Load<Shader>("Dome"));aura=new Material(Resources.Load<Shader>("Aura"));
 paint=new Material(mat);paint.SetFloat("_Vehicle",1);
 Quad(new V(-.5f,-.5f,0),new V(.5f,-.5f,0),new V(.5f,.5f,0),new V(-.5f,.5f,0),Color.white);glowMesh=Bake();
 }
 Transform meter,studio;
 Material gauge,showroom;
 void Sky(){
 if(!gauge){gauge=new Material(Resources.Load<Shader>("Velocity"));showroom=new Material(Resources.Load<Shader>("Studio"));}
 meter=Obj(glowMesh);meter.GetComponent<Renderer>().sharedMaterial=gauge;
 studio=Obj(cube);studio.GetComponent<Renderer>().sharedMaterial=showroom;studio.position=new V(0,999.9f,0);studio.localScale=new V(144,.2f,144);
 Color horizon=C(Day==0?"33406c":Day==1?"302d61":"ff915e");
 if(stage==4)horizon=C("084062");
 Shader.SetGlobalColor("_Sky",horizon);
 Shader.SetGlobalColor("_Zenith",C(Day==0?"060921":Day==1?"080a26":"422764"));
 Shader.SetGlobalColor("_Fill",C(Day==0?"7982b7":Day==1?"8488c3":"b49ac0"));
 Shader.SetGlobalColor("_SunTint",C(Day==0?"273255":Day==1?"342a66":"ff9148"));
 Shader.SetGlobalVector("_SunVector",new V(-.34f,Day==0?.38f:Day==1?.29f:.16f,.92f).normalized);
 Shader.SetGlobalFloat("_Night",Day==2?.53f:1);
 var skyMesh=Obj(cube);skyMesh.localScale=V.one*540;
 skyMesh.GetComponent<Renderer>().sharedMaterial=dome;heavens=skyMesh;cam.backgroundColor=horizon;
 }
 void Tail(Rider r){
 r.tr.GetComponent<Renderer>().sharedMaterial=paint;
 for(int j=0;j<2;j++){
 var lamp=r.lamps[j]=Block(V.zero,new V(.43f,.094f,.12f),C("ff1437"),r.tr);
 var g=Obj(glowMesh,r.tr);g.GetComponent<Renderer>().sharedMaterial=aura;
 var props=new MaterialPropertyBlock();props.SetColor("_Tint",new Color(1,.036f,.085f));g.GetComponent<Renderer>().SetPropertyBlock(props);
 g.localScale=new V(1.45f,.86f,1);r.glow[j]=g;
 }
 if(r!=me){
 r.engine=r.tr.gameObject.AddComponent<AudioSource>();r.engine.clip=EngineFor(r.id);r.engine.loop=true;
 r.engine.volume=0;r.engine.spatialBlend=.88f;r.engine.minDistance=5;r.engine.maxDistance=88;r.engine.dopplerLevel=0;
 r.engine.Play();}
 }
 void Lighting(){
 if(me==null)return;
 RearView();
 meter.gameObject.SetActive(mode==2&&me.hp>0);meter.position=cam.transform.position+cam.transform.forward;
 gauge.SetFloat("_Meter",Clamp01(me.v/(top(me.id)*1.35f)));
 gauge.SetFloat("_Health",Clamp01((float)me.hp/FullHealth));
 studio.gameObject.SetActive(mode==0||mode==TitleMode);
 insignia.gameObject.SetActive(mode==TitleMode&&!options);showroom.SetFloat("_Entry",mode==TitleMode?1f:0f);
 heavens.position=cam.transform.position;float pitch=length/1200*8;
 int start=RoundToInt(me.s/pitch)-1;
 for(int i=0;i<12;i++){
 float s=(start+i/2)*pitch;int side=i%2==0?-1:1;
 V b=At(s,side*(14+Extra(s,side)),6);
 bulbs[i]=new Vector4(b.x,b.y,b.z,i%2);}
 Shader.SetGlobalVectorArray("_Lamps",bulbs);
 for(int i=0;i<8;i++){
 var r=racers[i];V pos=r.tr.position,f=r.tr.forward;
 fleet[i]=r.tr.gameObject.activeSelf?new Vector4(pos.x,f.x,pos.z,f.z):new Vector4(-5000,0,-5000,0);
 if(i>0&&r.tr.gameObject.activeSelf){
 if(!r.engine.isPlaying)r.engine.Play();
 float dist=(pos-me.tr.position).magnitude;
 r.engine.volume=(mode==2||mode==1)?.35f*Gain(Bus.Rival)*r.level*Clamp01(1-dist/78):0;
 r.engine.pitch=Clamp((mode==1?1.74f:r.rev)*(.96f+.014f*(r.id%7))+.0015f*(r.v-me.v)*Sign(me.s-r.s),.5f,2.92f);}
 for(int j=0;j<2;j++){
 float x=mounts[r.id][j];
 r.lamps[j].localPosition=new V(x,.87f,-2.075f);
 r.glow[j].localPosition=new V(x,.87f,-2.155f);
 r.glow[j].rotation=cam.transform.rotation;
 }}
 Shader.SetGlobalVectorArray("_Flyers",fleet);}
 void NitroTrace(float dt){
 if(boost<=0||me.v<10){trace=0;return;}
 trace+=dt;if(trace<.014f)return;
 foreach(var lamp in me.lamps){
 float len=Clamp(trace*me.v+.12f,.35f,3.5f);
 Transform stripe=Block(lamp.position-me.tr.forward*(len*.5f),new V(.085f,.06f,len),C("ff2855"));
 stripe.rotation=me.tr.rotation;
 fx.Add(new FX{tr=stripe,life=.058f,bolt=true});}
 trace=0;}
 float trace;
 void Speed(){
 Panel(585,553,110,47,new Color(.01f,.026f,.075f,.76f));
 Txt(590,551,RoundToInt(me.v*3.6f).ToString("000"),27,Color.white,60);
 Txt(647,564,"km/sa",14,mint,42);}
 int passes;
 void Follow(Rider r,int i,float dt){
 float gap=me.s-r.s;
 float baseSpeed=top(p.car);
 float cruise=Lerp(baseSpeed,pace,.62f);
 float adjust=Clamp((gap-7)*.135f,-.24f*baseSpeed,.28f*baseSpeed);
 // Independent passing windows. The trailing car still has to find a clear line.
 float window=Repeat(clock-7-((i+stage)%7)*5.7f,42);
 float attack=SmoothStep(0,1,Clamp01(window/1.25f))*SmoothStep(0,1,Clamp01((7.4f-window)/1.8f));
 if(gap>5)r.wasBehind=true;
 if(gap< -4&&r.wasBehind){passes++;r.wasBehind=false;}
 float goal=cruise*(.95f-.004f*i+.021f*Sin(.61f*clock+i)+attack*.215f)+adjust;
 if(attack>.55f&&gap>16&&clock>13&&r.burn<=0)FireNitro(r);
 if(r.burn>0)goal=Min(1.35f*baseSpeed,goal+.19f*baseSpeed);
 float drive=r.hit>0?3:r.burn>0?18:gap>18?12:7.75f;
 r.v=MoveTowards(r.v,goal,dt*(r.v>goal?18:drive));
 float lane=(i%2==0?-1:1)*(2+(i/2)*2.65f)+.81f*Sin(clock*.71f+i);
 if(gap> -18&&gap<48&&Abs(me.x-lane)<4.6f)lane=me.x+(me.x>5?-1:me.x< -5?1:lane>me.x?1:-1)*5;
 r.x=MoveTowards(r.x,Clamp(lane,-11,11),dt*(5.6f+attack*4)*SmoothStep(0,1,Clamp01((clock-.7f)/2)));
 }
 void ShiftCar(Rider r,V offset){
 V forward=Q(r.s)*V.forward;
 float scale=V.Dot(At(r.s+1,r.x)-At(r.s-1,r.x),forward)*.5f;
 r.s+=V.Dot(offset,forward)/Max(.45f,scale);
 r.x+=V.Dot(offset,Q(r.s)*V.right);
 float bound=11.65f+Extra(r.s,Sign(r.x));r.x=Clamp(r.x,-bound,bound);}
 bool Separate(Rider a,Rider b,bool check=false){
 if(a.hp==0||b.hp==0||a==me&&lift>1.7f)return false;
 float gap=a.s-b.s;if(laps)gap=Repeat(gap+length/2,length)-length/2;
 if(Abs(gap)>13)return false;
 V d=At(a.s,a.x)-At(b.s,b.x);
 if(d.sqrMagnitude>43)return false;
 V fa=a==me?Quaternion.Euler(0,yaw,0)*V.forward:Q(a.s)*V.forward;
 V fb=Q(b.s)*V.forward,ra=V.Cross(V.up,fa),rb=V.Cross(V.up,fb);
 float depth=100;V normal=V.zero;
 bool Test(V n){
 float radius=1.94f*(Abs(V.Dot(ra,n))+Abs(V.Dot(rb,n)))+2.4f*(Abs(V.Dot(fa,n))+Abs(V.Dot(fb,n)));
 float delta=V.Dot(d,n),over=radius-Abs(delta);
 if(over<=.002f)return false;
 if(over<depth){depth=over;normal=n*Sign(delta);}
 return true;}
 if(!Test(fa)||!Test(fb)||!Test(ra)||!Test(rb))return false;
 if(check)return depth>.08f;
 float share=a==me?.23f:.5f;
 if(Abs(a.x)>11&&Sign(a.x)*V.Dot(normal,ra)>.2f)share=0;
 if(Abs(b.x)>11&&Sign(b.x)*V.Dot(normal,rb)<-.2f)share=1;
 V push=normal*(depth+.012f);
 ShiftCar(a,push*share);ShiftCar(b,-push*(1-share));
 float closing=V.Dot(fb*b.v-fa*a.v,normal);
 if(closing>0){
 a.v=Max(0,a.v+.57f*closing*V.Dot(normal,fa));
 b.v=Max(0,b.v-.57f*closing*V.Dot(normal,fb));}
 if(closing>1.8f||depth>.11f){
 int damage=Clamp(RoundToInt(6+Max(0,closing)*.48f),7,24);
 Hit(a,damage,false,.045f);Hit(b,damage,false,.045f);}
 return true;}
 void Resolve(){
 for(int pass=0;pass<10;pass++){
 bool any=false;
 for(int i=0;i<7;i++)for(int j=i+1;j<8;j++)any|=Separate(racers[i],racers[j]);
 if(!any)break;}
 if(test)for(int i=0;i<7;i++)for(int j=i+1;j<8;j++)if(Separate(racers[i],racers[j],true))overlaps++;
 foreach(var r in racers){
 if(r.hp==0)continue;Pose(r);Thrust(r);if(r.s>=finish&&r.finish==0)r.finish=clock;}
 }
 int overlaps;
 void Step(float dt){
 int slices=Max(1,CeilToInt(dt*60));for(int i=0;i<slices&&mode==2;i++)Race(dt/slices);}
}












