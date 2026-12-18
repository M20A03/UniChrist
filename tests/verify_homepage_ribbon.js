'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const { chromium } = require('playwright');

const root = path.resolve(__dirname, '../unichrist-web/public');
const out = path.resolve('artifacts/recovery-http');
fs.mkdirSync(out, { recursive: true });
const types = { '.html':'text/html; charset=utf-8', '.css':'text/css', '.js':'application/javascript', '.webp':'image/webp', '.jpg':'image/jpeg', '.jpeg':'image/jpeg', '.png':'image/png', '.svg':'image/svg+xml', '.woff2':'font/woff2' };
function resolve(raw) {
  const pathname = decodeURIComponent(new URL(raw, 'http://localhost').pathname);
  const file = path.resolve(root, '.' + (pathname === '/' ? '/index.html' : pathname));
  if (file !== root && !file.startsWith(root + path.sep)) return null;
  for (const candidate of [file, file + '.html', path.join(file, 'index.html')]) {
    if (fs.existsSync(candidate) && fs.statSync(candidate).isFile()) return candidate;
  }
  return null;
}
const server = http.createServer((req, res) => {
  const file = resolve(req.url || '/');
  if (!file) { res.writeHead(404); res.end('Not found'); return; }
  res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream' });
  fs.createReadStream(file).pipe(res);
});
async function runCase(browser, width, reducedMotion) {
  const context = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion });
  await context.route('**/*', route => route.request().url().startsWith(base + '/') ? route.continue() : route.abort());
  const page = await context.newPage();
  const errors = [];
  page.on('pageerror', error => errors.push(error.message));
  page.on('response', response => { if (response.url().startsWith(base + '/') && response.status() >= 400) errors.push('HTTP ' + response.status() + ' ' + response.url()); });
  const response = await page.goto(base + '/', { waitUntil: 'domcontentloaded', timeout: 30000 });
  assert.equal(response && response.status(), 200, 'Homepage must render from the canonical export');
  assert.ok(!(await page.locator('body').innerText()).includes('STATIC UI PREVIEW'));
  const sceneButtons = page.locator('[data-byc-scene]');
  assert.equal(await sceneButtons.count(), 3, 'The hero must expose three deliberate campus scene choices');
  assert.equal(await page.locator('#bycSceneImage').getAttribute('src'), '/images/campus-redesign/chessboard-students.jpg');
  assert.deepEqual(await sceneButtons.allTextContents(), ["Between classes","After the rain","After dark"]);
  await sceneButtons.nth(1).click();
  await page.waitForFunction(() => document.querySelector('#bycSceneImage')?.getAttribute('src') === '/images/campus-redesign/rain-courtyard.jpg', undefined, { timeout: 5000 });
  assert.equal(await sceneButtons.nth(1).getAttribute('aria-pressed'), 'true', 'Pointer selection must commit the selected scene');
  assert.equal((await page.locator('#bycSceneCaption strong').textContent()).trim(), 'After the rain');
  await sceneButtons.nth(2).focus();
  await page.keyboard.press('Enter');
  await page.waitForFunction(() => document.querySelector('#bycSceneImage')?.getAttribute('src') === '/images/campus-redesign/christ-building-flowers.webp', undefined, { timeout: 5000 });
  assert.equal(await sceneButtons.nth(2).getAttribute('aria-pressed'), 'true', 'Keyboard activation must commit the selected scene');
  const skipLink = page.locator('a[href="#campus-discovery"]');
  assert.equal(await skipLink.count(), 1, 'The campus tour must have a direct skip link');
  assert.equal(await page.locator('#campus-discovery').count(), 1, 'The skip link target must exist');
  const helix = page.locator('[data-helix-story]');
  assert.equal(await helix.count(), 1, 'Homepage must contain exactly one seven-scene ribbon');
  await helix.scrollIntoViewIfNeeded();
  await page.waitForFunction(() => document.querySelector('[data-helix-story]')?.classList.contains('is-visible'), undefined, { timeout: 5000 });
  const cards = page.locator('[data-helix-story] .byc-helix-card');
  assert.equal(await cards.count(), 7, 'All seven supplied campus scenes must be present');
  for (let index = 0; index < 7; index++) {
    const image = cards.nth(index).locator('img');
    await cards.nth(index).scrollIntoViewIfNeeded();
    await page.waitForFunction(i => { const img = document.querySelectorAll('[data-helix-story] .byc-helix-card img')[i]; return img && img.complete && img.naturalWidth === 960; }, index, { timeout: 5000 });
  }
  await page.locator('.byc-helix-stage').evaluate(element => { element.scrollLeft = 0; });
  const data = await cards.evaluateAll(nodes => nodes.map(node => {
    const image = node.querySelector('img');
    return { href: node.getAttribute('href'), src: image?.getAttribute('src'), alt: image?.getAttribute('alt'), width: image?.naturalWidth, height: image?.naturalHeight, focusable: node.tabIndex >= 0 };
  }));
  for (const card of data) {
    assert.ok(card.href && card.href.startsWith('/'), 'Every scene must link to a local destination');
    assert.ok(resolve(card.href), 'Scene destination must exist in the exported route set: ' + card.href);
    assert.ok(card.src && card.src.startsWith('/images/campus-redesign/'), 'Every scene must use a supplied campus photo variant');
    assert.ok(card.alt && card.alt.trim(), 'Every campus photo needs descriptive alternative text');
    assert.equal(card.width, 960, 'Ribbon images must retain their full-resolution intrinsic width');
    assert.equal(card.height, 1280, 'Ribbon images must retain their full-resolution intrinsic height');
    assert.ok(card.focusable, 'Every scene link must be keyboard focusable');
  }
  assert.equal(await page.locator('.byc-route-index a').count(), 6, 'The campus story must resolve into six useful public destinations');
  if (width <= 740) {
    const layout = await page.evaluate(() => ({ page: document.documentElement.scrollWidth, viewport: innerWidth, stage: document.querySelector('.byc-helix-stage')?.scrollWidth, client: document.querySelector('.byc-helix-stage')?.clientWidth }));
    assert.ok(layout.page <= layout.viewport + 4, 'Mobile page must not overflow horizontally');
    assert.ok(layout.stage > layout.client, 'Mobile ribbon should use its own horizontal scroll region');
  } else {
    const transforms = await cards.evaluateAll(nodes => nodes.map(node => getComputedStyle(node).transform));
    assert.ok(transforms.every(value => value !== 'none'), 'Desktop cards should use the 3D ribbon composition');
  }
  if (reducedMotion === 'reduce') {
    const motion = await cards.first().evaluate(node => ({ opacity: getComputedStyle(node).opacity, transform: getComputedStyle(node).transform, transition: getComputedStyle(node).transitionDuration }));
    assert.equal(motion.opacity, '1', 'Reduced-motion users must see all content immediately');
    assert.equal(motion.transform, 'none', 'Reduced-motion users must not receive 3D transforms');
  }
  const sizes=await cards.evaluateAll(nodes=>nodes.map(n=>n.querySelector('img').clientWidth));
  assert.ok(sizes.every(w=>w>=(innerMinimum())), 'Larger portrait cards must remain readable: '+sizes);
  function innerMinimum(){return width<=740?210:width>=1280?200:150;}
  const evening=page.locator('.byc-nightfall img');
  assert.equal(await evening.count(),2);
  for(const photo of await evening.all()){
    await photo.scrollIntoViewIfNeeded();
    await photo.evaluate(img=>img.decode());
    const box=await photo.evaluate(img=>[img.clientWidth,img.clientHeight,img.naturalWidth,img.naturalHeight,getComputedStyle(img).objectFit]);
    assert.equal(box[4],'contain');
    assert.ok(box[0]>=245 && Math.abs(box[0]/box[1]-box[2]/box[3])<.006,'Full uncropped evening image '+box);
  }
  if(width===1440||width===390)await page.locator('.byc-nightfall').screenshot({path:path.join(out,'evening-'+width+'.png')});
  await cards.first().focus();
  assert.equal(await cards.first().evaluate(node => document.activeElement === node), true, 'Ribbon links must accept keyboard focus');
  if (width === 1440) await page.screenshot({ path: path.join(out, 'homepage-ribbon-desktop.png'), fullPage: true, animations: 'disabled' });
  if (width === 390) await page.screenshot({ path: path.join(out, reducedMotion === 'reduce' ? 'homepage-ribbon-mobile-reduced.png' : 'homepage-ribbon-mobile.png'), fullPage: true, animations: 'disabled' });
  assert.deepEqual(errors, [], 'Homepage ribbon must not generate browser errors or failed local requests');
  await context.close();
}
let base;
async function main() {
  // Protect every tracked path, including renamed copies outside the web roots.
  if (fs.existsSync(path.resolve(__dirname, '../.git'))) {
    const retired = new Set(["3283b3835c2bf02ce13c2636dbc7d216c7284a88","5ec10de171a0e515c59b6dcac10df7369e2343b9","438b5fac12f54f0129efafe7aee07645a98b64a8"]);
    const tracked = require('node:child_process').execFileSync('git', ['ls-files','--stage','-z'], { cwd:path.resolve(__dirname, '..'), encoding:'utf8', maxBuffer:32*1024*1024 });
    const blocked = tracked.split('\0').filter(row => retired.has(row.split(' ')[1])).map(row => row.split('\t')[1]);
    assert.deepEqual(blocked, [], 'Remove retired photographs from every tracked directory');
  }
  for(const name of fs.readdirSync(root,{recursive:true})){
    if(name.endsWith('.html'))assert.ok(!fs.readFileSync(path.join(root,name),'utf8').includes('STATIC UI PREVIEW'), 'Banner returned in '+name);
  }
  await new Promise(resolveListen => server.listen(0, '127.0.0.1', resolveListen));
  base = 'http://127.0.0.1:' + server.address().port;
  const browser = await chromium.launch({ headless: true });
  try {
    await runCase(browser, 1440, 'no-preference');
    await runCase(browser, 740, 'no-preference');
    await runCase(browser, 768, 'no-preference');
    await runCase(browser, 390, 'no-preference');
    await runCase(browser, 390, 'reduce');
    console.log('Homepage ribbon export verification passed: desktop, mobile, reduced motion, 7 images and 7 local destinations.');
  } finally {
    await browser.close();
    server.close();
  }
}
main().catch(error => { console.error(error); process.exitCode = 1; server.close(); });
