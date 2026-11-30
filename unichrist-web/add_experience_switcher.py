import re

with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    code = f.read()

# Define the dedicated Student Portal Dashboard Section
student_dashboard_section = """
            <!-- ================= DEDICATED STUDENT PORTAL (KNOWLEDGE PRO) ================= -->
            <section id="page-student-dashboard" class="page-view">
                
                <!-- Personalized Student Greeting Banner -->
                <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-lg); padding:18px 22px; margin-bottom:18px; display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px; box-shadow:var(--shadow-sm);">
                    <div style="display:flex; align-items:center; gap:14px;">
                        <div style="width:46px; height:46px; border-radius:50%; background:#0B2343; color:#C5A059; display:flex; align-items:center; justify-content:center; font-weight:800; font-size:18px; border:2px solid var(--christ-gold);">
                            MR
                        </div>
                        <div>
                            <div style="font-size:16px; font-weight:800; color:var(--text-heading);" id="user-greeting-name">Mayank Raj Gupta</div>
                            <div style="font-size:12px; color:var(--text-muted); font-weight:600;" id="user-greeting-sub">Student ID: <strong>2543115</strong> • 4BCA B • Dept. of Computer Science</div>
                        </div>
                    </div>
                    <div style="display:flex; align-items:center; gap:16px;">
                        <span class="status-chip chip-green"><i class="fa-solid fa-circle-check"></i> Enrolled • Semester 4</span>
                        <button class="btn-christ" onclick="navigateTo('page-idcard')" style="padding:6px 14px; font-size:11.5px;">
                            <i class="fa-solid fa-id-card"></i> Digital ID
                        </button>
                    </div>
                </div>

                <!-- Student Quick Metrics (Attendance, GPA, Timetable, Tasks) -->
                <div class="kpi-scan-row" style="margin-bottom:20px;">
                    <div class="kpi-card kpi-emerald" onclick="navigateTo('page-attendance')">
                        <div class="kpi-top-row">
                            <span>Attendance Compliance</span>
                            <i class="fa-solid fa-calendar-check" style="color:var(--christ-emerald);"></i>
                        </div>
                        <div class="kpi-value" style="color:var(--christ-emerald);">87.5%</div>
                        <div class="kpi-subtitle">Compliant (Above 85% requirement)</div>
                    </div>

                    <div class="kpi-card kpi-blue" onclick="navigateTo('page-marks')">
                        <div class="kpi-top-row">
                            <span>Cumulative CGPA</span>
                            <i class="fa-solid fa-calculator" style="color:var(--christ-blue);"></i>
                        </div>
                        <div class="kpi-value" style="color:var(--christ-blue);">3.82 / 4.0</div>
                        <div class="kpi-subtitle">First Class with Distinction</div>
                    </div>

                    <div class="kpi-card kpi-purple" onclick="navigateTo('page-freeroom')">
                        <div class="kpi-top-row">
                            <span>Today's Classes</span>
                            <i class="fa-solid fa-book-open" style="color:var(--christ-purple);"></i>
                        </div>
                        <div class="kpi-value" style="color:var(--christ-purple);">4 Lectures</div>
                        <div class="kpi-subtitle">Next: Database Systems (11:00 AM)</div>
                    </div>

                    <div class="kpi-card kpi-amber" onclick="navigateTo('page-yellowblue')">
                        <div class="kpi-top-row">
                            <span>Pending Requests</span>
                            <i class="fa-solid fa-file-signature" style="color:var(--christ-gold-dark);"></i>
                        </div>
                        <div class="kpi-value" style="color:var(--christ-gold-dark);">1 Claim</div>
                        <div class="kpi-subtitle">Blue Form: Hackathon Duty Hours</div>
                    </div>
                </div>

                <!-- Daily Schedule & Academic Workspace -->
                <div style="display:grid; grid-template-columns:1.2fr 0.8fr; gap:16px; margin-bottom:24px;">
                    <!-- Today's Timetable -->
                    <div class="uni-card">
                        <div class="card-header-bar">
                            <h3 class="card-main-title"><i class="fa-solid fa-calendar-day"></i> Today's Schedule (Tuesday)</h3>
                            <span class="status-chip chip-blue">Block B Classrooms</span>
                        </div>
                        <div style="margin-top:12px; display:flex; flex-direction:column; gap:8px;">
                            <div style="display:flex; justify-content:space-between; align-items:center; padding:10px 14px; background:#F8FAFC; border:1px solid #E2E8F0; border-radius:6px;">
                                <div>
                                    <span style="font-size:11px; font-weight:700; color:#2563EB;">09:00 - 10:00 AM</span>
                                    <div style="font-weight:700; font-size:13.5px; color:#0F172A;">Operating Systems Architecture</div>
                                    <div style="font-size:11.5px; color:#64748B;">Room B-302 • Dr. Senthil Kumar</div>
                                </div>
                                <span class="status-chip chip-green">Completed</span>
                            </div>
                            <div style="display:flex; justify-content:space-between; align-items:center; padding:10px 14px; background:#EFF6FF; border:1px solid #BFDBFE; border-radius:6px;">
                                <div>
                                    <span style="font-size:11px; font-weight:700; color:#1D4ED8;">11:00 - 12:00 PM</span>
                                    <div style="font-weight:700; font-size:13.5px; color:#0F172A;">Database Management Systems</div>
                                    <div style="font-size:11.5px; color:#64748B;">Room B-304 • Dr. Vinay M</div>
                                </div>
                                <span class="status-chip chip-blue">Upcoming</span>
                            </div>
                            <div style="display:flex; justify-content:space-between; align-items:center; padding:10px 14px; background:#F8FAFC; border:1px solid #E2E8F0; border-radius:6px;">
                                <div>
                                    <span style="font-size:11px; font-weight:700; color:#64748B;">01:30 - 03:30 PM</span>
                                    <div style="font-weight:700; font-size:13.5px; color:#0F172A;">Web Technologies &amp; Cloud Lab</div>
                                    <div style="font-size:11.5px; color:#64748B;">Lab 402 • Prof. Ananya Roy</div>
                                </div>
                                <span class="status-chip chip-amber">Lab Session</span>
                            </div>
                        </div>
                    </div>

                    <!-- Quick Academic Actions -->
                    <div class="uni-card">
                        <div class="card-header-bar">
                            <h3 class="card-main-title"><i class="fa-solid fa-bolt"></i> Academic Services</h3>
                        </div>
                        <div style="display:grid; grid-template-columns:1fr; gap:10px; margin-top:12px;">
                            <button class="btn-christ" onclick="navigateTo('page-yellowblue')" style="text-align:left; justify-content:flex-start; padding:10px 14px; font-size:12.5px;">
                                <i class="fa-solid fa-file-medical" style="margin-right:10px; font-size:15px; color:var(--christ-gold);"></i> Submit Medical / Fest Duty Form
                            </button>
                            <button class="btn-christ" onclick="navigateTo('page-marks')" style="text-align:left; justify-content:flex-start; padding:10px 14px; font-size:12.5px;">
                                <i class="fa-solid fa-calculator" style="margin-right:10px; font-size:15px; color:var(--christ-gold);"></i> Calculate Semester 4 SGPA Target
                            </button>
                            <button class="btn-christ" onclick="navigateTo('page-examinations')" style="text-align:left; justify-content:flex-start; padding:10px 14px; font-size:12.5px;">
                                <i class="fa-solid fa-clipboard-check" style="margin-right:10px; font-size:15px; color:var(--christ-gold);"></i> Download Hall Ticket &amp; COE Results
                            </button>
                            <button class="btn-christ" onclick="navigateTo('page-library')" style="text-align:left; justify-content:flex-start; padding:10px 14px; font-size:12.5px;">
                                <i class="fa-solid fa-book-bookmark" style="margin-right:10px; font-size:15px; color:var(--christ-gold);"></i> Search Central Library Catalogue (OPAC)
                            </button>
                        </div>
                    </div>
                </div>

            </section>
"""

