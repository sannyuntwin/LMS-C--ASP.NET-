using LMS.Api.Dtos;
using LMS.Api.Dtos.Auth;

namespace LMS.Api.Services;

public interface IAuthService
{
    Task<ApiResult<string>> RegisterAsync(RegisterRequestDto request);
    Task<ApiResult<LoginResponseDto>> LoginAsync(LoginRequestDto request);
}
