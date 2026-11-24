using System.ComponentModel.DataAnnotations;

namespace IdentityAccessPortal.Models;

public class AuditLog
{
    public long Id { get; set; }
    [StringLength(450)] public string? UserId { get; set; }
    [StringLength(256)] public string? Email { get; set; }
    [Required, StringLength(80)] public string EventType { get; set; } = "";
    [StringLength(1000)] public string? Details { get; set; }
    [StringLength(64)] public string? IpAddress { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
