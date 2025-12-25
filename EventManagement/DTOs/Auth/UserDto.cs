namespace EventManagement.DTOs.Auth
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime RegisteredAt { get; set; }
    }
}
