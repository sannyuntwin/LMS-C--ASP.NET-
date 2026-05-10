using LMS.Api.Dtos;
using LMS.Api.Models;

namespace LMS.Api.Services;

public interface ICoursesService
{
    Task<ApiResult<PagedResult<CourseDto>>> GetCoursesAsync(CourseQuery query);
    Task<ApiResult<CourseDetailDto>> GetCourseByIdAsync(int id);
    Task<ApiResult<List<LessonDto>>> GetLessonsByCourseIdAsync(int courseId);
    Task<ApiResult<LessonDetailDto>> GetLessonByIdAsync(int courseId, int lessonId);
    Task<ApiResult<string>> CompleteLessonAsync(int courseId, int lessonId);
    Task<ApiResult<string>> EnrollAsync(int courseId);
    Task<ApiResult<List<MyCourseDto>>> GetMyCoursesAsync();
    Task<ApiResult<CourseDetailDto>> CreateCourseAsync(CreateCourseRequestDto request);
    Task<ApiResult<LessonDetailDto>> CreateLessonAsync(int courseId, CreateLessonRequestDto request);
    Task<ApiResult<List<CourseDto>>> GetInstructorCoursesAsync();
}
