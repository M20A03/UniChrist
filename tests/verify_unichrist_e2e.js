// Playwright Comprehensive E2E, Interaction, Mega-Menu, RBAC, Full-Page Screenshot Catalogue
// Run against active ASP.NET Core server: BASE_URL=http://127.0.0.1:5000 node tests/verify_unichrist_e2e.js
const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5000';
const DEMO_PASS = process.env.UNICHRIST_DEMO_PASS || 'DemoOnly@2026!';
const SHOT_DIR = path.join(__dirname, 'screenshots');
const CAT_DIR = path.join(SHOT_DIR, 'catalogue');
fs.mkdirSync(SHOT_DIR, { recursive: true });
fs.mkdirSync(CAT_DIR, { recursive: true });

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
  ['/research/areas', 'Interdisciplinary Research Areas'],
  ['/research/centres', 'BYC Research Centres'],
  ['/research/centres/computing-data-systems', 'Computing & Data Systems Laboratory'],
  ['/research/publications', 'Research Publications'],
  ['/research/innovation', 'Innovation & Student Incubation'],
  ['/research/student-opportunities', 'Student Research Opportunities'],
  ['/research/doctoral', 'Doctoral (PhD) Research Programme'],
  ['/campus-life', 'Campus Life'],
  ['/campus-life/infrastructure', 'Campus Infrastructure'],
  ['/campus-life/library', 'Knowledge Commons Library'],
  ['/campus-life/sports', 'Sports, Athletics & Recreation'],
  ['/campus-life/clubs', 'Student Clubs & Associations'],
  ['/campus-life/cultural-activities', 'Cultural Life & Campus Festivals'],
  ['/campus-life/student-support', 'Student Support & Academic Mentoring'],
  ['/campus-life/wellness', 'Campus Medical Room & CCHS Wellness'],
  ['/campus-life/dining', 'Campus Dining & Smart Cafeteria'],
  ['/campus-life/gallery', 'Campus Gallery'],
  ['/placements', 'Placements'],
  ['/placements/career-services', 'Career Services'],
  ['/placements/recruitment', 'Campus Recruitment Workflow'],
  ['/placements/internships', 'Industry & Research Internships'],
  ['/placements/training', 'Aptitude & Technical Readiness Training'],
  ['/placements/reports', 'Verified Placement Reports'],
  ['/placements/student-opportunities', 'Student Career & Leadership Opportunities'],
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
  const state = { failures: 0, consoleErrors: [], shots: 0 };

  let allowExpected404 = false;
  page.on('console', msg => {
    if (msg.type() === 'error') {
      if (allowExpected404 && msg.text().includes('404 (Not Found)')) return;
      state.consoleErrors.push(`${page.url()}: ${msg.text()}`);
    }
  });
  page.on('pageerror', err => state.consoleErrors.push(`${page.url()}: ${err.message}`));

  // 1. All 62 Public Routes + Content Assertions + 0 Dead Links + 0 Broken Images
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

  // 3. All 6 Mega Menus + Keyboard Escape
  await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
  for (const panelId of ['mega-about', 'mega-academics', 'mega-admissions', 'mega-research', 'mega-campus', 'mega-placements']) {
    const trig = await page.$(`button[aria-controls="${panelId}"]`);
    assert(trig !== null, `Missing Mega Menu trigger for ${panelId}`, state);
    if (trig) {
      await trig.click();
      const exp = await trig.getAttribute('aria-expanded');
      assert(exp === 'true', `Mega Menu ${panelId} did not open`, state);
      await page.keyboard.press('Escape');
      const expAfter = await trig.getAttribute('aria-expanded');
      assert(expAfter === 'false', `Mega Menu ${panelId} did not close on Escape`, state);
    }
  }

  // Programme Finder filter + empty state + reset
  await page.goto(`${BASE_URL}/academics/programme-finder`, { waitUntil: 'networkidle' });
  await page.fill('#pfQuery', 'NONEXISTENT_XYZ');
  const pfEmptyVisible = await page.isVisible('#pfEmpty');
  assert(pfEmptyVisible, 'Programme Finder did not display empty state', state);
  await page.click('#pfEmptyReset');
  const pfCount = await page.textContent('#pfCount');
  assert(pfCount && pfCount.includes('Showing 11'), `Programme Finder reset failed (${pfCount})`, state);

  // Search ?q=BCA
  await page.goto(`${BASE_URL}/search?q=BCA`, { waitUntil: 'networkidle' });
  const searchCount = await page.textContent('#searchCount');
  assert(searchCount && searchCount.includes('for "BCA"'), `Search query ?q=BCA did not filter`, state);

  // Desktop Catalogue Screenshots (Public)
  for (const [route, name] of [
    ['/', 'public-home-desktop.png'],
    ['/about/governance', 'public-about-governance-desktop.png'],
    ['/academics/programme-finder', 'public-programme-finder-desktop.png'],
    ['/admissions/process', 'public-admissions-process-desktop.png'],
    ['/research/publications', 'public-research-publications-desktop.png'],
    ['/placements/recruitment', 'public-placements-recruitment-desktop.png'],
    ['/campus-life/gallery', 'public-campus-gallery-desktop.png'],
    ['/contact', 'public-contact-desktop.png']
  ]) {
    await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    await page.screenshot({ path: path.join(CAT_DIR, name), fullPage: true });
    state.shots++;
  }

  // 4. Unauthenticated RBAC Redirects
  for (const route of ['/student/dashboard', '/faculty/dashboard', '/hod/dashboard', '/admin/dashboard']) {
    await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    assert(page.url().includes('/Account/Login'), `Protected route ${route} did not redirect to Login`, state);
  }

  // 5. Authenticated Student Journey + Interactions + Catalogue Screenshots
  await loginAs(page, 'DEMO-STU-001', DEMO_PASS);
  assert(page.url().includes('/student/dashboard'), `Student login redirected to ${page.url()}`, state);
  await page.screenshot({ path: path.join(CAT_DIR, 'student-dashboard-desktop.png'), fullPage: true }); state.shots++;

  // Cross-role isolation
  await page.goto(`${BASE_URL}/admin/dashboard`, { waitUntil: 'networkidle' });
  assert(page.url().includes('/Account/AccessDenied'), `Student accessing /admin/dashboard did not hit AccessDenied`, state);

  // Student Attendance Calculator & Subject Table
  await page.goto(`${BASE_URL}/student/attendance`, { waitUntil: 'networkidle' });
  const attRows = await page.$$eval('#attSubjectsBody tr', r => r.length);
  assert(attRows >= 5, `Attendance subject table rendered ${attRows} rows (<5)`, state);
  await page.screenshot({ path: path.join(CAT_DIR, 'student-attendance-desktop.png'), fullPage: true }); state.shots++;

  // Student Forms submission
  await page.goto(`${BASE_URL}/student/forms`, { waitUntil: 'networkidle' });
  await page.fill('#lfDate', '2026-12-20');
  await page.fill('#lfReason', 'Playwright E2E Leave Test');
  await page.click('#leaveForm button[type="submit"]');
  const lfMsg = await page.textContent('#leaveStatusMsg');
  assert(lfMsg && lfMsg.includes('submitted'), 'Leave form submission confirmation missing', state);

  // Student Bookstore reservation
  await page.goto(`${BASE_URL}/student/bookstore`, { waitUntil: 'networkidle' });
  await page.click('[data-reserve]');
  const resText = await page.textContent('#bkReservations');
  assert(resText && !resText.includes('No active bookstore reservations'), 'Bookstore reservation did not update', state);

  // Student Campus Map SVG + Filter
  await page.goto(`${BASE_URL}/student/map`, { waitUntil: 'networkidle' });
  await page.click('.map-blk-btn[data-blk="BLK-B"]');
  const mapTxt = await page.textContent('#mapRoomList');
  assert(mapTxt && mapTxt.includes('Lab 201'), 'Campus Map Block B filter failed', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'student-map-desktop.png'), fullPage: true }); state.shots++;

  // Student Clubs Profile + Application Modal
  await page.goto(`${BASE_URL}/student/clubs`, { waitUntil: 'networkidle' });
  await page.click('[data-profile]');
  const cpTitle = await page.textContent('#cpTitle');
  assert(cpTitle && cpTitle.length > 0, 'Club Profile modal did not populate', state);
  await page.keyboard.press('Escape');
  await page.click('[data-apply]');
  await page.fill('#caInterest', 'Interested in theatre & stagecraft.');
  await page.click('#clubApplyForm button[type="submit"]');
  const clubsTxt = await page.textContent('#clubsGrid');
  assert(clubsTxt && clubsTxt.includes('APPLICATION SUBMITTED'), 'Club application did not persist to state', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'student-clubs-desktop.png'), fullPage: true }); state.shots++;

  for (const r of ['/student/marks', '/student/timetable', '/student/cafeteria', '/student/library', '/student/parking', '/student/medical', '/student/lostfound', '/student/grievance', '/student/events', '/student/resources', '/student/transit', '/student/printing', '/student/examinations', '/student/directory']) {
    const res = await page.goto(`${BASE_URL}${r}`, { waitUntil: 'networkidle' });
    assert(res && res.status() < 400, `Student route ${r} returned ${res ? res.status() : 'null'}`, state);
  }
  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  // 6. Faculty, HOD & Admin Workspaces + Modal Interactions + Screenshots
  await loginAs(page, 'DEMO-FAC-001', DEMO_PASS);
  assert(page.url().includes('/faculty/dashboard'), 'Faculty login failed', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'faculty-dashboard-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/faculty/timetable`, { waitUntil: 'networkidle' });
  await page.selectOption('#ftDayFilter', 'MONDAY');
  await page.screenshot({ path: path.join(CAT_DIR, 'faculty-timetable-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  await loginAs(page, 'DEMO-HOD-001', DEMO_PASS);
  assert(page.url().includes('/hod/dashboard'), 'HOD login failed', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'hod-dashboard-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/hod/faculty`, { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(CAT_DIR, 'hod-faculty-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  await loginAs(page, 'DEMO-ADM-001', DEMO_PASS);
  assert(page.url().includes('/admin/dashboard'), 'Admin login failed', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'admin-dashboard-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/admin/approvals`, { waitUntil: 'networkidle' });
  await page.click('[data-review]');
  await page.selectOption('#atStatus', 'RESOLVED');
  await page.fill('#atNotes', 'Resolved during Playwright E2E');
  await page.click('#atForm button[type="submit"]');
  const admTxt = await page.textContent('#admGrvBody');
  assert(admTxt && admTxt.includes('RESOLVED'), 'Admin ticket resolution did not update table', state);
  await page.screenshot({ path: path.join(CAT_DIR, 'admin-approvals-desktop.png'), fullPage: true }); state.shots++;
  await page.goto(`${BASE_URL}/Account/Logout`, { waitUntil: 'networkidle' });

  // 7. 8-Viewport Responsive Overflow & Mobile Catalogue Screenshots
  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
    assert(!overflow, `Horizontal overflow on / at ${vp.name} (${vp.width}px)`, state);
  }
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
  await page.click('#pubNavToggle');
  assert(await page.$eval('#pubNavBar', el => el.classList.contains('is-open')), 'Mobile drawer failed to open', state);
  await page.keyboard.press('Escape');
  await page.screenshot({ path: path.join(CAT_DIR, 'public-home-mobile-390.png'), fullPage: true }); state.shots++;

  await loginAs(page, 'DEMO-STU-001', DEMO_PASS);
  await page.screenshot({ path: path.join(CAT_DIR, 'student-dashboard-mobile-390.png'), fullPage: true }); state.shots++;

  await browser.close();
  assert(state.consoleErrors.length === 0, `Console/Page errors: ${state.consoleErrors.join(' | ')}`, state);
  if (state.failures > 0) process.exit(1);
  console.log(`PASS: ${PUBLIC_ROUTES.length} public routes, 2 404s, 6 Mega Menus + Escape, Programme Finder, Search ?q=BCA, 4 RBAC redirects, cross-role isolation, Student/Faculty/HOD/Admin E2E workflows, 8 viewports, 0 console errors, ${state.shots} full-page catalogue screenshots saved.`);
})();
