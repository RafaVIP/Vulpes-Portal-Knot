// Build the offline catalogue from the design table and sprite-sheet coordinates.
// The original JPEG stays in docs. Row spans tell the canvas which pixels belong to each sprite.
const fs=require('node:fs'),jpeg=require('jpeg-js')
process.chdir(__dirname)
const source=fs.readFileSync('../readme_del_bestiario_y_gu_a_de_animaci_n_de_ataques.md','utf8')
const sheet=jpeg.decode(fs.readFileSync('../Gemini_Generated_Image_bad02c4357bfea35.jpeg'))
const boxes=[
[400,177,543,330,1],[660,162,814,330],[870,166,1062,330,1],[1136,161,1264,330],
[1630,393,1822,549,1],[1895,400,2079,549],[2120,396,2338,550],[2382,388,2557,551],
[1635,818,1835,975],[1880,821,2080,975],[2144,815,2305,975,1],[2374,816,2580,975,1],
[1660,600,1811,759,1],[1910,600,2060,759],[2130,600,2324,759],[2370,600,2560,759],
[1635,165,1842,330],[1895,166,2080,330],[2140,167,2316,330],[2383,163,2563,330],
[360,600,570,759,1],[611,604,816,759],[870,596,1047,759],[1117,604,1282,759],
[380,817,581,972,1],[628,823,809,972],[850,818,1045,972],[1108,820,1299,972,1],
[389,1030,545,1189],[611,1033,815,1189],[867,1032,1033,1189],[1120,1032,1290,1189],
[392,386,538,549,1],[625,386,798,549],[880,383,1044,549,1],[1112,390,1282,549],
[395,1243,541,1404,1],[632,1243,791,1404],[903,1236,1015,1404],[1103,1241,1288,1404],
[1672,1034,1802,1190],[1884,1031,2075,1190],[2137,1030,2310,1190],[2410,1029,2534,1190],
[1649,1243,1826,1404],[1882,1243,2080,1404],[2120,1243,2339,1404],[2390,1241,2556,1404]]
function spans([x,y,r,b]){
 const w=r-x,h=b-y, seen=new Uint8Array(w*h), stack=[],runs=[]
 const rgb=(a,k)=>sheet.data[((y+Math.floor(a/w))*sheet.width+x+a%w)*4+k]
 for(let a=0;a<w*h;a++)if(a%w===0||a%w===w-1||a<w||a>=w*(h-1))stack.push(a)
 while(stack.length){
   let i=stack.pop()
   if(i<0||i>=w*h||seen[i])continue
   const row=i-i%w
   let d=0
   for(let k=0;k<3;k++){
     let bg=(rgb(row,k)+rgb(row+w-1,k)+rgb(row+1,k)+rgb(row+w-2,k))/4
     d+=(rgb(i,k)-bg)**2
   }
   if(d>215)continue
   seen[i]=1
   stack.push(i-w,i+w)
   if(i%w)stack.push(i-1)
   if(i%w<w-1)stack.push(i+1)
 }
 for(let j=0;j<h;j++){
   let start=-1
   for(let i=0;i<=w;i++){
     if(i<w&&!seen[j*w+i]){if(start<0)start=i}
     else if(start>=0){if(i-start>1)runs.push(start,i);start=-1}
   }
   runs.push(255)
 }
 return Buffer.from(runs).toString('base64')
}
const families=[],entries=[]
for(const line of source.split('\n')){
 const family=line.match(/^### (\d+)\. (.+?) .*`(.+?)`.*— \*(.*?)\*/)
 if(family)families.push({name:family[4],scene:family[2],file:family[3],tier:1+(+family[1]>2)+(+family[1]>5)+(+family[1]>9)})
 if(line.startsWith('| **')){
   const [name,attack,solo,duo,action]=line.split('|').slice(1,6).map(v=>v.replace(/[*`]/g,'').trim().replace(/^\d+\. /,''))
   const box=boxes[entries.length]
   entries.push({name,attack,solo,duo,action,box,mask:spans(box)})
 }
}
if(entries.length!==48||families.length!==12)throw Error('Revisar las tablas del bestiario')
fs.writeFileSync('data.js','// Generado por catalog.cjs\nconst families='+JSON.stringify(families,null,1)+';\nconst entries=[\n'+entries.map(e=>JSON.stringify(e)).join(',\n')+'\n];\n')
