using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Volt{
 const int TitleMode=5;
 Transform insignia;
 void MakeTitle(){
 // Screen coordinates for an original slanted race wordmark.
 V P(float x,float y)=>new V(74+x+(140-y)*.225f,165+y,0);
 void Stroke(float x,float y,float x2,float y2,float width,Color color){
 var v=new Vector2(y-y2,x2-x).normalized*(width*.5f);
 Quad(P(x+v.x,y+v.y),P(x2+v.x,y2+v.y),P(x2-v.x,y2-v.y),P(x-v.x,y-v.y),color);}
 void Bar(float x,float y,float w,float h,Color c){Quad(P(x,y),P(x+w,y),P(x+w,y+h),P(x,y+h),c);}
 Color white=C("f5fbff");
 for(int i=0;i<3;i++)Bar(i*15,-28,10,11,i==2?white:mint);
 Bar(54,-24,377,2,C("487d91"));

 Bar(0,0,27,136,white);Bar(62,0,27,136,white);Bar(25,53,39,26,white);
 Stroke(108,133,144,4,25,white);Stroke(144,4,180,133,25,white);Bar(118,82,52,22,white);
 Bar(200,0,25,136,white);Bar(264,0,25,136,white);Stroke(212,6,277,130,25,white);
 Bar(307,0,27,136,white);Stroke(359,6,433,130,28,mint);Stroke(433,6,359,130,28,mint);
 Bar(2,178,433,2,C("487d91"));
 var mesh=Bake();mesh.bounds=new Bounds(V.zero,V.one*8);
 insignia=new GameObject("Hanix: Biathlon").transform;
 insignia.SetParent(cam.transform,false);insignia.localPosition=V.forward;
 insignia.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
 insignia.gameObject.AddComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("Insignia"));
 }
 void Opening(){
 mode=TitleMode;t=0;view=p.car;me.id=view;me.v=0;boost=0;
 me.tr.GetComponent<MeshFilter>().sharedMesh=cars[view];
 foreach(var r in racers){r.tr.gameObject.SetActive(r==me);r.shadow.gameObject.SetActive(false);}
 me.shield.gameObject.SetActive(false);
 Showcase(0);}
 void Showcase(float dt){
 t+=dt;
 float a=-.94f-.29f*Sin(t*.58f)-.15f*Exp(-1.9f*t);
 float fov=36+3*Exp(-1.4f*t);
 cam.fieldOfView=2*Rad2Deg*Atan(Tan(fov*Deg2Rad*.5f)*Max(1,1.77778f/cam.aspect));
 V focus=new V(0,1001.2f,0);
 me.tr.SetPositionAndRotation(focus+V.up*(-.56f+.063f*Sin(t*2.3f)),Quaternion.Euler(0,0,1.4f*Sin(t*1.5f)));
 Look(focus+new V(8.95f*Sin(a),4.55f+.54f*Sin(t*.53f),8.95f*Cos(a)),focus);
 cam.transform.Rotate(0,-11.35f*cam.aspect/1.77778f*Tan(cam.fieldOfView*Deg2Rad*.5f)/Tan(18*Deg2Rad),0);Thrust(me);
 }
 void Begin(){
 if(!PlayerPrefs.HasKey("Volt1")){me.jet.gameObject.SetActive(false);cam.fieldOfView=61;Film(0);}
 else Garage();}
 void EntryUI(){
 Txt(69,307,"B   I   A   T   H   L   O   N",26,mint,439);Txt(83,391,"S E Ç İ L İ   A R A Ç",14,C("b6cce4"));
 Txt(81,418,names[p.car],30);
 if(Btn(82,501,239,"Başla     ›",true))Begin();
 if(Btn(335,501,145,"Ayarlar"))options=true;
 Txt(82,566,"OLDCASE STUDIOS",16,C("b9cbe1"));
 }
 void PauseUI(){
 Rect r=new Rect(1196,18,64,55);
 Panel(r.x,r.y,r.width,r.height,r.Contains(Event.current.mousePosition)?C("34506a"):C("122138"));
 Panel(1218,34,7,23,mint);Panel(1231,34,7,23,mint);
 if(GUI.Button(r,new GUIContent("","Duraklat"),GUIStyle.none)){Sound(0);mode=4;}}
}
