# Known Issues & Blockers

| ID | Category | Description | Severity | Status |
|---|---|---|---|---|
| ISS-001 | Runtime Blocker | `.NET 8.0.428` SDK (`~/.dotnet`), `Node.js v26.15.0`, `npm`, and Playwright Chromium (`1255`) are installed and verified. Only `mysql`/`mariadb` server remains uninstalled on this CachyOS host for Phase 2 DB execution. | Medium | Partially Resolved (MySQL pending Phase 2) |
| ISS-002 | Deployment Lag | `unichrist-web/public/` has been updated locally with 93 static preview pages (`0` tokens, `0` `href="#"`), while `https://unichrist.vercel.app/` awaits user-approved `git push`. | Low | Pending Push/Deploy |
| ISS-003 | Partial Backend Wiring | 8 of 12 SRS modules use `UniChristDemoStore` (`localStorage`) in Phase 1; server-rendered EF Core KPIs on Faculty/HOD/Admin dashboards show `0` in offline preview without a seeded MySQL 8.0 database (Phase 2 scope). | Medium | Expected (Phase 1 Scope) |
| ISS-004 | Visual QA | Captured 20 full-page desktop & mobile (`390px`) screenshots in `tests/screenshots/catalogue/` (`VISUAL_QA_CATALOGUE.md`), inspected key captures, and received Independent Critic `PASS WITH NOTED LIMITATIONS`. | Medium | **Resolved** |
| ISS-005 | Schema Count Conflict | `Assessment-1_Synopsis_SRS_UniChrist.pdf` lists 18 core tables; `DBMS_CIA1_DatabaseDesign_Team12_UniChrist.pdf` lists 34 tables; `UniChristDbContext` currently has 20 `DbSet`s. Needs reconciliation in Phase 2. | Low | Documented |


## ChatGPT flagship branch — batch 01
- Phase 1 remains open; Phase 2 on hold. Shared ERP shell, Faculty/HOD/Admin dashboards, internship and dining pages implemented on separate branch. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_01.md.
- Runtime verification, remaining page-specific redesigns, and user visual approval pending. Earlier PASS reports apply to base only.


## ChatGPT flagship branch — batches 02/03
- Phase 1 remains open; homepage and six distinct Contact views implemented with verified official source references, source-linked media and four-part loop rule. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_02.md and CHATGPT_FLAGSHIP_BATCH_03.md.
- Static source checks passed; actual build/browser/screenshot verification and full remaining-page, feature and content audit pending. Existing prototype records must not be represented as official. No Phase 2; no merge.


## Flagship critic — 13 December 2026
- Batches 04/05 added explicit demo news/event disclosures, verified About/BYC experiences and programme source guidance; exported programme notices synchronized. 13 JS logic checks passed with controlled mock DOM. See docs/frontend/CHATGPT_FLAGSHIP_CRITIC_2026-12-13.md.
- Phase 1 remains open. Full content verification, dedicated page/feature review and live build/browser visual verification are still pending. Do not certify or merge; no Phase 2.


## Main delivery — media and student refinement
- Batch 06 replaced conceptual homepage hero with source-matched campus photo and redesigned Campus Life, Infrastructure, Gallery and Library. Batch 07 refines all 22 static student pages via shared page-specific enhancement. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_06.md and docs/frontend/CHATGPT_FLAGSHIP_BATCH_07.md.
- Seven misleading notebook photos identified, three existing real campus photos matched to sources (reuse permission pending). Remaining reference audit, individual page bodies, authenticated MVC parity and browser QA remain open. Phase 2 on hold.


## Phase 1 implementation handoff
- All 115 static page files and 38 authenticated area views modified against baseline. 22 student preview bodies individually rebuilt; authenticated pages enhanced while preserving existing workflows.
- Added reproducible static Chromium verification and canonical build CI; results not yet available. See docs/frontend/PHASE1_IMPLEMENTATION_HANDOFF.md.
- Phase 1 remains open pending actual browser/build evidence, visual acceptance, and remaining content/asset checks. Phase 2 on hold. Do not claim all buttons or routes verified without successful tests.


## Phase 2/3 recovery — 15 December 2026
- User approved Phase 2/3 and requested delivery to main using the four-part engineering loop. The earlier Phase 1-only restriction is superseded for this approved scope.
- Recovery CI on MySQL 8/9, Docker and Chromium/Firefox/WebKit passed (runs 49416409071, 49416408854, 49416554668); historical manual report remains 50 pass, 16 fail, 18 pending until retest.
- Added live HTTP/browser recovery workflow. Await its result before certification. Railway backup check found no backups; current plan does not support manual volume backups. Production account credentials, actual menu content, direct record verification and final visual assessment remain external verification gates. No destructive database operation permitted.