# Insert student_dashboard_section before page-attendance
if 'id="page-student-dashboard"' not in code:
    code = code.replace('<section id="page-attendance"', student_dashboard_section + '\n            <section id="page-attendance"')
    print("Added page-student-dashboard successfully!")

# Add switchExperience JavaScript function to build_portal.py
js_switch_exp = """
        // 3-Tier Digital Ecosystem Architecture (Public Site vs Student Portal vs Admin)
        let currentExperience = 'public';

        function switchExperience(exp) {
            currentExperience = exp;
            
            // Sync topbar experience buttons
            document.querySelectorAll('.exp-tab-btn').forEach(b => b.classList.remove('active'));
            const activeBtn = document.getElementById(`exp-btn-${exp}`);
            if (activeBtn) activeBtn.classList.add('active');

            const sidebar = document.querySelector('.sidebar-card');
            const menubar = document.querySelector('.category-menubar');

            if (exp === 'public') {
                if (sidebar) sidebar.style.display = 'block';
                navigateTo('page-home');
                showToast('Viewing CHRIST University Public Portal');
            } else if (exp === 'student') {
                if (sidebar) sidebar.style.display = 'block';
                navigateTo('page-student-dashboard');
                showToast('Welcome to Knowledge Pro Student Portal');
            } else if (exp === 'admin') {
                if (sidebar) sidebar.style.display = 'block';
                navigateTo('page-admin');
                showToast('Viewing Faculty & Departmental Administration');
            }
        }
"""

if 'function switchExperience' not in code:
    code = code.replace('function navigateTo(pageId) {', js_switch_exp + '\n        function navigateTo(pageId) {')
    print("Added switchExperience function to build_portal.py!")

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(code)

print("Updated build_portal.py with 3-tier architecture!")
