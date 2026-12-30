# FlockSense — Progress Log

## Current state (2026-12-29)
- .NET 11.0.101 installed. Build: 0 errors, 0 warnings. Architecture tests: 4/4 pass.
- Migration `InitialCreate` applied to `domestic_sales_app` (port 5433). Test data removed afterwards.
- Manual end-to-end test passed: OTP request/verify, limits tested for resend and reuse, refresh rotation, logout, product create/get, 401/403/404/409.
- Not tested: 5-attempt and hourly limits, code expiry, rate limiter, the cleanup job, seeders for admin/demo data.
- Local settings are in user secrets; `dotnet-ef` 11 is a local tool (`dotnet dotnet-ef`). Code is in git on branch `feature/cust-01-phone-auth`, merged into `main`.

## Focus
The user's work is on **Domestic_Sales_APP** (ClickUp list `farmsure_tasks`, id 1200350000016959). The user confirmed its backend is built in this repo with .NET 11. Only this app is in scope; FlockSense AI is not.

## Done
- 2026-12-28: Explained the setup spec to the user.
- 2026-12-28: Recorded the locked project conventions.
- 2026-12-28: Created this log.
- 2026-12-28: Added the ClickUp MCP server (local config, this project). The user still has to authenticate via `/mcp`.
- 2026-12-28: ClickUp authenticated and read access verified (workspace hierarchy loaded). Nothing changed in ClickUp.

- 2026-12-29: Wrote FS-CUST-01 Part A. Limits: OTP 5 min, 5 attempts, 60 s resend, 5 per hour; access token 15 min; refresh 30 days. SMS is log-only in Development; other environments fail at startup until a provider is added.

## Next
1. User reviews CUST-01 Part A.
2. Part B (Google, Apple) or the next ticket, after approval.
3. Before production: add a real SMS provider.

## Open questions
- Currencies: CUST-02 lists six countries but only PKR, USD, GBP, AED. Canada and Australia are unconfirmed.
