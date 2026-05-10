using LMS.Api.Dtos;
using LMS.Api.Models;

namespace LMS.Api.Services;

public interface ICoursesService
{
    Task<ApiResult<PagedResult<CourseDto>>> GetCoursesAsync(CourseQuery query);
    Task<ApiResult<CourseDetailDto>> GetCourseByIdAsync(int id);
    Task<ApiResult<List<LessonDto>>> GetLessonsByCourseIdAsync(int courseId);
    Task<ApiResult<string>> EnrollAsync(int courseId);
    Task<ApiResult<List<CourseDto>>> GetMyCoursesAsync();
}
