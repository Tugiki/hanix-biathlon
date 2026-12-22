using UnityEngine;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class Volt {
 const int SupplyCount=24;
 readonly int[] supply=new int[SupplyCount];
 void RollSupply(){
 // Leave enough slots to interleave the remaining types, including across lap boundaries.
 int[] stock={3,8,8,3,2};
 for(int i=0;i<supply.Length;i++){
 int left=supply.Length-i,choice=-1;
 for(int k=0;k<stock.Length;k++)if(stock[k]*2>left){choice=k;break;}
 if(choice<0){
 int last=i==0?-1:supply[i-1];
 int draw=R.Range(0,left-(last<0?0:stock[last]));
 for(int k=0;k<stock.Length;k++)if(k!=last&&(draw-=stock[k])<0){choice=k;break;}
 }
 supply[i]=choice;stock[choice]--;
 }}
 void PlaceSupply(Item item,int slot){
 item.slot=slot;
 item.s=(slot+.35f+.32f*R.value)*finish/SupplyCount;
 item.x=R.Range(-7f,7f);item.kind=supply[slot];PutItem(item);}
 void Recycle(Item a){
 if(laps&&a.slot<SupplyCount/2)PlaceSupply(a,a.slot+SupplyCount/2);
 else{a.s=float.PositiveInfinity;a.tr.gameObject.SetActive(false);}}
 bool FireNitro(Rider r){
 if(mode!=2||clock<=0||r.hp==0||r.finish>0||r.nitros==0||r.burn>0)return false;
 r.nitros--;r.burn=4;
 if(r==me){Sound(6);Notice("NİTRO");}
 return true;}
 void NitroGauge(){
 Panel(927,81,258,44,new Color(.025f,.045f,.10f,.92f));
 Txt(944,85,"ALT    NİTRO   × "+me.nitros,17,me.nitros>0?Color.cyan:Color.gray);
 if(boost>0){Txt(1110,85,boost.ToString("F1")+" sn",16,mint);Panel(941,116,228*Clamp01(boost*.25f),4,mint);}
 }
 void CheckSupply(){
 var state=R.state;
 for(int j=0;j<1000;j++){
 RollSupply();int[] c=new int[5];
 for(int i=0;i<SupplyCount;i++){c[supply[i]]++;if(i>0&&supply[i]==supply[i-1])Debug.LogError("Adjacent item "+i);}
 if(c[1]!=8||c[2]!=8)Debug.LogError("Item balance");
 }
 R.state=state;
 Debug.Log("Verified 1000 item sets");
 for(int id=0;id<Count;id++)if(top(id)<=(70+id*.73f))Debug.LogError("Top speed "+id);
 foreach(var r in racers)if(r.nitros!=2||r.burn>0)Debug.LogError("Initial nitro");
 clock=1;
 if(!FireNitro(me)||FireNitro(me)||me.nitros!=1)Debug.LogError("Nitro activation");
 me.burn=0;if(!FireNitro(me)||me.nitros!=0)Debug.LogError("Second nitro");
 me.burn=0;if(FireNitro(me))Debug.LogError("Empty nitro");
 Debug.Log("Nitro activation check complete");
 }
}
