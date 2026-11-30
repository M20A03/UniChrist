with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    text = f.read()

# Safeguard calculateGPA
old_gpa_code = """            document.getElementById('marks-sgpa-val').innerText = sgpa.toFixed(2);
            document.getElementById('marks-total-credits').innerText = totalCredits;
            document.getElementById('marks-class-standing').innerText = getStanding(sgpa);"""

new_gpa_code = """            const sgpaEl = document.getElementById('marks-sgpa-val');
            const credEl = document.getElementById('marks-total-credits');
            const standEl = document.getElementById('marks-class-standing');
            if (sgpaEl) sgpaEl.innerText = sgpa.toFixed(2);
            if (credEl) credEl.innerText = totalCredits;
            if (standEl) standEl.innerText = getStanding(sgpa);"""

if old_gpa_code in text:
    text = text.replace(old_gpa_code, new_gpa_code)
    print("Safeguarded calculateGPA elements!")
else:
    print("Warning: old_gpa_code not matched directly")

# Also ensure router.js script path is absolute or relative properly
text = text.replace('src="/js/router.js"', 'src="js/router.js"')

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(text)

print("Saved build_portal.py!")
