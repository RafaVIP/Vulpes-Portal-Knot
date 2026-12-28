// Bake only fixed layers. Moving surfaces, obstacles, mechanisms, light and combat stay live.
const render=require('./render.cjs'),fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto')
const root=process.env.ATLAS_OUT||path.resolve(__dirname,'../../unity-project/Assets/Resources/Atlas')
function meta(file,dir=false){
 if(fs.existsSync(file+'.meta'))return
 const guid=crypto.createHash('sha256').update('Knot/Atlas/'+path.relative(root,file).split(path.sep).join('/')).digest('hex').slice(0,32)
 fs.writeFileSync(file+'.meta','fileFormatVersion: 2\nguid: '+guid+'\n'+(dir?'folderAsset: yes\nDefaultImporter':'TextScriptImporter')+':\n  externalObjects: {}\n')
}
fs.mkdirSync(root,{recursive:true});meta(root,true)
function layers(source){
 source=source.replaceAll('\r\n','\n')
 // The glacier drops five metres per ramp. Join the lips of the two slopes exactly.
 source=source.replaceAll('w==12?2:2.5','2.5').replaceAll('w==12?4:5','5')
 // Run the atlas painter in world space, redirecting independent sprites to local canvases.
 const patch=(a,b)=>{if(!source.includes(a))throw Error('Unknown painter: '+a);source=source.replace(a,b)}
 patch('let seed=',`const fixed=g
 window.parts=[];window.teeth=[]
 function start(kind,x,y,w,h){
   let c=document.createElement('canvas');c.width=Math.ceil(w*S);c.height=Math.ceil(h*S)
   g=c.getContext('2d');g.scale(S,-S);g.translate(w/2-x,-h/2-y)
   parts.push({kind,x,y,w,h})
 }
 function stop(){if(g===fixed)return;parts.at(-1).image=g.canvas.toDataURL();g=fixed}
 let seed=`)
 const key='for(let [x,y,w,t] of Q){',pos=source.lastIndexOf(key)+key.length
 source=source.slice(0,pos)+"\nif(t=='m'||t=='e')start(t,x,y-1,w+.2,2.16);\n"+source.slice(pos)
 patch('g.restore()\n}\nfor(let [type,x,y,j]',"g.restore();stop()\n}\nfor(let [type,x,y,j]")
 patch(" glow(x,y+1.5,4,C+'51')"," if(type=='G')start('G',x,(roof+y)/2,5,roof-y+.5); glow(x,y+1.5,4,C+'51')")
 patch(' }}\nfor(let [x,y] of m.spikes)'," }stop()}\nfor(let [x,y] of m.spikes)")
 patch('path([X,Y,X+z*.26,Y+z,X+.63,Y]', 'teeth.push({x:X+z*.26,y:Y+z});path([X,Y,X+z*.26,Y+z,X+.63,Y]')
 source=source.replace(/^for\(let \[x,y\] of m.spikes\).*|^for\(let j of m.nodes\)\{let \[x,y\]=P\[j\].*|^portal\(ex,.*|^if\(m.bonus\)portal.*|^ let z=b\+\(t-b\)\*\.5;box.*|^return \{m,img:.*/gm,'')
 .replace('art(32,x,z-4.3,8.6);disc(x,z,.3,gold)',"start('mill',x,z,10,10);art(32,x,z-4.3,8.6);disc(x,z,.3,gold);stop()")
 .replace(/  glow\(x,s,3\.1,c\+'45'\)[\s\S]*?fx\(x,s-\.18,c,'lift',1\.3\)/,'')
 .replace('for(let f of [-1,1]){line(q+f*w*.34', 'if(L<8)for(let f of [-1,1]){line(q+f*w*.34')
 // Portal mouths are drawn at the actual trigger in AtlasDetail. Only bake the guides.
 source=source.replace(/if\(type=='F'\)\{[^\n]*/, "if(type=='F'){")
   .replace(/disc\(x,z,\.75,ink,1\.05\);for\(let i of \[\.24,\.41,\.62,\.71\]\).*$/m,'')
 if(source.includes('disc(x,z,.75,ink'))throw Error('Static portal in export')
 // Render the vector architecture and original art directly at 1120 px per 14 m view.
 return source.replace(/,S=.*?,canvas=document/,',S=80,canvas=document')
}
const levels=process.argv.slice(2).map(Number)
render(async({page,name,m,src})=>{
 const dir=path.join(root,name)
 fs.mkdirSync(dir,{recursive:true});meta(dir,true)
 const save=(file,data)=>{const f=path.join(dir,file);fs.writeFileSync(f,data);meta(f)}
 await page.addScriptTag({content:layers(src)})
 const result=await page.evaluate(async id=>{
  await paint(id-1)
  const map=maps[id-1],canvas=document.querySelector('canvas'),tiles=[]
  for(let x=0;x<map.w;x+=20)for(let y=0;y<map.h;y+=20){
   const w=Math.min(20,map.w-x),h=Math.min(20,map.h-y),k=canvas.width/map.w
   let c=document.createElement('canvas');c.width=w*k;c.height=h*k
   let g=c.getContext('2d');g.imageSmoothingQuality='high'
   g.drawImage(canvas,k*x,k*(map.h-y-h),w*k,h*k,0,0,c.width,c.height)
   tiles.push({x:x+w/2,y:y+h/2,w,h,image:c.toDataURL('image/jpeg',.91)})
  }
  const preview=document.createElement('canvas')
  preview.width=1920;preview.height=Math.round(1920*map.h/map.w)
  const ctx=preview.getContext('2d');ctx.imageSmoothingQuality='high'
  ctx.drawImage(canvas,0,0,preview.width,preview.height)
  return {tiles,parts,teeth,fx:map.fx||[],preview:preview.toDataURL('image/jpeg',.9)}
 },m.id)
 const {tiles,parts,teeth,fx}=result
 save('survey.bytes',Buffer.from(result.preview.split(',')[1],'base64'))
 for(let [i,p] of [...tiles,...parts].entries()){
  p.file=p.kind?('layer'+(i-tiles.length+Math.ceil(m.w/40)*Math.ceil(m.h/40))):('tile'+i)
  save(p.file+'.bytes',Buffer.from(p.image.split(',')[1],'base64'));delete p.image
 }
 const [ox,oy]=m.P[0],equal=(a,b)=>a[0]==b[0]&&a[1]==b[1]
 const q=[...m.Q]
 if(m.id==4)q.push([24,20,40,'h'])
 if(m.id==6)for(let [x,y] of m.domes)q.push([x,y,40,'h'])
 const sorted=[m.P[0],...q.filter(v=>!equal(v,m.P[0])&&!equal(v,m.P.at(-1))),m.P.at(-1)]
 const floors=sorted.map(([x,y,w,kind])=>({x,y,w,kind,node:m.nodes.findIndex(n=>equal(m.P[n],[x,y]))}))
 // Hang live cars from the same pulley as the painter. The fixed cable stays in the backdrop.
 if(m.id>=8)for(const car of m.cars){
   const [x,y]=car[0],[u,v]=car.at(-1)
   for(const [q,z] of car.slice(1,-1)){
     const floor=floors.find(f=>f.kind==='m'&&f.x===q&&f.y===z)
     floor.pulley=y+6+(v-y)*(q-x)/(u-x)
   }
 }
 const gates=m.gates.map(([kind,x,y])=>({kind,x,y,h:kind=='F'?5.5:Math.min(...m.caves.filter(([a,b,h])=>a<=x&&x<=b&&y<h).map(c=>c[2]))-y}))
 // Authored gameplay-only gates and diagonal relays share the live map's anchors.
 if(m.id===5){
   floors.find(f=>f.node===0).node=-1
   floors.find(f=>f.x===44&&f.y===15).node=0
 }
 const lifts=(m.lifts||[]).map(([x,y,end])=>({x,y,end}))
 const spikes=m.spikes.map(([x,y])=>({x,y}))
 const lights=fx.map(([x,y,color,kind,size])=>({x,y,color:color.slice(1),kind,size}))
 for(let [id,x,y,h] of m.items)if([1,15,25,46,48,96].includes(id)&&!lights.some(a=>Math.abs(a.x-x)<.2&&Math.abs(a.y-y)<h))
  lights.push({x,y:y+.68*h,kind:'glow',color:id==1?'BC66FF':id==96?'68EAFF':'FF9027',size:1.5})
 // Keep authored encounters when repainting, even if the floor array was reordered.
 const previous=JSON.parse(fs.readFileSync(path.resolve(__dirname,'../../unity-project/Assets/Resources/Atlas',name,'plan.json'),'utf8'))
 for(const gate of previous.gates) {
   if(!gate.dx && !((m.id===8 && [146,94].includes(gate.x)) ||
      (m.id===9 && gate.x===86) || (m.id===10 && gate.x===112 && gate.kind==='G')))continue
   if(!gates.some(g=>g.kind===gate.kind&&g.x===gate.x&&g.y===gate.y))gates.push(gate)
   if(gate.kind==='G'&&!parts.some(p=>p.kind==='G'&&p.x===gate.x)){
     const template=parts.find(p=>p.kind==='G')
     parts.push({...template,x:gate.x,y:gate.y+gate.h/2,h:gate.h+.5})
   }
 }
 const {creatures,nestOffsets}=previous
 const nests=previous.nests.map(index=>{
   const old=previous.floors[index]
   const n=floors.findIndex(f=>Math.abs(f.x-old.x)<.001&&Math.abs(f.y-old.y)<.001&&f.kind===old.kind)
   if(n<=0||n===floors.length-1||floors[n].node>=0)throw Error('Revisar nido '+index+' en '+name)
   return n
 })
 const data={name:m.t,w:m.w,h:m.h,ox,oy,floors,tiles,parts,lifts,gates,teeth,spikes,lights,creatures,nestOffsets,nests}
 save('plan.json',JSON.stringify(data,(_,v)=>typeof v=='number'?+v.toFixed(4):v,1)+'\n')
 console.log(name,floors.length,parts.length,teeth.length,tiles.length)
},levels.length?levels:undefined)
