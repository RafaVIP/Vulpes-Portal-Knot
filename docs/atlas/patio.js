async function paint(index){
const m=maps[index],L=index+1,W=m.w,H=m.h,S=Math.min(55,Math.floor(7250/W)),canvas=document.querySelector("canvas");canvas.width=W*S;canvas.height=H*S;let g=canvas.getContext('2d');g.scale(S,-S);g.translate(0,-H);g.imageSmoothingQuality='high'
let seed=6732*L,r=()=>((seed=seed*16807%2147483647)/2147483647),pi=Math.PI,ink='#110f21',gold='#f5c782',col='#'+m.c,dark=['#292041','#21292b','#2b1721','#103132','#10253f','#1c1942','#122723','#281537','#402535','#281424'][index];
let A={};await Promise.all([m.b+'.jpg','Tree.png','Shrine.png','FoxMotion.png',...Array.from({length:5},(_,i)=>'Decor/Atlas'+i+'.png')].map(async v=>{let i=new Image;i.src='res/'+v;await i.decode();A[v.split('.')[0]]=i}))
const box=(x,y,w,h,c)=>{g.fillStyle=c;g.fillRect(x,y,w,h)},disc=(x,y,w,c,h=w)=>{g.fillStyle=c;g.beginPath();g.ellipse(x,y,w,h,0,0,2*pi);g.fill()},path=(p,c,z=0)=>{g.beginPath();for(let i=0;i<p.length;i+=2)g.lineTo(p[i],p[i+1]);if(z){g.lineWidth=z;g.strokeStyle=c;g.stroke()}else{g.closePath();g.fillStyle=c;g.fill()}},line=(x,y,a,b,c,z=.04)=>path([x,y,a,b],c,z),fade=(y,h,a,b)=>{let f=g.createLinearGradient(0,y,0,y+h);f.addColorStop(0,a);f.addColorStop(1,b);return f},glow=(x,y,s,c)=>{let f=g.createRadialGradient(x,y,0,x,y,s);f.addColorStop(0,c);f.addColorStop(1,c.slice(0,7)+'00');box(x-s,y-s,s*2,s*2,f)},ring=(x,y,r,c,t=.04)=>{g.beginPath();g.arc(x,y,r,0,2*pi);g.lineWidth=t;g.strokeStyle=c;g.stroke()},diamond=(x,y,z,c)=>path([x-z,y,x,y+z*1.36,x+z,y,x,y-z*1.36],c)
function art(id,x,y,size,alpha=1,flip=false,turn=0,wid=0){
let f=typeof id=='number',im=A[f?'Decor/Atlas'+Math.floor(id/20):id],q=f?cuts[id]:id=='FoxMotion'?[0,0,418,418]:[0,0,im.width,im.height],w=wid||size*q[2]/q[3];g.save();g.translate(x,y);g.rotate(turn);g.scale(flip?-1:1,-1);g.globalAlpha*=alpha;g.drawImage(im,...q,-w/2,-size,w,size);g.restore()}
function arc(x,y,w,h,c,z){let p=[];for(let i=0;i<=36;i++)p.push(x-w/2*Math.cos(i*pi/36),y+h*Math.sin(i*pi/36));path(p,c,z)}
function arch(x,y,w,tint){let n=Math.max(1,Math.round(w/4.8)),s=w/n,h=Math.min(2,s*.52);for(let i=0;i<n;i++){
let a=x-w/2+(i+.5)*s;arc(a,y-h-.62,s,h,tint,.49);arc(a,y-h-.66,s-.4,h-.18,gold+'6a',.045)
for(let b of [a-s/2+.22,a+s/2-.22]){box(b-.24,0,.48,y-.4,tint);box(b-.17,0,.05,y-.65,col+'36');for(let j of [.3,.52,h+.45,h+.72])box(b-.36,y-j,.72,.13,tint);box(b-.27,y-h-.68,.54,.05,gold+'8a')}}}
function chain(x,y,x2,y2,drop,c=gold){let N=Math.ceil(Math.hypot(x2-x,y2-y)*5);for(let i=0;i<=N;i++){let t=i/N;ring(x+(x2-x)*t,y+(y2-y)*t-4*t*(1-t)*drop,.112,i%2?c:ink,.055)}}
function wheel(x,y,s){disc(x,y,s,dark+'95');for(let j of [1,.94,.3,.82])ring(x,y,j*s,gold+'aa',.07);for(let i=0;i<32;i++){g.save();g.translate(x,y);g.rotate(i*pi/16);box(-.055,s*.88,.11,s*.19,gold+'a0');if(i%4==0)box(-.07,0,.14,s*.94,gold+'99');g.restore()}disc(x,y,.28,gold)}
function steel(x,y,h,w=.58){box(x-w/2,y,w,h,ink);box(x-w/2+.06,y,w-.12,h,dark);for(let v of [-.4,.33])box(x+v*w,y,.045,h,gold+'6a');for(let i=y;i<=h+y;i+=.9)box(x-w*.59,i,w*1.18,.132,ink)}
function post(x,y,h){steel(x,y,h,.22);disc(x,y+h,.11,gold);glow(x,y+h,.6,gold+'55')}
const P=m.P,Q=m.Q, [ex,ey]=P.at(-1)
box(0,0,W,H,dark);let dw=Math.min(W,H*2.34),dh=Math.max(H,W/3.4),dx=(W-dw)/2;g.save();g.scale(1,-1);g.drawImage(A[m.b],dx,-dh,dw,dh);g.restore()
if(dx>0){g.save();g.scale(-1,-1);g.drawImage(A[m.b],-dx,-dh,dw,dh);g.drawImage(A[m.b],-W-dw+dx,-dh,dw,dh);g.restore()}
box(0,0,W,H,fade(0,H,dark+'ef',dark+'24'));for(let j=0;j<12;j++){const x=r()*W;path([x,H,x+2.5,H,x-9,0,x-14,0],fade(0,H,col+'00',col+'12'))}
for(let j=0;j<490;j++){let x=r()*W,y=r()*H;disc(x,y,.012+r()*.032,gold+'77');if(j%5==0)glow(x,y,.31,col+'66')}
g.save();g.globalAlpha=.29
for(let i=0;i<W;i+=5+r()*5){let h=H*(.12+r()*.48);if(L==7||L==2){line(i,0,i-2,h,dark,1.6);for(let j=0;j<20;j++)disc(i-2+r()*5-2.5,h+r()*2,1+r(),dark)}else if(L==5){path([i-3,0,i,h,i+2,h*.5,i+3,0],dark)}else{arch(i,h,5,dark);box(i-2.6,h,5.2,.2,dark)}}
g.restore()
function cables(a,b,t=6){
 let [x,y]=P[a],[u,v]=P[b];post(x,y,t);post(u,v,t)
 for(let h of [t,t-.32])line(x,y+h,u,v+h,gold+'aa',.105)
 for(let [q,z,w,k] of P.slice(a+1,b))if(k=='m'){
 let top=y+t+(v-y)*(q-x)/(u-x)
 for(let f of [-1,1]){line(q+f*w*.34,z,q,top,ink,.13);line(q+f*w*.34,z,q,top,gold+'60',.042)}disc(q,top,.33,ink);ring(q,top,.22,gold,.09)}
}
function updraft(x,y,h){
 for(let i=0;i<23;i++){let a=x+r()*2-1;box(a,y,.02+r()*.04,h,fade(y,h,'#ffeebe12','#ffd38591'))}
 for(let j=1.2;j<h;j+=1.4)path([x-.58,y+j,x,y+j+.45,x+.58,y+j],gold,.105)
}
function tower(x,y,w){
 box(x-w/2,0,w,y,fade(0,y,ink,dark));for(let i=x-w/2+.38;i<x+w/2;i+=.95){steel(i,0,y-.4,.6);for(let z=1;z<y-2;z+=4)box(i-.07,z,.14,1.44,'#ff7e4177')}
}
if(L==1){
 for(let x of [93.6,100.4])steel(x,17.5,7,.46)
 box(93,24,8,.52,dark);box(92.85,24.45,8.3,.17,gold)
 path([92.3,24.6,94.4,25.1,97,27,99.6,25.1,101.7,24.6],ink)
 for(let i=-8;i<=8;i++){
  let x=97+i*.5
  line(x,24.61,97+i*.28,26.86-Math.abs(i)*.204,'#945077',.075)
  disc(x,24.54,.105,'#eaa253');disc(x,24.58,.046,'#fff2c6')
 }
 for(let sign of [-1,1]){
  let x=97+sign*4
  line(97,27,x,24.62,gold,.084)
  line(x,24.48,x,23.24,gold,.048)
  disc(x,23.15,.25,'#ff8964',.39);glow(x,23.15,1.1,'#ff6e4277')
 }
 line(97,24.5,97,23.7,gold,.16);art(7,97,20.5,3.4);
}
if(L==2){
 // Jointed bamboo at the two terraces, set behind the landings.
 for(let [x,y] of [[2,5],[13,5],[4,25],[91,8]]){
  for(let i=-1;i<=1;i++){
   let a=x+i*.52
   for(let k=0;k<7;k++){
    let z=y+k*1.27,u=a+i*k*.12,v=u+i*.12
    line(u,z,v,z+1.26,'#112a23',.34)
    line(u-.06,z,v-.06,z+1.26,'#58834e',.12)
    line(u-.17,z+.05,u+.17,z+.05,'#bdba60',.063)
    if(k%2)for(let d of [-1,1]){
     path([u,z,u+d*.52,z+.52,u+d*1.1,z+.68,u+d*.58,z+.29],'#53864a')
     line(u,z,u+d*1.05,z+.65,'#a5b761',.025)
    }
   }
  }
 }
 for(let [x,y,h] of [[32,6.5,9.1],[62,19,9],[84,18.5,10.5]]){
 let z=y+h;path([x-3,y,x-1.7,z,x+1.7,z,x+3,y],dark);for(let s of [-1,1])line(x+s*2.9,y,x+s*1.6,z,gold+'88',.17)
 for(let j=0;j<h;j+=1.85)box(x-1.8,y+j,3.6,.18,ink);path([x-2.8,z,x,z+3,x+2.8,z],ink);art(32,x,z-4.3,8.6);disc(x,z,.3,gold)}
 for(let x of [13,71])wheel(x,2.4,2.5);art(34,47,26,5,.7);art(34,13,30,3,.63)}
if(L==3){
 for(let x of [15,53,85]){steel(x,0,44,3);for(let j=-1;j<=1;j++)box(x+j*.8,0,.2,43,fade(0,43,'#fb4a10','#ffa34255'));glow(x,3,8,'#ff671ea2')}
 // Cast-iron framing and glowing furnace grilles.
 for(let a of [73,86]){
  steel(a,31,21,1.4)
  for(let i=0;i<7;i++){
   let z=32+3*i
   for(let d of [-1,1]){
    line(a-.56*d,z,a+.56*d,z+2.9,'#844934',.16)
    disc(a+.52*d,z,.1,gold)
   }
  }
 }
 for(let k=0;k<5;k++){
  let x=74.6+2.57*k
  box(x-1.24,39.2,2.48,3.5,ink)
  box(x-1.12,39.35,2.24,3.1,fade(39.35,3.1,'#ff9b36','#6e201b'))
  for(let j=-3;j<=3;j++)line(x+.29*j,39.32,x+.29*j,42.52,'#361822',.13)
  for(let z of [39.52,42.32])line(x-1.18,z,x+1.18,z,'#c06b34',.11)
 }
 chain(15,44,53,44,4);chain(53,44,85,44,3)
 for(let [x,y] of [[17,37],[56,32],[83,30]]){chain(x,y+5.1,x,43.4,0);art(45,x,y,5.2,.85)}
}
if(L==4){
 for(let [x,y,h] of [[62,19,5],[71,41,6.4]]){wheel(x,y,h);line(x,y,x+3,y-h-1,ink,.64);line(x,y,x+3,y-h-1,gold,.13);wheel(x+3,y-h-1,1.4)}
 for(let x of [18,26,32])art(53,x,1,2,.7)
}
if(L==5){
 const Y=28
 for(let j=0;j<2;j++){let x=j?62:44;box(x-1,0,2,Y-1,fade(0,27,dark,'#386f95'));box(x-1,Y-1,2,.85,'#539fc2')}
 for(let j=0;j<30;j++){
 let p=[],ang=k=>pi*k/30;for(let [i,z] of [[j,0],[j+1,0],[j+1,1],[j,1]]){
 let a=ang(i);p.push(53-(9-z*.36)*Math.cos(a),19.9+(z?6.35:7.65)*Math.sin(a))}
 path(p,['#8ddbf3','#618fbe','#73b3db','#5582ae'][j%4]);path(p.concat(p.slice(0,2)),'#d6faff',.043)
 }
 for(let x=44.3;x<62;x+=.6){let y=19.9+7.6*Math.sqrt(1-((x-53)/9)**2);box(x-.25,y,.5,27.7-y,fade(y,28-y,'#86d9f3','#3e6688'));line(x-.23,y,x-.23,27.8,'#affeff',.044)}
 box(43.75,27.38,18.5,.58,'#74c6e9');box(43.75,27.85,18.5,.14,'#eaffff')
 for(let x=44.6;x<=61.5;x+=.28){let y=19.9+6.35*Math.sqrt(1-((x-53)/8.65)**2);path([x,y,x+.27,y,x+.13,y-.39-r()*1.9],'#aee8ffbf')}
 glow(53,19.6,9,'#48abf961')
}
if(L==6){for(let x of [8,98]){arch(x,41,7,dark);art(93,x,41,6.1,.64)}}
if(L==7){for(let x of [4,32,65,82]){line(x,0,x-3,H,'#091d1c88',3);for(let j=0;j<36;j++)disc(x-1+r()*4-2,H*r(),.65+r()*1.25,'#11271d57')}
for(let j=0;j<6;j++){let [x,y]=P[j],[a,b]=P[j+1];for(let d of [1,1.5])line(x,y-d,a,b-d,'#b78b54aa',.09);for(let t=0;t<=1;t+=.08)line(x+(a-x)*t,y+(b-y)*t-.84,x+(a-x)*t,y+(b-y)*t-1.65,'#684936',.16)}
cables(P.length-7,P.length-5,4.8);cables(P.length-5,P.length-3,4.8)}
if(L==8){cables(0,3);cables(3,6);cables(16,19);art(87,37,29,6,.48);art(87,119,30,9,.54)}
if(L==9){for(let [x,y,h] of [[20,6,10],[14,39,9],[52,49,10]])updraft(x,y,h)
for(let j of m.nodes){let [a,b]=P[j];let p=[];for(let i=0;i<=56;i++){let t=i/56;p.push(a+(52-a)*t,b+(59-b)*t-8*Math.sin(pi*t))}path(p,gold+'66',.12);path(p,gold+'bc',.032)}}
if(L==10){for(let [x,h] of [[24,35],[78,44],[104,46],[136,53]])tower(x,h,4)
for(let [a,b,h,k] of [[24,78,35,44],[78,104,44,46],[104,136,46,53]])for(let v of [1,2])chain(a,h-v,b,k-v,6,gold+'a0');glow(126,50,15,'#af70ff77')}
for(let [x,y,w,t] of Q){
 if(t=='c'||t=='r'){
 let v=t=='r'?(w==12?2:2.5):0;g.save();g.beginPath();g.moveTo(x-w/2,y+v);g.lineTo(x+w/2,y-v);for(let j=0;j<y-v;j++)g.lineTo(x+w/2-r()*.68,y-v-j-1);g.lineTo(x-w/2+.36,0);g.closePath();g.clip()
 box(x-w/2,0,w,y+v,fade(0,y+v,ink,dark));for(let i=0;i<w*4;i++){let a=x-w/2+r()*w;path([a,y+v,a+.7,y+v,a+r()*.45,0],r()>.55?col+'13':ink+'48')}
 for(let i=0;i<y+v;i+=.52)for(let j=x-w/2-r();j<x+w/2;j+=1.2)box(j,i,1.16,.49,r()>.7?col+'11':ink+'34')
 for(let i=0;i<w*y*2;i++){let a=x-w/2+r()*w,v=r()*y;path([a,v,a+.1+r()*.39,v+.18,a+.04,v-.48],r()<.5?ink+'46':col+'12')}
 
 g.restore()
 }else if(t=='p'||t=='b'&&[1,2,3,4,6,9].includes(L)){g.save();g.globalAlpha=t=='p'?.92:.65;arch(x,y,w-.3,dark);g.restore()}
 else if(t=='j'){steel(x,0,y-.5,w*.63);glow(x,y,2,col+'55')}
 else if(t=='m'){line(x-w*.96,y-.27,x+w*.96,y-.27,gold+'aa',.055);for(let i of [-1,1]){disc(x+i*w*.96,y-.27,.12,gold);}}
 else if(t=="e"){glow(x,y,w*.63,col+'59');diamond(x,y-1.2,.19,col)}
}
const hues={F:'#cf89ff',G:'#69ff96',D:'#74eeff'}
for(let [a,b,h,type] of m.caves){
 let w=b-a,cc=({root:'#83dca6',ice:'#71eaff',forge:'#ff852b',stars:'#afaafe',storm:'#f197ff',sluice:'#76e1d1'})[type]
 let base=Q.filter(([x,y])=>x>=a&&x<=b&&y<h).map(p=>p[1])
 let floor=Math.min(...base)-3
 const built=type=='stars'||type=='storm'||type=='sluice'||type=='forge'
 const mountain=L==1||L==5||L==8&&a>75
 // Tie the opening to a mass of rock or to two structural piers.
 for(let v of [-1,1]){
 let mid=(v<0?a:b)-v*.24,wt=built?1.35:2.9
 path([mid-1.3*wt,0,mid-wt,h*.42,mid-wt*.75,h-.3,mid+wt*.75,h-.3,mid+wt,h*.37,mid+wt*1.25,0],fade(0,h,ink,dark))
 for(let k=0;k<18;k++){let x=mid+wt*(r()*1.45-.7),yy=h*r();path([x,yy,x+r()*.85,yy-1.2,x+.22,yy-r()*5],cc+'24')}
 }
 if(mountain){
 let cap=L==1?6:L==5?10:7
 for(let k=0;k<4;k++){
 let t=[];for(let i=-1;i<=w+1;i+=.34){
 let u=Math.sin(pi*Math.max(0,Math.min(w,i))/w)
 let v=h+cap*u*(.95-k*.15+.14*Math.sin(i*.55+k*4))+r()*.63-.33
 t.push(a+i,v)}
 let sh=k==0?cc+'a5':k==1?dark:k==2?ink:dark
 path([a-1,h-1,...t,b+1,h-1],sh);path(t,k?cc+'38':cc+'87',.117)
 for(let j=0;j<t.length-4;j+=4)path([t[j],t[j+1],t[j+2],t[j+3],t[j]-.73,h-.1],cc+'11')
 }
 if(L==1){art('Tree',a+w*.51,h+cap-.6,7.7,.92);for(let j=0;j<70;j++){let i=r()*w;disc(a+i,h+cap*Math.sin(pi*i/w)*.83,.12+r()*.38,r()<.35?'#e79cd9':'#384950',.26)}}
 if(L==5)for(let i=5;i<w-2;i+=6)art(12,a+i,h+cap*Math.sin(pi*i/w)*.69,2+r()*2,.66)
 }
 if(built||L==4){
 let dh=Math.min(3.3,w*.22)
 for(let x of [a+.35,b-.35]){steel(x,0,h+.9,.9);box(x-.72,h-.75,1.44,.48,gold+'60')}
 arc((a+b)/2,h-dh-1.6,w-.7,dh,dark,.94);arc((a+b)/2,h-dh-1.85,w-.7,dh,gold+'88',.1)
 }
 if(L==7){
 for(let x of [a+.2,b-1])steel(x,0,h+.24,.83)
 for(let u=0;u<w;u+=3)path([a+u,h-.3,a+u+1.45,h+1.42,a+u+3,h-.3],'#895637',.25)
 }
 g.save();g.beginPath();g.moveTo(a-3,h-3);g.lineTo(a+2,h);g.lineTo(b-2,h);g.lineTo(b+3,h-3);g.lineTo(b+3,floor-1);g.lineTo(a-3,floor-1);g.clip()
 box(a-3,floor-1,w+6,h-floor+1,fade(floor,h-floor,dark+'77','#050817f9'))
 for(let i=0;i<w;i+=1.3){let z=r()*4+.5;path([a+i-1,h,a+i+r(),h-z,a+i+2,h],cc+'13')}
 for(let i=0;i<w;i+=.36){let d=1.65+.54*Math.sin(i*1.67)+r()*.48;path([a+i-.38,0,a+i,floor+d*.39,a+i+.66,floor+.24,a+i+.75,0],dark);line(a+i,floor+d*.39,a+i+.66,floor+.24,cc+'48',.055)}
 for(let x=a+2;x<b;x+=5.5){glow(x,floor+3,7,cc+'3a');for(let j=0;j<6;j++){
 let X=x+r()*3-1.5,Y=floor-.3+r(),z=r()*1.58+.55;path([X,Y,X+z*.26,Y+z,X+.63,Y],cc+'63');line(X,Y,X+z*.26,Y+z,cc+'ad',.047)}}
 for(let z=0;z<80;z++)disc(a+r()*w,floor+(h-floor)*r(),.026+r()*.03,cc+'ab')
 g.restore()
 for(let i=0;i<w;i+=.85){
 let q=a+i,z=h-.35-r()*1.1,k=Math.min(1,(i+.45)/3,(w-i+.6)/3),t=h+r()*2*k
 path([q-.6,h,q-.4,t,q+.58,t+.32,q+1.75,h,q+.53,z-.48],ink)
 path([q-.3,h,q-.35,t,q+.62,t+.25,q+1.1,h,q+.53,z],dark)
 path([q-.35,t,q+.62,t+.25,q+.53,z],cc+'32')
 if(type=='root'){for(let j=0;j<6;j++)disc(q+r(),t+.2+r()*.45,.46,j<4?'#275540':'#548252',.17);line(q,h,q+.36,z-.8,'#528365',.082)}
 if(type=='ice'){path([q-.17,h,q+.78,h,q+.27,z-r()],cc+'99');line(q,h,q+.26,z,cc,.037)}
 }
 if(type=='forge'||type=='storm'||type=='sluice'){for(let x of [a+1,b-1])steel(x,floor,h-floor,1.1);box(a,h-.7,w,.34,ink);box(a,h-.4,w,.09,gold)}
 for(let x=a+3;x<b-2;x+=8){if(m.gates.some(([,t])=>Math.abs(t-x)<2))continue;let yy=h-2.7;line(x,yy,x,h-.7,ink,.085);glow(x,yy,2.65,cc+'99');diamond(x,yy,.21,cc);diamond(x,yy,.12,'#fffde3')}
}
for(let [id,x,y,h] of m.items){if([1,25,46,15].includes(id))glow(x,y+h*.7,2,L==1?'#bd5aff9a':'#ffac4399');art(id,x,y-.035,h,.96,id==92)}
if(L==2){for(let x of [3,6,9]){post(x,5,1.16);if(x<9)chain(x,6,x+3,6,.5,'#b29a72')}}
if(L==6){for(let x of [88,91,94,99,102])steel(x,0,6,.4)}
for(let [x,y,w,t] of Q){
g.save();g.translate(x,y);if(t=='r')g.transform(1,-(w==12?4:5)/w,0,1,0,0)
if(t=='m'&&L==8){for(let i=-1;i<=1;i+=2)disc(i*(w/2-.41),-.67,.26,gold)}
let s=w/2,mobile='m<>j'.includes(t),frost=L==5,trim=t=='e'?'#97f8ff':mobile?'#ffdb6d':col
if(t=='j'&&L==7){disc(0,-.46,s,'#52ecbc',.5);disc(0,-.63,s*.83,dark,.32);for(let j=-1;j<1.1;j+=.46)disc(j,-.29,.12,'#acfbed')}
else if(t!='i'){
path([-s,0,s,0,s-.18,-.64,s*.54,-.74,s*.47,-.95,-s*.47,-.95,-s*.55,-.74,-s+.18,-.64],ink)
box(-s+.06,-.54,w-.12,.42,dark);for(let i=-s+.09;i<s-.1;i+=.63){box(i,-.56,Math.min(.58,s-i-.05),.32,r()>.3?trim+'30':trim+'19');if(mobile)disc(i+.08,-.43,.043,gold)}
line(-s+.2,-.62,s-.2,-.62,gold+'91',.035)
if(frost||t=='e'){for(let i=-s+.17;i<s-.21;i+=.34){let d=.73+r()*.87;path([i,-.54,i+.34,-.54,i+.2,-d],trim+'8a');line(i,-.59,i+.2,-d,'#d3f9ffab',.036)}}
else if(L==7||L==4||L==2||L==1){for(let i=0;i<w*4;i++){let a=r()*w*.92-w*.46,h=r()*.77;line(a,-.55,a,-.57-h,'#304736',.052);for(let j=0;j<h;j+=.16)disc(a+.045*Math.sin(j*21),-.58-j,.07,j%2>.2?'#56805b':'#a1bb56',.095)}}
else{for(let i=-s+.36;i<s-.3;i+=.68)diamond(i,-.49,.075,gold)}
}
if(t!="j"&&(L==2||L==7||L==8||L==3)){let c=L==2||L==7?'#916441':'#795055';box(-s,-.66,w,.49,ink);for(let a=-s+.06;a<s-.18;a+=.45){box(a,-.6,Math.min(s-a-.02,.404),.37,c);box(a,-.51,.26,.04,gold+'99');disc(a+.09,-.36,.043,ink)}if(L==3||L==8)for(let a=-s+.04;a<s-.75;a+=1.2)path([a,-.25,a+.55,-.73,a+1.1,-.25],ink,.1)}
if(t!="j"&&(L==7||L==4||L==1)){for(let j=0;j<w*8;j++){let a=r()*w-w/2,b=-.64-r()*.21;disc(a,b,.18,r()>.5?'#274434':'#22412e',.135);disc(a,b+.075,.13,r()>.5?'#548341':'#699456',.046);if(r()>.72)disc(a,b,.06,L==1?'#ffbdea':gold)}}
box(-s,-.23,w,.23,ink);box(-s,-.165,w,.16,trim);box(-s,-.068,w,.07,'#fffadc');for(let i=-s+.6;i<s;i+=.72+r()*.72)line(i,-.06,i-.03,-.17,ink+'9a',.037)
if(mobile){for(let i=-s+.47;i<s-.32;i+=.65){let k=t=='<'?-.13:.13;if(t=='j')path([i-.16,-.52,i,-.33,i+.16,-.52],gold,.066);else path([i-k,-.56,i+k,-.4,i-k,-.26],gold,.065)}}
g.restore()
}
for(let [type,x,y,j] of m.gates){
 const C=hues[type]
 if(type=='F'){
 let h=P[j+1][1]-y
 for(let v=0;v<2;v++){let z=y+h*v+1;glow(x,z,2.28,C+'99');disc(x,z,.75,ink,1.05);for(let i of [.24,.41,.62,.71]){g.beginPath();g.ellipse(x,z,i,i*1.36,-.09,0,pi*2);g.strokeStyle=i==.62?'#f7dbff':C;g.lineWidth=i==.62?.087:.055;g.stroke()}
 for(let k of [-1,1]){box(x+k*1.26-.33,z-1,.66,.11,C);diamond(x+k*1.27,z-.62,.1,C)}}
 for(let i=2.3;i<h-.2;i+=.6){path([x-.26,y+i,x,y+i+.26,x+.26,y+i],C,.08)}
 continue}
 let roof=m.caves.find(([a,b,h])=>x>=a&&x<=b&&y<h)?.[2]||y+7
 glow(x,y+1.5,4,C+'51')
 if(type=='D'){
 let low=.77;box(x-1.12,y+low,2.24,roof-y-low,ink)
 for(let k=y+low+.15;k<roof-.51;k+=.64){box(x-1.03,k,2.06,.56,dark);box(x-.87,k+.04,1.73,.08,C+'56');box(x-.84,k+.17,.84,.27,C+'1a')}
 for(let i of [-1.03,1.03])line(x+i,y+low,x+i,roof-.94,C+'ad',.062)
 box(x-1.25,y+low,2.5,.16,C)
 let dir=Math.sign(P[j+1][0]-P[j-1][0]);for(let s of [-1,0,1]){let a=x+s*.56;path([a-.15*dir,y+.14,a+.1*dir,y+.38,a-.15*dir,y+.61],C,.085)}
 for(let k of [-1,1])box(x+k*2.1-.69,y-.07,1.38,.135,C)
 }else{
 let h=roof-y-.8;box(x-.8,y,1.6,h,ink)
 for(let k=0;k<h;k+=.64){box(x-.74,y+k+.05,1.48,.56,'#1c4942');box(x-.74,y+k+.55,1.48,.06,C+'8a');line(x-.34+.6*(Math.round(k/.64)%2),y+k,x-.34+.6*(Math.round(k/.64)%2),y+k+.65,ink,.065)}
 for(let k of [-1,1]){box(x+k*.81-.055,y,.11,h,C);path([x+k*.82,y+2.6,x+k*.3,y+1.8,x+k*.48,y+1.22,x,y+.75],C,.095)}
 for(let z=0;z<h-.6;z+=.83)line(x+.28*Math.cos(6*z),y+z,x+.28*Math.cos(6*z+4.98),y+z+.83,C,.09)
 diamond(x,y+1.7,.43,C);diamond(x,y+1.7,.26,'#173733');glow(x,y+1.7,1.6,C+'8a')
 }}
for(let [x,y] of m.spikes){for(let i=-2;i<3;i++)path([x+.38*i-.18,y,x+.38*i,y+.73,x+.38*i+.18,y],'#ff6948')}
for(let j of m.nodes){let [x,y]=P[j];y+=1.45;glow(x,y,1.7,'#ffbd44aa');diamond(x,y,.52,ink);diamond(x,y,.438,'#fffcdc');diamond(x,y,.335,'#ffae28');diamond(x,y,.14,'#fffad6')}
function portal(x,y,z,c){glow(x,y+z*.43,z,c+'aa');art('Shrine',x,y,z);for(let i=16;i>=1;i--)disc(x,y+z*.346,i/16*z*.175,i==16?'#fffce4':i%4==0?c:'#1e1545',i/16*z*.33);glow(x,y+z*.36,z*.31,c+'99')}
if(m.bonus)portal(P[m.bonus][0]+2.25,P[m.bonus][1],1.9,'#ff77bf')
portal(ex,ey,3.7,[3,7,10].includes(L)?'#ff6144':'#6ff9ff');let [fx,fy]=P[0];art("FoxMotion",fx,fy-.12,1.9,1,L==4||L==6||L==7)
let liquid=[1,2,3,4,5,7,10].includes(L);let cc=L==3||L==10?'#ff481c':col;
box(0,0,W,3.4,fade(0,3.4,ink,ink+'00'))
if(liquid){box(0,0,W,1,fade(0,1,dark,cc+'aa'));for(let i=0;i<W*16;i++){let a=r()*W,v=r();line(a,v,a+r()*.87,v,r()>.5?cc+'99':'#fff8cc55',.028)}for(let j=0;j<W;j+=4)glow(j,1,3,cc+'36')}
for(let x of [0,W])for(let i=0;i<55;i++){let a=x+(x?-1:1)*r()*4.3;let h=r()*4*(1-Math.abs(x-a)/4.5);path([a-.64,0,a+.33,0,a+.22,h],ink+'d7');if([1,2,4,7].includes(L))disc(a,h,.5,ink+'d0',.23)}
return {m,img:canvas.toDataURL('image/jpeg',.912)}
}
