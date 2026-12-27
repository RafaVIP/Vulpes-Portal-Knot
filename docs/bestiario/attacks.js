// Only the reviewed entries override the source guide. Indices are zero-based.
const revisions=new Map([
 [1,['Orbe explosivo','El orbe describe una parábola y explota al tocar la plataforma.']],
 [2,['Mazazo vertical','Alza la maza con una mano y descarga el peso en el suelo. La mano libre equilibra el golpe.']],
 [3,['Charco de veneno','La gota cae del cirio. Al tocar el suelo, el veneno tarda un segundo en extenderse.']],
 [7,['Solo empuje · Sin daño','La ráfaga desplaza a quien alcanza sin quitarle corazones. Cuidado con los bordes.']],
 [10,['Embestida con rebote','El fuego se inclina contra la marcha. Al rebotar, la vagoneta gira y vuelve por el riel.']],
 [11,['Martillazo y onda baja','Se orienta hacia su objetivo, alza el martillo con una mano y lo estrella contra el suelo. Salta la onda.']],
 [15,['Semilla con rebote','La estela sigue las dos parábolas de la semilla y se disipa tras el segundo contacto.']],
 [21,['Pulso de aceleración','Cada golpe del tambor propaga un pulso. Un aura blanca señala a los aliados acelerados.']],
 [22,['Carga y espadazo','Embiste con el escudo por delante. Al frenar, aparta el escudo y lanza un tajo sin dar otro paso.']],
 [23,['Remolino horizontal','El viento gira alrededor del eje vertical del vigía y libera un anillo de empuje.']],
 [24,['Suelta el ancla','Vuela con el ancla sujeta entre las dos manos. Abre los dedos sobre su objetivo y la deja caer.']],
 [26,['Arpón y tirón','Levanta el arpón con ambas manos, lo nivela y fija la puntería. Tras disparar recoge el cabo.']],
 [27,['Barril rodante','Apoya las manos en el barril y lo empuja. Al soltarlo, recoge los brazos mientras el barril sigue rodando.']],
 [32,['Salto corto y tajo','Reaparece con la hoja alta y acompaña el tajo de arriba abajo con el giro del cuerpo.']],
 [46,['Barrido de fuego','Aviva los dos incensarios antes de barrer la plataforma con una lengua de fuego.']],
 [47,['Doble lanza','Alza las dos lanzas y clava ambas puntas rosas en el suelo. El impacto libera un pulso rasante.']]
])
for(const [id,[attack,action]] of revisions)Object.assign(entries[id],{attack,action})

