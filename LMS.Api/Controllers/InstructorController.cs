using LMS.Api.Dtos;
using LMS.Api.Models;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstructorController(ICoursesService coursesService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly ICoursesService _coursesService = coursesService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpPost("courses")]
    public async Task<ActionResult<ApiResult<CourseDetailDto>>> CreateCourse(CreateCourseRequestDto request)
    {
        // Check if user is authenticated
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<CourseDetailDto>.Fail("User is not authenticated"));
        }

        // Get user role from JWT claims
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Only allow Instructor or Admin roles
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return Forbid();
        }

        var result = await _coursesService.CreateCourseAsync(request);

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    [HttpPost("courses/{courseId}/lessons")]
    public async Task<ActionResult<ApiResult<LessonDetailDto>>> CreateLesson(int courseId, CreateLessonRequestDto request)
    {
        // Check if user is authenticated
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<LessonDetailDto>.Fail("User is not authenticated"));
        }

        // Get user role from JWT claims
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Only allow Instructor or Admin roles
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return Forbid();
        }

        var result = await _coursesService.CreateLessonAsync(courseId, request);

        if (result.Success)
        {
            return Ok(result);
        }

        // Return appropriate status codes based on error message
        if (result.Message == "Course not found")
        {
            return NotFound(result);
        }

        return BadRequest(result);
    }

    [HttpGet("courses")]
    public async Task<ActionResult<ApiResult<List<CourseDto>>>> GetInstructorCourses()
    {
        // Check if user is authenticated
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<List<CourseDto>>.Fail("User is not authenticated"));
        }

        // Get user role from JWT claims
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Only allow Instructor or Admin roles
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return Forbid();
        }

        var result = await _coursesService.GetInstructorCoursesAsync();

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }
}
