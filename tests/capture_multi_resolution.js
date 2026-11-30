const { chromium } = require('playwright');
const path = require('path');

(async () => {
    const browser = await chromium.launch({ headless: true });
    const context = await browser.newContext();
    const page = await context.newPage();

    const filePath = 'file://' + path.resolve('unichrist-web/public/index.html');
    console.log('Loading local build:', filePath);
    await page.goto(filePath, { waitUntil: 'load' });

    const viewports = [
        { width: 1440, height: 900, name: 'desktop-1440' },
        { width: 1280, height: 800, name: 'desktop-1280' },
        { width: 768, height: 1024, name: 'tablet-768' },
        { width: 390, height: 844, name: 'mobile-390' },
        { width: 360, height: 780, name: 'mobile-360' }
    ];

    for (const vp of viewports) {
        await page.setViewportSize({ width: vp.width, height: vp.height });
        await page.waitForTimeout(500);

        // Capture Public Homepage
        await page.goto(filePath + '#page-home', { waitUntil: 'load' });
        await page.screenshot({ path: `tests/screenshots/${vp.name}-public-home.png`, fullPage: false });
        console.log(`Saved screenshot: tests/screenshots/${vp.name}-public-home.png`);

        // Capture Student ERP Dashboard
        await page.goto(filePath + '#page-student-dashboard', { waitUntil: 'load' });
        await page.waitForTimeout(300);
        await page.screenshot({ path: `tests/screenshots/${vp.name}-student-dashboard.png`, fullPage: false });
        console.log(`Saved screenshot: tests/screenshots/${vp.name}-student-dashboard.png`);
    }

    await browser.close();
    console.log('Finished capturing all multi-resolution screenshots!');
})();
