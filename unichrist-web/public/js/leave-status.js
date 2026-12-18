(() => {
    "use strict";
    const history = document.getElementById("leave-history"), status = document.getElementById("leave-sync"), refresh = document.getElementById("leave-refresh");
    if (!history || !status || !refresh) return;
    let pending = false, expired = false, interval = 4000, timer;
    const schedule = () => {
        clearTimeout(timer);
        if (!expired && !document.hidden) timer = setTimeout(sync, interval);
    };
    const classes = {APPROVED:"uc-status-success", REJECTED:"uc-status-danger", PENDING:"uc-status-warning"};
    async function sync(manual = false) {
        if (pending || expired || (!manual && document.hidden)) return;
        pending = true; refresh.disabled = true;
        const abort = new AbortController(), timeout = setTimeout(() => abort.abort(), 10000);
        try {
            const res = await fetch("/student/forms/status", {credentials:"same-origin",cache:"no-store",headers:{Accept:"application/json"},signal:abort.signal});
            if (res.redirected || res.status === 401 || res.status === 403) {
                expired = true; status.textContent = "Your session has ended. Sign in again to refresh."; return;
            }
            if (!res.ok || !res.headers.get("content-type")?.includes("application/json")) throw Error("Refresh failed");
            const data = await res.json();
            if (!Array.isArray(data)) throw Error("Invalid response");
            const rows = new Map(data.map(x => [String(x.requestId),x]));
            let changed = 0;
            const body = history.querySelector("tbody");
            for (const row of body.querySelectorAll("[data-leave-id]")) {
                if (!rows.has(row.dataset.leaveId)) { row.remove(); changed++; }
            }
            for (const item of [...data].reverse()) {
                if (!Number.isInteger(item.requestId) || !Object.hasOwn(classes,item.status) || body.querySelector('[data-leave-id="' + item.requestId + '"]')) continue;
                const row = body.insertRow(0);
                row.dataset.leaveId = String(item.requestId);
                row.style.overflowWrap = "anywhere";
                const lead = row.insertCell(), id = document.createElement("strong");
                id.textContent = "#" + item.requestId;
                lead.append(id, item.formType === "BLUE" ? " Blue · Activity" : " Yellow · Medical", document.createElement("br"), item.reason);
                row.insertCell().textContent = item.day;
                const label = document.createElement("span");
                label.dataset.leaveStatus = "";
                row.insertCell().append(label);
                row.insertCell().dataset.leaveNote = "";
                changed++;
            }
            history.querySelector(".uc-table-wrap").hidden = !rows.size;
            document.getElementById("leave-none").hidden = !!rows.size;
            const total = data.filter(x => x.status === "PENDING").length;
            document.getElementById("leave-total").textContent = total + " pending in recent history";
            interval = 4000;
            for (const row of history.querySelectorAll("[data-leave-id]")) {
                const item = rows.get(row.dataset.leaveId);
                if (!item || !Object.hasOwn(classes,item.status)) continue;
                const label = row.querySelector("[data-leave-status]"), note = row.querySelector("[data-leave-note]");
                if (!label || !note) continue;
                if (label.textContent.trim() !== item.status || note.textContent.trim() !== (item.reviewNote ?? "—")) {
                    label.textContent = item.status; label.className = "uc-status " + classes[item.status]; note.textContent = item.reviewNote ?? "—"; changed++;
                }
            }
            if (data.length !== history.querySelectorAll("[data-leave-id]").length) status.textContent = "Request list changed. Reload the page to view new requests.";
            else if (changed || manual || status.dataset.failed) status.textContent = changed ? "Your request status has been updated." : "Request status is up to date.";
            delete status.dataset.failed;
        } catch {
            interval = Math.min(30000, interval * 2);
            status.dataset.failed = "true"; status.textContent = "Could not refresh. Showing last loaded status. Try again.";
        } finally { clearTimeout(timeout); pending = false; refresh.disabled = expired; schedule(); }
    }
    refresh.addEventListener("click", () => sync(true));
    document.addEventListener("visibilitychange", () => { if (!document.hidden) sync(); });
    window.addEventListener("pageshow", e => { if (e.persisted) sync(); });
    window.addEventListener("online", () => sync());
    window.addEventListener("pagehide", () => clearTimeout(timer));
    schedule();
})();
