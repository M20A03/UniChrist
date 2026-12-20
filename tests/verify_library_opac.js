const http = require('node:http');
const fs = require('node:fs');
const path = require('node:path');
const { chromium } = require('playwright');

const PUBLIC_DIR = path.join(__dirname, '..', 'unichrist-web', 'public');
const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.jpg': 'image/jpeg',
  '.png': 'image/png',
  '.webp': 'image/webp',
  '.svg': 'image/svg+xml'
};

function startStaticServer() {
  const server = http.createServer((req, res) => {
    const reqPath = (req.url || '/').split('?')[0];
    let filePath = path.join(PUBLIC_DIR, reqPath === '/' ? 'index.html' : reqPath);
    if (!fs.existsSync(filePath) && fs.existsSync(filePath + '.html')) filePath += '.html';
    if (!fs.existsSync(filePath) || fs.statSync(filePath).isDirectory()) {
      res.writeHead(404);
      res.end('Not found');
      return;
    }
    const ext = path.extname(filePath).toLowerCase();
    res.writeHead(200, { 'Content-Type': MIME[ext] || 'application/octet-stream' });
    fs.createReadStream(filePath).pipe(res);
  });
  return new Promise((resolve) => server.listen(4173, '127.0.0.1', () => resolve(server)));
}

(async () => {
  const server = await startStaticServer();
  const browser = await chromium.launch();
  const errors = [];

  try {
    const context = await browser.newContext({ viewport: { width: 1440, height: 900 } });
    const page = await context.newPage();
    page.on('console', (msg) => {
      if (msg.type() === 'error') errors.push('console: ' + msg.text());
    });
    page.on('pageerror', (err) => errors.push('pageerror: ' + err.message));

    await page.goto('http://127.0.0.1:4173/preview/student/library.html', { waitUntil: 'networkidle' });
    await page.waitForSelector('#libOpacRoot');

    // 1. Place Hold demo & verify in Circulation tab + Cancel Hold
    await page.locator('.lib-offline-reserve-btn').first().click();
    await page.locator('#tab-circulation').click();
    const cancelCount = await page.locator('.lib-off-cancel').count();
    if (cancelCount < 1) throw new Error('Placed hold did not appear with Cancel Hold button');
    await page.locator('.lib-off-renew').first().click();
    await page.locator('.lib-off-cancel').first().click();

    // 2. Inspect Record modal + Escape close
    await page.locator('#tab-discover').click();
    await page.locator('.lib-inspect-btn').first().click();
    await page.waitForSelector('#libRecordModal.open');
    await page.keyboard.press('Escape');
    if (await page.locator('#libRecordModal.open').count()) throw new Error('Modal did not close on Escape');

    // 3. Save to Reading List + verify on Reading List tab
    await page.locator('.lib-bookmark-btn').first().click();
    await page.locator('#tab-readinglist').click();
    if ((await page.locator('#libReadingListContainer .lib-record').count()) < 1) {
      throw new Error('Bookmark did not appear in Reading List tab');
    }

    // 4. Reserve Study Space
    await page.locator('#tab-spaces').click();
    await page.fill('#libSpacePurpose', 'Playwright Library QA');
    await page.locator('#libStudyRoomForm button[type="submit"]').click();
    const roomText = await page.locator('#libStudyRoomList').textContent();
    if (!roomText || !roomText.includes('Playwright Library QA')) {
      throw new Error('Study space reservation did not render');
    }

    // 5. Quick Filter + Desktop Screenshot
    await page.locator('#tab-discover').click();
    await page.fill('#libQuickFilter', 'Algorithms');
    const visible = await page.locator('#libVisibleCount').textContent();
    if (visible !== '1') throw new Error('Expected 1 filtered record for Algorithms, got ' + visible);
    await page.fill('#libQuickFilter', '');
    await page.screenshot({ path: 'tests/screenshots/library-opac-desktop.png', fullPage: true });

    // 6. Mobile 390px overflow + Screenshot
    await page.setViewportSize({ width: 390, height: 844 });
    await page.waitForTimeout(250);
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 1);
    if (overflow) throw new Error('Horizontal overflow detected at 390px');
    await page.screenshot({ path: 'tests/screenshots/library-opac-mobile.png', fullPage: true });

    if (errors.length) {
      throw new Error('Console/Page errors: ' + errors.join(' | '));
    }
    console.log('PASS: Library OPAC desktop (1440px) & mobile (390px), Hold/Cancel/Renew, Record Modal + Esc, Reading List, Study Space Booking, Quick Filter, 0 console errors.');
  } finally {
    await browser.close();
    server.close();
  }
})();
