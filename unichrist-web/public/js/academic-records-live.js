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
    const tools = root.querySelector('[data-study-tools]');
    const course = tools?.querySelector('[data-course]'), period = tools?.querySelector('[data-period]');
    const count = root.querySelector('[data-study-count]');
    const estimate = root.querySelector('[data-attendance-plan]');
    let snapshot;
    function populate(select, values, label) {
        const selected = select.value;
        const unique = [...new Set(values.filter(Boolean))];
        if (selected && !unique.includes(selected)) unique.unshift(selected);
        if (JSON.stringify(unique) === select.dataset.options) return;
        select.dataset.options = JSON.stringify(unique);
        select.replaceChildren(new Option(label, ''), ...unique.map(value => new Option(value, value)));
        select.value = selected;
    }
    function applyFilters() {
        if (!snapshot || !tools || !body) return;
        const attendance = view === 'attendance';
        const rows = attendance ? snapshot.attendance : snapshot.scores;
        const key = row => attendance ? row.date.slice(3) : row.term;
        populate(course, rows.map(r=>r.course).sort(), 'All courses');
        populate(period, rows.map(key), attendance ? 'All months' : 'All terms');
        tools.hidden = false;
        const matches = rows.filter(row => (!course.value || course.value===row.course) && (!period.value || period.value===key(row)));
        const ids = new Set(matches.map(r=>String(r.id)));
        for (const tr of body.rows) tr.hidden = !ids.has(tr.dataset.recordId);
        const filtered = !!(course.value || period.value);
        const present = filtered ? matches.filter(r=>r.present).length : snapshot.summary.present;
        const total = filtered ? matches.length : snapshot.summary.total;
        count.textContent = !filtered ? '' : !matches.length ? 'No matching records. Clear filters to see all records.' :
            attendance ? present+' of '+total+' sessions in this selection · '+(100*present/total).toFixed(2)+'%' :
            matches.length+' matching assessments';
        if (estimate) {
            const needed = Math.max(0, Math.ceil((85*total-100*present)/15));
            estimate.textContent = !total ? 'No recorded sessions to estimate from.' :
                (filtered?'Selected sessions':'All recorded sessions')+' · '+present+' of '+total+' ('+(100*present/total).toFixed(2)+'%). '+
                (needed ? 'Attend the next '+needed+' consecutive sessions to reach '+(present+needed)+' of '+(total+needed)+'.' : 'You meet this estimate.');
        }
    }
    tools?.addEventListener('change',applyFilters);
    tools?.querySelector('[data-clear-filter]').addEventListener('click',()=>{
        period.value=course.value='';applyFilters();course.focus();
    });
    const plan = root.querySelector('[data-grade-plan]');
    if (plan) {
        const rows = () => [...plan.querySelectorAll('[data-grade-row]')];
        const output = plan.querySelector('output');
        const reset = () => {
            output.textContent='';
            for(const button of plan.querySelectorAll('[data-remove]')) button.disabled=rows().length===1;
        };
        plan.addEventListener('input',reset);
        plan.addEventListener('click',event=>{
            if(event.target.matches('[data-add]')){
                const clone=rows()[0].cloneNode(true);
                clone.querySelectorAll('input').forEach(input=>input.value='');
                rows().at(-1).after(clone); clone.querySelector('input').focus(); reset();
            } else if(event.target.matches('[data-remove]') && rows().length>1){
                event.target.closest('[data-grade-row]').remove();reset();plan.querySelector('[data-add]').focus();
            }
        });
        plan.addEventListener('submit',event=>{
            event.preventDefault();
            let credits=0,points=0;
            for(const row of rows()){
                const [c,g]=[...row.querySelectorAll('input')].map(input=>input.valueAsNumber);
                if(!(c>0 && g>=0 && g<=10)) {output.textContent='Check credits and grade points.';return;}
                credits+=c;points+=c*g;
            }
            output.textContent=credits>0 && Number.isFinite(points/credits)?'Estimated GPA · '+(points/credits).toFixed(2)+' / 10':'Enter valid credits.';
        });
        reset();
    }
    function lastUpdate(raw) {
        if(!raw)return 'Unavailable';
        const instant=new Date(/Z$|[+-]\d\d:\d\d$/.test(raw)?raw:raw+'Z');
        return Number.isNaN(instant.valueOf())?'Unavailable':new Intl.DateTimeFormat('en-IN',{dateStyle:'medium',timeStyle:'short',timeZone:'Asia/Kolkata'}).format(instant);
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
            const cells = [...values(record),lastUpdate(record.updatedAt)];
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
            snapshot = data;
            applyFilters();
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
