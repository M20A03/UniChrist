// Deterministic browser checks for the actual authenticated client script with mocked HTTP responses.
const assert=require("node:assert/strict");
const fs=require("node:fs");
const http=require("node:http");
const path=require("node:path");
const playwright=require("playwright");
const engine=process.env.FLAGSHIP_BROWSER||"chromium";
const js=fs.readFileSync(path.join(__dirname,"../UniChristBackend/wwwroot/js/phase3-live.js"));
const css=fs.readFileSync(path.join(__dirname,"../UniChristBackend/wwwroot/css/phase3-live.css"));
let status=200, calls=0;
let payload={unread:0,notifications:[],metrics:[{label:"Ready orders",count:0,path:"/student/cafeteria"}]};
const markup='<!doctype html><html><head><meta name="viewport" content="width=device-width,initial-scale=1"><link rel="stylesheet" href="/phase3.css"></head><body><section class="live-workspace" data-live-workspace><div class="live-workspace-header"><p data-live-status role="status">Connecting</p><a href="/notifications">Inbox <span data-live-unread>—</span></a><button data-live-refresh>Refresh</button></div><div class="live-metrics" data-live-metrics></div><p data-live-latest hidden></p><p data-live-changed hidden>New activity detected</p></section><textarea id="draft"></textarea><script>window.__academicEvents=[];document.addEventListener("unichrist:academic-records-changed",event=>window.__academicEvents.push(event.detail));</script><script src="/phase3.js" defer></script></body></html>';
const server=http.createServer((req,res)=>{
    if(req.url==="/phase3.js"){res.writeHead(200,{"content-type":"application/javascript"});return res.end(js);}
    if(req.url==="/phase3.css"){res.writeHead(200,{"content-type":"text/css"});return res.end(css);}
    if(req.url==="/notifications/feed"){calls++;res.writeHead(status,{"content-type":"application/json","cache-control":"no-store"});return res.end(JSON.stringify(payload));}
    res.writeHead(200,{"content-type":"text/html"});res.end(markup);
});
async function main(){
    await new Promise(r=>server.listen(0,"127.0.0.1",r));
    const browser=await playwright[engine].launch({headless:true});
    try{
        const page=await browser.newPage({viewport:{width:390,height:844}});const errors=[];
        page.on("pageerror",e=>errors.push(e.message));
        await page.goto("http://127.0.0.1:"+server.address().port);
        await page.waitForFunction(()=>document.querySelector("[data-live-unread]").textContent==="0");
        await page.locator("#draft").fill("Unsaved form text");
        // The first successful feed is empty. A later first-ever academic notification must still dispatch.
        payload={unread:1,notifications:[{id:1,kind:"ACADEMIC",message:"Attendance changed"}],metrics:[{label:"Ready orders",count:0,path:"/student/cafeteria"}]};
        await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>window.__academicEvents.length===1);
        assert.equal(await page.evaluate(()=>window.__academicEvents[0].academicOnly),true);
        payload={unread:2,notifications:[{id:2,message:"<img src=x onerror=alert(1)>"}],metrics:[{label:"Ready orders",count:1,path:"/student/cafeteria"},{label:"Untrusted",count:99,path:"javascript:alert(1)"}]};
        await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>document.querySelector("[data-live-unread]").textContent==="2");
        assert.equal(await page.locator("#draft").inputValue(),"Unsaved form text");
        assert.equal(await page.locator("[data-live-latest] img").count(),0);
        assert.equal(await page.locator("[data-live-metrics] a").count(),1);
        assert.ok(await page.locator("[data-live-changed]").isVisible());
        assert.equal(await page.locator("[data-live-metrics] strong").textContent(),"1");
        // A repeated delivery cannot create a second academic change event.
        payload.metrics[0].count=3;
        await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>document.querySelector("[data-live-metrics] strong").textContent==="3");
        assert.equal(await page.evaluate(()=>window.__academicEvents.length),1);
        // Simulate visibility and reconnect through browser events, keeping the saved draft in place.
        await page.evaluate(()=>{
            Object.defineProperty(document,"hidden",{configurable:true,value:true});
            document.dispatchEvent(new Event("visibilitychange"));
            window.dispatchEvent(new Event("online"));
        });
        assert.equal(calls,4);
        payload.metrics[0].count=4;
        await page.evaluate(()=>{
            delete document.hidden;
            document.dispatchEvent(new Event("visibilitychange"));
            window.dispatchEvent(new Event("online"));
        });
        await page.waitForFunction(()=>document.querySelector("[data-live-metrics] strong").textContent==="4");
        assert.equal(calls,5);
        assert.equal(await page.locator("#draft").inputValue(),"Unsaved form text");
        status=503;await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>document.querySelector("[data-live-status]").textContent.includes("Connection unavailable"));
        assert.equal(await page.locator("[data-live-unread]").textContent(),"2");
        status=200;payload.unread=0;await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>document.querySelector("[data-live-unread]").textContent==="0");
        assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+1));
        status=401;await page.locator("[data-live-refresh]").click();
        await page.waitForFunction(()=>document.querySelector("[data-live-status]").textContent.includes("Session ended"));
        assert.ok(await page.locator("[data-live-refresh]").isDisabled());
        assert.deepEqual(errors,[]);assert.equal(calls,8);
        console.log("PASS: "+engine+" · Phase 3 live client: refresh, unread counts, safe rendering, stale data, recovery, session expiry, no lost form input.");
    }finally{await browser.close();server.close();}
}
main().catch(e=>{console.error(e);server.close();process.exitCode=1;});