function incenseOrb(q,r){
 if(!q)return
 const f=clamp(q/.76),z=clamp((q-.76+r*.76)/.49)
 if(f<1){
  const x=618-429*f,y=164+166*f-550*f*(1-f)
  missile(x,y,16,'#ffac47',Math.atan2(1100*f-400,-430))
 }else if(z<1)fade(1-z,()=>{
  glow(189,332,135,'#ff732c')
  circle(189,342,150*ease(z),'#ffd686',5,.13)
  for(let i=-3;i<=3;i++){
   const h=sin(PI*z**.6)*(123-23*abs(i))
   flame(189+i*z*36,342,h,z*1.4+i)
  }
  oval(189,339,78*(1-z),67*(1-z),'#fff6c2')
  burst(189,342,z,'#ffac3e',42,151)
 })
}
function poison(q,r,t){
 const f=q/.375
 if(!f)return
 if(f<1){
  const x=664-189*f,y=226+111*f*f
  local(x,y,Math.atan2(234*f,-193),()=>{
   path([-26,0,0,-9,0,9],'#a4ff56');mote(0,0,9,'#adf459')
  })
  return
 }
 const z=(q-.375)/.625,rad=12+143*ease(z)
 fade(1-ease(r),()=>{
  oval(475,344,rad,8,'#62bb36');circle(475,344,rad,'#ceff76',2,8/rad)
  for(let j=0;j<19;j++){
   const u=475+rad*.91*sin(j*43),v=(t*1.9+j*.37)%1
   glow(u,342,23,'#98ff43',.43)
   circle(u,343-v*24,4*(1-v),'#ceff85',1.7)
  }
  burst(475,340,z*2.8,'#c7ff76',17,66)
 })
}
function seed(q,r){
 if(!q)return
 function point(f){
  const u=f<.54?f/.54:(f-.54)/.46
  return [645-f*559,333-(f<.54?85*(1-u):0)-(f<.54?470:390)*u*(1-u)]
 }
 for(let i=30;i>=1;i--){
  const f=q+r*.7-i*.006,k=1-i/31
  if(f<0||f>=1)continue
  const [x,y]=point(f),seg=[x,y,...point(Math.min(1,f+.006))]
  fade(k*k,()=>{
   path(seg,'#82f54350',24*k);path(seg,'#cafe6f',12*k);path(seg,'#fffad7',5*k)
   if(i%4===0)gem(x+6*sin(i),y+14*cos(i),2.7,'#edffb9')
  })
 }
 if(q<1)mote(...point(q),13,'#bfee78')
 burst(343,343,clamp((q-.54)*5),'#bfee78',15,58)
 burst(86,343,r*3,'#bfee78',15,53)
}
// Wrap the wind texture around a vertical column. The two samples crossfade
// at the seam so a horizontal turn never collapses into a thin line.
function vortex(x,y,h,sx,sy,spin){
 const sp=sprites[23],w=h*sp.w/sp.h
 local(x,y,0,()=>{
  for(let i=0;i<2;i++){
   const theta=spin+PI*i,side=cos(theta)
   fade((1+side)*.5,()=>local(w*.14*sin(theta),0,0,()=>{
    ctx.drawImage(sp.art,-w/2,-h/2,w,h)
   },.7+.3*abs(side),1))
  }
 },sx,sy)
}
function gust(x,y,spin,k){
 for(let i=0;i<6;i++){
  const a=spin+i*2.4,r=36+i*9,v=y+52-18*i
  ctx.beginPath();ctx.ellipse(x,v,r,11,0,a,a+PI*.86)
  ctx.lineWidth=2+2*k;ctx.strokeStyle='#d3f6ffad';ctx.stroke()
  glow(x+r*cos(a),v+11*sin(a),13,'#b9f4ff')
 }
}
function accelerated(t,q,r){
 const k=windowed(q,.19,.34)*(1-ease(r)),x=852,y=ground-53
 const bob=sin(t*5+q*20)
 if(k){
  glow(x,y,109,'#ffffff',.7*k)
  fade(k,()=>{
   for(let i=0;i<17;i++){
    const u=(t*1.7+i*.375)%1
    gem(x+64*cos(i*4),ground-u*133,3*sin(PI*u),'#ffffff')
   }
   circle(x,343,67+5*bob,'#ffffff',2,.12)
  })
 }
 ctx.save();ctx.shadowBlur=22*k;ctx.shadowColor='#fff'
 rig(20,x,y-abs(bob)*8*k,111,.06*bob,1,1+k*.09*bob)
 ctx.restore()
}
// Nested moving contours keep the flame rooted to the bowl even when mirrored.
function flame(x,y,h,t,wind=0){
 if(h<.01)return
 glow(x,y-h*.33,h*.89,'#ff8730',.58)
 for(let j=0;j<3;j++){
  const a=h*(1-j*.28)*(.92+.11*sin(t*19+j)),w=a*.29
  const bend=a*(.22*sin(9*t+j)+wind),tip=bend+.2*a*cos(t*12+j)
  ctx.beginPath();ctx.moveTo(x-w*.87,y)
  ctx.bezierCurveTo(x-w*1.65,y-.42*a,x+bend,y-.55*a,x+tip,y-a)
  ctx.bezierCurveTo(x+bend+w*.03,y-.56*a,x+1.75*w,y-.34*a,x+w*.8,y)
  ctx.quadraticCurveTo(x,y+w*.32,x-w*.87,y)
  ctx.fillStyle=['#ff6523d9','#ffb730','#fff9b3'][j];ctx.fill()
  const f=(t*1.67+j*.31)%1
  gem(x+w*sin(t*9+j*4)+wind*h*f,y-h*(.53+.65*f),2*(1-f),'#ffda68')
 }
}

