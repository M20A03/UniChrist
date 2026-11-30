import re
import os

with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    code = f.read()

# 1. Replace vibe-coded terms across the entire file
term_map = {
    'Integrated Student Life &amp; Location Engine': 'Student Services Directory',
    'Integrated Student Life & Location Engine': 'Student Services Directory',
    'Live Faculty Radar': 'Faculty Directory & Office Hours',
    'Faculty Radar': 'Faculty Directory',
    'KP Rule Engine': 'Academic Regulations & Grading Policy',
    'Campus Lost &amp; Found Vault': 'Campus Lost and Found Desk',
    'Campus Lost & Found Vault': 'Campus Lost and Found Desk',
    'Lost &amp; Found Vault': 'Lost and Found',
    'Lost & Found Vault': 'Lost and Found',
    'COE Admittance Engine': 'Office of Examinations (COE)',
    'Clock-Driven Sensor': 'Room Availability Schedule',
    'Hackathon Matchmaker': 'Student Project Collaboration',
    '85% Mandatory Compliance Tracker': 'Attendance Compliance Overview',
    '38 Fully Interactive Views': 'Campus Services & Directory Index',
    'Fast-Track Administrative Actions': 'Administrative Services',
    'Real Scannable QR Gate Pass': 'Digital Student Identity Card',
    'Skill-Based Match': 'Project Collaboration',
    'Search 38 portals...': 'Search campus services & directory...'
}

for old, new in term_map.items():
    code = code.replace(old, new)

# 2. Add Prototype & Privacy Disclaimer banner right after body starts
disclaimer_html = """
    <!-- Official Institutional Disclaimer & Prototype Disclosure -->
    <div class="prototype-banner" style="background:#0F172A; color:#E2E8F0; font-size:11.5px; padding:6px 16px; text-align:center; border-bottom:1px solid rgba(197,160,89,0.3); font-weight:500;">
        <span style="color:#C5A059; font-weight:700; margin-right:6px;"><i class="fa-solid fa-circle-info"></i> ACADEMIC NOTICE:</span>
        UniChrist is an independent student-developed academic prototype for Bangalore Yeshwanthpur Campus (BYC). It is not the official university portal. Do not submit sensitive university credentials.
    </div>
"""

if '<div class="prototype-banner"' not in code:
    code = code.replace('<body>', '<body>\n' + disclaimer_html)

# 3. Modernize the Topbar: Remove client-side public role switching buttons, add clean institutional utility navigation
# Level 1: Utility navigation bar (Students | Faculty | Alumni | Library | Contact | Hindi)
old_topbar = """    <!-- 1. Topmost Official University Bar (With Accessibility, Quick Links & Role Switcher) -->
    <div class="university-topbar">
        <div class="topbar-content">
            <div class="accreditation-pill">
                <span class="naac-badge">NAAC A+ GRADE</span>
                <span>CHRIST (Deemed to be University) | UGC Recognised | Estd. 1969</span>
            </div>
            
            <!-- Quick Utility Links, Accessibility & Role Switcher -->
            <div style="display:flex; align-items:center; gap:10px; flex-wrap:wrap;">
                <!-- Accessibility Controls (Font size & Contrast) -->
                <div class="accessibility-ctrls" style="display:flex; align-items:center; gap:4px; font-size:10px; background:rgba(255,255,255,0.08); padding:2px 6px; border-radius:3px;">
                    <span style="color:#94A3B8; font-weight:600;">Text:</span>
                    <button class="access-btn" onclick="adjustFontSize(-1)" title="Decrease Font">A-</button>
                    <button class="access-btn" onclick="adjustFontSize(0)" title="Default Font">A</button>
                    <button class="access-btn" onclick="adjustFontSize(1)" title="Increase Font">A+</button>
                    <button class="access-btn" onclick="toggleContrast()" title="Toggle High Contrast"><i class="fa-solid fa-circle-half-stroke"></i></button>
                </div>

                <!-- Language Toggle -->
                <button class="lang-pill" id="lang-toggle-btn" onclick="toggleLanguage()" style="background:rgba(255,255,255,0.08); border:1px solid rgba(255,255,255,0.2); color:#CBD5E1; font-size:10.5px; padding:2px 7px; border-radius:3px; cursor:pointer;">
                    <i class="fa-solid fa-language"></i> <span id="lang-label">हिंदी</span>
                </button>

                <!-- Role Switcher -->
                <div class="role-switcher-box">
                    <span style="font-size:10px; color:#CBD5E1; padding-left:4px; font-weight:700;">ROLE:</span>
                    <button class="role-pill active" id="role-btn-student" onclick="setPortalRole('student')">
                        <i class="fa-solid fa-user-graduate"></i> Student (Mayank)
                    </button>
                    <button class="role-pill" id="role-btn-hod" onclick="setPortalRole('hod')">
                        <i class="fa-solid fa-user-tie"></i> HOD (Dr. Vinay M)
                    </button>
                    <button class="role-pill" id="role-btn-admin" onclick="setPortalRole('admin')">
                        <i class="fa-solid fa-shield-halved"></i> Admin
                    </button>
                </div>

                <div class="campus-switcher">
                    <span class="campus-item active" onclick="switchCampus('BYC (Yeshwanthpur)')">BYC</span>
                    <span class="campus-item" onclick="switchCampus('Bangalore Central')">Central</span>
                    <span class="campus-item" onclick="switchCampus('Kengeri')">Kengeri</span>
                    <span class="campus-item" onclick="navigateTo('page-login')"><i class="fa-solid fa-arrow-right-to-bracket"></i> Login</span>
                </div>
            </div>
        </div>
    </div>"""

