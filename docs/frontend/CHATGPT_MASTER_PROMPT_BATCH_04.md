# ChatGPT Master Prompt — completion loop batch 04

**Date:** 18 December 2026  
**Branch:** `chatgpt/unichrist-completion-loop-20261218-v3`  
**Latest source/test commit:** `859e130dacb975816955be902fb8e03fc5d405ac`  
**State:** Implementation committed; final isolated HTTP recovery still pending. No merge or deployment.

## Scope implemented

1. **Homepage helix ribbon**
   - Seven supplied campus scenes mapped to the campus narrative.
   - Four decorative image slices per scene (28 total) with scroll-linked 3D movement.
   - Semantic source images retained; mobile and reduced-motion fallbacks restore the static layout.
2. **Campus gallery zoom-parallax**
   - Seven campus-photo layers with the supplied depth sequence.
   - Desktop scroll progress, mobile grid fallback and reduced-motion reset.
   - Seven small images eager-load together to avoid incomplete WebKit layer stacks.
3. **Events 3D wheel**
   - Reuses the 13 source-linked event records; no invented posters or banking/video content.
   - Search and schedule filters share the same filtered records.
   - Scoped keyboard controls, mobile/tablet horizontal snap and local pointer tilt.
   - Confirmed venues are displayed only when present in source metadata; other events disclose that the venue is unconfirmed.
4. **Phase 3 academic live-feed reliability**
   - A first empty feed now establishes a baseline without discarding the first later academic notification.
   - The first feed already containing academic events refreshes the authoritative snapshot once.
5. **End-to-end regression coverage**
   - Added three-engine campus experience checks at mobile, tablet and desktop widths.
   - Added a two-independent-student + faculty HTTP journey for batch attendance, student isolation, zero marks, score correction and above-maximum rejection.
   - Recovery workflow exports the canonical MVC preview from the actual isolated Kestrel port and uploads screenshots, JSON results and the static preview as a workflow artifact. It does not push to `main`.

## Verification evidence

- [Frontend browser/build workflow — passed on revision 282383f](https://github.com/M20A03/UniChrist/actions/runs/50187988730): Chromium, Firefox and WebKit static/browser regression; Phase 3 first-empty-feed regression; canonical build.
- [Campus experience sub-suite — passed in Chromium, Firefox and WebKit](https://github.com/M20A03/UniChrist/actions/runs/50187988747): 390/700/1440 widths, seven image layers, four slices per helix photo, venue disclosure, mobile/tablet swipe and reduced-motion checks. The overall workflow later stopped in the separate HTTP test on an over-escaped decimal-point regex after the student row already contained the corrected `14.5` value; the regex is fixed for the rerun.
- [Phase 2 MySQL integration — passed on revision a397c1f](https://github.com/M20A03/UniChrist/actions/runs/50186149225): MySQL 8.0 and 9 integration plus container build.
- [Latest live HTTP recovery workflow — pending](https://github.com/M20A03/UniChrist/actions/runs/50186848628): this is the required evidence for the new MVC export, 3-browser motion tests and faculty-to-student HTTP journey. Do not mark those cases PASS until it completes.
- [GitHub Actions overview](https://github.com/M20A03/UniChrist/actions).

## Remaining limitations

- The 84-case acceptance matrix is not complete; only evidence-supported rows may be updated.
- The repository currently contains 120×160 thumbnail derivatives, not the full-resolution originals.
- Verified event poster artwork is unavailable, so the carousel uses source-linked typographic cards.
- Production Vercel/Railway deployment, production accounts, full security/performance audit and physical-device verification remain blocked.
- No merge to `main`, production push or final certification was performed.
