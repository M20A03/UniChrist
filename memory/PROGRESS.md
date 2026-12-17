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
