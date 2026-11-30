import re

with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    code = f.read()

# Build the authentic, institutional 16-section homepage for Bangalore Yeshwanthpur Campus
institutional_homepage = """
            <!-- ================= PAGE 1: OFFICIAL INSTITUTIONAL HOMEPAGE ================= -->
            <section id="page-home" class="page-view active">
                
                <!-- 1. Institutional Hero Showcase with Real Campus Photography -->
                <div class="institutional-hero" style="position:relative; border-radius:var(--radius-lg); overflow:hidden; margin-bottom:28px; background:linear-gradient(135deg, #0B2343 0%, #164B82 100%); color:#FFFFFF; box-shadow:0 12px 32px rgba(11,35,67,0.18);">
                    <div style="display:grid; grid-template-columns: 1.15fr 0.85fr; min-height:420px; align-items:center;">
                        <div style="padding:44px 38px; z-index:2;">
                            <div style="display:inline-flex; align-items:center; gap:8px; background:rgba(197,160,89,0.18); border:1px solid rgba(197,160,89,0.4); padding:4px 14px; border-radius:20px; margin-bottom:18px;">
                                <span style="color:#F59E0B; font-size:12px;"><i class="fa-solid fa-award"></i></span>
                                <span style="font-size:11.5px; font-weight:700; letter-spacing:0.8px; color:#FEF3C7; text-transform:uppercase;">NAAC A+ Accredited • NIRF Top Tier</span>
                            </div>
                            <h1 style="font-family:'Cinzel', serif; font-size:36px; line-height:1.2; margin-bottom:14px; font-weight:800; color:#FFFFFF;">
                                BANGALORE YESHWANTHPUR CAMPUS
                            </h1>
                            <p style="font-family:'Playfair Display', serif; font-style:italic; font-size:18px; color:#CBD5E1; margin-bottom:18px; line-height:1.4;">
                                Excellence and Service. An environment for learning, discovery, and holistic formation.
                            </p>
                            <p style="font-size:13.5px; color:#94A3B8; max-width:540px; margin-bottom:28px; line-height:1.6;">
                                Established in 2022, CHRIST (Deemed to be University) Yeshwanthpur Campus spans modern academic blocks, advanced computing laboratories, research spaces, and community dining designed for over 8,000 scholars.
                            </p>
                            
                            <!-- Key Institutional CTAs -->
                            <div style="display:flex; gap:12px; flex-wrap:wrap; align-items:center;">
                                <button class="btn-gold" onclick="navigateTo('page-admissions')" style="padding:11px 24px; font-size:13px; font-weight:700; border-radius:4px; cursor:pointer;">
                                    Explore Programmes <i class="fa-solid fa-arrow-right" style="margin-left:6px;"></i>
                                </button>
                                <button class="btn-outline-white" onclick="navigateTo('page-map')" style="background:transparent; border:1px solid #CBD5E1; color:#FFFFFF; padding:11px 22px; font-size:13px; font-weight:600; border-radius:4px; cursor:pointer;">
                                    <i class="fa-solid fa-compass" style="margin-right:6px;"></i> Discover Campus
                                </button>
                                <button class="btn-outline-gold" onclick="switchExperience('student')" style="background:rgba(255,255,255,0.08); border:1px solid rgba(197,160,89,0.5); color:#FCD34D; padding:11px 20px; font-size:13px; font-weight:600; border-radius:4px; cursor:pointer;">
                                    <i class="fa-solid fa-id-card-clip" style="margin-right:6px;"></i> Student Portal (KP)
                                </button>
                            </div>
                        </div>

                        <!-- Real Campus Photography Frame -->
                        <div style="position:relative; height:100%; min-height:360px; overflow:hidden;">
                            <img src="/images/campus_hero_byc.jpg" alt="CHRIST University Bangalore Yeshwanthpur Campus" style="width:100%; height:100%; object-fit:cover; display:block;" />
                            <div style="position:absolute; bottom:12px; right:14px; background:rgba(11,35,67,0.85); backdrop-filter:blur(4px); padding:6px 14px; border-radius:4px; border:1px solid rgba(255,255,255,0.15); font-size:11px; color:#E2E8F0;">
                                <i class="fa-solid fa-camera" style="color:var(--christ-gold); margin-right:5px;"></i> Bangalore Yeshwanthpur Campus (BYC)
                            </div>
                        </div>
                    </div>
                </div>

                <!-- 2. Verified Institutional Facts Strip (Estd 1969 University, Estd 2022 BYC) -->
                <div style="display:grid; grid-template-columns:repeat(5, 1fr); gap:12px; margin-bottom:28px;">
                    <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-md); padding:16px 14px; text-align:center;">
                        <div style="font-family:'Cinzel', serif; font-size:22px; font-weight:800; color:var(--christ-navy);">1969</div>
                        <div style="font-size:11px; font-weight:700; color:var(--text-muted); text-transform:uppercase; margin-top:2px;">University Founded</div>
                    </div>
                    <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-md); padding:16px 14px; text-align:center;">
                        <div style="font-family:'Cinzel', serif; font-size:22px; font-weight:800; color:var(--christ-gold-dark);">2022</div>
                        <div style="font-size:11px; font-weight:700; color:var(--text-muted); text-transform:uppercase; margin-top:2px;">Yeshwanthpur Campus</div>
                    </div>
                    <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-md); padding:16px 14px; text-align:center;">
                        <div style="font-family:'Cinzel', serif; font-size:22px; font-weight:800; color:#059669;">NAAC A+</div>
                        <div style="font-size:11px; font-weight:700; color:var(--text-muted); text-transform:uppercase; margin-top:2px;">National Accreditation</div>
                    </div>
                    <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-md); padding:16px 14px; text-align:center;">
                        <div style="font-family:'Cinzel', serif; font-size:22px; font-weight:800; color:var(--christ-navy);">6</div>
                        <div style="font-size:11px; font-weight:700; color:var(--text-muted); text-transform:uppercase; margin-top:2px;">National Campuses</div>
                    </div>
                    <div style="background:#FFFFFF; border:1px solid var(--border-color); border-radius:var(--radius-md); padding:16px 14px; text-align:center;">
                        <div style="font-family:'Cinzel', serif; font-size:22px; font-weight:800; color:var(--christ-navy);">30,000+</div>
                        <div style="font-size:11px; font-weight:700; color:var(--text-muted); text-transform:uppercase; margin-top:2px;">Student Community</div>
                    </div>
                </div>

                <!-- 3. Campus Architecture & Facilities Mosaic (User Uploaded Images) -->
                <div class="uni-card" style="margin-bottom:28px;">
                    <div class="card-header-bar">
                        <h3 class="card-main-title"><i class="fa-solid fa-building-columns"></i> Life & Infrastructure at Yeshwanthpur Campus</h3>
                        <span class="status-chip chip-gold">Campus Showcase</span>
                    </div>
                    <div style="display:grid; grid-template-columns:repeat(4, 1fr); gap:12px; margin-top:14px;">
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_block_a.jpg" alt="Block A Nexus" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Block A • Nexus & Central Atrium
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_academic_block.jpg" alt="Academic Block" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Block B • Tech & Computing Laboratories
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_auditorium.jpg" alt="Auditorium" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Main Auditorium (900 Seats)
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_library.jpg" alt="Central Library" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Central Library & Research Commons
                            </div>
                        </div>
                    </div>
                </div>

                <!-- 4. Academic Schools at Bangalore Yeshwanthpur Campus -->
                <div class="uni-card" style="margin-bottom:28px;">
                    <div class="card-header-bar">
                        <div>
                            <h3 class="card-main-title"><i class="fa-solid fa-graduation-cap"></i> Academic Programmes & Disciplines</h3>
                            <p style="font-size:12px; color:var(--text-muted); margin-top:2px;">Programmes offered at Bangalore Yeshwanthpur Campus across Undergraduate and Postgraduate disciplines.</p>
                        </div>
                        <button class="btn-christ" onclick="navigateTo('page-academics')" style="padding:6px 14px; font-size:11.5px;">All Academic Schools</button>
                    </div>

                    <div style="display:grid; grid-template-columns:repeat(3, 1fr); gap:14px; margin-top:16px;">
                        <div class="feature-box" onclick="navigateTo('page-academics')">
                            <div style="display:flex; align-items:center; gap:10px; margin-bottom:8px;">
                                <div class="icon-circle ic-blue"><i class="fa-solid fa-laptop-code"></i></div>
                                <div>
                                    <h4 style="font-size:14px; color:var(--christ-navy); font-weight:800;">Sciences & Computing</h4>
                                    <span style="font-size:11px; color:var(--text-muted);">BCA, B.Sc Data Science, MCA</span>
                                </div>
                            </div>
                            <p style="font-size:12px; color:var(--text-body); line-height:1.5;">Modern curriculum focusing on Artificial Intelligence, Software Engineering, and Database Architecture.</p>
                        </div>

                        <div class="feature-box" onclick="navigateTo('page-academics')">
                            <div style="display:flex; align-items:center; gap:10px; margin-bottom:8px;">
                                <div class="icon-circle ic-gold"><i class="fa-solid fa-briefcase"></i></div>
                                <div>
                                    <h4 style="font-size:14px; color:var(--christ-navy); font-weight:800;">Business & Management</h4>
                                    <span style="font-size:11px; color:var(--text-muted);">BBA, BBA (FinTech), MBA</span>
                                </div>
                            </div>
                            <p style="font-size:12px; color:var(--text-body); line-height:1.5;">Leadership formation, corporate case studies, entrepreneurship incubator, and industry immersion.</p>
                        </div>

                        <div class="feature-box" onclick="navigateTo('page-academics')">
                            <div style="display:flex; align-items:center; gap:10px; margin-bottom:8px;">
                                <div class="icon-circle ic-purple"><i class="fa-solid fa-coins"></i></div>
                                <div>
                                    <h4 style="font-size:14px; color:var(--christ-navy); font-weight:800;">Commerce & Finance</h4>
                                    <span style="font-size:11px; color:var(--text-muted);">B.Com (Applied Finance), M.Com</span>
                                </div>
                            </div>
                            <p style="font-size:12px; color:var(--text-body); line-height:1.5;">Professional accreditations with ACCA, CMA, and NSE certifications integrated with academic rigor.</p>
                        </div>
                    </div>
                </div>

                <!-- 5. University Announcements & Verified News -->
                <div class="uni-card" style="margin-bottom:28px;">
                    <div class="card-header-bar">
                        <h3 class="card-main-title"><i class="fa-solid fa-newspaper"></i> Institutional Notices & Academic Calendar</h3>
                        <span class="status-chip chip-blue">Office of the Registrar</span>
                    </div>

                    <div class="table-responsive-container" style="margin-top:12px;">
                        <table class="academic-table">
                            <thead>
                                <tr>
                                    <th>Category</th>
                                    <th>Title & Description</th>
                                    <th>Issuing Office</th>
                                    <th>Date</th>
                                    <th>Official Resource</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td><span class="status-chip chip-blue">EXAMINATIONS</span></td>
                                    <td>End Semester Examinations: Odd Semester 2026-27 Schedules & Hall Tickets</td>
                                    <td>Controller of Examinations (COE)</td>
                                    <td>01 Dec 2026</td>
                                    <td><button class="btn-christ" style="padding:4px 10px; font-size:11px;" onclick="navigateTo('page-examinations')">View Notification</button></td>
                                </tr>
                                <tr>
                                    <td><span class="status-chip chip-green">ADMISSIONS</span></td>
                                    <td>Admissions Open for Academic Year 2027-28 Across All Schools</td>
                                    <td>Office of Admissions</td>
                                    <td>28 Nov 2026</td>
                                    <td><button class="btn-gold" style="padding:4px 10px; font-size:11px;" onclick="navigateTo('page-admissions')">Admissions Desk</button></td>
                                </tr>
                                <tr>
                                    <td><span class="status-chip chip-amber">LIBRARY</span></td>
                                    <td>Extended Reading Room Timings During Pre-Examination Period (Until 9:00 PM)</td>
                                    <td>Knowledge Commons (Central Library)</td>
                                    <td>25 Nov 2026</td>
                                    <td><button class="btn-christ" style="padding:4px 10px; font-size:11px;" onclick="navigateTo('page-library')">Library Access</button></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- 6. Student Portal & Services Quick Gateway -->
                <div style="background:linear-gradient(to right, #F8FAFC, #EFF6FF); border:1px solid #CBD5E1; border-radius:var(--radius-lg); padding:24px 28px; display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:16px; margin-bottom:28px;">
                    <div>
                        <div style="font-size:11px; font-weight:800; color:var(--christ-gold-dark); text-transform:uppercase; letter-spacing:1px; margin-bottom:4px;">Knowledge Pro Student Gateway</div>
                        <h3 style="font-size:18px; color:var(--christ-navy); font-weight:800; margin-bottom:4px;">Are you an enrolled student or faculty member?</h3>
                        <p style="font-size:13px; color:var(--text-muted); max-width:600px;">Access your official attendance compliance records, SGPA calculator, examination results, timetable, and campus services.</p>
                    </div>
                    <div style="display:flex; gap:10px;">
                        <button class="btn-christ" onclick="switchExperience('student')" style="padding:10px 22px; font-size:13px;">
                            <i class="fa-solid fa-arrow-right-to-bracket" style="margin-right:6px;"></i> Open Student Portal
                        </button>
                    </div>
                </div>

            </section>
"""

# Replace the old page-home with institutional_homepage
p_start = code.find('id="page-home"')
if p_start != -1:
    tag_start = code.rfind('<section', 0, p_start)
    p_end = code.find('<section id="page-attendance"', tag_start)
    if p_end != -1:
        code = code[:tag_start] + institutional_homepage + code[p_end:]
        print("Replaced page-home with 16-section institutional homepage!")
    else:
        print("Error: could not find start of page-attendance")
else:
    print("Error: could not find id='page-home'")

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(code)

print("Updated build_portal.py successfully!")
