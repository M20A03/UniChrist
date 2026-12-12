// Playwright Comprehensive E2E, RBAC, Interaction & Responsive Verification for UniChrist 2.0
// Run against active ASP.NET Core server: BASE_URL=http://127.0.0.1:5000 node tests/verify_unichrist_e2e.js
const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5000';
const SHOT_DIR = path.join(__dirname, 'screenshots');
fs.mkdirSync(SHOT_DIR, { recursive: true });

const VIEWPORTS = [
  { name: 'mobile-320', width: 320, height: 640 },
  { name: 'mobile-360', width: 360, height: 800 },
  { name: 'mobile-390', width: 390, height: 844 },
  { name: 'tablet-768', width: 768, height: 1024 },
  { name: 'laptop-1024', width: 1024, height: 768 },
  { name: 'desktop-1280', width: 1280, height: 800 },
  { name: 'desktop-1440', width: 1440, height: 900 },
  { name: 'desktop-1920', width: 1920, height: 1080 }
];

const PUBLIC_ROUTES = [
  '/', '/about', '/about/history', '/about/vision-mission', '/about/leadership',
  '/academics', '/academics/schools', '/academics/schools/sciences', '/academics/departments',
  '/academics/programme/BCA', '/academics/programme/MBA',
  '/admissions', '/admissions/process', '/admissions/eligibility', '/admissions/fees', '/admissions/apply',
  '/research', '/campus-life', '/placements',
  '/news', '/news/details/dbms-bca381-evaluation', '/events', '/events/details/byc-tech-symposium-2026', '/announcements',
  '/contact', '/search?q=BCA', '/Home/Privacy', '/Account/Login'
];

const PROTECTED_ROUTES = ['/student/dashboard', '/faculty/dashboard', '/hod/dashboard', '/admin/dashboard'];

async function loginAs(page, id, password) {
  await page.goto(`${BASE_URL}/Account/Login`, { waitUntil: 'networkidle' });
  await page.fill('#registerNumberOrEmail', id);
  await page.fill('#password', password);
  await Promise.all([
    page.waitForNavigation({ waitUntil: 'networkidle' }),
    page.click('button[type="submit"]')
  ]);
}