// Guides are local to the unmirrored, left-facing pose in the reference sheet.
// The equipment, grip and elbow share a single clock and contact point.
function piece(id,poly){
 const sp=sprites[id]
 ctx.save();ctx.beginPath()
 for(let j=0;j<poly.length;j+=2)ctx.lineTo(poly[j],poly[j+1])
 ctx.closePath();ctx.clip()
 if(sp.flip){ctx.translate(sp.w,0);ctx.scale(-1,1)}
 ctx.drawImage(sp.art,0,0)
 ctx.restore()
}
const steel=['#38333b','#766b62','#c6ba9f'],brass=['#462c29','#975e37','#f1bc79'],
 silver=['#282639','#596379','#c1d1df'],goblin=['#353121','#6d743e','#a6a66b'],
 leather=['#392431','#8a473b','#c87b5e'],shadow=['#120e21','#342045','#8561a0']
function rod(x,y,u,v,w,colors){
 path([x,y,u,v],'#17121e',w+3)
 const len=Math.hypot(u-x,v-y)||1,nx=(v-y)*w/(2*len),ny=(x-u)*w/(2*len)
 const g=ctx.createLinearGradient(x-nx,y-ny,x+nx,y+ny)
 for(const [at,k] of [[0,0],[.28,1],[.36,0],[.58,1],[.81,2],[1,1]])g.addColorStop(at,colors[k])
 path([x,y,u,v],g,w)
}
function arm(s,h,width,colors,bend=1){
 const [x,y]=s,[u,v]=h,dx=u-x,dy=v-y,d=Math.hypot(dx,dy)||1
 const offset=bend*Math.min(d*.43,Math.sqrt(Math.max(0,(width*1.7)**2-d*d/4)))
 const a=(x+u)/2+dy/d*offset,b=(y+v)/2-dx/d*offset
 rod(x,y,a,b,width,colors)
 rod(a,b,u,v,width*.86,colors)
 local(a,b,Math.atan2(v-b,u-a),()=>{
  for(const k of [.18,.32,.7]){
   const m=k*Math.hypot(a-u,b-v)
   path([m,-width*.43,m,width*.43],colors[0],3)
   path([m+1,-width*.37,m+1,width*.28],colors[2],1)
  }
 })
}
function grip([x,y],colors,size=1,angle=0,open=0){
 local(x,y,angle,()=>{
  oval(0,0,10,10,'#17151d');oval(0,0,8.7,8.7,colors[0])
  for(let i=0;i<4;i++){
   const a=i*4-6,b=5-abs(i-1.5)+open*6
   rod(a,-5+abs(i-1),a-open*4,b,3.35,colors)
  }
  rod(7,-2,4,-6,3.6,colors)
 },size,size)
}
function armor(id,t,a,q,end){
 const statue=id===2,colors=statue?steel:brass
 const swing=ease(q/.39),lift=a*(1-end),smash=swing*(1-end)
 // Floor at 160. Solve the final angle from the head radius.
 const u=statue?82:98,v=statue?57:51,rad=statue?27:36
 const hand=[u-26+22*lift-38*smash,v+38-73*lift+76*smash]
 const contact=Math.PI-Math.asin((160-rad-(v+41))/90)
 const angle=3.68+1.12*lift-(4.8-contact)*smash+.022*sin(t*38)*(lift-smash)
 const free=[u+68+15*smash,v+47-8*lift-9*smash]
 local(u,154,.08*lift-.21*smash,()=>local(-u,-154,0,()=>{
  arm([u+45,v],free,20,colors,-1)
  if(statue){
   piece(id,[76,0,138,0,163,58,135,72,130,99,111,90,78,74,75,61,50,58,53,15])
   piece(id,[79,89,129,111,157,160,48,160,69,110])
  }else{
   piece(id,[79,0,190,0,177,63,149,69,141,94,91,74,65,54,71,40])
   piece(id,[91,88,142,111,172,157,57,157])
  }
  // Overlapping waist plates replace the old diagonal handle.
  for(let i=2;i>=0;i--){
   const m=v+19+i*7
   path([u-1,m-5,u+21,m+3,u+48,m-6,u+47,m+5,u+24,m+16,u-1,m+5],'#211b22')
   path([u+1,m-4,u+21,m+5,u+46,m-4,u+45,m+4,u+24,m+14,u+1,m+4],colors[1])
   path([u+2,m+3,u+23,m+12,u+44,m+3],colors[2],1)
  }
  grip(free,colors,1.1)
 }))
 arm([u+8*lift-14*smash,v],hand,21,colors)
 local(u,154,.08*lift-.21*smash,()=>local(-u,-154,0,()=>{
  if(statue)piece(id,[49,57,77,29,82,58,65,65])
  else piece(id,[65,51,78,19,103,20,108,63,78,58])
 }))
 local(...hand,angle,()=>{
  rod(-19,0,83,0,9,['#42271e','#926749','#cf9d64'])
  for(let n=-17;n<22;n+=6)path([n,-4,n+3,4],'#513e35',2)
  if(statue)local(90,0,-3.59,()=>local(-29,-59,0,()=>piece(id,[0,29,51,29,48,65,41,77,29,89,1,85])))
  else local(90,0,-3.5,()=>local(-39,-55,0,()=>piece(id,[0,0,71,0,69,41,50,99,0,99])),.83,.83)
  glow(90,0,53,statue?'#ffdf96':'#ff8432',.47*(lift-smash))
 })
 grip(hand,colors,1.11,angle-PI)
 const z=clamp((q-.39)/.61)
 if(!baking&&z>0&&z<1){
  const contactX=hand[0]+90*cos(contact)
  burst(contactX,159,z,colors[2],31,107)
  if(!statue)for(let j=0;j<9;j++)flame(contactX-z*400+j*10,159,(54-j*5)*sin(PI*z),t+j,-.45)
 }
}
function slash(hand,angle,cut,c){
 local(...hand,angle,()=>{
  const sweep=sin(PI*cut)*2.16
  if(sweep>0)for(let i=0;i<22;i++){
   const a=i*sweep/22,b=(i+1)*sweep/22
   fade((1-i/22)*.78,()=>{
    path([112*cos(a),112*sin(a),112*cos(b),112*sin(b),76*cos(b),76*sin(b),76*cos(a),76*sin(a)],c)
    path([112*cos(a),112*sin(a),112*cos(b),112*sin(b)],'#fffce6',3)
   })
  }
  rod(-19,0,14,0,6,brass)
  path([9,-9,63,-7,96,-11,116,-18,104,-3,76,5,9,8],'#181627')
  path([13,-7,64,-5,102,-12,111,-15,100,-4,77,3,13,6],'#a4adc8')
  path([14,3,78,0,110,-15,100,-4,77,3,14,6],'#f8f9ff')
  rod(11,-16,11,16,4,brass);gem(12,0,5,c);glow(12,0,17,c)
 })
}
function swordsman(id,t,a,q,end){
 const guard=id===22,colors=guard?silver:shadow
 const cut=windowed(q,guard?.54:.31,.92),raise=(guard?windowed(q,.32,.61):a)*(1-end)
 const swing=cut*(1-end),block=a*(1-windowed(q,.43,.65))
 const hand=[41+34*raise-53*swing,94-65*raise+65*swing]
 const angle=4.13+1.27*raise-2.72*swing
 if(guard){
  piece(id,[42,0,136,0,135,45,95,67,109,138,131,163,47,163,58,101,64,80,43,78])
 }else{
  // Preserve the hood, free hand and cape. Rebuild shins hidden by the curved blade.
  rod(53,112,32,144,19,colors);rod(32,144,21,149,10,colors)
  rod(97,108,113,147,19,colors)
  piece(id,[0,0,134,0,105,58,95,87,104,99,82,109,58,121,0,110])
 }
 arm(guard?[61,75]:[92,66],hand,16,colors)
 slash(hand,angle,cut,guard?'#96e4ff':'#d999ff')
 grip(hand,colors,.84,angle-PI)
 if(guard){
  const shieldX=131-115*block+7*swing
  arm([92-18*block,77],[shieldX+10*block,100],18,silver,-1)
  local(shieldX,100+4*sin(q*27)*block,-.17*block,()=>{
   pieceAtShield()
   glow(-20,0,63,'#8ccfff',block*.38)
  })
 }
}
function pieceAtShield(){
 local(-130,-100,0,()=>piece(22,[102,65,134,45,166,48,175,141,146,159,135,156,115,139]))
}
function bombardier(t,a,q,r){
 const fall=windowed(q,.035,.81),release=windowed(q,0,.19),drop=clamp((q-.04)/.77)**2
 const lift=8*a-9*release,spread=16+27*release
 const v=90-lift
 for(const dir of [-1,1]){
  const x=95+dir*27
  local(x,62,-dir*.21*sin(14*t),()=>local(-x,-62,0,()=>{
   piece(24,dir===-1?[0,0,49,0,69,63,0,69]:[132,0,201,0,201,68,105,68])
  }))
 }
 piece(24,[49,0,130,0,107,54,119,76,125,146,65,145,86,74,64,61])
 for(const d of [-1,1])arm([96+d*21,70],[96+d*spread,v-5*release],12,leather,-d)
 const bottom=ground-(104-75)
 const y=mix(v,bottom-62,drop)-9*release*(1-drop)

 if(!baking||!q)fade(1-windowed(r,.14,.45),()=>local(96,y,0,()=>{
  anchorPiece(t)
 }))
 for(const d of [-1,1])grip([96+d*spread,v-5*release],leather,.77,d*.3,release)
 if(!baking&&fall===1)burst(96,bottom,clamp((q-.81+r)*3),'#dbbf95')
}
function harpoon(a,q,end){
 const level=windowed(a,.04,.83)*(1-end)
 const pull=windowed(q,.43,.88)*(1-windowed(q,.88,1))
 const x=96+10*pull,y=102-19*level,angle=-.49*(1-level)
 const hand=d=>[x+d*cos(angle),y+d*sin(angle)]
 piece(26,[61,0,195,0,186,57,141,72,131,80,95,70,85,66,83,61,74,58])
 piece(26,[87,84,138,115,169,154,62,154])
 path([105,58,129,75,141,90,130,110,99,105,92,90],'#32293b')
 path([97,74,137,95,133,102,96,82],'#874438')
 arm([105,71],hand(-27),14,steel)
 arm([140,68],hand(34),16,steel,1)
 local(x,y,angle,()=>{
  const reach=83+453*windowed(q,0,.43)*(1-windowed(q,.46,.96))
  if(!baking&&!q)fade(windowed(a,.79,.94),()=>path([-85,0,-551,0],'#b7eeff99',1.5))
  rod(-57,0,56,0,8,brass)
  if(baking&&q>0&&q<1)return
  path([-55,0,-reach,0],'#f2c989',2.6)
  local(-reach,0,0,()=>{
   path([0,0,33,-11,24,-3,42,-3,42,3,24,3,33,11],'#1a1928')
   path([18,0,42,0],'#ccaf90',3)
   path([0,0,29,-9,20,0,29,9],'#c8daea')
   path([0,0,29,-9,20,0],'#ffffff')
  })
 })
 grip(hand(-27),steel,.85,angle);grip(hand(34),steel,.89,angle)
}
function powderKeg(t,a,q,r){
 const press=a*(1-windowed(q,.21,.65)),push=clamp(q/.21)**2*(1-windowed(q,.21,.61))
 const distance=q<.21?33*(q/.21)**2:33+610*(q-.21)/.79
 const u=58-distance
 piece(27,[63,0,188,0,188,151,132,150,114,105,122,96,103,84,97,74,88,64,83,58])
 rod(120,86,107,132,18,goblin);rod(107,132,98,141,10,goblin)
 for(let j=0;j<2;j++){
  const h=[100+10*j-17*press-33*push,91+16*j-9*press]
  arm([113+j*20,68],h,15,goblin,j?-1:1)
  grip(h,goblin,.84,.49,1)
 }
 if(!baking||q<=.21)fade(1-windowed(r,0,.16),()=>local(u,112,-distance/36,()=>{
  barrelPiece(t)
 }))
}
function doubleStrike(t,a,q,end){
 const hit=ease(q/.39)*(1-end),lift=a*(1-end)-hit
 const crouch=1-.135*hit
 // The far arm passes behind the head and the horns.
 arm([65,72+11*hit],[28,85-52*lift+16*hit],14,leather,-1)
 local(0,160,0,()=>local(0,-160,0,()=>{
  piece(47,[27,0,103,0,103,72,112,108,119,88,166,83,166,163,40,163,52,104,65,99,61,84,29,58])
 }),1,crouch)
 for(let d of [-1,1]){
  const x=79+51*d,y=85-52*lift+16*hit
  if(d===1)arm([77+d*25,64+12*hit],[x,y],14,leather,d)
  rod(x,y-60,x,y+49,5,brass)
  for(let i of [-49,-32,24,40])path([x-3,y+i,x+3,y+i],'#f1b670',2)
  gem(x,y+49,6,'#ff51b6');glow(x,y+49,24,'#ff4597')
  grip([x,y],leather,.85,PI/2)
  burst(x,160,clamp((q-.39)/.61),'#ff77cf',20,74)
 }
 if(!baking&&q>.39&&q<1)circle(79,160,630*(q-.39)/.61,'#ff8ad3',5,.063)
}
function gargoyle(t,w,hit){
 piece(46,[0,0,219,0,219,75,186,75,165,101,168,120,219,121,219,161,0,161,0,113,44,110,41,96,32,81,0,81])
 for(const d of [-1,1]){
  const x=d===1?171:33,y=d===1?124:115
  flame(x,y,50+18*w+8*sin(t*10+d),t+d,.17*d-.35*hit)
 }
}
// The sweep crosses the platform in world space, independent of the torso's lean.
function fireSweep(x,t,q){
 for(let i=0;i<24;i++){
  const f=q*1.6-i*.024
  if(f>0&&f<1){
   const h=(39+12*sin(i*3.65+t*17))*Math.sqrt(sin(PI*f))
   flame(x-58-426*f,ground-4-62*(1-f)**5,h,t+i*.23,.42)
  }
 }
}
function cart(t){
 piece(10,[0,54,153,54,148,139,130,140,80,140,78,154,39,154,37,139,0,139])
 for(let i=0;i<5;i++)flame(43+18*i,57+9*sin(i*.77),40+17*sin(i*7+t*12),t+i*.29,-.51)
 piece(10,[9,57,78,71,153,61,154,78,80,89,9,73])
}

