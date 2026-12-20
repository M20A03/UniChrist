# Project Progress Tracker

- **Current Development Phase**: **Phase 1 — Flagship Page-by-Page Reengineering Complete (Awaiting User Visual Acceptance; Phase 2 Not Started)**.
- **Latest Verified Commit**: `c413fca` (local Phase 1 dedicated-page reengineering & Visual QA catalogue ready for user review/commit).
- **Build Status**: **PASSED** (`dotnet build UniChristBackend/UniChristBackend.csproj` — `0` errors).
- **Test Status**:
  - Static Preview Export (`scripts/export_static_preview.py`): **PASSED** (**93** canonical MVC public pages + `wwwroot/{css,js,images}`, `0` `href="#"`, `0` `__RequestVerificationToken`).
  - Playwright E2E (`BASE_URL=http://127.0.0.1:5000 npm test`): **PASSED** (`62 public routes, 2 404s, 6 Mega Menus + Escape, Programme Finder, Search ?q=BCA, 4 RBAC redirects, cross-role isolation, Student/Faculty/HOD/Admin E2E workflows, 8 viewports, 0 console errors, 20 full-page catalogue screenshots saved.`).
  - Independent Critic (`ef80ec79`): **PASS WITH NOTED LIMITATIONS** (offline EF Core KPIs show `0` on Faculty/HOD/Admin dashboards without seeded MySQL; live Vercel updates after user-approved push).
- **Next Phase**: Await user visual inspection and explicit Phase 1 approval before starting **Phase 2 (MySQL Database & Full Backend Persistence)**.


## ChatGPT flagship branch — batch 01
- Phase 1 remains open; Phase 2 on hold. Shared ERP shell, Faculty/HOD/Admin dashboards, internship and dining pages implemented on separate branch. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_01.md.
- Runtime verification, remaining page-specific redesigns, and user visual approval pending. Earlier PASS reports apply to base only.


## ChatGPT flagship branch — batches 02/03
- Phase 1 remains open; homepage and six distinct Contact views implemented with verified official source references, source-linked media and four-part loop rule. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_02.md and CHATGPT_FLAGSHIP_BATCH_03.md.
- Static source checks passed; actual build/browser/screenshot verification and full remaining-page, feature and content audit pending. Existing prototype records must not be represented as official. No Phase 2; no merge.


## Flagship critic — 13 December 2026
- Batches 04/05 added explicit demo news/event disclosures, verified About/BYC experiences and programme source guidance; exported programme notices synchronized. 13 JS logic checks passed with controlled mock DOM. See docs/frontend/CHATGPT_FLAGSHIP_CRITIC_2026-12-13.md.
- Phase 1 remains open. Full content verification, dedicated page/feature review and live build/browser visual verification are still pending. Do not certify or merge; no Phase 2.


## Student preview delivery
- 22 dedicated static student pages added for Vercel, separate from authenticated MVC. Legacy hash compatibility added; login preview replaced with credential-free entry. Phase 1 open; runtime visual QA pending. See docs/frontend/CHATGPT_STUDENT_PREVIEW.md.


## Main delivery — media and student refinement
- Batch 06 replaced conceptual homepage hero with source-matched campus photo and redesigned Campus Life, Infrastructure, Gallery and Library. Batch 07 refines all 22 static student pages via shared page-specific enhancement. See docs/frontend/CHATGPT_FLAGSHIP_BATCH_06.md and docs/frontend/CHATGPT_FLAGSHIP_BATCH_07.md.
- Seven misleading notebook photos identified, three existing real campus photos matched to sources (reuse permission pending). Remaining reference audit, individual page bodies, authenticated MVC parity and browser QA remain open. Phase 2 on hold.


## Batch 08 — individual student preview rebuild
- 22/22 static student preview page bodies rebuilt on main across 08A/B/C. Dedicated charts, schedules, forms, original illustrated products, catalogue layouts, service workflows, schematic map and dimensional motion effects. Existing control IDs preserved; browser QA and authenticated MVC parity still pending. No backend/database changes. Remaining public routes still require individual redesign and source review.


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

## 18 December 2026 · Follow-up evidence

