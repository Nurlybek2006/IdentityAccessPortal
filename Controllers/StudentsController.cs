using IdentityAccessPortal.Data;
using IdentityAccessPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace IdentityAccessPortal.Controllers;

[Authorize(Roles = "Admin,Student")]
public class StudentsController(AppDbContext db, ILogger<StudentsController> logger, IdentityAccessPortal.Services.IAuditService audit, IStringLocalizer<SharedResource> text) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 10;
        page = Math.Max(1, page);
        var query = from user in db.Users
                    join userRole in db.UserRoles on user.Id equals userRole.UserId
                    join role in db.Roles on userRole.RoleId equals role.Id
                    where role.Name == "Student"
                    select user;
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Email!.Contains(search) || x.FirstName.Contains(search) || x.LastName.Contains(search));
        var total = await query.CountAsync();
        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        ViewBag.Total = total;
        return View(await query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        var student = await db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (student is null) return NotFound();
        var roles = await db.UserRoles.Where(x => x.UserId == id).Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).ToListAsync();
        if (!roles.Contains("Student") || roles.Contains("Admin")) return Forbid();
        db.Users.Remove(student);
        await db.SaveChangesAsync();
        await audit.WriteAsync("StudentDeleted", $"Deleted student account {student.Email}");
        logger.LogInformation("Student account {UserId} deleted by {AdminId}", id, User.Identity?.Name);
        TempData["Status"] = text["Student account deleted."].Value;
        return RedirectToAction(nameof(Index));
    }
}
