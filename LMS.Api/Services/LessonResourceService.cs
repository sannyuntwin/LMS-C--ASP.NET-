using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class LessonResourceService(LmsDbContext dbContext, ICurrentUserService currentUserService, IConfiguration configuration) : ILessonResourceService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly ICurrentUserService _currentUserService = currentUserService;
    private readonly IConfiguration _configuration = configuration;

    public async Task<ApiResult<UploadResourceResponseDto>> UploadResourceAsync(int lessonId, IFormFile file)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<UploadResourceResponseDto>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<UploadResourceResponseDto>.Fail("Access denied");
        }

        if (file == null || file.Length == 0)
        {
            return ApiResult<UploadResourceResponseDto>.Fail("No file provided");
        }

        // Check if lesson exists
        var lesson = await _dbContext.Lessons.FirstOrDefaultAsync(x => x.Id == lessonId);
        if (lesson == null)
        {
            return ApiResult<UploadResourceResponseDto>.Fail("Lesson not found");
        }

        // Create upload directory
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "lessons", lessonId.ToString());
        Directory.CreateDirectory(uploadsFolder);

        // Generate unique filename
        var fileExtension = Path.GetExtension(file.FileName);
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Save to database
        var resource = new LessonResource
        {
            LessonId = lessonId,
            FileName = uniqueFileName,
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        _dbContext.LessonResources.Add(resource);
        await _dbContext.SaveChangesAsync();

        var response = new UploadResourceResponseDto
        {
            Id = resource.Id.ToString(),
            FileName = resource.FileName,
            OriginalFileName = resource.OriginalFileName,
            ContentType = resource.ContentType,
            FileSize = resource.FileSize,
            UploadedAt = resource.UploadedAt,
            DownloadUrl = $"/api/lessons/{lessonId}/resources/{resource.Id}/download"
        };

        return ApiResult<UploadResourceResponseDto>.Ok(response);
    }

    public async Task<ApiResult<List<LessonResourceDto>>> GetLessonResourcesAsync(int lessonId)
    {
        var resources = await _dbContext.LessonResources
            .Where(x => x.LessonId == lessonId)
            .OrderBy(x => x.UploadedAt)
            .Select(x => new LessonResourceDto
            {
                Id = x.Id.ToString(),
                LessonId = x.LessonId.ToString(),
                FileName = x.FileName,
                OriginalFileName = x.OriginalFileName,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                UploadedAt = x.UploadedAt,
                DownloadUrl = $"/api/lessons/{lessonId}/resources/{x.Id}/download"
            })
            .ToListAsync();

        return ApiResult<List<LessonResourceDto>>.Ok(resources);
    }

    public async Task<ApiResult<string>> DeleteResourceAsync(int resourceId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<string>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<string>.Fail("Access denied");
        }

        var resource = await _dbContext.LessonResources
            .Include(x => x.Lesson)
            .FirstOrDefaultAsync(x => x.Id == resourceId);

        if (resource == null)
        {
            return ApiResult<string>.Fail("Resource not found");
        }

        // Delete physical file
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "lessons", resource.LessonId.ToString(), resource.FileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        // Delete from database
        _dbContext.LessonResources.Remove(resource);
        await _dbContext.SaveChangesAsync();

        return ApiResult<string>.Ok("Resource deleted successfully");
    }
}
