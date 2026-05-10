namespace LMS.Api.Dtos;

public class NotificationDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // info, success, warning, error
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string RelativeTime { get; set; } = string.Empty;
}

public class CreateNotificationRequestDto
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "info"; // info, success, warning, error
}

public class NotificationSummaryDto
{
    public int TotalNotifications { get; set; }
    public int UnreadCount { get; set; }
    public List<NotificationDto> RecentNotifications { get; set; } = [];
}
