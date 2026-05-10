using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/my-courses")]
[Authorize]
public class MyCoursesController(ICoursesService coursesService) : ControllerBase
{
    private readonly ICoursesService _coursesService = coursesService;

    [HttpGet]
    public async Task<ActionResult<ApiResult<List<MyCourseDto>>>> GetMyCourses()
    {
        var result = await _coursesService.GetMyCoursesAsync();
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
