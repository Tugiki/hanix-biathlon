using UnityEngine;
public partial class Volt {
 static readonly Rect[] pads={new Rect(24,530,130,144),new Rect(162,530,130,144),new Rect(970,530,125,144),new Rect(1104,530,150,144),new Rect(1104,413,150,106),new Rect(970,413,125,106),new Rect(24,413,268,106)};
 static readonly string[] labels={"SOL","SAĞ","FREN","GAZ","LAZER","NİTRO","ZIPLA"};
 int held,pressed;
 bool Down(int i)=>(held&(1<<i))!=0;
 void PollTouch(){
 int old=held;held=0;
 if(Application.isMobilePlatform&&mode==2&&!options)
 for(int i=0;i<Input.touchCount;i++){
 var touch=Input.GetTouch(i);
 if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled)continue;
 var pt=new Vector2(touch.position.x*1280/Screen.width,720-touch.position.y*720/Screen.height);
 for(int j=0;j<pads.Length;j++)if(pads[j].Contains(pt))held|=1<<j;}
 pressed=held&~old;}
 void DrawDrive(){
 if(!Application.isMobilePlatform)return;
 for(int i=0;i<pads.Length;i++){
 var r=pads[i];Panel(r.x,r.y,r.width,r.height,Down(i)?mint:new Color(.02f,.06f,.13f,.73f));
 Txt(r.x,r.center.y-19,labels[i],23,Down(i)?ink:Color.white,r.width);}}
 void OnApplicationPause(bool paused){if(paused){FlushMixer();if(mode==2)mode=4;}}
}
