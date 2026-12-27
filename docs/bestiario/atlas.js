const $=id=>document.getElementById(id)
const root='../../unity-project/Assets/Resources/'
const reference='../Gemini_Generated_Image_bad02c4357bfea35.jpeg'
const img=url=>{const im=new Image();im.src=url;return im}
const sheet=img(reference),fox=img(root+'FoxMotion.png'),panda=img(root+'PandaMotion.png')
let index=0,duo=false,study=false,playing=!matchMedia('(prefers-reduced-motion: reduce)').matches
let t=0,previous=0,scene=null,background=null
const family=()=>index>>2
const venues=['Umbral del Alba','Terrazas de Relevo','Pozo del Pogo y el Riel','Ruinas del Umbral Móvil','Valles de Escarcha','Cantera del Pisotón','Observatorio Espejo','Fractura en Movimiento','El Nudo del Abismo','Cuarentena','Santuario del Hilo','Catedral']
const locationOrder=[0,1,5,3,4,6,2,7,10,8,9,11]
function changeScene(){
 const f=$('place').value==='guide'?family():Number($('place').value)
 const url=root+families[f].file
 if(background?.getAttribute('src')===url)return
 scene=null;background=img(url)
 const cur=background
 cur.decode().then(()=>{if(background===cur)scene=landscape(cur,f)})
}
const format=n=>('0'+n).slice(-2)
const number=()=>Math.max(0,Math.min(47,(parseInt(location.hash.slice(1))||1)-1))
function press(el,value){el.setAttribute('aria-pressed',String(value))}
let review=location.search.includes('revision')
const reviewed=[...revisions.keys()]
function step(dir){
 if(!review)return go(index+dir)
 go(reviewed[(reviewed.indexOf(index)+dir+reviewed.length)%reviewed.length])
}
function go(i){
 const next=(i+48)%48
 if(index===next)select(next)
 else location.hash=next+1
}
function icon(id,size=180){
 const el=canvas(size,size)
 drawIcon(el,id,0)
 return el
}
function drawIcon(el,id,time){
 ctx=el.getContext('2d')
 const s=el.width
 ctx.setTransform(s/180,0,0,s/180,0,0);ctx.clearRect(0,0,180,180)
 const height=Math.min(158,164*sprites[id].h/sprites[id].w)
 glow(90,89,88,palette[id>>2],.21)
 if([2,10,11,22,24,26,27,32,46,47].includes(id)){
  const {x,y}=playEnemy(id,0,'measure')
  const scale=id===24?.81:.78
  local(90,90+sin(time)*2,0,()=>local(-x,-y,0,()=>playEnemy(id,0,true)),scale,scale)
  return
 }
 rig(id,90,88+sin(time)*2,height,.034*sin(time),1,1+.017*cos(time),j=>[.06*sin(time*2+j)])
}
function card(i){
 const button=document.createElement('button')
 button.append(icon(i))
 const copy=document.createElement('div')
 const title=document.createElement('strong'),attack=document.createElement('small')
 title.textContent=entries[i].name;attack.textContent=entries[i].attack
 copy.append(title,attack);button.append(copy)
 button.onclick=()=>{$('library').close();go(i)}
 return button
}
function menu(){
 families.forEach((g,j)=>{
  const button=document.createElement('button')
  button.title=g.name;button.setAttribute('aria-label',g.name)
  button.append(icon(j*4,96),format(j+1));button.onclick=()=>go(j*4)
  $('families').append(button)
 })
}
function search(){
 const clean=s=>s.normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase()
 const query=clean($('query').value.trim())
 const out=$('results');out.replaceChildren()
 let last=-1
 entries.forEach((e,i)=>{
  const f=i>>2,g=families[f]
  if(!clean([e.name,e.attack,g.name,g.scene].join(' ')).includes(query))return
  if(last!==f){
   const h=document.createElement('h4');h.textContent=format(f+1)+'  ·  '+g.name;out.append(h);last=f
  }
  out.append(card(i))
 })
 if(last<0)out.textContent='Sin coincidencias.'
}
function setMode(two){
 duo=two
 press($('solo'),!two);press($('duo'),two)
 $('tactic').textContent=two?entries[index].duo:entries[index].solo
}
function setPlaying(on){
 playing=on
 $('play').textContent=on?'Ⅱ':'▶'
 $('play').setAttribute('aria-label',on?'Pausar':'Reproducir')
}
function select(i){
 index=i;t=0
 if(!revisions.has(i))review=false
 $('side').hidden=i!==11
 press($('changes'),review)
 $('changes').textContent=review?'Cambios '+(reviewed.indexOf(i)+1)+' / 16':'Cambios · 16'
 const f=family(),fam=families[f],e=entries[index]
 document.title=e.name+' · Bestiario de Knot'
 document.documentElement.style.setProperty('--accent',palette[f])
 $('serial').textContent='Criatura  '+format(i+1)+' / 48'
 $('familyLabel').textContent='Familia '+format(f+1)+'   ·   '+fam.name
 $('tier').textContent=['I   ·   Base   /   N1–2','II   ·   Cinética   /   N3–5','III   ·   Rift   /   N6–8','IV   ·   Maestría   /   N9–10'][fam.tier-1]
 $('place').options[0].text='✦ '+venues[f]+' · Guía'
 $('name').textContent=e.name;$('attack').textContent=e.attack;$('action').textContent=e.action
 $('group').textContent=fam.name
 $('siblings').replaceChildren(...Array.from({length:4},(_,j)=>card(f*4+j)))
 Array.from($('siblings').children).forEach((b,j)=>press(b,j===i%4))
 Array.from($('families').children).forEach((b,j)=>press(b,j===f))
 setMode(duo)
 changeScene()
 render()
}
// Build a wide, flat test lane with a material and arch profile for each backdrop.
function landscape(im,f){
 const tile=canvas(1500,660)
 ctx=tile.getContext('2d');ctx.scale(1.5,1.5)
 const h=im.height/im.width*1000
 ctx.drawImage(im,0,(440-h)*.46,1000,h)
 ctx.fillStyle='#09081d55';ctx.fillRect(0,0,1000,440)
 const base=palette[f],dark=['#272235','#203636','#321e25','#132d30','#16304a','#22253d','#271e3d','#301d37','#241631','#1a2732','#3c2731','#281621'][f]
 const shade=ctx.createLinearGradient(0,0,0,440)
 shade.addColorStop(0,'#06081a42');shade.addColorStop(.65,'#0a052077');shade.addColorStop(1,dark)
 ctx.fillStyle=shade;ctx.fillRect(0,0,1000,440)
 for(let j=-1;j<9;j++){
  let x=j*144
  ctx.beginPath();ctx.arc(x,438,68,PI,tau);ctx.lineWidth=14;ctx.strokeStyle=dark;ctx.stroke()
  ctx.strokeStyle=base+'5e';ctx.lineWidth=1.2;ctx.stroke()
  for(let n=0;n<15;n++){
   const a=PI*n/15
   local(x-68*cos(a),438-68*sin(a),a,()=>path([-7,0,7,0],'#0e081c',2))
  }
  ctx.fillStyle=dark;ctx.fillRect(x+61,369,22,80)
  ctx.fillStyle=base+'66';ctx.fillRect(x+66,387,2,51)
 }
 const metal=[2,5,6,7,9,10,11].includes(f)
 for(let i=0;i<25;i++){
  const x=i*40
  ctx.fillStyle='#0b0b1b';ctx.fillRect(x,ground,40,23)
  ctx.fillStyle=dark;ctx.fillRect(x+1,ground+2,38,17)
  ctx.fillStyle=base+(i%2?'57':'47');ctx.fillRect(x+1,ground+3,38,7)
  ctx.fillStyle='#fff4d2';ctx.fillRect(x,ground,39,2)
  ctx.fillStyle=base;ctx.fillRect(x,ground+2,39,1)
  if(metal){
   path([x,ground+21,x+20,ground+36,x+40,ground+21],'#120e22',6)
   path([x,ground+20,x+20,ground+33,x+40,ground+20],base+'88',2)
   for(let xx of [5,35])oval(x+xx,ground+14,1.7,1.7,'#ffce86')
  }else if(f===4){
   for(let k=0;k<4;k++){
    let z=x+10*k,v=388+24*sin(i*k+3*i)
    path([z,365,z+9,365,z+4,v+14],'#70bee0');path([z,365,z+4,365,z+4,v+14],'#d5f9ff')
   }
  }else{
   for(let k=0;k<5;k++)local(x+7*k,367+10*sin(i+k)**2,.65*sin(k+i),()=>{
    oval(0,0,5,9,f===8?'#533456':i%2?'#365441':'#537454')
    oval(-1,-3,2,3,base+'96')
   })
  }
 }
 if(f===2||f===6)for(let v of [0,8])path([0,ground+v,1000,ground+v],'#ffc782',2)
 for(let x of [41,956]){
  const y=ground-53
  path([x-18,ground,x-10,y+12,x+10,y+12,x+18,ground],'#17162b')
  for(let j of [3,10,38,48])path([x-15,y+j,x+15,y+j],'#957452',3)
  path([x-24,y-2,x+24,y-2,x+11,y+14,x-11,y+14],'#463243')
  path([x-26,y-1,x+26,y-1],'#ffdf9c',3)
  glow(x,y,106,base,.45)
 }
 return tile
}
function cast(im,x,y,frame,size){
 const cell=im.width/3
 const feet=im===fox?[[257,374],[243,384],[258,386],[264,366],[244,386],[256,386],[247,366],[244,370],[252,386]][frame].map(n=>n/418):[.5,.89]
 ctx.drawImage(im,frame%3*cell,Math.floor(frame/3)*cell,cell,cell,x-size*feet[0],y-size*feet[1],size,size)
}
function heroes(id,time){
 const {q,r,hit}=clock(id,time)
 const jump=[0,5,8,10,11,15,16,20,22,25,27,32,39,47].includes(id)
 const push=[7,19,23,26,28,35].includes(id)
 let a=clamp((q-.34)*1.38+.28*r),lift=jump?131*4*a*(1-a):0
 let drift=push?([26,35].includes(id)?95:-68)*hit:0
 if(id===7)drift=-114*windowed(q,.48,.74)*(1-ease(r))
 let x=target+drift,y=ground-lift
 if([2,3,12,13,36,41].includes(id))x+=220-120*hit
 if(id===11)x=hammerTarget()
 if(id===12)x+=54
 if(id===34)y-=8*hit
 if(id===42){y-=130*sin(PI*clamp(time/.77));x+=65*sin(PI*clamp(time/.77))}
 if([18,24,29,43].includes(id))x-=85*ease(q*2)*(1-ease(r))
 oval(x,ground,40-.09*lift,6,'#080819b8')
 if(duo){
  let u=id===11&&targetRight?940:Math.max(105,x-144-.37*drift),v=ground-lift*.62
  if(abs(x-u)<66)x=u+66
  const line=[u,v-37,(u+x)*.5,(y+v)*.5-18-abs(drift)*.21,x,y-44]
  const cord=(c,width)=>{ctx.beginPath();ctx.moveTo(line[0],line[1]);ctx.quadraticCurveTo(...line.slice(2));ctx.strokeStyle=c;ctx.lineWidth=width;ctx.stroke()}
  cord('#7f35e3aa',8);cord('#e7aeff',2.6)
  oval(u,ground,34,6,'#0a0823ab');cast(panda,u,v,0,106)
 }
 const pose=lift>0?(a<.54?6:7):0
 if(id===11&&targetRight)local(x,y,0,()=>cast(fox,0,0,pose,118+sin(time*5)),-1,1)
 else cast(fox,x,y,pose,118+sin(time*5))
}
function render(){
 const el=$('scene'),c=ctx=el.getContext('2d')
 c.setTransform(1.5,0,0,1.5,0,0)
 c.lineCap='round';c.lineJoin='round'
 c.fillStyle='#10101c';c.fillRect(0,0,1000,440)
 const color=palette[$('place').value==='guide'?family():Number($('place').value)]
 if(scene)c.drawImage(scene,0,0,1000,440)
 if(study){
  c.fillStyle='#0a081adc';c.fillRect(0,0,1000,440)
  circle(500,220,167,color+'42');circle(500,220,150,color+'35',1)
  for(let j=0;j<36;j++)local(500,220,j*Math.PI/18,()=>path([158,0,166,0],color+'aa',1))
 }else{
  for(let x of [41,956]){
   glow(x,275,49+5*sin(t*8),color,.74)
   for(let j=0;j<8;j++)gem(x+9*sin(t*7+j),287-15*sin(t*9+j)**2,5+6*sin(j*13+t*5)**2,j%2?color:'#fffadc')
  }
  for(let i=0;i<56;i++)fade(.5+.37*sin(i*18+t*4),()=>oval(500+490*sin(i*31+t*.018),165+151*sin(i+t*.24),1+i%3*.43,1+i%3*.43,color))
 }
 if(study){
  c.save()
  const {x,y}=playEnemy(index,t,'measure')
  const zoom=index===18?.88:index===31||index===41?1.19:index===24?1.18:[2,11,22,32,47].includes(index)?1.25:1.64
  c.translate(500,220);c.scale(zoom,zoom);c.translate(-x,-y)
  playEnemy(index,t,true)
  c.restore()
 }else{
  heroes(index,t);playEnemy(index,t,false)
 }
 const {phase}=clock(index,t),len=sum(durations[index])
 $('seek').value=1000*t/len
 $('time').value=t.toFixed(2)+' / '+len.toFixed(2)+' s'
 Array.from($('phases').children).forEach((b,i)=>b.classList.toggle('lit',phase===i))
}
function loop(now){
 if(playing&&!$('library').open)t=(t+Math.min(.075,(now-previous)*.001)*Number($('speed').value))%sum(durations[index])
 previous=now
 render()
 if(playing)Array.from($('siblings').children).forEach((b,j)=>drawIcon(b.firstChild,family()*4+j,t*3+j))
 requestAnimationFrame(loop)
}
async function start(){
 await Promise.all([sheet,fox,panda].map(i=>i.decode()))
 $('place').add(new Option('Fondo de la guía','guide'))
 locationOrder.forEach((f,n)=>$('place').add(new Option((n<10?'N'+format(n+1)+' · ':'')+venues[f],String(f))))
 $('place').onchange=changeScene
 prepare(sheet);menu();setPlaying(playing);select(review&&!revisions.has(number())?reviewed[0]:number())
 $('changes').onclick=()=>{
  review=!review
  if(review&&!revisions.has(index))go(reviewed[0])
  else select(index)
 }
 window.addEventListener('hashchange',()=>select(number()))
 $('side').onclick=()=>{targetRight=!targetRight;t=0;setPlaying(true)}
 $('play').onclick=()=>setPlaying(!playing)
 $('reset').onclick=()=>{t=0;setPlaying(true)}
 $('prev').onclick=()=>step(-1);$('next').onclick=()=>step(1)
 $('solo').onclick=()=>setMode(false);$('duo').onclick=()=>setMode(true)
 $('pose').onclick=()=>{study=!study;press($('pose'),study);$('pose').textContent=study?'Ver combate':'En detalle'}
 $('seek').oninput=()=>{setPlaying(false);t=Number($('seek').value)*sum(durations[index])/1000;render()}
 $('expand').onclick=()=>document.fullscreenElement?document.exitFullscreen():$('player').requestFullscreen()
 $('all').onclick=()=>{$('query').value='';search();$('library').showModal();$('query').focus()}
 $('query').oninput=search;$('close').onclick=()=>$('library').close()
 Array.from($('phases').children).forEach((button,j)=>button.onclick=()=>{
  const d=durations[index];t=sum(d.slice(0,j))+d[j]*.5;setPlaying(false);render()
 })
 document.addEventListener('keydown',e=>{
  if($('library').open||['INPUT','SELECT'].includes(e.target.tagName)||e.altKey||e.metaKey||e.ctrlKey)return
  if(e.key==='ArrowRight'||e.key==='ArrowLeft')step(e.key==='ArrowRight'?1:-1)
  else if(e.code==='Space'){e.preventDefault();setPlaying(!playing)}
 })
 requestAnimationFrame(loop)
}
start().catch(err=>{$('action').textContent='No se pudieron cargar las imágenes. Abre este atlas dentro de una copia completa del repositorio.';console.error(err)})
