using System.ComponentModel.DataAnnotations;

namespace IdentityAccessPortal.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(80), Display(Name = "First name")] public string FirstName { get; set; } = "";
    [Required, StringLength(80), Display(Name = "Last name")] public string LastName { get; set; } = "";
    [Required, EmailAddress, Display(Name = "Email")] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class ProfileViewModel
{
    [Required, StringLength(80), Display(Name = "First name")] public string FirstName { get; set; } = "";
    [Required, StringLength(80), Display(Name = "Last name")] public string LastName { get; set; } = "";
    [Phone, Display(Name = "Phone number")] public string? PhoneNumber { get; set; }
    public string Email { get; set; } = "";
}
