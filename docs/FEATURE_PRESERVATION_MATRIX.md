# UNICHRIST 2.0 — FEATURE PRESERVATION MATRIX & MODULE INVENTORY

| # | Page ID | Module / Feature Name | Workspace Target | Razor Route (.cshtml) | Preserved Logic / DB Connection |
|---|---|---|---|---|---|
| 1 | `page-home` | Institutional Homepage (Editorial) | Public | `/Views/Home/Index.cshtml` | Stanford/Oxford editorial layout, hero, notices, quick access, facts, news |
| 2 | `page-about` | About CHRIST & BYC History | Public | `/Views/About/Index.cshtml` | History (1969), Vision, Leadership, NIRF accreditation facts |
| 3 | `page-academics` | Academic Schools & Programmes | Public | `/Views/Academics/Index.cshtml` | Verified departments, UG/PG degrees, academic calendar links |
| 4 | `page-admissions` | Admissions Desk & Eligibility | Public | `/Views/Admissions/Index.cshtml` | Eligibility criteria, application steps, fee schedules, BYC campus tours |
| 5 | `page-research` | Research, Publications & PhD Cell | Public | `/Views/Research/Index.cshtml` | Research centers, funded projects, journal repositories |
| 6 | `page-campuslife`| Campus Life & Infrastructure | Public | `/Views/CampusLife/Index.cshtml` | Auditorium, central lawn, sports complex, student clubs overview |
| 7 | `page-news` | News, Press Releases & Events | Public | `/Views/News/Index.cshtml` | Academic notices, conferences, cultural fest archives |
| 8 | `page-contact` | Campus Directory & Visiting Info | Public | `/Views/Contact/Index.cshtml` | BYC location, transport coordinates, office contacts, visitor guidelines |
| 9 | `page-privacy` | Privacy Policy & Legal Disclosures| Public | `/Views/Home/Privacy.cshtml` | Academic prototype disclaimer, data handling terms |
| 10 | `page-login` | Unified University Authentication | Auth | `/Views/Account/Login.cshtml` | Cookie-based Identity, secure password hashing, role redirections |
| 11 | `page-student-dashboard` | Student ERP Academic Hub | Student Area | `/Areas/Student/Views/Dashboard/Index.cshtml` | Today's timetable, attendance status, quick tasks, announcements |
| 12 | `page-attendance` | Attendance Compliance & Margin Calculator | Student Area | `/Areas/Student/Views/Attendance/Index.cshtml` | 85% rule engine, margin to miss/attend, subject-wise register |
| 13 | `page-marks` | CIA & SGPA / CGPA Predictor | Student Area | `/Areas/Student/Views/Academic/Marks.cshtml` | Continuous Internal Assessment, credit-weighted SGPA calculation |
| 14 | `page-yellowblue` | Yellow & Blue Leave Forms | Student Area | `/Areas/Student/Views/Forms/Index.cshtml` | Medical & attendance exemption workflow, attachment preview |
| 15 | `page-freeroom` | Daily Timetable & Free Room Radar | Student Area | `/Areas/Student/Views/Campus/Timetable.cshtml` | BYC Block A/B/C vacant slots, class schedules |
| 16 | `page-ciadeadlines` | CIA & Moodle Submission Deadlines| Student Area | `/Areas/Student/Views/Academic/Deadlines.cshtml` | Assignment trackers, due dates, course coordinators |
| 17 | `page-notespyq` | Academic Notes & Previous Question Papers| Student Area| `/Areas/Student/Views/Academic/Resources.cshtml` | Department-indexed study material, syllabus repos |
| 18 | `page-examinations`| Controller of Examinations (COE) | Student Area | `/Areas/Student/Views/Academic/Examinations.cshtml` | Hall ticket generation (Sample), exam dates, revaluation requests |
| 19 | `page-map` | BYC 3-Block Map & T-Point Navigation | Campus Logistics | `/Areas/Student/Views/Campus/Map.cshtml` | Interactive Block A/B/C campus guide, T-Point, cafeteria routes |
| 20 | `page-metrobus` | Nagasandra Metro & BMTC Feeder | Campus Logistics | `/Areas/Student/Views/Campus/Transit.cshtml` | Green Line feeder timings, college bus routes |
| 21 | `page-cafeteria` | Cafeterias & Crowd Radar | Campus Logistics | `/Areas/Student/Views/Campus/Cafeteria.cshtml` | Main cafeteria, kiosk menus, timing registers |
| 22 | `page-printqueue` | Online Printing & Spiral Binding | Campus Logistics | `/Areas/Student/Views/Campus/Printing.cshtml` | Print file uploads, token queue generation |
| 23 | `page-stationery` | Stationery & Xerox Store | Campus Logistics | `/Areas/Student/Views/Campus/Stationery.cshtml` | Lab manual orders, course records, stationery inventory |
| 24 | `page-christstore`| CHRIST Merchandise Store | Campus Logistics | `/Areas/Student/Views/Campus/Store.cshtml` | University hoodies, crest lapel pins, notebooks |
| 25 | `page-hostel` | Hostels & Campus Residences | Campus Logistics | `/Areas/Student/Views/Campus/Hostel.cshtml` | In-campus residence rules, mess timings, warden contacts |
| 26 | `page-pgfinder` | Off-Campus PG & Flatmates | Campus Logistics | `/Areas/Student/Views/Campus/PgFinder.cshtml` | Verified student-friendly accommodations near BYC |
| 27 | `page-security` | Security & Parking Gatepass | Campus Logistics | `/Areas/Student/Views/Campus/Parking.cshtml` | Vehicle parking slot registry, gatepass verification |
| 28 | `page-lostfound` | Campus Lost & Found Vault | Campus Logistics | `/Areas/Student/Views/Campus/LostFound.cshtml` | Item claims, lost item reports, security desk handovers |
| 29 | `page-hallbooking` | Seminar Hall & Auditorium Booking | Campus Logistics | `/Areas/Student/Views/Campus/HallBooking.cshtml` | Department reservation workflow, calendar availability |
| 30 | `page-sportsturf` | Sports Complex & Turf Booking | Campus Logistics | `/Areas/Student/Views/Campus/Sports.cshtml` | Basketball court, football turf, indoor badminton slots |
| 31 | `page-library` | Central Library OPAC & Digital Portal | Academic Tools | `/Areas/Student/Views/Library/Index.cshtml` | Book search, ISBN catalog, borrowing history, renewal |
| 32 | `page-faculty` | Faculty Directory & Office Hours | Academic Tools | `/Areas/Student/Views/Faculty/Directory.cshtml` | Cabin locations, consultation hours, department filter |
| 33 | `page-incubation` | Startup & Incubation Hub | Careers & Growth | `/Areas/Student/Views/Careers/Incubation.cshtml` | Student venture mentoring, grant applications |
| 34 | `page-placements` | Placement & Career Guidance | Careers & Growth | `/Areas/Student/Views/Careers/Placements.cshtml` | On-campus drive schedules, resume submissions |
| 35 | `page-clubs` | Student Clubs & Associations | Student Life | `/Areas/Student/Views/Life/Clubs.cshtml` | Cultural, tech, literary & fine arts clubs |
| 36 | `page-events` | University Calendar & Fest Registrations | Student Life | `/Areas/Student/Views/Life/Events.cshtml` | University fest schedule, inter-college events |
| 37 | `page-csancc` | CSA & NCC Service Wings | Student Life | `/Areas/Student/Views/Life/SocialService.cshtml` | Centre for Social Action & NCC cadet rosters |
| 38 | `page-teammatch` | Hackathon Teammate Finder | Collaboration | `/Areas/Student/Views/Collaboration/Hackathons.cshtml` | Project collaborator matching by skill tag |
| 39 | `page-marketplace`| Student Peer Marketplace | Collaboration | `/Areas/Student/Views/Collaboration/Marketplace.cshtml` | Used textbooks, calculators, peer item exchange |
| 40 | `page-medicalcchs`| Medical Room & CCHS Counselling | Wellness | `/Areas/Student/Views/Wellness/Medical.cshtml` | On-campus nurse, emergency contacts, counselling booking |
| 41 | `page-grievance` | Student Grievance Redressal | Support | `/Areas/Student/Views/Support/Grievance.cshtml` | Confidential submission, tracking ID, committee workflow |
| 42 | `page-feedues` | Fee Dues & Academic Receipts | Finance | `/Areas/Student/Views/Finance/FeeReceipts.cshtml` | Term fee payment status, official receipt download (Sample) |
| 43 | `page-idcard` | Digital Student ID Pass | Identity | `/Areas/Student/Views/Identity/IdCard.cshtml` | NFC/QR barcode pass, `SAMPLE — NOT VALID` security watermark |
| 44 | `page-profile` | Student Academic Profile | Account | `/Areas/Student/Views/Account/Profile.cshtml` | Register number, class, batch, mentor information |
| 45 | `page-notifications`| Academic Alerts & Notifications | System | `/Areas/Student/Views/System/Notifications.cshtml` | Priority notifications, attendance alerts, exam notices |
| 46 | `page-more` | Complete Service Directory | Directory | `/Areas/Student/Views/Directory/Index.cshtml` | Comprehensive categorized index of all 38 campus portals |
| 47 | `page-admin` | Administrative Management Portal | Admin Area | `/Areas/Admin/Views/Dashboard/Index.cshtml` | System configuration, database tables, user management |
| 48 | `faculty-area` | Faculty Grading & Registers | Faculty Area | `/Areas/Faculty/Views/Dashboard/Index.cshtml` | Subject attendance marking, student internal marks |
