# Phase 1 implementation handoff — 13 December 2026

## Coverage verified by Git tree comparison
- 115/115 static HTML files changed since original baseline 25bca92 (93 public and utility, 22 student preview).
- 38/38 authenticated area Razor views changed (22 Student, 7 Faculty, 4 HOD, 5 Admin).
- 22 static student preview page bodies individually rebuilt in Batch 08A/B/C.
- Remaining public pages individually rebuilt or enhanced with distinct source-linked guidance, dedicated routes and retained interactive forms. Some static/MVC detail wording differs; full parity not proven.
- Authenticated views received task-specific introductions and workflow guidance, shared responsive polish and targeted filters, preserving the existing underlying server-rendered forms and tables. Not a complete independent body rebuild of every authenticated view.

## Verification gate
Added a Chromium suite for all 115 static pages at 390 and 1440 px, full-page screenshot output, local route checks, duplicate IDs, overflow, page errors and eight targeted workflows. Added GitHub Actions workflow with separate canonical .NET 8 build. This newly authored suite is not yet executed in the current tool environment. Existing older E2E suite has old heading expectations and requires updating against new designs. Full authenticated browser journey testing with the development server remains required. Direct public live browsing/DNS and local .NET SDK unavailable. Vercel deployment success alone does not establish visual or functional quality.

## Remaining blockers
Actual CI results, all-screen visual inspection, 320–1920px authenticated responsive journeys, canonical/static parity, image reuse permission, individual factual verification of catalogue data, and user acceptance. Phase 1 implementation coverage reached; **not certified complete**. Phase 2 MySQL/backend/auth changes remain on hold. No production schema/service changes made.

## Export consistency
Exporter no longer deletes the authored student preview folder and assets; retains the credential-free static sign-in entry where present. Regenerate canonical snapshots in a controlled environment and compare before publishing.
