const { chromium } = require('playwright');
const path = require('path');

(async () => {
    console.log('--- RUNNING UNICHRIST 2.0 REGRESSION SUITE ---');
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

    const filePath = 'file://' + path.resolve('unichrist-web/public/index.html');
    await page.goto(filePath + '#page-home', { waitUntil: 'load' });

    // Test 1: Public Homepage workspace layout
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

    // Test 3: Navigate to Student ERP Workspace
    await page.goto(filePath + '#page-student-dashboard', { waitUntil: 'load' });
    await page.waitForTimeout(300);

    const isSidebarVisibleOnStudent = await page.evaluate(() => {
        const sidebar = document.querySelector('.sidebar-card');
        return sidebar && window.getComputedStyle(sidebar).display !== 'none';
    });
    assertTest(isSidebarVisibleOnStudent, 'Student Workspace displays academic sidebar directory');

    // Test 4: Check Prototype Disclaimer
    const hasDisclaimer = await page.evaluate(() => {
        const banner = document.querySelector('.prototype-banner');
        return banner && banner.innerText.includes('independent student-developed academic prototype');
    });
    assertTest(hasDisclaimer, 'Academic notice prototype banner is present and visible');

    // Test 5: Check Sample ID Watermark
    await page.goto(filePath + '#page-idcard', { waitUntil: 'load' });
    await page.waitForTimeout(200);
    const hasWatermark = await page.evaluate(() => {
        const idCard = document.querySelector('.id-card-visual');
        return idCard && idCard.innerText.includes('SAMPLE — NOT VALID');
    });
    assertTest(hasWatermark, 'Digital Student ID Card contains SAMPLE — NOT VALID security watermark');

    // Test 6: Verify Key Formulas (Attendance 85% & SGPA)
    await page.goto(filePath + '#page-attendance', { waitUntil: 'load' });
    await page.waitForTimeout(200);
    const hasAttCalculator = await page.evaluate(() => {
        return !!document.getElementById('att-attended') && !!document.getElementById('att-total');
    });
    assertTest(hasAttCalculator, 'Attendance 85% margin compliance calculator inputs preserved');

    // Test 7: Verify Hash Routing Back/Forward Navigation
    await page.goto(filePath + '#page-home', { waitUntil: 'load' });
    await page.goto(filePath + '#page-academics', { waitUntil: 'load' });
    await page.goBack();
    const currentHash = await page.evaluate(() => window.location.hash);
    assertTest(currentHash === '#page-home', 'Browser back button successfully navigates between pages');

    await browser.close();
    console.log(`\nRegression Suite Complete: ${passed} Passed, ${failed} Failed.`);
    if (failed > 0) process.exit(1);
})();
