# UniChrist 2.0 — Phase 1 Frontend Test Report

> [!IMPORTANT]
> **Runtime Disclosure**: On the current CachyOS Linux host, `dotnet`, `node`, and `mysql` are not installed. Static verification ran via Python 3.14.10; `dotnet build` and Playwright browser execution (`tests/verify_unichrist_e2e.js`) are marked **PENDING_EXECUTION** until run on a host with `.NET 8 SDK` and `Node.js + Playwright`.

## 1. Static Checks Executed
- **Razor View Count**: 58 `.cshtml` files verified in `UniChristBackend/`.
- **Dead Link Audit (`href="#"`)**: **0** occurrences across all Razor `.cshtml` files.
- **Hardcoded `localhost` in C#**: **0** occurrences across all `.cs` files.
- **Responsive CSS Coverage**: Breakpoints configured for `<= 960px` and `<= 640px` in `unichrist-ui.css` and `responsive-portal.css` covering `320px`, `360px`, `390px`, `768px`, `1024px`, `1280px`, `1440px`, `1920px`.

## 2. Browser E2E Verification Script (`tests/verify_unichrist_e2e.js`)
Updated to verify:
- All public routes (`/`, `/about`, `/academics`, `/academics/programme/BCA`, `/admissions`, `/research`, `/campus-life`, `/placements`, `/news`, `/news/details/1`, `/contact`, `/search?q=BCA`, `/Home/Privacy`, `/Account/Login`).
- Unauthenticated RBAC redirects on `/student/dashboard`, `/faculty/dashboard`, `/hod/dashboard`, `/admin/dashboard`.
- Zero `href="#"` links and zero horizontal overflow across `320px`, `360px`, `390px`, `768px`, `1024px`, `1280px`, `1440px`, `1920px`.
- **Execution Status**: `PENDING_EXECUTION` (requires `dotnet run --project UniChristBackend` + `node tests/verify_unichrist_e2e.js`).
