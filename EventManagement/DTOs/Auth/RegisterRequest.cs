using System.ComponentModel.DataAnnotations;

namespace EventManagement.DTOs.Auth;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, MinLength(6)]
    public string Password { get; set; } = null!;

    [Required, MaxLength(200)]
    public string FullName { get; set; } = null!;
    [Required, MaxLength(200)]
    public string Department { get; set; } = null!;
}
