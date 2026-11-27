# Testing record

## Automated tests

The xUnit suite uses `WebApplicationFactory` and EF Core InMemory so the MVC, Identity, antiforgery, and cookie authorization paths can be exercised without SQL Server. The tests do not prove SQL Server connectivity or real-browser rendering.

Run with:

```powershell
dotnet restore
dotnet build IdentityAccessPortal.csproj --no-restore
dotnet test tests/IdentityAccessPortal.Tests/IdentityAccessPortal.Tests.csproj --no-restore
```

Latest run: **9 passed, 0 failed, 0 skipped**. The app project built with **0 warnings and 0 errors**. `dotnet build` at the solution root also attempts to build the test project and can fail when Windows denies writes to that test project's `obj` folder; the direct test command succeeds after the runner can write its artifacts.

| Scenario | Role | Expected | Actual | Status | Screenshot |
|---|---|---|---|---|---|
| Home and Russian resource selection | Guest | Public page responds; selected resource is rendered | HTTP 200; localized resource assertion passed | Passed | Not captured |
| Student directory guest redirect | Guest | Redirect to Login | Redirect to `/Account/Login` | Passed | Not captured |
| Registration | Guest | New account is assigned Student and signed in | POST redirects to Dashboard | Passed | Not captured |
| Duplicate email | Guest | Registration remains on form and shows validation | HTTP 200; duplicate email error shown | Passed | Not captured |
| Logout verb and session | Student | GET does not log out; POST does | GET returns 405; antiforgery POST redirects; dashboard redirects to Login | Passed | Not captured |
| Admin dashboard, roles, and audit routes | Student/Admin | Student denied; Admin allowed | Student receives AccessDenied redirects; seeded test Admin receives HTTP 200 for `/Dashboard/Admin` and `/Roles` | Passed | Not captured |
| Direct delete with valid antiforgery token | Student | Role check denies deletion; target remains | Redirect to AccessDenied; database query confirms target remains | Passed | Not captured |
| Student delete controls and successful deletion | Admin | Delete control shown; target is removed | Delete POST redirects; no-tracking database query confirms target is absent | Passed | Not captured |
| Admin self-delete protection | Admin | Admin account remains | Delete redirects to AccessDenied; database query confirms account remains | Passed | Not captured |
| Browser screenshots, light/dark modes, mobile layout | Guest/Student/Admin | Verify real browser pages and save requested PNGs | No browser automation tool or browser executable was available in this environment; no screenshots were made | Not Tested | — |
| SQL Server migration and persisted tables | N/A | Connect to SQL Server and verify schema | Local SQL Server service was listed as running, but `sqlcmd` could not establish a connection; Docker daemon was unavailable | Not Tested | — |

The browser evidence requested by the assignment must be captured after launching the app against an accessible SQL Server. `docs/screenshots` intentionally contains no synthetic image files. Admin seed credentials are stored in this machine's User Secrets, but the SQL Server connection failure prevented creating the persistent Admin row in `IdentityAccessDb` during this audit.
