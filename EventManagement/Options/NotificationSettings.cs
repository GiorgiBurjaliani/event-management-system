namespace EventManagement.Options;

public sealed class NotificationSettings
{
    public bool Enabled { get; set; } = false;
    public int[] ReminderHours { get; set; } = new[] { 24, 1 };
    public string EmailFrom { get; set; } = "events@company.com";
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
}
