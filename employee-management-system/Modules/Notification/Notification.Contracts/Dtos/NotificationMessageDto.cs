namespace Notification.Contracts.Dtos;

public class NotificationMessageDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    public string User { get; set; } = string.Empty;
}