const { chromium } = require('playwright');
const path = require('path');
const { createStaticServer } = require('./http_server');

(async () => {
    console.log('--- RUNNING UNICHRIST 2.0 HTTP REGRESSION SUITE ---');
    const port = 5174;
    const publicDir = path.resolve(__dirname, '../unichrist-web/public');
    const server = await createStaticServer(publicDir, port);
    const baseURL = `http://localhost:${port}`;

    const browser = await chromium.launch({ headless: true });
    const context = await browser.newContext();
    const page = await context.newPage();

    let passed = 0;
    let failed = 0;

    function assertTest(condition, name) {
        if (condition) {
            console.log(`[PASS] ${name}`);
            passed++;
        } else {
            console.error(`[FAIL] ${name}`);
            failed++;
        }
    }

    // Test 1: Public Homepage workspace layout over HTTP
    await page.goto(`${baseURL}/#page-home`, { waitUntil: 'networkidle' });
    const isSidebarHiddenOnPublic = await page.evaluate(() => {
        const sidebar = document.querySelector('.sidebar-card');
        return !sidebar || window.getComputedStyle(sidebar).display === 'none';
    });
    assertTest(isSidebarHiddenOnPublic, 'Public Homepage completely hides student sidebar');

    // Test 2: Public Header Navigation Visibility
    const isHeaderNavVisibleOnPublic = await page.evaluate(() => {
        const headerNav = document.querySelector('.header-nav-menus');
        return headerNav && window.getComputedStyle(headerNav).display !== 'none';
    });
    assertTest(isHeaderNavVisibleOnPublic, 'Public Header displays institutional navigation dropdowns');

    // Test 3: Logo Dimensions over HTTP
    const logoDimensions = await page.evaluate(() => {
        const img = document.querySelector('.brand-seal-lockup img');
        if (!img) return null;
        const rect = img.getBoundingClientRect();
        return { width: rect.width, height: rect.height, naturalWidth: img.naturalWidth };
    });
    assertTest(logoDimensions && logoDimensions.width > 0 && logoDimensions.height > 0 && logoDimensions.width <= 60,
        `Official CHRIST Crest properly sized (${logoDimensions?.width}x${logoDimensions?.height}px)`);

    // Test 4: Navigate to Student ERP Workspace
    await page.goto(`${baseURL}/#page-student-dashboard`, { waitUntil: 'networkidle' });
    const isSidebarVisibleOnStudent = await page.evaluate(() => {
        const sidebar = document.querySelector('.sidebar-card');
        return sidebar && window.getComputedStyle(sidebar).display !== 'none';
    });
    assertTest(isSidebarVisibleOnStudent, 'Student Workspace displays academic sidebar directory');

    // Test 5: Sidebar Grid / List Toggle Functionality
    const gridToggleWorking = await page.evaluate(() => {
        const btn = document.querySelector('.cat-grid-toggle-btn');
        const list = document.getElementById('cat-list-academics');
        if (!btn || !list) return false;
        btn.click();
        const activeAfterClick = list.classList.contains('grid-mode');
        btn.click(); // revert
        return activeAfterClick;
    });
    assertTest(gridToggleWorking, 'Sidebar category grid toggle button works smoothly');

    // Test 6: Check Prototype Disclaimer
    const hasDisclaimer = await page.evaluate(() => {
        const banner = document.querySelector('.prototype-banner');
        return banner && banner.innerText.includes('independent student-developed academic prototype');
    });
    assertTest(hasDisclaimer, 'Academic notice prototype banner is present and visible');

    // Test 7: Check Sample ID Watermark
    await page.goto(`${baseURL}/#page-idcard`, { waitUntil: 'networkidle' });
    const hasWatermark = await page.evaluate(() => {
        const idCard = document.querySelector('.id-card-visual');
        return idCard && idCard.innerText.includes('SAMPLE — NOT VALID');
    });
    assertTest(hasWatermark, 'Digital Student ID Card contains SAMPLE — NOT VALID security watermark');

    // Test 8: Verify Attendance Calculator Inputs
    await page.goto(`${baseURL}/#page-attendance`, { waitUntil: 'networkidle' });
    const hasAttCalculator = await page.evaluate(() => {
        return !!document.getElementById('att-attended') && !!document.getElementById('att-total');
    });
    assertTest(hasAttCalculator, 'Attendance 85% margin compliance calculator inputs preserved');

    // Test 9: Verify Hash Routing Back/Forward Navigation
    await page.goto(`${baseURL}/#page-home`, { waitUntil: 'networkidle' });
    await page.goto(`${baseURL}/#page-academics`, { waitUntil: 'networkidle' });
    await page.goBack();
    const currentHash = await page.evaluate(() => window.location.hash);
    assertTest(currentHash === '#page-home', 'Browser back button successfully navigates between pages');

    await browser.close();
    server.close();
    console.log(`\nRegression Suite Complete: ${passed} Passed, ${failed} Failed.`);
    if (failed > 0) process.exit(1);
})();
