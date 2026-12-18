(() => {
    const list = document.getElementById("class-messages");
    const status = document.getElementById("class-status");
    if (!list || !status) return;
    let busy = false, ended = false;
    function clear() {
        ended = true;
        list.replaceChildren();
        status.textContent = "Sign in again to read your announcements.";
    }
    document.addEventListener("unichrist:session-ended", clear);
    document.addEventListener("unichrist:class-refresh", async () => {
        if (busy || ended || document.hidden) return;
        busy = true;
        const abort = new AbortController();
        const timer = setTimeout(() => abort.abort(), 8500);
        try {
            const url = new URL(location.href);
            url.searchParams.set("fragment", "rows");
            const response = await fetch(url, {cache:"no-store", signal:abort.signal});
            if (response.redirected || [401,403].includes(response.status)) return clear();
            if (response.status === 404) {
                list.replaceChildren();
                status.textContent = "This announcement is no longer available.";
                return;
            }
            if (!response.ok) throw Error();
            const updated = new DOMParser().parseFromString(await response.text(), "text/html").getElementById("class-messages");
            if (ended) return;
            if (!updated) throw Error();
            if (!list.isEqualNode(updated)) {
                list.replaceChildren(...updated.childNodes);
                status.textContent = "Announcements updated.";
            } else status.textContent = "";
        } catch {
            if (!ended) status.textContent = "Showing the last saved messages. Use Refresh to try again.";
        } finally {
            clearTimeout(timer);
            busy = false;
        }
    });
})();
