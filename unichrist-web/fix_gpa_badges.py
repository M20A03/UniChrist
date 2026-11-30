with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    text = f.read()

# Fix lines 3118-3130
old_block = """            if (scoreDisp) {
                scoreDisp.innerText = `${gradePoint.toFixed(2)} / ${activeScaleMode === '4.0' ? '4.0' : '10.0'}`;
                gradeBadge.innerText = `GRADE: ${grade} (${SAMAGRA_4_SCALE[grade]?.desc || ''})`;
                divisionBadge.innerText = resultClass;
                divisionBadge.className = `status-chip ${resultBadgeClass}`;
                
                breakdown.innerHTML = `
                    Total Scaled Course Marks: <strong>${totalCourseMarks.toFixed(1)} / 100</strong><br>
                    CIA Scaled: ${totalCIA.toFixed(1)} / 50 (CIA1: ${cia1Scaled.toFixed(1)}, Mid-Sem: ${midSemScaled.toFixed(1)}, CIA3: ${cia3Scaled.toFixed(1)}, Att: ${attScaled})<br>
                    ESE Contribution: ${eseContribution.toFixed(1)} / 50<br>
                    Required ESE Exam Score for ${targetGoal}: <strong>${Math.min(effectiveNeededPaper, 100)} / 100 Marks</strong> (40% min rule applies)
                `;
            }"""

new_block = """            if (scoreDisp) scoreDisp.innerText = `${gradePoint.toFixed(2)} / ${activeScaleMode === '4.0' ? '4.0' : '10.0'}`;
            if (gradeBadge) gradeBadge.innerText = `GRADE: ${grade} (${SAMAGRA_4_SCALE[grade]?.desc || ''})`;
            if (divisionBadge) {
                divisionBadge.innerText = resultClass;
                divisionBadge.className = `status-chip ${resultBadgeClass}`;
            }
            if (breakdown) {
                breakdown.innerHTML = `
                    Total Scaled Course Marks: <strong>${totalCourseMarks.toFixed(1)} / 100</strong><br>
                    CIA Scaled: ${totalCIA.toFixed(1)} / 50 (CIA1: ${cia1Scaled.toFixed(1)}, Mid-Sem: ${midSemScaled.toFixed(1)}, CIA3: ${cia3Scaled.toFixed(1)}, Att: ${attScaled})<br>
                    ESE Contribution: ${eseContribution.toFixed(1)} / 50<br>
                    Required ESE Exam Score for ${targetGoal}: <strong>${Math.min(effectiveNeededPaper, 100)} / 100 Marks</strong> (40% min rule applies)
                `;
            }"""

if old_block in text:
    text = text.replace(old_block, new_block)
    print("Safeguarded GPA badges and breakdown!")
else:
    print("Warning: old_block not matched directly")

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(text)

print("Saved build_portal.py")
