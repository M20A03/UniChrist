# Flagship redesign — batch 01

Base: 25bca92ca610e94ce799c9c3676ac11a71baf2f1. Phase 1 remains OPEN; not approved for merge.

- Shared ERP shell and navigation icons across Student, Faculty, HOD and Admin; existing routes and scripts retained.
- Faculty, HOD and Admin dashboards with original data bindings, labelled sample schedule/workload, and role-specific workflow links.
- Internship preparation and dining guidance pages, with matching static HTML and shared CSS.

Verification: source review only. No .NET build or Playwright execution for this batch. Previous test reports apply to base, not this branch. Rebuild, run browser suite, verify responsive layouts, regenerate static preview and review screenshots before merge. Remaining: individual review of other public pages, Contact subpages, all remaining campus service workflows and role pages. Phase 2 on hold; no backend services, database, auth or production deployment changes.
