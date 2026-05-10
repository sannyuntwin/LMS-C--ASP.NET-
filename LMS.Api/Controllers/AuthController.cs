using LMS.Api.Dtos;
using LMS.Api.Dtos.Auth;
using LMS.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    public async Task<ActionResult<ApiResult<string>>> Register(RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResult<LoginResponseDto>>> Login(LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }
}
