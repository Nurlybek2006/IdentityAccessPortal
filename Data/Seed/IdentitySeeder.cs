using IdentityAccessPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityAccessPortal.Data.Seed;

public static class IdentitySeeder
{
    public const string Admin = "Admin";
    public const string Student = "Student";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { Admin, Student })
            if (!await roles.RoleExistsAsync(role))
                Ensure(await roles.CreateAsync(new IdentityRole(role)));

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password)) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Both SeedAdmin:Email and SeedAdmin:Password must be configured to create an administrator.");
        var admin = await users.FindByEmailAsync(email);
        if (admin is not null && !await users.IsInRoleAsync(admin, Admin))
            throw new InvalidOperationException($"Configured seed admin email '{email}' already belongs to a non-admin account. Use a new email; existing student accounts are never promoted by the seed process.");
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = configuration["SeedAdmin:FirstName"] ?? "Portal",
                LastName = configuration["SeedAdmin:LastName"] ?? "Administrator"
            };
            var result = await users.CreateAsync(admin, password);
            Ensure(result);
        }
        if (!await users.IsInRoleAsync(admin, Admin)) Ensure(await users.AddToRoleAsync(admin, Admin));
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
    }
}
