// Targeted browser regression for the homepage helix, campus zoom story and event carousel.
// Run after scripts/export_static_preview.py with Playwright installed.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const http=require('node:http');
const playwright=require('playwright');
const engine=process.env.CAMPUS_EXPERIENCE_BROWSER||'chromium';
const root=path.resolve(__dirname,'../unichrist-web/public');
const evidence=path.resolve(__dirname,'../artifacts/recovery-http/campus-experiences');
fs.mkdirSync(evidence,{recursive:true});
const types={'.html':'text/html; charset=utf-8','.css':'text/css','.js':'application/javascript','.jpg':'image/jpeg','.jpeg':'image/jpeg','.png':'image/png','.webp':'image/webp','.svg':'image/svg+xml','.woff2':'font/woff2'};
function resolve(url){
 const pathname=decodeURIComponent(new URL(url,'http://localhost').pathname);
 const base=pathname==='/'?'/index.html':pathname;
 const file=path.resolve(root,'.'+base);
 if(file!==root&&!file.startsWith(root+path.sep))return null;
 for(const candidate of [file,file+'.html',path.join(file,'index.html')])if(fs.existsSync(candidate)&&fs.statSync(candidate).isFile())return candidate;
 return null;
}
const server=http.createServer((req,res)=>{
 const file=resolve(req.url);
 if(!file){res.writeHead(404);res.end('Not found');return;}
 res.writeHead(200,{'Content-Type':types[path.extname(file)]||'application/octet-stream'});
 fs.createReadStream(file).pipe(res);
});
async function main(){
 await new Promise(resolve=>server.listen(0,'127.0.0.1',resolve));
 const base='http://127.0.0.1:'+server.address().port;
 const browser=await playwright[engine].launch({headless:true});
 const results=[];
 try{
  for(const width of [320,360,390,393,430,700,740,741,768,820,1024,1280,1440,1920]){
   const context=await browser.newContext({viewport:{width,height:width===393?852:900},reducedMotion:'no-preference'});
   await context.route('**/*',route=>route.request().url().startsWith(base+'/')?route.continue():route.abort());
   const page=await context.newPage(),errors=[];
   page.on('pageerror',error=>errors.push(error.message));
   await page.goto(base+'/',{waitUntil:'load'});
   const home=page.locator('[data-helix-story]');
   assert.equal(await home.locator('.byc-helix-card').count(),7,'homepage must show all seven supplied scenes');
   assert.equal(await home.locator('.byc-helix-card .byc-helix-slices i').count(),28,'each of the seven scenes must render four decorative ribbon slices');
   if(width>740){
    await page.evaluate(()=>{
     document.documentElement.style.scrollBehavior='auto';
     const story=document.querySelector('[data-helix-story]'),rect=story.getBoundingClientRect();
     window.scrollTo(0,rect.top+window.scrollY+rect.height*.35);
    });
    await page.waitForFunction(()=>document.querySelector('[data-helix-story] .byc-helix-card')?.style.getPropertyValue('--x')!=='-360px',null,{timeout:5000});
   }else{
    await page.evaluate(()=>window.scrollTo(0,document.querySelector('[data-helix-story]').offsetTop+200));
   }
   if(width>740){
    await page.evaluate(()=>{
     const story=document.querySelector('[data-helix-story]');
     window.scrollTo(0,story.getBoundingClientRect().top+scrollY+(story.offsetHeight-innerHeight)*.96);
    });
    await page.waitForSelector('.byc-helix-stage.is-settled',{timeout:5000});
    const fits=await home.locator('.byc-helix-card').evaluateAll(cards=>{
     const boxes=cards.map(card=>card.getBoundingClientRect());
     return boxes.every((a,i)=>a.left>=-1 && a.right<=innerWidth+1 &&
      boxes.every((b,j)=>i===j||a.left>=b.right-1||a.right<=b.left+1||a.top>=b.bottom-1||a.bottom<=b.top+1));
    });
    assert.ok(fits,'Settled photographs must not overlap at '+width);
   }
   if([390,1440].includes(width))await page.screenshot({path:path.join(evidence,engine+'-homepage-'+width+'.png'),fullPage:true,animations:'disabled'});
   await page.goto(base+'/events',{waitUntil:'load'});
   assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+4),'events page horizontal overflow at '+width);
   const carousel=page.locator('[data-ce-carousel]');
   assert(await carousel.isVisible(),'event carousel should render');
   assert.equal(await page.locator('[data-ce-item]').count(),13,'complete source list should remain available');
   const title=carousel.locator('[data-ce-active-title]');
   if(width<=760){
    const beforeSwipe=await title.innerText();
    await page.locator('.ce-wheel-stage').evaluate(stage=>{const card=stage.querySelectorAll('.ce-wheel-card')[1];stage.scrollLeft=Math.max(0,card.offsetLeft+card.offsetWidth/2-stage.clientWidth/2);});
    await page.waitForFunction(before=>document.querySelector('[data-ce-active-title]')?.textContent!==before,beforeSwipe,{timeout:5000});
   }
   const first=await title.innerText();
   await carousel.locator('[data-ce-next]').click();
   assert.notEqual(await title.innerText(),first,'Next should select another event');
   await carousel.focus();await page.keyboard.press('ArrowLeft');
   assert.equal(await title.innerText(),first,'scoped ArrowLeft should restore previous event');
   await page.locator('.ce-all-events summary').click();
   assert.ok((await carousel.locator('[data-ce-active-venue]').innerText()).length>0,'event panel must always disclose venue status');
   await page.locator('[data-ce-search]').fill('AARAMBH');
   assert.equal(await carousel.locator('[data-ce-active-venue]').innerText(),'Activity Hub, Central Block','verified event venue should be shown from source metadata');
   await page.locator('[data-ce-search]').fill('CUBYC');
   assert.equal(await page.locator('[data-ce-item]:visible').count(),2,'search should filter the full event list');
   assert.equal(await page.locator('[data-ce-wheel] .ce-wheel-card').count(),2,'carousel should use the same filtered source records');
   await page.locator('[data-ce-status]').selectOption('upcoming');
   assert.equal(await page.locator('[data-ce-item]:visible').count(),1,'schedule filter should apply to the list');
   assert.equal(await page.locator('[data-ce-wheel] .ce-wheel-card').count(),1,'schedule filter should apply to the carousel');
   if([390,1440].includes(width))await page.screenshot({path:path.join(evidence,engine+'-events-'+width+'.png'),fullPage:true,animations:'disabled'});
   await page.goto(base+'/campus-life/gallery',{waitUntil:'load'});
   assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+4),'gallery page horizontal overflow at '+width);
   const zoom=page.locator('[data-campus-zoom]');
   assert.equal(await zoom.locator('.campus-zoom-layer').count(),7,'gallery must contain seven photo layers');
   await zoom.scrollIntoViewIfNeeded();
   await page.waitForFunction(()=>[...document.querySelectorAll('[data-campus-zoom] img')].every(image=>image.complete&&image.naturalWidth>0),null,{timeout:10000});
   const loaded=await zoom.locator('img').evaluateAll(images=>images.filter(i=>i.complete&&i.naturalWidth>0).length);
   assert.equal(loaded,7,'all seven campus preview images should load');
   if(width>760){
    await page.evaluate(()=>{
     document.documentElement.style.scrollBehavior='auto';
     const root=document.querySelector('[data-campus-zoom]'),rect=root.getBoundingClientRect();
     window.scrollTo(0,rect.top+window.scrollY+rect.height*.4);
    });
    await page.waitForFunction(()=>document.querySelector('[data-campus-zoom] .campus-zoom-layer')?.style.transform.includes('translate3d'),null,{timeout:5000});
    await page.waitForFunction(()=>Math.abs(document.querySelector('.campus-zoom-inner').getBoundingClientRect().top-innerHeight*.09)<4,null,{timeout:5000});
    assert.ok(await zoom.locator('.campus-zoom-layer').first().evaluate(el=>el.style.transform.includes('translate3d')),'desktop zoom layers should respond to scroll');
   }
   assert.equal(await page.locator('.media-gallery-item').count(),4,'original credited gallery should remain available');
   if([390,1440].includes(width))await page.screenshot({path:path.join(evidence,engine+'-gallery-'+width+'.png'),fullPage:true,animations:'disabled'});
   const labels=page.locator('.campus-contact-sheet .media-open span');
   assert.equal(await labels.count(),7);
   assert.ok(await labels.evaluateAll(nodes=>nodes.every(label=>{
    const text=label.getBoundingClientRect(),tile=label.closest('a').getBoundingClientRect();
    return label.scrollWidth<=label.clientWidth+1 && label.scrollHeight<=label.clientHeight+1 &&
     text.width>0 && text.height>0 && text.left>=tile.left-1 && text.right<=tile.right+1 &&
     text.top>=label.previousElementSibling.getBoundingClientRect().bottom-1 && text.bottom<=tile.bottom+1;
   })),'each caption must fit below its photograph at '+width);
   const firstPhoto=page.locator('.campus-contact-sheet .media-open').first();
   await firstPhoto.click();
   await page.keyboard.press('ArrowRight');
   await page.waitForFunction(()=>document.querySelector('#media-full').src.includes('rain-courtyard.jpg'));
   await page.keyboard.press('Escape');
   await page.waitForFunction(()=>document.activeElement===document.querySelector('.campus-contact-sheet .media-open'));
   await page.goto(base+'/campus-life/clubs',{waitUntil:'load'});
   const club=page.locator('[data-clubs]');
   assert.ok(await club.isVisible());
   const clubTitle=club.locator('[data-ce-active-title]');
   const initial=await clubTitle.innerText();
   await club.locator('[data-ce-next]').click();
   assert.notEqual(await clubTitle.innerText(),initial);
   await page.locator('[data-ce-search]').fill('zzzz-no-results');
   assert.ok(await club.isHidden());
   assert.ok(await page.locator('[data-ce-empty]').isVisible());
   await page.locator('[data-ce-search]').fill('SAMAGRA');
   assert.ok(await club.isVisible());
   assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+4),'clubs overflow at '+width);
   if(width===393){
    await page.setViewportSize({width:852,height:393});
    assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+4),'landscape overflow');
   }
   assert.deepEqual(errors,[],'no uncaught browser errors');
   results.push({engine,width,status:'PASS'});
   await context.close();
  }
  const reduced=await browser.newContext({viewport:{width:1440,height:900},reducedMotion:'reduce'});
  await reduced.route('**/*',route=>route.request().url().startsWith(base+'/')?route.continue():route.abort());
  const page=await reduced.newPage();
  await page.goto(base+'/',{waitUntil:'load'});
  await page.evaluate(()=>window.scrollTo(0,document.querySelector('[data-helix-story]').offsetTop+200));
  await page.waitForTimeout(80);
  assert.equal(await page.locator('[data-helix-story] .byc-helix-card').first().evaluate(el=>el.style.getPropertyValue('--x')),'-360px','reduced motion must keep the helix static');
  await page.goto(base+'/events',{waitUntil:'load'});
  await page.locator('.ce-wheel-stage').scrollIntoViewIfNeeded();
  const reducedStage=await page.locator('.ce-wheel-stage').boundingBox();
  const reducedWheel=await page.locator('[data-ce-wheel]').evaluate(el=>el.style.transform);
  await page.mouse.move(reducedStage.x+12,reducedStage.y+12);
  await page.mouse.move(reducedStage.x+reducedStage.width-12,reducedStage.y+reducedStage.height-12);
  assert.equal(await page.locator('[data-ce-wheel]').evaluate(el=>el.style.transform),reducedWheel,'reduced motion must disable decorative pointer tilt');
  await page.goto(base+'/campus-life/gallery',{waitUntil:'load'});
  await page.evaluate(()=>window.scrollTo(0,document.querySelector('[data-campus-zoom]').offsetTop+200));
  await page.waitForTimeout(80);
  assert.equal(await page.locator('[data-campus-zoom] .campus-zoom-layer').first().evaluate(el=>el.style.transform),'','reduced motion must keep gallery layers static');
  await reduced.close();
  results.push({engine,reducedMotion:'PASS'});
  fs.writeFileSync(path.join(evidence,'results.json'),JSON.stringify({status:'PASS',results},null,2));
  console.log('PASS: '+JSON.stringify(results));
 }finally{await browser.close();server.close();}
}
main().catch(error=>{fs.writeFileSync(path.join(evidence,'results.json'),JSON.stringify({status:'FAIL',error:error.stack||String(error)},null,2));console.error(error.stack||error);process.exitCode=1;server.close();});
