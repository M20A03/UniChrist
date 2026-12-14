# Concurrency repair candidate

Failure: MySQL 8 deadlock in concurrent leave submissions, certification run 49421726900 job 152123606759. Standalone pass did not invalidate the failure.

Root cause: serializable read-before-insert can acquire competing range locks; Pomelo wraps provider deadlock in InvalidOperationException, bypassing the old catch. Candidate uses per-student PK locking and READ COMMITTED, active account check inside transaction, duplicate check and atomic notification save. Bounded retry only for explicit MySQL 1205/1213, after transaction disposal; no blanket or ambiguous network retry. Printing retains its serializable storage-cap checks and uses the same exception handler. No schema change.

Regression: 2/5/10/20 concurrent identical submissions, twice each, distinct requests and separate students, persistence/notification counts, sequential retries, concurrent duplicate print. Run on both MySQL versions; independent full acceptance still required. Candidate not yet tested; do not certify.

Remaining: wider concurrency and failure injection, production authorization/backup/restore, full acceptance, performance/UI/security review. No production mutation.
