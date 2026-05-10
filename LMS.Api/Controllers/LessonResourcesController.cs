using LMS.Api.Dtos;
using LMS.Api.Models;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonResourcesController(
    ILessonResourceService resourceService,
    ICurrentUserService currentUserService) : ControllerBase
{
    private readonly ILessonResourceService _resourceService = resourceService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet("lessons/{lessonId}/resources")]
    public async Task<ActionResult<ApiResult<List<LessonResourceDto>>>> GetLessonResources(int lessonId)
    {
        var result = await _resourceService.GetLessonResourcesAsync(lessonId);

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    [HttpGet("lessons/{lessonId}/resources/{resourceId}/download")]
    public async Task<IActionResult> DownloadResource(int lessonId, int resourceId)
    {
        var resources = await _resourceService.GetLessonResourcesAsync(lessonId);
        if (!resources.Success || resources.Data == null)
        {
            return NotFound();
        }

        var resource = resources.Data.FirstOrDefault(x => x.Id == resourceId.ToString());
        if (resource == null)
        {
            return NotFound();
        }

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "lessons", lessonId.ToString(), resource.FileName);
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        return File(fileBytes, resource.ContentType, resource.OriginalFileName);
    }

    [HttpPost("instructor/lessons/{lessonId}/resources")]
    [Authorize]
    public async Task<ActionResult<ApiResult<UploadResourceResponseDto>>> UploadResource(int lessonId, IFormFile file)
    {
        // Check if user is authenticated
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<UploadResourceResponseDto>.Fail("User is not authenticated"));
        }

        // Get user role from JWT claims
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Only allow Instructor or Admin roles
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return Forbid();
        }

        var result = await _resourceService.UploadResourceAsync(lessonId, file);

        if (result.Success)
        {
            return Ok(result);
        }

        if (result.Message == "Lesson not found")
        {
            return NotFound(result);
        }

        return BadRequest(result);
    }

    [HttpDelete("instructor/resources/{resourceId}")]
    [Authorize]
    public async Task<ActionResult<ApiResult<string>>> DeleteResource(int resourceId)
    {
        // Check if user is authenticated
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<string>.Fail("User is not authenticated"));
        }

        // Get user role from JWT claims
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Only allow Instructor or Admin roles
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return Forbid();
        }

        var result = await _resourceService.DeleteResourceAsync(resourceId);

        if (result.Success)
        {
            return Ok(result);
        }

        if (result.Message == "Resource not found")
        {
            return NotFound(result);
        }

        return BadRequest(result);
    }
}
