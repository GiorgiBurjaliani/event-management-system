using EventManagement.Data;
using EventManagement.Models;
using Microsoft.Extensions.Logging;

namespace EventManagement.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        ApplicationDbContext db,
        ILogger<NotificationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    private async Task LogAndSaveAsync(
        string notificationType,
        int userId,
        int eventId,
        string message)
    {
        // Log (Stub behavior)
        _logger.LogInformation(
            "[NOTIFICATION] {Type} - User {UserId} - Event {EventId} - {Message}",
            notificationType,
            userId,
            eventId,
            message
        );

        // Save to DB (Audit trail)
        var notification = new Notification
        {
            UserId = userId,
            EventId = eventId,
            NotificationType = notificationType,
            Message = message,
            Status = "Sent",
            SentAt = DateTime.UtcNow
        };

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
    }

    public Task SendRegistrationConfirmationAsync(int userId, int eventId)
        => LogAndSaveAsync(
            "RegistrationConfirmation",
            userId,
            eventId,
            "Registration confirmed."
        );

    public Task SendWaitlistPromotionAsync(int userId, int eventId)
        => LogAndSaveAsync(
            "WaitlistPromotion",
            userId,
            eventId,
            "You have been promoted from the waitlist."
        );

    public Task SendEventReminderAsync(int userId, int eventId, int hoursBeforeEvent)
        => LogAndSaveAsync(
            "EventReminder",
            userId,
            eventId,
            $"Event reminder: {hoursBeforeEvent} hours before start."
        );

    public Task SendEventUpdateAsync(int eventId, string message)
        => LogAndSaveAsync(
            "EventUpdate",
            0, // system notification
            eventId,
            message
        );

    public Task SendCancellationConfirmationAsync(int userId, int eventId)
        => LogAndSaveAsync(
            "CancellationConfirmation",
            userId,
            eventId,
            "Registration cancelled."
        );
}
