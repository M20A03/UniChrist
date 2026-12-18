(() => {
    "use strict";
    const get = id => document.getElementById(id);
    const rows = get("review-rows"), state = get("review-state"), kind = get("review-kind");
    if (!rows || !state || !kind) return;
    const refresh = get("review-refresh"), feedback = get("review-feedback");
    const url = new URL(location.href);
    get("review-filter").hidden = false;
    for (const field of [state, kind]) {
        const selected = url.searchParams.get(field.id);
        if (selected && Array.from(field.options).some(o => o.value === selected)) field.value = selected;
        field.addEventListener("change", () => {
            if (field.value) url.searchParams.set(field.id, field.value);
            else url.searchParams.delete(field.id);
            url.hash = "";
            history.replaceState(null, "", url);
            filter();
        });
    }
    function filter() {
        const all = rows.querySelectorAll("article");
        let visible = 0, pending = 0;
        for (const row of all) {
            row.hidden = !!((state.value && state.value !== row.dataset.state) || (kind.value && kind.value !== row.dataset.kind));
            if (!row.hidden) visible++;
            if (row.dataset.state === "PENDING") pending++;
        }
        get("review-count").textContent = visible + " of " + all.length + " shown · " + pending + " pending in the queue";
    }
    filter();
    const selected = get(location.hash.slice(1));
    if (selected && rows.contains(selected) && !selected.hidden) selected.scrollIntoView({block:"center"});
    let timer, busy = false, expired = false, delay = 3500;
    rows.addEventListener("submit", event => {
        const row = event.target.closest("article");
        const decision = event.submitter?.value;
        if (!decision || !confirm((decision === "APPROVED" ? "Approve " : "Reject ") + row.querySelector("h3").textContent + "? The decision is final and the student will see your note.")) {
            event.preventDefault();
            return;
        }
        url.hash = row.id;
        event.target.action = "/faculty/requests/review" + url.search + url.hash;
    });
    function schedule() { clearTimeout(timer); if (!expired && !document.hidden) timer = setTimeout(sync, delay); }
    async function sync() {
        if (busy || document.hidden || expired) return;
        busy = refresh.disabled = true;
        const abort = new AbortController(), timeout = setTimeout(() => abort.abort(), 9000);
        try {
            const res = await fetch("/faculty/requests?fragment=rows", {cache:"no-store",signal:abort.signal});
            if (res.redirected || res.status === 401 || res.status === 403) {
                expired = true;
                rows.replaceChildren();
                filter();
                feedback.textContent = "Sign in again to view the review queue.";
                return;
            }
            if (!res.ok) throw Error();
            const next = new DOMParser().parseFromString(await res.text(),"text/html").getElementById("review-rows");
            if (!next) throw Error();
            const ids = new Set(Array.from(next.querySelectorAll("article"), row => row.id));
            for (const row of rows.querySelectorAll("article")) if (!ids.has(row.id)) row.remove();
            if (!ids.size) {
                if (!rows.querySelector("p")) rows.replaceChildren(...next.children);
            } else {
                rows.querySelector(":scope > p")?.remove();
                for (const incoming of Array.from(next.querySelectorAll("article")).reverse()) {
                    const row = get(incoming.id);
                    if (!row) rows.prepend(incoming);
                    else if (row.dataset.state !== incoming.dataset.state) {
                        const focused = row.contains(document.activeElement);
                        incoming.querySelector("details").open = row.querySelector("details").open;
                        row.replaceWith(incoming);
                        if (focused) refresh.focus({preventScroll:true});
                    }
                }
            }
            filter();
            delay = 3500;
            feedback.textContent = "";
        } catch {
            delay = Math.min(30000, delay * 2);
            feedback.textContent = "The queue could not refresh. Showing the last saved list.";
        } finally {
            clearTimeout(timeout);
            busy = false;
            refresh.disabled = expired;
            schedule();
        }
    }
    refresh.addEventListener("click", sync);
    document.addEventListener("visibilitychange", () => document.hidden ? clearTimeout(timer) : sync());
    window.addEventListener("online", sync);
    window.addEventListener("pageshow", e => { if (e.persisted) sync(); });
    window.addEventListener("pagehide", () => clearTimeout(timer));
    schedule();
})();
