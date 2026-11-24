using System.Security.Claims;
using IdentityAccessPortal.Data;
using IdentityAccessPortal.Models;

namespace IdentityAccessPortal.Services;

public class AuditService(AppDbContext db, IHttpContextAccessor accessor) : IAuditService
{
    public async Task WriteAsync(string eventType, string? details = null, string? userId = null, string? email = null)
    {
        var context = accessor.HttpContext;
        db.AuditLogs.Add(new AuditLog
        {
            EventType = eventType,
            Details = details,
            UserId = userId ?? context?.User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = email ?? context?.User.Identity?.Name,
            IpAddress = context?.Connection.RemoteIpAddress?.ToString()
        });
        await db.SaveChangesAsync();
    }
}
