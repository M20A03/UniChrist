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
            // Fresh anti-forgery tokens must not steal keyboard focus between identical reads.
            const signature = markup.replace(/<input[^>]*name="__RequestVerificationToken"[^>]*>/gi, "");
            if (previous !== signature) {
                const next = new DOMParser().parseFromString(markup,"text/html").querySelector("[data-study-results]");
                if (!next) throw Error();
                const focused = document.activeElement;
                const selectedLink = panel.contains(focused) && focused.getAttribute("href");
                const order = focused.closest("[data-order]")?.dataset.order;
                const ticket = focused.closest("[data-ticket]")?.dataset.ticket;
                const open = new Set([...panel.querySelectorAll("details[open]")].map(d => d.closest("[data-ticket]")?.dataset.ticket));
                for (const details of next.querySelectorAll("details")) {
                    if (open.has(details.closest("[data-ticket]")?.dataset.ticket)) details.open = true;
                }
                const offset = panel.scrollLeft;
                panel.replaceChildren(...next.childNodes);
                panel.dispatchEvent(new CustomEvent("study-refresh", {bubbles:true}));
                panel.scrollLeft = offset;
                if (order) {
                    const article = Array.from(panel.querySelectorAll("[data-order]")).find(el => el.dataset.order === order);
                    const button = Array.from(article?.querySelectorAll("button") || []).find(el => el.value === focused.value);
                    if (article) article.tabIndex = -1;
                    (button || article || document.querySelector("[data-live-refresh]"))?.focus({preventScroll:true});
                } else if (selectedLink || ticket) {
                    const target = Array.from(panel.querySelectorAll("a,summary")).find(el => selectedLink
                        ? el.getAttribute("href") === selectedLink : el.closest("[data-ticket]")?.dataset.ticket === ticket);
                    (target || document.querySelector("#resource-clear") || document.querySelector("[data-live-refresh]"))?.focus({preventScroll:true});
                }
                previous = signature;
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
