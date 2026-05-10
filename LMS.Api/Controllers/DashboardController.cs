using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController(LmsDbContext dbContext, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet("admin")]
    public async Task<ActionResult<ApiResult<AdminDashboardStatsDto>>> GetAdminDashboard()
    {
        var stats = new AdminDashboardStatsDto
        {
            TotalCourses = await _dbContext.Courses.AsNoTracking().CountAsync(),
            TotalStudents = await _dbContext.Users.AsNoTracking().CountAsync(user => user.Role == "Student"),
            CompletedLessons = await _dbContext.LessonProgress.AsNoTracking().CountAsync(),
            RecentActivity = await GetRecentActivityAsync()
        };

        return Ok(ApiResult<AdminDashboardStatsDto>.Ok(stats));
    }

    [HttpGet("instructor")]
    public async Task<ActionResult<ApiResult<InstructorDashboardStatsDto>>> GetInstructorDashboard()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<InstructorDashboardStatsDto>.Fail("User is not authenticated"));
        }

        var instructorId = _currentUserService.UserId.Value;
        var courseIds = await _dbContext.Courses.AsNoTracking()
            .Where(course => course.CreatedByUserId == instructorId)
            .Select(course => course.Id)
            .ToListAsync();

        var stats = new InstructorDashboardStatsDto
        {
            TotalCourses = courseIds.Count,
            TotalStudents = await _dbContext.Enrollments.AsNoTracking()
                .Where(enrollment => courseIds.Contains(enrollment.CourseId))
                .Select(enrollment => enrollment.UserId)
                .Distinct()
                .CountAsync(),
            CompletedLessons = await _dbContext.LessonProgress.AsNoTracking()
                .CountAsync(progress => courseIds.Contains(progress.CourseId)),
            RecentActivity = await GetRecentActivityAsync(instructorId)
        };

        return Ok(ApiResult<InstructorDashboardStatsDto>.Ok(stats));
    }

    [HttpGet("student")]
    public async Task<ActionResult<ApiResult<StudentDashboardStatsDto>>> GetStudentDashboard()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<StudentDashboardStatsDto>.Fail("User is not authenticated"));
        }

        var studentId = _currentUserService.UserId.Value;
        var stats = new StudentDashboardStatsDto
        {
            EnrolledCourses = await _dbContext.Enrollments.AsNoTracking()
                .CountAsync(enrollment => enrollment.UserId == studentId),
            CompletedLessons = await _dbContext.LessonProgress.AsNoTracking()
                .CountAsync(progress => progress.UserId == studentId),
            RecentActivity = await GetRecentActivityAsync(studentId)
        };

        return Ok(ApiResult<StudentDashboardStatsDto>.Ok(stats));
    }

    private async Task<List<DashboardActivityDto>> GetRecentActivityAsync(int? userId = null, int take = 10)
    {
        var query = _dbContext.Notifications.AsNoTracking();

        if (userId.HasValue)
        {
            query = query.Where(notification => notification.UserId == userId.Value);
        }

        return await query
            .OrderByDescending(notification => notification.CreatedAt)
            .Take(take)
            .Select(notification => new DashboardActivityDto
            {
                Type = notification.Type,
                Description = notification.Title,
                Timestamp = notification.CreatedAt
            })
            .ToListAsync();
    }
}
