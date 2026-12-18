# CSS3 cheat-sheet coverage — modern equivalents

The five-page CSS reference was reviewed and mapped to the current Razor/CSS implementation. The reference includes legacy and vendor-specific properties; only modern, supported equivalents are used. Deprecated properties are not copied just because they appear in the sheet.

| Reference page | Property families | Current implementation |
|---|---|---|
| 1 — backgrounds, borders, box model, fonts and text | Background images/gradients, colour, border, radius, shadow, margin/padding, dimensions, typography, overflow and visibility | `byc-home-experience.css`, `campus-media.css`, `campus-events.css`, `public-site.css` |
| 2 — text and layout | Alignment, spacing, wrapping, lists, tables, flexbox, CSS Grid, gaps and responsive composition | `campus-events.css` event panel/wheel and filters; `campus-media.css` gallery; existing public-site layouts |
| 3 — positioning and motion | Sticky/absolute positioning, stacking, opacity, 2D/3D transforms, perspective, preserve-3d, backface visibility and transitions | `byc-home-experience.css/js` four-slice helix; `campus-media.css` + `campus-zoom-parallax.js`; `campus-events.css/js` 3D event wheel |
| 4 — UI controls and paged media | Cursor, outlines, focus states, resize behavior, control styling and print behavior | Existing form/control styles; visible `:focus-visible` treatment; reduced-motion overrides |
| 5 — selectors and units | Attribute selectors, pseudo-classes, pseudo-elements, media queries, CSS variables, relative/viewport units and angle/time units | `[data-*]`, `:focus-visible`, `:disabled`, `:hover`, `:nth-child`, `clamp()`, `rem`, `vw`, `vh`, `svh`, `deg`, `ms`, custom properties and responsive breakpoints |

## Applied animation references

- **HelixRibbonHero:** seven supplied campus scenes, four decorative slices per photo, scroll-linked 3D placement, native mobile snap, no autoplay and a static reduced-motion fallback.
- **Zoom parallax:** seven campus-photo layers with depth values, scroll-progress transforms on desktop, static responsive grid on mobile and no wheel/touch hijacking.
- **3D card carousel:** event records replace the reference's banking/video content. The active event panel exposes title, date, source-confirmed venue or an explicit unconfirmed label, organiser/campus context and a real event link. Search and schedule filters operate on the same source list; keyboard navigation is scoped to the carousel; mobile uses native horizontal snapping.

## Asset fidelity

The repository currently uses the seven optimized 120×160 WebP derivatives for the helix and gallery story. The full-resolution originals are not yet committed to the repository; do not describe the thumbnails as full-resolution campus photography. The event wheel uses source-linked typographic cards because verified event poster artwork is not available. Only event venues present in source metadata are shown as confirmed.

## Deliberate exclusions

- No deprecated `marquee`, legacy flexbox alignment properties, old proprietary rotation properties or obsolete browser-only layout hacks.
- No global wheel/touch interception, forced page-wide smooth scrolling, autoplay, fake event posters or fabricated venue details.
- Decorative motion is disabled or reset for `prefers-reduced-motion: reduce`; meaningful content remains available without motion.

## Verification

- `tests/verify_campus_experiences.js` exercises the seven-photo story, four slices per scene, mobile/tablet/desktop event interaction, gallery image loading, venue disclosure and reduced-motion behavior.
- `tests/verify_phase3_live.js` verifies the empty-feed baseline and the first later academic notification across the browser matrix.
- `tests/verify_recovery_http.js` exercises synthetic faculty/student sessions, attendance, score correction and student isolation against disposable MySQL.
- The isolated live-recovery run is the authority for the exported MVC pages; a pending/queued run is not a pass. Production deployment and the complete 84-case acceptance remain separate gates.
