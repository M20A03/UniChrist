(() => {
    "use strict";
    const panel = document.querySelector("[data-study-results]");
    const status = document.querySelector("[data-study-sync]");
    if (!panel || !status) return;
    let running = false, ended = false, previous = null;
    const expire = () => {
        ended = true;
        panel.replaceChildren();
        status.textContent = "Sign in again to see these records.";
    };
    document.addEventListener("unichrist:session-ended", expire);
    document.addEventListener("unichrist:study-refresh", async () => {
        if (running || ended || document.hidden) return;
        running = true;
        const abort = new AbortController(), timer = setTimeout(() => abort.abort(), 9000);
        try {
            const url = new URL(location.href);
            url.searchParams.set("fragment", "rows");
            const response = await fetch(url, {cache:"no-store", signal:abort.signal});
            if (response.redirected || [401,403].includes(response.status)) return expire();
            if (!response.ok) throw Error();
            const markup = await response.text();
            if (ended) return;
            if (previous !== markup) {
                const next = new DOMParser().parseFromString(markup,"text/html").querySelector("[data-study-results]");
                if (!next) throw Error();
                const focused = document.activeElement;
                const selectedLink = panel.contains(focused) && focused.getAttribute("href");
                const ticket = focused.closest("[data-ticket]")?.dataset.ticket;
                const open = new Set([...panel.querySelectorAll("details[open]")].map(d => d.closest("[data-ticket]")?.dataset.ticket));
                for (const details of next.querySelectorAll("details")) {
                    if (open.has(details.closest("[data-ticket]")?.dataset.ticket)) details.open = true;
                }
                const offset = panel.scrollLeft;
                panel.replaceChildren(...next.childNodes);
                panel.dispatchEvent(new CustomEvent("study-refresh", {bubbles:true}));
                panel.scrollLeft = offset;
                if (selectedLink || ticket) {
                    const target = Array.from(panel.querySelectorAll("a,summary")).find(el => selectedLink
                        ? el.getAttribute("href") === selectedLink : el.closest("[data-ticket]")?.dataset.ticket === ticket);
                    (target || document.querySelector("#resource-clear") || document.querySelector("[data-live-refresh]"))?.focus({preventScroll:true});
                }
                previous = markup;
            }
            status.textContent = "";
        } catch {
            if (!ended) status.textContent = "Showing the last available records. Use Refresh to try again.";
        } finally {
            clearTimeout(timer);
            running = false;
        }
    });
})();
