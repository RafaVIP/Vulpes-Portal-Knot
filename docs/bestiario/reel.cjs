// Optional offline review reel. Keep the large video outside the source tree.
const {chromium}=require('playwright')
const {spawn}=require('node:child_process')
const {once}=require('node:events')
const {pathToFileURL}=require('node:url')
const path=require('node:path')
async function main(){
 const output=process.argv[2]
 if(!output)throw Error('Indica la ruta del MP4 de salida')
 const browser=await chromium.launch({executablePath:process.env.CHROME_BIN,args:['--allow-file-access-from-files']})
 const encoder=spawn('ffmpeg',['-loglevel','error','-n','-f','image2pipe','-vcodec','mjpeg','-framerate','24','-i','-','-an','-vcodec','libx264','-preset','veryfast','-threads','4','-crf','18','-pix_fmt','yuv420p','-movflags','+faststart',output],{stdio:['pipe','inherit','inherit']})
 const exit=once(encoder,'exit')
 try{
  const page=await browser.newPage()
  await page.goto(pathToFileURL(path.join(__dirname,'index.html')).href)
  await page.waitForFunction(()=>sprites.length===48&&scene)
  await page.evaluate(()=>{
   setPlaying(false)
   window.board=canvas(1600,920)
   window.frame=(f,progress)=>{
    const g=board.getContext('2d')
    g.fillStyle='#0c0d16';g.fillRect(0,0,1600,920)
    g.font='bold 16px system-ui';g.fillStyle='#ffdb9e';g.fillText('K N O T    ✧    B E S T I A R I O',32,48)
    g.fillStyle='#fff1d4';g.font='36px Georgia';g.textAlign='center'
    g.fillText(families[f].name,800,51)
    g.textAlign='right';g.fillStyle=palette[f];g.font='bold 17px system-ui'
    g.fillText('FAMILIA   '+format(f+1)+'   /   12',1568,48)
    g.textAlign='left'
    for(let n=0;n<4;n++){
     const x=32+778*(n%2),y=83+417*(n>>1)
     index=f*4+n;duo=n%2===1
     t=progress*sum(durations[index]);render()
     const {phase}=clock(index,t)
     g.fillStyle='#1e1d2d';g.fillRect(x,y,758,399)
     g.fillStyle='#fff1dc';g.font='25px Georgia'
     g.fillText(entries[index].name,x+15,y+31)
     g.font='16px system-ui';g.fillStyle=palette[f]
     g.textAlign='right';g.fillText(entries[index].attack,x+742,y+30);g.textAlign='left'
     g.drawImage($('scene'),x,y+44,758,334)
     g.fillStyle=palette[f];g.fillRect(x,y+378,758*progress,3)
     g.font='bold 12px system-ui';g.fillStyle='#cfccdf'
     g.fillText(['ANTICIPACIÓN','ATAQUE','RECUPERACIÓN'][phase],x+12,y+395)
    }
    return board.toDataURL('image/jpeg',.91).split(',')[1]
   }
  })
  for(let i=0;i<12;i++){
   await page.evaluate(async f=>{
    select(4*f);await background.decode();scene=landscape(background,f)
   },i)
   for(let n=0;n<96;n++){
    const bytes=await page.evaluate(([f,j])=>window.frame(f,Math.min(1,j/90)),[i,n])
    if(!encoder.stdin.write(Buffer.from(bytes,'base64')))await once(encoder.stdin,'drain')
   }
   console.log('Familia',i+1)
  }
 } finally {encoder.stdin.end();await browser.close()}
 if((await exit)[0])throw Error('Falló la codificación del vídeo')
}
main().catch(e=>{console.error(e);process.exitCode=1})
