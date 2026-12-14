# Database — blocked

[Isolated MySQL 8/9](https://github.com/M20A03/UniChrist/actions/runs/49419745285) passed additive DDL and exercised EF persistence, concurrency and ownership. Production revision observed was 7e72b833d0e3534ab4ab13d0798dc98cca577170. No production table dump, procedure/trigger/view/cursor checks, verified backup or restoration evidence. No production mutation performed. Manual Railway volume backups previously unavailable on plan. Obtain a protected authorized logical backup and verify isolated restoration before risky migration.
