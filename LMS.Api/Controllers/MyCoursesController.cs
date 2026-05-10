using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/my-courses")]
public class MyCoursesController(ICoursesService coursesService) : ControllerBase
{
    private readonly ICoursesService _coursesService = coursesService;

    [HttpGet]
    public async Task<ActionResult<ApiResult<List<CourseDto>>>> GetMyCourses()
    {
        var result = await _coursesService.GetMyCoursesAsync();
        return Ok(result);
    }
}
