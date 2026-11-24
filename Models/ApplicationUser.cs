using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IdentityAccessPortal.Models;

public class ApplicationUser : IdentityUser
{
    [PersonalData, Required, StringLength(80)] public string FirstName { get; set; } = "";
    [PersonalData, Required, StringLength(80)] public string LastName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastLoginAt { get; set; }
}
