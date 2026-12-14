# UniChrist Railway staging deployment

Status: repository configuration prepared; cloud resources not yet provisioned. Keep Vercel as public static preview until staging validation passes.

## Railway service settings (new projects use dashboard settings)
1. Create a staging project; add a MySQL service named **MySQL** (MySQL 8.0). Keep database private, with a persistent volume.
2. Add GitHub service from M20A03/UniChrist, main branch. Root directory: /UniChristBackend. Dockerfile auto-detected. Do not override the Docker ENTRYPOINT. Railway injects PORT; the container fallback is 8080.
3. Under Deploy, set healthcheck path /health/ready and timeout 180 seconds. /health/live checks only application availability. /health/ready checks access to users and leave_requests tables, not all business workflows. Existing railway.toml is retained for legacy services; new services should use dashboard settings because config-as-code is being retired.
4. Set variables on backend (not Vercel):
```
ASPNETCORE_ENVIRONMENT=Production
MYSQL_URL=${{MySQL.MYSQL_URL}}
Hosting__EdgeTerminatesTls=true
Database__InitializeEmpty=true
DataProtection__KeyPath=/data/keys
```
Use the exact MySQL service name in the variable reference. MYSQL_URL must be the private URL. The provider requires TLS; production should use a restricted account and verified server identity where available. Never commit credentials. Attach a backend persistent volume at /data for data-protection keys; restrict access to that volume.
5. Database__InitializeEmpty is for a fresh staging database only, with one backend replica. It creates EF tables but does not seed personal data or demo accounts, and does not migrate an existing database. After the initial healthy deploy, remove/set false. For an existing database, back it up and apply reviewed additive migrations (including Database/phase2/001_leave_requests.sql), never run the destructive base SQL against existing data.
6. Generate a public HTTPS domain for backend only. Check /health/live and /health/ready, then validate real login and student/faculty workflows using synthetic test accounts provisioned securely. The static public Vercel sign-in remains a demo until the actual backend URL is verified and integrated. Do not expose student data or enable real payments.
7. Set project spending limits/budget before launching. Check CI and logs. Verify HTTPS, trusted proxy handling, key persistence, permissions and database backups before a production rollout. Private networking and TLS settings need confirmation in the actual Railway environment.

No credentials or cloud resources are created by this document.
