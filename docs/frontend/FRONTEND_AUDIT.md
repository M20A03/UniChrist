# UniChrist Phase 1 — Frontend Audit & Canonicalization
- **Canonical Frontend**: ASP.NET Core MVC Razor Views (`UniChristBackend/Views/` & `UniChristBackend/Areas/*/Views/`).
- **Vercel Static Site (`unichrist-web/public/index.html`)**: Currently deployed to `https://unichrist.vercel.app/` via `vercel.json` / `unichrist-web/vercel.json`. Identified as a legacy static snapshot; not independently modified during MVC development.
- **Resolved Issues**:
  1. Removed 22 one-off Python HTML patch scripts (`unichrist-web/*.py`) and duplicate root `index.html`.
  2. Eliminated all `href="#"` dead links across 63 Razor `.cshtml` files (0 remaining).
  3. Removed public role-switching buttons from `_PublicLayout.cshtml`; replaced with single `Portal Sign In` (`/Account/Login`).
  4. Added collapsible mobile drawer (`ucPortalSidebar`, `ucSidebarToggle`, `ucDrawerBackdrop`) to Student, Faculty, HOD, and Admin layouts so sidebars do not stack above content on 320px–960px screens.
  5. Added centralized `UniChristDemoStore` (`wwwroot/js/unichrist-store.js`) so Student, Faculty, HOD, and Admin frontend previews share consistent fictional state.
