using IdentityAccessPortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessPortal.Controllers;

[Authorize(Roles = "Admin")]
public class RolesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.StudentCount = await (from userRole in db.UserRoles
                                      join role in db.Roles on userRole.RoleId equals role.Id
                                      where role.Name == "Student"
                                      select userRole.UserId).Distinct().CountAsync();
        ViewBag.AdminCount = await (from userRole in db.UserRoles
                                    join role in db.Roles on userRole.RoleId equals role.Id
                                    where role.Name == "Admin"
                                    select userRole.UserId).Distinct().CountAsync();
        return View();
    }
}
