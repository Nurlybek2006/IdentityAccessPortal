using System.Net;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Testing;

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
        client.DefaultRequestHeaders.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}=c=ru|uic=ru");
        var html = await client.GetStringAsync("/");
        Assert.Contains("Главная", html);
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