let targetRight=false
function hammerTarget(){return targetRight?815:185}
function articulated(id,t,study){
 const {p,q,r,w,hit,end}=clock(id,t),a=ease(p)
 const sp=sprites[id],h=heights[id],s=h/sp.h,c=palette[id>>2]
 let x=705,y=ground-h/2+4,dir=1,angle=0,opacity=1,scale=1,draw
 let focus=0
 switch(id){
 case 2:case 11:
  focus=-43
  if(id===11){
   x=500
   // Keep the entire strike, including the wave, on the side of the target.
   dir=hammerTarget()<x?1:-1
  }
  draw=()=>armor(id,t,a,q,end);break
 case 10:
  x+=33*w-545*hit;dir=q>0&&q<.5?-1:1
  angle=-.1*sin(q*tau);scale=1-.08*abs(sin(t*29))
  draw=()=>cart(t);break
 case 22:
  x+=26*w-371*ease(q/.51);scale-=.09*abs(sin(clamp(q/.51)*PI*4))
  draw=()=>swordsman(id,t,a,q,end);break
 case 24:
  x-=469*a*(1-windowed(r,.48,1));y=104-13*sin(p*PI)
  focus=63*ease(q)*(1-end)
  draw=()=>bombardier(t,a,q,r);break
 case 26:draw=()=>harpoon(a,q,end);break
 case 27:draw=()=>powderKeg(t,a,q,r);break
 case 32:
  x-=350*ease(q/.32);y-=46*sin(PI*clamp(q/.32))
  opacity=1-.93*w;angle=.12*w-.17*hit
  draw=()=>swordsman(id,t,a,q,end);break
 case 46:angle=.08*w-.14*hit;draw=()=>gargoyle(t,w,hit);break
 case 47:draw=()=>doubleStrike(t,a,q,end);break
 default:throw Error('Falta ataque '+id)
 }
 if(study==='measure')return {x,y:baking?y:y+focus}
 if(!study)oval(x,ground,65,6,'#0b051a86')
 if(!baking&&id===46)fireSweep(x,t,q)
 if(id===32)burst(x,y,w,c,23,106)
 if(!baking&&id===10)burst(139,ground,clamp((q-.47)*3),'#ff993e')
 if(!baking&&w>0)fade(w,()=>{
  if([2,11,47,24].includes(id))circle(id===24?target:x-dir*(id===47?0:122),ground,78,c,2,.091)
  if([22,10,27].includes(id))for(let j=0;j<6;j++){
   const u=x-121-j*65-16*p
   path([u+8,ground-24,u,ground-15,u+8,ground-7],c+'bc',3)
  }
 })
 fade(opacity,()=>local(x,y+h/2,angle,()=>local(-sp.w/2,-sp.h,0,draw),dir*s,s*scale))
}

