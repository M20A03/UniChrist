# Master prompt implementation — batch 01

Date: 18 December 2026  
Target: `main`  
Baseline: `977d0753e441adf946b189be317ab9882b8657cd`

## Implemented and committed

- `UniChristBackend/Views/Home/Index.cshtml`: replaced the generic homepage hero with a campus-first editorial opening, a clear programme/visit action pair, independent-project disclosure, and a direct skip-tour path. Added a six-destination editorial index while retaining the existing audience shortcuts and programme finder.
- `UniChristBackend/wwwroot/css/byc-home-experience.css`: added a scoped responsive visual system for the new homepage opening and destination index, including mobile layouts, visible keyboard focus and reduced-motion overrides.
- `UniChristBackend/wwwroot/js/byc-home-experience.js`: added keyboard/touch-operable campus scene previews, committed selection, preview restoration and image fallback. The scene selector uses existing local repository images: `campus_hero_byc.jpg`, `campus_academic_block.jpg`, and `campus_life_mosaic.jpg`.

## Commits

- `b9a699d20cfea9f8a3d2089a8a3d1f265c936100` — homepage opening.
- `7cf1253e8a00999ae62219d2d367911b33408083` — responsive homepage styles.
- `3953f271daa8c389cf66d11663f6d46f6b20d063` — scene preview interaction.

## Verification state

- GitHub owner connection has confirmed push permission and the three commits are visible on `main`.
- Four push workflows were created for the latest commit: browser/build verification, Phase 2 MySQL integration, live HTTP recovery journeys and final certification. At the time of this note they were queued or in progress; their results must be checked before reporting a pass.
- No local `.NET`, MySQL or Playwright run was performed in this session. No browser screenshots were captured or inspected. Do not describe this batch as visually or functionally certified until CI and browser review complete.
- The seven specifically named 18 December campus photographs from the redesign kit were not present in the repository image tree during this pass. Existing project images were used as temporary scene assets; replace/map them to the exact supplied originals when those files become accessible. Do not claim the seven-photo requirement is complete.
- This is one homepage implementation batch, not completion of the master prompt. Remaining work includes the helix landing story, seven-photo campus gallery/parallax, event/clubs carousel, full public route-by-route critique, authenticated teacher-to-student live record journey, staff workflows, and the 84-case acceptance/regression programme.
- Phase 2/3 release gates remain unchanged. No production data, deployment configuration, credentials, schema or production services were changed. CPMS and unrelated repositories were not accessed.

## Next action

Check the four workflow results for commit `3953f271daa8c389cf66d11663f6d46f6b20d063`. Fix any failures before starting the next homepage/gallery batch. Continue on `main` only with additive, reviewed commits and retain the release gate.


## Verification and asset follow-up — 18 December 2026
- GitHub Actions for commit `3953f271daa8c389cf66d11663f6d46f6b20d063`: browser/build workflow `50176744751` PASSED (Release build plus Chromium, Firefox and WebKit static-browser jobs); Phase 2 MySQL workflow `50176744623` PASSED (MySQL 8.0, MySQL 9 and container build); live HTTP recovery workflow `50176744808` PASSED. Final certification workflow `50176744725` was still running its Firefox static-preview step at last inspection. These are repository CI results; they do not certify the whole master prompt or production.
- Correction on the photo assets: all seven exact 18 December images are present in the user's Library and have been materialized to `/mnt/data/unichrist-redesign-assets/` for inspection. They are not yet in the GitHub repository. The connected GitHub write actions currently exposed in this session accept UTF-8 text or base64 strings but do not provide a direct local-file/binary upload bridge; no lossy thumbnails or fabricated paths have been committed. Existing repository images remain in the current hero until the original assets can be transferred safely. Seven-photo integration is still open, but the files themselves are available.
