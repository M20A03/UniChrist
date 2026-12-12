---
trigger: always_on
---

# UniChrist — Institutional Frontend Standards

- **Design System**: Primary Navy `#0B2343`, Academic Blue `#164B82`, Heritage Gold `#C5A059`, Warm Ivory `#F6F5F1`, White `#FFFFFF`, Primary Text `#182230`, Secondary Text `#475569`, Border `#E2E8F0`.
- **Typography**: `Source Serif 4` for editorial/institutional headings; `Inter` for UI, forms, tables, and dashboards.
- **Anti-Vibe-Coding**: No neon glows, excessive gradients, glassmorphism, emoji spam, AI buzzwords, or fake live indicators.
- **Component & Accessibility Standards**:
  - Target WCAG 2.2 AA (`:focus-visible`, form labels, Escape-to-close modals/drawers, `prefers-reduced-motion`).
  - Zero `href="#"` dead links; every visible button must perform a real action.
  - Clearly label demonstration data (`DEMONSTRATION DATA` / `SAMPLE — NOT VALID`) and never claim mock submissions are persisted to MySQL.
  - Use `UniChristDemoStore` (`wwwroot/js/unichrist-store.js`) as the single centralized frontend demo state adapter.
