using System.Net;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessPortal.Tests;

public class PortalTests : IClassFixture<PortalFactory>
{
    private readonly PortalFactory _factory;

    public PortalTests(PortalFactory factory)
    {
        _factory = factory;
        _factory.InitializeDatabaseAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task Home_is_public()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Home_uses_selected_Russian_resources()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}=c=ru-RU|uic=ru-RU");
        var html = await client.GetStringAsync("/");
        Assert.Contains("Главная", html);
    }

    [Fact]
    public async Task Registration_page_uses_Kazakh_Russian_and_English_resources()
    {
        using var kazakh = _factory.CreateClient();
        var kk = await kazakh.GetStringAsync("/Account/Register");
        Assert.Contains("Жеке кабинетіңізге кіру", kk);
        Assert.Contains("ҚАЗ", kk);

        using var russian = _factory.CreateClient();
        russian.DefaultRequestHeaders.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}=c=ru-RU|uic=ru-RU");
        var ru = await russian.GetStringAsync("/Account/Register");
        Assert.Contains("Создайте студенческую учётную запись", ru);
        Assert.Contains("РУС", ru);

        using var english = _factory.CreateClient();
        english.DefaultRequestHeaders.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}=c=en-US|uic=en-US");
        var en = await english.GetStringAsync("/Account/Register");
        Assert.Contains("Create your student account", en);
        Assert.Contains("ENG", en);
    }

    [Fact]
    public async Task Student_directory_requires_authentication()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var response = await client.GetAsync("/Students");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Registration_creates_a_student_account()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });
        var page = await client.GetStringAsync("/Account/Register");
        var token = ReadAntiforgeryToken(page);
        var response = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FirstName"] = "Amina",
            ["LastName"] = "Example",
            ["Email"] = "amina@example.test",
            ["Password"] = "Student!Pass123",
            ["ConfirmPassword"] = "Student!Pass123"
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("Dashboard", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Duplicate_email_registration_returns_a_validation_error()
    {
        var email = $"duplicate-{Guid.NewGuid():N}@example.test";
        using (var firstClient = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false }))
            await RegisterStudent(firstClient, email);

        using var secondClient = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var page = await secondClient.GetStringAsync("/Account/Register");
        var response = await secondClient.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ReadAntiforgeryToken(page),
            ["FirstName"] = "Second",
            ["LastName"] = "Attempt",
            ["Email"] = email,
            ["Password"] = "Student!Pass123",
            ["ConfirmPassword"] = "Student!Pass123"
        }));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var summaryStart = html.IndexOf("validation-summary", StringComparison.Ordinal);
        var summaryEnd = summaryStart >= 0 ? html.IndexOf("</div>", summaryStart, StringComparison.Ordinal) : -1;
        var summary = summaryStart >= 0 && summaryEnd >= summaryStart ? html.Substring(summaryStart, summaryEnd - summaryStart + 6) : html;
        summary = WebUtility.HtmlDecode(summary);
        Assert.Contains("электрондық поштаға тіркелгі бұрыннан бар", summary, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logout_is_post_only_and_ends_the_authenticated_session()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });
        await RegisterStudent(client, $"logout-{Guid.NewGuid():N}@example.test");
        var getLogout = await client.GetAsync("/Account/Logout");
        Assert.Equal(HttpStatusCode.MethodNotAllowed, getLogout.StatusCode);

        var profile = await client.GetStringAsync("/Profile");
        var response = await client.PostAsync("/Account/Logout", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ReadAntiforgeryToken(profile)
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var dashboard = await client.GetAsync("/Dashboard");
        Assert.Equal(HttpStatusCode.Redirect, dashboard.StatusCode);
        Assert.Contains("/Account/Login", dashboard.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Student_cannot_open_admin_audit_page()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });
        var registerPage = await client.GetStringAsync("/Account/Register");
        var token = ReadAntiforgeryToken(registerPage);
        await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FirstName"] = "Test",
            ["LastName"] = "Student",
            ["Email"] = $"student-{Guid.NewGuid():N}@example.test",
            ["Password"] = "Student!Pass123",
            ["ConfirmPassword"] = "Student!Pass123"
        }));
        var directoryResponse = await client.GetAsync("/Students");
        Assert.Equal(HttpStatusCode.OK, directoryResponse.StatusCode);
        var profilePage = await client.GetStringAsync("/Profile");
        var studentToken = ReadAntiforgeryToken(profilePage);
        var deleteResponse = await client.PostAsync("/Students/Delete", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = studentToken,
            ["id"] = "not-a-student"
        }));
        Assert.Equal(HttpStatusCode.Found, deleteResponse.StatusCode);
        Assert.Contains("AccessDenied", deleteResponse.Headers.Location?.ToString());
        var response = await client.GetAsync("/Audit");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var adminDashboard = await client.GetAsync("/Dashboard/Admin");
        Assert.Equal(HttpStatusCode.Redirect, adminDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/Roles")).StatusCode);
    }

    [Fact]
    public async Task Student_with_valid_antiforgery_token_cannot_delete_a_student()
    {
        using var studentClient = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });
        var email = $"delete-target-{Guid.NewGuid():N}@example.test";
        await RegisterStudent(studentClient, email);
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<IdentityAccessPortal.Models.ApplicationUser>>();
        var target = await manager.FindByEmailAsync(email);
        Assert.NotNull(target);

        var profile = await studentClient.GetStringAsync("/Profile");
        var response = await studentClient.PostAsync("/Students/Delete", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ReadAntiforgeryToken(profile),
            ["id"] = target!.Id
        }));
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Contains("AccessDenied", response.Headers.Location?.ToString());
        Assert.NotNull(await manager.FindByIdAsync(target.Id));
    }

    [Fact]
    public async Task Admin_can_delete_students_but_cannot_delete_admin_accounts()
    {
        var email = $"admin-delete-target-{Guid.NewGuid():N}@example.test";
        using (var scope = _factory.Services.CreateScope())
        {
            var manager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<IdentityAccessPortal.Models.ApplicationUser>>();
            var student = new IdentityAccessPortal.Models.ApplicationUser { UserName = email, Email = email, FirstName = "Test", LastName = "Target" };
            Assert.True((await manager.CreateAsync(student, "Student!Pass123")).Succeeded);
            Assert.True((await manager.AddToRoleAsync(student, "Student")).Succeeded);
        }

        using var adminClient = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });
        var loginPage = await adminClient.GetStringAsync("/Account/Login");
        var login = await adminClient.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ReadAntiforgeryToken(loginPage),
            ["Email"] = "admin@example.test",
            ["Password"] = "Admin!Password123",
            ["RememberMe"] = "false"
        }));
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.GetAsync("/Dashboard/Admin")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.GetAsync("/Roles")).StatusCode);
        var studentsPage = await adminClient.GetStringAsync("/Students");
        Assert.Contains("Delete", studentsPage);
        var token = ReadAntiforgeryToken(studentsPage);
        using (var scope = _factory.Services.CreateScope())
        {
            var manager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<IdentityAccessPortal.Models.ApplicationUser>>();
            var target = await manager.FindByEmailAsync(email);
            Assert.NotNull(target);
            var deleted = await adminClient.PostAsync("/Students/Delete", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["id"] = target!.Id
            }));
            Assert.Equal(HttpStatusCode.Redirect, deleted.StatusCode);
            var db = scope.ServiceProvider.GetRequiredService<IdentityAccessPortal.Data.AppDbContext>();
            Assert.False(await db.Users.AsNoTracking().AnyAsync(x => x.Id == target.Id));

            var admin = await manager.FindByEmailAsync("admin@example.test");
            Assert.NotNull(admin);
            var selfDelete = await adminClient.PostAsync("/Students/Delete", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["id"] = admin!.Id
            }));
            Assert.Equal(HttpStatusCode.Found, selfDelete.StatusCode);
            Assert.True(await db.Users.AsNoTracking().AnyAsync(x => x.Id == admin.Id));
        }
    }

    private static async Task RegisterStudent(HttpClient client, string email)
    {
        var page = await client.GetStringAsync("/Account/Register");
        var response = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ReadAntiforgeryToken(page),
            ["FirstName"] = "Test",
            ["LastName"] = "Target",
            ["Email"] = email,
            ["Password"] = "Student!Pass123",
            ["ConfirmPassword"] = "Student!Pass123"
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static string ReadAntiforgeryToken(string html)
    {
        const string marker = "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"";
        var start = html.IndexOf(marker, StringComparison.Ordinal);
        Assert.True(start >= 0, "Antiforgery token was not rendered.");
        start += marker.Length;
        var end = html.IndexOf('"', start);
        return html[start..end];
    }
}
