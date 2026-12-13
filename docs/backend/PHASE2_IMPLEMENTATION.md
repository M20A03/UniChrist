# UniChrist Phase 2 — backend integration
## First implementation slice
- Preserve the Phase 1 Vercel frontend as a credential-free preview. It is not the deployed .NET server.
- ASP.NET Core 8 MVC continues to use cookies, with production secure-cookie policy. API clients now use expiring opaque ASP.NET Core bearer credentials (one hour), not placeholder tokens. Protected API routes require bearer authorization; mobile API client grievance URL corrected. Login endpoints rate limited. Development offline login fixtures require explicit DemoAuth:AllowOfflineFixture=true. Existing public API clients may need to authenticate. Vendor status updates and staff grievance API review are temporarily admin-only until resource-level vendor and departmental assignments are implemented. Other MVC staff flows require further scope audits. 
- Student leave form and faculty review now use EF Core/MySQL. Student identity comes from the server claim; staff can review only their department (admin exception); status concurrency token prevents overwriting a final decision. Medical document uploads are deliberately not enabled.
- New MySQL CI job exercises bearer login, missing/invalid credentials, cross-user order denial, parking role denial, persisted leave submissions, department scope, review and reload. Existing tests run separately. A green Vercel static deployment is not backend acceptance.

## Deployment gate
1. Use a separate staging MySQL instance and configured .NET host, not the public static Vercel preview. Configure UNICHRIST_CONNECTION_STRING with a restricted DB account and secure secrets; never commit production credentials. Persist ASP.NET Core Data Protection keys in deployment and use HTTPS. Configure trusted proxy and rate-limit handling before production.
2. Back up any existing database. Apply Database/phase2/001_leave_requests.sql to the configured schema, not the destructive initial schema recreation script. Verify new table and constraints. Fresh isolated test DBs may use EF EnsureCreated; it does not migrate existing databases.
3. Run MySQL integration suite and existing service tests. Test the actual MVC login, request submission and faculty review with synthetic accounts. Verify actual department permissions with university owners. No live user data yet.
4. Deploy canonical backend and connect public sign-in intentionally; do not silently enable credential entry on the static preview. Confirm deployment URLs and HTTPS first.

## Next slices
- Transactional cafeteria stock, vendor-scoped orders and pickup tokens; payment integration explicitly out of scope until verified provider setup.
- Printing job metadata and private PDF storage, file inspection, authorization, retention/deletion.
- Bookstore, medical appointment scheduling, lost and found, events/clubs.
- Academic attendance/marks, HOD and admin workflows, server-side authorization and end-to-end tests.
- Production health, migrations, monitoring, backups, authentication revocation and security review.

Status: first implementation slice committed; CI/staging verification pending. No live MySQL changes or backend deployment performed.
