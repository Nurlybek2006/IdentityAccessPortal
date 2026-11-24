# IdentityAccessPortal

An ASP.NET Core MVC identity and role based access portal for a university. Built with .NET 10, ASP.NET Core Identity, Entity Framework Core, and SQL Server.

**Author:** Nurlybek  
**Coursework:** Week 5 — Identity, authentication, and role based authorization

## Features

- Student registration and sign in with ASP.NET Core Identity password hashing, unique emails, lockout, and antiforgery protection.
- Student and Admin roles. Self registration always creates a Student; administration pages require the Admin role.
- Student directory with search and pagination, protected account deletion, and an admin-only audit log.
- Profile editing for the currently authenticated user.
- English, Kazakh, and Russian culture selection with localized landing and navigation text; persistent light, dark, and system theme preference.
- SQL Server persistence, EF Core migration, Docker Compose, and integration tests.

## Run locally

Requirements: .NET 10 SDK and SQL Server 2022 (local instance or Docker).

Configure a connection string with User Secrets or environment variables. For example:

~~~powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=IdentityAccessDb;User Id=sa;Password=YOUR_STRONG_PASSWORD;Encrypt=True;TrustServerCertificate=True"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "YOUR_UNIQUE_ADMIN_PASSWORD"
dotnet ef database update
dotnet run
~~~

On Development startup, the app applies committed migrations and creates the two roles. Configure the seed administrator values before the first run to create an initial admin. Do not use the sample values as production credentials.

## Docker Compose

Copy .env.example to .env, replace every sample password, then run:

~~~sh
docker compose up --build
~~~

Open http://localhost:8080. SQL Server data lives in a named volume. The web container runs as a non-root user. The compose setup applies migrations during app startup, which is intended for this single-instance coursework deployment.

## Migrations and tests

~~~sh
dotnet tool restore
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet test tests/IdentityAccessPortal.Tests/IdentityAccessPortal.Tests.csproj
~~~

The integration suite runs against an isolated EF Core in-memory database and does not need SQL Server. Production persistence remains SQL Server.

## Access matrix

| Capability | Guest | Student | Admin |
|---|---:|---:|---:|
| Home, register, sign in | Yes | Yes | Yes |
| Dashboard and own profile | No | Yes | Yes |
| Browse student accounts | No | Yes | Yes |
| Delete student accounts | No | No | Yes |
| View audit activity | No | No | Yes |

## Security notes

- Passwords are processed by Identity's password hasher and are never stored in plain text.
- Cookie authentication uses HTTP-only cookies, SameSite=Lax, sliding expiration, and secure transport in production through HTTPS/HSTS.
- Mutating MVC actions use POST plus antiforgery validation.
- Return URLs are restricted to local URLs; student role assignment is server controlled.
- Audit events capture successful and failed sign-ins, registration, and sign-out. Logs avoid recording credentials.
- Secrets belong in User Secrets or deployment environment variables. The .env file is ignored by Git.

## Project structure

Controllers: MVC endpoints. Data: EF Core and role seeding. Models: identity and audit entities. ViewModels: validated form models. Services: audit service. Views: Razor UI. Migrations: SQL Server schema. tests: integration coverage. docs: architecture and security notes.
