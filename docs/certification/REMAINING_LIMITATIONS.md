# Remaining release limitations

- Railway production is behind the tested source; no verified backup or restoration.
- Vercel team access denied; deployment identity unknown.
- Authorized production accounts and actual campus menu photos/prices unavailable.
- Full 84-case acceptance, expanded independent QA, full security, performance and visual audit not complete.
- Android is a test APK, no physical install or stable release signing evidence.
- New automated certification gate fails closed until evidence is supplied. Do not start Phase 4.

## 2026-12-18 completion-loop update

- Isolated branch: `chatgpt/unichrist-completion-loop-20261218-v3`; no merge or production deployment was performed.
- The frontend regression run passed on revision `282383f` in Chromium, Firefox and WebKit; the exported-MVC campus experience sub-suite also passed in all three engines at 390/700/1440 widths, including reduced motion. Phase 2 MySQL 8.0/9 integration passed. The previous live-recovery run confirmed batch attendance, both students' live attendance updates, zero-score save and corrected 14.5 score appearing in the student row; it then stopped on an over-escaped decimal-point assertion regex. The regex is corrected, and the latest HTTP recovery run is queued to verify invalid-score rejection and final post-correction student isolation. Full attendance/marks E2E is not yet certified.
- The complete 84-case acceptance matrix remains open. Do not convert pending portal, device, visual, security or performance cases to PASS based only on source implementation.
- Seven optimized 120×160 WebP thumbnails are committed and used in the motion stories; the full-resolution originals are not yet committed to GitHub.
- Verified event poster artwork is unavailable. The event wheel therefore uses source-linked typographic cards, and only source-confirmed venues are shown as confirmed; all other venues are explicitly marked unconfirmed.
