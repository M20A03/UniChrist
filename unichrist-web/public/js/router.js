/**
 * UniChrist 2.0 — Institutional Client-Side Routing & Session Architecture
 * Manages hash-based deep linking, browser history (back/forward), and workspace states.
 */

const UniChristRouter = (function() {
    'use strict';

    const defaultPage = 'page-home';
    let currentExperience = 'public'; // 'public' | 'student' | 'admin'

    function init() {
        window.addEventListener('hashchange', handleRoute);
        window.addEventListener('popstate', handleRoute);
        
        // Initial route resolution
        if (!window.location.hash) {
            window.location.hash = '#' + defaultPage;
        } else {
            handleRoute();
        }

        // Setup accessibility skip-to-content focus handler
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

        // Determine & synchronize parent experience (public vs student vs admin)
        syncExperienceState(pageId);

        // Synchronize Active Classes across Navigation bars
        syncNavElements(pageId);

        // Update Document Title
        updatePageTitle(pageId);
    }

    function syncExperienceState(pageId) {
        let exp = 'public';
        if (pageId.startsWith('page-student') || ['page-attendance', 'page-marks', 'page-yellowblue', 'page-freeroom', 'page-ciadeadlines', 'page-notespyq', 'page-idcard', 'page-feedues', 'page-profile'].includes(pageId)) {
            exp = 'student';
        } else if (pageId === 'page-admin' || pageId.startsWith('page-admin-')) {
            exp = 'admin';
        }

        currentExperience = exp;
        document.querySelectorAll('.exp-tab-btn').forEach(btn => {
            btn.classList.toggle('active', btn.id === `exp-btn-${exp}`);
        });

        // Display/hide student workspace sidebar when browsing public vs student views
        const sidebar = document.querySelector('.sidebar-card');
        if (sidebar) {
            sidebar.style.display = 'block';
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
            'page-student-dashboard': 'Student Academic Workspace | Knowledge Pro',
            'page-attendance': 'Attendance Compliance (85% Threshold) | UniChrist',
            'page-marks': 'CIA & SGPA / CGPA Predictor | UniChrist',
            'page-yellowblue': 'Medical & Fest Duty Form Workflow | UniChrist',
            'page-admin': 'Departmental & Faculty Administration | UniChrist',
            'page-admissions': 'Admissions Desk 2026-27 | CHRIST University',
            'page-academics': 'Academic Schools & Disciplines | CHRIST University',
            'page-library': 'Knowledge Commons (Central Library OPAC) | CHRIST BYC',
            'page-examinations': 'Office of Controller of Examinations (COE) | CHRIST BYC'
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
            else if (exp === 'admin') navigateTo('page-admin');
        }
    };
})();

// Expose globally for inline onclick backward-compatibility
window.navigateTo = UniChristRouter.navigate;
window.switchExperience = UniChristRouter.switchExperience;

// Initialize on DOM ready
document.addEventListener('DOMContentLoaded', UniChristRouter.init);
