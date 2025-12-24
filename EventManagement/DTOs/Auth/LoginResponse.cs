namespace EventManagement.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = null!;
    public int UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string Department { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
