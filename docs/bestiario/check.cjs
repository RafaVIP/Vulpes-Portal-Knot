const {chromium}=require('playwright')
const assert=require('node:assert/strict')
const {pathToFileURL}=require('node:url')
const path=require('node:path')

async function check(){
 const browser=await chromium.launch({executablePath:process.env.CHROME_BIN})
 try{
  const page=await browser.newPage({viewport:{width:1280,height:820}})
  const errors=[]
  page.on('pageerror',e=>errors.push(e.message))
  page.on('requestfailed',req=>errors.push(req.url().slice(0,120)))
  const file=process.argv[2]||path.join(__dirname,'index.html')
  await page.goto(pathToFileURL(file).href)
  await page.waitForFunction(()=>sprites.length===48&&scene)
  await page.evaluate(async()=>{
   setPlaying(false)
   for(let i=0;i<48;i++){
    select(i)
    await background.decode()
    await new Promise(resolve=>requestAnimationFrame(resolve))
    if(!scene||!sprites[i].art.width||$('name').textContent!==entries[i].name)throw Error('Ficha '+i)
    for(const two of [false,true]){
     setMode(two)
     if($('tactic').textContent!==entries[i][two?'duo':'solo'])throw Error('Consejo '+i)
     for(let k=0;k<3;k++)for(const at of [.05,.5,.95]){
      const d=durations[i]
      t=sum(d.slice(0,k))+at*d[k]
      render()
      if(!$('phases').children[k].classList.contains('lit'))throw Error('Fase '+i)
     }
    }
    study=true;render();study=false
   }
  })
  await page.locator('#all').click()
  assert.equal(await page.locator('#results button').count(),48)
  await page.fill('#query','prisma centinela')
  await page.locator('#results button').click()
  await page.waitForFunction(()=>index===40&&scene)
  await page.locator('#solo').click()
  await page.locator('#phases button').nth(1).click()
  await page.locator('#pose').click()
  assert.equal(await page.evaluate(()=>study&&!duo&&!playing),true)
  await page.keyboard.press('ArrowRight')
  await page.waitForFunction(()=>index===41)
  await page.locator('#pose').click()
  await page.locator('#place').selectOption('0')
  await page.waitForFunction(()=>scene&&background.complete)
  await page.locator('#reset').click()
  await page.waitForFunction(()=>playing&&t>.1)
  await page.locator('#play').click()
  await page.locator('#expand').click()
  await page.waitForFunction(()=>document.fullscreenElement)
  await page.locator('#expand').click()
  await page.waitForFunction(()=>!document.fullscreenElement)
  await page.locator('#changes').click()
  const ids=[2,3,4,8,11,12,16,22,23,24,25,27,28,33,47,48]
  for(const n of ids){
   await page.waitForFunction(i=>index===i-1&&review&&scene,n)
   if(n===12){
    const before=await page.evaluate(()=>hammerTarget())
    await page.locator('#side').click()
    assert.equal(await page.evaluate(()=>hammerTarget()),1000-before)
   }
   await page.locator('#next').click()
  }
  await page.waitForFunction(()=>index===1)
  await page.locator('#prev').click()
  await page.waitForFunction(()=>index===47)
  await page.setViewportSize({width:390,height:844})
  assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth),390)
  assert.deepEqual(errors,[])
  console.log('48 fichas · 2 modos · 3 fases · 16 cambios · orientación · controles y vista móvil OK')
 }finally{await browser.close()}
}
check().catch(error=>{console.error(error);process.exitCode=1})
