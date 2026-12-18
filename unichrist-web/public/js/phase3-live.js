(() => {
    "use strict";
    const root = document.querySelector("[data-live-workspace]");
    if (!root) return;
    const overview=root.querySelector(".live-overview");
    // Keep the inbox and connection status available while prioritising the current task.
    if(overview && !/\/dashboard\/?$/i.test(location.pathname) && matchMedia("(max-width: 760px)").matches)
        overview.open=false;
    const status=root.querySelector("[data-live-status]"), unread=root.querySelector("[data-live-unread]"),
        refresh=root.querySelector("[data-live-refresh]"), metrics=root.querySelector("[data-live-metrics]"), latest=root.querySelector("[data-live-latest]");
    let running=false, expired=false, timer, failures=0, lastId=null, hasBaseline=false, lastSignature="", lastUnread=null, connected=false;
    const changed=root.querySelector("[data-live-changed]");
    const safePath=value=>typeof value==="string"&&/^\/(student|faculty|hod|admin|vendor|security|medical|printing)\/[a-z0-9/-]+$/.test(value);
    const refreshInterval = (document.querySelector("[data-academic-live]") || document.querySelector("[data-class-board], [data-study-results]")) ? 4000 : 15000;
    function render(data){
        if(!Number.isInteger(data.unread)||!Array.isArray(data.metrics)||!Array.isArray(data.notifications))throw Error("Invalid feed");
        unread.textContent=data.unread>99?"99+":String(data.unread);
        unread.setAttribute("aria-label",data.unread+" unread notifications");
        const signature=JSON.stringify(data.metrics);
        const newest=data.notifications[0]?.id??null;
        const previousId=lastId;
        const unseen=hasBaseline
            ? data.notifications.filter(item=>Number.isInteger(item.id)&&(previousId===null||item.id>previousId))
            : [];
        // A first empty feed is a valid baseline too: the first later notification must not be discarded.
        // If the initial feed already contains academic events, refresh the authoritative snapshot once.
        const academicChanged=unseen.some(item=>item.kind==="ACADEMIC")||
            (!hasBaseline&&data.notifications.some(item=>item.kind==="ACADEMIC"));
        const academicOnly=unseen.length>0&&unseen.every(item=>item.kind==="ACADEMIC")&&signature===lastSignature;
        if(lastUnread!==null&&(newest!==lastId||signature!==lastSignature))changed.hidden=false;
        if(academicChanged)document.dispatchEvent(new CustomEvent("unichrist:academic-records-changed",{detail:{academicOnly}}));
        lastUnread=data.unread;
        hasBaseline=true;
        if(signature!==lastSignature){
            const fragment=document.createDocumentFragment();
            for(const item of data.metrics){
                if(!safePath(item.path)||!Number.isInteger(item.count)||typeof item.label!=="string")continue;
                const a=document.createElement("a"), strong=document.createElement("strong"), label=document.createElement("span");
                a.className="live-metric";a.href=item.path;strong.textContent=String(item.count);label.textContent=item.label;a.append(strong,label);fragment.append(a);
            }
            metrics.replaceChildren(fragment);lastSignature=signature;
        }
        const first=data.notifications[0];
        if(first&&typeof first.message==="string"){
            latest.hidden=false;latest.textContent="Latest: "+first.message;
            if(lastId!==null&&first.id!==lastId&&document.querySelector("[data-inbox-page]"))latest.textContent+=" · New activity available. Open Inbox to see it.";
            lastId=first.id;
        }else{latest.hidden=true;latest.textContent="";lastId=null;}
        if(!connected){status.textContent="Live updates connected · refreshes every "+(refreshInterval/1000)+" seconds";connected=true;}
    }
    function schedule(){clearTimeout(timer);if(!expired&&!document.hidden)timer=setTimeout(sync, Math.min(120000,refreshInterval*2**failures));}
    async function sync(){
        clearTimeout(timer);if(running||expired||document.hidden)return;
        running=true;refresh.disabled=true;
        const abort=new AbortController(), timeout=setTimeout(()=>abort.abort(),10000);
        try{
            const response=await fetch("/notifications/feed",{credentials:"same-origin",cache:"no-store",headers:{Accept:"application/json"},signal:abort.signal});
            if(response.redirected||response.status===401||response.status===403){expired=true;document.dispatchEvent(new CustomEvent("unichrist:session-ended"));status.textContent="Session ended. Sign in again for live updates.";return;}
            if(!response.ok||!response.headers.get("content-type")?.includes("application/json"))throw Error("Feed unavailable");
            render(await response.json());failures=0;
            if(document.querySelector("[data-class-board]"))document.dispatchEvent(new CustomEvent("unichrist:class-refresh"));
            if(document.querySelector("[data-study-results]"))document.dispatchEvent(new CustomEvent("unichrist:study-refresh"));
        }catch{failures=Math.min(3,failures+1);connected=false;status.textContent="Connection unavailable · showing last loaded data. Retrying automatically.";}
        finally{clearTimeout(timeout);running=false;refresh.disabled=expired;schedule();}
    }
    refresh.addEventListener("click",sync);
    document.addEventListener("visibilitychange",()=>{clearTimeout(timer);if(!document.hidden)sync();});
    window.addEventListener("online",sync);
    window.addEventListener("pageshow",event=>{if(event.persisted)sync();});
    sync();
})();
