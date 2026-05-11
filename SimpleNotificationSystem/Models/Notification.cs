namespace SimpleNotificationSystem.Models;

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public NotificationType Type { get; set; }

    public string Message { get; set; } = string.Empty;
    public DateTime SentDate { get; set; }

    // Populated from the JOIN with the users table when reading from the DB.
    // Not persisted as its own column on the notifications table.
    public string RecipientName { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
    public string RecipientPhoneNumber { get; set; } = string.Empty;
}
