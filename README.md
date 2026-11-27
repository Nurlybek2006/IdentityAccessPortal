# IdentityAccessPortal

ASP.NET Core MVC identity and role based access portal for a university Week 5 assignment.

**Author:** Nurlybek  
**Stack:** .NET 10, ASP.NET Core Identity, EF Core, SQL Server, Razor Views

## Features

- Self-service registration, Identity password hashing, unique email validation, and a five-attempt/five-minute lockout.
- Server-assigned Student role, cookie login/logout, antiforgery validation, and local-only return URLs.
- Student directory with search and pagination. Admin-only deletion rejects Admin accounts and protects the signed-in administrator.
- Student and Admin dashboards, profile editing, audit log, culture selection, and light/dark/system themes.
- SQL Server migration, Docker Compose, and xUnit/WebApplicationFactory integration tests.

## Local setup

Install the .NET 10 SDK and configure a reachable SQL Server database named `IdentityAccessDb`. Connection strings and seed administrator credentials must be provided through User Secrets or environment variables.

```powershell
dotnet restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=IdentityAccessDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "REPLACE_WITH_A_UNIQUE_STRONG_PASSWORD"
dotnet user-secrets set "SeedAdmin:FirstName" "Portal"
dotnet user-secrets set "SeedAdmin:LastName" "Administrator"
dotnet tool restore
dotnet ef database update
dotnet run --project IdentityAccessPortal.csproj
```

The app creates the `Admin` and `Student` roles at startup. It creates an Admin account only when both `SeedAdmin:Email` and `SeedAdmin:Password` are configured. A non-Admin account is never silently promoted.

## Docker Compose

Copy `.env.example` to `.env`, replace the placeholder values with unique secrets, and run:

```sh
docker compose up -d --build
```

Open `http://localhost:8080`. SQL Server uses a named volume. The web service waits for the SQL Server health check and runs as the runtime image's non-root user. The Compose file does not publish SQL Server's port.

## Migrations and tests

The initial migration is committed under `Migrations/`. Do not create another initial migration. To apply the committed migration, run `dotnet ef database update` after configuring a connection string.

```powershell
dotnet test tests/IdentityAccessPortal.Tests/IdentityAccessPortal.Tests.csproj
```

The integration suite uses EF Core InMemory. It exercises the MVC and Identity paths, but it does not prove SQL Server connectivity or browser rendering. Current results are recorded in [docs/testing.md](docs/testing.md).

## Access matrix

| Capability | Guest | Student | Admin |
|---|---:|---:|---:|
| Home, register, login | Yes | Yes | Yes |
| Student dashboard and profile | No | Yes | Yes |
| Browse student accounts | No | Yes | Yes |
| `/Dashboard/Admin` and audit activity | No | No | Yes |
| Delete Student account | No | No | Yes |

## Screenshots

No browser screenshots are currently included. The available environment did not have a browser executable or browser automation tool. No placeholder images were created. See [docs/testing.md](docs/testing.md) for the scenarios that still need real-browser verification.

## Security

Identity hashes passwords. Antiforgery tokens protect state-changing forms. Role checks are enforced server-side, registration never accepts a role from the client, and audit records exclude credentials and tokens. Keep `.env` and User Secrets private; `.gitignore` excludes local secret files and generated build output.

## Project structure

- `Controllers/` — MVC endpoints and authorization.
- `Data/`, `Migrations/` — Identity context, seed logic, and SQL Server schema.
- `Models/`, `ViewModels/` — persisted entities and validated form models.
- `Services/` — audit logging.
- `Views/`, `wwwroot/` — Razor UI and client assets.
- `tests/` — integration tests.
- `docs/` — architecture, security, testing, and reflection notes.
