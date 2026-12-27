// Generates the concept sheets directly from the game's source textures.
const fs=require('node:fs'),path=require('node:path'),{pathToFileURL}=require('node:url')
const {chromium}=require('playwright')
async function render(exporter,levels=[1,2,3,4,5,6,7,8,9,10]){
 const root=path.resolve(__dirname,'../../unity-project/Assets/Resources')
 const read=file=>fs.readFileSync(path.join(__dirname,file),'utf8')
 const cuts=read('bounds').trim().split('\n').map(l=>l.split(' ').slice(1).map(Number))
 const browser=await chromium.launch({executablePath:process.env.CHROME_BIN,args:['--allow-file-access-from-files']})
 try{
  for(const id of levels){
   const name='N'+String(id).padStart(2,'0'),m=JSON.parse(read(name+'.json'))
   const page=await browser.newPage()
   await page.goto(pathToFileURL(__filename).href)
   await page.setContent('<canvas></canvas>')
   await page.evaluate(({m,cuts})=>{window.maps=[];maps[m.id-1]=m;window.cuts=cuts},{m,cuts})
   const src=read(id<=3?'patio.js':id===4?'palacio.js':'paint.js').replace("'res/'",JSON.stringify(pathToFileURL(root+'/').href))
   await exporter({page,name,m,src})
   await page.close()
  }
 }finally{await browser.close()}
}
module.exports=render
if(require.main===module)render(async({page,m,name,src})=>{
 await page.addScriptTag({content:src})
 const img=await page.evaluate(async i=>{
  await paint(i)
  const c=document.querySelector('canvas'),sheet=document.createElement('canvas')
  sheet.width=2200;sheet.height=Math.round(c.height*2200/c.width)
  const g=sheet.getContext('2d');g.imageSmoothingQuality='high';g.drawImage(c,0,0,sheet.width,sheet.height)
  return sheet.toDataURL('image/jpeg',.91)
 },m.id-1)
 fs.writeFileSync(path.join(__dirname,name+'.jpg'),Buffer.from(img.split(',')[1],'base64'))
})
