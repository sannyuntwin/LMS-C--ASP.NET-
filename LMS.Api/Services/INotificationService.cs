using LMS.Api.Dtos;

namespace LMS.Api.Services;

public interface INotificationService
{
    Task<ApiResult<NotificationDto>> CreateNotificationAsync(CreateNotificationRequestDto request);
    Task<ApiResult<List<NotificationDto>>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 20);
    Task<ApiResult<NotificationSummaryDto>> GetNotificationSummaryAsync(int userId);
    Task<ApiResult<bool>> MarkAsReadAsync(int notificationId, int userId);
    Task<ApiResult<bool>> MarkAllAsReadAsync(int userId);
    Task<ApiResult<bool>> DeleteNotificationAsync(int notificationId, int userId);
    Task<ApiResult<int>> GetUnreadCountAsync(int userId);

    // Event-based notification methods
    Task SendEnrollmentSuccessNotification(int userId, string courseTitle);
    Task SendLessonCompletedNotification(int userId, string lessonTitle, string courseTitle);
    Task SendQuizPassedNotification(int userId, string quizTitle, string courseTitle, int score);
    Task SendCertificateEarnedNotification(int userId, string courseTitle, string certificateNumber);
    Task SendWelcomeNotification(int userId, string userName);
}