## Certification checkpoint — 15 December 2026
Main recovery merged; Android SDK correction passed. Web/backend post-merge CI and Android test APK are green on their respective commits. See `docs/certification/FINAL_RELEASE_CERTIFICATE.md` and original acceptance matrix. Full release remains BLOCKED: production revision, backup/restore, authorized accounts, verified campus content, and complete acceptance/security/UI/performance evidence. Final certification workflow reuses all four CI suites and fails closed on incomplete independent evidence. Do not start Phase 4 or represent a test APK as a production distribution.


## Master prompt implementation — 18 December 2026
- Direct-main execution began with the M20A03 owner connection after confirming `push: true`. Batch 01 replaces the public homepage opening with a campus-first editorial hero, three local scene previews, a six-destination index, responsive styles and reduced-motion support. Existing audience shortcuts and programme finder are retained.
- Commits: `b9a699d` (homepage), `7cf1253` (styles), `3953f27` (scene interaction). Detailed record: `docs/frontend/CHATGPT_MASTER_PROMPT_BATCH_01.md`.
- GitHub push workflows for browser/build, Phase 2 MySQL, live HTTP recovery and final certification were queued/in progress at checkpoint; no local build, MySQL, Playwright or screenshot review was performed in this session. Recheck workflow outcomes before asserting test success.
- The seven named 18 December redesign-kit photographs were not found in the repository image tree during this pass; temporary scene selector uses existing repository images. Seven-photo requirement remains open. Remaining master-prompt scope includes helix, gallery parallax, event carousel, public route audit, live teacher/student synchronization and full acceptance testing. No release gate was relaxed; no production data/configuration changed.


## Verification and asset follow-up — 18 December 2026
- GitHub Actions for commit `3953f271daa8c389cf66d11663f6d46f6b20d063`: browser/build workflow `50176744751` PASSED (Release build plus Chromium, Firefox and WebKit static-browser jobs); Phase 2 MySQL workflow `50176744623` PASSED (MySQL 8.0, MySQL 9 and container build); live HTTP recovery workflow `50176744808` PASSED. Final certification workflow `50176744725` was still running its Firefox static-preview step at last inspection. These are repository CI results; they do not certify the whole master prompt or production.
- Correction on the photo assets: all seven exact 18 December images are present in the user's Library and have been materialized to `/mnt/data/unichrist-redesign-assets/` for inspection. They are not yet in the GitHub repository. The connected GitHub write actions currently exposed in this session accept UTF-8 text or base64 strings but do not provide a direct local-file/binary upload bridge; no lossy thumbnails or fabricated paths have been committed. Existing repository images remain in the current hero until the original assets can be transferred safely. Seven-photo integration is still open, but the files themselves are available.


## Continuation checkpoint — 18 December 2026, 04:45 IST

### Main-branch changes
- Direct commits are being made to `main` using the M20A03 GitHub connection, with expected-head checks. No CPMS or unrelated repository was opened or changed.
- Homepage: added a seven-scene 3D photo ribbon immediately after the opening/facts area; removed unverified homepage fact counters; retained the six-link public destination index and the audience shortcuts. Cards have descriptive alt text, local routes, 120×160 intrinsic WebP dimensions, mobile horizontal scroll, keyboard focus and reduced-motion behaviour. The ribbon is a compact 3D arc/reveal, not yet the full sliced HelixRibbonHero reference.
- Seven exact 18 December source photographs were found in the user's Library and inspected. Seven 120×160 WebP preview variants are now committed under `UniChristBackend/wwwroot/images/campus-redesign/`, with a README mapping each scene. The original 960×1280 source files remain unchanged in the user's Library. Do not use the small variants as full-screen parallax backgrounds; full-resolution repository variants remain outstanding.
- Student academic sync: added `GET /student/academic/records` (student-role protected), an authoritative snapshot with full-history attendance totals and recent record lists, and event-triggered updates to the student dashboard, attendance and marks pages. The existing `ACADEMIC` notification events in `Phase3Events` are used; the existing live feed checks every 4 seconds on these pages and dispatches a targeted refresh. Hidden-tab pause, stale-request queueing, bounded retry and status feedback are included. The DOM uses stable record IDs and does not reload the page.
- Static-preview parity: `scripts/export_static_preview.py` copies the new CSS/JS/images and exports canonical MVC pages. The live-recovery workflow now runs this existing exporter against the isolated HTTP app and executes `tests/verify_homepage_ribbon.js` against the generated preview. This workflow is pending; the committed `unichrist-web/public` snapshot has not yet been regenerated/committed.

