namespace EventManagement.Models;

public class Registration
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int StatusId { get; set; }
    public RegistrationStatus Status { get; set; } = null!;

    public DateTime RegisteredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
}

