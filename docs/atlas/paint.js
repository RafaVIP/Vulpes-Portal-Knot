async function paint(index){
const m=maps[index],L=index+1,W=m.w,H=m.h,S=L==6?48:34,canvas=document.querySelector("canvas");canvas.width=W*S;canvas.height=H*S;let g=canvas.getContext('2d');g.scale(S,-S);g.translate(0,-H);g.imageSmoothingQuality='high'
let seed=6732*L,r=()=>((seed=seed*16807%2147483647)/2147483647),pi=Math.PI,ink='#110f21',gold='#f5c782',col='#'+m.c,dark=['#292041','#21292b','#2b1721','#103132','#10253f','#1c1942','#122723','#281537','#402535','#281424'][index];
let A={};await Promise.all([m.b+'.jpg','Tree.png','Shrine.png','FoxMotion.png',...Array.from({length:6},(_,i)=>'Decor/Atlas'+i+'.png')].map(async v=>{let i=new Image;i.src='res/'+v;await i.decode();A[v.split('.')[0]]=i}))
const box=(x,y,w,h,c)=>{g.fillStyle=c;g.fillRect(x,y,w,h)},disc=(x,y,w,c,h=w)=>{g.fillStyle=c;g.beginPath();g.ellipse(x,y,w,h,0,0,2*pi);g.fill()},path=(p,c,z=0)=>{g.beginPath();for(let i=0;i<p.length;i+=2)g.lineTo(p[i],p[i+1]);if(z){g.lineWidth=z;g.strokeStyle=c;g.stroke()}else{g.closePath();g.fillStyle=c;g.fill()}},line=(x,y,a,b,c,z=.04)=>path([x,y,a,b],c,z),fade=(y,h,a,b)=>{let f=g.createLinearGradient(0,y,0,y+h);f.addColorStop(0,a);f.addColorStop(1,b);return f},glow=(x,y,s,c)=>{let f=g.createRadialGradient(x,y,0,x,y,s);f.addColorStop(0,c);f.addColorStop(1,c.slice(0,7)+'00');box(x-s,y-s,s*2,s*2,f)},ring=(x,y,r,c,t=.04)=>{g.beginPath();g.arc(x,y,r,0,2*pi);g.lineWidth=t;g.strokeStyle=c;g.stroke()},diamond=(x,y,z,c)=>path([x-z,y,x,y+z*1.36,x+z,y,x,y-z*1.36],c)
// Fluted bronze, pleated brocade and organ pipes in world units.
function nave(id,x,y,h,w){
 g.save();g.translate(x,y)
 const metal=(u,v,b,d,colors)=>{
  let f=g.createLinearGradient(u,0,u+b,0)
  colors.forEach((c,j)=>f.addColorStop(j/(colors.length-1),c));box(u,v,b,d,f)
 }
 const bronze=['#1c1020','#713d35','#d09559','#734438','#3a1c28','#1b0f1b']
 if(id==111){
  for(let j=-9;j<=9;j++){
   let u=j*w/20,b=w*.047,d=h*(.58+.4*Math.abs(j/9)+.03*Math.cos(j*3))
   metal(u-b/2,0,b,d,bronze)
   for(let z of [.15,.19,.82,.94,.97]){box(u-b*.56,d*z,b*1.12,.13,ink);box(u-b*.56,d*z,b*1.12,.04,gold)}
   disc(u,d-.19,b*.34,ink,.1);diamond(u,d*.82,.105,gold)
  }
 }else{
  metal(-w*.43,0,w*.86,h,['#251320','#573039','#241321'])
  for(let j=-4;j<=4;j++)metal((j-.49)*w*.09,0,w*.089,h,bronze)
  for(let v of [0,.06,.27,.72,.94,.98]){
   metal(-w*.49,v*h,w*.98,.54,bronze)
   for(let z of [.03,.42])box(-w*.49,v*h+z,w*.98,.04,gold)
   for(let k=-4;k<=4;k++)diamond(k*w*.1,v*h+.24,.09,'#43182a')
  }
  for(let j=0;j<90;j++){
   let u=(j/90-.5)*w,f=Math.cos(j*.44),v=h*(.42+.27*Math.pow(j/90,2))+.15*f
   box(u,v,w/89,h-v,fade(v,h-v,'#410b20','#8d172a'))
   box(u,v,w/89,h-v,f>0?'rgba(255,128,80,'+f*.36+')':'rgba(20,0,19,'+(-f*.69)+')')
   box(u,v,w/89,.09,gold);box(u,v+.23,w/89,.04,gold)
   if(j%9==0){diamond(u,v+.64,.17,gold);diamond(u,v+.64,.1,'#902238')}
  }
 }
 g.restore()
}
// Scale-independent detail for ornaments several metres wide. Never advance the terrain RNG.
function starChart(x,y,d){
 g.save();g.translate(x,y+d/2);g.scale(d,d)
 const brass='#e3b86c'
 disc(0,0,.5,ink);disc(0,0,.46,'#191943');glow(0,0,.47,'#493bb798')
 for(let a of [.49,.474,.45,.34,.22,.115])ring(0,0,a,brass,a>.46?.006:.0017)
 for(let i=0;i<96;i++){
  g.rotate(pi/48)
  line(0,.45,0,i%4?.465:.483,brass,i%4?.002:.004)
  if(i%12==0)diamond(0,.45,.019,brass)
  let v=.39*Math.sin(13*i)
  disc(0,v,.0018+i%5*.00042,'#d7edff')
 }
 let prev
 for(let i=0;i<18;i++){
  let a=i*2*pi/18,r=.25+.103*Math.sin(i*4.1),u=r*Math.cos(a),v=r*Math.sin(a)
  if(prev)line(...prev,u,v,'#f9d793',.0025)
  glow(u,v,.065,'#ffba6199');diamond(u,v,.012,'#fff6ca');prev=[u,v]
 }
 for(let j=0;j<8;j++){g.rotate(pi/4);path([-.02,0,0,.125,.02,0],brass)}
 disc(0,0,.023,'#fff7dc');g.restore()
}
function floweringBough(x,y,w,h){
 g.save();g.translate(x,y);g.scale(w,h)
 let n=41,rand=()=>((n=n*16807%2147483647)/2147483647)
 const limb=(a,b,c,d,e,f,u,v,t)=>{
  for(let [width,col] of [[1,'#251620'],[.78,'#734328'],[.32,'#b47a41'],[.09,'#f4c77e']]){
   g.beginPath();g.moveTo(a,b);g.bezierCurveTo(c,d,e,f,u,v)
   g.lineWidth=t*width;g.strokeStyle=col;g.stroke()
  }
 }
 limb(-.06,0,-.23,.36,.31,.27,0,.76,.064)
 for(let [a,b] of [[-.31,.46],[.3,.58],[-.18,.68],[.13,.79],[-.03,.88]]){
  limb(.06,.39,.12,b-.05,a*.7,b-.2,a,b,.022)
  for(let j=0;j<120;j++){
   let t=rand()*2*pi,r=Math.sqrt(rand()),u=a+.169*r*Math.cos(t),v=b+.09*r*Math.sin(t)
   disc(u,v,.022,v<b?'#143c30':'#46723a',.015)
   if(j%4)continue
   g.save();g.translate(u,v);g.rotate(t)
   for(let k=0;k<5;k++){
    g.rotate(2*pi/5);disc(.011,0,.011,j%3?'#ed829b':'#ffcad2',.007)
    line(.003,0,.018,0,'#b83b63',.0014)
   }
   disc(0,0,.004,'#ffed9b');g.restore()
  }
 }
 g.restore()
}
function art(id,x,y,size,alpha=1,flip=false,turn=0,wid=0){
if(L==7 && id==50 && size>6)return floweringBough(x,y,wid,size)
if((L==6||L==9)&&id==91&&size>4)return starChart(x,y,size)
if(L==6&&id==117){
 for(let sign of [-1,1]){
  let u=x+sign*size*.42
  for(let j=-3;j<=3;j++)box(u+j*.018*size,y,.018*size,size*.54,j%2?'#755645':'#d2ad74')
  for(let b of [0,.045,.45,.49]){box(u-.09*size,y+b*size,.18*size,.04*size,ink);box(u-.09*size,y+b*size,.18*size,.012*size,gold)}
 }
 for(let r of [.37,.42,.47])arc(x,y+size*.53,2*r*size,r*size,gold,.076)
 return
}
if(L==8 && (id==84||id==89)){
 // Enamel vents with individual shutters and corner fasteners.
 let w=wid||size
 box(x-w/2,y,w,size,ink)
 box(x-w/2+.11,y+.11,w-.22,size-.22,'#895842')
 box(x-w/2+.18,y+.18,w-.36,size-.36,'#17213c')
 for(let j=.5;j<size-.29;j+=.54){
  let a=x-w/2+.4,b=x+w/2-.4
  line(a,y+j,b,y+j,'#3a5c83',.29)
  line(a,y+j+.11,b,y+j+.11,'#82dfff',.057)
  line(a,y+j-.14,b,y+j-.14,'#070f29',.085)
 }
 for(let i=-w/2+.3;i<w/2;i+=.64)for(let v of [.2,size-.2])disc(x+i,y+v,.068,gold)
 for(let k=x-w/2+3;k<x+w/2-1;k+=3)line(k,y,k,y+size,'#b37855',.097)
 glow(x,y+size*.5,size*.56,'#398aff62');return
}
if(L==9 && id==113)return nave(id,x,y,size,wid)
if(L==10 && (id==111||id==113))return nave(id,x,y,size,wid)
if(L==10 && id==25){
 let [sx,sy,w,h]=cuts[id],b=wid||size*w/h
 g.save();g.translate(x,y);g.scale(1,-1)
 g.drawImage(A['Decor/Atlas1'],sx,sy+h*.49,w,h*.51,-b/2,-size*.51,b,size*.51)
 g.restore();return
}
let f=typeof id=='number',im=A[f?'Decor/Atlas'+Math.floor(id/20):id],q=f?cuts[id]:id=='FoxMotion'?[0,0,418,418]:[0,0,im.width,im.height],w=wid||size*q[2]/q[3];g.save();g.translate(x,y);g.rotate(turn);g.scale(flip?-1:1,-1);g.globalAlpha*=alpha;g.drawImage(im,...q,-w/2,-size,w,size);g.restore()}
function arc(x,y,w,h,c,z){let p=[];for(let i=0;i<=36;i++)p.push(x-w/2*Math.cos(i*pi/36),y+h*Math.sin(i*pi/36));path(p,c,z)}
function arch(x,y,w,tint){let n=Math.max(1,Math.round(w/4.8)),s=w/n,h=Math.min(2,s*.52);for(let i=0;i<n;i++){
let a=x-w/2+(i+.5)*s;arc(a,y-h-.62,s,h,tint,.49);arc(a,y-h-.66,s-.4,h-.18,gold+'6a',.045)
for(let b of [a-s/2+.22,a+s/2-.22]){box(b-.24,0,.48,y-.4,tint);box(b-.17,0,.05,y-.65,col+'36');for(let j of [.3,.52,h+.45,h+.72])box(b-.36,y-j,.72,.13,tint);box(b-.27,y-h-.68,.54,.05,gold+'8a')}}}
function chain(x,y,x2,y2,drop,c=gold){let N=Math.ceil(Math.hypot(x2-x,y2-y)*5);for(let i=0;i<=N;i++){let t=i/N;ring(x+(x2-x)*t,y+(y2-y)*t-4*t*(1-t)*drop,.112,i%2?c:ink,.055)}}
function wheel(x,y,s){disc(x,y,s,dark+'95');for(let j of [1,.94,.3,.82])ring(x,y,j*s,gold+'aa',.07);for(let i=0;i<32;i++){g.save();g.translate(x,y);g.rotate(i*pi/16);box(-.055,s*.88,.11,s*.19,gold+'a0');if(i%4==0)box(-.07,0,.14,s*.94,gold+'99');g.restore()}disc(x,y,.28,gold)}
function steel(x,y,h,w=.58){box(x-w/2,y,w,h,ink);box(x-w/2+.06,y,w-.12,h,dark);for(let v of [-.4,.33])box(x+v*w,y,.045,h,gold+'6a');for(let i=y;i<=h+y;i+=.9)box(x-w*.59,i,w*1.18,.132,ink)}
function post(x,y,h){steel(x,y,h,.22);disc(x,y+h,.11,gold);glow(x,y+h,.6,gold+'55')}
// Decoration uses the approved map as read-only geometry. World units, origin at the bottom left.
m.decor=[];m.fx=[]
function fx(x,y,c,kind='glow',s=1){m.fx.push([x,y,c,kind,s]);glow(x,y,s*1.75,c+'53')}
function piece(id,x,y,h,w=0,a=1,mirror=false,part='structure'){
 w=w||h*cuts[id][2]/cuts[id][3]
 m.decor.push({id,x,y,w,h,a,mirror,part})
 art(id,x,y,h,a,mirror,0,w)
}
function prop(id,x,y,h,mirror=false,a=.94){
 const slab=Q.find(([u,v,w])=>y==v&&Math.abs(x-u)<w/2)
 if(!slab)throw Error([L,id,x,y])
 let k=Math.min(h,(slab[2]-.22-2*Math.abs(x-slab[0]))*cuts[id][3]/cuts[id][2])
 piece(id,x,y-.035,k,0,a,mirror,'suelo')
}
function hang(id,x,y,h,w,opacity=.88,flip=false){piece(id,x,y-h,h,w,opacity,flip,'suspendido')}
function rib(x,y,d,c='#b69466'){
 line(x,y,x,y-d,ink,.22);line(x-.05,y,x-.05,y-d,c,.059)
 for(let j=0;j<d;j+=.65)box(x-.16,y-j,.32,.1,c)
}
function web(x,y,u,v,slack,c,th=.078){
 let p=[]
 for(let i=0;i<=60;i++){let t=i/60;p.push(x+(u-x)*t,y+(v-y)*t-4*slack*t*(1-t))}
 path(p,ink,th*2.7);path(p,c,th)
}
function banner(x,y,w,h,id=42,alpha=.88){
 line(x-w*.57,y,x+w*.57,y,ink,.31);line(x-w*.57,y+.09,x+w*.57,y+.09,gold,.052)
 if(L!=9){hang(id,x,y+.18,h,w,alpha);return}
 // Silk warp and a knotted sun emblem, traced directly at map resolution.
 for(let j=0;j<96;j++){
  let u=(j/96-.5)*w,v=y-h+Math.abs(u)*.66,f=(Math.sin(j*.43)+1)*.5
  box(x+u,v,w/95,y-v,fade(v,y-v,'#49142c','#af4032'))
  box(x+u,v,w/95,y-v,'rgba(30,7,26,'+f*.49+')')
  box(x+u,v,w/95,.12,gold);box(x+u,v+.26,w/95,.048,gold)
  if(j%6==0)line(x+u,v,x+u,v-.45,gold,.035)
 }
 for(let d of [-1,1])for(let f of [.425,.46])line(x+d*f*w,y,x+d*f*w,y-h+w*.33,gold,.048)
 let z=y-h*.42
 for(let j=0;j<12;j++){
  g.save();g.translate(x,z);g.rotate(j*pi/6)
  path([0,w*.105,w*.037,w*.175,0,w*.32,-w*.037,w*.175,0,w*.105],gold,.056)
  g.restore()
 }
 ring(x,z,w*.105,gold,.086);diamond(x,z,w*.05,gold)
}
function distant(){
 if(L==5){
  for(let [x,h,w] of [[18,28,23],[30,16,12],[138,8,15],[166,22,13],[187,39,18]]){
   piece(12,x,-4,h,w,.37)
   glow(x,h*.38,w,'#33bbfc45')
  }
  for(let [x,y] of [[26,41],[120,29],[174,39]])piece(14,x,y,6,15,.29)
 }
 if(L==6){
  for(let [x,y] of [[30,34],[144,26]]){for(let off of [-15,15]){
   let X=x+off
   box(X-4.3,0,8.6,y,fade(0,y,'#11112ba0','#171431'))
   for(let a of [X-4,X+4]){steel(a,0,y,.56);arc(X,y-6,8,5,gold+'80',.08)}
   // Leaded lancets keep their mullions sharp even at the tall domes.
   for(let side of [-1,1]){
    let u=X+side*1.28
    box(u-1.19,y-15,2.38,8,fade(y-15,8,'#452260','#194e76'))
    path([u-1.19,y-7,u,y-3.6,u+1.19,y-7],'#263a75')
    for(let j=0;j<5;j++){
     let v=y-14+j*1.67
     path([u-1.18,v,u,v+1.1,u+1.18,v,u,v-1.1,u-1.18,v],'#9474bb',.075)
     diamond(u,v,.26,'#559cca')
    }
    path([u-1.19,y-15,u-1.19,y-7,u,y-3.6,u+1.19,y-7,u+1.19,y-15],gold,.08)
   }
   glow(X,y-9,7,'#5984ff3c')
  }}
  piece(26,86,38,12,12,.48)
 }
 if(L==7){
  // The trunk follows both landings of the central lift.
  for(let side of [-1,1]){
   let trunk=[]
   for(let y=0;y<75;y+=.5)trunk.push(54+side*(4+.042*(74-y)+1.3*Math.sin(y*.17)),y)
   path(trunk,'#0d1b1cae',6)
   for(let i=0;i<18;i++){let aa=[];for(let j=0;j<trunk.length;j+=2)aa.push(trunk[j]+i*.27-2.5+Math.sin(j*.092+i)*.37,trunk[j+1]);path(aa,i%4?'#684d3277':'#9c763f70',.12+r()*.13)}
   for(let [x,y] of [[54+side*(side==1?11:19),50],[54+side*(side==1?16:29),63],[54+side*12,24]]){
    let a=54+side*4
    for(let k=0;k<18;k++){
     let stem=[]
     for(let j=0;j<26;j++){let t=j/25;stem.push(a+(x-a)*t,y-10*(1-t)**2.6+Math.sin(8*t)+.7*Math.cos(k)*Math.sin(t*pi)+(k-9)*.23*(1-t*.85))}
     path(stem,['#2d2019','#544128','#493b26','#40301d'][k%4],.32)
    }
    for(let j=0;j<10;j++){
     let xx=x+r()*10-5,yy=y+1+r()*2
     for(let k=0;k<240;k++){
      let u=r()*pi*2,d=r()**.4
      let v=yy+Math.sin(u)*1.9*d
      disc(xx+Math.cos(u)*d*3,v,r()*.4+.06,(v>yy+1.13?['#678441','#658049','#829a49']:v>yy?['#47713a','#39633b','#466a37']:['#173f2d','#1b4929','#29512d'])[k%3],.1+r()*.21)
     }
    }
    // Only the leafy crown of the bonsai appears on a limb.
    g.save();g.beginPath();g.rect(x-9,y-1,18,7);g.clip()
    // The individual blossoms already use the forest palette.
    art(50,x,y-6.8,12.1,.71,side<0,0,14)
    g.restore()
    hang(52,x,y+.44,7,9,.72)
   }
  }
  for(let [x,y,w] of [[50,73,7],[57,73,7],[48,42,5],[60,42,5]])hang(52,x,y,7,w,.9)
  for(let x of [7,17,38,74,93,110])hang(52,x,H+1,7+r()*13,17,.78)
 }
 if(L==8){
  for(let [x,y,w] of [[28,42,22],[85,51,22],[152,22,32],[194,77,30],[215,34,15]]){
   piece(87,x,y,w*.5,w,.37);glow(x,y+w*.2,w*.43,'#8860ff3b')
  }
 }
 if(L==9){
  for(let [x,y,z] of [[22,65,19],[174,65,19],[98,82,15]]){
   for(let dir of [-1,1]){
    let a=x+dir*(x==98?5.6:4.3)
    box(a-1.44,0,2.88,y,fade(0,y,'#2418359e','#3b1a31fd'));line(a-.83,0,a-.83,y,gold+'66',.08);hang(113,a,y-1,z,4.4,.68,dir<0)
   }
  }
 }
 if(L==10){
  for(let [x,y,w,h] of [[22,46,28,30],[202,46,27,32],[112,42,36,41]]){
   let fire='#ff4612'
   box(x-w*.49,0,w*.98,y,fade(0,y,'#4a151ce3','#1d0c18ee'))
   for(let j=0;j<y;j+=.6)for(let k=0;k<26;k++)box(x-w*.49+k*w*.0375,j,w*.036,.55,r()>.45?'#ffa55407':'#0a040f1e')
   if(y-h>4)for(let k=-2;k<=2;k++){
    let a=x+k*w*.153
    box(a-w*.067,0,w*.134,y-h-2,'#160b19')
    arc(a,y-h-2,w*.134,2.3,'#160b19')
    arc(a,y-h-2,w*.14,2.42,'#975132',.12)
    glow(a,0,6,'#fd561295')
   }
   for(let d of [-1,1]){
    let a=x+d*w*.47
    box(a-w*.108,0,w*.216,y-h+1,fade(0,y-h+1,'#20101f','#6a3334'))
    for(let j=0;j<y-h;j+=1.55)box(a-w*.103,j,w*.206,.1,'#190e1e')
    for(let n=0;n<5;n++)line(x+d*(w*.43-n*.6),y-h+2,x+d*(w*.24-n*.6),y-.6,'#c24f344d',.15)
   }
   for(let j of [.48,.38])arc(x,y-h*.48,w*j*2,h*.45,'#aa633a99',.25)
   for(let x1=x-w*.32;x1<x+w*.4;x1+=w*.16)piece(5,x1,y-h+.5,h*.4,w*.153,.32)
   
   for(let i of [-1,1]){
    let a=x+i*w*.36
    piece(111,a,y-h+1,h*.78,w*.56,.51,i<0)
    piece(113,a+i*.11*w,y-h,h,w*.18,.73,i<0)
   }
   if(x!=112)box(x-w*.56,0,w*1.12,30,fade(0,30,'#180e1ad8','#180e1a00'))
   glow(x,y-h*.4,w*.5,fire+'6a');piece(110,x,y-h*.47,w*.41,w*.41,.79)
   fx(x,y-h*.47+w*.205,'#ff622b','glow',w*.15)
  }
  for(let [x,y,u,v,d] of [[22,46,76,38,14],[151,46,202,46,12],[112,89,78,73,13],[112,89,162,64,15]]){
   chain(x,y-1,u,v-1,d,'#c5684b')
   for(let t of [.27,.5,.73]){
    let a=x+(u-x)*t,b=y-1+(v-y)*t-4*d*t*(1-t)
    hang(118,a,b,5.3,2.55,.79)
    fx(a,b-4.5,'#ff951a','ember',1.1)
   }
  }
 }
}
function structures(){
 const focus=(...v)=>m.focus.unshift(...v)
 if(L==5){
  focus([71,32,'Arco de escarcha'],[106,36,'Baliza boreal'],[180,43,'Salida polar'])
  // The upper edge is the existing side-view arc. Ice hangs from its intrados.
  for(let x of [52,56,86,90,102,110,128,158]){
   let h=x==128?33.5:x==158?43:36
   hang(10,x,h-.5,3.8+r()*2.4,4.6,.91)
  }
  for(let [x,h] of [[6,46],[183,43]])hang(10,x,h-.27,7,11,.76)
  for(let x of [63,68,79,87,92])hang(10,x,16.55,2.9,4.6,.78)
  for(let [a,y] of [[61.8,36],[80.2,36]]){
   rib(a,y,4,'#caf5ff');hang(15,a,y-3,2.5,1.6)
   fx(a,y-4.55,'#ffbd52','glow',1.9)
  }
  for(let [a,b] of [[0,38],[176,190]]){
   let top=x=>x>100?43:x<14?46:46-(x-14)*5/12
   for(let x=a;x<b;x+=.44){
    let k=top(x),h=2+8*Math.pow(.55+.35*Math.sin(x*.88)+r()*.31,2)
    path([x,k-.25,x+.58,k-.25,x+r()*.43,k-h],fade(k-h,h,'#73dcff08','#68d4ffaa'))
    line(x,k-.2,x+.12,k-h*.75,'#bcefff44',.06)
   }
  }
  for(let [a,y] of [[40,36],[59.5,36],[83,36],[128,11.5]])fx(a,y+1.25,'#ffb142','glow',1.15)
  prop(17,102.4,36,4.6);prop(19,128,33.5,4.3)
  prop(12,55,36,3.7);prop(12,10.4,46,3);prop(15,46.8,15,2.4)
  prop(12,84,9,3.8);prop(12,118,10,3.2);prop(19,159,43,6)
  for(let [a,b,h] of [[121,0,7],[36,0,10],[165,0,12],[4,0,11],[181,0,16]]){
   piece(12,a,b,h,h*1.35,.85,a>100);fx(a,b+h*.47,'#83dfff','glow',3)
  }
 }
 if(L==6){
  focus([87,58,'Meridiano'],[144,21,'Galería de Levante'])
  for(let [x,y] of m.domes){
   for(let j of [-1,1]){
    let a=x+j*17.65
    banner(a,y-.84,4.2,8.4,115,.8)
    rib(x+j*10.1,y-1,2.45);hang(48,x+j*10.1,y-3.3,2.65,1.83)
    fx(x+j*10.1,y-5.1,'#6bdaff','glow',1.5)
   }
   disc(x,y-6.5,5.6,'#161937df');ring(x,y-6.5,5.48,gold,.135)
   piece(91,x,y-11.65,10.3,10.3,.9)
   fx(x,y-6.5,'#ffdc91','astro',4.87)
   fx(x+(x>80?-1:1)*14, y+27.22,x>80?'#d594ff':'#91faff','glow',1.65)
  }
  for(let [x,y] of [[87,53],[87,6]]){
   let d=y>50?11.6:8
   piece(117,x,y,d,d,.91)
   piece(91,x,y+d*.28,d*.56,d*.56,.69)
  }
  prop(97,83.5,26,3.6);prop(49,11,14,4.2,true)
  prop(96,43,9,4);prop(90,129,9,5.5)
  // The optical bench replaces the wreck, with an engraved lens between two supports.
  m.items=m.items.filter(([id])=>id!=61&&id!=62)
  for(let x of [154,164])piece(96,x,13,3.6,1.2)
  wheel(159,16.1,2.8)
  for(let i=0;i<12;i++){
   let t=i*pi/6
   line(159,16.1,159+2.32*Math.cos(t),16.1+2.32*Math.sin(t),'#d0a9ff',.042)
  }
  disc(159,16.1,1.13,'#99e8ff99');ring(159,16.1,1.13,gold,.08)
  glow(159,16.1,1.3,'#95edffbb')
  web(152.4,13.96,165.6,13.96,1.36,'#b88c56')
  for(let x of [152.4,165.6])post(x,13,1.02)
  piece(91,159,8,4.6,4.6,.82)
  prop(96,139,10,2.5)
 }
 if(L==7){
  m.items=m.items.filter(([id])=>id!=71&&id!=72)
  prop(58,57.6,43,3.25);prop(55,9,40,1.7)
  focus([54,72,'Copa y raíces'],[26,19,'Mina cubierta'],[94,56,'Vigías'])
  for(let [x,y,w] of [[12,40,10],[97,57,10],[17,80,13],[54,74,10],[54,43,12],[56,7,10],[79,69,7],[34,41,7]]){
   let d=Math.min(y-1,w*.88)
   // Moss and roots below the walking edge, without the miniature floating island.
   for(let j=0;j<w;j+=.4){
    let a=x-w*.5+j,z=y-1.2-(1-Math.abs(a-x)*2/w)*(d*.47+r()*2)
    path([a,y-.3,a+1,y-.3,a+.2,z],r()>.5?'#503e28':'#332b28')
    disc(a,y-.8,.72,r()>.5?'#47622e':'#324129',.58)
   }
   hang(52,x,y-.71,Math.min(d,6),w,.95)
   if(w>=10){hang(52,x-w*.25,y-.73,Math.min(d,4.7),w*.61,.92,true)}
  }
  for(let [x,y,h] of [[26,22,9],[77,21,7]]){
   piece(50,x,y-.9,h,h*1.39,.94,x>50)
   piece(56,x-3,y-6,6,6,.68);piece(56,x+3,y-6,6,6,.68,true)
   hang(52,x,y+.35,4.2,13,.98)
  }
  for(let x of [19,33,69,84]){
   let y=x<40?21:20
   for(let i=-2;i<=2;i++){
    let u=x+i*.42
    for(let j=0;j<24;j++){
     let v=y-.53*j
     line(u+.18*Math.sin(j),v,u+.18*Math.sin(j+1),v-.54,'#57422b',.24)
     if(j%3==0)disc(u+.26,v,.29,'#668039',.12)
    }
   }
   hang(52,x,y+.45,6.1,6.4,.91)
  }
  prop(58,94.15,57,5.4);prop(58,20.8,80,5.5,true)
  prop(39,56.5,74,2.05);prop(55,51,74,2.2)
  prop(55,64,44,2.3);prop(76,32.5,8.5,1.8)
  prop(50,20,58,4.55);prop(55,50.4,43,2.66);prop(58,59.2,7,3.35,true)
  for(let [x,y] of [[42,1],[54,1],[63,1],[15,1],[83,1],[93,1]]){
   piece(53,x,y,2.4,4.6,.9);fx(x,y+1.1,'#db79f7','glow',1.52)
  }
 }
 if(L==8){
  focus([15,61,'Torre de repique'],[114,34,'Bobina central'],[216,48,'Casa de máquinas'])
  // The bell, rotor and storage bank each get their own silhouette.
  m.items=m.items.filter(([id,x,y])=>![18.4,213,219.5,118,111,119,85,53,149,202,200,31,37,159,131].includes(x))
  for(let [x,y,w] of [[15,64,9],[216,54,10],[114,39,8],[115,86,10]]){
   for(let u of [-1,1]){
    let a=x+u*w*.48;rib(a,y,13,'#db8b4c')
    if(x!=115)hang(82,a,y-1,7,2.4,.8,u<0)
   }
   if(x==15){rib(x,y,1.14);hang(7,x,y-.86,8,6.3,.99);fx(x,y-7.5,'#ffbe56','ring',3.5)}
   if(x==216||x==114){
    piece(84,x,y-8,7,7,.93)
    piece(89,x,y-12,4,8,.95)
    fx(x,y-4.7,'#52baff','pulse',2.7)
   }
  }
  for(let [x,y,h] of [[18.5,64,7.4],[53,70,8],[149,74,7.5],[202,68,8],[85,42,8],[111,86,7],[119,86,7],[212.6,54,6.4]]){
   prop(81,x,y,h,false,.91);fx(x,y+h*.83,'#9fc6ff','pulse',1.25)
  }
  for(let [x,y] of [[109,39],[163,41],[31,33],[200,27],[159,8],[131,7],[184,71],[88,24],[37,12],[219.5,54]])prop(86,x,y,3.5)
  for(let [x,y] of [[50,56.5],[27,61],[190,54],[146,39],[184,24],[67,9],[105,27],[92,73]]){
   hang(48,x,y-.72,3.1,1.86);fx(x,y-2.89,'#8fecff','glow',1.37)
  }
  for(let [x,y] of [[58,55],[181,53]])for(let a of [-1,1]){
   let X=x+2.56*a;rib(X,y,11,'#e8a97e')
   for(let i=0;i<23;i++){let z=y-.25-i*.47;box(X-.49,z,.98,.19,i%3?'#c27d47':'#8fe8ff')}
  }
  for(let [a,b,h] of m.caves){
   for(let x of [a+2,b-2]){piece(84,x,h-3.6,3.3,3.3,.85);fx(x,h-2,'#4b95ff','pulse',1)}
   piece(89,(a+b)/2,h,3.1,b-a-2,.8)
  }
 }
 if(L==9){
  focus([9,33,'Ascensor oeste'],[22,58,'Telares de Luna'],[98,60,'Husos de la corona'])
  m.items=m.items.filter(([id])=>![93,92,95,91].includes(id))
  // Thread spools fasten the loom to both faces of the upper walkway.
  for(let [x,y,w,z] of [[22,65,9,20],[174,65,9,20],[22,19,8,12],[174,19,8,12],[98,42,12,18]]){
   let shade=x==22?'#de7476':'#c187f6'
   for(let dir of [-1,1]){
    let a=x+dir*(w*.5-.54)
    rib(a,y-1,z-1)
    for(let i=0;i<3;i++){
     let yy=y-2.1-i*1.36
     box(a-.58,yy-.44,1.16,.93,shade)
     for(let j=0;j<5;j++)line(a-.6,yy+j*.16-.32,a+.6,yy+j*.16-.44,'#692e49',.07)
     for(let k of [-.61,.53])box(a-.74,yy+k,1.48,.17,gold)
    }
   }
   if(x!=98){banner(x,y-1,w*.83,z*.83,42,.97);fx(x,y-5,'#ffa741','glow',2.3)}
  }
  for(let [x,y] of [[59,38],[146,42],[146,69],[49,64]]){
   banner(x,y-.84,4.6,8.2,115,.9)
  }
  for(let [x,y] of [[98,82],[98,68],[98,42]])for(let d of [-1,1]){
   let a=x+d*(y==68?4.2:5.7)
   rib(a,y-1,4.4);hang(35,a,y-5,3.2,2.35,.95)
   fx(a,y-6.45,'#ff9940','glow',1.53)
  }
  // Four distinct instruments sit inside the wheel frames.
  for(let [id,x,y] of [[20,22,19],[97,174,19],[91,174,65],[26,22,65]]){
   piece(id,x,y+2.35,7.35,7.35,.9)
   fx(x,y+6,'#ffe583','astro',3.82)
  }
  m.items=m.items.filter(([id,x])=>![19,177,155].includes(x))
  prop(95,59,38,5.9);prop(96,146,69,5.3)
  prop(97,119,69,3.3);prop(50,49,64,4.5);prop(95,146,42,5.45)
  for(let [a,b,h] of m.caves){
   for(let x of [a+2.2,b-2.2]){hang(7,x,h-1,3.6,2.8);fx(x,h-4.3,'#ffb840','glow',1.2)}
   for(let x=a+2;x<=b-2;x+=4)hang(2,x,h+1.15,2.7,4.3,.85)
  }
 }
 if(L==10){
  focus([112,31,'Rosetón del eclipse'],[112,89,'Catedral'],[22,36,'Órgano oeste'])
  for(let [x,y,w] of [[112,89,14],[112,42,13],[22,46,11],[202,46,11]]){
   piece(117,x,y,w*.9,w,.89)
   piece(110,x,y+w*.31,w*.49,w*.49,.91)
   fx(x,y+w*.555,'#ff5833','ember',w*.22)
   if(y==89)for(let dir of [-1,1])banner(x+dir*5.65,y-1,3.3,11.5,115,.95)
  }
  for(let [x,y,h] of [[78,73,3],[170,63,3],[107,42,3],[117,42,3],[108,8,3],[116,8,3]])fx(x,y+h*.72,'#f57aff','ember',1.45)
  for(let [x,y] of [[46,67],[94,72.5],[146,66],[186,65],[93,40],[180,49],[185,26],[44,20]])banner(x,y-.76,4.1,8.5,115,.9)
  for(let [x,y,d] of [[78,73,1],[170,63,-1],[159,9,-1],[44,20,1],[185,26,-1],[43,43,1],[171,48,-1],[186,65,-1],[62,70,1]]){
   if(y==73||x==170)continue
   prop(44,x,y,4.1,d>0,.78)
  }
  for(let [a,b,h] of m.caves){
   for(let x of [a+1.6,b-1.6]){piece(113,x,h-8.7,8.9,3.55,.89,x>a+2);propOnRock(x,h)}
   function propOnRock(x,y){piece(25,x,y+.08,3,3,.95);fx(x,y+2,'#ff6fc3','ember',1.5)}
  }
  for(let x of [8,28,48,93,131,171,194,218])fx(x,1.28,'#ff642b','ember',3.7)
 }
}
function rigs(){
 // The lift cabin stays centered on the existing shaft. Double chevrons label the two directions.
 distant();for(let [x,b,t] of m.lifts){
  let s=(t+b)*.5,c=L==5?'#99f9ff':L==7?'#baf285':'#ffc75f',hi=t-b>8
  box(x-1.79,b,3.58,t-b,'#0f122053')
  for(let d of [-1,1]){
   let a=x+d*1.7
   line(a,b,a,t-.45,ink,.25);line(a,b,a,t-.45,c,.088)
   wheel(a,t-.97,.49)
   for(let k=b+1;k<t-1.4;k+=1.2)box(a-.13,k,.26,.086,c)
   if(hi){
    let u=x+d*1.95
    line(u,t-1,u,s+2,ink,.13)
    line(u,t-1,u,s+2,gold,.042)
    hang(77,u,s+2,2.8,1.12,.95)
   }
  }
  for(let d of [-1,1]){
   for(let j=0;j<(hi?2:1);j++){
    let y=s+d*((hi?2.25:1.32)+j*.76)
    for(let [color,w] of [[ink,.39],[c,.19]])path([x-.59,y,x,y+.42*d,x+.59,y],color,w)
   }
  }
  glow(x,s,3.1,c+'45')
  for(let d of [-1,1]){
   line(x+1.64*d,s,x+1.64*d,s+1.14,c,.1)
   line(x+1.64*d,s+.97,x+.76*d,s,c,.084)
  }
  box(x-1.95,s-.65,3.9,.65,ink);box(x-1.92,s-.55,3.84,.5,c)
  for(let j=-1.7;j<1.8;j+=.54)line(x+j,s-.5,x+j+.3,s-.09,ink,.225)
  box(x-1.95,s-.13,3.9,.13,'#fffcdc')
  fx(x,s-.18,c,'lift',1.3)
 }
}
function observatory(east,light){
 // local coordinates inside the dome, before balcony faces
 for(let side of [-1,1]){
  art(5,side*15.9,1,12.35,.43,side>0,0,6.2)
  art(5,side*8,1,12.35,.22,side>0,0,6.2)
  art(96,side*19.7,0,5.6,.86,false,0,1.83)
  art(48,side*11.95,10.75,2.85,.87,false,0,1.75)
  line(side*11.95,13.6,side*11.95,15.11,gold,.089)
  glow(side*11.95,11.65,2.3,light+'88')
 }
 art(91,-10,17.18,8.1,.84,false,0,8.1)
 for(let j=0;j<13;j++){let k=j/12*pi;diamond(-10+4.65*Math.cos(k),21.25+4.65*Math.sin(k),.14,gold)}
}
function fascia(x,y,w,t){
 let n=w*.5
 if(t=='e'||t=='m'||t=='h'||t=='i'||t=='r')return
 if(L==5&&t=='b'){
  for(let j=0;j<Math.floor(w*2);j++){
   let a=-w/2+.25+j*.5,z=-.86-.96*(.5+.5*Math.cos(17*j))-.53*Math.sin(j*.72)**2
   path([a-.26,-.43,a+.25,-.43,a+.08,z],'#5a9bd7')
   path([a-.24,-.43,a,-.42,a+.08,z],'#ccfaff')
   line(a+.22,-.48,a+.08,z,'#9dfcff',.03)
  }
 }
 if(L==7&&t=='j'){
  // Living spring cap, preserving the flat launch plane.
  art(57,0,-1.64,1.56,.85,false,0,w*.99)
  for(let d of [-1,1])disc(d*w*.32,-.64,.6,'#ef94ce',.28)
 }
 if(L==8&&t=='p'&&w>=6){
  art(88,0,-.1,1.42,.64,false,0,w-.38)
  for(let d of [-1,1]){box(d*(n-.46)-.2,-1.16,.4,.89,'#784934');disc(d*(n-.46),-.98,.1,gold)}
 }
 if(L==9&&t=='b'&&w>=5)art(2,0,-1.61,1.3,.8,false,0,w-.33)
 if(L==10&&t=='p'&&w>5){
  for(let d of [-1,1]){let a=d*(n-.46);art(27,a,-1.27,1.11,.92,false,0,1.11)}
 }
}

const P=m.P,Q=m.Q, [ex,ey]=P.at(-1)
box(0,0,W,H,dark);let dw=Math.min(W,H*2.34),dh=Math.max(H,W/3.4),dx=(W-dw)/2;g.save();g.scale(1,-1);g.drawImage(A[m.b],dx,-dh,dw,dh);g.restore()
if(dx>0){g.save();g.scale(-1,-1);g.drawImage(A[m.b],-dx,-dh,dw,dh);g.drawImage(A[m.b],-W-dw+dx,-dh,dw,dh);g.restore()}
box(0,0,W,H,fade(0,H,dark+'ef',dark+'24'));for(let j=0;j<12;j++){const x=r()*W;path([x,H,x+2.5,H,x-9,0,x-14,0],fade(0,H,col+'00',col+'12'))}
for(let j=0;j<490;j++){let x=r()*W,y=r()*H;disc(x,y,.012+r()*.032,gold+'77');if(j%5==0)glow(x,y,.31,col+'66')}
g.save();g.globalAlpha=.29
for(let i=0;i<W;i+=5+r()*5){let h=H*(.12+r()*.48);if(L==7||L==2){line(i,0,i-2,h,dark,1.6);for(let j=0;j<20;j++)disc(i-2+r()*5-2.5,h+r()*2,1+r(),dark)}else if(L==5){path([i-3,0,i,h,i+2,h*.5,i+3,0],dark)}else{arch(i,h,5,dark);box(i-2.6,h,5.2,.2,dark)}}
g.restore()
for(let [x,b,t] of m.lifts){
 for(let s of [-1,1]){let q=x+s*1.58;line(q,b,q,t,gold+'9a',.105);ring(q,t,.31,gold,.11)}
 
 for(let y=b+1;y<t-.7;y+=1.35)path([x-.28,y,x,y+.3,x+.28,y],gold,.091)
}
for(let car of m.cars){
 let [x,y]=car[0],[u,v]=car.at(-1)
 if(L==4){let h=Math.max(y,v)+6;let c=(x+u)/2;wheel(c,h,2.25)
 for(let [a,b] of car.slice(1,-1)){line(c,h,a,b+.9,ink,.25);line(c,h,a,b+.9,gold,.078);wheel(a,b+.87,.75)}
 continue}
 post(x,y,6);post(u,v,6)
 for(let d of [6,5.7])line(x,y+d,u,v+d,gold+'a7',.103)
 for(let [q,z,w,k] of car.slice(1,-1)){
 let top=y+6+(v-y)*(q-x)/(u-x)
 for(let f of [-1,1]){line(q+f*w*.34,z,q,top,ink,.15);line(q+f*w*.34,z,q,top,gold+'85',.06)}disc(q,top,.38,ink);ring(q,top,.27,gold,.1)}
}
if(L==8){
 for(let x of [6,115,227]){let h=x==6?63:x==115?69.5:54;steel(x-2,0,h,.69);steel(x+2,0,h,.69);for(let y=0;y<h-4;y+=4){line(x-2,y,x+2,y+4,ink,.25);line(x+2,y,x-2,y+4,ink,.25)}}
 for(let [x,y] of [[35,74],[135,25],[191,60],[70,34]]){art(87,x,y,7,.48);glow(x,y+2,7,'#906aff54')}
 for(let [x,y] of [[15,64],[216,54],[106,7],[114,39],[115,86.5]]){
 let z=x==115?71:0
 for(let u of [-3.6,3.6])steel(x+u,z,y-z,.91)
 for(let i=z;i<y-4;i+=5)path([x-3.5,i,x+3.5,i+4.5,x-3.5,i+4.5,x+3.5,i],ink,.29)
 glow(x,y,7,'#ff8b485a')}
}

if(L==9){
 for(let [x,y] of P.slice(1,-1)){
  wheel(x,y+6,4.7);glow(x,y+6,9,'#ffba4540')
  for(let a of [-1,1]){let p=[]
  for(let i=0;i<=160;i++){let t=i/160;p.push(x+(ex-x)*t+a*Math.sin(t*6*pi),y+6+(ey-y-6)*t*t+a*.65*Math.sin(t*6*pi))}
  path(p,'#ffa22126',.58);path(p,'#ffe4a49f',.084)}
 }
 for(let h of [15,42,68,82]){glow(98,h,9,'#fdb86e61');wheel(98,h-4,3.38)}
 for(let i=0;i<3;i++){let p=[];for(let j=15;j<=82;j+=.1)p.push(98+3.8*Math.sin(j*.6+i*2.09),j);path(p,'#ffe1a870',.113)}
}
if(L==10){
 for(let x of [42,68,154,179]){let y=x<100?68:64;glow(x,y+4,9,"#ffc27648");for(let j=-1;j<=1;j++){let a=x+j*1.7;for(let v=0;v<3;v++){let h=y+3+v*1.5+.75*Math.cos(j*2);path([a-.47,h,a,h+.43,a+.47,h],"#ffe1a392",.1)}}}
 for(let [x,y] of [[22,46],[202,46],[112,89],[112,42]]){
  let top=y+9
  for(let side of [-1,1]){
   let a=x+side*5.65;steel(a,Math.max(0,y-16),top-y+16,1.06)
   path([a-1.15,top-1,a,top+3,a+1.15,top-1],ink)
   line(a,top-1,a,top+3,'#ff956c',.11);glow(a,top,3,'#ff503f85')
   chain(a,top-1,x,y+6,1,'#ff8451')
  }
  for(let i of [3.75,4,4.5])ring(x,y+4.6,i,'#e965499c',.098)
  glow(x,y+4,8,'#ff412b54')
 }
 for(let x of [18,100,139,207]){glow(x,0,19,'#ff4a239e');for(let j=0;j<130;j++){let y=r()*17;disc(x+(r()-.5)*(y*.72+6),y,.06,'#ff9a5299',r()*.22)}}
}
for(let [x,y,w,t] of Q){
 if(t=='c'||t=='r'){
 let v=t=='r'?(w==12?2:2.5):0;g.save();g.beginPath();g.moveTo(x-w/2,y+v);g.lineTo(x+w/2,y-v);for(let j=0;j<y-v;j++)g.lineTo(x+w/2-r()*.68,y-v-j-1);g.lineTo(x-w/2+.36,0);g.closePath();g.clip()
 box(x-w/2,0,w,y+v,fade(0,y+v,ink,dark));for(let i=0;i<w*4;i++){let a=x-w/2+r()*w;path([a,y+v,a+.7,y+v,a+r()*.45,0],r()>.55?col+'13':ink+'48')}
 for(let i=0;i<y+v;i+=.52)for(let j=x-w/2-r();j<x+w/2;j+=1.2)box(j,i,1.16,.49,r()>.7?col+'11':ink+'34')
 for(let i=0;i<w*y*2;i++){let a=x-w/2+r()*w,v=r()*y;path([a,v,a+.1+r()*.39,v+.18,a+.04,v-.48],r()<.5?ink+'46':col+'12')}
 
 g.restore()
 }else if(t=='p'||t=='b'&&[1,2,3,4,6,9].includes(L)){g.save();g.globalAlpha=t=='p'?.92:.65;arch(x,y,w-.3,dark);g.restore()}
 else if(t=='j'){box(x-.31,0,.62,y-.5,fade(0,y,ink+'33','#3e4b32'));glow(x,y,2,col+'55')}
 else if(t=='m'){line(x-w*.96,y-.27,x+w*.96,y-.27,gold+'aa',.055);for(let i of [-1,1]){disc(x+i*w*.96,y-.27,.12,gold);}}
 else if(t=="e"){glow(x,y,w*.63,col+'59');diamond(x,y-1.2,.19,col)}
}
const hues={F:'#cf89ff',G:'#69ff96',D:'#74eeff'}
if(L==5){g.save();g.translate(18,8)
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
g.restore()
}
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
structures();for(let [id,x,y,h] of m.items){if(L==10&&id==28)continue;if([1,25,46,15].includes(id))glow(x,y+h*.7,2,L==1?'#bd5aff9a':'#ffac4399');art(id,x,y-.035,h,.96,id==92)}
if(L==6){
 const bright='#ffe1a1',bronze='#bb804a',frame='#110f22'
 for(let [cx,base] of m.domes){
 let east=cx>80,light=east?'#cc86ff':'#59dfff'
 arch(cx,base,41,dark)
 g.save();g.translate(cx,base)
 function pier(x,y,h,w){
  box(x-w*.58,y,w*1.16,h,ink);box(x-w*.42,y,w*.84,h,'#444575')
  for(let i of [-.36,-.14,.13,.34])box(x+w*i,y,.061,h,i<0?'#979ace':'#282043')
  for(let v of [0,.36,h-.55,h-.22]){box(x-w*.74,y+v,w*1.48,.27,bronze);box(x-w*.74,y+v+.19,w*1.48,.062,bright)}
 }
 box(-20,0,40,16,fade(0,16,'#0a0d22','#232555'))
 for(let x=-16;x<20;x+=8){
  box(x-3.5,0,7,10,fade(0,10,'#1c1b36',east?'#38295b':'#213c63'))
  arc(x,10,7,4,east?'#38295b':'#213c63')
  for(let k of [7,7.44])arc(x,10,k,4,bronze,.093)
  for(let v of [-1,0,1])line(x+v*1.9,0,x+v*1.9,13.45,'#0e10368a',.15)
  for(let y of [3,7,10])line(x-3.5,y,x+3.5,y,'#0f132f9c',.12)
  glow(x,10,6,light+'38')
  pier(x-4,0,15,.88)
 }
 pier(20,0,15,.88)
 for(let j=0;j<300;j++){let a=r()*39-19.5,y=r()*14;disc(a,y,r()*.045,'#fff3ceaa')}
 for(let h of [-1,-.68,-.47]){box(-21,h,42,.24,bronze);box(-21,h+.17,42,.065,bright)}
 observatory(east,light);for(let x of [-20,20]){pier(x,0,16,1.44);glow(x,3,3,light+'84');diamond(x,3,.27,light)}
 wheel(0,6,east?3.7:4.85)
 if(east){art(90,0,.01,8,.69)}else{art(92,0,.02,6.5,.8)}
 // Cúpula segmentada con abertura y telescopio orientado hacia el cielo.
 g.save();g.scale(east?-1:1,1)
 arc(0,15,40,14,fade(15,14,'#11132d',east?'#434886':'#3063a2'))
 for(let i=0;i<420;i++){let a=pi*r(),k=Math.sqrt(r());disc(19.9*k*Math.cos(a),15+13.9*k*Math.sin(a),r()*.064,'#def5ffbc')}
 for(let w of [40,35,25,12]){
  arc(0,15,w,14,ink,.69);arc(0,15,w,14,bronze,.46);arc(0,15,w-.23,13.9,bright,.092)
 }
 for(let y of [17,20,23,26]){
  let a=20*Math.sqrt(1-((y-15)/14)**2)
  line(-a,y,a,y,'#c6c5fd4f',.071)
 }
 glow(-7,24,8,light+'68')
 path([-2,29,4,28.9,14.6,15,5.1,15],ink)
 path([-2,29,5.1,15,14.6,15,4,28.9],gold,.23)
 g.save();g.translate(2,16.5);g.rotate(.72)
 box(-2,-1.3,18,2.6,ink);box(-2,-1,18,2.05,fade(-1,2,'#352753','#868ab5'))
 for(let k of [-2,1,10,12,15.5]){box(k,-1.5,.64,3,bronze);box(k,-1.5,.14,3,bright)}
 disc(16.18,0,.59,bright,1.57);disc(16.28,0,.52,light,1.4);glow(16,0,4.8,light+'b7')
 g.restore()
 for(let x of [-20,20]){pier(x,15,2.35,1.25);path([x-1,17.32,x,20.2,x+1,17.32],bronze);diamond(x,20.18,.17,bright)}
 for(let y of [14.85,15.51,16]){box(-21,y,42,.44,frame);box(-21,y+.22,42,.21,bronze);box(-21,y+.36,42,.06,bright)}
 for(let i=-20;i<=20;i+=2)diamond(i,15.65,.22,light)
 pier(0,28.87,1.55,1.9);ring(0,31.23,.95,gold,.11);diamond(0,31.23,.41,bright);glow(0,31.23,2,light+'a8')
 g.restore();g.restore()
 }
 for(let [x,y,w,t] of Q)if(t=='h'){
 box(x-w/2,y-.44,w,.44,frame);box(x-w/2,y-.3,w,.2,bronze);box(x-w/2,y-.11,w,.11,'#fff8b6')
 for(let f of [-1,1]){let a=x+f*(w/2-.28);diamond(a,y-.42,.12,bright);line(a,y-.34,a-f*.45,y-.82,bronze,.11)}}
}
rigs();for(let [x,y,w,t] of Q){
if(t=="h")continue;
if(L==10&&t!='r')box(x-w/2,y-.9,w,3.1,fade(y-.9,3.1,'#120723b8','#12072300'))
g.save();g.translate(x,y);if(t=='r')g.transform(1,-(w==12?4:5)/w,0,1,0,0)
if(t=='m'&&L==8){for(let i=-1;i<=1;i+=2)disc(i*(w/2-.41),-.67,.26,gold)}
fascia(x,y,w,t);let s=w/2,mobile='m<>j'.includes(t),frost=L==5,trim=t=='e'?'#97f8ff':mobile?'#ffdb6d':col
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
 let h=5.5
 for(let v=0;v<2;v++){let z=y+h*v+1;glow(x,z,2.28,C+'99');disc(x,z,.75,ink,1.05);for(let i of [.24,.41,.62,.71]){g.beginPath();g.ellipse(x,z,i,i*1.36,-.09,0,pi*2);g.strokeStyle=i==.62?'#f7dbff':C;g.lineWidth=i==.62?.087:.055;g.stroke()}
 for(let k of [-1,1]){box(x+k*1.26-.33,z-1,.66,.11,C);diamond(x+k*1.27,z-.62,.1,C)}}
 for(let i=2.3;i<h-.2;i+=.6){path([x-.26,y+i,x,y+i+.26,x+.26,y+i],C,.08)}
 continue}
 let roof=[...m.caves].sort((a,b)=>a[2]-b[2]).find(([a,b,h])=>x>=a&&x<=b&&y<h)?.[2]||y+7
 glow(x,y+1.5,4,C+'51')
 if(type=='D'){
 let low=.77;box(x-1.12,y+low,2.24,roof-y-low,ink)
 for(let k=y+low+.15;k<roof-.51;k+=.64){box(x-1.03,k,2.06,.56,dark);box(x-.87,k+.04,1.73,.08,C+'56');box(x-.84,k+.17,.84,.27,C+'1a')}
 for(let i of [-1.03,1.03])line(x+i,y+low,x+i,roof-.94,C+'ad',.062)
 box(x-1.25,y+low,2.5,.16,C)
 let dir=1;for(let s of [-1,0,1]){let a=x+s*.56;path([a-.15*dir,y+.14,a+.1*dir,y+.38,a-.15*dir,y+.61],C,.085)}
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

portal(ex,ey,3.7,[3,7,10].includes(L)?'#ff6144':'#6ff9ff');
let liquid=[1,2,3,4,5,7,10].includes(L);let cc=L==3||L==10?'#ff481c':col;
box(0,0,W,3.4,fade(0,3.4,ink,ink+'00'))
if(liquid){box(0,0,W,1,fade(0,1,dark,cc+'aa'));for(let i=0;i<W*16;i++){let a=r()*W,v=r();line(a,v,a+r()*.87,v,r()>.5?cc+'99':'#fff8cc55',.028)}for(let j=0;j<W;j+=4)glow(j,1,3,cc+'36')}
for(let x of [0,W])for(let i=0;i<55;i++){let a=x+(x?-1:1)*r()*4.3;let h=r()*4*(1-Math.abs(x-a)/4.5);path([a-.64,0,a+.33,0,a+.22,h],ink+'d7');if([1,2,4,7].includes(L))disc(a,h,.5,ink+'d0',.23)}
return {m,img:canvas.toDataURL('image/jpeg',.94)}
}
