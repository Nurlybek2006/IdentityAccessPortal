# Architecture

IdentityAccessPortal is a single ASP.NET Core MVC application. Controllers coordinate requests, view models validate user supplied data, UserManager and SignInManager handle Identity operations, and AppDbContext persists the Identity schema and audit events in SQL Server.

~~~mermaid
flowchart LR
  Browser --> Middleware[Localization / Routing / Authentication / Authorization]
  Middleware --> MVC[Controllers and Razor Views]
  MVC --> Identity[ASP.NET Core Identity]
  MVC --> Audit[Audit Service]
  Identity --> EF[Entity Framework Core]
  Audit --> EF
  EF --> SQL[(SQL Server)]
~~~

## Request and access flow

1. ASP.NET Core localization selects a culture from the request culture cookie.
2. Routing maps the request to an MVC controller.
3. Authentication reads the protected Identity cookie.
4. Authorization checks Authorize and role requirements before the action runs.
5. Identity services validate credentials or update user and role records.
6. The audit service records security events and the Razor view renders the response.

Registration creates accounts in the Student role only. Administrator provisioning uses SeedAdmin configuration. The seed operation creates an admin only when both email and password are configured.

## Persistence

ApplicationUser extends IdentityUser with first name, last name, creation time, and last sign in. AppDbContext extends IdentityDbContext<ApplicationUser> and adds indexed AuditLogs. The initial migration creates the standard ASP.NET Core Identity tables and the audit table.

## Deployment

Docker Compose starts SQL Server with a health check and persistent named volume, then starts the MVC container after SQL Server is ready. The web image uses the .NET 10 SDK for build and the ASP.NET runtime image for execution, and runs as the base image's non-root application user.