function anchorPiece(t){
  circle(0,-5,8,'#1e1927',8);circle(0,-5,8,'#aaa3a4',4)
  rod(-24,0,24,0,6,silver);rod(0,2,0,54,9,silver)
  for(let d of [-1,1])local(0,0,0,()=>{
   path([-4,48,18,45,28,36,19,32,42,17,41,46,35,42,26,54,0,63],'#1a1625')
   path([-2,50,19,47,31,35,24,32,40,21,39,41,35,38,24,52,0,60],'#798393')
   path([0,58,22,51,34,37,25,53,0,61],'#ece0ce')
  },d,1)
}

function barrelPiece(t){
  oval(0,0,38,38,'#211521');oval(0,0,35,35,'#6b3825')
  for(let j=-3;j<=3;j++){
   const v=j*8,w=Math.sqrt(29*29-v*v)
   path([v,-w,v,w],j%2?'#a2603b':'#c47e44',7)
   path([v-3,-w,v-3,w],'#ecaa59',1)
  }
  circle(0,0,32,'#312433',8);circle(0,0,32,'#78606a',5);circle(0,0,35,'#fbd08f',1.5)
  for(let i=0;i<10;i++)oval(32*cos(i*.628),32*sin(i*.628),1.6,1.6,'#f6d183')
  circle(0,0,9,'#613422',5);gem(0,0,6,'#ffd06d');glow(0,0,22,'#ff8c31')
  path([0,-34,4,-42,13,-45],'#362231',4);flame(13,-45,13,t)
}
