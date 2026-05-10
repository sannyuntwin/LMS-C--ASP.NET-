using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class NotificationController(INotificationService notificationService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly INotificationService _notificationService = notificationService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet("notifications")]
    public async Task<ActionResult<ApiResult<List<NotificationDto>>>> GetNotifications(int page = 1, int pageSize = 20)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<List<NotificationDto>>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.GetUserNotificationsAsync(_currentUserService.UserId.Value, page, pageSize);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("notifications/summary")]
    public async Task<ActionResult<ApiResult<NotificationSummaryDto>>> GetNotificationSummary()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<NotificationSummaryDto>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.GetNotificationSummaryAsync(_currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("notifications/unread-count")]
    public async Task<ActionResult<ApiResult<int>>> GetUnreadCount()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<int>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.GetUnreadCountAsync(_currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("notifications/{notificationId}/read")]
    public async Task<ActionResult<ApiResult<bool>>> MarkAsRead(int notificationId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<bool>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.MarkAsReadAsync(notificationId, _currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("notifications/mark-all-read")]
    public async Task<ActionResult<ApiResult<bool>>> MarkAllAsRead()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<bool>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.MarkAllAsReadAsync(_currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpDelete("notifications/{notificationId}")]
    public async Task<ActionResult<ApiResult<bool>>> DeleteNotification(int notificationId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<bool>.Fail("User is not authenticated"));
        }

        var result = await _notificationService.DeleteNotificationAsync(notificationId, _currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
}
