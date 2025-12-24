namespace EventManagement.Services;

public interface INotificationService
{
    Task SendRegistrationConfirmationAsync(int userId, int eventId);

    Task SendWaitlistPromotionAsync(int userId, int eventId);

    Task SendEventReminderAsync(int userId, int eventId, int hoursBeforeEvent);

    Task SendEventUpdateAsync(int eventId, string message);

    // Backwards-compatible name used by existing code.

    Task SendCancellationConfirmationAsync(int userId, int eventId);
}
