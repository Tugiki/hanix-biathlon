using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Volt {
 const float Acceleration=8.5f;
 const int FullHealth=100;
 void Fresh(Rider r){
 r.hp=FullHealth;r.repairAt=r.protectUntil=r.contactUntil=0;
 r.tr.gameObject.SetActive(true);r.shield.gameObject.SetActive(false);}
 void Hit(Rider r,int points,bool laser,float loss){
 if(r.hp==0||r.finish>0||clock<r.protectUntil)return;
 if(!laser){
 if(clock<r.contactUntil)return;
 r.contactUntil=clock+.85f;
 }
 if(r==me&&guard>0){Sound(9);return;}
 float absorb=r==me&&!laser&&pad>0?.22f:1;
 r.hp=Max(0,r.hp-Max(1,RoundToInt(points*absorb)));
 r.v*=1-loss*absorb;
 if(laser&&r!=me)r.hit=.65f;
 if(r==me)shake=laser?.28f:.21f;
 bool close=V.Distance(r.tr.position,me.tr.position)<85;
 if(r.hp>0){
 if(close&&(r==me||laser))Burst(r.tr.position+V.up,laser?8:9);
 return;}
 r.repairAt=clock+1;r.burn=0;
 r.v=0;
 r.tr.gameObject.SetActive(false);r.shadow.gameObject.SetActive(false);
 if(close){
 V center=r.tr.position+V.up*.58f;
 Burst(center,76);
 Transform halo=Obj(ringMesh);halo.position=center;halo.localScale=V.one*.7f;
 var props=new MaterialPropertyBlock();props.SetColor("_Tint",new Color(1,.44f,.05f));halo.GetComponent<Renderer>().SetPropertyBlock(props);
 fx.Add(new FX{tr=halo,life=.4f,bolt=true,blast=true});
 for(int i=0;i<20;i++){
 V d=Random.onUnitSphere;d.y=Abs(d.y);
 var shard=Block(center,new V(.23f,.1f,.61f),i%2==0?C("202337"):C("ff9a19"));
 shard.rotation=Random.rotation;
 fx.Add(new FX{tr=shard,life=.79f,velocity=d*Random.Range(5f,13f)});}
 }
 if(r==me){shake=.54f;lift=upSpeed=boost=pad=guard=msgTime=0;trace=0;}
 }
 void ReturnToRace(Rider r){
 // Search the current cross-section first. Move back only if all lanes are occupied.
 float origin=r.s,best=-1,bestX=0,bestS=origin;
 for(int row=0;row<8&&best<6;row++){
 float s=Max(-48,origin-row*7);
 for(int j=0;j<7;j++){
 float x=(j%2==0?1:-1)*((j+1)/2)*3.5f;
 V candidate=At(s,x);
 float clearance=10;
 foreach(var other in racers)if(other!=r&&other.hp>0)clearance=Min(clearance,V.Distance(candidate,At(other.s,other.x)));
 float score=clearance-Abs(x)*.08f;
 if(score>best){best=score;bestS=s;bestX=x;}
 }}
 r.s=bestS;r.x=bestX;r.v=top(r.id)*.48f;r.hit=0;r.gear=2;r.rev=1.48f;r.shift=0;r.level=1;
 Fresh(r);r.protectUntil=clock+1.5f;r.shield.gameObject.SetActive(true);
 if(r==me){yaw=Q(r.s).eulerAngles.y;bank=steerRate=slide=0;Notice("TEKRAR PİSTTESİN");Sound(9);}
 Pose(r);
 }
 void RepairTick(){
 foreach(var r in racers){
 if(r.hp==0&&clock+.0001f>=r.repairAt)ReturnToRace(r);
 if(r!=me&&r.hp>0)r.shield.gameObject.SetActive(clock<r.protectUntil);
 }}
 void HealthUI(){
 if(me.hp==0){
 Panel(453,226,374,65,new Color(.04f,.04f,.1f,.87f));
 Txt(453,237,"Yeniden doğuş   "+Max(0,me.repairAt-clock).ToString("F1")+" sn",25,Color.white,374);}
 }
 void TestCombat(){
 clock=5;
 foreach(var r in racers)r.v=0;
 guard=2;Hit(me,25,true,.18f);Debug.Log("Shield HP "+me.hp);guard=0;
 pad=2;Hit(me,20,false,.19f);Debug.Log("Absorber HP "+me.hp);pad=0;
 var rival=racers[2];
 for(int i=0;i<4;i++)Hit(rival,25,true,.1f);
 for(int i=0;i<5;i++){me.contactUntil=0;Hit(me,20,false,.19f);}
 AnimateFX(.14f);Shot("Blast");
 Debug.Log("Knockout HP "+me.hp+"/"+rival.hp);
 clock+=.99f;RepairTick();Debug.Log("At 990 ms "+me.hp+"/"+rival.hp);
 clock+=.01f;RepairTick();Debug.Log("At 1000 ms "+me.hp+"/"+rival.hp+" active "+me.tr.gameObject.activeSelf+"/"+rival.tr.gameObject.activeSelf);
 Hit(me,25,true,.18f);Debug.Log("Return protection "+me.hp);
 }
}


