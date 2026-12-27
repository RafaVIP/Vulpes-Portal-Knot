// Bundle a shareable preview without modifying the Unity resources.
const fs=require('node:fs'),path=require('node:path')
const dest=process.argv[2]
if(!dest)throw Error('Indica un archivo HTML de salida')
const read=file=>fs.readFileSync(path.join(__dirname,file),'utf8')
const uri=(file,type)=>'data:'+type+';base64,'+fs.readFileSync(path.join(__dirname,file)).toString('base64')
const files=Array.from(read('data.js').matchAll(/"file": "([^"]+)"/g),m=>m[1])
if(files.length!==12)throw Error('Faltan escenarios')
const resources=Object.fromEntries([...files,'FoxMotion.png','PandaMotion.png'].map(file=>[file,uri('../../unity-project/Assets/Resources/'+file,file.endsWith('.png')?'image/png':'image/jpeg')]))
const picture=uri('../Gemini_Generated_Image_bad02c4357bfea35.jpeg','image/jpeg')
const source=read('index.html')
 .replace(/<link rel="stylesheet".*>/,()=>'<style>'+read('style.css')+'</style>')
 .replace(/<script defer.*\n/g,'')
 .replace('href="../Gemini_Generated_Image_bad02c4357bfea35.jpeg" target="_blank"','href="#" id="sheet"')
 .replace('href="../readme_del_bestiario_y_gu_a_de_animaci_n_de_ataques.md" target="_blank"','href="#" id="guide"')
const script=read('atlas.js')
 .replace(/const reference=.*/,()=> 'const reference='+JSON.stringify(picture))
 .replace('im.src=url','im.src=resources[url.slice(root.length)]||url')
 .replace("background?.getAttribute('src')===url","background?.getAttribute('src')===resources[families[f].file]")
const guide=read('../readme_del_bestiario_y_gu_a_de_animaci_n_de_ataques.md')
fs.writeFileSync(dest,source.replace('</body>',()=>`<script>
const resources=${JSON.stringify(resources)}
${read('data.js')}
${read('motion.js')}
${read('attacks.js')}
${script}
$('sheet').onclick=e=>{e.preventDefault();const w=open();if(w){w.document.body.style.background='#141120';w.document.body.append(sheet.cloneNode())}}
$('guide').href=URL.createObjectURL(new Blob([${JSON.stringify(guide)}],{type:'text/plain;charset=utf-8'}))
$('guide').target='_blank'
</script></body>`),{flag:'wx'})