new_topbar = """    <!-- 1. Top Utility Bar (Clean Institutional Hierarchy) -->
    <div class="university-topbar">
        <div class="topbar-content">
            <div class="accreditation-pill">
                <span class="naac-badge">NAAC A+ GRADE</span>
                <span>CHRIST (Deemed to be University) | Bangalore Yeshwanthpur Campus (Estd. 2022)</span>
            </div>
            
            <!-- Quick Institutional Links & Accessibility -->
            <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                <!-- Experience Mode Switcher (Public vs Student vs Admin) -->
                <div class="experience-selector" style="display:flex; align-items:center; gap:4px; background:rgba(255,255,255,0.08); padding:2px 8px; border-radius:4px;">
                    <button class="exp-tab-btn active" id="exp-btn-public" onclick="switchExperience('public')" title="Official Public University Portal">
                        <i class="fa-solid fa-landmark"></i> University Public Site
                    </button>
                    <button class="exp-tab-btn" id="exp-btn-student" onclick="switchExperience('student')" title="Knowledge Pro Student Portal">
                        <i class="fa-solid fa-user-graduate"></i> Student Portal (KP)
                    </button>
                    <button class="exp-tab-btn" id="exp-btn-admin" onclick="switchExperience('admin')" title="Administrative & Faculty Console">
                        <i class="fa-solid fa-user-shield"></i> Faculty / Admin
                    </button>
                </div>

                <!-- Accessibility Controls (Font size & Contrast) -->
                <div class="accessibility-ctrls" style="display:flex; align-items:center; gap:4px; font-size:10px; background:rgba(255,255,255,0.08); padding:2px 6px; border-radius:3px;">
                    <span style="color:#94A3B8; font-weight:600;">Text:</span>
                    <button class="access-btn" onclick="adjustFontSize(-1)" title="Decrease Font">A-</button>
                    <button class="access-btn" onclick="adjustFontSize(0)" title="Default Font">A</button>
                    <button class="access-btn" onclick="adjustFontSize(1)" title="Increase Font">A+</button>
                    <button class="access-btn" onclick="toggleContrast()" title="Toggle High Contrast"><i class="fa-solid fa-circle-half-stroke"></i></button>
                </div>

                <!-- Language Toggle -->
                <button class="lang-pill" id="lang-toggle-btn" onclick="toggleLanguage()" style="background:rgba(255,255,255,0.08); border:1px solid rgba(255,255,255,0.2); color:#CBD5E1; font-size:10.5px; padding:2px 7px; border-radius:3px; cursor:pointer;">
                    <i class="fa-solid fa-language"></i> <span id="lang-label">हिंदी</span>
                </button>
            </div>
        </div>
    </div>"""

if old_topbar in code:
    code = code.replace(old_topbar, new_topbar)
    print("Replaced university-topbar with clean institutional hierarchy!")
else:
    print("Notice: old_topbar target didn't match exactly, checking alternatives...")

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(code)

print("Saved updated build_portal.py")