At ebc23b5 the [isolated test](https://github.com/M20A03/UniChrist/actions/runs/50197990811) measured 3,972 ms from attendance correction to the open dashboard and 3,892 ms for the first record. The test checked mark validation and readback, course and term filters, planning estimates, timetable, map, resource withdrawal, private grievance history, PDF validation, refusal of another student's download, a live staff quote, student acceptance, completed job, document removal and sign-in persistence. This is lab evidence. The gallery follow-up adds bounds checks for all seven captions and a sticky-position assertion.

The faculty leave queue now uses a role-scoped Razor partial and preserves unchanged forms on refresh. Student history reconciles new requests and decisions independently of the draft. Tests cover the Yellow decision, the untouched second draft and simultaneous faculty and HOD decisions.

The [8070e60 HTTP run](https://github.com/M20A03/UniChrist/actions/runs/50198910423) passed. Yellow leave reached the filtered queue in 1,880 ms and rejection reached the open student history in 2,388 ms. Racing reviewers produced one matching decision and note. The new private board covers T24 and T31 at /student/announcements and /faculty/announcements. Retain T28 and T32–T33 for independent assessment alongside the class register and academic sync journeys.

At 0790ea6 a class message reached an open student board in 4,418 ms in the isolated MySQL browser run. Chromium, Firefox, WebKit, server builds, MySQL and Vercel succeeded. Student grievance responses now project status transitions without internal audit comments. The availability test uses a future timetable lookup to verify the end of an override.

Dining now refreshes only the assigned queue and the student's own order list. Anti-forgery token rotation alone does not replace a focused action. The test suite records elapsed time and UTC for each completed journey. Evidence for live status, availability and service conflicts belongs in the matching Actions run.

## 18 December 2026 · Private route coverage

At e9f6fb6 the isolated HTTP run completed 33 recorded milestones, including private appointments, staff processing, retry-safe dining, limited capacity and reconnect. [Time-stamped test evidence](https://github.com/M20A03/UniChrist/actions/runs/50322585403) uses synthetic accounts. The public build, three browser engines and MySQL 8.0 and 9 also passed. The next run adds invalid credentials, guest boundaries and 55 authenticated pages at five widths.

### Mobile academic records

Earlier synthetic screenshots showed the activity panel pushing the task below the first screen and register inputs beyond the right edge. Narrow academic screens now group the input and student, and the activity panel on detail pages starts collapsed. The dashboard retains its overview. A keyboard and input geometry check now accompanies the actual register edits.

## 18 December · Homepage photography and backend readiness

Removed the technical banner at export while keeping the project disclosure and sign-in boundary. Full 960 × 1280 images now replace 120 × 160 ribbon thumbnails. The seven cards rotate into two rows on desktop, with a swipe gallery on mobile. The evening section and hero retain the supplied portrait framing. The backend now checks for the required schema even if DDL is disabled. The new missing-table test runs only against the named disposable CI database.

The first export check exposed a legacy banner on the separately authored login selector. Removed that line while retaining the credential-free selector. The first cross-browser run exposed a 768px collision in the final ribbon row. The outer frame now reserves enough room for four tablet cards with explicit tests on each side of the 740px breakpoint.
At 23:14 IST the HTTP suite found the parking date window jumped one day early. Separated the next available hour from the IST calendar bounds. Added tests before, during and after the final hour at year-end.


## Library OPAC & Circulation Upgrade — 20 December 2026
- **Backend Circulation & Discovery**: Extended `CampusWorkflowService` with `CancelLibraryAsync` (`PENDING -> CANCELLED` + atomic `AvailableCopies++`) and `RenewLibraryAsync` (+7 days up to 28-day cap, non-overdue check); added `/student/library/cancel` & `/student/library/renew` endpoints in `Areas/Student/Controllers/Phase2Controller.cs`; upgraded `StudentControllers.Library` and `LibraryApiController.GetBooks` with subject category and availability filtering (`all`, `available`, `checkedout`).
- **Frontend (Harvard HOLLIS / Stanford SearchWorks Pattern)**: Rebuilt `UniChristBackend/Areas/Student/Views/Campus/Library.cshtml` and `unichrist-web/public/preview/student/library.html` with `wwwroot/css/library-opac.css` and `wwwroot/js/library-opac.js` (faceted search, 4 accessible tabs, Bibliographic MARC Record Inspector modal with `Escape` & APA citation copy, Personal Reading List, Study Space Reservations, and Digital E-Resources).
- **Verified**: `dotnet test --filter LibraryWorkflowTests` (`2/2` passed), `node tests/verify_library_opac.js` (`PASS` across `1440px` & `390px`, `0` console errors, `0` overflow), and desktop/mobile screenshots inspected.


## Roadmap Alignment & Deployment Checkpoint — 20 December 2026
- Recorded full 8-phase roadmap and 5-step pre-Phase 4 verification gate in `docs/ROADMAP.md`.
- **Verified Live Deployments (`c1025d7`)**:
  - **Vercel**: `https://unichrist.vercel.app/` (`dpl_BXw9zAETynAfNw6XTRkvZJbY4WvD`, `READY`, `HTTP/2 200` including `/preview/student/library`).
  - **Railway**: `UniChrist-Backend` (`https://unichrist-backend-production.up.railway.app/`, `Online`, `HTTP/2 200`) + `MySQL` (`Online`).
  - **GitHub CI**: All code, MySQL 8/9, Docker, Android APK, and cross-browser Playwright jobs green on `c1025d7`; `final-certification` `gate` job remains fail-closed pending `docs/certification/certification.json` 84-case production evidence & sign-off.
- **Pre-Phase 4 Gate**: Phase 4 remains held until the 5 pre-Phase 4 verification tasks (accounts, RBAC, MySQL service E2E, live Railway/Vercel check, and 84-case matrix) are completed.


## A2A Portal Flagship Upgrade — 20 December 2026
- **A2A Agents**: `uiux-director` (`8c9a2b12`, specification), implementation across `portal-flagship.css` + `portal-filter.js` + 4 layouts + 10 Razor views, and `independent-critic` (`e5e50c89`, **PASS**).
- **Upgraded Views**: `Student/Phase2/{Medical,Catalogue,LostFound}.cshtml`, `Faculty/Dashboard/Requests.cshtml` + `_LeaveQueue.cshtml`, `Faculty/Academic/Resources.cshtml`, `HOD/Dashboard/{Analytics,Index}.cshtml`, `Admin/Phase2/Index.cshtml`, `Admin/Dashboard/Users.cshtml`, `Admin/Setup/Index.cshtml`.
- **Verified**: `dotnet build` (`0` errors, `0` warnings), `LibraryWorkflowTests` (`2/2` passed), `independent-critic` (`PASS`: `0` `href="#"`, 100% `<label for>` bindings, all Phase 2/3 form actions, `@Html.AntiForgeryToken()`, and `#review-*` JS hooks preserved).
