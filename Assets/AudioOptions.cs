using UnityEngine;
using static UnityEngine.Mathf;
public partial class Volt {
 enum Bus {Master,Jet,Rival,Weapon,Enemy,Collision,Explosion,Jump,Land,Wind,Audience,Environment,Countdown,Finish,Menu,Nitro,Pickup,Shield,Music}
 readonly string[] titles={"Genel ses","İtici","Rakip motorları","Lazer","Rakip lazerleri","Çarpışma","Patlama","Zıplama","İniş","Rüzgâr","Seyirciler","Ortam","Geri sayım","Yarış sonucu","Menü","Nitro ve kestirme","Eşya toplama","Kalkan","Yarış müziği"};
 readonly int[] defaults={100,64,52,85,70,68,65,80,70,42,76,80,88,82,65,86,82,78,58};
 int[] levels;
 AudioSource[] channels;
 bool options,dirty,privacy;
 int dragging=-1,sampleIndex=-1;
 AudioSource audition;
 readonly System.Random gunVariation=new System.Random();
 float Gain(Bus bus)=>levels[(int)bus]*.01f;
 string Pref(int i)=>(i==(int)Bus.Jet||i==(int)Bus.Rival?"Volt.Drive2.":"Volt.Sound.")+((Bus)i).ToString();
 void SetupMixer(){
 levels=(int[])defaults.Clone();
 channels=new AudioSource[levels.Length];
 for(int i=0;i<levels.Length;i++){
 levels[i]=Clamp(PlayerPrefs.GetInt(Pref(i),defaults[i]),0,100);
 channels[i]=gameObject.AddComponent<AudioSource>();}
 audition=gameObject.AddComponent<AudioSource>();ApplyLevels();}
 void ApplyLevels(){
 AudioListener.volume=Gain(Bus.Master);
 for(int i=1;i<levels.Length;i++)channels[i].volume=levels[i]*.01f;
 if(sampleIndex>=0)audition.volume=PreviewGain((Bus)sampleIndex);}
 void FlushMixer(){
 if(!dirty||test)return;
 for(int i=0;i<levels.Length;i++)PlayerPrefs.SetInt(Pref(i),levels[i]);
 PlayerPrefs.Save();dirty=false;}
 void OnApplicationQuit(){FlushMixer();}
 void OnApplicationFocus(bool focus){if(!focus){dragging=-1;FlushMixer();}}
 void ExitAudio(){privacy=false;options=false;dragging=-1;audition.Stop();sampleIndex=-1;FlushMixer();}
 void Effect(Bus bus,AudioClip clip,float gain=.65f){channels[(int)bus].PlayOneShot(clip,gain);}
 void Gun(int index,bool enemy=false){
 Bus bus=enemy?Bus.Enemy:Bus.Weapon;
 channels[(int)bus].pitch=.94f+(float)gunVariation.NextDouble()*.12f;
 Effect(bus,guns[index],enemy?.42f:1f);}
 float PreviewGain(Bus bus){
 switch(bus){
 case Bus.Master:return .45f;
 case Bus.Jet:return .41f*Gain(bus);
 case Bus.Rival:return .35f*Gain(bus);
 case Bus.Enemy:return .42f*Gain(bus);
 case Bus.Weapon:return Gain(bus);
 case Bus.Wind:return .5f*Gain(bus);
 case Bus.Environment:return .56f*Gain(bus);
 default:return .65f*Gain(bus);}}
 void Hear(int i){
 audition.Stop();sampleIndex=i;Bus bus=(Bus)i;audition.volume=PreviewGain(bus);audition.pitch=1;
 switch(bus){
 case Bus.Jet:case Bus.Rival:audition.clip=RevDemo(bus==Bus.Jet?view:racers[1].id);break;
 case Bus.Weapon:audition.clip=guns[view];break;
 case Bus.Enemy:audition.clip=guns[racers[1].id];break;
 case Bus.Music:audition.clip=Resources.Load<AudioClip>("Grid"+stage);break;case Bus.Collision:audition.clip=crash;break;case Bus.Explosion:audition.clip=blast;break;
 case Bus.Wind:audition.clip=wind.clip;break;
 case Bus.Audience:audition.clip=crowd.clip;break;
 case Bus.Environment:audition.clip=ambient.clip;break;
 default:int[] tone={2,0,0,0,0,0,0,4,5,0,0,0,1,7,0,6,2,9};audition.clip=sounds[tone[i]];break;}
 audition.Play();}
 void SoundPanel(){
 if(privacy){
 Panel(0,0,1280,720,ink);
 Txt(105,66,"Gizlilik politikası",40,mint);
 Txt(105,137,"Hanix: Biathlon    /    OldCase Studios    /    1.0",24);
 string[] lines={"Oyun çevrimdışı çalışır. Hesap açılmaz. Reklam ve izleme yoktur.",
 "İlerleme, araçlar, krediler ve ses ayarları cihazında saklanır.",
 "Oyun bu bilgileri sunucuya göndermez ve üçüncü kişilerle paylaşmaz.",
 "Android’de uygulama verilerini temizleyerek yerel kayıtları silebilirsin.",
 "Cihaz yedeklerini ve mağaza verilerini platform sağlayıcın yönetir.",
 "Gizlilik ve destek için oldcasestudios@gmail.com",
 "Destek taleplerinde şifre veya hassas bilgi gönderme."};
 for(int i=0;i<lines.Length;i++)Txt(105,218+46*i,lines[i],22);
 if(Btn(105,595,260,"Ayarlara dön",true))privacy=false;return;}
 Panel(-20,-20,1320,760,new Color(.015f,.02f,.055f,.9f));
 Panel(84,27,1112,666,C("101b30"));
 Txt(125,49,"Ses ayarları",33);Txt(889,64,"H A N I X    /    O P T I O N S",15,mint,272);
 Panel(125,116,1030,1,C("3b4b63"));
 var ev=Event.current;
 for(int i=0;i<titles.Length;i++){
 int x=124+(i/10)*537,y=134+(i%10)*45;
 Rect track=new Rect(x+178,y+3,185,34);
 if(ev.type==EventType.MouseDown&&ev.button==0&&track.Contains(ev.mousePosition)){dragging=i;ev.Use();}
 if(dragging==i&&(ev.type==EventType.Used||ev.type==EventType.MouseDrag||ev.type==EventType.MouseUp)){
 int v=RoundToInt(Clamp01((ev.mousePosition.x-track.x)/track.width)*100);
 if(levels[i]!=v){levels[i]=v;dirty=true;ApplyLevels();}
 if(ev.type==EventType.MouseUp){dragging=-1;FlushMixer();}
 if(ev.type!=EventType.Used)ev.Use();}
 float width=track.width*levels[i]/100f;
 Color c=i==0?C("ffc367"):mint;
 Txt(x,y+2,titles[i],17,i==0?c:Color.white);
 Panel(track.x,y+17,track.width,6,C("364863"));
 if(width>0)Panel(track.x,y+17,width,6,c);
 Panel(track.x+width-7,y+13,14,14,dragging==i?Color.white:c);
 Txt(x+371,y+3,"%"+levels[i],16,c,54);
 Rect hear=new Rect(x+430,y+4,66,32);
 Panel(hear.x,hear.y,66,32,hear.Contains(ev.mousePosition)?C("386381"):C("243956"));
 Txt(hear.x,hear.y+1,"Dinle",15,Color.white,66);
 if(GUI.Button(hear,"",GUIStyle.none))Hear(i);
 }
 Panel(125,588,1030,1,C("3b4b63"));
 if(Btn(125,613,199,"Varsayılana dön")){levels=(int[])defaults.Clone();dirty=true;ApplyLevels();FlushMixer();}
 Txt(347,620,"Değişiklikler otomatik kaydedilir.",16,C("adbed5"));
 if(Btn(720,613,180,"Gizlilik"))privacy=true;
 if(Btn(922,613,232,mode==4?"Molaya dön":mode==5?"Girişe dön":"Garaja dön",true))ExitAudio();
 }
}




