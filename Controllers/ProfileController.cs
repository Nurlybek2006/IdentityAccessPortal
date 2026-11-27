using IdentityAccessPortal.Models;
using IdentityAccessPortal.Services;
using IdentityAccessPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace IdentityAccessPortal.Controllers;

[Authorize]
public class ProfileController(UserManager<ApplicationUser> users, IAuditService audit, IStringLocalizer<SharedResource> text) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        return View(new ProfileViewModel { FirstName = user.FirstName, LastName = user.LastName, Email = user.Email ?? "", PhoneNumber = user.PhoneNumber });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        model.Email = user.Email ?? "";
        if (!ModelState.IsValid) return View(model);
        user.FirstName = model.FirstName.Trim();
        user.LastName = model.LastName.Trim();
        user.PhoneNumber = model.PhoneNumber;
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded) foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        else
        {
            await audit.WriteAsync("ProfileUpdated", "Personal profile details changed", user.Id, user.Email);
            TempData["Status"] = text["Profile updated."].Value;
        }
        return View(model);
    }
}
