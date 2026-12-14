# Phase 2 rollout
1. Keep Database__InitializeEmpty=false and Database__ApplyPhase2Additions=true. The startup routine creates only the 12 new Phase 2 tables if absent and checks the schema. Do not execute destructive legacy setup scripts on the live database.
2. Deploy tested revision 54b9a1482f45cc372a49ff3fd5850354a5e81dd8 and check deployment readiness.
3. In Railway backend service Variables, set Bootstrap__EnableProjectAdmin=true, Bootstrap__AdminIdentifier=PROJECT-ADMIN, and Bootstrap__AdminPassword to a unique strong password (16–128 characters). Do not commit or share this password. Redeploy once. Bootstrap creates a project administrator only when none exists.
4. Sign in at https://unichrist-backend-production.up.railway.app/Account/Login using the identifier and chosen password. Set Bootstrap__EnableProjectAdmin=false and remove Bootstrap__AdminPassword immediately after provisioning, then redeploy.
5. Open /admin/setup to create project reference data, /admin/users to provision distinct project accounts, and /admin/campus-workflows to configure project offerings.
6. Validate each role with sample records. Use no real student/medical information. Keep print uploads limited to harmless sample PDFs; staff review is required and automatic malware scanning is not provided.
7. Configure backups and verify restore before using non-demo data. No backup schedule was configured in this pass.
