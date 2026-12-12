// Playwright Strict E2E, Interaction, Mega-Menu, RBAC & Responsive Certification Suite
// Run against active ASP.NET Core server: BASE_URL=http://127.0.0.1:5000 node tests/verify_unichrist_e2e.js
const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5000';
const DEMO_PASS = process.env.UNICHRIST_DEMO_PASS || 'DemoOnly@2026!';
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
  ['/', 'Excellence and Service'],
  ['/about', 'About'],
  ['/about/history', 'History'],
  ['/about/vision-mission', 'Vision'],
  ['/about/leadership', 'Leadership'],
  ['/about/governance', 'Institutional Governance'],
  ['/about/accreditation', 'Accreditation'],
  ['/about/yeshwanthpur-campus', 'Yeshwanthpur Campus'],
  ['/academics', 'Academics'],
  ['/academics/schools', 'Schools'],
  ['/academics/schools/sciences', 'School of Sciences'],
  ['/academics/departments', 'Academic Departments'],
  ['/academics/departments/computer-science', 'Department of Computer Science'],
  ['/academics/undergraduate', 'Undergraduate Programmes'],
  ['/academics/postgraduate', 'Postgraduate Programmes'],
  ['/academics/doctoral', 'Doctoral Studies'],
  ['/academics/programme-finder', 'Interactive Programme Finder'],
  ['/academics/calendar', 'Academic Calendar'],
  ['/academics/programme/BCA', 'Bachelor of Computer Applications'],
  ['/academics/programme/MBA', 'MBA'],
  ['/admissions', 'Admissions'],
  ['/admissions/process', 'Admission Process'],
  ['/admissions/eligibility', 'Programme Eligibility Criteria'],
  ['/admissions/fees', 'Fee Information'],
  ['/admissions/selection-process', 'Holistic Selection Process'],
  ['/admissions/faq', 'Admissions Frequently Asked Questions'],
  ['/admissions/enquiry', 'Admissions Enquiry'],
  ['/admissions/apply', 'Admissions'],
  ['/research', 'Research'],
  ['/research/centres', 'BYC Research Centres'],
  ['/research/centres/computing-data-systems', 'Computing & Data Systems Laboratory'],
  ['/research/areas', 'Interdisciplinary Research Areas'],
  ['/campus-life', 'Campus Life'],
  ['/campus-life/gallery', 'Campus Gallery'],
  ['/campus-life/library', 'Knowledge Commons Library'],
  ['/placements', 'Placements'],
  ['/placements/recruitment', 'Campus Recruitment Process'],
  ['/placements/reports', 'Placement Reports'],
  ['/news', 'News'],
  ['/news/details/dbms-bca381-evaluation', 'BCA381-4'],
  ['/events', 'Events'],
  ['/events/details/byc-tech-symposium-2026', 'Tech Symposium'],
  ['/announcements', 'Announcements'],
  ['/contact', 'Contact'],
  ['/search?q=BCA', 'Showing'],
  ['/Home/Privacy', 'Privacy'],
  ['/Account/Login', 'UniChrist Portal Sign In']
];

async function loginAs(page, id, password) {
  await page.goto(`${BASE_URL}/Account/Login`, { waitUntil: 'networkidle' });
  await page.fill('#registerNumberOrEmail', id);
  await page.fill('#password', password);
  await Promise.all([
    page.waitForNavigation({ waitUntil: 'networkidle' }),
    page.click('button[type="submit"]')
  ]);
}

function assert(cond, msg, state) {
  if (!cond) {
    console.error(`[FAIL] ${msg}`);
    state.failures++;
  }
}

