// Read-only, deployed-site audit. No sign-ins, submissions, payments or real data.
const fs=require('node:fs'),path=require('node:path');
const {chromium}=require('playwright');
const base='https://unichrist.vercel.app',root=path.resolve(__dirname,'../unichrist-web/public'),out=path.resolve('artifacts/production-qa');
const walk=d=>fs.readdirSync(d,{withFileTypes:true}).flatMap(x=>x.isDirectory()?walk(path.join(d,x.name)):[path.join(d,x.name)]);
const routes=walk(root).filter(x=>x.endsWith('.html')).map(x=>'/'+path.relative(root,x).replaceAll(path.sep,'/').replace(/\.html$/,'')).map(x=>x==='/index'?'/':x);
const important=new Set(['/','/academics','/academics/programme/BCA','/academics/programme-finder','/admissions','/campus-life','/campus-life/gallery','/Account/Login','/preview/student/dashboard','/preview/student/forms','/preview/student/cafeteria','/preview/student/printing','/preview/faculty/dashboard','/preview/faculty/attendance','/search','/contact']);
fs.mkdirSync(out,{recursive:true});
const backend='https://unichrist-backend-production.up.railway.app';
async function backendSmoke(){
 const probes=[
  {route:'/health/live',expected:200,jsonStatus:'healthy'},
  {route:'/health/ready',expected:200,jsonStatus:'ready'},
  {route:'/api/InfrastructureApi/status',expected:200,jsonStatus:'ready'},
  {route:'/api/leave-requests/mine',expected:401},
  {route:'/api/CafeteriaApi/orders/1',expected:401},
  {route:'/api/ParkingApi/logs',expected:401}
 ];
 const results=[];
 for(const probe of probes){
  const start=performance.now();let status=null,error=null;
  try{
   const r=await fetch(backend+probe.route,{redirect:'manual',cache:'no-store',signal:AbortSignal.timeout(15000)});
   status=r.status;
   if(status!==probe.expected) error='Expected '+probe.expected+', got '+status;
   else if(probe.jsonStatus && (await r.json()).status!==probe.jsonStatus)error='Unexpected readiness response';
  }catch(e){error=e.message;}
  results.push({route:probe.route,expected:probe.expected,status,latencyMs:Math.round(performance.now()-start),error});
 }
 fs.writeFileSync(path.join(out,'backend-smoke.json'),JSON.stringify({url:backend,scope:'Read-only public health and unauthenticated access probes. No credentials or write operations.',results},null,2));
 console.log('Backend public smoke: '+JSON.stringify(results));
 return results.every(r=>!r.error);
}
async function main(){
 const revisionFiles=['css/flagship-public.css','css/student-preview.css','js/student-preview.js','js/public-navigation.js','preview/student/dashboard.html','events.html','campus-life/clubs.html','css/campus-events.css','js/campus-events.js'];
 const expected=revisionFiles.map(file=>[file,fs.readFileSync(path.join(root,file),'utf8').trim()]);
 let matched=false;
 for(let i=0;i<20;i++){try{const matches=await Promise.all(expected.map(async ([file,content])=>{const url=base+'/'+file.replace(/\.html$/,'')+'?qa='+Date.now();const response=await fetch(url,{cache:'no-store',signal:AbortSignal.timeout(10000)});return response.ok&&(await response.text()).trim()===content;}));if(matches.every(Boolean)){matched=true;break}}catch{}await new Promise(r=>setTimeout(r,6000))}
 if(!matched)throw Error('Production assets do not match checked-out revision; refusing to report stale results.');
 const backendOk=await backendSmoke();
 const browser=await chromium.launch({headless:true}),results=[],failures=[];
 try{await Promise.all([390,1440].map(async width=>{
 const ctx=await browser.newContext({viewport:{width,height:900},reducedMotion:'no-preference'});
 await ctx.route('**/*',r=>['GET','HEAD'].includes(r.request().method())?r.continue():r.abort());
 const page=await ctx.newPage();let issues=[],external=[];
 page.on('pageerror',e=>issues.push('JavaScript: '+e.message));
 page.on('response',r=>{if(r.status()>=400&&!(r.request().isNavigationRequest()&&new URL(r.url()).pathname==='/404'))(r.url().startsWith(base+'/')?issues:external).push(r.status()+' '+r.url())});
 page.on('requestfailed',r=>{const failure=r.failure()?.errorText||'';if(!failure.includes('ERR_ABORTED'))(r.url().startsWith(base+'/')?issues:external).push(failure+' '+r.url())});
 await page.addInitScript(()=>{window.__audit={lcp:null,cls:0};try{new PerformanceObserver(l=>{for(const e of l.getEntries())window.__audit.lcp=e.startTime}).observe({type:'largest-contentful-paint',buffered:true})}catch{}try{new PerformanceObserver(l=>{for(const e of l.getEntries())if(!e.hadRecentInput)window.__audit.cls+=e.value}).observe({type:'layout-shift',buffered:true})}catch{}});
 for(const route of routes){issues=[];external=[];let metrics=null;const slug=route==='/'?'home':route.slice(1).replaceAll('/','--');
 try{const res=await page.goto(base+route,{waitUntil:'load',timeout:30000});if(!res||(!res.ok()&&!(route==='/404'&&res.status()===404)))issues.push('Route HTTP '+res?.status());await page.evaluate(()=>document.fonts?.ready);await page.waitForTimeout(250);
 const v=await page.evaluate(()=>{const nav=performance.getEntriesByType('navigation')[0],rr=performance.getEntriesByType('resource');return {heading:document.querySelector('main h1')?.textContent?.trim()||document.querySelector('h1')?.textContent?.trim(),scrollWidth:document.documentElement.scrollWidth,viewport:innerWidth,missingAlt:[...document.images].filter(i=>!i.hasAttribute('alt')).map(i=>i.getAttribute('src')),broken:[...document.images].filter(i=>i.getClientRects().length&&i.complete&&!i.naturalWidth&&i.getAttribute('src')).map(i=>i.getAttribute('src')),metrics:{loadMs:Math.round(nav?.loadEventEnd||0),ttfbMs:Math.round(nav?.responseStart||0),lcpMs:window.__audit?.lcp,layoutShiftSum:window.__audit?.cls,resourceCount:rr.length,reportedTransferBytes:rr.reduce((a,b)=>a+b.transferSize,0)}}});
 metrics=v.metrics;if(!v.heading)issues.push('Missing H1');if(v.scrollWidth>v.viewport+4)issues.push('Horizontal overflow '+v.scrollWidth+' > '+v.viewport);for(const i of v.broken)issues.push('Broken visible image '+i);if(v.missingAlt.length)issues.push('Missing image alternative text: '+v.missingAlt.join(', '));
 if(route.startsWith('/preview/')){const home=page.locator('.sp-top .sp-home-link');if(await home.count()!==1||!(await home.isVisible())||await home.getAttribute('href')!=='/')issues.push('Missing visible homepage return');else{const box=await home.boundingBox();if(!box||box.height<44||box.x<0||box.x+box.width>width+1)issues.push('Homepage return outside viewport or too small');}}
 }catch(e){issues.push(e.message)}
 if(important.has(route)||issues.length||external.length){try{await page.screenshot({path:path.join(out,slug+'-'+width+'.png'),fullPage:true,animations:'disabled',timeout:10000})}catch(e){issues.push('Screenshot: '+e.message)}}
 const record={route,width,metrics,issues:[...new Set(issues)],externalAssetIssues:[...new Set(external)]};results.push(record);if(issues.length)failures.push(record);
 }await ctx.close();
 }));}finally{await browser.close();fs.writeFileSync(path.join(out,'report.json'),JSON.stringify({url:base,revision:process.env.GITHUB_SHA||null,scope:'Live public pages, read-only browser navigation, external assets enabled; lab timings, not field Core Web Vitals',routes:routes.length,results,failures},null,2))}
 console.log(JSON.stringify({routes:routes.length,renders:results.length,failed:failures.length,externalAssetWarnings:results.filter(x=>x.externalAssetIssues.length).length,failures:failures.map(x=>({route:x.route,width:x.width,issues:x.issues}))},null,2));if(failures.length||!backendOk)process.exitCode=1;
}
main().catch(e=>{console.error(e);process.exitCode=1});
