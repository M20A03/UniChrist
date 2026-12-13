// Run: NODE_PATH=/path/to/playwright/node_modules node tests/verify_flagship_static.js
// Tests the committed static preview through a local HTTP server, without real accounts.
const fs = require('node:fs');
const path = require('node:path');
const http = require('node:http');
const assert = require('node:assert/strict');
const { chromium } = require('playwright');
const root = path.resolve(__dirname, '../unichrist-web/public');
const out = path.resolve(process.env.FLAGSHIP_QA_OUT || 'artifacts/flagship-qa');
fs.mkdirSync(out,{recursive:true});
const walk = dir => fs.readdirSync(dir,{withFileTypes:true}).flatMap(x=>x.isDirectory()?walk(path.join(dir,x.name)):[path.join(dir,x.name)]);
const pages = walk(root).filter(x=>x.endsWith('.html')).map(x=>'/'+path.relative(root,x).replaceAll(path.sep,'/').replace(/\.html$/,'')).map(x=>x==='/index'?'/':x);
const types={'.html':'text/html; charset=utf-8','.css':'text/css','.js':'application/javascript','.jpg':'image/jpeg','.jpeg':'image/jpeg','.png':'image/png','.webp':'image/webp','.svg':'image/svg+xml','.woff2':'font/woff2'};
function resolve(url){let p=decodeURIComponent(new URL(url,'http://localhost').pathname);if(p==='/')p='/index.html';const f=path.resolve(root,'.'+p);if(f!==root&&!f.startsWith(root+path.sep))return null;for(const x of [f,f+'.html',path.join(f,'index.html')])if(fs.existsSync(x)&&fs.statSync(x).isFile())return x;return null;}
const server=http.createServer((req,res)=>{try{const f=resolve(req.url);if(!f){res.writeHead(404);res.end('Not found');return;}res.writeHead(200,{'Content-Type':types[path.extname(f)]||'application/octet-stream'});fs.createReadStream(f).pipe(res);}catch(e){res.writeHead(400);res.end('Invalid request');}});
async function main(){
 await new Promise(r=>server.listen(0,'127.0.0.1',r));
 const base='http://127.0.0.1:'+server.address().port,browser=await chromium.launch({headless:true});
 const failures=[],results=[];
 try{
 assert.equal(pages.length,122,'Static route inventory changed; update expected scope explicitly');
 for(const width of [390,1440]){
 const ctx=await browser.newContext({viewport:{width,height:900},reducedMotion:'reduce'});
 // Keep this test deterministic: external CDN requests are excluded; local assets still load.
 await ctx.route('**/*',route=>route.request().url().startsWith(base+'/')?route.continue():route.abort());
 const page=await ctx.newPage();let errors=[];
 page.on('pageerror',err=>errors.push(err.message));
 page.on('response',r=>{if(r.url().startsWith(base+'/')&&r.status()>=400)errors.push('HTTP '+r.status()+' '+r.url());});
 for(const route of pages){
 errors=[];try{
 const res=await page.goto(base+route,{waitUntil:'domcontentloaded',timeout:20000});
 if(!res||res.status()!==200)throw Error('Route did not render');
 const info=await page.evaluate(()=>({title:document.title,heading:document.querySelector('main h1')?.textContent?.trim()||document.querySelector('h1')?.textContent?.trim(),ids:[...document.querySelectorAll('[id]')].map(x=>x.id),links:[...document.querySelectorAll('a[href]')].map(x=>x.getAttribute('href')),width:document.documentElement.scrollWidth,viewport:innerWidth}));
 if(!info.heading)errors.push('Missing H1');
 if(new Set(info.ids).size!==info.ids.length)errors.push('Duplicate IDs');
 if(info.width>info.viewport+4)errors.push('Horizontal overflow '+info.width+' > '+info.viewport);
 for(const h of info.links){if(h==='#'){errors.push('Dead href=#');continue;}if(h.startsWith('/')&&!h.startsWith('//')&&!resolve(h))errors.push('Missing local destination '+h);}
 const slug=route==='/'?'home':route.slice(1).replaceAll('/','--');
 await page.screenshot({path:path.join(out,slug+'-'+width+'.png'),fullPage:true,animations:'disabled',timeout:20000});
 }catch(e){errors.push(e.message);}
 results.push({route,width,errors:[...new Set(errors)]});if(errors.length)failures.push({route,width,errors:[...new Set(errors)]});
 }
 await ctx.close();
 }
 const context=await browser.newContext({viewport:{width:1440,height:900},reducedMotion:'reduce'});await context.route('**/*',r=>r.request().url().startsWith(base+'/')?r.continue():r.abort());
 const p=await context.newPage();
 const check=async(name,fn)=>{try{await fn();results.push({name,pass:true});}catch(e){failures.push({name,error:e.message});}};
 await check('programme finder',async()=>{await p.goto(base+'/academics/programme-finder');await p.locator('#pfQuery').fill('BCA');assert.match(await p.locator('#pfCount').innerText(),/1 of 11/);await p.locator('#pfQuery').fill('no-match-123');assert(await p.locator('#pfEmpty').isVisible());await p.locator('#pfReset').click();assert.match(await p.locator('#pfCount').innerText(),/11 of 11/);await p.locator('#pfLevel').selectOption('UG');assert.match(await p.locator('#pfCount').innerText(),/7 of 11/);});
 await check('fee calculator',async()=>{await p.goto(base+'/admissions/fees');await p.locator('#fx-cost-0').fill('10000');await p.locator('#fx-cost-1').fill('2000');await p.locator('#fx-cost-2').fill('500');await p.locator('#fx-budget button').click();assert.match(await p.locator('#fx-budget-result').innerText(),/12,500/);});
 await check('gallery filter and dialog',async()=>{await p.goto(base+'/campus-life/gallery');await p.locator('img[src="/images/byc-nagasandra-cc0.jpg"]').scrollIntoViewIfNeeded();await p.waitForFunction(()=>{const i=document.querySelector('img[src="/images/byc-nagasandra-cc0.jpg"]');return i.complete&&i.naturalWidth>0;});assert.equal(await p.locator('[data-media-category="campus"]').count(),2);await p.locator('[data-media-filter=library]').click();assert.equal(await p.locator('.media-gallery-item:visible').count(),1);await p.locator('.media-gallery-item:visible .media-open').click();assert(await p.locator('#media-dialog').isVisible());await p.keyboard.press('Escape');assert(!(await p.locator('#media-dialog').isVisible()));});
 await check('cafeteria cart',async()=>{await p.goto(base+'/preview/student/cafeteria');await p.locator('[data-food="Masala dosa"]').click();assert.match(await p.locator('#cart-total').innerText(),/45/);await p.locator('#checkout').click();assert.match(await p.locator('#result').innerText(),/Sample order/);});
 await check('parking reservation',async()=>{await p.goto(base+'/preview/student/parking');await p.locator('[data-slot="1"]').click();await p.locator('#reserve-slot').click();assert.match(await p.locator('#result').innerText(),/reserved/i);await p.locator('#cancel-slot').click();assert.match(await p.locator('#result').innerText(),/cancelled/i);});
 await check('print estimate',async()=>{await p.goto(base+'/preview/student/printing');await p.locator('#pages').fill('10');await p.locator('#copies').fill('2');await p.locator('#binding').selectOption('25');await p.locator('#print-centre').selectOption('Academic block food-court centre');assert.match(await p.locator('#print-cost').innerText(),/70/);await p.locator('#print-form button[type=submit]').click();assert.match(await p.locator('#result').innerText(),/DEMO-PRINT/);assert.match(await p.locator('#result').innerText(),/Academic block food-court centre/);});
 await check('print page range and invalid input',async()=>{await p.goto(base+'/preview/student/printing');await p.locator('#pages').fill('10');await p.locator('#copies').fill('2');await p.locator('#binding').selectOption('25');await p.locator('#print-range').fill('1-3, 3, 5');assert.equal(await p.locator('#print-cost').innerText(),'₹58');await p.locator('#print-range').fill('11');assert(await p.locator('#print-form button[type=submit]').isDisabled());await p.locator('#print-range').fill('');assert.equal(await p.locator('#print-cost').innerText(),'₹70');});
 await check('dining outlet search and deep link',async()=>{await p.goto(base+'/preview/student/cafeteria?outlet=bakery');assert.match(await p.locator('#dx-menu-title').innerText(),/pastry/i);await p.locator('#dx-outlet-search').fill('bakery');assert.equal(await p.locator('[data-outlet]:visible').count(),1);await p.locator('#dx-outlet-search').fill('');assert.equal(await p.locator('[data-outlet]:visible').count(),10);await p.locator('[data-outlet="restaurant-2"]').click();assert.match(p.url(),/outlet=restaurant-2/);});
 await check('public keyboard and mobile search navigation',async()=>{await p.setViewportSize({width:390,height:900});await p.goto(base+'/academics');await p.locator('#pubNavToggle').click();assert(await p.locator('.uc-mobile-search a').isVisible());await p.locator('.pub-nav-trigger').first().focus();await p.keyboard.press('ArrowDown');assert.equal(await p.locator('.pub-nav-trigger').first().getAttribute('aria-expanded'),'true');await p.keyboard.press('Escape');assert.equal(await p.locator('.pub-nav-trigger').first().getAttribute('aria-expanded'),'false');await p.keyboard.press('Escape');assert.equal(await p.locator('#pubNavToggle').getAttribute('aria-expanded'),'false');await p.setViewportSize({width:1440,height:900});});
 await check('ID reverse',async()=>{await p.goto(base+'/preview/student/idcard');await p.locator('#nx-flip-id').click();assert(await p.locator('#nx-id-back').isVisible());assert(!(await p.locator('#nx-id-front').isVisible()));});
 await check('timetable day',async()=>{await p.goto(base+'/preview/student/timetable');await p.locator('[data-focus-day="1"]').first().click();assert.equal(await p.locator('[data-day="1"]').getAttribute('aria-pressed'),'true');assert.match(await p.locator('#schedule').innerText(),/Operating systems/);});
 await check('workspace selector and faculty attendance',async()=>{await p.goto(base+'/Account/Login');await p.locator('a[href="/preview/faculty/dashboard"]').first().click();await p.locator('a[href="/preview/faculty/attendance"]').first().click();await p.locator('#fac-date').fill('2026-12-13');await p.locator('.fac-att').first().selectOption('Absent');await p.locator('#fac-attendance button').click();assert.match(await p.locator('#fac-result').innerText(),/3 of 4 present/);});
 await check('faculty marks and request decision',async()=>{await p.goto(base+'/preview/faculty/marks');await p.locator('#fac-max').selectOption('50');await p.locator('.fac-mark').first().fill('45');await p.locator('#fac-marks button').click();assert.match(await p.locator('#fac-result').innerText(),/Saved 4/);await p.goto(base+'/preview/faculty/requests');await p.locator('[data-decision="Approved"]').first().click();assert.equal(await p.locator('[data-state]').first().innerText(),'Approved');});
 await check('ten outlet menus and multi-outlet cart',async()=>{await p.goto(base+'/preview/student/cafeteria');assert.equal(await p.locator('[data-outlet]').count(),10);await p.locator('[data-food="Masala dosa"]').click();await p.locator('[data-outlet="bakery"]').click();assert.equal(await p.locator('.dx-food:visible').count(),3);await p.locator('[data-food="Eggless cupcake"]').click();assert.match(await p.locator('#cart-total').innerText(),/80/);await p.locator('[data-outlet="cafe-5"]').click();assert.match(await p.locator('#dx-menu-title').innerText(),/5/);});
 await check('browser-local PDF selection and removal',async()=>{await p.goto(base+'/preview/student/printing');const f=p.locator('[data-pdf-input]');await f.setInputFiles({name:'sample.pdf',mimeType:'application/pdf',buffer:Buffer.from('%PDF-1.4\n% demonstration fixture\n%%EOF')});await p.locator('[data-pdf-name]').waitFor({state:'visible'});assert.equal(await p.locator('[data-pdf-name]').innerText(),'sample.pdf');assert.match(await p.locator('[data-pdf-open]').getAttribute('href'),/^blob:/);assert.equal(await p.locator('#pages').inputValue(),'');await p.locator('#pages').fill('5');await p.locator('#print-form button[type=submit]').click();assert.match(await p.locator('#result').innerText(),/DEMO-PRINT/);await p.locator('[data-pdf-remove]').click();assert(!(await p.locator('.pdf-info').isVisible()));await f.setInputFiles({name:'invalid.pdf',mimeType:'application/pdf',buffer:Buffer.from('not a PDF')});await p.locator('[data-pdf-status]').filter({hasText:'does not have a PDF signature'}).waitFor();});
 await context.close();
 }finally{await browser.close();server.close();fs.writeFileSync(path.join(out,'report.json'),JSON.stringify({pages:pages.length,results,failures},null,2));}
 if(failures.length){console.error(JSON.stringify(failures,null,2));process.exitCode=1;}else console.log('PASS: '+pages.length+' routes × two viewport sizes and twelve workflow checks.');
}
main().catch(e=>{console.error(e);server.close();process.exitCode=1;});
