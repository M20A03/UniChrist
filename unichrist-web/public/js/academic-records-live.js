(() => {
    "use strict";
    const root = document.querySelector("[data-academic-live]");
    if (!root) return;
    const view = root.dataset.academicView || "attendance";
    const status = root.querySelector("[data-academic-status]");
    const summary = root.querySelector("[data-academic-summary]");
    const empty = root.querySelector("[data-academic-empty]");
    const body = view === "attendance" ? root.querySelector("#studentAttendanceRows")
        : view === "marks" ? root.querySelector("#studentScoreRows") : null;
    let running = false, stopped = false, controller = null, lastSignature = "", pendingSync = false, pendingEvent = null, retryTimer = null, failures = 0;

    function formatScore(value) {
        const number = Number(value);
        return Number.isFinite(number) ? number.toFixed(2).replace(/\.?0+$/, "") : "—";
    }
    function values(record) {
        if (view === "attendance") return [record.date, record.course, record.period ?? "—", record.present ? "Present" : "Absent"];
        return [record.course, record.term, record.assessment, formatScore(record.score) + " / " + formatScore(record.maximum)];
    }
    function reconcile(records) {
        if (!body) return;
        const existing = new Map([...body.querySelectorAll("tr[data-record-id]")].map(row => [row.dataset.recordId, row]));
        const fragment = document.createDocumentFragment();
        for (const record of records) {
            if (!Number.isInteger(record.id)) continue;
            const key = String(record.id);
            let row = existing.get(key);
            const wasPresent = Boolean(row);
            if (!row) row = document.createElement("tr");
            row.dataset.recordId = key;
            const cells = values(record);
            let changed = false;
            cells.forEach((value, index) => {
                let cell = row.children[index];
                if (!cell) { cell = document.createElement("td"); row.append(cell); }
                const next = String(value ?? "—");
                if (cell.textContent !== next) { if (wasPresent) changed = true; cell.textContent = next; }
            });
            while (row.children.length > cells.length) row.lastElementChild.remove();
            if (changed) { row.classList.add("academic-record-updated"); window.setTimeout(() => row.classList.remove("academic-record-updated"), 950); }
            fragment.append(row);
        }
        body.replaceChildren(fragment);
    }
    function updateSummary(data) {
        if (!summary) return;
        if (view === "dashboard" || view === "attendance") {
            const total = data.summary.total, present = data.summary.present;
            if (total === 0) summary.textContent = "No records";
            else if (view === "dashboard") summary.textContent = Number(data.summary.percentage).toFixed(1) + "%";
            else summary.textContent = present + " of " + total + " sessions · " + Number(data.summary.percentage).toFixed(1) + "%";
        } else if (view === "marks") {
            summary.textContent = data.scores.length + " recent assessment record(s)";
        }
    }
    async function sync(event) {
        if (stopped || document.hidden) return;
        if (running) { pendingSync = true; if (event) pendingEvent = event; return; }
        running = true;
        controller = new AbortController();
        try {
            const response = await fetch("/student/academic/records", {
                credentials: "same-origin", cache: "no-store",
                headers: { Accept: "application/json" }, signal: controller.signal
            });
            if (response.redirected || response.status === 401 || response.status === 403) {
                stopped = true;
                if (status) status.textContent = "Your session has ended. Sign in again to view current academic records.";
                return;
            }
            if (!response.ok || !response.headers.get("content-type")?.includes("application/json")) throw new Error("Academic snapshot unavailable");
            const data = await response.json();
            if (controller.signal.aborted || document.hidden) return;
            const recovered = failures > 0;
            clearTimeout(retryTimer);
            failures = 0;
            if (!Array.isArray(data.attendance) || !Array.isArray(data.scores) || !data.summary ||
                !Number.isInteger(data.summary.total) || !Number.isInteger(data.summary.present)) throw new Error("Invalid academic snapshot");
            const signature = JSON.stringify(data);
            const changed = lastSignature !== "" && signature !== lastSignature;
            if (view === "attendance") {
                reconcile(data.attendance);
                if (empty) empty.hidden = data.attendance.length > 0;
            } else if (view === "marks") {
                reconcile(data.scores);
                if (empty) empty.hidden = data.scores.length > 0;
            }
            updateSummary(data);
            if (status && changed) status.textContent = "Academic records updated · " + new Intl.DateTimeFormat("en-IN", { hour: "2-digit", minute: "2-digit", timeZone: "Asia/Kolkata" }).format(new Date()) + " IST";
            else if (status && (recovered || lastSignature === "")) status.textContent = "Live academic records connected.";
            lastSignature = signature;
            if (event?.detail?.academicOnly) {
                const notice = document.querySelector("[data-live-changed]");
                if (notice) notice.hidden = true;
            }
        } catch (error) {
            if (error.name !== "AbortError") {
                failures = Math.min(4, failures + 1);
                if (status) status.textContent = "We couldn’t refresh academic records. Showing the last saved data; retrying automatically.";
                clearTimeout(retryTimer);
                retryTimer = window.setTimeout(() => sync(), Math.min(60000, 4000 * (2 ** failures)));
            }
        } finally {
            running = false;
            controller = null;
            if (pendingSync && !document.hidden && !stopped && failures === 0) { const next = pendingEvent; pendingSync = false; pendingEvent = null; sync(next); }
            else if (failures > 0) { pendingSync = false; pendingEvent = null; }
        }
    }
    document.addEventListener("unichrist:academic-records-changed", event => sync(event));
    document.addEventListener("visibilitychange", () => {
        if (document.hidden) { clearTimeout(retryTimer); pendingSync = false; pendingEvent = null; controller?.abort(); }
        else sync();
    });
    window.addEventListener("pagehide", () => { clearTimeout(retryTimer); controller?.abort(); });
    window.addEventListener("pageshow", e => { if (e.persisted) sync(); });
    window.addEventListener("online", () => { clearTimeout(retryTimer); failures = 0; sync(); });
    sync();
})();
