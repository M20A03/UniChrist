---
trigger: always_on
---

# UniChrist — Testing & Verification Protocol

- **No `file://` Testing**: Always test against an active HTTP endpoint (`http://127.0.0.1:5000` or configured `BASE_URL`).
- **Required Checks**:
  - Static audit of all Razor views (`0` `href="#"` dead links).
  - `dotnet build` and `dotnet test` when `.NET 8 SDK` is available.
  - Playwright E2E (`tests/verify_unichrist_e2e.js`) across `320px`, `360px`, `390px`, `768px`, `1024px`, `1280px`, `1440px`, and `1920px`.
- **Honest Reporting**: Never fabricate test results, build outputs, or screenshots. If a runtime (`dotnet`, `mysql`, `node`) is missing on the host, explicitly report `PENDING_EXECUTION`.