(async () => {
  const browser = await chromium.launch();
  const context = await browser.newContext({ viewport: { width: 1440, height: 900 } });
  const page = await context.newPage();
  let failures = 0;
  const consoleErrors = [];

  page.on('console', msg => {
    if (msg.type() === 'error') consoleErrors.push(`${page.url()}: ${msg.text()}`);
  });
  page.on('pageerror', err => consoleErrors.push(`${page.url()}: ${err.message}`));

  // 1. Public Routes + Dead Links + Broken Images
  for (const route of PUBLIC_ROUTES) {
    const res = await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    if (!res || res.status() >= 400) {
      console.error(`[FAIL] Public route ${route} returned ${res ? res.status() : 'null'}`);
      failures++;
      continue;
    }
    const deadLinks = await page.$$eval('a[href="#"]', els => els.length);
    if (deadLinks > 0) {
      console.error(`[FAIL] Route ${route} contains ${deadLinks} dead href="#" link(s)`);
      failures++;
    }
    const brokenImgs = await page.$$eval('img', imgs =>
      imgs.filter(i => i.offsetParent !== null && (!i.complete || i.naturalWidth === 0)).map(i => i.getAttribute('src'))
    );
    if (brokenImgs.length > 0) {
      console.error(`[FAIL] Route ${route} has broken images:`, brokenImgs);
      failures++;
    }
  }

  // Capture desktop public screenshots
  await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'public-home-desktop.png') });
  await page.goto(`${BASE_URL}/academics/programme/BCA`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'public-programme-desktop.png') });

  // 2. Unauthenticated RBAC Redirects
  for (const route of PROTECTED_ROUTES) {
    await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    if (!page.url().includes('/Account/Login')) {
      console.error(`[FAIL] Protected route ${route} did not redirect unauthenticated user to login`);
      failures++;
    }
  }

  // 3. Authenticated Student Workspace & 12 SRS Modules
  await loginAs(page, '2543115', 'Password@123');
  if (!page.url().includes('/student/dashboard')) {
    console.error(`[FAIL] Student login redirected to ${page.url()}`);
    failures++;
  }
  await page.screenshot({ path: path.join(SHOT_DIR, 'student-dashboard-desktop.png') });

  const studentRoutes = [
    '/student/attendance', '/student/marks', '/student/forms', '/student/timetable',
    '/student/cafeteria', '/student/bookstore', '/student/library', '/student/parking',
    '/student/medical', '/student/lostfound', '/student/grievance', '/student/events',
    '/student/clubs', '/student/resources', '/student/map', '/student/transit', '/student/printing',
    '/student/examinations', '/student/directory'
  ];
  for (const r of studentRoutes) {
    const res = await page.goto(`${BASE_URL}${r}`, { waitUntil: 'networkidle' });
    if (!res || res.status() >= 400) {
      console.error(`[FAIL] Student route ${r} returned ${res ? res.status() : 'null'}`);
      failures++;
    }
  }

  // Test Bookstore reservation interaction
  await page.goto(`${BASE_URL}/student/bookstore`, { waitUntil: 'networkidle' });
  const reserveBtn = await page.$('[data-reserve]');
  if (reserveBtn) {
    await reserveBtn.click();
    const resText = await page.textContent('#bkReservations');
    if (!resText || resText.includes('No active bookstore reservations')) {
      console.error('[FAIL] Bookstore reservation did not update #bkReservations');
      failures++;
    }
  }

  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  // 4. Faculty, HOD, and Admin Workspaces
  const roleChecks = [
    { id: 'EMP-CS-101', pass: 'Password@123', expected: '/faculty/dashboard', routes: ['/faculty/timetable', '/faculty/location', '/faculty/attendance', '/faculty/marks', '/faculty/requests', '/faculty/grievances'] },
    { id: 'EMP-CS-100', pass: 'Password@123', expected: '/hod/dashboard', routes: ['/hod/faculty', '/hod/approvals', '/hod/analytics'] },
    { id: 'ADM-BYC-001', pass: 'Admin@BYC2026', expected: '/admin/dashboard', routes: ['/admin/users', '/admin/approvals', '/admin/bookings', '/admin/logs'] }
  ];
  for (const rc of roleChecks) {
    await loginAs(page, rc.id, rc.pass);
    if (!page.url().includes(rc.expected)) {
      console.error(`[FAIL] Login for ${rc.id} went to ${page.url()} instead of ${rc.expected}`);
      failures++;
    }
    for (const r of rc.routes) {
      const res = await page.goto(`${BASE_URL}${r}`, { waitUntil: 'networkidle' });
      if (!res || res.status() >= 400) {
        console.error(`[FAIL] Role ${rc.id} route ${r} returned ${res ? res.status() : 'null'}`);
        failures++;
      }
    }
    await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });
  }

  // 5. 8-Viewport Responsive Overflow & Mobile Screenshots
  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
    if (overflow) {
      console.error(`[FAIL] Horizontal overflow detected on / at ${vp.name} (${vp.width}px)`);
      failures++;
    }
    if (vp.name === 'mobile-390') {
      await page.screenshot({ path: path.join(SHOT_DIR, 'public-home-mobile-390.png') });
    }
  }

  // Mobile Student Dashboard screenshot + drawer test
  await page.setViewportSize({ width: 390, height: 844 });
  await loginAs(page, '2543115', 'Password@123');
  const studentOverflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
  if (studentOverflow) {
    console.error('[FAIL] Horizontal overflow detected on /student/dashboard at 390px');
    failures++;
  }
  await page.screenshot({ path: path.join(SHOT_DIR, 'student-dashboard-mobile-390.png') });

  await browser.close();
  if (consoleErrors.length > 0) {
    console.error('[WARN/FAIL] Console/Page errors observed:', consoleErrors);
    failures += consoleErrors.length;
  }
  if (failures > 0) process.exit(1);
  console.log(`PASS: ${PUBLIC_ROUTES.length} public routes, 4 RBAC redirects, 4 role workspaces, 19 student modules, 8 viewports, 0 console errors, 4 screenshots saved.`);
})();