(async () => {
  const browser = await chromium.launch();
  const context = await browser.newContext({ viewport: { width: 1440, height: 900 } });
  const page = await context.newPage();
  const state = { failures: 0, consoleErrors: [] };

  let allowExpected404 = false;
  page.on('console', msg => {
    if (msg.type() === 'error') {
      if (allowExpected404 && msg.text().includes('404 (Not Found)')) return;
      state.consoleErrors.push(`${page.url()}: ${msg.text()}`);
    }
  });
  page.on('pageerror', err => state.consoleErrors.push(`${page.url()}: ${err.message}`));

  // 1. All Public Routes + Content Assertions + 0 Dead Links + 0 Broken Images
  for (const [route, expectedText] of PUBLIC_ROUTES) {
    const res = await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    assert(res && res.status() < 400, `Public route ${route} returned ${res ? res.status() : 'null'}`, state);
    const bodyText = await page.textContent('body');
    assert(bodyText && bodyText.includes(expectedText), `Route ${route} missing expected text "${expectedText}"`, state);
    const deadLinks = await page.$$eval('a[href="#"]', els => els.length);
    assert(deadLinks === 0, `Route ${route} has ${deadLinks} dead href="#" link(s)`, state);
    const brokenImgs = await page.$$eval('img', imgs =>
      imgs.filter(i => i.offsetParent !== null && (!i.complete || i.naturalWidth === 0)).map(i => i.getAttribute('src'))
    );
    assert(brokenImgs.length === 0, `Route ${route} has broken images: ${brokenImgs.join(', ')}`, state);
  }

  // 2. Invalid Slug 404 Verification
  allowExpected404 = true;
  for (const badRoute of ['/academics/programme/INVALID-999', '/academics/departments/nonexistent-dept']) {
    const res = await page.goto(`${BASE_URL}${badRoute}`, { waitUntil: 'networkidle' });
    assert(res && res.status() === 404, `Invalid slug ${badRoute} returned ${res ? res.status() : 'null'} instead of 404`, state);
  }
  allowExpected404 = false;

  // 3. Mega Menu & Keyboard Navigation + Programme Finder + Search Query Handling
  await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
  const aboutTrigger = await page.$('button[aria-controls="mega-about"]');
  assert(aboutTrigger !== null, 'Missing Mega Menu trigger for About', state);
  if (aboutTrigger) {
    await aboutTrigger.click();
    const expanded = await aboutTrigger.getAttribute('aria-expanded');
    const panelHidden = await page.getAttribute('#mega-about', 'hidden');
    assert(expanded === 'true' && panelHidden === null, 'About Mega Menu did not open on click', state);
    await page.keyboard.press('Escape');
    const expandedAfterEsc = await aboutTrigger.getAttribute('aria-expanded');
    assert(expandedAfterEsc === 'false', 'About Mega Menu did not close on Escape', state);
  }

  // Search query assertion
  await page.goto(`${BASE_URL}/search?q=BCA`, { waitUntil: 'networkidle' });
  const searchCount = await page.textContent('#searchCount');
  assert(searchCount && searchCount.includes('for "BCA"'), `Search query ?q=BCA did not filter (#searchCount="${searchCount}")`, state);

  await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'public-home-desktop.png') });
  await page.goto(`${BASE_URL}/placements`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'placements-desktop.png') });
  await page.goto(`${BASE_URL}/research`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'research-desktop.png') });
  await page.goto(`${BASE_URL}/academics/programme/BCA`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(SHOT_DIR, 'public-programme-desktop.png') });

  // 4. Unauthenticated RBAC Redirects
  for (const route of ['/student/dashboard', '/faculty/dashboard', '/hod/dashboard', '/admin/dashboard']) {
    await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    assert(page.url().includes('/Account/Login'), `Protected route ${route} did not redirect to Login`, state);
  }

  // 5. Authenticated Student Journey + Cross-Role Isolation + All 12 SRS Modules
  await loginAs(page, 'DEMO-STU-001', DEMO_PASS);
  assert(page.url().includes('/student/dashboard'), `Student login redirected to ${page.url()}`, state);
  await page.screenshot({ path: path.join(SHOT_DIR, 'student-dashboard-desktop.png') });

  // Cross-role isolation: Student must NOT access Admin or Faculty dashboards
  await page.goto(`${BASE_URL}/admin/dashboard`, { waitUntil: 'networkidle' });
  assert(page.url().includes('/Account/AccessDenied'), `Student accessing /admin/dashboard went to ${page.url()} instead of AccessDenied`, state);

  // Verify Student modules render and key buttons exist & work
  await page.goto(`${BASE_URL}/student/bookstore`, { waitUntil: 'networkidle' });
  const reserveBtn = await page.$('[data-reserve]');
  assert(reserveBtn !== null, 'Bookstore [data-reserve] button missing', state);
  if (reserveBtn) {
    await reserveBtn.click();
    const resText = await page.textContent('#bkReservations');
    assert(resText && !resText.includes('No active bookstore reservations'), 'Bookstore reservation did not update #bkReservations', state);
  }

  await page.goto(`${BASE_URL}/student/cafeteria`, { waitUntil: 'networkidle' });
  const checkoutBtn = await page.$('#demoCheckoutBtn');
  assert(checkoutBtn !== null, 'Cafeteria #demoCheckoutBtn missing', state);
  if (checkoutBtn) {
    await checkoutBtn.click();
    const msg = await page.textContent('#demoCheckoutMsg');
    assert(msg && msg.includes('empty'), 'Empty cafeteria checkout did not show validation message', state);
  }

  // Interactive Campus Map SVG + Filter check
  await page.goto(`${BASE_URL}/student/map`, { waitUntil: 'networkidle' });
  const blkB = await page.$('.map-blk-btn[data-blk="BLK-B"]');
  assert(blkB !== null, 'Campus Map Block B button missing', state);
  if (blkB) {
    await blkB.click();
    const mapTxt = await page.textContent('#mapRoomList');
    assert(mapTxt && mapTxt.includes('Lab 201'), 'Campus Map Block B filter did not show Lab 201', state);
  }
  await page.screenshot({ path: path.join(SHOT_DIR, 'campus-map-desktop.png') });

  // Student Clubs Profile + Application Modal check
  await page.goto(`${BASE_URL}/student/clubs`, { waitUntil: 'networkidle' });
  const profBtn = await page.$('[data-profile]');
  assert(profBtn !== null, 'Clubs [data-profile] button missing', state);
  if (profBtn) {
    await profBtn.click();
    const cpTitle = await page.textContent('#cpTitle');
    assert(cpTitle && cpTitle.length > 0, 'Club Profile modal did not populate #cpTitle', state);
    await page.keyboard.press('Escape');
  }

  const studentRoutes = [
    '/student/attendance', '/student/marks', '/student/forms', '/student/timetable',
    '/student/library', '/student/parking', '/student/medical', '/student/lostfound',
    '/student/grievance', '/student/events', '/student/clubs', '/student/resources',
    '/student/map', '/student/transit', '/student/printing', '/student/examinations', '/student/directory'
  ];
  for (const r of studentRoutes) {
    const res = await page.goto(`${BASE_URL}${r}`, { waitUntil: 'networkidle' });
    assert(res && res.status() < 400, `Student route ${r} returned ${res ? res.status() : 'null'}`, state);
  }
  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  // 6. Faculty, HOD, and Admin Workspaces (Verify expected content, not just HTTP 200)
  const roleChecks = [
    ['DEMO-FAC-001', '/faculty/dashboard', 'Faculty', ['/faculty/timetable', '/faculty/location', '/faculty/attendance', '/faculty/marks', '/faculty/requests', '/faculty/grievances']],
    ['DEMO-HOD-001', '/hod/dashboard', 'HOD', ['/hod/faculty', '/hod/approvals', '/hod/analytics']],
    ['DEMO-ADM-001', '/admin/dashboard', 'Admin', ['/admin/users', '/admin/approvals', '/admin/bookings', '/admin/logs']]
  ];
  for (const [id, expectedUrl, expectedText, routes] of roleChecks) {
    await loginAs(page, id, DEMO_PASS);
    assert(page.url().includes(expectedUrl), `Login for ${id} went to ${page.url()} instead of ${expectedUrl}`, state);
    const dashText = await page.textContent('body');
    assert(dashText && dashText.includes(expectedText), `Dashboard for ${id} missing "${expectedText}"`, state);
    for (const r of routes) {
      const res = await page.goto(`${BASE_URL}${r}`, { waitUntil: 'networkidle' });
      assert(res && res.status() < 400, `Role ${id} route ${r} returned ${res ? res.status() : 'null'}`, state);
    }
    if (id === 'DEMO-ADM-001') {
      await page.goto(`${BASE_URL}/admin/approvals`, { waitUntil: 'networkidle' });
      const revBtn = await page.$('[data-review]');
      assert(revBtn !== null, 'Admin Approvals [data-review] button missing', state);
      await page.screenshot({ path: path.join(SHOT_DIR, 'admin-approvals-desktop.png') });
    }
    await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });
  }

  // 7. 8-Viewport Responsive Overflow & Mobile Drawer + Screenshots
  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
    assert(!overflow, `Horizontal overflow detected on / at ${vp.name} (${vp.width}px)`, state);
    if (vp.name === 'mobile-390') {
      const navToggle = await page.$('#pubNavToggle');
      assert(navToggle !== null, 'Mobile #pubNavToggle missing at 390px', state);
      if (navToggle) {
        await navToggle.click();
        const isOpen = await page.$eval('#pubNavBar', el => el.classList.contains('is-open'));
        assert(isOpen, 'Mobile nav drawer did not open on #pubNavToggle click', state);
        await page.keyboard.press('Escape');
      }
      await page.screenshot({ path: path.join(SHOT_DIR, 'public-home-mobile-390.png') });
    }
  }

  await page.setViewportSize({ width: 390, height: 844 });
  await loginAs(page, 'DEMO-STU-001', DEMO_PASS);
  const studentOverflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
  assert(!studentOverflow, 'Horizontal overflow detected on /student/dashboard at 390px', state);
  await page.screenshot({ path: path.join(SHOT_DIR, 'student-dashboard-mobile-390.png') });

  await browser.close();
  assert(state.consoleErrors.length === 0, `Console/Page errors observed: ${state.consoleErrors.join(' | ')}`, state);
  if (state.failures > 0) process.exit(1);
  console.log(`PASS: ${PUBLIC_ROUTES.length} public routes, 2 invalid-slug 404s, Mega Menu + Escape, Search ?q=BCA, 4 RBAC redirects, cross-role isolation, 4 role workspaces, 19 student modules, 8 viewports + mobile drawer, 0 console errors, 5 screenshots saved.`);
})();
