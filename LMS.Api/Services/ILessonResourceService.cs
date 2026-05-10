using LMS.Api.Dtos;
using LMS.Api.Models;

namespace LMS.Api.Services;

public interface ILessonResourceService
{
    Task<ApiResult<UploadResourceResponseDto>> UploadResourceAsync(int lessonId, IFormFile file);
    Task<ApiResult<List<LessonResourceDto>>> GetLessonResourcesAsync(int lessonId);
    Task<ApiResult<string>> DeleteResourceAsync(int resourceId);
}
