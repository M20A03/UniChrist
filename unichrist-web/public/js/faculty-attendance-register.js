(() => {
    "use strict";
    const form = document.querySelector("[data-attendance-register]");
    if (!form) return;
    const rows = [...form.querySelectorAll("[data-attendance-row]")];
    const save = form.querySelector("[data-attendance-save]");
    const feedback = form.querySelector("[data-register-feedback]");
    const presentCount = form.querySelector("[data-count-present]");
    const absentCount = form.querySelector("[data-count-absent]");
    const unmarkedCount = form.querySelector("[data-count-unmarked]");
    const dirtyCount = form.querySelector("[data-dirty-count]");
    let dirty = 0;
    let submitting = false;

    function update() {
        let present = 0, absent = 0, unmarked = 0;
        dirty = 0;
        for (const row of rows) {
            const select = row.querySelector("[data-attendance-status]");
            if (!select) continue;
            if (select.value === "present") present++;
            else if (select.value === "absent") absent++;
            else unmarked++;
            const changed = select.value !== select.dataset.initial;
            row.classList.toggle("is-dirty", changed);
            if (changed) dirty++;
        }
        if (presentCount) presentCount.textContent = String(present);
        if (absentCount) absentCount.textContent = String(absent);
        if (unmarkedCount) unmarkedCount.textContent = String(unmarked);
        if (dirtyCount) dirtyCount.textContent = dirty + (dirty === 1 ? " unsaved change" : " unsaved changes");
        if (save) save.disabled = dirty === 0 || submitting;
    }

    form.addEventListener("change", event => {
        if (event.target instanceof HTMLSelectElement && event.target.matches("[data-attendance-status]")) update();
    });
    form.addEventListener("submit", event => {
        update();
        if (dirty === 0) { event.preventDefault(); return; }
        submitting = true;
        if (save) save.disabled = true;
        if (feedback) feedback.textContent = "Saving attendance for this session…";
    });
    window.addEventListener("beforeunload", event => {
        if (dirty > 0 && !submitting) { event.preventDefault(); event.returnValue = ""; }
    });
    update();
})();
