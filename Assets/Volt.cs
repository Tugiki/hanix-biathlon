using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
using V=UnityEngine.Vector3;
public partial class Volt:MonoBehaviour{
 [System.Serializable] class Profile{public int won,car,cash;public int[] lv=new int[Count];}
 Profile p;
 string[] names="Kıvılcım Vatoz Bora Pulsar Vega Spektrum Şimşek Atom Kobra Orion Vektör Kuzgun Plazma Asil Fırtına İyon Hançer Meteor Alev Kutup Gölge Nova Titan Hayalet Zenit Tayfun Venüs Yankı Zümrüt Quasar Warp Xeno".Split(' ');
 string[] city={"METROPOL","MERCAN KIYISI","KIZIL KRATER","KUTUP","YÖRÜNGE"};
 string[] route={"Neon Bulvarı","Gökdelen Geçidi","Metro Arena","Palmiye Sahili","Derin Mavi","Resif Kupası","Kül Yolu","Lav Şelalesi","Kaldera Arena","Buz Kanyonu","Kristal Geçit","Kutup Kupası","Uydu Hattı","Asteroit Kuşağı","Yıldız Arena"};
 string[] chapters={"KÜLLERDEN","PODYUMA DOĞRU","GECE TESTİ","BUZ HATTI","SON KUŞATMA","ŞAMPİYON"};
 string[] leadIn={"Son viraj. Arkandaki lazer sana kilitlendi.","Bir enkazdan üç zafere. Şimdi lideri yakala.","Kraterin üstünde telsiz sustu.","Buz hattında tek bir geçit var.","Yörünge kapanıyor. Sekiz pilot, tek çıkış.","İlk yarışta yarım kalan o son viraj…"}; string[] story={"Bir ışık. Bir patlama. Sezona yedek araçla dönüyorsun.","Üç zaferle sıralamayı tırmandın. Sırada sahil var.","Takım yeni lazerleri deniyor. Krater seni bekliyor.","Buz pistinde rakipler çok yakın. Kalkanını zamanında aç.","Son üç yarış. Bütün takımlar ateş hattında.","On beş zafer. Kupa senin!"};
 string[] gifts={"NİTRO","MERMİ","KALKAN","KREDİ","TAMPON"};
 Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
 Color[] colors={Color.cyan,new Color(1,.25f,.08f),new Color(.32f,.6f,1),Color.yellow,Color.magenta};
 Color mint=>C("47ffcf"); Color ink=>C("091323");
 Camera cam; Material mat; Mesh[] cars=new Mesh[Count]; Mesh cube; GameObject world;
 AudioSource motor; AudioClip[] guns=new AudioClip[Count];AudioClip crash;
 int stage,zone,view,mode,chapter,place,award; // 0 garage 1 film 2 race 3 finish 4 pause
 float boost {get=>me.burn;set=>me.burn=value;}
 float t,clock,length,guard,pad,cool,msgTime,shake,flash;
 string msg="";int ammo,bonus;
 class Rider {public Transform tr,shield,jet,shadow;public Transform[] lamps=new Transform[2],glow=new Transform[2];public AudioSource engine;public bool wasBehind;public int nitros;public float burn;public int hp=100;public float repairAt,protectUntil,contactUntil;public int id,shots,gear;public float rev=.68f,shift,level=1;public float s,x,v,hit,next,finish;}
 Rider[] racers=new Rider[8];Rider me=>racers[0];
 class Item{public Transform tr,model;public int kind,slot;public float s,x;}
 List<Item> items=new List<Item>();
 class FX{public Transform tr;public V velocity;public float life;public bool bolt,blast;}
 List<FX> fx=new List<FX>();
 List<V> pts=new List<V>(),verts=new List<V>();List<Color> cols=new List<Color>();List<int> ids=new List<int>();
 float top(int id)=>1.15f*(70+id*.73f+Max(0,p.lv[id]-1)*1.5f);
 float turn(int id)=>18-id*.18f+Max(0,p.lv[id]-1)*.35f;
 bool test;
 void Save(){if(test)return;PlayerPrefs.SetString("Volt1",JsonUtility.ToJson(p));PlayerPrefs.Save();}
 System.Collections.IEnumerator Check(){
 test=true;p=new Profile();p.lv[0]=1;R.InitState(35);Application.runInBackground=true;
 var original=(int[])levels.Clone();
 for(int bus=0;bus<levels.Length;bus++){
 levels[bus]=0;ApplyLevels();Hear(bus);
 if(bus==0?AudioListener.volume>0:audition.volume>0||channels[bus].volume>0)Debug.LogError("Mute failure "+bus);
 audition.Stop();levels[bus]=original[bus];ApplyLevels();}
 sampleIndex=-1;
 Debug.Log("Sound groups "+levels.Length+" jet "+Gain(Bus.Jet)+" rivals "+Gain(Bus.Rival));
 for(int j=12;j<18;j++){
 var clip=sounds[j];var pcm=new float[clip.samples];clip.GetData(pcm,0);
 float peak=0,jump=0,power=0;
 for(int s=0;s<pcm.Length;s++){peak=Max(peak,Abs(pcm[s]));power+=pcm[s]*pcm[s];jump=Max(jump,Abs(pcm[s]-pcm[(s+1)%pcm.Length]));}
 Debug.Log("Tone "+j+" peak "+peak+" RMS "+Sqrt(power/pcm.Length)+" seam "+Abs(pcm[0]-pcm[pcm.Length-1])+" max delta "+jump);}
 for(int j=0;j<15;j++){var song=Resources.Load<AudioClip>("Grid"+j);if(!song||song.length<22)Debug.LogError("Missing song "+j);} Debug.Log("Score check finished");Opening();Showcase(.7f);yield return new WaitForEndOfFrame();Shot("Opening");menuShot="Title";yield return null;yield return null;options=true;menuShot="Options";yield return null;yield return null;options=false;
 p.car=19;Opening();Showcase(3);Shot("Continue");
 p.car=31;Opening();Showcase(8.9f);Shot("Sweep");p.car=0;
 Garage();test=false;yield return null;yield return null;test=true;
 yield return new WaitForEndOfFrame();Shot("Garage");menuShot="Menu";yield return null;yield return null;
 overhead=true;
 for(int model=0;model<Count;model++){view=model;Preview();Tick(.01f);Shot("Body"+model);}
 overhead=false;view=0;Preview();
 for(int i=0;i<Count-1;i++){p.car=i;p.lv[i]=1;if(Victory()<Price(i+1))Debug.LogError("Prize "+i);}
 p=new Profile();p.lv[0]=1;StartRace();
 CheckSupply();Track();StartRace();TestInstruments();Track();StartRace();TestCombat();Track();StartRace();
 racers[2].s=me.s+.3f;racers[2].x=me.x;Resolve();Debug.Log("Contact resolved "+!Separate(me,racers[2],true));
 racers[3].s=me.s-115;racers[3].v=me.v=70;Follow(racers[3],3,.2f);Debug.Log("Catchup "+racers[3].v);StartRace();clock=1;me.v=65;float originalYaw=yaw;
 for(int j=0;j<48;j++)Fly(.025f,0);
 Debug.Log("Hands off yaw change "+Abs(originalYaw-yaw));
 me.s=rampAt-1;me.x=6;me.v=70;yaw=Q(me.s).eulerAngles.y;Fly(.04f,0);Debug.Log("Ramp height "+lift);
 Track();
 for(stage=0;stage<15;stage++){
 p.car=stage*31/14;p.lv[p.car]=1;Track();StartRace();
 bool full=false;for(int step=0;step<5000&&mode==2;step++){
 Step(.05f);AnimateFX(.05f);
 if(stage==0&&step==170){
 int hp=me.hp,other=racers[7].hp;
 racers[7].hp=15;
 foreach(int value in new[]{100,50,25}){me.hp=value;Shot("Health"+value);}
 me.hp=hp;racers[7].hp=other;}
 if(stage==0&&me.v>=top(0)&&!full){Debug.Log("Top speed at "+clock);full=true;}
 if(stage==0&&step==248){
 float checkpoint=clock;mode=4;options=true;Step(.2f);ExitAudio();Step(.2f);
 Debug.Log("Paused time delta "+(clock-checkpoint));mode=2;menuShot="Drive";yield return null;yield return null;}
 if(step==60||step==240||step==375){yield return new WaitForEndOfFrame();Shot((step==60?"Grid":step==240?"Run":"Long")+stage);yield return null;}
 if(step==58||step==60)for(int k=0;k<8;k++)if(Abs(racers[k].x-GridX(k))>.01f||Abs(racers[k].s-GridS(k))>.2f||ammo!=0)Debug.LogError("Grid error "+stage+" rider "+k+" x "+racers[k].x+" s "+racers[k].s);
 }
 Debug.Log("CHECK "+stage+" time "+clock+" place "+place+" won "+p.won+" passes "+passes);
 yield return null;
 }
 Debug.Log("END TEST overlaps "+overlaps);Application.Quit();}
 void TestInstruments(){
 ExportRevDemo();
 float low=5,high=0;int shifts=0;
 for(int i=0;i<1080;i++){
 clock=i/60f;me.v=Min(top(0),clock*Acceleration);int previous=me.gear;Rev(me,1f/60);
 if(previous!=me.gear)shifts++;
 if(i>730){low=Min(low,me.rev);high=Max(high,me.rev);}
 }
 Debug.Log("Gear shifts "+shifts+" redline "+low+" to "+high);
 for(int i=0;i<8;i++){var car=racers[i];car.x=0;car.s=80-i*51;car.v=70;Pose(car);}
 me.tr.rotation=Q(me.s);
 for(int i=0;i<5;i++){var item=items[i];item.x=(i-2)*3.12f;item.kind=i;item.s=me.s+13;PutItem(item);}
 Look(At(me.s+1,0,3.7f),At(me.s+13,0,1.6f));cam.fieldOfView=47;mode=4;Shot("GearItems");mode=2;
 for(int i=1;i<=3;i++){var car=racers[i];car.x=(i-2)*6;car.s=me.s-7-i*6;car.v=83;Pose(car);}
 cam.fieldOfView=72;Look(At(me.s-7.4f,0,3.8f),At(me.s+13,0,1.34f));Thrust(me);Shot("Alerts");
 Debug.Log("Rear markers "+indicators);
 racers[1].s=me.s+8;racers[2].s=me.s-45;racers[3].v=40;RearView();
 Debug.Log("Rear markers after pass "+indicators);
 }
 void Shot(string name){ Lighting();
 var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
 var rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24);var old=RenderTexture.active;
 cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
 tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();
 cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
 File.WriteAllBytes(Path.Combine(Application.temporaryCachePath,name+".png"),tex.EncodeToPNG());Debug.Log(Application.temporaryCachePath);Destroy(tex);}
 AudioClip Wave(int id){
 int n=22050;var data=new float[n];var rng=new System.Random(id<0?41+id:unchecked(15731^(id+19)*73856093));
 float depth=(float)rng.NextDouble(),bass=46+depth*44,body=98+depth*105;
 float sweep=66+122*(float)rng.NextDouble(),ring=260+410*(float)rng.NextDouble();
 float decay=6.6f+3.4f*(float)rng.NextDouble();
 for(int i=0;i<n;i++){
 float u=i/44100f,k=2*PI*u;
 data[i]=id==-2?(float)(rng.NextDouble()-.5)*Exp(-7*u):
 (.54f*Sin(k*bass+5*(1-Exp(-70*u)))+.29f*Sin(k*body+sweep*(1-Exp(-(14+6*depth)*u)))+.12f*Sin(k*ring))*Exp(-u*decay)*Min(1,u*900);
 }
 var clip=AudioClip.Create("Pulse"+id,n,1,44100,false);clip.SetData(data,0);return clip;}
 Mesh MeshOf(V[] v,Color[] c,int[] tris){
 var m=new Mesh();m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;m.vertices=v;m.colors=c;m.triangles=tris;m.RecalculateNormals();return m;}
 void Awake(){
 Application.targetFrameRate=90;QualitySettings.vSyncCount=0;
 p=JsonUtility.FromJson<Profile>(PlayerPrefs.GetString("Volt1","{}"))??new Profile();System.Array.Resize(ref p.lv,Count);p.lv[0]=Max(1,p.lv[0]);view=p.car;stage=Min(14,p.won);
 cam=new GameObject("Camera").AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.08f;cam.farClipPlane=600;cam.gameObject.AddComponent<AudioListener>();
 SetupMixer();motor=gameObject.AddComponent<AudioSource>();motor.clip=EngineFor(p.car);motor.loop=true;motor.volume=0;motor.Play();crash=Impact(0);blast=Impact(1);clutch=Impact(2);music=gameObject.AddComponent<AudioSource>();music.loop=true;
 mat=new Material(Resources.Load<Shader>("Illuminated"));Shader.SetGlobalColor("_Tint",Color.white);
 using(var b=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Fleet").bytes))){
 for(int j=0;j<Count;j++){
 mounts[j]=new Vector4(b.ReadSingle(),b.ReadSingle(),b.ReadSingle(),b.ReadSingle());int n=b.ReadInt32();var v=new V[n];var c=new Color[n];var tr=new int[n];
 for(int i=0;i<n;i++){v[i]=new V(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());c[i]=new Color32(b.ReadByte(),b.ReadByte(),b.ReadByte(),255);tr[i]=i;}
 cars[j]=MeshOf(v,c,tr);guns[j]=Wave(j);}
 }
 Box(V.zero,V.one,Quaternion.identity,Color.white);cube=Bake();
 InitLight();Instruments();InitSound();Track();MakeTitle();Opening();
 if(!Application.isMobilePlatform&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-voltCheck")>=0)StartCoroutine(Check());
 }
 Transform Obj(Mesh mesh,Transform parent=null){
 var o=new GameObject("VF");o.transform.SetParent(parent?parent:world.transform,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;return o.transform;}
 Transform Block(V pos,V size,Color color,Transform parent=null){
 var tr=Obj(cube,parent);tr.localPosition=pos;tr.localScale=size;var prop=new MaterialPropertyBlock();prop.SetColor("_Tint",color);tr.GetComponent<Renderer>().SetPropertyBlock(prop);return tr;}
 void Quad(V a,V b,V c,V d,Color color){
 int i=verts.Count;verts.AddRange(new[]{a,b,c,d});cols.AddRange(new[]{color,color,color,color});ids.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});}
 Mesh Bake(){var m=MeshOf(verts.ToArray(),cols.ToArray(),ids.ToArray());verts.Clear();cols.Clear();ids.Clear();return m;}
 void Box(V pos,V size,Quaternion q,Color color){
 V x=q*V.right*size.x*.5f,y=q*V.up*size.y*.5f,z=q*V.forward*size.z*.5f;
 void Side(V a,V b,V c){V h=pos+a;Quad(h-b-c,h+b-c,h+b+c,h-b+c,color);h=pos-a;Quad(h-b+c,h+b+c,h+b-c,h-b-c,color);}
 Side(x,y,z);Side(y,z,x);Side(z,x,y);}
 bool laps=>stage%3==2;
 float finish=>length*(laps?2:1);
 float slide,bank,lift;
 List<V> vents=new List<V>();
 float eruption;
 V P(float s){
 if(!laps){
 float u=s/length;float angle=4*PI*u;
 float x=90*Sin((3+zone*.43f)*angle)+42*Sin((6+stage%3)*angle+.7f*zone)+15*Sin(11*angle);
 return new V(x,0,s*.935f);}
 float a=Repeat(s,length)*pts.Count/length;int i=(int)a;return V.Lerp(pts[i%pts.Count],pts[(i+1)%pts.Count],a-i);}
 Quaternion Q(float s)=>Quaternion.LookRotation(P(s+3)-P(s-3));
 V At(float s,float x,float h=0)=>P(s)+Q(s)*new V(x,h,0);
 Mesh terrain;
 void Track(){
 if(world)Destroy(world);if(terrain)Destroy(terrain);world=new GameObject(route[stage]);items.Clear();fx.Clear();pts.Clear();zone=stage/3;
 vents.Clear();eruption=0;
 Color sky=C(new[]{"734b89","62dafa","ab3f31","72afda","141438"}[zone]),ground=C(new[]{"1b2042","009cbc","ff5014","cefaff","0b0b20"}[zone]),accent=C(new[]{"ff3892","ffdf57","ff9b14","50ffff","ba68ff"}[zone]);
 if(stage==4){sky=C("042640");ground=C("063b56");accent=C("42ffd1");}
 if(stage==1)sky=C("37346d");
 if(stage==7)sky=C("541e36");
  cam.backgroundColor=sky;Sky();
 var rng=new System.Random(stage+8);
 V Polar(float a){float radius=1+.14f*Sin((3+stage%3)*a+zone)+.08f*Cos(2*a+stage)+.045f*Sin(7*a+stage);return new V(Sin(a)*radius,0,Cos(a)*radius*.82f);}
 length=(70+stage*1.53f)*127f/(laps?2:1);var path=new List<V>{Polar(0)};float total=0;
 for(int i=1;i<=2000;i++){path.Add(Polar(i*PI/1000));total+=V.Distance(path[i],path[i-1]);}
 float walked=0;int j=1;
 for(int i=0;i<1200;i++){float goal=i*total/1200;
 while(walked+V.Distance(path[j],path[j-1])<goal){walked+=V.Distance(path[j],path[j-1]);j++;}
 pts.Add(V.MoveTowards(path[j-1],path[j],goal-walked)*length/total);}
 Features();ambient.clip=sounds[stage==4?17:12+zone];ambient.Play();
 Box(P(length/2)+V.down*(zone==1?5:zone==2?4:1.4f),new V(15000,2,15000),Quaternion.identity,ground);
 for(int i=laps?0:-12;i<(laps?1200:1212);i++){
 float s=i*length/1200,end=(i+1)*length/1200;Quaternion q=Q(s);
 void Strip(float x,float w,float y,Color col){Quad(At(s,x,y),At(end,x,y),At(end,x+w,y),At(s,x+w,y),col);}
 Strip(-13,26,0,C(new[]{"252541","166585","362538","506795","222349"}[zone]));
 if(i%4==0)Strip(-.065f,.13f,.02f,accent);
 for(int side=-1;side<=1;side+=2){
 Strip(side*12-.7f,1.4f,.012f,i%2==0?Color.white:C("ff374b"));
 if(i%3==0)Strip(side*3-.06f,.12f,.015f,Color.white);
 Scenery(s,end,side,i,q,accent);
 Box(At(s,side*(13.4f+Extra(s,side)),.48f),new V(.6f,1, length/1200+1),q,i%5==0?accent:ink);
 Strip(side*10.9f,.13f,.024f,accent);
 if(hasCut&&side==cutSide&&Abs(s-cutAt)<158)continue;
 if(i%3==0)Box(At(s,side*13,.95f),new V(.2f,.16f,length/1640),q,Color.cyan);
 if(i%8==0){Box(At(s,side*14,3),new V(.2f,6,.2f),q,ink);Box(At(s,side*14,6),new V(.6f,.75f,3),q,Color.white);}
 if(i%4!=0)continue;
 if(laps&&(i<32||i>1160)||!laps&&(i<12||i>1188)){
 for(int row=0;row<6;row++){
 Box(At(s,side*(16+row*2),row*1.34f),new V(2.4f,2, length/300+2),q,row%2==0?ink:C("677599"));
 for(int k=-5;k<=5;k++){
 Box(At(s,side*(16+row*2),row*1.34f+2.36f)+q*V.forward*k*1.4f,new V(.54f,.56f,.56f),q,C("ffbd93"));
 Box(At(s,side*(16+row*2),row*1.34f+1.55f)+q*V.forward*k*1.4f,new V(.9f,1.15f,.8f),q,Color.HSVToRGB((float)rng.NextDouble(),.65f,1));}}
 Box(At(s,side*26,12),new V(14,.5f,length/300+3),q,accent);
 Box(At(s,side*29,6),new V(1,12,1),q,ink);}
 else{
 V loc=At(s,side*rng.Next(32,85));float h=rng.Next(16,85);
 void B(float x,float y,float z,float w,float height,float depth,Color c,float roll=0){
 Box(At(s,x*side,y)+q*V.forward*z,new V(w,height,depth),q*Quaternion.Euler(0,0,side*roll),c);}
 if(zone==0){
 B(18,2,0,2,5,9,ink);for(int v=-2;v<=2;v++)B(16.9f,3,v*1.6f,.14f,1.1f,1,accent);
 float x=rng.Next(27,52);
 B(x,h/2,0,18,h,22,Color.Lerp(ink,sky,Day==1?.34f:.28f));
 for(int l=3;l<h;l+=4)B(x-9,l,0,.4f,1.1f,17,l%3==0?accent:Color.cyan);
 B(x,h,0,19,1,23,accent);B(x,h+4,0,.5f,8,.5f,Color.white);
 if(i%(stage==1?12:36)==0){B(8,14,0,18,4,6,ink);B(8,12,0,18,.4f,6,accent);}
 }else if(zone==1){
 bool deep=stage==4||laps&&i>320&&i<810;
 if(deep){
 for(int v=0;v<6;v++)B(16+v,2+v*2,Sin(v+i)*6,.36f,.4f,.4f,Color.cyan);
 for(int l=0;l<6;l++){float a=(l+.5f)*PI/12;B(14*Cos(a),14*Sin(a),0,3.85f,.55f,.88f,Color.cyan,90+a*Rad2Deg);}
 B(0,18,0,72,.6f,length/280,C("08719c"));
 for(int l=0;l<5;l++)B(19+l*2,1,l,1,rng.Next(5,16),1,l%2==0?C("ff638f"):accent,15*l-30);
 for(int l=0;l<4;l++){float y=rng.Next(4,13);B(18+l*5,y,l*2,1,1,3,Color.yellow,25);B(18+l*5,y,l*2-1.8f,.3f,1.6f,.6f,accent);}
 }else{
 if(side==-1||laps){B(30,-2,0,30,3,length/270,C("f7d284"));B(19,4,0,.84f,10,.9f,C("934735"),-8);
 for(int l=0;l<7;l++)Box(At(s,side*20,9),new V(10,.4f,1.8f),q*Quaternion.Euler(0,l*51,15),C("39c478"));}
 else{B(48,1,0,9,1,17,Color.white);B(48,5,0,.35f,11,.35f,ink);B(48,6,0,5,6,.4f,accent,24);}
 }
 }else if(zone==2){
 for(int l=0;l<4;l++)B(16+l,1+l*.7f,l*3,1,3+l,1,l%2==0?accent:ink,24);
 B(23,1,0,9,h*.18f,10,C("492537"),17);
 if(i%12==0){
 float x=rng.Next(49,90);float peak=h*.48f+14;
 for(int l=0;l<10;l++){float w=65-5.6f*l;B(x,peak*(l+.2f)/10-2,0,w,peak*.14f,w,l==9?accent:C("392235"));}
 B(x,peak*.43f,0,2,peak*.8f,3,C("ff7410"),-29);
 vents.Add(At(s,side*x,peak));}
 if(stage==7)B(17,14,0,3,34,2,accent);
 }else if(zone==3){
 for(int l=0;l<3;l++)B(29+l*9,3,l*5,7,h*.5f,8,l==1?Color.white:C("66dae8"),rng.Next(-23,24));
 for(int k=0;k<4;k++)B(16+k*2,1,k*3,1.8f,6+k,2,Color.cyan,16);
 if(stage==10)B(9,15,0,20,5,9,Color.white,15);
 }else{
 for(int l=0;l<5;l++)B(rng.Next(22,110),rng.Next(5,96),l*4,.8f,.8f,.8f,Color.white);
 if(i%12==0){B(26,10,0,4,4,4,Color.white);B(26,10,0,21,1,4,C("4543aa"));}
 float size=stage==13?17:7;
 Box(loc+V.up*h*.45f,V.one*size,q*Quaternion.Euler(h,27,h),C("585187"));
 if(i%16==0){B(13,7,0,1,16,1,accent);B(7,15,0,15,1,1,Color.cyan);}
 }
 }
 }}
 for(int n=0;n<8;n++){
 float gs=GridS(n),gx=GridX(n);
 foreach(int side in new[]{-1,1})Box(At(gs,gx+side*2,.048f),new V(.13f,.04f,5),Q(gs),Color.white);
 Box(At(gs+2.5f,gx,.048f),new V(4,.04f,.13f),Q(gs),accent);}
 if(!laps){
 Box(At(length,0,8),new V(27,2,1),Q(length),accent);
 foreach(int side in new[]{1,-1})Box(At(length,side*13,4),new V(1,8,1),Q(length),ink);
 for(int l=-13;l<13;l++)Box(At(length,l+.5f,.05f),new V(1,.05f,2),Q(length),l%2==0?Color.white:ink);}
 for(int k=-13;k<13;k++)for(int l=0;l<2;l++)Box(At(l,k+.5f,.025f),new V(1,.04f,1),Q(0),(k+l)%2==0?ink:Color.white);
 foreach(int sign in new[]{-1,1})Box(At(0,sign*13,4),new V(1,8,1),Q(0),accent);
 Box(At(0,0,8),new V(27,2,1),Q(0),ink);
 for(int k=-4;k<=4;k++)Box(At(0,k*1.7f,8),new V(1,1,1.1f),Q(0),accent);
 terrain=Bake();Obj(terrain);
 for(int i=0;i<8;i++){
 var r=racers[i]=new Rider{id=i==0?p.car:(stage*2+i)%Count};r.tr=Obj(cars[r.id]);
 r.shadow=Block(V.zero,new V(1.94f,.025f,3.8f),C("171b29"));
 Jets(r);Tail(r);
 r.shield=Obj(cube,r.tr);r.shield.localScale=V.one;
 for(int k=0;k<16;k++){float a=k*PI/8;Block(new V(1.65f*Sin(a),.56f,2.55f*Cos(a)),new V(.13f,.65f,.13f),Color.cyan,r.shield);}
 r.shield.gameObject.SetActive(false);r.jet.gameObject.SetActive(false);}
 }

 float GridS(int i)=>-32+i/2*8+i%2*1.6f;
 float GridX(int i)=>i%2==0?-3.7f:3.7f;
 void Pose(Rider r){
 r.tr.SetPositionAndRotation(At(r.s,r.x,(r==me&&mode==2?lift:0)+.55f+.09f*Sin(Time.time*4+r.id)),Q(r.s));
 r.shadow.SetPositionAndRotation(At(r.s,r.x,.045f),Q(r.s));r.shadow.gameObject.SetActive(r.tr.gameObject.activeSelf);}
 
 void Look(V from,V target){cam.transform.position=from;cam.transform.LookAt(target);}
 void Garage(){
 cam.fieldOfView=38;mode=0;t=0;view=p.car;Save();foreach(var r in racers){r.tr.gameObject.SetActive(r==me);r.shadow.gameObject.SetActive(r==me);}
 foreach(var item in items)Destroy(item.tr.gameObject);items.Clear();
 me.shield.gameObject.SetActive(false);me.jet.gameObject.SetActive(false);Preview();}
 void Preview(){me.id=view;me.tr.GetComponent<MeshFilter>().sharedMesh=cars[view];me.s=12;me.x=0;Pose(me);if(mode==0)me.tr.position=new V(0,1000.66f,0);}
 void Film(int n){chapter=n;mode=1;me.id=p.car;me.tr.GetComponent<MeshFilter>().sharedMesh=cars[p.car];t=0;flash=0;foreach(var r in racers)r.tr.gameObject.SetActive(true);}
 void Burst(V pos,int count){
 bool heavy=count>10;var output=heavy?Bus.Explosion:Bus.Collision;channels[(int)output].pitch=.88f+.22f*(float)gunVariation.NextDouble();Effect(output,heavy?blast:crash,count<9?.24f:count==22?.33f:.72f);
 for(int i=0;i<count;i++)fx.Add(new FX{tr=Block(pos,V.one*(count<15?R.Range(.034f,.14f):R.Range(.12f,.75f)),i%2==0?Color.yellow:colors[1]),velocity=R.insideUnitSphere*10+V.up*6,life=R.Range(.3f,1.45f)});}
 void Movie(float dt){
 float prev=t;t+=dt;
 for(int i=0;i<8;i++){
 var r=racers[i];r.s=t*32+i*5+(i==0?(chapter==1?t*6:14):0);r.x=i==0?0:(i%2==0?4:-4)*(chapter==3?1-.4f*Sin(t*.5f):1)+Sin(i+t);Pose(r);}
 if(chapter==0&&prev<3&&t>=3){Burst(me.tr.position,145);me.tr.gameObject.SetActive(false);flash=.4f;}
 cam.fieldOfView=t<2.1f?52+8*t:t<4.6f?44:65-4*(t-4.6f);
 if(chapter==0&&t>=3){float a=t-3;Look(At(110-6*Cos(a),6*Sin(a),1.8f+a)+R.insideUnitSphere*.48f*Exp(-3*a),At(110,0,1));}
 else{
 if((chapter==4||chapter==2||chapter==0&&t>2)&&FloorToInt(prev*3)!=FloorToInt(t*3)){
 var r=racers[R.Range(1,8)];Laser(r,me.tr.position+V.up);
 if(chapter==4){var other=racers[R.Range(1,8)];Laser(me,other.tr.position+V.up);Burst(other.tr.position,6);}}
 if(chapter==5&&FloorToInt(prev*2)!=FloorToInt(t*2))Burst(At(me.s+12,Sin(t*5)*8,5),22);
 if(chapter==4&&prev<5&&t>=5){Burst(racers[1].tr.position,90);racers[1].tr.gameObject.SetActive(false);flash=.23f;}
 if(chapter==2&&prev<4&&t>=4){Burst(At(me.s+10,-4,1),86);flash=.18f;}
 if(chapter==3){me.shield.gameObject.SetActive(t>3);if(prev<=3&&t>3)Sound(9);}
 if(t<2.1f)Look(At(me.s+11-t*3,4-t,1.35f),me.tr.position+V.up*.55f);
 else if(t<4.6f)Look(At(me.s-5,-3,1.6f),At(me.s+3,0,1));
 else Look(At(me.s-8,7*Sin(t),2+(t-4.6f)*2),me.tr.position);
 cam.transform.Rotate(0,0,5*Sin(t*1.5f));}
 if(t>9||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))Garage();}
 void StartRace(){
 passes=0;mode=2;pace=top(p.car);clock=-3;upSpeed=jumpDelay=steerRate=0;yaw=Q(GridS(0)).eulerAngles.y;Sound(1);cool=guard=pad=boost=shake=msgTime=0;bonus=0;lift=slide=bank=0;ammo=0;place=8;view=p.car;Preview();MotorForRace();
 for(int i=0;i<8;i++){var r=racers[i];Fresh(r);r.nitros=2;r.burn=0;r.s=GridS(i);r.x=GridX(i);r.v=r.hit=r.finish=0;r.gear=0;r.rev=.68f;r.shift=0;r.level=1;r.wasBehind=false;r.shots=0;r.next=3;Pose(r);}
 foreach(var old in items)Destroy(old.tr.gameObject);items.Clear();
 RollSupply();
 int count=laps?SupplyCount/2:SupplyCount;
 for(int i=0;i<count;i++){var a=new Item();items.Add(a);PlaceSupply(a,i);}
 Race(0);}
 void Notice(string s){msg=s;msgTime=1.6f;}
 void Race(float dt){
 float was=clock;clock+=dt;if(was<0&&FloorToInt(clock)>FloorToInt(was))Sound(clock>=0?2:1);
 if(clock>0){
 RepairTick();
 if(zone==2&&(eruption-=dt)<0){
 eruption=.35f;
 foreach(var vent in vents)if(V.Distance(vent,me.tr.position)<185){
 for(int n=0;n<12;n++)fx.Add(new FX{tr=Block(vent,V.one*R.Range(1f,3.2f),n%2==0?Color.yellow:colors[1]),velocity=R.insideUnitSphere*13+V.up*24,life=R.Range(.6f,1.8f)});}
 }
 foreach(var car in racers)car.burn=Max(0,car.burn-dt);guard-=dt;cool-=dt;pad-=dt;msgTime-=dt;shake-=dt;
 if(me.hp>0){
 float steer=Input.GetAxisRaw("Horizontal"),gas=Input.GetAxisRaw("Vertical");
 if(Down(0)||Down(1))steer=Down(0)?-1:1;if(Down(2)||Down(3))gas=Down(2)?-1:1;if(test){gas=1;steer=Bot();}
 float max=top(p.car)*(boost>0?1.35f:1);
 me.v=MoveTowards(me.v,gas>0?max:0,dt*(gas<0?49:gas==0?9:boost>0?18:Acceleration));
 Fly(dt,steer);if(clock>3)pace=Lerp(pace,Clamp(me.v,top(p.car)*.55f,top(p.car)*1.15f),1-Exp(-dt*.92f));}
 for(int i=0;i<8;i++){
 var r=racers[i];if(r.hp==0)continue;r.hit-=dt;
 if(i!=0){
 Follow(r,i,dt);
 float gap=me.s-r.s;
 foreach(var item in items)if(r.s<item.s&&r.s+r.v*dt>=item.s&&Abs(r.x-item.x)<2){
 if(item.kind==1)r.shots+=6;
 if(item.kind==0)r.nitros++;
 }
 if(me.hp>0&&clock>=me.protectUntil&&r.shots>0&&clock>r.next&&gap>5&&gap<62&&Abs(r.x-me.x)<4){r.shots--;Laser(r,me.tr.position+V.up);Hit(me,25,true,.18f);r.next=clock+R.Range(16,32);}
 }
 if(i!=0)r.s+=dt*r.v/Clamp((P(r.s+2)-P(r.s-2)).magnitude*.25f,.8f,1.4f);if(!laps)r.s=Min(length+52,r.s);
 }
 Resolve();foreach(var car in racers)if(car.hp>0)Rev(car,dt);
 if(me.hp>0){me.tr.rotation=Quaternion.Euler(-upSpeed*.65f,yaw,-bank*25);
 NitroTrace(dt);me.shield.gameObject.SetActive(guard>0||clock<me.protectUntil);me.shield.Rotate(0,100*dt,0);
 if((Down(4)||Input.GetKey(KeyCode.Space))&&ammo>0&&cool<=0){
 ammo--;cool=.48f;Rider victim=null;float best=115;
 foreach(var r in racers)if(r.hp>0&&clock>=r.protectUntil&&r.finish==0&&r.s>me.s&&r.s-me.s<best&&Abs(r.x-me.x)<5){victim=r;best=r.s-me.s;}
 Laser(me,victim!=null?victim.tr.position+V.up:At(me.s+80,me.x,1));
 if(victim!=null){Hit(victim,25,true,.11f);Notice(victim.hp==0?"RAKİP PATLADI":"İSABET");}}
 }
 foreach(var a in items){
 if(!a.tr.gameObject.activeSelf)continue;
 AnimatePickup(a);
 if(me.hp>0&&lift<1.5f&&Abs(a.s-me.s)<2.6f&&Abs(a.x-me.x)<2){
 switch(a.kind){case 0:me.nitros++;break;case 1:ammo+=6;break;case 2:guard=10;break;case 3:bonus+=150;break;case 4:pad=16;break;}
 Sound(a.kind==0?6:a.kind==1?2:a.kind==2?4:a.kind==3?9:3,a.kind==0?Bus.Nitro:a.kind==2?Bus.Shield:Bus.Pickup);Notice(a.kind==0?"NİTRO +1    /    ALT":gifts[a.kind]);Recycle(a);}
 else if(me.s>a.s+4)Recycle(a);}
 place=1;foreach(var r in racers)if(r!=me&&(r.finish>0||r.s>me.s))place++;
 if(me.finish>0){Sound(place==1?7:3,Bus.Finish);award=bonus+(place==1?Victory():300+(8-place)*85);p.cash+=award;if(place==1&&stage==p.won)p.won++;Save();mode=3;}
 }
 float speed=Clamp01(me.v/95);
 cam.fieldOfView=57+speed*24+(boost>0?6:0);
 V forward=Quaternion.Euler(0,yaw,0)*V.forward;
 V pos=me.tr.position;
 Look(pos-forward*7.4f+V.up*(3.7f-speed*.85f)+R.insideUnitSphere*Max(0,shake)*.31f,pos+forward*13+V.up*.72f);cam.transform.Rotate(0,0,-bank*3);}
  void LateUpdate(){Lighting();}
 void Update(){
 if(test)return;
 float dt=Min(Time.deltaTime,.07f);flash-=dt;
 PollTouch();Score();Mix();motor.volume=Gain(Bus.Jet)*(mode==2&&me.hp>0?.41f*me.level:mode==1&&me.tr.gameObject.activeSelf?.27f:0);motor.pitch=mode==1?1.46f+.79f*Repeat(t*.58f,1):me.rev;
 if(mode!=4)AnimateFX(mode==1&&chapter==0&&t>3&&t<5.6f?dt*.19f:dt);Tick(dt);}
 void AnimateFX(float dt){
 for(int i=fx.Count-1;i>=0;i--){var a=fx[i];if(a.blast)a.tr.localScale+=V.one*dt*14;a.tr.position+=a.velocity*dt;if(!a.bolt&&a.velocity!=V.zero)a.velocity+=V.down*dt*14;if((a.life-=dt)<0){Destroy(a.tr.gameObject);fx.RemoveAt(i);}}
 }
 void Tick(float dt){
 if(options){if(Input.GetKeyDown(KeyCode.Escape))ExitAudio();return;}
 if(mode==TitleMode){Showcase(dt);if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)||Input.GetKeyDown(KeyCode.Space)){Sound(0);Begin();}}
 else if(mode==1)Movie(dt);
 else if(mode==0){
 t+=dt;cam.fieldOfView=38;
 V pos=new V(0,1001.03f,0);
 me.tr.SetPositionAndRotation(pos+V.up*(.085f*Sin(t*2)-.37f),Quaternion.identity);
 me.shadow.gameObject.SetActive(false);
 float a=.86f+.45f*Sin(t*.43f);
 if(overhead){cam.transform.position=pos+V.up*9.8f+V.right*1.99f;cam.transform.rotation=Quaternion.LookRotation(V.down,V.forward);}
 else{Look(pos+new V(8.4f*Sin(a),4.63f,8.4f*Cos(a)),pos);cam.transform.Rotate(0,10,0);}
 }
 else if(mode==2){if(Input.GetKeyDown(KeyCode.Escape))mode=4;else {if(!test&&((pressed&32)!=0||Input.GetKeyDown(KeyCode.LeftAlt)||Input.GetKeyDown(KeyCode.RightAlt)))FireNitro(me);Step(dt);}}
 else if(mode==4&&Input.GetKeyDown(KeyCode.Escape))mode=2;}

 void Panel(float x,float y,float w,float h,Color c){GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0f,Min(18,Min(w,h)*.27f));}
 void Txt(float x,float y,string str,int size=20,Color? c=null,float w=0){
 var st=new GUIStyle(GUI.skin.label);st.font=ui;st.fontSize=Max(16,size);st.fontStyle=size>=24?FontStyle.Bold:FontStyle.Normal;st.alignment=w>0?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;st.normal.textColor=c??Color.white;
 GUI.Label(new Rect(x,y,w>0?w:1200,size+14),str,st);}
 bool Btn(float x,float y,float w,string str,bool hot=false){
 Rect rect=new Rect(x,y,w,46);bool hover=rect.Contains(Event.current.mousePosition);
 Panel(x,y,w,46,hover?Color.white:hot?mint:C("223350"));Txt(x,y+6,str,18,hover||hot?ink:Color.white,w);
 if(GUI.Button(rect,"",GUIStyle.none)){Sound(0);return true;}return false;}
 bool overhead;
 Font ui;
 string menuShot;
 void OnGUI(){
 if(!test||menuShot==null||Event.current.type!=EventType.Repaint){Interface();return;}
 var label=menuShot;menuShot=null;
 int w=Screen.width,h=Screen.height;
 var rt=RenderTexture.GetTemporary(w,h,24);var old=RenderTexture.active;
 cam.targetTexture=rt;cam.Render();cam.targetTexture=null;
 RenderTexture.active=rt;
 GL.PushMatrix();GL.LoadPixelMatrix(0,w,h,0);
 Interface();
 GL.PopMatrix();
 var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
 tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
 RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
 File.WriteAllBytes(Path.Combine(Application.temporaryCachePath,label+".png"),tex.EncodeToPNG());Destroy(tex);}
 void Interface(){
 if(!ui){ui=Font.CreateDynamicFontFromOSFont(Application.isMobilePlatform?new[]{"Roboto","Noto Sans","sans-serif"}:new[]{"Arial","Noto Sans","Liberation Sans"},22);if(!ui)ui=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");}
 GUI.matrix=Matrix4x4.Scale(new V(Screen.width/1280f,Screen.height/720f,1));
 Color glass=new Color(.025f,.045f,.1f,.92f);
 if(options){SoundPanel();return;}
 if(mode==TitleMode){EntryUI();return;}
 if(mode==1){
 Panel(0,0,1280,75,ink);Panel(0,577,1280,143,ink);Txt(45,17,"HANIX   /   "+chapters[chapter],26,mint);if(Btn(1035,15,205,"Atla   ›")){Garage();return;}
 Txt(0,612,t<3?leadIn[chapter]:story[chapter],25,null,1280);Panel(0,713,t*142,7,mint);if(flash>0)Panel(0,0,1280,720,new Color(1,.65f,.22f,flash*2));return;}
 if(mode==0){
 Color tile=C("101b31"),dim=C("9dadc8");
 Panel(0,-18,1280,99,C("081021"));
 for(int n=0;n<3;n++){for(int j=0;j<15;j++)Panel(41+n*13-j*.75f,26+j*2,8,3,n==2?Color.white:mint);}
 Txt(90,11,"HANIX",36,Color.white);Txt(230,25,"B I A T H L O N",16,mint);
 Txt(461,22,"KARİYER",16,dim);Txt(565,20,p.won+" / 15",20);
 for(int n=0;n<15;n++)Panel(666+n*14,36,10,8,n<p.won?mint:C("34415f"));
 if(Btn(902,17,141,"Ayarlar"))options=true;
 Panel(1059,17,181,46,tile);Txt(1059,21,p.cash+"  KR",21,C("ffd478"),181);
 Panel(836,103,410,479,C("263953"));Panel(837,104,408,477,glass);
 Txt(868,122,"G A R A J     /     "+(view+1).ToString("00")+"  —  32",16,mint);
 Txt(868,152,names[view],38);
 Txt(868,210,p.lv[view]>0?"Seviye   "+p.lv[view]+" / 3":"Satın alınabilir",17,dim);
 for(int n=0;n<3;n++)Panel(1101+n*38,227,30,6,n<p.lv[view]?mint:C("394762"));
 Txt(868,265,"Azami hız",18);Txt(1050,265,RoundToInt(top(view)*3.6f)+" km/sa",19);
 Panel(870,306,340,7,C("394762"));Panel(870,306,340*top(view)/112,7,mint);
 Txt(868,327,"Dönüş",18);Txt(1050,327,RoundToInt(turn(view)*5.3f).ToString(),19);
 Panel(870,368,340,7,C("394762"));Panel(870,368,340*turn(view)/19,7,C("afa0ff"));
 if(Btn(868,402,72,"<")){view=(view+Count-1)%Count;Preview();}
 if(Btn(950,402,186,"Lazeri dene"))Gun(view);
 if(Btn(1146,402,72,">")){view=(view+1)%Count;Preview();}
 int price=Price(view),up=500*p.lv[view]+view*30;
 if(p.car==view){Panel(868,463,350,46,tile);Txt(868,469,"Aktif araç",18,mint,350);}else if(Btn(868,463,350,p.lv[view]==0?"Satın al    ·    "+price+" KR":"Aracı seç",true)){
 if(p.lv[view]==0&&p.cash>=price){p.cash-=price;p.lv[view]=1;}
 if(p.lv[view]>0){p.car=view;Save();}else Notice("Kredi yetersiz");}
 if(p.lv[view]>0&&p.lv[view]<3&&Btn(868,520,350,"Yükselt    ·    "+up+" KR")){
 if(p.cash>=up){p.cash-=up;p.lv[view]++;Save();}else Notice("Kredi yetersiz");}
 Txt(39,95,"0"+(zone+1)+"   /   "+city[zone]+"     •     "+DayName+"     •     "+(laps?"2 tur":"Sprint"),17,mint);
 Txt(37,121,route[stage],32);
 if(Btn(635,105,165,overhead?"Perspektif":"Üstten bak"))overhead=!overhead;
 if(Btn(635,215,165,"Giriş ekranı"))Opening();
 if(Btn(635,160,165,"Hikâye")){Track();Film(zone);}
  if(msgTime>0){Txt(55,218,msg,24,Color.yellow);if(Event.current.type==EventType.Repaint)msgTime-=Time.deltaTime;}
 Panel(0,605,1280,144,C("080f20"));Txt(32,607,"YARIŞ SEÇ",14,dim);
 for(int i=0;i<15;i++){int x=28+i*49+i/3*9;
 if(i<=p.won){if(Btn(x,640,43,(i+1).ToString(),stage==i)){stage=i;Track();Garage();}}
 else Txt(x,646,(i+1).ToString(),17,Color.gray,43);}
 Panel(851,631,382,58,C("196258"));if(Btn(857,637,370,"YARIŞA BAŞLA     /     "+names[p.car],true))StartRace();
 Txt(30,687,Application.isMobilePlatform?"Soldan yön ver ve zıpla. Sağdan gaz, fren, nitro ve lazeri yönet.":"W / S   Gaz ve fren       A / D   Yön       ALT   Nitro       SHIFT   Zıpla       BOŞLUK   Lazer       ESC   Duraklat",14,dim);
 return;}
 if(mode==2){
 Panel(20,18,290,94,glass);Txt(34,22,place+" / 8",34,mint);Txt(166,32,laps?"TUR  "+Clamp(1+FloorToInt(me.s/length),1,2)+"/2":"SPRİNT",19);
 Txt(36,72,route[stage]+"   "+Max(0,clock).ToString("F1")+" sn",16);
 DrawDrive();HealthUI();NitroGauge();PauseUI();Panel(927,18,258,55,glass);Txt(947,27,"Lazer  "+ammo+"      +"+bonus+" KR",19,mint);Speed();
 Panel(345,39,590,6,ink);Panel(345,39,590*Clamp01(me.s/finish),6,mint);
 if(clock<0)Txt(0,235,CeilToInt(-clock).ToString(),90,null,1280);
 if(me.hp>0&&msgTime>0)Txt(0,149,msg,28,Color.yellow,1280);
 return;}
 Panel(296,165,688,390,glass);Panel(550,180,180,5,mint);
 if(mode==4){Txt(296,215,"MOLA",42,mint,688);if(Btn(431,297,418,"Devam",true))mode=2;if(Btn(431,363,418,"Ses ayarları"))options=true;if(Btn(431,429,418,"Garaja dön"))Garage();}
 else{
 Txt(296,202,place==1?"ZAFER":place+". SIRA",48,mint,688);
 Txt(296,287,clock.ToString("F1")+" sn     /     +"+award+" KR",25,null,688);
 Txt(296,334,place==1?"Birincilik kaydedildi":"Sonraki yarış için birinci olmalısın",18,null,688);
 if(Btn(431,418,418,place==1?"Devam":"GARAJA DÖN",true)){
 if(place==1){int next=stage+1;stage=Min(14,next);Track();if(next%3==0)Film(next/3);else Garage();}
 else Garage();}
 }}
}
















