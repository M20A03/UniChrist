(() => {
    "use strict";
    const history = document.getElementById("leave-history"), status = document.getElementById("leave-sync"), refresh = document.getElementById("leave-refresh");
    if (!history || !status || !refresh) return;
    let pending = false, expired = false;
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
            status.dataset.failed = "true"; status.textContent = "Could not refresh. Showing last loaded status. Try again.";
        } finally { clearTimeout(timeout); pending = false; refresh.disabled = expired; }
    }
    refresh.addEventListener("click", () => sync(true));
    document.addEventListener("visibilitychange", () => { if (!document.hidden) sync(); });
    window.addEventListener("pageshow", e => { if (e.persisted) sync(); });
    window.addEventListener("online", () => sync());
    setInterval(sync, 4000);
})();
