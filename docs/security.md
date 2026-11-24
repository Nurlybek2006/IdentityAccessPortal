# Security notes

- Identity performs salted password hashing. Password policy requires at least eight characters, mixed case, a digit, and a non-alphanumeric character.
- Failed password attempts use Identity lockout after five attempts for fifteen minutes.
- Authentication uses the Identity application cookie with HTTP-only, SameSite=Lax, and an eight-hour sliding lifetime.
- Registration and every write action use POST and antiforgery validation. Razor form tag helpers emit tokens.
- Admin-only controllers enforce roles on the server. Hiding navigation links is only a UI convenience.
- Student account deletion verifies that the target has the Student role and does not also hold Admin.
- Registration accepts a dedicated view model rather than binding Identity entities. Role assignment is never accepted from a client.
- Sign-in return paths are restricted to local URLs.
- Audit records omit passwords and capture account identifier, event, timestamp, and request IP where available.
- SQL queries use EF Core parameterization. Razor encodes displayed user values.
- Production deployments must provide secrets outside source control and serve HTTPS. The sample Docker Compose configuration is for a single instance and should be fronted by TLS termination for public access.

## Operational considerations

The seed administrator password is supplied through SeedAdmin:Password; rotate it after initial provisioning and keep environment/configuration access restricted. Audit logs currently have no retention job. Add a retention policy and alerting before production use. For multi-replica deployment, run migrations as a one-off release step rather than concurrently on every web instance.
