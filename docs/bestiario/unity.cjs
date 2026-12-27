// Run from the repository with Node and Playwright. Output contains only local
// poses. The simulation places each actor and draws its own world-space attacks.
const {chromium}=require('playwright')
const {pathToFileURL}=require('node:url')
const path=require('node:path'),fs=require('node:fs')
async function bake(){
 const out=process.argv[2]
 if(!out)throw Error('Indica una carpeta de salida')
 fs.mkdirSync(out,{recursive:true})
 const b=await chromium.launch({executablePath:process.env.CHROME_BIN,args:['--allow-file-access-from-files']})
 try{
  const p=await b.newPage()
  await p.goto(pathToFileURL(path.join(__dirname,'index.html')).href)
  await p.waitForFunction(()=>sprites.length===48&&scene)
  await p.evaluate(()=>{setPlaying(false);baking=true})
  for(const id of [24,26,27]){
   const data=await p.evaluate(id=>{
    const tile=canvas(128,128)
    ctx=tile.getContext('2d')
    ctx.lineJoin=ctx.lineCap='round';ctx.translate(64,64)
    if(id===24){ctx.translate(0,-25);anchorPiece(0)}
    if(id===27)barrelPiece(0)
    if(id===26){
     rod(-56,0,17,0,9,brass)
     path([2,-27,59,0,2,27,14,0],'#281f2e')
     path([7,-22,55,0,7,22,18,0],'#94bfd8')
     path([7,-22,55,0,18,0],'#f5fbff')
    }
    return tile.toDataURL().split(',')[1]
   },id)
   fs.writeFileSync(path.join(out,'F'+id+'Gear.bytes'),Buffer.from(data,'base64'))
  }
  if(process.argv.includes('--gear'))return
  for(let i=0;i<48;i++){
   const {png,info}=await p.evaluate(id=>{
    const board=canvas(1280,800),g=ctx=board.getContext('2d')
    const d=durations[id],size=heights[id],scale=78/size
    g.lineJoin=g.lineCap='round'
    for(let j=0;j<40;j++){
     const t=j<12?d[0]*j/12:j<30?d[0]+d[1]*(j-12)/18:d[0]+d[1]+d[2]*(j-30)/10
     const {x,y}=playEnemy(id,t,'measure')
     g.save()
     g.translate(j%8*160,Math.floor(j/8)*160)
     g.beginPath();g.rect(1,1,158,158);g.clip()
     g.translate(80,90);g.scale(scale,scale);g.translate(-x,-y)
     playEnemy(id,t,true)
     g.restore()
    }
    return {png:board.toDataURL().split(',')[1],info:{id,name:entries[id].name,attack:entries[id].attack,wind:d[0],strike:d[1],rest:d[2],air:floating.has(id)}}
   },i)
   require('node:child_process').execFileSync('magick',['png:-','+dither','-colors','240','-depth','8','-strip','png:'+path.join(out,'F'+i+'.bytes')],{input:Buffer.from(png,'base64')})
   fs.writeFileSync(path.join(out,'F'+i+'.json'),JSON.stringify(info)+'\n')
  }
 }finally{await b.close()}
}
bake().catch(e=>{console.error(e);process.exitCode=1})
