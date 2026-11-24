namespace IdentityAccessPortal.Services;

public interface IAuditService
{
    Task WriteAsync(string eventType, string? details = null, string? userId = null, string? email = null);
}
