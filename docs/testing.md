# Testing record

The automated suite uses xUnit, WebApplicationFactory, and an isolated EF Core in-memory database. This keeps tests independent of a local SQL Server while exercising the MVC pipeline, antiforgery token generation, registration, cookie authentication, and authorization routing.

Coverage currently includes public home access, Russian resource selection, guest redirection from the student directory, student registration and directory access, a rejected student deletion, and restricted audit access. Run with dotnet test tests/IdentityAccessPortal.Tests/IdentityAccessPortal.Tests.csproj.

The repository does not include a Playwright browser suite or screenshots yet. Browser checks should cover desktop, tablet, and mobile layouts; both theme modes; registration validation; student and admin route access; and browser console/network errors.
