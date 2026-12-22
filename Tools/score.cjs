// Original loop sequencer. Run from the Unity project root.
const fs=require('fs'),hz=24000,pi=Math.PI,tau=2*pi,{sin,exp,tanh}=Math;
let seed=931;function noise(){seed=Math.imul(seed,1664525)+1013904223|0;return seed/2147483648}
const scales=[[0,2,3,5,7,8,10],[0,2,3,5,7,9,10],[0,1,3,5,7,8,10],[0,2,3,5,7,8,11],[0,2,4,6,7,9,11]]
const hooks=[[0,4,7,3,2,5,4,1],[2,4,6,7,9,7,4,5],[0,1,4,0,7,5,4,1],[7,6,4,2,0,4,5,3],[4,7,8,10,11,9,7,6]]
const chords=[[0,5,2,6],[0,3,6,4],[0,1,0,5],[0,2,5,4],[0,4,5,3]]
for(let id=0;id<15;id++){
let z=id/3|0,k=id%3,bpm=[144,138,154,142,158][z]+k*4,n=Math.round(hz*60*64/bpm),unit=n/256,pcm=new Float32Array(n);
function note(d){return tau*[55,49,41.203,58.27,46.25][z]*2**((scales[z][d%7]+12*Math.floor(d/7)+[0,3,5][k])/12)}
function play(s,len,vol,f){let a=Math.round(s*unit),b=Math.round(len*hz);for(let j=0;j<b;j++)pcm[(a+j)%n]+=vol*f(j/hz,j)*Math.min(1,j/36,(b-j)/320)}
for(let i=0;i<256;i++){
 let bar=i>>4,s=i%16,part=bar>>2,d=chords[z][(bar+k*part)%4],f=note(d),u=unit/hz;
 if(!(s%4)||bar%8==7&&s==14)play(i,.31,.66,t=>sin(290*t+8*(1-exp(-100*t)))*exp(-13*t)+.18*noise()*exp(-260*t));
 if(s%8==4||bar%4==3&&s>12)play(i,.23,.31,t=>(noise()+sin(1150*t+3*(1-exp(-90*t))))*exp(-19*t)+.44*noise()*exp(-12*t));
 if(i%2||part==3||s%4==2){let last=0;play(i,s%4==2?.13:.055,s%4==2?.097:.049,t=>{let x=noise(),v=x-last;last=x;return v*exp(-29*t)})}
 if([2,6,10,14,3+k*2,13].includes(s)){let b=f*(s%4==2?1:2);play(i,u*1.65,.36,t=>tanh(1.45*sin(b*t)+.36*sin(b*2*t)+.18*sin(b*3*t))*exp(-5*t))}
 for(let a of [0,2,4])if(!s){let b=note(d+a)*2;play(i,16*u,.073,t=>(sin(b*t)+.52*sin(b*t*1.005))*Math.min(t*7,1)*(.64-.35*Math.cos(tau*t/(4*u))))}
 if([[0,3,6,8,10,13],[1,4,6,9,12,14],[0,2,5,7,10,12,15]][k].includes(s)&&!(part==2&&bar%2==0)){
 let b=note(hooks[z][(Math.floor(s/2)+bar+k*3)%8]+(bar%2?d:0))*4*(part==3?2:1);
 for(let echo=0;echo<3;echo++)play(i+echo*3,u*2.9,.175*.31**echo,t=>{
 let p=b*t+.036*sin(t*34);
 let tone=z==0?sin(p)+.38*sin(p*2)+.19*sin(p*3):z==1?sin(p+2*sin(p*2)*exp(-19*t)):z==2?tanh(1.9*sin(p)+.58*sin(3*p)):z==3?sin(p)+.52*sin(p*3.01)*exp(-11*t):sin(p+.73*sin(2*p))+.46*sin(1.006*p);
 return tone*exp(-(z==3?7:11)*t)*Math.min(1,t*155)})}
}
let out=Buffer.alloc(44+2*n);out.write('RIFF');out.writeUInt32LE(out.length-8,4);out.write('WAVEfmt ',8);out.writeUInt32LE(16,16);out.writeUInt16LE(1,20);out.writeUInt16LE(1,22);out.writeUInt32LE(hz,24);out.writeUInt32LE(hz*2,28);out.writeUInt16LE(2,32);out.writeUInt16LE(16,34);out.write('data',36);out.writeUInt32LE(n*2,40);
pcm.forEach((x,j)=>out.writeInt16LE(Math.round(28300*tanh(x*1.2)),44+2*j));fs.writeFileSync('Assets/Resources/Grid'+id+'.wav',out)
}
