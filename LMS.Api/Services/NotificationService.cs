using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class NotificationService(LmsDbContext dbContext, IEmailService emailService) : INotificationService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly IEmailService _emailService = emailService;

    public async Task<ApiResult<NotificationDto>> CreateNotificationAsync(CreateNotificationRequestDto request)
    {
        try
        {
            var notification = new Notification
            {
                UserId = request.UserId,
                Title = request.Title,
                Message = request.Message,
                Type = request.Type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Notifications.Add(notification);
            await _dbContext.SaveChangesAsync();

            var notificationDto = MapToNotificationDto(notification);
            return ApiResult<NotificationDto>.Ok(notificationDto);
        }
        catch (Exception ex)
        {
            return ApiResult<NotificationDto>.Fail($"Failed to create notification: {ex.Message}");
        }
    }

    public async Task<ApiResult<List<NotificationDto>>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 20)
    {
        try
        {
            var notifications = await _dbContext.Notifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var notificationDtos = notifications.Select(MapToNotificationDto).ToList();
            return ApiResult<List<NotificationDto>>.Ok(notificationDtos);
        }
        catch (Exception ex)
        {
            return ApiResult<List<NotificationDto>>.Fail($"Failed to get notifications: {ex.Message}");
        }
    }

    public async Task<ApiResult<NotificationSummaryDto>> GetNotificationSummaryAsync(int userId)
    {
        try
        {
            var totalCount = await _dbContext.Notifications
                .Where(x => x.UserId == userId)
                .CountAsync();

            var unreadCount = await _dbContext.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .CountAsync();

            var recentNotifications = await _dbContext.Notifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync();

            var recentNotificationDtos = recentNotifications.Select(MapToNotificationDto).ToList();

            var summary = new NotificationSummaryDto
            {
                TotalNotifications = totalCount,
                UnreadCount = unreadCount,
                RecentNotifications = recentNotificationDtos
            };

            return ApiResult<NotificationSummaryDto>.Ok(summary);
        }
        catch (Exception ex)
        {
            return ApiResult<NotificationSummaryDto>.Fail($"Failed to get notification summary: {ex.Message}");
        }
    }

    public async Task<ApiResult<bool>> MarkAsReadAsync(int notificationId, int userId)
    {
        try
        {
            var notification = await _dbContext.Notifications
                .FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);

            if (notification == null)
            {
                return ApiResult<bool>.Fail("Notification not found");
            }

            notification.IsRead = true;
            await _dbContext.SaveChangesAsync();

            return ApiResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Failed to mark notification as read: {ex.Message}");
        }
    }

    public async Task<ApiResult<bool>> MarkAllAsReadAsync(int userId)
    {
        try
        {
            var unreadNotifications = await _dbContext.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
            }

            await _dbContext.SaveChangesAsync();

            return ApiResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Failed to mark all notifications as read: {ex.Message}");
        }
    }

    public async Task<ApiResult<bool>> DeleteNotificationAsync(int notificationId, int userId)
    {
        try
        {
            var notification = await _dbContext.Notifications
                .FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);

            if (notification == null)
            {
                return ApiResult<bool>.Fail("Notification not found");
            }

            _dbContext.Notifications.Remove(notification);
            await _dbContext.SaveChangesAsync();

            return ApiResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Failed to delete notification: {ex.Message}");
        }
    }

    public async Task<ApiResult<int>> GetUnreadCountAsync(int userId)
    {
        try
        {
            var unreadCount = await _dbContext.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .CountAsync();

            return ApiResult<int>.Ok(unreadCount);
        }
        catch (Exception ex)
        {
            return ApiResult<int>.Fail($"Failed to get unread count: {ex.Message}");
        }
    }

    public async Task SendEnrollmentSuccessNotification(int userId, string courseTitle)
    {
        var notification = new CreateNotificationRequestDto
        {
            UserId = userId,
            Title = "Enrollment Successful",
            Message = $"You have been successfully enrolled in {courseTitle}. Start learning now!",
            Type = "success"
        };

        await CreateNotificationAsync(notification);

        // Send email if configured
        try
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user != null && _emailService.IsConfigured())
            {
                await _emailService.SendEnrollmentConfirmationEmailAsync(user.Email, user.FullName, courseTitle);
            }
        }
        catch
        {
            // Log error but don't fail the notification
        }
    }

    public async Task SendLessonCompletedNotification(int userId, string lessonTitle, string courseTitle)
    {
        var notification = new CreateNotificationRequestDto
        {
            UserId = userId,
            Title = "Lesson Completed",
            Message = $"Great job! You completed '{lessonTitle}' in {courseTitle}.",
            Type = "success"
        };

        await CreateNotificationAsync(notification);
    }

    public async Task SendQuizPassedNotification(int userId, string quizTitle, string courseTitle, int score)
    {
        var notification = new CreateNotificationRequestDto
        {
            UserId = userId,
            Title = "Quiz Passed",
            Message = $"Congratulations! You passed '{quizTitle}' with a score of {score}% in {courseTitle}.",
            Type = "success"
        };

        await CreateNotificationAsync(notification);
    }

    public async Task SendCertificateEarnedNotification(int userId, string courseTitle, string certificateNumber)
    {
        var notification = new CreateNotificationRequestDto
        {
            UserId = userId,
            Title = "🏆 Certificate Earned!",
            Message = $"Congratulations! You've earned a certificate for completing {courseTitle}.",
            Type = "success"
        };

        await CreateNotificationAsync(notification);

        // Send email if configured
        try
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user != null && _emailService.IsConfigured())
            {
                await _emailService.SendCertificateEarnedEmailAsync(user.Email, user.FullName, courseTitle, certificateNumber);
            }
        }
        catch
        {
            // Log error but don't fail the notification
        }
    }

    public async Task SendWelcomeNotification(int userId, string userName)
    {
        var notification = new CreateNotificationRequestDto
        {
            UserId = userId,
            Title = "Welcome to LMS!",
            Message = $"Welcome {userName}! We're excited to have you join our learning community.",
            Type = "info"
        };

        await CreateNotificationAsync(notification);

        // Send welcome email if configured
        try
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user != null && _emailService.IsConfigured())
            {
                await _emailService.SendWelcomeEmailAsync(user.Email, user.FullName);
            }
        }
        catch
        {
            // Log error but don't fail the notification
        }
    }

    private static NotificationDto MapToNotificationDto(Notification notification)
    {
        var now = DateTime.UtcNow;
        var timeSpan = now - notification.CreatedAt;
        var relativeTime = timeSpan switch
        {
            var t when t < TimeSpan.FromMinutes(1) => "Just now",
            var t when t < TimeSpan.FromHours(1) => $"{t.Minutes} minute{(t.Minutes > 1 ? "s" : "")} ago",
            var t when t < TimeSpan.FromDays(1) => $"{t.Hours} hour{(t.Hours > 1 ? "s" : "")} ago",
            var t when t < TimeSpan.FromDays(7) => $"{t.Days} day{(t.Days > 1 ? "s" : "")} ago",
            _ => notification.CreatedAt.ToString("MMM dd, yyyy")
        };

        return new NotificationDto
        {
            Id = notification.Id.ToString(),
            UserId = notification.UserId.ToString(),
            Title = notification.Title,
            Message = notification.Message,
            Type = notification.Type,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            RelativeTime = relativeTime
        };
    }
}
