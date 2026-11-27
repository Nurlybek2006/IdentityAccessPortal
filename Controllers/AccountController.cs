using System.Security.Claims;
using IdentityAccessPortal.Data.Seed;
using IdentityAccessPortal.Models;
using IdentityAccessPortal.Services;
using IdentityAccessPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace IdentityAccessPortal.Controllers;

public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn,
    IAuditService audit, ILogger<AccountController> logger, IStringLocalizer<SharedResource> text) : Controller
{
    [AllowAnonymous]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Dashboard") : View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser { UserName = model.Email.Trim(), Email = model.Email.Trim(), FirstName = model.FirstName.Trim(), LastName = model.LastName.Trim() };
        var result = await users.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            var roleResult = await users.AddToRoleAsync(user, IdentitySeeder.Student);
            if (!roleResult.Succeeded)
            {
                await users.DeleteAsync(user);
                foreach (var error in roleResult.Errors) ModelState.AddModelError(string.Empty, text[error.Description]);
                return View(model);
            }
            await audit.WriteAsync("UserRegistered", "Self-service registration", user.Id, user.Email);
            await signIn.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Dashboard");
        }
        logger.LogWarning("Registration rejected by Identity validation: {ErrorCodes}", string.Join(",", result.Errors.Select(x => x.Code)));
        foreach (var error in result.Errors)
        {
            var message = error.Code switch
            {
                "DuplicateEmail" or "DuplicateUserName" => "An account with this email already exists.",
                "PasswordTooShort" => "Password must be at least 8 characters long.",
                "PasswordRequiresDigit" => "Password must contain at least one digit.",
                "PasswordRequiresUpper" => "Password must contain at least one uppercase letter.",
                "PasswordRequiresLower" => "Password must contain at least one lowercase letter.",
                "PasswordRequiresNonAlphanumeric" => "Password must contain at least one non alphanumeric character.",
                _ => error.Description
            };
            ModelState.AddModelError(string.Empty, text[message]);
        }
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await users.FindByEmailAsync(model.Email.Trim());
        var result = await signIn.PasswordSignInAsync(model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded && user is not null)
        {
            user.LastLoginAt = DateTimeOffset.UtcNow;
            await users.UpdateAsync(user);
            await audit.WriteAsync("UserLogin", "Successful sign-in", user.Id, user.Email);
            return LocalRedirect(Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl! : Url.Action("Index", "Dashboard")!);
        }
        if (result.IsLockedOut) ModelState.AddModelError(string.Empty, text["This account is temporarily locked. Try again later."]);
        else ModelState.AddModelError(string.Empty, text["Invalid email or password."]);
        logger.LogWarning("Failed sign-in attempt.");
        await audit.WriteAsync("LoginFailed", "Invalid credentials", user?.Id, model.Email);
        return View(model);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await audit.WriteAsync("UserLogout");
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
