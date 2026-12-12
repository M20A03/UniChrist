/* ==========================================================================
   UNICHRIST 2.0 — CENTRALIZED FRONTEND DEMO STORE & ACCESSIBLE UI ADAPTER
   All demonstration records are fictional and explicitly labelled as previews.
   ========================================================================== */
(function (window) {
    'use strict';

    const STORAGE_KEY = 'unichrist_demo_state_v2';

    const DEFAULT_STATE = {
        student: {
            regNo: 'DEMO-STU-001',
            name: 'Demo Scholar A',
            programme: 'BCA (Honours) - Semester IV',
            section: '4BCA-B',
            mentor: 'Demo Faculty Mentor',
            attendanceOverall: 88.4,
            cgpa: 3.74
        },
        subjects: [
            { code: 'BCA302', name: 'Relational Database Management Systems', faculty: 'Demo Faculty A', conducted: 42, attended: 39, cia1: 18, cia2: 44, cia3: 19, credits: 4 },
            { code: 'BCA381', name: 'DBMS Project Lab', faculty: 'Demo Faculty A', conducted: 28, attended: 26, cia1: 19, cia2: 46, cia3: 18, credits: 2 },
            { code: 'BCA382', name: 'Advanced Data Structures', faculty: 'Demo Faculty B', conducted: 40, attended: 34, cia1: 16, cia2: 41, cia3: 17, credits: 4 },
            { code: 'BCA304', name: 'Operating Systems & Architecture', faculty: 'Demo Faculty C', conducted: 38, attended: 33, cia1: 17, cia2: 40, cia3: 18, credits: 4 },
            { code: 'BCA306', name: 'Software Engineering Principles', faculty: 'Demo Faculty D', conducted: 36, attended: 31, cia1: 18, cia2: 43, cia3: 19, credits: 3 }
        ],
        leaveForms: [
            { id: 'FRM-2026-104', type: 'BLUE', studentName: 'Demo Scholar A', regNo: 'DEMO-STU-001', date: '2026-12-08', reason: 'Inter-University Hackathon Participation (Block B Auditorium)', attachment: 'hackathon_invite_sample.pdf', status: 'PENDING_HOD', updatedBy: 'Awaiting HOD Review', timeline: ['Submitted by Student (2026-12-08)', 'Verified by Class Mentor'] },
            { id: 'FRM-2026-098', type: 'YELLOW', studentName: 'Demo Scholar B', regNo: 'DEMO-STU-002', date: '2026-11-29', reason: 'Medical consultation (Outpatient slip verified)', attachment: 'medical_note_demo.pdf', status: 'APPROVED', updatedBy: 'Demo Department Head (HOD)', timeline: ['Submitted by Student', 'Approved by HOD'] }
        ],
        cafeteriaCart: [],
        cafeteriaOrders: [
            { orderId: 'ORD-401', token: 108, vendor: 'Christ Central Cafeteria', items: ['Masala Dosa x 1', 'Filter Coffee x 1'], total: 70, status: 'READY', time: 'Today, 10:15 AM' }
        ],
        bookstoreCatalog: [
            { id: 'BK-01', title: 'BYC Computer Science Lab Record (200 Pages)', category: 'Lab Manuals', price: 110, stock: 84, sku: 'CHRIST-LAB-200' },
            { id: 'BK-02', title: 'DBMS Practical Workbook (BCA381)', category: 'Workbooks', price: 145, stock: 38, sku: 'CHRIST-DBMS-381' },
            { id: 'BK-03', title: 'CHRIST Engineering Graph & Observation Book', category: 'Stationery', price: 65, stock: 120, sku: 'CHRIST-OBS-65' },
            { id: 'BK-04', title: 'Official CHRIST University Navy Hoodie (Sample)', category: 'Merchandise', price: 899, stock: 14, sku: 'CHRIST-MERCH-HD' }
        ],
        bookstoreReservations: [],
        medicalAppointments: [
            { id: 'MED-201', student: 'Demo Scholar A', date: '2026-12-12', slot: '11:30 AM', reason: 'Routine fever & vitals check (Sample)', status: 'SCHEDULED', nurseNotes: 'Block A Ground Floor Medical Room' }
        ],
        lostFoundItems: [
            { id: 'LF-301', kind: 'FOUND', title: 'Blue Steel Water Bottle', location: 'Block B Lab 201', date: '2026-12-10', description: 'Left near Row 3 workstation.', status: 'UNCLAIMED', claimer: null },
            { id: 'LF-302', kind: 'LOST', title: 'TI-84 Scientific Calculator', location: 'Block A Room 405', date: '2026-12-11', description: 'Black protective slide cover with initials.', status: 'OPEN', claimer: null }
        ],
        libraryLoans: [
            { isbn: '978-0133970777', title: 'Fundamentals of Database Systems (7th Ed.)', dueDate: '2026-12-20', renewalsLeft: 2, status: 'BORROWED' }
        ],
        libraryReservations: [],
        events: [
            { id: 'EVT-01', title: 'CHRIST BYC Tech Symposium 2026', date: '2026-12-18', venue: 'Main Auditorium (Block A)', category: 'Academic', seatsLeft: 42, registered: false },
            { id: 'EVT-02', title: 'Inter-Departmental Coding & DBMS Challenge', date: '2026-12-22', venue: 'Block B Computing Labs', category: 'Technical', seatsLeft: 18, registered: true },
            { id: 'EVT-03', title: 'Annual Cultural Evening — Darpan', date: '2027-01-09', venue: 'Central Lawn', category: 'Cultural', seatsLeft: 150, registered: false }
        ],
        clubs: [
            { id: 'CLB-01', name: 'ACM Student Chapter (BYC)', category: 'Technology', coordinator: 'Demo Faculty A', nextMeet: 'Fridays 04:00 PM • Lab 201', status: 'MEMBER', summary: 'Algorithmic problem solving, systems engineering talks, and annual coding challenges.', requirements: 'Open to UG/PG computing students with interest in software & DBMS engineering.' },
            { id: 'CLB-02', name: 'Natya — Theatre & Performing Arts', category: 'Cultural', coordinator: 'Demo Faculty C', nextMeet: 'Wednesdays 04:15 PM • Auditorium', status: 'NOT_JOINED', summary: 'Stagecraft, classical/contemporary theatre, and inter-collegiate cultural productions.', requirements: 'Audition or backstage production orientation at the start of semester.' },
            { id: 'CLB-03', name: 'Centre for Social Action (CSA)', category: 'Social Service', coordinator: 'Demo Faculty B', nextMeet: 'Saturdays 09:30 AM • Central Lawn', status: 'NOT_JOINED', summary: 'Community literacy drives, environmental sustainability, and civic outreach around Nagasandra.', requirements: 'Commitment of 2 hours on alternate Saturdays.' }
        ],
        grievances: [
            { id: 'TKT-101', subject: 'System #24 projector HDMI flickering in DBMS Lab', category: 'LAB_EQUIPMENT', room: 'Lab 201 (Block B)', priority: 'MEDIUM', status: 'IN_PROGRESS', assignedTo: 'Demo Lab Coordinator', createdAt: '2026-12-11', timeline: ['Submitted by DEMO-STU-001', 'Assigned to Lab Coordinator'] }
        ],
        adminUsers: [
            { id: 1, regNo: 'DEMO-STU-001', name: 'Demo Scholar A', email: 'demo.student@unichrist.example', role: 'STUDENT', active: true },
            { id: 2, regNo: 'DEMO-FAC-001', name: 'Demo Faculty A', email: 'demo.faculty@unichrist.example', role: 'FACULTY', active: true },
            { id: 3, regNo: 'DEMO-HOD-001', name: 'Demo Department Head', email: 'demo.hod@unichrist.example', role: 'HOD', active: true },
            { id: 4, regNo: 'DEMO-ADM-001', name: 'Demo System Administrator', email: 'demo.admin@unichrist.example', role: 'ADMIN', active: true }
        ],
        demoNotifications: [
            { id: 1, title: 'BCA381-4 DBMS Project Evaluation Notice', time: '2 hours ago', category: 'Academic', read: false },
            { id: 2, title: 'Smart Cafeteria Token #108 Ready for Pickup', time: 'Today, 10:15 AM', category: 'Campus Service', read: false },
            { id: 3, title: 'Attendance Compliance Check: 88.4% (Eligible)', time: 'Yesterday', category: 'Attendance', read: true }
        ],
        printJobs: [
            { id: 'PRT-501', docName: 'BCA381_DBMS_Record_Unit1_4.pdf', pages: 32, copies: 1, mode: 'B&W Double-Sided', binding: 'Spiral', cost: 47, token: 'P-14', status: 'READY_FOR_PICKUP' }
        ],
        academicResources: [
            { id: 'RES-01', code: 'BCA302', title: 'Normalization & BCNF Worked Examples', type: 'Notes', semester: '4', faculty: 'Demo Faculty A', updated: '2026-12-02' },
            { id: 'RES-02', code: 'BCA302', title: 'End-Semester Question Paper (Sample Archive)', type: 'PYQ', semester: '4', faculty: 'COE Sample Archive', updated: '2026-11-18' },
            { id: 'RES-03', code: 'BCA382', title: 'Graph Algorithms & Shortest Paths Lab Manual', type: 'Syllabus', semester: '4', faculty: 'Demo Faculty B', updated: '2026-12-05' },
            { id: 'RES-04', code: 'BCA304', title: 'CPU Scheduling & Deadlock Prevention Notes', type: 'Notes', semester: '4', faculty: 'Demo Faculty C', updated: '2026-11-29' },
            { id: 'RES-05', code: 'BCA201', title: 'Object-Oriented Programming in C++ PYQ (Sample)', type: 'PYQ', semester: '2', faculty: 'COE Sample Archive', updated: '2026-10-12' }
        ],
        examSchedules: [
            { code: 'BCA302', title: 'Relational Database Management Systems', date: '2026-12-21', session: '09:30 AM – 12:30 PM', hall: 'Block A Room 405', seat: 'BYC-405-18' },
            { code: 'BCA382', title: 'Advanced Data Structures', date: '2026-12-23', session: '09:30 AM – 12:30 PM', hall: 'Block A Room 402', seat: 'BYC-402-18' },
            { code: 'BCA304', title: 'Operating Systems & Architecture', date: '2026-12-26', session: '09:30 AM – 12:30 PM', hall: 'Block B Room 204', seat: 'BYC-204-18' }
        ],
        revaluationRequests: [],
        transitRoutes: [
            { route: 'BYC-M1', mode: 'Campus Feeder Shuttle', origin: 'Nagasandra Metro (Gate 2)', destination: 'BYC Main Gate (Block A)', freq: 'Every 12 mins (07:30 – 10:30 AM)', first: '07:30 AM', last: '06:30 PM' },
            { route: 'BMTC-258C', mode: 'BMTC City Bus', origin: 'Majestic / Yeshwanthpur TTMC', destination: 'Nagasandra / Tumkur Road', freq: 'Every 15 mins', first: '06:00 AM', last: '10:30 PM' },
            { route: 'METRO-GRN', mode: 'Namma Metro Green Line', origin: 'Silk Institute / Majestic', destination: 'Nagasandra Station', freq: 'Every 6–8 mins', first: '05:00 AM', last: '11:00 PM' }
        ]
    };

    function loadState() {
        try {
            const raw = window.localStorage.getItem(STORAGE_KEY);
            if (!raw) return JSON.parse(JSON.stringify(DEFAULT_STATE));
            const parsed = JSON.parse(raw);
            return Object.assign(JSON.parse(JSON.stringify(DEFAULT_STATE)), parsed);
        } catch (e) {
            return JSON.parse(JSON.stringify(DEFAULT_STATE));
        }
    }

    function saveState(state) {
        try {
            window.localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
        } catch (e) { /* ignore storage quota errors */ }
    }

    function resetState() {
        const fresh = JSON.parse(JSON.stringify(DEFAULT_STATE));
        saveState(fresh);
        return fresh;
    }

    // Accessible Sidebar Drawer & Modal Helpers
    function initPortalNavigation() {
        const toggleBtn = document.getElementById('ucSidebarToggle');
        const sidebar = document.getElementById('ucPortalSidebar');
        const backdrop = document.getElementById('ucDrawerBackdrop');

        if (!toggleBtn || !sidebar || !backdrop) return;

        function closeDrawer() {
            sidebar.classList.remove('open');
            backdrop.classList.remove('open');
            toggleBtn.setAttribute('aria-expanded', 'false');
        }

        toggleBtn.addEventListener('click', function () {
            const isOpen = sidebar.classList.toggle('open');
            backdrop.classList.toggle('open', isOpen);
            toggleBtn.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
        });

        backdrop.addEventListener('click', closeDrawer);
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && sidebar.classList.contains('open')) {
                closeDrawer();
                toggleBtn.focus();
            }
        });
    }

    let lastFocusedBeforeModal = null;
    function openModal(modalId) {
        const modal = document.getElementById(modalId);
        if (!modal) return;
        lastFocusedBeforeModal = document.activeElement;
        modal.classList.add('open');
        const focusable = modal.querySelector('button, input, select, textarea, a[href]');
        if (focusable) focusable.focus();
    }

    function closeModal(modalId) {
        const modal = document.getElementById(modalId);
        if (!modal) return;
        modal.classList.remove('open');
        if (lastFocusedBeforeModal && typeof lastFocusedBeforeModal.focus === 'function') {
            lastFocusedBeforeModal.focus();
        }
    }

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            document.querySelectorAll('.uc-modal-backdrop.open').forEach(function (m) {
                m.classList.remove('open');
            });
            if (lastFocusedBeforeModal && typeof lastFocusedBeforeModal.focus === 'function') {
                lastFocusedBeforeModal.focus();
            }
        }
    });

    function escapeHtml(value) {
        return String(value == null ? '' : value)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    document.addEventListener('DOMContentLoaded', initPortalNavigation);

    window.UniChristDemoStore = {
        load: loadState,
        save: saveState,
        reset: resetState,
        openModal: openModal,
        closeModal: closeModal,
        escapeHtml: escapeHtml
    };
})(window);
