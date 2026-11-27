using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAccessPortal.Controllers;

public class SettingsController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Language(string culture, string? returnUrl = null)
    {
        if (!new[] { "en-US", "kk-KZ", "ru-RU" }.Contains(culture, StringComparer.OrdinalIgnoreCase)) culture = "kk-KZ";
        Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, SameSite = SameSiteMode.Lax });
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
    }
}
