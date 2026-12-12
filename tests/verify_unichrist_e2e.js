// Playwright Responsive, Route & RBAC Verification Script for UniChrist 2.0
// Run against active ASP.NET Core server: BASE_URL=http://127.0.0.1:5000 node tests/verify_unichrist_e2e.js
const { chromium } = require('playwright');

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5000';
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
  '/', '/about', '/academics', '/academics/programme/BCA',
  '/admissions', '/research', '/campus-life', '/placements',
  '/news', '/news/details/1', '/contact', '/search?q=BCA',
  '/Home/Privacy', '/Account/Login'
];
const PROTECTED_ROUTES = ['/student/dashboard', '/faculty/dashboard', '/hod/dashboard', '/admin/dashboard'];

(async () => {
  const browser = await chromium.launch();
  const context = await browser.newContext();
  const page = await context.newPage();
  let failures = 0;

  for (const route of PUBLIC_ROUTES) {
    const res = await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    if (!res || res.status() >= 400) {
      console.error(`[FAIL] Public route ${route} returned ${res ? res.status() : 'null'}`);
      failures++;
    }
    const deadLinks = await page.$$eval('a[href="#"]', els => els.length);
    if (deadLinks > 0) {
      console.error(`[FAIL] Route ${route} contains ${deadLinks} dead href="#" link(s)`);
      failures++;
    }
  }

  for (const route of PROTECTED_ROUTES) {
    await page.goto(`${BASE_URL}${route}`, { waitUntil: 'networkidle' });
    if (!page.url().includes('/Account/Login')) {
      console.error(`[FAIL] Protected route ${route} did not redirect unauthenticated user to login`);
      failures++;
    }
  }

  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await page.goto(`${BASE_URL}/`, { waitUntil: 'networkidle' });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth + 2);
    if (overflow) {
      console.error(`[FAIL] Horizontal overflow detected at ${vp.name} (${vp.width}px)`);
      failures++;
    }
  }

  await browser.close();
  if (failures > 0) process.exit(1);
  console.log('All Playwright public, RBAC redirect, dead-link, and 8-viewport responsive checks passed.');
})();
