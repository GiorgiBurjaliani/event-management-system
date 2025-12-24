using System;

namespace EventManagement.Models;

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int EventId { get; set; }
    public Event? Event { get; set; }
    public string NotificationType { get; set; } = string.Empty;//"Confirmation", "Cancellation"
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = "Sent";//"Pending", "Sent", "Failed"
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}