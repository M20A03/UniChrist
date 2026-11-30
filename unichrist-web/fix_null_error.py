with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    text = f.read()

# Replace fragile lines in calculateAttendance
old_segment = """            disp.innerText = currentAdjustedPercentage + "%";
            bar.style.width = Math.min(parseFloat(currentAdjustedPercentage), 100) + "%";
            sub.innerText = `Raw: ${currentRawPercentage}% • Effective: ${currentAdjustedPercentage}% (with Duty Claims)`;"""

new_segment = """            if (disp) disp.innerText = currentAdjustedPercentage + "%";
            if (bar) bar.style.width = Math.min(parseFloat(currentAdjustedPercentage), 100) + "%";
            if (sub) sub.innerText = `Raw: ${currentRawPercentage}% • Effective: ${currentAdjustedPercentage}% (with Duty Claims)`;"""

if old_segment in text:
    text = text.replace(old_segment, new_segment)
    print("Safely replaced calculateAttendance text settings!")
else:
    print("Warning: old_segment not matched directly")

# Also safeguard bar and disp inside if-else
text = text.replace('bar.style.background = "var(--state-success)";', 'if (bar) bar.style.background = "var(--color-success, #166534)";')
text = text.replace('disp.style.color = "var(--state-success)";', 'if (disp) disp.style.color = "var(--color-success, #166534)";')
text = text.replace('bar.style.background = "var(--state-danger)";', 'if (bar) bar.style.background = "var(--color-danger, #991B1B)";')
text = text.replace('disp.style.color = "var(--state-danger)";', 'if (disp) disp.style.color = "var(--color-danger, #991B1B)";')
text = text.replace('rec.innerHTML =', 'if (rec) rec.innerHTML =')

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(text)

print("Saved build_portal.py with all null guards!")
