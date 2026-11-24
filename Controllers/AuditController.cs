using IdentityAccessPortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessPortal.Controllers;

[Authorize(Roles = "Admin")]
public class AuditController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 25;
        page = Math.Max(page, 1);
        var query = db.AuditLogs.AsNoTracking().OrderByDescending(x => x.CreatedAt);
        var total = await query.CountAsync();
        ViewBag.Page = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        return View(await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }
}