### Verification state
- On commit `0dd0af84e6aac075587643182c9d52a33cc7d822`, the Release/browser-build, Phase 2 MySQL integration and real HTTP recovery workflow groups passed. These validate the snapshot service/controller build against the existing suite, not the later DOM event refresh end-to-end.
- JavaScript syntax checks passed locally for the academic live-update code, phase3 feed code and ribbon observer snippet. No full local ASP.NET/MySQL browser session was available.
- The later view/CSS/JS/ribbon changes and new export test are awaiting GitHub Actions. Do not claim the entire master prompt, all 84 acceptance cases, the 2-browser live update, all routes, production or physical-device checks are complete until their evidence is reviewed.

### Remaining work
1. Review the pending export/ribbon CI results and fix failures before starting another route group.
2. Run the exported preview and keep the committed static snapshot in sync through the existing exporter, not hand-edited HTML.
3. Complete the actual two-independent-session teacher-to-student attendance and marks acceptance test, including unauthorized student isolation and the open-page update latency.
4. Replace the per-student faculty attendance forms with an efficient accessible register and explicit save scope; then continue teacher, HOD, administrator and campus-service journeys.
5. Implement the remaining public pages, the full ZoomParallax gallery using suitable high-resolution assets, and the Events/Clubs 3D carousel with verified event data.
6. Integrate full-resolution campus photos into large surfaces; the committed 120×160 variants are thumbnail-only.
7. Re-run the 84-case matrix, full browser/device/responsive checks, and certification gates. No production deployment or release certification is claimed.

## 18 December 2026 · Main branch recovery

The three mislabeled notebook photos were removed in 4e1d3b6 and the corresponding tracked paths were removed from all nine other branch tips. The homepage now uses reviewed 960 × 1280 originals. The homepage test checks for the retired Git object IDs throughout the index. Prior Git history and old deployment snapshots have not been rewritten or purged.

Main includes the seven-scene ribbon, campus zoom story, gallery dialog, event and club wheels, mobile and reduced-motion modes, and enrolled-student timetable. [Isolated HTTP test](https://github.com/M20A03/UniChrist/actions/runs/50197050916) at dd2b108 passed the 17/20 to 16/20 correction with the open dashboard in 3,981 ms and checked zero, 14.5/20 and clearing scores. See [browser run](https://github.com/M20A03/UniChrist/actions/runs/50197051166). Newer study filters, estimates and resource access checks require a fresh run.

Vercel served the corrected photos after 4e1d3b6. Subsequent build attempts reached the Vercel build limit. Recheck deployment parity before crediting the later work as live. Remaining work includes full staff and service workflows, unverified content, independent 84-case evidence, backup and restore, security, physical devices and deployment certification. Keep the release gate closed.

## 18 December 2026 · Preview update

The earlier Vercel limit cleared for ebc23b5. The public preview remains separate from production ERP. A passing build did not catch captions clipped within thumbnails or the gallery scrolling off too early. Check element bounds as well as page width. Preserve the original release requirements, including independent verification, restoration exercise, production revision alignment and physical devices. Historic Git objects and past deployments may still contain removed images.

The Vercel build limit recurred for 5d89699. Recheck actual host revisions separately. Faculty reviews show at most 100 recent requests. Pending totals describe visible history only. The separate HOD analytics page requires reloading to see new records.

Private notices require the additive phase3_class_notices table. The audience follows the same section and department rules as the class register. The board displays 100 recent notices. T24 and T31 need new evidence. Authenticated journeys cannot run on the static Vercel preview.

The 0790ea6 final gate rejected missing isolated and production evidence for the same revision, independent manual verification and backup checks. Railway was last observed on 7e72b833d. Keep the original 84 cases. Future-time lookup does not establish behaviour during a real clock rollover.

The cafeteria cart stays editable while order history updates. The server rechecks stock at checkout. A new availability window, physical phone tests, full visual sign-off and authoritative content review still require separate evidence.

## 18 December · Acceptance evidence

[The certification check on e9f6fb6](https://github.com/M20A03/UniChrist/actions/runs/50322585402) correctly refused release. Same-revision isolated and production case evidence, independent manual and security review, and production database verification are still missing. The expanded route test cannot substitute for these. Historical Git revisions and older deployments may retain removed images. Do not redistribute them in evidence.

Narrow academic tables need a separate assistive technology review. Screen widths and keyboard assertions cover only part of accessibility. Keep physical iPhone, field performance and final manual checks open.

## 18 December · Production hold

Railway production reports no MySQL backups or point-in-time recovery. A manual volume backup was refused on the current plan. The owner directed that production backend deployment stay on hold until a backup is available. Do not redeploy the backend or modify production data. Verify the tested export and Vercel independently.
The technical banner on the selector existed outside the generated routes. Check the entire export for recurrence. The project disclosure and preview boundary remain intentional.
The 23:00–23:59 IST parking issue affects both student and staff lookups on older builds. The production hold still applies.
