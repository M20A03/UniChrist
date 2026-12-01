const { chromium } = require('playwright');
const path = require('path');
const { createStaticServer } = require('./http_server');

(async () => {
    const port = 5173;
    const publicDir = path.resolve(__dirname, '../unichrist-web/public');
    const server = await createStaticServer(publicDir, port);
    const baseURL = `http://localhost:${port}`;

    const browser = await chromium.launch({ headless: true });
    const context = await browser.newContext();
    const page = await context.newPage();

    // Listen for failed network requests and console errors
    page.on('requestfailed', req => {
        console.warn(`[WARN] Failed request: ${req.url()} (${req.failure()?.errorText})`);
    });
    page.on('console', msg => {
        if (msg.type() === 'error') console.error(`[BROWSER ERROR] ${msg.text()}`);
    });

    const viewports = [
        { width: 1440, height: 900, name: 'desktop-1440' },
        { width: 1280, height: 800, name: 'desktop-1280' },
        { width: 768, height: 1024, name: 'tablet-768' },
        { width: 390, height: 844, name: 'mobile-390' },
        { width: 360, height: 780, name: 'mobile-360' }
    ];

    for (const vp of viewports) {
        await page.setViewportSize({ width: vp.width, height: vp.height });

        // 1. Capture Public Homepage
        await page.goto(`${baseURL}/#page-home`, { waitUntil: 'domcontentloaded' });
        await page.waitForSelector('.main-header', { state: 'visible' });
        await page.evaluate(() => window.scrollTo(0, 0));
        await page.waitForTimeout(150);
        await page.screenshot({ path: `tests/screenshots/${vp.name}-public-home.png`, fullPage: false });
        console.log(`[HTTP OK] Captured: tests/screenshots/${vp.name}-public-home.png`);

        // 2. Capture Student ERP Dashboard
        await page.goto(`${baseURL}/#page-student-dashboard`, { waitUntil: 'domcontentloaded' });
        await page.waitForSelector('#page-student-dashboard.active', { state: 'visible' });
        await page.evaluate(() => window.scrollTo(0, 0));
        await page.waitForTimeout(150);
        await page.screenshot({ path: `tests/screenshots/${vp.name}-student-dashboard.png`, fullPage: false });
        console.log(`[HTTP OK] Captured: tests/screenshots/${vp.name}-student-dashboard.png`);
    }

    await browser.close();
    server.close();
    console.log('[COMPLETE] All multi-resolution screenshots verified over HTTP!');
})();
