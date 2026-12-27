// Stage space is 1000 x 440. All motion is sampled from the playhead, including particles.
const tau=2*Math.PI, {sin,cos,PI,abs,pow}=Math, ground=346, target=236
const clamp=x=>Math.max(0,Math.min(1,x)), mix=(a,b,t)=>a+(b-a)*t
function ease(x){x=clamp(x);return x*x*(3-2*x)}
function windowed(x,start,end){return ease((x-start)/(end-start))}
function canvas(w,h){const el=document.createElement('canvas');el.width=w;el.height=h;return el}
const sprites=[]
// Joint guides in sheet pixels. Pieces inherit the original silhouette and rotate about local pins.
const joints={
 0:[[461,225,401,222,445,209,463,227,431,283,401,280],[494,230,487,222,539,219,543,265,507,262],[448,277,398,264,436,260,454,282,434,329,398,329],[492,276,473,264,514,265,527,330,478,330]],
 1:[[710,165,661,162,762,162,760,204,663,204]],
 2:[[1028,222,1005,209,1037,190,1062,202,1062,247,1011,251,1004,240]],
 11:[[2536,853,2516,830,2580,818,2580,919,2543,917,2520,893,2528,875,2511,870]],
 3:[[1168,241,1137,162,1185,162,1186,218,1178,232,1179,244,1137,250]],
 4:[[1767,485,1631,393,1766,393,1765,458,1779,476,1753,496,1630,481],[1771,465,1760,441,1780,392,1822,393,1819,461,1775,470]],
 7:[[2466,470,2383,389,2557,389,2557,478,2383,478]],
 8:[[1716,921,1636,869,1692,868,1727,930,1641,971]],
 9:[[1935,872,1880,872,1922,852,1942,872,1921,955,1880,968],[2030,873,2005,855,2080,849,2080,962,2026,938]],
 10:[[2206,942,2144,924,2310,924,2310,976,2144,976]],
 12:[[1743,663,1661,601,1811,601,1810,675,1742,661,1711,677,1699,667]],
 15:[[2478,662,2371,603,2453,603,2497,671,2421,700,2370,683]],
 17:[[1951,249,1896,166,1940,166,1952,242,1939,298,1896,299],[2017,237,2006,166,2080,166,2080,300,2039,296,2012,259]],
 18:[[2196,222,2141,201,2184,197,2200,224,2181,321,2141,325],[2265,220,2261,191,2316,188,2316,324,2276,327]],
 20:[[464,687,406,683,452,666,576,676,574,754,458,739]],
 22:[[980,678,973,662,1011,632,1047,656,1047,750,980,734]],
 24:[[454,867,381,817,444,817,465,868,430,891,380,881],[531,863,528,818,581,817,581,880,529,885],[422,915,381,918,425,908,455,923,452,966,381,972]],
 25:[[703,881,632,820,808,820,808,881,715,892,633,873]],
 26:[[959,901,851,835,945,876,1040,923,1044,960,976,932,850,863]],
 27:[[1240,929,1221,888,1298,886,1299,972,1209,972,1204,937,1224,938,1228,920,1217,910]],
 31:[[1198,1053,1120,1053,1197,1053,1188,1189,1120,1189],[1203,1053,1197,1053,1290,1053,1290,1189,1188,1189]],
 34:[[904,453,879,390,914,390,916,448,928,467,918,481,909,548,880,548]],
 36:[[457,1304,394,1243,499,1243,484,1305,452,1337,395,1348]],
 39:[[1220,1311,1233,1242,1288,1242,1288,1381,1229,1367,1204,1319]],
 43:[[2467,1071,2409,1064,2466,1064,2468,1114,2440,1190,2409,1190],[2470,1071,2472,1064,2534,1064,2534,1190,2492,1190,2467,1113]],
 44:[[1711,1316,1650,1244,1701,1244,1714,1313,1702,1364,1650,1350],[1767,1309,1777,1243,1825,1243,1825,1359,1779,1342]],
 45:[[1966,1314,1882,1243,1954,1243,1967,1315,1950,1377,1882,1383],[1999,1314,2013,1243,2080,1243,2080,1380,2012,1374]],
 46:[[2198,1299,2121,1243,2188,1243,2202,1295,2181,1334,2121,1328],[2260,1298,2250,1243,2338,1243,2338,1331,2285,1333]],
 47:[[2516,1320,2511,1241,2528,1241,2528,1371,2510,1371]]
}
function prepare(sheet){
 entries.forEach(({box:[x,y,r,b,flip],mask},id)=>{
  let w=r-x,h=b-y,art=canvas(w,h),c=art.getContext('2d'),row=0
  const spans=atob(mask)
  for(let i=0;i<spans.length;){
   const a=spans.charCodeAt(i++)
   if(a===255)row++
   else c.fillRect(a,row,spans.charCodeAt(i++)-a,1)
  }
  c.globalCompositeOperation='source-in'
  c.drawImage(sheet,x,y,w,h,0,0,w,h)
  const parts=[]
  for(const [px,py,...poly] of joints[id]||[]){
   let path=new Path2D()
   for(let j=0;j<poly.length;j+=2)path.lineTo(poly[j]-x,poly[j+1]-y)
   path.closePath()
   const limb=canvas(w,h),ctx=limb.getContext('2d')
   ctx.clip(path);ctx.drawImage(art,0,0)
   c.globalCompositeOperation='destination-out';c.fill(path)
   parts.push({image:limb,x:px-x,y:py-y})
  }
  sprites.push({art,w,h,flip,parts})
 })
}
let ctx
function local(x,y,angle,fn,sx=1,sy=1){
 ctx.save();ctx.translate(x,y);ctx.rotate(angle);ctx.scale(sx,sy);fn();ctx.restore()
}
function fade(a,fn){ctx.save();ctx.globalAlpha*=clamp(a);fn();ctx.restore()}
function oval(x,y,w,h,c){ctx.beginPath();ctx.ellipse(x,y,w,h,0,0,tau);ctx.fillStyle=c;ctx.fill()}
function path(pts,c,width=0){
 ctx.beginPath();for(let i=0;i<pts.length;i+=2)ctx.lineTo(pts[i],pts[i+1])
 if(width){ctx.lineWidth=width;ctx.strokeStyle=c;ctx.stroke()}
 else {ctx.closePath();ctx.fillStyle=c;ctx.fill()}
}
function glow(x,y,r,c,power=1){
 if(r<=0)return
 let g=ctx.createRadialGradient(x,y,0,x,y,r)
 g.addColorStop(0,c);g.addColorStop(1,c+'00')
 ctx.save();ctx.globalCompositeOperation='lighter';ctx.globalAlpha*=clamp(power);oval(x,y,r,r,g);ctx.restore()
}
function circle(x,y,r,c,width=2,flat=1){
 if(r<=0)return
 ctx.beginPath();ctx.ellipse(x,y,r,r*flat,0,0,tau);ctx.strokeStyle=c;ctx.lineWidth=width;ctx.stroke()
}
function gem(x,y,r,c){path([x-r,y,x,y-r*1.6,x+r,y,x,y+r*1.6],c);path([x-r,y,x,y-r*1.6,x,y+r*.9],'#ffffffb0')}
function burst(x,y,a,c,n=24,reach=95){
 if(a<=0||a>=1)return
 fade(1-a,()=>{for(let j=0;j<n;j++){
   let ang=j*2.4,d=reach*(.4+.6*sin(j*7)**2),t=1-(1-a)**2
   let xx=x+d*cos(ang)*t,yy=y-d*abs(sin(ang))*t+reach*.39*a*a
   gem(xx,yy,2+j%4,c);glow(xx,yy,12,c,.6)
 }})
}
function mote(x,y,r,c){
 glow(x,y,r*3.3,c,.65);oval(x,y,r,r,c);oval(x-r*.16,y-r*.15,r*.68,r*.68,'#fff7d7');circle(x,y,r+4,c,1.4)
}
function missile(x,y,r,c,angle=0){
 local(x,y,angle,()=>{path([0,-r,-6*r,0,0,r],c+'75');path([0,-r*.6,-4*r,0,0,r*.6],'#fff9ccaa');mote(0,0,r,c)})
}
function bolt(x,y,u,v,c,t,k=12){
 let pts=[]
 for(let j=0;j<=k;j++)pts.push(mix(x,u,j/k),mix(y,v,j/k)+sin(j*13+t*50)*sin(j*PI/k)*14)
 path(pts,c+'48',18);path(pts,c,6);path(pts,'#fffce5',2)
}
function beam(x,y,u,v,c,r=7){
 path([x,y,u,v],c+'43',r*4);path([x,y,u,v],c,r*1.6);path([x,y,u,v],'#fffbe8',r*.58);glow(x,y,43,c);glow(u,v,33,c)
}
function rig(id,x,y,h,rotation=0,sx=1,sy=1,pose=()=>[0]){
 const sp=sprites[id],scale=h/sp.h
 local(x,y,rotation,()=>{
  const draw=(image)=>ctx.drawImage(image,-sp.w/2,-sp.h/2)
  draw(sp.art)
  sp.parts.forEach((limb,j)=>{
   let [a,dx=0,dy=0,roll]=pose(j)
   if(a==null)return
   if(roll!=null){
    const f=clamp(roll*1.2)
    if(f===1)return
    a=f*tau*1.7;dx=f*640;dy=-4-9*abs(sin(f*PI*4))
   }
   const px=limb.x-sp.w/2,py=limb.y-sp.h/2
   local(px+dx,py+dy,a,()=>ctx.drawImage(limb.image,-limb.x,-limb.y))
  })
 },(sp.flip?-1:1)*scale*sx,scale*sy)
}
const durations=[
// anticipation, active attack, recovery in seconds
[1.12,.63,1.22],[1.42,1.14,1.02],[1.24,.68,1.14],[1.05,1.35,1.12],
[1.03,.93,.92],[1.1,.95,.91],[1.5,.67,1],[1.18,.87,1.05],
[.89,1.08,.84],[1.18,1.16,.96],[.82,1.31,.97],[1.06,.93,.9],
[1.08,.64,.91],[1.16,.78,.88],[.94,.79,.96],[.84,1.25,.9],
[.85,.95,.91],[1.03,.69,.88],[.95,1.3,.81],[.93,1.1,.77],
[.76,.54,.81],[.8,1.12,.85],[.76,.91,.78],[.8,.82,.75],
[1.03,.85,.79],[.71,.87,.83],[.75,1.04,.85],[.77,1.16,.81],
[.85,1,.78],[.86,.79,.81],[.74,.75,.8],[.86,.75,.86],
[.72,.68,.85],[.85,.99,.79],[.82,.93,.76],[.8,1.02,.73],
[.68,1.22,.62],[.64,.83,.65],[.72,1.03,.69],[.64,1.12,.64],
[.72,.68,.65],[.59,1.06,.73],[.66,.88,.68],[.74,.75,.69],
[.78,1.02,.7],[.69,.77,.73],[.67,.82,.74],[.61,.94,.73]]
const sum=a=>a.reduce((x,y)=>x+y,0)
const palette=['#ffc067','#9be9ff','#ff954f','#e690ff','#8aeeff','#c6d9ff','#83eaff','#81cdff','#cb80ff','#b6f767','#ffcd70','#ff82ca']
const heights=[160,144,190,172,145,147,148,156,145,173,137,176,166,140,143,146,150,161,184,141,159,126,161,147,141,127,146,152,149,142,124,148,163,142,171,171,158,144,148,164,151,169,158,162,157,172,166,161]
const floating=new Set([1,4,5,6,13,19,21,23,24,28,29,30,31,33,35,37,40,41,45])
function clock(id,t){
 const [a,b,d]=durations[id],p=clamp(t/a),q=clamp((t-a)/b),r=clamp((t-a-b)/d)
 return {p,q,r,w:ease(p)*(1-ease(q*4)),hit:sin(q*PI),end:ease(r),phase:t<a?0:t<a+b?1:2}
}
function weapon(x,y,angle,type,c){
 local(x,y,angle,()=>{
  path([0,0,112,0],'#241820',12);path([0,0,112,0],'#b98858',7)
  if(type===47){circle(113,0,18,c,4);gem(113,0,11,c)}
  else if(type===2){
   for(let i=0;i<8;i++)local(110,0,i*PI/4,()=>path([12,-9,33,0,12,9],'#ded0b0'))
   oval(110,0,22,22,'#403742');circle(110,0,19,'#bcaa8f',6);gem(110,0,8,c)
  }else{
   path([87,-28,125,-30,137,-18,137,23,94,29,84,18],'#483a44')
   path([91,-23,126,-24,132,17,96,23],'#af9d92');gem(113,0,11,c)
  }
  oval(0,0,13,12,'#493841');circle(0,0,11,'#aa9278',3)
 })
}
function playEnemy(id,t,study){
 const {p,q,r,w,hit,end,phase}=clock(id,t), live=phase===1
 const colour=palette[id>>2], fire='#ff8d43',ice='#9cefff',violet='#c577ff'
 const a=ease(p),punch=ease(q*3)*(1-end),back=1-end, h=heights[id],grounded=!floating.has(id)
 let x=705,y=ground-h/2+4,sy=1+.018*sin(t*5),sx=1,rot=0,alpha=1
 const breath=sin(t*5), wing=sin(t*10)
 if(!grounded)y=172+7*breath
 let pose=()=>[0],extra=()=>{},behind=()=>{}
 // Each attack owns one envelope. Moving emitters are sampled in world coordinates.
 switch(id){
 case 0: case 8: case 16: case 22: {
  let d=id===0?480:id===22?430:555,run=id===16?q:ease(q)
  x+=35*w-d*run;rot=-.16*w-.18*hit+.18*windowed(q,.82,1)*back
  sy-=w*.23+hit*.11;sx+=.14*hit
  pose=j=>j>=2?[(j===2?1:-1)*.38*sin(q*18)*hit,0,-Math.max(0,(j===2?1:-1)*sin(q*18))*14]:
   [(j?1:-1)*(.28*w+.27*sin(q*18)*hit-.28*punch)]
  if(id===8)pose=()=>[.06*sin(t*67),5*hit*sin(t*71)]
  if(id===16)y+=4*hit
  behind=()=>{if(live)for(let j=0;j<12;j++)path([x+15,y-48+j*8,x+(85+70*sin(j*432)**2)*hit,y-48+j*8],colour+'85',1+j%3)}
  extra=()=>{burst(x,ground,p*.87,colour,10,44);if(q>.77)burst(x,ground,(q-.77+r)*2,colour,22,105)}
  if(r>0){alpha=1-windowed(r,.2,.46)+windowed(r,.55,.91);if(r>.5)x=705}
  break}
 case 1:{
  const theta=-sin(t*5.31)*(.12+.5*a)*back
  x+=155*sin(theta);y=14+155*cos(theta);rot=-theta
  behind=()=>{path([705,0,x,y-20],'#a27a47',4);for(let j=0;j<13;j++)circle(mix(705,x,j/13),mix(0,y-20,j/13),4,'#f7d499',1.3)}
  extra=()=>{if(live)missile(mix(615,172,q),145+184*q-526*q*(1-q),16,colour,PI- Math.atan((1230*q-433)/458))}
  break}
 case 2:case 11:case 47:{
  const blow=ease(q*3.7),swing=a*(1-end),strike=blow*back
  rot=.1*w-.17*strike;sy-=.22*strike;sx+=.08*strike
  pose=()=>[null]
  extra=()=>{
   const grip=x-40,base=ground-84
   path([x-17,y-6,grip,base],'#372933',18)
   path([x-17,y-8,grip,base],'#987657',11)
   weapon(grip,base,3.5+1.03*swing-1.99*strike,id,colour)
   if(q>.23){
    let z=clamp((q-.23)/.77)
    burst(x-142,ground,z,colour,30,119)
    if(id===11 && live)for(let j=0;j<6;j++)gem(x-132-z*570+j*15,ground-17,19-j*2,fire)
    if(id===47 && live)circle(x-140,ground,610*z,colour,6*(1-z)+1,.085)
   }
  };break}
 case 3:rot=-.1*w;pose=()=>[-.53*a*back];extra=()=>{
   let pool=clamp(q*1.35)
   if(q>0)fade(1-end,()=>{oval(499,ground-2,147*pool,11,fire+'ae');circle(499,ground-2,147*pool,'#fff3b4',2,.085)
    for(let j=0;j<13;j++)glow(499+pool*125*sin(j*43),ground-6+6*sin(t*11+j),18,fire,.39)
    if(q<.68)missile(616-117*q/.68,213+128*(q/.68)**2,7,fire,1.9)})
  };break
 case 4:case 5:{
  const dive=ease(q)
  x+=52*w-604*dive; y=id===4?143-60*w+132*dive+44*hit:227-15*w+47*dive
  rot=id===4?-.49*hit:.27*hit;sy+=id===4?-.24*hit:-.79*abs(sin(q*3*PI))
  pose=j=>[(j?1:-1)*(.26*wing-.35*w+.58*hit)]
  if(r){x=mix(101,705,end);y=mix(y,id===4?143:227,end)-89*sin(PI*r);sx=-1}
  behind=()=>{if(live)for(let j=0;j<21;j++)fade(1-j/21,()=>oval(x+j*9,y-j*(id===4?3:0)+12*sin(t*10+j),19,6,'#cff6ff71'))}
  break}
 case 6:case 17:case 20:case 40:{
  x+=19*sin(q*PI*2)*hit+22*ease(q*8)*back; y=id===6?186:y
  if(id===6){y=248+8*breath;sx=sy=1+.25*w-.13*hit;x+=4*w*sin(t*53)}
  if(id===40)rot=PI*2*a
  if(id===17)pose=j=>[(j?1:-1)*(.16*w+.11*wing)]
  if(id===20)pose=()=>[-.31*w+.12*hit,10*w]
  extra=()=>{
   let u=x-(id===6?0:39),v=id===20?y+12:y
   glow(u,v,53*w,colour)
   if(!live)return
   if(id===6)bolt(u,v,60,v,'#ffdd81',t,19)
   if(id===17)beam(u,v,35,v,ice,4*hit+.4)
   if(id===20)local(u-661*q,v,0,()=>{path([44,0,-54,0],colour,5);path([-38,-9,-62,0,-38,9],'#fff6d6')})
   if(id===40){beam(u,v,388,ground,colour,7*hit);beam(388,ground,66,85,colour,7*hit);burst(388,ground,q,colour)}
  };break}
 case 7:case 23:case 28:case 35:{
  if(id===7){rot=.14*sin(11*t)*w;pose=()=>[tau*2*a+tau*2*ease(q)]}
  if(id===23)rot=tau*(a+ease(q))
  if(id===28)rot=.38*w+.32*sin(q*26)*back
  if(id===35){x=565;rot=-t*2;sy=sx=.9+.1*cos(t*14)}
  behind=()=>{
   if(id===35)for(let j=0;j<42;j++){
    let f=(t*.73+j*.427)%1, rad=450*(1-f)**2+18,ang=j*3+f*2
    gem(x+rad*cos(ang),y+.55*rad*sin(ang),4*f,colour)
   }
   if(live)for(let j=0;j<(id===28?4:2);j++){
    let f=clamp(q*1.5-j*.17)
    fade(1-f**4,()=>circle(x,y,id===35?480*(1-f):f*600,colour,4,.72))
   }
  };break}
 case 9:{
  sy-=.15*w;rot=-.15*hit;pose=j=>[(j?-1:1)*(.62*w-.34*hit)]
  extra=()=>{for(let j=0;j<2;j++){
   let f=clamp((q-j*.1)*1.1),u=mix(x-70+j*132,122+j*222,f),v=209+110*f-(j?454:710)*f*(1-f)
   if(q<1)fade(a,()=>local(u,v,6*f,()=>{path([-22,6,-14,-16,9,-23,23,-7,16,19,-8,22],'#654339');path([-19,4,-11,-14,8,-19,13,-4,-2,6],'#d8b080')}))
   burst(u,ground,f===1?r:0,fire)
  }};break}
 case 10:x+=33*w-545*sin(q*PI);rot=-.18*sin(q*tau);pose=()=>[0,0,2*sin(t*40)]
  extra=()=>burst(127,ground,clamp((q-.48)*3),fire);break
 case 12:x-=88*punch;rot=.23*w-.46*punch;sy+=w*.12-.18*punch;pose=()=>[.36*w-.28*hit]
  extra=()=>{if(live)burst(x-85,y,clamp(q*2),colour,13,65)};break
 case 13:case 36:{
  let z=ease(q*4);sx=sy=1+w*(.3+.08*sin(t*20));alpha=1-z+end
  if(id===36){sy*=1-.64*z*back;pose=()=>[.16*w,-6*w]}
  extra=()=>{if(q>0)fade(back,()=>{
   const cy=id===36?ground-33:y
   for(let j=0;j<33;j++){
    let f=j*2.4,dist=(id===36?151:232)*ease(q),u=x+dist*cos(f),v=cy+dist*sin(f)*(id===36?.4:.74)
    if(id===36){oval(u,v,24+7*sin(j),18+9*cos(j),'#83cf4942');glow(u,v,46,'#b0e953',.14);gem(u,v,3,'#f3ffc2')}
    else gem(u,v,4+3*sin(f),colour)
   }
   if(id===13)circle(x,y,232*ease(q),colour,3,.74)
  })};break}
 case 14:rot=.25*w-.32*hit;extra=()=>{
  const pts=[]
  for(let j=0;j<=35;j++){
   let f=j/35,ang=f*11+q*4
   let u=x-15-f*440*hit+41*sin(ang)*(1-hit),v=ground-24-f*67-54*sin(f*PI)+46*cos(ang)
   pts.push(u,v)
   if(j%4===0)path([u-7,v,u,v-21,u+6,v],'#dbc477')
  }
  path(pts,'#17201e',14);path(pts,'#8baf45',8);path(pts,'#dae46a',2)
 };break
 case 15:sy-=.32*w;rot=-.14*hit;pose=()=>[.18*w]
  extra=()=>{if(live){const f=q<.54?q/.54:(q-.54)/.46
   missile(645-q*559,331-(q<.54?85*(1-f):0)-(q<.54?470:390)*f*(1-f),14,'#bfee78',PI-.5+f)
   burst(343,ground,clamp((q-.54)*5),colour)}}
  break
 case 18:y-=a*235*back;alpha=1-a+end
  extra=()=>{if(live)for(let j=0;j<3;j++){
   let u=202+169*j,f=clamp((q-j*.19)*1.7)
   circle(u,ground,56,ice,2,.1)
   if(f<1)local(u,-60+360*f*f,0,()=>{path([-33,-36,35,-32,32,15,0,49,-31,25],'#6bb5ee');gem(0,0,30,ice);path([-32,-33,-21,21,0,48,1,-23],'#fff9')})
   else burst(u,ground,clamp((q-j*.19-.58)*4),ice)
  }};break
 case 19:sx=1-.29*w;rot=.22*sin(t*25)*hit
  extra=()=>{if(live)for(let j=0;j<13;j++){
   let u=675-((q*1.5+j*.31)%1)*655,v=152+j*14
   path([u,v,u+47,v+2,u+112,v-8],ice+'bc',2+j%3)
  }};break
 case 21:{
  const beat=abs(sin(q*tau));sy-=.16*beat
  extra=()=>{
   rig(20,852,ground-53,111,.06*sin(t*21),1,1+hit*.09*sin(t*24))
   for(let j of [-1,1])local(x+j*78,y-20,(-.81+.89*beat)*j,()=>{
    path([0,0,-51*j,-47],'#e0b87b',9);mote(-51*j,-47,12,colour)})
   if(live)for(let k of [0,.5]){let z=clamp((q-k)*2);fade(1-z,()=>circle(x,y,260*z,colour,5,.6))}
  };break}
 case 24:{
  x-=447*a*back;y=106-20*hit;pose=j=>j===2?[null]:[(j?1:-1)*.26*wing]
  extra=()=>{if(q<1||r<.55){
   let v=156+155*(q*q)*(1-ease(r*2))
   path([x,134,x,v],'#242139',7)
   for(let z=139;z<v;z+=10)circle(x,z,5,'#dddcca',2)
   path([x-19,v-18,x+19,v-18,x,v-18,x,v+23],'#beb6a2',7)
   path([x-32,v-4,x-22,v+16,x,v+23,x+22,v+16,x+32,v-4],'#8e8278',9)
   burst(x,ground,r*3,colour)
  }};break}
 case 25:x+=18*hit;pose=()=>[-.21*w,14*hit]
  extra=()=>{if(live)for(let j=0;j<2;j++)missile(640-619*q,268+j*49,13,fire,PI)};break
 case 26:rot=.2*w-.17*hit;pose=()=>[-.23*w,.8*breath]
  extra=()=>{
   let u=x-66-485*clamp(q*1.85)*(1-windowed(q,.57,1))
   if(!live&&p>.45)fade(w,()=>path([x-72,y,126,y],colour,2))
   if(live){path([x-50,y,u,y],colour,2);path([u+42,y-10,u,y,u+42,y+10,u+29,y],'#ece4cc')}
  };break
 case 27:rot=.12*w-.16*hit;pose=()=>[0,0,0,r>.78?0:q]
  extra=()=>{if(live) {
   const z=sin(clamp(q*3.7)*PI)
   path([x+30,y+21,x+33-z*42,y+41,x+12-z*48,y+61],'#181423',17)
   path([x+30,y+21,x+33-z*42,y+41,x+12-z*48,y+61],'#7c793c',11)
  }}
  behind=()=>{if(live)burst(x-127,ground,q,fire,11)}
  break
 case 29: x-=431*punch;rot=.32*sin(t*18)*hit
  behind=()=>{if(phase<2)fade((.18+.22*sin(t*18)**2)*a,()=>rig(id,target,ground-72,h))
   if(q>.47)burst(target,ground,clamp((q-.47)*2.2),colour,29,147)}
  y+=96*punch;break
 case 30:{
  x+=12*sin(t*37);y+=17*cos(t*41)
  extra=()=>{path([231,ground,231,208],'#342841',17);path([228,ground,228,208],'#e5ac67',4);oval(231,207,14,14,'#ddb679')
   if(live)bolt(x,y,232,207,ice,t,27)}
  break}
 case 31:{
  const theta=1.04*cos(t*tau/sum(durations[id]))
  x=510+286*sin(theta);y=286*cos(theta);alpha=0
  extra=()=>{
   const sp=sprites[id]
   local(510,0,0,()=>ctx.drawImage(sp.art,-sp.w/2,-8))
   for(let n=0;n<2;n++){
    const angle=(n?theta:-theta*.86),u=510+286*sin(angle),v=286*cos(angle)
    path([510,4,u,v],'#231623',12);path([510,4,u,v],'#c88c5a',6)
    const cx=n?1237:1155
    local(u,v,-angle+(n?-.35:.35),()=>ctx.drawImage(sp.parts[n].image, cx-1120-32,86,64,68,-45,-44,90,94))
    glow(u,v,69,colour,n?.19:.07)
   }
  };break}
 case 32:x-=378*punch;alpha=1-.89*w;rot=.22*w-.25*hit
  extra=()=>{burst(x,y,w,violet,16)
   if(live){ctx.beginPath();ctx.arc(x,y,121,1.6+q*2.1,2+q*3);ctx.strokeStyle='#ffe8c4';ctx.lineWidth=17*hit;ctx.stroke();glow(x-98,y,72,violet,hit)}};break
 case 33:rot=tau*a;extra=()=>{
   if(!r){let u=x+114*cos(tau*p)-697*q,v=y+114*sin(tau*p)+97*q+61*sin(PI*q)
    missile(u,v,17,violet,PI-.18)}
  };break
 case 34:rot=.11*w;pose=()=>[.16*w]
  extra=()=>{if(live){
   const v=152+6*sin(t*38),u=x-43
   path([u,y,43,v,43,ground],'#160825b8');path([43,v,u,y,43,ground],violet,3)
   glow(u,y,64,violet,.86)
  }};break
 case 37:sx+=.19*w;sy+=.14*sin(22*t)*w;x=522
  extra=()=>{if(live)for(let j=0;j<4;j++){
   let ang=j*PI/2;missile(x+353*q*cos(ang),y+353*q*sin(ang),14,'#ff7387',ang)
  }};break
 case 38:extra=()=>{for(let dir of [-1,1]){
  let u=x+dir*(51+147*a*back),v=y-4
  path([x+dir*34,y,u,v],'#42273f',12);path([x+dir*34,y,u,v],'#b08a6e',4);mote(u,v,12,colour)
  if(live){let z=u+3*sin(37*t);beam(z,52,z,ground,colour,7);path([z-21,52,z+21,52,z+21,ground,z-21,ground],colour+'4d')}
 }};break
 case 39:pose=()=>[.15*sin(t*31)*w-.56*punch]
  extra=()=>{if(live){
   let f=clamp(q/.59),u=x-64-f*391,v=230+100*f-597*f*(1-f)
   if(f<1)local(u,v,-f*6,()=>{oval(0,0,18,18,'#b3fff6');oval(0,4,14,12,'#a047ae');path([0,-11,0,-26],'#d5fffa',11)})
   else{let z=ease((q-.59)/.41);oval(250,ground,162*z,9,'#af4be6be');circle(250,ground,162*z,'#dbf9ff',3,.06);burst(250,ground,z,violet)}
  }};break
 case 41:rot=tau*(a*.25+ease(q)*1.5+.25*end)
  extra=()=>{for(let j=0;j<6;j++){
   let ang=rot+j*PI/3,u=x+148*cos(ang),v=y+133*sin(ang)
   local(u,v,ang,()=>path([-15,-14,28,1,-19,23,1,1],'#ffdfac'))
   circle(x,y,148,colour+'2b',2,.9)
  }};break
 case 42:sy-=.19*w;y-=154*hit;x-=241*q*back
  behind=()=>{for(let j=1;j<6;j++)fade(.22*hit,()=>rig(id,x+j*13,y+20*sin(q*PI*2)*j,h-j*8))};break
 case 43:pose=j=>[(j?1:-1)*-.31*w];rot=-.2*w
  extra=()=>{let u=target+73
   fade(back,()=>{circle(u,ground,139*a,colour,3,.14);circle(u,ground,118*a,colour,1,.14)})
   if(live){burst(u,ground,q,colour,41,217);beam(u,ground,u,ground-275*hit,colour,12*hit+.1)}
  };break
 case 44:pose=j=>[(j?1:-1)*(.35*w+.32*sin(q*6*PI))]
  extra=()=>{for(let j=0;j<3;j++){
    let f=(q-j*.205)*1.75
    if(f>=0&&f<1&&live)missile(x-73-616*f,y-21+j*26,j===2?20:12,j===2?'#ffdb70':violet,PI)
  }};break
 case 45:y+=61*hit;pose=j=>[(j?1:-1)*(.23*wing+.25*w)]
  extra=()=>{if(live)for(let j=-3;j<=3;j++){
    const angle=.22+j*.105,dist=554*q
    local(x-dist*cos(angle),165+dist*sin(angle),1.57-angle,()=>gem(0,0,11,['#ff93bc','#afedff','#ffc17e','#98a0ff'][abs(j)]))
  }};break
 case 46:pose=j=>[(j?1:-1)*(.23*w+.19*wing)];rot=.19*w-.21*hit
  extra=()=>{if(live)for(let j=0;j<32;j++){
    let f=clamp(q*1.5-j*.014)
    const u=x-65-401*f,v=ground-29-69*(1-f)**3-11*sin(f*9+j*.32)
    glow(u,v,31,fire,.32);gem(u,v,7+7*sin(j),j%2?fire:'#fff1a3')
  }};break
 }
 if(grounded)y+=h*(1-sy)/2
 if(study==="measure"){
  if(id===18){const fall=ease(p)*back;return {x:mix(x,371,fall),y:mix(y,181,fall)}}
  if(id===24)return {x,y:y+87*q*back}
  if(id===31)return {x:510,y:170}
  return {x,y}
 }
 if(!study&&id!==31)oval(x,ground+1,grounded?65:41,7,'#1009168e')
 if(!study&&p>.28&&q<.25){
  const signal=windowed(p,.28,.84)*(1-ease(q*4))
  fade(signal,()=>{
   if([0,8,10,16,22,27].includes(id)){
    for(let i=0;i<6;i++){
     const u=x-121-i*65-16*p
     path([u+8,ground-24,u,ground-15,u+8,ground-7],colour+'bc',3)
    }
   }
   if([2,11,24,29,47].includes(id))circle(id===24||id===29?target:x-141,ground,71,colour,2,.095)
   if(id===18)for(let j=0;j<3;j++)circle(202+169*j,ground,56,ice,2,.1)
   if(id===37)for(let j=0;j<4;j++)gem(x+94*cos(j*PI/2),y+94*sin(j*PI/2),7,'#ff90a8')
   if([20,25,44,45].includes(id))glow(x-61,y-9,41,colour,.94)
  })
 }
 behind()
 if(w>.1)glow(x,y,128,colour,.22*w)
 fade(alpha,()=>rig(id,x,y,h,rot,sx,sy,pose))
 extra()
}
