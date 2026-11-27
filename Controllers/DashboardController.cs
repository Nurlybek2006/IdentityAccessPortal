using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IdentityAccessPortal.Data;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessPortal.Controllers;

[Authorize]
public class DashboardController(AppDbContext db) : Controller
{
    public IActionResult Index() => View();

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Admin()
    {
        ViewBag.TotalUsers = await db.Users.CountAsync();
        ViewBag.TotalStudents = await (from user in db.Users
                                       join userRole in db.UserRoles on user.Id equals userRole.UserId
                                       join role in db.Roles on userRole.RoleId equals role.Id
                                       where role.Name == "Student"
                                       select user.Id).Distinct().CountAsync();
        ViewBag.TotalAdmins = await (from user in db.Users
                                     join userRole in db.UserRoles on user.Id equals userRole.UserId
                                     join role in db.Roles on userRole.RoleId equals role.Id
                                     where role.Name == "Admin"
                                     select user.Id).Distinct().CountAsync();
        return View();
    }
}
