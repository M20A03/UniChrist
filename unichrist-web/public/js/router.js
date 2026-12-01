/**
 * UniChrist 2.0 — Institutional Client-Side Routing & Workspace Separation
 * Completely separates Public University Website, Student ERP (Knowledge Pro),
 * Faculty Workspace, and Administrative Workspaces.
 */

const UniChristRouter = (function() {
    'use strict';

    const defaultPage = 'page-home';
    let currentWorkspace = 'public'; // 'public' | 'student' | 'faculty' | 'admin'

    // Explicit Module Membership Matrix
    const publicPages = [
        'page-home',
        'page-about',
        'page-history',
        'page-vision',
        'page-leadership',
        'page-accreditation',
        'page-campustour',
        'page-admissions',
        'page-academics',
        'page-campuslife',
        'page-news',
        'page-events',
        'page-placements',
        'page-research',
        'page-contact',
        'page-privacy',
        'page-login'
    ];

    const studentPages = [
        'page-student-dashboard',
        'page-attendance',
        'page-marks',
        'page-yellowblue',
        'page-freeroom',
        'page-ciadeadlines',
        'page-notespyq',
        'page-examinations',
        'page-idcard',
        'page-feedues',
        'page-profile',
        'page-notifications',
        'page-library',
        'page-map',
        'page-metrobus',
        'page-cafeteria',
        'page-printqueue',
        'page-stationery',
        'page-christstore',
        'page-hostel',
        'page-pgfinder',
        'page-security',
        'page-lostfound',
        'page-clubs',
        'page-stallbooking',
        'page-hallbooking',
        'page-sportsturf',
        'page-teammatch',
        'page-medicalcchs',
        'page-csancc',
        'page-marketplace',
        'page-grievance',
        'page-incubation',
        'page-more'
    ];

    const facultyPages = [
        'page-faculty'
    ];

    const adminPages = [
        'page-admin'
    ];

    function init() {
        window.addEventListener('hashchange', handleRoute);
        window.addEventListener('popstate', handleRoute);
        
        // Initial route resolution
        if (!window.location.hash) {
            window.location.hash = '#' + defaultPage;
        } else {
            handleRoute();
        }

        // Accessibility Skip to content
        const skip = document.querySelector('.skip-link');
        if (skip) {
            skip.addEventListener('click', function(e) {
                const main = document.querySelector('main');
                if (main) {
                    main.setAttribute('tabindex', '-1');
                    main.focus();
                }
            });
        }
    }

    function handleRoute() {
        const hash = window.location.hash.replace('#', '') || defaultPage;
        navigateTo(hash, false);
    }

    function navigateTo(pageId, pushHash = true) {
        const target = document.getElementById(pageId);
        if (!target) {
            console.warn(`[UniChrist Router] Target view #${pageId} not found. Re-routing to default.`);
            if (pageId !== defaultPage) {
                navigateTo(defaultPage, pushHash);
            }
            return;
        }

        // Deactivate all views
        document.querySelectorAll('.page-view').forEach(p => p.classList.remove('active'));
        target.classList.add('active');

        // Scroll smoothly to top
        window.scrollTo({ top: 0, behavior: 'smooth' });

        // Update URL hash without breaking history
        if (pushHash && window.location.hash !== '#' + pageId) {
            history.pushState(null, '', '#' + pageId);
        }

        // Determine workspace type
        let workspace = 'public';
        if (studentPages.includes(pageId)) {
            workspace = 'student';
        } else if (facultyPages.includes(pageId)) {
            workspace = 'faculty';
        } else if (adminPages.includes(pageId)) {
            workspace = 'admin';
        } else {
            workspace = 'public';
        }

        applyWorkspaceLayout(workspace);

        // Synchronize Active Classes across Navigation bars
        syncNavElements(pageId);

        // Update Document Title
        updatePageTitle(pageId);
    }

    function applyWorkspaceLayout(workspace) {
        currentWorkspace = workspace;
        document.body.setAttribute('data-workspace', workspace);

        // Sync Experience Switcher Buttons
        document.querySelectorAll('.exp-tab-btn').forEach(btn => {
            btn.classList.toggle('active', btn.id === `exp-btn-${workspace}`);
        });

        const sidebar = document.querySelector('.sidebar-card');
        const mobileDock = document.querySelector('.mobile-dock-nav');
        const secondaryMenu = document.querySelector('.category-menubar');
        const headerNavMenus = document.querySelector('.header-nav-menus');

        if (workspace === 'public') {
            // STRICT REQUIREMENT: Remove student sidebar & mobile dock from public pages!
            if (sidebar) sidebar.style.display = 'none';
            if (mobileDock) mobileDock.style.display = 'none';
            if (secondaryMenu) secondaryMenu.style.display = 'none';
            if (headerNavMenus) headerNavMenus.style.display = 'flex';
        } else {
            // In Student ERP, Faculty, or Admin workspaces:
            if (sidebar) sidebar.style.display = 'block';
            if (secondaryMenu) secondaryMenu.style.display = 'flex';
            if (mobileDock && window.innerWidth <= 768) mobileDock.style.display = 'flex';
            if (headerNavMenus) headerNavMenus.style.display = 'none';
        }
    }

    function syncNavElements(pageId) {
        // Sync Menubar
        document.querySelectorAll('.menu-tab').forEach(t => t.classList.remove('active'));
        const matchedTab = Array.from(document.querySelectorAll('.menu-tab')).find(t => t.getAttribute('onclick')?.includes(pageId));
        if (matchedTab) matchedTab.classList.add('active');

        // Sync Sidebar
        document.querySelectorAll('.dir-item').forEach(d => d.classList.remove('active'));
        const matchedDir = Array.from(document.querySelectorAll('.dir-item')).find(d => d.getAttribute('onclick')?.includes(pageId));
        if (matchedDir) matchedDir.classList.add('active');

        // Sync Mobile Dock
        document.querySelectorAll('.dock-btn').forEach(b => b.classList.remove('active'));
        const matchedDock = Array.from(document.querySelectorAll('.dock-btn')).find(b => b.getAttribute('onclick')?.includes(pageId));
        if (matchedDock) matchedDock.classList.add('active');
    }

    function updatePageTitle(pageId) {
        const titleMap = {
            'page-home': 'Bangalore Yeshwanthpur Campus | CHRIST (Deemed to be University)',
            'page-about': 'About Us | CHRIST Bangalore Yeshwanthpur Campus',
            'page-history': 'History & Milestones (1969–2025) | CHRIST University',
            'page-vision': 'Vision, Mission & Crest | CHRIST University',
            'page-leadership': 'University Leadership & Administration | CHRIST University',
            'page-accreditation': 'Accreditation & NIRF Rankings | CHRIST University',
            'page-campustour': 'Campus Tour & Visitor Guide | Bangalore Yeshwanthpur Campus',
            'page-admissions': 'Admissions 2026-27 | CHRIST University',
            'page-academics': 'Academic Schools & Disciplines | CHRIST University',
            'page-campuslife': 'Campus Life & Facilities | CHRIST BYC',
            'page-news': 'University Press & Announcements | CHRIST BYC',
            'page-placements': 'Placements & Career Development | CHRIST University',
            'page-research': 'Research & Doctoral Studies | CHRIST University',
            'page-contact': 'Contact & Campus Map | Bangalore Yeshwanthpur Campus',
            'page-login': 'Knowledge Pro Authentication | CHRIST University',
            'page-student-dashboard': 'Academic Workspace | Knowledge Pro (KP)',
            'page-attendance': 'Attendance Compliance (85% Standard) | Knowledge Pro',
            'page-marks': 'CIA & SGPA / CGPA Predictor | Knowledge Pro',
            'page-yellowblue': 'Medical & Fest Duty Claim Workflow | Knowledge Pro',
            'page-freeroom': 'Daily Timetable & Classroom Schedules | Knowledge Pro',
            'page-ciadeadlines': 'Continuous Assessment Deadlines | Knowledge Pro',
            'page-notespyq': 'Course Notes & Question Papers | Knowledge Pro',
            'page-examinations': 'Office of Controller of Examinations (COE)',
            'page-idcard': 'Digital Student Identity Card | Knowledge Pro',
            'page-feedues': 'Fee Payment & Receipts | Knowledge Pro',
            'page-profile': 'Student Academic Profile & Transcripts | Knowledge Pro',
            'page-faculty': 'Faculty Directory & Office Hours | Academic Administration',
            'page-admin': 'Departmental Administration & HOD Approvals'
        };

        const pageTitle = titleMap[pageId] || 'UniChrist | Bangalore Yeshwanthpur Campus';
        document.title = pageTitle;
    }

    return {
        init: init,
        navigate: navigateTo,
        switchExperience: function(exp) {
            if (exp === 'public') navigateTo('page-home');
            else if (exp === 'student') navigateTo('page-student-dashboard');
            else if (exp === 'faculty') navigateTo('page-faculty');
            else if (exp === 'admin') navigateTo('page-admin');
        }
    };
})();

// Global exports
window.navigateTo = UniChristRouter.navigate;
window.switchExperience = UniChristRouter.switchExperience;

document.addEventListener('DOMContentLoaded', UniChristRouter.init);
