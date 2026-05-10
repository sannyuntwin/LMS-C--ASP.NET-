using LMS.Api.Dtos;
using LMS.Api.Models;
using LMS.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(ICoursesService coursesService) : ControllerBase
{
    private readonly ICoursesService _coursesService = coursesService;

    [HttpGet("{courseId:int}/lessons")]
    public async Task<ActionResult<ApiResult<List<LessonDto>>>> GetLessonsByCourseId(int courseId)
    {
        var result = await _coursesService.GetLessonsByCourseIdAsync(courseId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost("{courseId:int}/enroll")]
    public async Task<ActionResult<ApiResult<string>>> Enroll(int courseId)
    {
        var result = await _coursesService.EnrollAsync(courseId);

        if (result.Success)
        {
            return Ok(result);
        }

        return result.Message == "Course not found"
            ? NotFound(result)
            : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResult<CourseDetailDto>>> GetCourseById(int id)
    {
        var result = await _coursesService.GetCourseByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<CourseDto>>>> GetCourses(
        [FromQuery] CourseQuery query)
    {
        var result = await _coursesService.GetCoursesAsync(query);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
